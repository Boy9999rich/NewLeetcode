namespace NewLeetcode;

public abstract class MoneyHandler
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
