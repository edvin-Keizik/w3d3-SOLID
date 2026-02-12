using SOLID.Contracts;

namespace SOLID.Infrastructure
{
    public class OrderRepository : IOrderRepository
    {
        public void Save(Order order)
        {
            File.AppendAllText("orders.txt", order.Id + Environment.NewLine);
        }
    }
}
