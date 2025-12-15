using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Contracts;
using DocumentFormat.OpenXml.Presentation;
using Entities;
using Entities.ExtendedModels;
using Entities.Models;
using Entities.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThirdParty.Json.LitJson;

namespace Services
{
    public class FileService : IFileService
    {
        private string minioAccesskey = Environment.GetEnvironmentVariable("MINIO_ACCESSKEY") ?? "Y7N9YYVX1ES32ZQIQEBV";
        private string minioSecretkey = Environment.GetEnvironmentVariable("MINIO_SECRETKEY") ?? "2r6L4xXaVFJR+cJiHeSTE1ewdClYb1YGlDOoq34j";
        private string minIoEndPoint = Environment.GetEnvironmentVariable("MINIO_HOST") ?? "http://10.216.86.2:9000";

        //private string minioAccesskey = "Y7N9YYVX1ES32ZQIQEBV";
        //private string minioSecretkey = "2r6L4xXaVFJR+cJiHeSTE1ewdClYb1YGlDOoq34j";
        //private string minIoEndPoint = "http://10.242.184.146:9000";

        private string bucketName = Environment.GetEnvironmentVariable("MINIO_BUCKET") ?? "iss";
        private readonly AmazonS3Client _client;
        private ILogger<FileService> Logger { get; set; }
        private readonly DataContext _dataContext;

        public FileService(ILogger<FileService> logger,DataContext dataContext)
        {
            this.Logger = logger;
            _dataContext = dataContext;

            var config = new AmazonS3Config
            {
                RegionEndpoint = RegionEndpoint.GetBySystemName("us-east-1"),
                ServiceURL = minIoEndPoint,
                ForcePathStyle = true,
                SignatureVersion = "2"
            };
            _client = new AmazonS3Client(minioAccesskey, minioSecretkey, config);
        }

        public string GetFile(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;

            return _client.GetPreSignedURL(new GetPreSignedUrlRequest()
            {
                BucketName = bucketName,
                Key = key,
                Expires = DateTime.Now.AddMinutes(30)
            });
        }

        public async Task<int> UploadFileAsync(string userName, int tableId, string guid, IFormCollection formData)
        {
            var allowExt = new string[] { ".pdf", ".docx", ".doc", ".xlsx", ".xls", ".pptx", "ppt", ".jpg", ".jpeg", ".png", ".csv" };

            foreach (var file in formData.Files)
            {
                var key = String.Empty;
                try
                {
                    var ext = GetExtension(file.FileName);
                    if (!allowExt.Contains(ext.ToLower())) return 400;
                    key = Guid.NewGuid().ToString();
                    var stream = file.OpenReadStream();
                    var request = new PutObjectRequest()
                    {
                        BucketName = bucketName,
                        InputStream = stream,
                        AutoCloseStream = true,
                        Key = key,
                        ContentType = file.ContentType
                    };
                    var encodedFilename = Uri.EscapeDataString(file.FileName);
                    request.Metadata.Add("original-filename", encodedFilename);
                    request.Headers.ContentDisposition = $"attachment; filename=\"{encodedFilename}\"";
                    await _client.PutObjectAsync(request);

                    var mediaType = Media.MediaType(ext);
                    var media = new Media
                    {
                        Key = key,
                        ContentType = file.ContentType,
                        FileName = file.FileName,
                        TableId = tableId,
                        Id = new Guid(guid),
                        CreatedBy = userName,
                        Ext = ext,
                        Type = mediaType
                    };
                    _dataContext.Media.Add(media);
                    await _dataContext.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    Logger.LogError("{error}", e.Message);
                }
            }
            return 200;
        }

        public async Task<List<Media>> GetFilesAsync(int tableId, string id)
        {
            var guid = new Guid(id);
            var medias = await _dataContext.Media.Where(i => i.TableId == tableId && i.Id == guid).ToListAsync();
            foreach(var item in medias)
            {
                item.Url = GetFile(item.Key);
            }
            return medias;
        }

        public async Task<FileDownload> GetStreamFileAsync(string key)
        {
            var memory = new MemoryStream();
            var url = GetFile(key);
            if (!minIoEndPoint.StartsWith("https")) url = url.Replace("https", "http");
            var client = new HttpClient();
            var response = await client.GetAsync(url);
            var media = await _dataContext.Media.FindAsync(key);

            using (var stream = await response.Content.ReadAsStreamAsync())
            {
                stream.CopyTo(memory);
            }
            memory.Position = 0;
            var fileDownload = new FileDownload();
            if (media==null)
            {
                fileDownload.FileName = "404";
                return fileDownload;
            }
            fileDownload = new FileDownload
            {
                Ext = media.Ext,
                FileName = media.FileName,
                Memory = memory,
            };
            return fileDownload;
        }

