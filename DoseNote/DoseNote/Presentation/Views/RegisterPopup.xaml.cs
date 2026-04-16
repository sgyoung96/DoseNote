using DoseNote.Domain.Services;
using DoseNote.Presentation.ViewModels;
using System.Windows;

namespace DoseNote.Presentation.Views
{
    public partial class RegisterPopup : Window
    {
        public RegisterPopup()
        {
            InitializeComponent();
            DataContext = new RegisterViewModel(this, new UserService());
        }
    }
}
