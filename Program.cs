using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("\t =================");
        Console.WriteLine("\t   login Screen  ");
        Console.WriteLine("\t =================");
        Console.WriteLine("enter username:");
        string username = Console.ReadLine();
        Console.WriteLine("enter password:");
        string password = Console.ReadLine();
        if (username == "admin" && password == "admin")
        {
            Console.WriteLine("welcome admin");
        }
        else
        {
            Console.WriteLine("invalid username or password");
        }
    }
}
