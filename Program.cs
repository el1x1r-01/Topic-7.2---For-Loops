namespace Topic_7._2___For_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Type a message, and I'll display it five times.");
            Console.WriteLine();
            Console.WriteLine("Message: ");
            string message = Console.ReadLine();

            Console.WriteLine();
            for (int i = 1; i <= 5; i = i + 1)
            {
                Console.WriteLine(i + ". " + message);
            }

            Console.WriteLine();
            for (int i = 2; i <= 10; i = i + 2)
            {
                Console.WriteLine(i + ". " + message);
            }

            //"i = i + 1" adds 1 to the "i" integer. Without it, "i" never reaches 5, and therefore the loop never closes.
            //"i <= 5;" tells the loop when to close, in this case, when "i" = 5. This can also be a variable instead of a set number.
            //"int i = 1" creates our "i" integer, and assigns it a starting value (1).

            //Programming task 1

            Console.WriteLine();

            for (int i = 1; i <= 10; i = i + 1)
            {
                Console.WriteLine(i + ". Tacos are delicious");
            }

            //Programming task 2

            Console.WriteLine();

            int count;

            Console.WriteLine("What do you want me to count to?");
            int.TryParse(Console.ReadLine(), out count);
            Console.WriteLine();

            for (int i = 0; i <= count; i = i + 1)
            {
                Console.Write(i + " ");
            }

            //Programming task 3

            int countFrom, countTo, countBy;

            Console.WriteLine();
            Console.WriteLine();

            Console.Write("Count from: \t");
            int.TryParse(Console.ReadLine(), out countFrom);
            Console.Write("Count to: \t");
            int.TryParse(Console.ReadLine(), out countTo);
            Console.Write("Count by: \t");
            int.TryParse(Console.ReadLine(), out countBy);

            Console.WriteLine();

            if (countFrom < 0 | countTo < 0 | countBy < 0)
            {
                Console.WriteLine("One or more of the numbers you entered were invalid.");
            }
            else
            {
                for (int i = countFrom; i <= countTo; i = i + countBy)
                {
                    Console.Write(i + " ");
                }
            }

                //Leave this at the end
                Console.ReadLine();
        }
    }
}
