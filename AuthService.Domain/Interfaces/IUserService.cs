using AuthService.Domain.DomainModels;
using AuthService.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Domain.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(int id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<AuthResult> CreateAsync(User user);
        Task<AuthResult> UpdateAsync(User user);
        Task<AuthResult> DeleteAsync(int id);
    }
}
