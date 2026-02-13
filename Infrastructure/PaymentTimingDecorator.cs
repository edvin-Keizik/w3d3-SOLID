using SOLID.Contracts;
using System.Diagnostics;

public class PaymentTimingDecorator : IPaymentStrategy
{
    private readonly IPaymentStrategy _innerStrategy;

    public PaymentTimingDecorator(IPaymentStrategy innerStrategy)
    {
        _innerStrategy = innerStrategy;
    }

    public void ProcessPayment(ILogger logger, decimal amount)
    {
        var watch = Stopwatch.StartNew();

        _innerStrategy.ProcessPayment(logger, amount);

        watch.Stop();
        logger.Log($"[TIMER] Payment took {watch.ElapsedMilliseconds}ms");
    }
}