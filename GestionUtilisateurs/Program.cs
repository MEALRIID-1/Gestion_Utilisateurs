using GestionUtilisateurs.controllers;
using GestionUtilisateurs.repository;


// Initialisation
IUserRepository repo = new InMemoryUserRepository();
UserController controller = new UserController(repo);

bool exit = false;
Console.WriteLine("\n************************************************************************************************************");
Console.WriteLine("\n                                           GESTION UTILISATEUR");
Console.WriteLine("\n                                 Réalisé par MESS ALIMETA Rivaldo Idriss ");
Console.WriteLine("\n                                           LIPRO GL LOGBESSOU");
Console.WriteLine("\n************************************************************************************************************");
while (!exit)
{
    Console.WriteLine("\n1. Lister | 2. Ajouter | 3. Modifier | 4. Supprimer | 5. Quitter");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            controller.DisplayAllUsers();
            break;
        case "2":
            Console.Write("Nom: "); string n = Console.ReadLine()!;
            Console.Write("Email: "); string e = Console.ReadLine()!;
            controller.CreateUser(n, e);
            break;
        case "3":
            Console.Write("ID: "); int idU = int.Parse(Console.ReadLine()!);
            Console.Write("Nom: "); string nu = Console.ReadLine()!;
            Console.Write("Email: "); string eu = Console.ReadLine()!;
            controller.UpdateUser(idU, nu, eu);
            break;
        case "4":
            Console.Write("ID à supprimer: "); int idD = int.Parse(Console.ReadLine()!);
            controller.DeleteUser(idD);
            break;
        case "5":
            exit = true;
            break;
    }
}