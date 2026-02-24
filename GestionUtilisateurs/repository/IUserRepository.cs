using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionUtilisateurs.models;

namespace GestionUtilisateurs.repository
{
    //internal interface IUserRepository
    //{
    //}

    // Interface définissant les opérations CRUD pour les utilisateurs.
    
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User? GetById(int id);
        void Add(User user);
        bool Update(User user);
        bool Delete(int id);
    }
}
