using System;

public class Program
{
    public static void Main()
    {
        bool loop = true;

        do {
            Console.WriteLine("\n\nEnter a nr ");
            Console.WriteLine("[0] - Exit program ");
            Console.WriteLine("[1] - Check discount");
			Console.WriteLine("[2] - Check group discount");
            Console.WriteLine("[3] - Repeat X 10 ");
			Console.WriteLine("[4] - Split ");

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
                    PrintTimesTen(); 
                    break;

                case "4":
					SplitASentence();
                    break;

                default:
                    Console.WriteLine("Enter a correct input: [0], [1], [2], [3] or [4] ");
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
		int inputAge = int.Parse(Console.ReadLine());
		
		if ( inputAge < 19 ) 
			Console.Write("Ungdomspris: 80 kr" );
		else if ( inputAge > 64) 
			Console.Write("Pensionärspris: 90 kr ");
		else 
			Console.Write("Standardpris: 120 kr" );
    }
	
	public static void PrintGroupPrice(){
		
		Console.Write("Enter group size: ");
		int size = int.Parse(Console.ReadLine());
		
		int totalCost = 0; 
		
		for (int i = 1; i < size + 1; i++){
			Console.Write( $"Enter age for person nr {i}: ");
			int age = int.Parse(Console.ReadLine());
			
			totalCost = totalCost + PriceCalculator(age); 
		}
		Console.WriteLine( $"Nr of persons: {size}" );
		Console.WriteLine( $"Total cost: {totalCost}" );
	}
	
	public static void PrintTimesTen(){
		Console.Write("Enter a string: ");
		
		string input = Console.ReadLine(); 
		
		for (int i = 0; i < 10; i++){
			Console.Write(input); 	
		}
    }
	
	
    public static void SplitASentence(){
		

    }
	
	
	public static void PrintASplitSentence(){
		Console.Write("Enter a sentence: ");
		
		
		var input = Console.ReadLine(); 
		
		
		
    }
}
