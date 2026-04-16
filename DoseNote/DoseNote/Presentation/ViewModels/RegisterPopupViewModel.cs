using DoseNote.Domain.Enums;
using DoseNote.Domain.Models;
using DoseNote.Domain.Services;
using System;
using System.Windows;
using System.Windows.Input;

namespace DoseNote.Presentation.ViewModels
{
    /// <summary>
    /// 회원가입 팝업에 대한 ViewModel 클래스입니다.
    /// </summary>
    public class RegisterViewModel : ViewModelBase
    {
        #region [ Variables ]
        private readonly Window _window;
        private readonly IUserService _userService;
        #endregion

        #region [ Properties ]
        private string _staffNumber;
        /// <summary>
        /// 사용자 아이디 (직원번호)
        /// </summary>
        public string StaffNumber
        {
            get => _staffNumber;
            set
            {
                _staffNumber = value;
                OnPropertyChanged();
            }
        }

        private string _password;
        /// <summary>
        /// 비밀번호
        /// </summary>
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        private string _name;
        /// <summary>
        /// 이름
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        private Authority _authority;
        /// <summary>
        /// 선택된 권한
        /// </summary>
        public Authority Authority
        {
            get => _authority;
            set
            {
                _authority = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsDoctor));
                OnPropertyChanged(nameof(IsNurse));
                OnPropertyChanged(nameof(IsCasher));
                OnPropertyChanged(nameof(IsAdmin));
            }
        }

        /// <summary>진료 선택 여부</summary>
        public bool IsDoctor
        {
            get => Authority == Authority.진료;
            set { if (value) Authority = Authority.진료; }
        }

        /// <summary>간호 선택 여부</summary>
        public bool IsNurse
        {
            get => Authority == Authority.간호;
            set { if (value) Authority = Authority.간호; }
        }

        /// <summary>원무 선택 여부</summary>
        public bool IsCasher
        {
            get => Authority == Authority.원무;
            set { if (value) Authority = Authority.원무; }
        }

        /// <summary>관리 선택 여부</summary>
        public bool IsAdmin
        {
            get => Authority == Authority.관리;
            set { if (value) Authority = Authority.관리; }
        }
        #endregion

        #region [ Commands ]
        private ICommand _confirmCommand;
        /// <summary>
        /// 확인 Command
        /// </summary>
        public ICommand ConfirmCommand
        {
            get
            {
                if (_confirmCommand == null)
                {
                    _confirmCommand = new RelayCommand(_ => Confirm());
                }
                return _confirmCommand;
            }
        }

        private ICommand _cancelCommand;
        /// <summary>
        /// 취소 Command
        /// </summary>
        public ICommand CancelCommand
        {
            get
            {
                if (_cancelCommand == null)
                {
                    _cancelCommand = new RelayCommand(_ => Cancel());
                }
                return _cancelCommand;
            }
        }
        #endregion

        #region [ Constructors ]
        public RegisterViewModel(Window window, IUserService userService)
        {
            _window = window ?? throw new ArgumentNullException(nameof(window));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _authority = Authority.진료;
        }
        #endregion

        #region [ Methods ]
        /// <summary>
        /// 회원가입 확인 처리
        /// </summary>
        private void Confirm()
        {
            try
            {
                var user = new UserModel
                {
                    StaffNumber = StaffNumber,
                    Password = Password,
                    Name = Name,
                    Authority = Authority
                };

                _userService.AddUser(user);

                MessageBox.Show("회원가입이 완료되었습니다.", "성공", MessageBoxButton.OK, MessageBoxImage.Information);

                _window.DialogResult = true;
                _window.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"회원가입 중 오류가 발생했습니다.\n{ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 팝업 취소
        /// </summary>
        private void Cancel()
        {
            _window.DialogResult = false;
            _window.Close();
        }
        #endregion
    }
}