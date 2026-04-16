using DoseNote.Data.Entities;
using DoseNote.Domain.Interfaces;
using DoseNote.Domain.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DoseNote.Data.Repository
{
    /// <summary>
    /// 로컬 저장소를 활용하여 JSON 파일로 데이터를 저장하는 리포지토리 클래스입니다.
    /// 저장되는 경로 : Environment.SpecialFolder.LocalApplicationData
    /// 실제 경로 예시 : C:\Users\사용자명\AppData\Local\DoseNote\items.json
    /// </summary>
    public class MyItemRepository : IMyItemRepository
    {
        private readonly string _folderPath;
        private readonly string _filePath;
        private readonly object _lock = new object();

        public MyItemRepository()
        {
            _folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DoseNote");

            _filePath = Path.Combine(_folderPath, "items.json");
        }

        public List<MyItemEntity> GetAll()
        {
            lock (_lock)
            {
                return LoadFromFile();
            }
        }

        public void Insert(MyItemEntity item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            lock (_lock)
            {
                var items = LoadFromFile();

                items.Add(item);

                SaveToFile(items);
            }
        }

        public void Update(MyItemEntity updatedItem)
        {
            if (updatedItem == null)
                throw new ArgumentNullException(nameof(updatedItem));

            lock (_lock)
            {
                var items = LoadFromFile();

                var index = items.FindIndex(x => x.Id == updatedItem.Id);
                if (index < 0)
                    throw new InvalidOperationException("수정할 데이터를 찾을 수 없습니다.");

                items[index] = updatedItem;

                SaveToFile(items);
            }
        }

        public void Delete(Guid id)
        {
            lock (_lock)
            {
                var items = LoadFromFile();

                items.RemoveAll(x => x.Id == id);

                SaveToFile(items);
            }
        }

        private List<MyItemEntity> LoadFromFile()
        {
            try
            {
                EnsureDirectoryExists();

                if (!File.Exists(_filePath))
                    return new List<MyItemEntity>();

                var json = File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<MyItemEntity>();

                var storageItems = JsonConvert.DeserializeObject<List<MyItemModel>>(json);
                if (storageItems == null)
                    return new List<MyItemEntity>();

                return storageItems
                    .Select(ToEntity)
                    .ToList();
            }
            catch
            {
                return new List<MyItemEntity>();
            }
        }

        private void SaveToFile(List<MyItemEntity> items)
        {
            EnsureDirectoryExists();

            var storageItems = items
                .Select(ToStorageModel)
                .ToList();

            var json = JsonConvert.SerializeObject(storageItems, Formatting.Indented);

            File.WriteAllText(_filePath, json);
        }

        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(_folderPath))
                Directory.CreateDirectory(_folderPath);
        }

        private MyItemModel ToStorageModel(MyItemEntity item)
        {
            if (item == null)
                return null;

            return new MyItemModel
            {
                Id = item.Id,
                Name = item.Name,
                Value = item.Value,
                CreatedAt = item.CreatedAt
            };
        }

        private MyItemEntity ToEntity(MyItemModel storageModel)
        {
            if (storageModel == null)
                return null;

            return new MyItemEntity
            {
                Id = storageModel.Id,
                Name = storageModel.Name,
                Value = storageModel.Value,
                CreatedAt = storageModel.CreatedAt
            };
        }
    }
}