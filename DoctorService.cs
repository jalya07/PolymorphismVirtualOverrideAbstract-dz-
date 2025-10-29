using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public class DoctorService
	{
		public Doctor[] doctors = new Doctor[0];
		public void AddDoctor(Doctor doctor)
		{
			Array.Resize(ref doctors, doctors.Length + 1);
			doctors[doctors.Length - 1] = doctor;
		}
        public void GetAll()
		{
			Console.WriteLine("All doctors:");
			foreach(Doctor d in doctors)
			{
				d.Info();
			}
		}
		public void SearchByFullName(string name)
		{
			Console.WriteLine($"\n Search result for {name}:");
			bool found = false;
			foreach(Doctor d in doctors)
			{
				if (d.fullName.ToLower().Contains(name.ToLower()))
				{
					d.Info();
					found = true;
				}
				if(!found)
					Console.WriteLine("No doctor found with that name");
			}
		}
		public void SortByAge()
		{
			for(int i = 0; i < doctors.Length; i++)
			{
				for(int j = 0; j < doctors.Length-1;j++)
				{
					if (doctors[j].age > doctors[j+1].age)
					{
						Doctor temp = doctors[j];
						doctors[i] = doctors[j+1];
						doctors[j+1] = temp;
					}
				}
			}
			Console.WriteLine("\nDoctors sorted by age:");
			foreach(Doctor d in doctors)
			{
				d.InfoSort();
			}
		}
		public void GetAverageByAge()
		{
			if (doctors.Length == 0)
			{
				Console.WriteLine("No doctors to calculate average age.");
				return;
			}
			int total = 0;
			for(int i = 0; i < doctors.Length; i++)
			{
				total += doctors[i].age;

			}
			double average = (double)total / doctors.Length;
			Console.WriteLine($"\nAverage age:{average}");
		}

	}
}

