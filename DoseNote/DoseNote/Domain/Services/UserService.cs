using DoseNote.Domain.Models;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using DoseNote.Data.Repository;
using DoseNote.Data.Entities;
using DoseNote.Domain.Enums;

namespace DoseNote.Domain.Services
{
    public class UserService : IUserService
    {
        private UserRepository _userRepository;

        public UserService()
        {
            _userRepository = new UserRepository();
        }   

        /// <summary>
        /// users.json 파일에서 전체 직원 목록을 읽어 반환합니다.
        /// </summary>
        public List<UserModel> GetAllUsers()
        {
            List<UserEntity> userList = _userRepository.GetAllUsers();
            return userList.ConvertAll(user => new UserModel
            {
                StaffNumber = user.StaffNumber,
                Password = user.Password,
                Name = user.Name,
                Authority = (Authority)System.Enum.Parse(typeof(Authority), user.Authority)
            });
        }

        /// <summary>
        /// users.json 파일에 직원 정보를 추가합니다.
        /// </summary>
        public void AddUser(UserModel user)
        {
            _userRepository.AddUser(new UserEntity
            {
                StaffNumber = user.StaffNumber,
                Password = user.Password,
                Name = user.Name,
                Authority = user.Authority.ToString()
            });
        }
    }
}
