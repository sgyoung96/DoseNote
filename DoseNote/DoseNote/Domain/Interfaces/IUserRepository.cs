using DoseNote.Data.Entities;
using System.Collections.Generic;

namespace DoseNote.Domain.Interfaces
{
    /// <summary>
    /// 사용자 계정과 관련된 인터페이스를 정의합니다.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// 직원정보추가 (회원가입)
        /// </summary>
        /// <param name="user">추가할 직원 정보</param>
        void AddUser(UserEntity user);

        /// <summary>
        /// 직원 전체 목록 조회
        /// </summary>
        /// <returns></returns>
        List<UserEntity> GetAllUsers();
    }
}