        private string GetExtension(string fileName)
        {
            return Path.GetExtension(fileName).ToLower();
        }

        public async Task<int> DeleteFileAsync(string userName, string key)
        {
            var media = await _dataContext.Media.FindAsync(key);
            if (media == null) return 404;

            await _client.DeleteObjectAsync(bucketName, key);

            _dataContext.Media.Remove(media);
            await _dataContext.SaveChangesAsync();

            return 200;
        }

        public async Task<APISingleResponse<Media>> UploadFileMediaAsync(string userName, int tableId, string guid, IFormCollection formData)
        {
            var allowExt = new string[] { ".pdf", ".docx", ".doc", ".xlsx", ".xls", ".pptx", "ppt", ".jpg", ".jpeg", ".png", ".csv" };

            var media = new Media();
            foreach (var file in formData.Files)
            {
                var key = String.Empty;
                try
                {
                    var ext = GetExtension(file.FileName);
                    if (!allowExt.Contains(ext.ToLower())) return new APISingleResponse<Media>(400, null, "File format is invalid");
                    key = Guid.NewGuid().ToString();
                    var stream = file.OpenReadStream();
                    var request = new PutObjectRequest()
                    {
                        BucketName = bucketName,
                        InputStream = stream,
                        AutoCloseStream = true,
                        Key = key,
                        ContentType = file.ContentType
                    };
                    var encodedFilename = Uri.EscapeDataString(file.FileName);
                    request.Metadata.Add("original-filename", encodedFilename);
                    request.Headers.ContentDisposition = $"attachment; filename=\"{encodedFilename}\"";
                    await _client.PutObjectAsync(request);

                    var mediaType = Media.MediaType(ext);
                    media = new Media
                    {
                        Key = key,
                        ContentType = file.ContentType,
                        FileName = file.FileName,
                        TableId = tableId,
                        Id = new Guid(guid),
                        CreatedBy = userName,
                        Ext = ext,
                        Type = mediaType
                    };
                    _dataContext.Media.Add(media);
                    await _dataContext.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    Logger.LogError("{error}", e.Message);
                    return new APISingleResponse<Media>(500, null, "Minio Server Error");
                }
            }
            return new APISingleResponse<Media>(200, media);
        }

        public async Task<APISingleResponse<Media>> UploadFileMediaAsync(string userName, int tableId, string guid, FileJsonDataRequest fileJsonData)
        {
            var allowExt = new string[] { ".pdf", ".docx", ".doc", ".xlsx", ".xls", ".pptx", "ppt", ".jpg", ".jpeg", ".png", ".csv" };

            var media = new Media();
            var key = String.Empty;
            try
            {
                var ext = GetExtension(fileJsonData.FileName);
                Byte[] bytes = Convert.FromBase64String(fileJsonData.FileContent);

                if (!allowExt.Contains(ext.ToLower())) return new APISingleResponse<Media>(400, null, "File format is invalid");
                key = Guid.NewGuid().ToString();
                var stream =new MemoryStream(bytes);
                var contentType = Media.MimeType(ext);
                var request = new PutObjectRequest()
                {
                    BucketName = bucketName,
                    InputStream = stream,
                    AutoCloseStream = true,
                    Key = key,
                    ContentType = contentType
                };
                var encodedFilename = Uri.EscapeDataString(fileJsonData.FileName);
                request.Metadata.Add("original-filename", encodedFilename);
                request.Headers.ContentDisposition = $"attachment; filename=\"{encodedFilename}\"";
                await _client.PutObjectAsync(request);

                var mediaType = Media.MediaType(ext);
                media = new Media
                {
                    Key = key,
                    ContentType = contentType,
                    FileName = fileJsonData.FileName,
                    TableId = tableId,
                    Id = new Guid(guid),
                    CreatedBy = userName,
                    Ext = ext,
                    Type = mediaType
                };
                _dataContext.Media.Add(media);
                await _dataContext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Logger.LogError("{error}", e.Message);
                return new APISingleResponse<Media>(500, null, "Minio Server Error");
            }
            return new APISingleResponse<Media>(200, media);
        }
    }
}
