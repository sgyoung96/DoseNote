using DoseNote.Data.Entities;
using DoseNote.Domain.Enums;
using DoseNote.Domain.Interfaces;
using DoseNote.Domain.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DoseNote.Data.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly object _lock = new object();

        /// <summary>
        /// 직원정보추가 (회원가입)
        /// </summary>
        /// <param name="user">추가할 직원 정보</param>
        public void AddUser(UserEntity user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            lock (_lock)
            {
                var users = LoadFromFile();

                users.Add(user);

                SaveToFile(users);
            }
        }

        /// <summary>
        /// 직원 전체 목록 조회
        /// </summary>
        /// <returns></returns>
        public List<UserEntity> GetAllUsers()
        {
            lock (_lock)
            {
                try
                {
                    EnsureDirectoryExists();

                    if (!File.Exists(StoragePathModel.UserFilePath))
                        return new List<UserEntity>();

                    var json = File.ReadAllText(StoragePathModel.UserFilePath);

                    if (string.IsNullOrWhiteSpace(json))
                        return new List<UserEntity>();

                    var users = JsonConvert.DeserializeObject<List<UserModel>>(json);
                    if (users == null)
                        return new List<UserEntity>();

                    return users
                        .Select(ToEntity)
                        .ToList();
                }
                catch
                {
                    return new List<UserEntity>();
                }
            }
        }

        private List<UserEntity> LoadFromFile()
        {
            try
            {
                EnsureDirectoryExists();

                if (!File.Exists(StoragePathModel.UserFilePath))
                    return new List<UserEntity>();

                var json = File.ReadAllText(StoragePathModel.UserFilePath);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<UserEntity>();

                var users = JsonConvert.DeserializeObject<List<UserModel>>(json);
                if (users == null)
                    return new List<UserEntity>();

                return users
                    .Select(ToEntity)
                    .ToList();
            }
            catch
            {
                return new List<UserEntity>();
            }
        }

        private void SaveToFile(List<UserEntity> users)
        {
            EnsureDirectoryExists();

            var storageItems = users
                .Select(ToStorageModel)
                .ToList();

            var json = JsonConvert.SerializeObject(storageItems, Formatting.Indented);

            File.WriteAllText(StoragePathModel.UserFilePath, json);
        }

        private UserModel ToStorageModel(UserEntity user)
        {
            if (user == null)
                return null;

            return new UserModel
            {
                StaffNumber = user.StaffNumber,
                Password = user.Password,
                Name = user.Name,
                Authority = (Authority)Enum.Parse(typeof(Authority), user.Authority)
            };
        }

        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(StoragePathModel.FolderPath))
                Directory.CreateDirectory(StoragePathModel.FolderPath);
        }

        private UserEntity ToEntity(UserModel user)
        {
            if (user == null)
                return null;

            return new UserEntity
            {
                StaffNumber = user.StaffNumber,
                Password = user.Password,
                Name = user.Name,
                Authority = user.Authority.ToString()
            };
        }
    }
}
