using AutoMapper;
using System;
using System.Threading.Tasks;
using Users.Application.DTOs;
using Users.Domain.Entities;
using Users.Domain.Repositories;
using Users.Domain.Services;

namespace Users.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task BlockUserAsync(Guid id, bool enableBlocking)
        {
            var user = await _userRepository.GetByIdAsync(id);
            
            if (user == null)
            {
                throw new Exception("User not found");
            }

            await _userRepository.BlockUserAsync(user, enableBlocking);
        }

        public async Task CreateAsync(object request)
        {
            var createRequest = request as CreateUserRequest;
            if (createRequest == null)
                throw new ArgumentException("Invalid request type", nameof(request));
                
            var user = _mapper.Map<User>(createRequest);
            await _userRepository.CreateAsync(user, createRequest.Password);
        }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            
            if (user == null)
            {
                throw new Exception("User not found");
            }

            await _userRepository.DeleteAsync(user);
        }

        public async Task<object> GetByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            return _mapper.Map<UserResponse>(user);
        }

        public async Task<object> GetByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return _mapper.Map<UserResponse>(user);
        }

        public async Task<object> GetByNickNameAsync(string nickName)
        {
            var user = await _userRepository.GetByNickNameAsync(nickName);
            return _mapper.Map<UserResponse>(user);
        }

        public async Task UpdateAsync(object request)
        {
            var updateRequest = request as UpdateUserRequest;
            if (updateRequest == null)
                throw new ArgumentException("Invalid request type", nameof(request));
                
            var user = await _userRepository.GetByIdAsync(updateRequest.Id);
            
            if (user == null)
            {
                throw new Exception("User not found");
            }

            _mapper.Map(updateRequest, user);
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);
        }
    }
}
