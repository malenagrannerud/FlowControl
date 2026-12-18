using System;

public class Program
{
    public static void Main()
    {
        bool loop = true;

        do {
            Console.WriteLine("\nEnter a number to navigate: ");
            Console.WriteLine("[0] - Exit program ");
            Console.WriteLine("[1] - Check discount");
            Console.WriteLine("[2] - Repeat X 10 ");

            string input = Console.ReadLine();

            switch (input) {
                case "0":
                    Console.Write("Exiting...  ");
                    loop = false;
                    break;

                case "1":
                    PrintPrice();
                    break;

                case "2":
					PrintGroupPrice(); 
                    break;

                case "3":
                    splitSentence();
                    break;

                case "4":
                    break;

                default:
                    Console.WriteLine("Enter a correct input: [0] [1]  or [2]  ");
                    break;
            }
        }
        while (loop);
		Console.Write("  ... bye");
    }

    public static int PriceCalculator(int inputAge){
		if (inputAge < 19 ) return 80; 
		else if ( inputAge > 64) return 90;  
		else return 120; 
    }
	
	
	public static void PrintPrice(){
		Console.Write("Enter age: ");
		int input = int.Parse(Console.ReadLine());
		
		Console.Write("Enter age: ", PriceCalculator(input) );
    }
	
	public static void PrintGroupPrice(){
		
		Console.Write("Enter nr of persons: ");
		int nrPersons = int.Parse(Console.ReadLine());
		
		int totalPrice = 0; 
		
		
		Console.Write("Enter age for person nr: ");
		for (int i = 1; i < nrPersons + 1; i++){
			Console.Write(" ", i ,": ");
			int age = int.Parse(Console.ReadLine());
			
			totalPrice = totalPrice + PriceCalculator(age); 
		}
	}
	
	
    public static void splitSentence(){
    }
}
