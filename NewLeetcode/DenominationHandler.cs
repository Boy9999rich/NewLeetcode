namespace NewLeetcode;

public class DenominationHandler : MoneyHandler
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
