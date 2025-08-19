using Core.Entities;
using Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User GetByEmail(string email)
        {
            var user = _userRepository.GetByEmail(email);
            return user;
        }

        public bool UserExist(string email)
        {
            var users = _userRepository.UserExist(email);
            return users;
        }
    }
}
