using Shared.SsseionDtos;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IUserService
    {
        public Task<ApiUserDetailsDto> GetUserById(int id);
        public Task<IEnumerable<ApiUserDetailsDto>> GetAllUsers();
        public Task<int> CreateUserAsync(CreateUserDto createUserDto);
        public Task<int> UpdateUserAsync (UpdateUserDto updateUserDto);
        public Task<bool> DeleteUserAsync (int id);
    }
}
