using DoseNote.Domain.Interfaces;
using DoseNote.Domain.Services;
using DoseNote.Presentation.Views;
using System.Windows;
using System.Windows.Input;

namespace DoseNote.Presentation.ViewModels
{
    /// <summary>
    /// 메인 화면에 대한 ViewModel 클래스입니다. 이 클래스는 메인 화면에서 필요한 데이터와 명령을 관리합니다.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        // C# 컨벤션 정의 - 클래스 내부 선언 순서
        // 1. const : 상수
        // 2. static field : 정적 필드
        // 3. private field : 인스턴스 필드
        // 4. public property / private property : 프로퍼티
        // 5. command : 커멘드
        // 6. constructor : 생성자
        // 7. public method : public 메서드
        // 8. private method : private 메서드
        // 9. event : 이벤트

        #region [ Variables ]
        private readonly IUserService _userService;
        #endregion

        #region [ Properties ]
        private string _staffNumber;
        /// <summary>
        /// 로그인 직원번호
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
        /// 로그인 비밀번호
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
        #endregion

        #region [ Commands ]
        private ICommand _registerCommand;
        /// <summary>
        /// 회원가입 Command
        /// </summary>
        public ICommand RegisterCommand
        {
            get
            {
                if (_registerCommand == null)
                {
                    _registerCommand = new RelayCommand(_ => Register());
                }
                return _registerCommand;
            }
        }

        private ICommand _loginCommand;
        /// <summary>
        /// 로그인 Command
        /// </summary>
        public ICommand LoginCommand
        {
            get
            {
                if (_loginCommand == null)
                {
                    _loginCommand = new RelayCommand(_ => Login());
                }
                return _loginCommand;
            }
        }

        private ICommand _getAllUsersCommand;
        /// <summary>
        /// 전체직원조회 Command
        /// </summary>
        public ICommand GetAllUsersCommand
        {
            get
            {
                if (_getAllUsersCommand == null)
                {
                    _getAllUsersCommand = new RelayCommand(_ => GetAllUsers());
                }
                return _getAllUsersCommand;
            }
        }

        private ICommand _exitProgramCommand;
        /// <summary>
        /// 프로그램 종료 Command
        /// </summary>
        public ICommand ExitProgramCommand
        {
            get
            {
                if (_exitProgramCommand == null)
                {
                    _exitProgramCommand = new RelayCommand(_ => ExitProgram());
                }
                return _exitProgramCommand;
            }
        }
        #endregion

        #region [ Constructors ]
        public MainViewModel(UserService userService)
        {
            _userService = userService;
        }
        #endregion

        #region [ Methods ]
        /// <summary>
        /// 회원가입 팝업을 오픈합니다.
        /// </summary>
        private void Register()
        {
            var popup = new RegisterPopup
            {
                Owner = System.Windows.Application.Current.MainWindow
            };
            popup.ShowDialog();
        }

        /// <summary>
        /// 로그인 - 저장된 사용자 목록에서 StaffNumber와 Password가 일치하는 사용자를 찾아 결과를 알립니다.
        /// </summary>
        private void Login()
        {
            var users = _userService.GetAllUsers();
            var matchedUser = users.Find(u =>
                u.StaffNumber == StaffNumber &&
                u.Password == Password);

            if (matchedUser != null)
            {
                MessageBox.Show(
                    $"환영합니다, {matchedUser.Name}님!",
                    "로그인 성공",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    "직원번호 또는 비밀번호가 일치하지 않습니다.",
                    "로그인 실패",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// 전체직원조회
        /// </summary>
        private void GetAllUsers()
        {
            var users = _userService.GetAllUsers();
            string userList = string.Join("\n", users.ConvertAll(u => $"StaggNumber : {u.StaffNumber}, Name : {u.Name}, Password : {u.Password}, Authority : {u.Authority}"));
            MessageBox.Show(userList, "전체 직원 목록", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// 프로그램 종료
        /// </summary>
        private void ExitProgram()
        {
            System.Windows.Application.Current.Shutdown();
        }
        #endregion
    }
}
