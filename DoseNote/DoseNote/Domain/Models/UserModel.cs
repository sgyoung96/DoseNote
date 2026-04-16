using DoseNote.Domain.Enums;

namespace DoseNote.Domain.Models
{
    public class UserModel
    {
        public string StaffNumber { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public Authority Authority { get; set; }
    }
}
