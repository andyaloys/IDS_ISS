using Entities.ExtendedModels;
using Entities.Models;
using Entities.Request;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IFileService
    {
        Task<int> UploadFileAsync(string userName, int tableId, string id, IFormCollection formData);
        Task<APISingleResponse<Media>> UploadFileMediaAsync(string userName, int tableId, string id, IFormCollection formData);
        Task<APISingleResponse<Media>> UploadFileMediaAsync(string userName, int tableId, string id, FileJsonDataRequest fileJsonData);
        Task<int> DeleteFileAsync(string userName, string key);
        string GetFile(string key);
        Task<List<Media>> GetFilesAsync(int tableId, string id);
        Task<FileDownload> GetStreamFileAsync(string key);
    }
}
