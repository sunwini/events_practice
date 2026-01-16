namespace events_practice
{
    public delegate void TradeDelegate(double course);
    class Trader
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double Balance_UAH { get; set; }
        public double Balance_USD { get; set; }

        public void MyMove(double course)
        {
            if (course > 40)
            {
                Console.WriteLine("I'm buying 100 USD.");
                Balance_USD += 100;
                Balance_UAH -= 100 * course;
            }
            else if (course < 36)
            {
                Console.WriteLine("I'm selling 100 USD.");
                Balance_USD -= 100;
                Balance_UAH += 100 * course;
            }
            else
                Console.WriteLine("I'm gonna wait.");


        }
    }
    class Exchange
    {
        static Random random = new Random();
        public double Course { get; set; }

        public event TradeDelegate TradeDelegate;
        public void GenerateCourse()
        {
            Course = random.Next(35, 45) + random.NextDouble();
            
        }

        public void CallTraders()
        {
            GenerateCourse();
            TradeDelegate?.Invoke(Course);
        }

    }
    internal class Program
    {
        

        static void Main(string[] args)
        {
            List<Trader> list = new List<Trader>()
            {
                new Trader
                {
                    FirstName = "Mukola",
                    LastName = "Oliunuk",
                    Balance_UAH = 5000,
                    Balance_USD = 0
                },
                 new Trader

                 {
                    FirstName = "Olga",
                    LastName = "Ivanchuk",
                    Balance_UAH = 6000,
                    Balance_USD = 0
                 },
                  new Trader
                  {
                    FirstName = "Oleg",
                    LastName = "Muronchuk",
                    Balance_UAH = 2000,
                    Balance_USD = 0,
                  },
                   new Trader
                   {
                    FirstName = "Ira",
                    LastName = "Oliunuk",
                    Balance_UAH = 8000,
                    Balance_USD = 0,
                   },
                    new Trader
                    {
                    FirstName = "Petro",
                    LastName = "Oliunuk",
                    Balance_UAH = 9000,
                    Balance_USD = 0,
                    }
            };

            Exchange e = new Exchange();
            foreach (Trader t in list)
            {
                e.TradeDelegate += t.MyMove;
            }

            e.CallTraders();
            


        }
    }
}
