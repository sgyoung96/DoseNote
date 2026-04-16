using DoseNote.Data.Entities;
using System;
using System.Collections.Generic;

namespace DoseNote.Domain.Interfaces
{
    public interface IMyItemRepository
    {
        List<MyItemEntity> GetAll();
        void Insert(MyItemEntity item);
        void Update(MyItemEntity item);
        void Delete(Guid id);
    }
}
