using System;
using System.IO;

namespace DoseNote.Domain.Models
{
    /// <summary>
    /// 로컬 저장소 경로를 중앙에서 관리하는 클래스입니다.
    /// </summary>
    public static class StoragePathModel
    {
        private static readonly string _folderPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "AppData");

        private static readonly string _userFilePath = Path.Combine(_folderPath, "users.json");

        public static string FolderPath => _folderPath;
        public static string UserFilePath => _userFilePath;
    }
}
