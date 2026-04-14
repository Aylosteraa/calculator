public static class Solution
{
    public static IList<char> HowToUseCharSequenceGenerator(int count, char previous, char current)
    {
        ISequenceGenerator<char> generator = new CharSequenceGenerator(previous, current);

        var sequence = new List<char> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }

    public static IList<int> HowToUseIntegerSequenceGenerator(int count, int previous, int current)
    {
        ISequenceGenerator<int> generator = new IntegerSequenceGenerator(previous, current);

        var sequence = new List<int> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }

    public static IList<int> HowToUseFibonacciSequenceGenerator(int count, int previous, int current)
    {
        ISequenceGenerator<int> generator = new FibonacciSequenceGenerator(previous, current);

        var sequence = new List<int> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }

    public static IList<double> HowToUseDoubleSequenceGenerator(int count, double previous, double current)
    {
        ISequenceGenerator<double> generator = new DoubleSequenceGenerator(previous, current);

        var sequence = new List<double> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }

    public static IList<T> HowToUseDelegateSequenceGenerator<T>(int count, T previous, T current, Func<T, T, T> nextFunc)
    {
        ISequenceGenerator<T> generator = new DelegateSequenceGenerator<T>(previous, current, nextFunc);

        var sequence = new List<T> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }
}

public interface ISequenceGenerator<T>
{
    T Previous { get; }
    T Current { get; }
    T Next { get; }
}

public abstract class SequenceGenerator<T> : ISequenceGenerator<T>
{
    public T Previous { get; protected set; }
    public T Current { get; protected set; }

    public int Count { get; private set; }

    protected SequenceGenerator(T previous, T current)
    {
        Previous = previous;
        Current = current;
        Count = 2;
    }

    public T Next
    {
        get
        {
            Count++;
            return GetNext();
        }
    }

    protected abstract T GetNext();
}

public class CharSequenceGenerator : SequenceGenerator<char>
{
    public CharSequenceGenerator(char previous, char current)
        : base(previous, current)
    {
    }

    protected override char GetNext()
    {
        int a = Previous - 'A';
        int b = Current - 'A';

        int nextIndex = (a + b) % 26;
        char next = (char)(nextIndex + 'A');

        Previous = Current;
        Current = next;

        return next;
    }
}

public class IntegerSequenceGenerator : SequenceGenerator<int>
{
    public IntegerSequenceGenerator(int previous, int current)
        : base(previous, current)
    {
    }

    protected override int GetNext()
    {
        int next = 6 * Current - 8 * Previous;

        Previous = Current;
        Current = next;

        return next;
    }
}

public class DelegateSequenceGenerator<T> : SequenceGenerator<T>
{
    private readonly Func<T, T, T> _nextFunc;

    public DelegateSequenceGenerator(T previous, T current, Func<T, T, T> nextFunc)
        : base(previous, current)
    {
        _nextFunc = nextFunc;
    }

    protected override T GetNext()
    {
        T next = _nextFunc(Previous, Current);

        Previous = Current;
        Current = next;

        return next;
    }
}

public class DoubleSequenceGenerator : SequenceGenerator<double>
{
    public DoubleSequenceGenerator(double previous, double current)
        : base(previous, current)
    {
    }

    protected override double GetNext()
    {
        double next = Current + Previous / Current;

        Previous = Current;
        Current = next;

        return next;
    }
}

public class FibonacciSequenceGenerator : SequenceGenerator<int>
{
    public FibonacciSequenceGenerator(int previous, int current)
        : base(previous, current)
    {
    }

    protected override int GetNext()
    {
        int next = Previous + Current;

        Previous = Current;
        Current = next;

        return next;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Integer:");
        Console.WriteLine(string.Join(", ", Solution.HowToUseIntegerSequenceGenerator(10, 1, 2)));

        Console.WriteLine("\nFibonacci:");
        Console.WriteLine(string.Join(", ", Solution.HowToUseFibonacciSequenceGenerator(10, 0, 1)));

        Console.WriteLine("\nDouble:");
        Console.WriteLine(string.Join(", ", Solution.HowToUseDoubleSequenceGenerator(10, 1.0, 2.0)));

        Console.WriteLine("\nChar:");
        Console.WriteLine(string.Join(", ", Solution.HowToUseCharSequenceGenerator(10, 'A', 'B')));

        Console.WriteLine("\nDelegate (Fibonacci):");
        Console.WriteLine(string.Join(", ", Solution.HowToUseDelegateSequenceGenerator(10, 0, 1, (a, b) => a + b)));
    }
}

