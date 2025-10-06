namespace ListBooks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Bok> boks = new List<Bok>();

            boks.Add(new Bok("Bozhidar Ivanov", "Vad gör han med sitt liv", 2025));
            boks.Add(new Bok("Nemo M", "Bra lärare",2024));
            boks.Add(new Bok("Haval Jalal","Väger till programering",2025));

            foreach (Bok bok in boks) 
            {
                Console.WriteLine("Årets bästsäljare");
                bok.ShowInfo();
            }
        }
    }
}
