using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public class User
	{
        
        public string username
        {
            get { return username; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    username = value;
                else
                    Console.WriteLine("Username не может быть пустым!");
            }
        }
        public int age
        {
            get { return age; }
            set
            {
                if (value >= 0)
                    age = value;
                else
                    Console.WriteLine("Vozrast ne mojet bit otricatelnim");
            }
        }
		public string password
        {
            get { return password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("parol ne mojet bit pustim");
                    return;
                }
                if (value.Length < 8)
                {
                    Console.WriteLine("doljno bit kak min 8 simvolov");
                    return;
                }
                if (!HasUpperLetter(value))
                {
                    Console.WriteLine("Parol doljen soderjat xotya bi odnu zaqlavnuyu bukvu");
                    return;
                }
                if (!HasDigit(value))
                {
                    Console.WriteLine("Parol doljen xotya bi odnu cifru");
                    return;
                }
                password = value;
                
            }
        }

        public User(string username,string password)
        {
            username = username;
            password = password;
        }

        public User(string username, string password, int age)
        {
            username = username;
            password = password;
            age = age;
        }

        public bool HasUpperLetter(string text)
        {
            foreach(char ch in text)
            {
                if (Char.IsUpper(ch))
                    return true;
            }
            return false;
        }
        public bool HasDigit(string text)
        {
            foreach(char ch in text)
            {
                if (Char.IsDigit(ch))
                    return true;
            }
            return false;
        }
    }
}

