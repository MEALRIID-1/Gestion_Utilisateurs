using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionUtilisateurs.models;
using GestionUtilisateurs.repository;

namespace GestionUtilisateurs.controllers
{
    //internal class UserController
    //{
    //}

    public class UserController
    {
        private readonly IUserRepository _repository;

        public UserController(IUserRepository repository)
        {
            _repository = repository;
        }

        public void DisplayAllUsers()
        {
            var users = _repository.GetAll();
            if (!users.Any()) Console.WriteLine("Aucun utilisateur.");
            foreach (var u in users) Console.WriteLine($"ID: {u.Id} | Nom: {u.Name} | Email: {u.Email}");
        }

        public void CreateUser(string name, string email)
        {
            var user = new User { Name = name, Email = email };
            _repository.Add(user);
            Console.WriteLine("Utilisateur ajouté !");
        }

        public void UpdateUser(int id, string name, string email)
        {
            var success = _repository.Update(new User { Id = id, Name = name, Email = email });
            Console.WriteLine(success ? "Succès !" : "Utilisateur non trouvé.");
        }

        public void DeleteUser(int id)
        {
            var success = _repository.Delete(id);
            Console.WriteLine(success ? "Supprimé !" : "Erreur.");
        }
    }
}
