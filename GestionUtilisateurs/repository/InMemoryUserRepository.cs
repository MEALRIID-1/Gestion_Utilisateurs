using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using GestionUtilisateurs.models;

namespace GestionUtilisateurs.repository
{
    //internal interface InMemoryUserRepository
    //{
    //}

    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new List<User>();
        private int _nextId = 1;

        public IEnumerable<User> GetAll() => _users;

        public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

        public void Add(User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
        }

        public bool Update(User user)
        {
            var existingUser = GetById(user.Id);
            if (existingUser == null) return false;

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            return user != null && _users.Remove(user);
        }
    }

}
