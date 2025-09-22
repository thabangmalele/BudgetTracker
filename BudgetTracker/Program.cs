using Microsoft.VisualBasic.FileIO;

internal class Program
{
    private static void Main(string[] args)
    {
        
        bool running = true;

        while (running)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("========= FINANCE TRACKER =========");
            Console.WriteLine("1. Append Spendings");
            Console.WriteLine("2. View Spendings");
            Console.WriteLine("3. Exit App");

            Console.ResetColor();

            string input = Console.ReadLine();

            if (input.Equals("1"))
            {
                Console.WriteLine("========= APPENDING =========");
                Console.Write("Cost: R ");
                string amountStr = Console.ReadLine();

                Console.Write("Descripton: ");
                string description = Console.ReadLine();

                int amount = int.Parse(amountStr);

                Spending spending = new Spending(amount, description);

                string paragraph = ($"[{spending.TimeStamp}]|Amount: R{spending.Amount}|Description: {spending.Description}");

                Console.WriteLine(paragraph);

                File.AppendAllText("spendings.txt", paragraph + Environment.NewLine);
            }
            else if (input.Equals("2"))
            {
                Console.WriteLine("========= ALL SPENDINGS =========");
                string[] lines = File.ReadAllLines("spendings.txt");

                foreach (string line in lines) 
                {
                    Console.WriteLine(line);
                }
            }
            else if (input.Equals("3"))
            {
                Console.WriteLine("Goodbye.");
                running = false;
            }
        }
    }
}