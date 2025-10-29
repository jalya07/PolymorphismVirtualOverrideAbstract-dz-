namespace PolymorphismVirtualOverrideAbstract1;

class Program
{
    static void Main(string[] args)
    {
        //    DoctorService doctorService = new DoctorService();
        //    doctorService.AddDoctor(new Doctor("Ali Mammadov", 45, "ali@gmail.com", "Baku"));
        //    doctorService.AddDoctor(new Doctor("Leyla Huseynova", 32, "leyla@gmail.com", "Ganja"));
        //    doctorService.AddDoctor(new Doctor("Ayhan Suleymanov", 29, "ayhan@gmail.com", "Quba"));
        //    doctorService.AddDoctor(new Doctor("Murad Hesenov", 52, "murad@gmail.com", "Baku"));

        //    doctorService.GetAll();
        //    Console.WriteLine("\nEnter name to search:");
        //    string name = Console.ReadLine();
        //    if (!string.IsNullOrEmpty(name))
        //    {
        //        doctorService.SearchByFullName(name);
        //    }
        //    else
        //    {
        //        Console.WriteLine("Name cannot be empty!");
        //    }
        //    doctorService.SortByAge();
        //    doctorService.GetAverageByAge();


        //Calculation calculation = new Calculation();
        //calculation.Calculator();

        //User user = new User("Jalya", "Hesenli07", 19);
        //Console.WriteLine("POLZOVATEL SOZDAN!");

        ////Person person = new Person("Jalya","Hesenli",18);
        //Student1 student1 = new Student1("Hesen", "hesenov", 19, 92);
        //Console.WriteLine($"{student1.Name} {student1.Surname} - {student1.Age} age - {student1.Point} point");

        //Student2 student2 = new Student2("Anar Melikov","The Bests",19);
        ////Console.WriteLine($"Fullname: {student2.FullName } | GroupNo: {student2 .GroupNo } | Age: {student2.Age }");
        //Shape c = new Circle(5);
        //Console.WriteLine("Circle area = " + c.CalculateArea());

        //Shape r = new Rectangle(4, 6);
        //Console.WriteLine("Rectangle area = " + r.CalculateArea());
        ProductService market = new ProductService(10);

        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Dobav product ");
            Console.WriteLine("2. Proday product ");
            Console.WriteLine("3. Prover producti");
            Console.WriteLine("4. Vixod");
            Console.Write("Sdelayte vibori: ");

            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Nazvanie: ");
                    string name = Console.ReadLine();

                    Console.Write("Cena: ");
                    double price = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Kolicestvo: ");
                    int count = Convert.ToInt32(Console.ReadLine());

                    Product newProduct = new Product(name, price, count);
                    market.AddProduct(newProduct);
                    break;

                case "2":
                    Console.Write("Nazvanie producta kotoriy xotite prodat: ");
                    string sellName = Console.ReadLine();
                    market.SellProduct(sellName);
                    break;

                case "3":
                    market.ShowProducts();
                    break;

                case "4":
                    Console.WriteLine("Proqrama zakoncilas");
                    return;

                default:
                    Console.WriteLine("Nepravilniy vibor");
                    break;
            }
        }
    }
}


