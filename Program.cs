namespace UserClassTask;

internal class Program
{
  static void Main(string[] args)
    {
     User[] users = new User[3];

   for (int i = 0; i < users.Length; i++)
     {
     Console.WriteLine($" {i + 1}. User information: ");
     Console.Write("Fullname: "); 
     string fullname = Console.ReadLine();

    Console.Write("Email: ");
      string email = Console.ReadLine();
        string password;
      User tempUser;

            // Şifrəni yoxlayriq
            while (true)
            {
                Console.Write("Password: ");
                password = Console.ReadLine();

                tempUser = new User(email, password);

                if (tempUser.PasswordChecker(password))
                    break;
                else
                    Console.WriteLine("Try again:");
            }

            tempUser.Fullname = fullname;
            users[i] = tempUser;

            Console.WriteLine("user added");
        }

        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine(" Menu");
            Console.WriteLine("1. Show all users");
            Console.WriteLine("2. Get info by id");
            Console.WriteLine("0. Quit");
            Console.Write("Seçiminiz: ");

            string input = Console.ReadLine();

            switch (choice)
            {
                case 1:
                    Console.WriteLine("All users");
                    foreach (var user in users)
                        Console.WriteLine(user.GetInfo());
                    break;

                case 2:
                    Console.Write("Enter the id: ");
                    string idInput = Console.ReadLine();

                    if (int.TryParse(idInput, out int id))
                    {
                        bool found = false;

                        foreach (var user in users)
                        {
                            if (user.Id == id)
                            {
                                Console.WriteLine(user.GetInfo());
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                            Console.WriteLine("Bu user tapılmadı.");
                    }
                    else
                    {
                        Console.WriteLine("Yanlış ID ");
                    }
                    break;

                case 0:
                    Console.WriteLine("Proqram finished");
                    break;

                default:
                    Console.WriteLine("Wrong choice");
                    break;
            }
        }
    }
}
