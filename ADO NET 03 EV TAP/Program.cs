
using ADO_NET_03_EV_TAP;
using System;
using System.Linq;


using UsersDbContext db = new();
while (true)
{
    Console.Clear();
    Console.WriteLine("1. Sign Up");
    Console.WriteLine("2. Sign In");
    Console.WriteLine("3. Exit");
    Console.Write("Choose: ");
    string choice = Console.ReadLine();
    Console.Clear();
    if (choice == "1")
    {
        var user = new User();
        Console.Write("UserName: ");
        user.UserName = Console.ReadLine();
        Console.Write("Password: ");
        user.Password = Console.ReadLine();
        Console.Write("First Name: ");
        user.FirstName = Console.ReadLine();
        Console.Write("Last Name: ");
        user.LastName = Console.ReadLine();
        Console.Write("Age: ");
        user.Age = int.Parse(Console.ReadLine());
        Console.Write("Gender (1 = Male, 0 = Female): ");
        user.Gender = Console.ReadLine() == "1";

        db.Users.Add(user);
        db.SaveChanges();

        Console.WriteLine("Sign Up successful!");
    }
    else if (choice == "2")
    {
        Console.Write("UserName: ");
        string username = Console.ReadLine();
        Console.Write("Password: ");
        string password = Console.ReadLine();

        var user = db.Users.FirstOrDefault(u => u.UserName == username && u.Password == password);

        if (user != null)
            Console.WriteLine($"Welcome {user.FirstName} {user.LastName}!");
        else
            Console.WriteLine("Invalid login!");
    }
    else if (choice == "3")
    {
        Console.WriteLine("The program is terminated....");
        Thread.Sleep(600);
        break;
    }
}