using System;

namespace DoseNote.Domain.Models
{
    public class MyItemModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
