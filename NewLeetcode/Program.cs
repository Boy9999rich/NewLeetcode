namespace NewLeetcode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int amount = 7888;
            Console.WriteLine($"{amount} =>");

            // Handlerlar yaratish
            MoneyHandler h100 = new DenominationHandler(100);
            MoneyHandler h50 = new DenominationHandler(50);
            MoneyHandler h10 = new DenominationHandler(10);
            MoneyHandler h5 = new DenominationHandler(5);
            MoneyHandler h1 = new DenominationHandler(1);

            // Chain hosil qilish
            h100.SetNext(h50);
            h50.SetNext(h10);
            h10.SetNext(h5);
            h5.SetNext(h1);

            // Zanjirga birinchi handler orqali start berish
            h100.Handle(amount);


            //int num = 7800;
            //int[] denominations = { 100, 50, 10, 5, 1 };

            //Dictionary<int, int> result = GetDenominationBreakdown(num, denominations);

            //Console.WriteLine($"{num} =>");
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Key} => {item.Value}");
            //}
        }

        abstract class MoneyHandler
        {
            protected MoneyHandler? next;

            public void SetNext(MoneyHandler nextHandler)
            {
                next = nextHandler;
            }

            public void Handle(int amount)
            {
                amount = Process(amount);
                if (next != null && amount > 0)
                {
                    next.Handle(amount);
                }
            }

            protected abstract int Process(int amount);
        }

        class DenominationHandler : MoneyHandler
        {
            private readonly int denomination;

            public DenominationHandler(int denomination)
            {
                this.denomination = denomination;
            }

            protected override int Process(int amount)
            {
                int count = amount / denomination;
                if (count > 0)
                {
                    Console.WriteLine($"{denomination} => {count}");
                }
                return amount % denomination;
            }
        }


        //static Dictionary<int, int> GetDenominationBreakdown(int amount, int[] denominations)
        //{
        //    Dictionary<int, int> breakdown = new Dictionary<int, int>();
        //    foreach (int denom in denominations)
        //    {
        //        int count = amount / denom;
        //        breakdown[denom] = count;
        //        amount %= denom;
        //    }
        //    return breakdown;
        //}



    }


}
