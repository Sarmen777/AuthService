using AuthService.Domain.DomainModels;
using AuthService.Domain.Interfaces;
using AuthService.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.ServiceLayer
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;

        public UserService(IUserRepository userRepository, UserManager<User> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<AuthResult> CreateAsync(User user)
        {
            var result = await _userManager.CreateAsync(user);

            if (!result.Succeeded)
                return new AuthResult { Success = false, Error = "Failed to create user" };

            return new AuthResult { Success = true };
        }

        public async Task<AuthResult> UpdateAsync(User user)
        {
            var existingUser = await _userRepository.GetByIdAsync(user.Id);
            if (existingUser == null)
                return new AuthResult { Success = false, Error = "User not found" };

            existingUser.UserName = user.UserName;
            existingUser.Email = user.Email;

            var result = await _userManager.UpdateAsync(existingUser);

            if (!result.Succeeded)
                return new AuthResult { Success = false, Error = "Failed to update user" };

            return new AuthResult { Success = true };
        }

        public async Task<AuthResult> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return new AuthResult { Success = false, Error = "User not found" };

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
                return new AuthResult { Success = false, Error = "Failed to delete user" };

            return new AuthResult { Success = true };
        }
    }
}
