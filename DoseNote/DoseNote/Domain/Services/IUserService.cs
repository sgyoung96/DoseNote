using DoseNote.Domain.Models;
using System.Collections.Generic;

namespace DoseNote.Domain.Services
{
    public interface IUserService
    {
        /// <summary>
        /// 직원정보추가 (회원가입)
        /// </summary>
        /// <param name="user">추가할 직원 정보</param>
        void AddUser(UserModel user);

        /// <summary>
        /// 직원 전체 목록 조회
        /// </summary>
        /// <returns></returns>
        List<UserModel> GetAllUsers();
    }
}
