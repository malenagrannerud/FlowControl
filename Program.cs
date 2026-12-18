using System;

public class Program {
    public static void Main() {
        
        bool loop = true;

        do {
            Console.WriteLine("Welcome. Enter a number to navigate: ");
            Console.WriteLine("[ 0 ] - Exit program ");
            Console.WriteLine("[ 1 ] - Check discount");
            Console.WriteLine("[ 2 ] - Repeat X 10 ");

            string input = Console.ReadLine();

            switch (input)
            {
                case "0":
                    Console.WriteLine("Exiting program");
                    loop = false;
                    break;

                case "1":
                    price();
                    break;

                case "2":
                    break;

                case "3":
                    splitSentence();
                    break;

                case "4":
                    break;

                default:
                    Console.WriteLine("Enter a correct input ");
                    break;
            }
        }
        while (loop);
    }

    public static void price()
    {
    }

    public static void splitSentence()
    {
    }
}
