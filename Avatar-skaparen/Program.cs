namespace Avatar_skaparen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Avatar spelGubbe1  = new Avatar();
            Console.WriteLine("Välkommen, skapa en spelgubbe!");
            Console.Write("Vad har din avatar för namn? ");
            spelGubbe1.Name = Console.ReadLine();
            Console.Write("Vad har du för klass (t.ex. Magiker/Warrior)? ");
            spelGubbe1.PlayerClass = Console.ReadLine();
            Console.Write("Vad har du för level? ");
            if (int.TryParse(Console.ReadLine(), out int level))
            {
                spelGubbe1.Level = level;
            }
            else
            {
                Console.WriteLine("Du måste sätta en nivå genom att skriva ett heltal.");
            }


                Console.WriteLine($"Avatar: {spelGubbe1.Name} ({spelGubbe1.PlayerClass}), Level {spelGubbe1.Level}");

            Console.ReadKey();

        }
    }
}
