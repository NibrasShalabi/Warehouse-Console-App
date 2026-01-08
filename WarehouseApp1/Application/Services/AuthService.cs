using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp1.Domain.Models;
using WarehouseApp1.Infrastructure.Repositories;
using WarehouseApp1.Core.Exceptions;

namespace WarehouseApp1.Application.Services
{
    public class AuthService
    {
        private readonly IRepository<User> _userRepository;
        public AuthService(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public User Login(string username, string password)
        {
            var users = _userRepository.GetAll();
            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
                throw new InvalidLoginException("اسم المستخدم أو كلمة السر غير صحيحة ");
            return user; 
        
        }




    }
}
