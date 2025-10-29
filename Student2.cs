using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public class Student2
	{
		private string _fullName;
		private string _groupNo;
		private int _age;

        public Student2(string fullName, string groupNo, int age)
        {
            _fullName = fullName;
            _groupNo = groupNo;
            _age = age;
        }

        public string FullName
		{
			get { return _fullName; }
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{

					Console.WriteLine("Ne mojet bit pustim,poprobuyte eshe raz");
					return;
				}
				var parts = value.Split(' ');
				if(parts.Length != 2)
				{
					Console.WriteLine("Fullname formate doljno bit 'Imya Familie");
					return;
				}
				_fullName = value;
			}
		}
		public string GroupNo
		{
			get { return _groupNo; }
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					Console.WriteLine("ne mojet bit pustim");
					return;
				}
				if(value.Length!=4 || !char.IsUpper(value[0]) || !char.IsDigit(value[1]) || !char.IsDigit(value[2]) || !char.IsDigit(value[3]))
				{
					Console.WriteLine("ne pravilno");
					return;
				}
				_groupNo = value;
			}
		}
		public int Age
		{
			get { return _age; }
			set
			{
				if(value < 0)
				{
					Console.WriteLine("vozrast ne mojet bit otricatelnim");
					return;
				}
				_age = value;
			}
		}
	}
}

