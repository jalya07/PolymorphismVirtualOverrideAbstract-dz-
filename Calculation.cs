using System;
namespace PolymorphismVirtualOverrideAbstract1
{
	public class Calculation
	{
		public void Calculator()
		{
			Console.WriteLine("Vvedite pervoe cislo:");
			string firstNumber = Console.ReadLine();
			Console.WriteLine("Vvedite vtoroe cislo:");
			string secondNumber = Console.ReadLine();
			Console.WriteLine("Vvedite znak:");
			string operation = Console.ReadLine();

			double num1, num2;
			if (!double.TryParse(firstNumber, out num1) || !double.TryParse(secondNumber, out num2))
			{
				Console.WriteLine("Vvedite pravilnoe cislo");
				return;
			}
			if (operation != "+" && operation != "-" && operation != "*" && operation != "/")
			{
				Console.WriteLine("Vvedite znak pravilno");
				return;
			}
			double result = 0;
			switch (operation)
			{
				case "+":
					result = num1 + num2;
					break;
				case "-":
					if (num1 > num2)
					{
						result = num1 - num2;
						break;
					}
					else
					{
						result = num2 - num1;
						break;
					}
				case "*":
					result = num1 * num2;
					break;
				case "/":
					result = num1 / num2;
					break;
			}
			Console.WriteLine($"Result:{num1} {operation} {num2}= {result}");
		}
	}
}

