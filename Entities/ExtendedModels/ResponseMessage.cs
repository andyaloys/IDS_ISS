using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.ExtendedModels
{
    public partial class ResponseMessage
    {
        public const string Success = "Sukses";
        public const string Inserted = "Data berhasil disimpan";
        public const string Updated = "Data berhasil diupdate";
        public const string Deleted = "Data berhasil dihapus";
        public const string NotFound = "Data tidak ditemukan";
        public const string UserNotFound = "User tidak ditemukan";
        public const string UserPasswordNotValid = "The user name or password is incorrect";
        public const string UnAuthorized = "Akses ditolak";
        public const string ValidationError = "Validasi Eror";
        public const string Failure = "Gagal diproses";

    }
}
