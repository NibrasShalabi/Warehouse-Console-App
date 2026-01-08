using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp1.Infrastructure.Repositories;
using WarehouseApp1.Domain.Enums;
using WarehouseApp1.Domain.Models;

namespace WarehouseApp1.Application.Services
{
    public class UserService
    {
        private readonly IRepository<User> _repo;

        public UserService (IRepository<User > repo)
        {
            _repo = repo;
        }
        // fetch users 
        public List<User> GetAll() 
        {
        return _repo.GetAll();
        }

        // add user 
        public void Add( string username , string password , UserRole role  )
        {

            var users = _repo.GetAll();

            var newUser = new User
            {

                Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1,
                Username = username,
                Password = password,
                Role = role
            };
            users.Add(newUser );
            _repo.SaveAll( users );

        }

        // update user 
        public void Update( int id, string username , string password , UserRole role )
        {
            var users = _repo.GetAll();
            var user = users.FirstOrDefault(u=> u.Id == id);
            if (user == null) 
            return;
            user.Username = username;
            user.Password = password;
            user.Role = role;
            _repo.SaveAll( users );
            
        }
        public void Delete(int id) 
        {
            var users = _repo.GetAll();
            var user = users.FirstOrDefault( u=> u.Id == id);
            if (user == null) 
                return;
            users.Remove(user);
            _repo.SaveAll( users );
        }

    }
}
