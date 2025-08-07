namespace NewLeetcode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int amount = 7888;
            Console.WriteLine($"{amount} =>");

            
            MoneyHandler h100 = new DenominationHandler(100);
            MoneyHandler h50 = new DenominationHandler(50);
            MoneyHandler h10 = new DenominationHandler(10);
            MoneyHandler h5 = new DenominationHandler(5);
            MoneyHandler h1 = new DenominationHandler(1);

            h100.SetNext(h50);
            h50.SetNext(h10);
            h10.SetNext(h5);
            h5.SetNext(h1);

            h100.Handle(amount);

        }

    }


}
