using System;

namespace DoseNote.Data.Entities
{
    public class MyItemEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
