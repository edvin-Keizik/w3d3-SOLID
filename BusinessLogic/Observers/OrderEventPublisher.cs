using SOLID.Contracts;

namespace SOLID.BusinessLogic.Observers
{
    public class OrderEventPublisher : IOrderEventPublisher
    {
        private readonly List<IOrderObserver> _observers = new List<IOrderObserver>();

        public void Subscribe(IOrderObserver observer) => _observers.Add(observer);

        public void Notify(Order order, ILogger logger)
        {
            foreach (var observer in _observers)
            {
                observer.Update(order, logger);
            }
        }
    }
}
