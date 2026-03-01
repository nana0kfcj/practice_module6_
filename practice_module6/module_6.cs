//паттерн стратегия

public class TripData
{
    public double Distance;
    public int Passengers;
    public bool IsBusiness;
    public bool HasDiscount;
}

public interface ICostCalculationStrategy
{
    double Calculate(TripData d);
}

public class TrainTravel : ICostCalculationStrategy
{
    public double Calculate(TripData d) => d.Distance * 20 * d.Passengers * (d.HasDiscount ? 0.9 : 1);
}

public class PlaneTravel : ICostCalculationStrategy
{
    public double Calculate(TripData d)
    {
        double price = d.Distance * 50 * d.Passengers;
        return d.IsBusiness ? price * 2 : price;
    }
}

public class BusTravel : ICostCalculationStrategy
{
    public double Calculate(TripData d) => d.Distance * 10 * d.Passengers;
}

// 4. Контекст (управляет выбором стратегии)
public class TravelBookingContext
{
    private ICostCalculationStrategy _strategy;

    public void SetStrategy(ICostCalculationStrategy s) => _strategy = s;

    public void ShowCost(TripData d)
    {
        if (_strategy != null)
            Console.WriteLine("Стоимость: " + _strategy.Calculate(d));
    }
}





//патерн наблюдатель
public interface IObserver
{
    void Update(string stock, decimal price);
}


public class StockExchange
{

    private var _obs = new Dictionary<string, List<IObserver>>();

    public void Subscribe(string stock, IObserver o)
    {
        if (!_obs.ContainsKey(stock)) _obs[stock] = new List<IObserver>();
        _obs[stock].Add(o);
    }

    public void SetPrice(string stock, decimal price)
    {
        Console.WriteLine($"--- {stock}: {price} ---");
        if (_obs.ContainsKey(stock))
            _obs[stock].ForEach(o => o.Update(stock, price));
    }
}

public class Trader : IObserver
{
    public void Update(string s, decimal p) => Console.WriteLine($"Трейдер: {s} стал {p}");
}

public class Robot : IObserver
{
    public void Update(string s, decimal p)
    {
        if (p < 100) Console.WriteLine($"Робот: Купил {s}");
    }
}

