using System;
namespace CSharpCourse
{
    class Program
    {
        static void Main()
        {
            string username;
            string role;
            bool isAuthenticated;
            bool has2FA;
            int accessLevel;
            bool accessGranted;
            

            System.Console.WriteLine("+=+=+= ACCESS CONTROL SYSTEM +=+=+=+\n ");
            System.Console.WriteLine("Введите имя пользователя: ");
            username = Console.ReadLine() ?? "";
            System.Console.WriteLine("Введите свою роль: ");
            role = Console.ReadLine() ?? "";
            System.Console.WriteLine("Пройдена ли аутентификация? (true/false) ");
            isAuthenticated = Convert.ToBoolean(Console.ReadLine());
            System.Console.WriteLine("Пройдена ли 2FA аутентификация? (true/false) ");
            has2FA = Convert.ToBoolean(Console.ReadLine());


            switch (role)
            {
                case "guest":
                accessLevel = 0;
                break;

                case "user":
                accessLevel = 1;
                break;

                case "moderator":
                accessLevel = 2;
                break;

                case "admin":
                accessLevel = 3;
                break;

                default:
                accessLevel =- 1;
                break;
            }

            if (accessLevel == -1)
            {
                accessGranted = false;
            }
            else if (!isAuthenticated)
            {
                accessGranted = false;
            }
            else if (role == "admin" && !has2FA)
            {
                accessGranted = false;
            }
            else
            {
                accessGranted = true;
            }

        
            if (accessGranted)
            {
                System.Console.WriteLine("+=+=+= ACCESS GRANTED +=+=+=+=\n +=+= WELCOME +=+=+=+=+");
            }
            else
            {
                System.Console.WriteLine("-=-=-=-= ACCESS DENIED -=-=-=-");
            }



            
            
        }
    }
}