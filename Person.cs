using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public class Person
	{
        private string _name;
        private string _surname;
        private int _age;

        public Person(string name, int age)
        {
            _name = name;
            _age = age;
        }

        public Person(string name, string surname, int age)
        {
            _name = name;
            _surname = surname;
            _age = age;
        }

        public string Name
        {
            get { return _name; }
            set {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Imya ne mojet bit pustim!");
                    return;
                }
                if (!Char.IsUpper(value[0]))
                {
                    Console.WriteLine("Imya nacinaetsa na zaqlavnuyu bukvu");
                    return;
                }
                if(value.Length <3 || value.Length > 30)
                {
                    Console.WriteLine("Imya doljno bit ot 3 do 30 simvolov");
                    return;
                }
                _name = value;

                }
        }
		public string Surname
        {
            get { return _surname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Familiya ne mojet biе pustoy");
                    return;
                }
                if (!Char.IsUpper(value[0]))
                {
                    Console.WriteLine("Familiya nacinaetsa s zaqlavnoy bukvoy");
                    return;
                }
                if (value.Length < 3 || value.Length > 35)
                {
                    Console.WriteLine("Familie doljno bit ot 3 do 35 simvolov");
                    return;
                }
                _surname = value;

            }
        }
        public int Age
        {
            get { return _age; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Vozrast ne mojet bit otricatelnim");
                    return;
                }
                _age = value;
            }
        }
	}
}

