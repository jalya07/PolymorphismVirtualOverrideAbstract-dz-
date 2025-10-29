using System;
using System.Net;

namespace PolymorphismVirtualOverrideAbstract1
{
	public class Doctor
	{
		public string fullName;
		public int age;
		public string email;
		public string address;

        public Doctor(string fullName, int age, string email, string address)
        {
            this.fullName = fullName;
            this.age = age;
            this.email = email;
            this.address = address;
        }

        public void Info()
        {
			Console.WriteLine($"Name: {fullName}, Age: {age}, Email: {email}, Address: {address}");
		}
        public void InfoSort()
        {
            Console.WriteLine($"Name: {fullName},Age:{age}");
        }
	}
}

