using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public class OrderValidator : IOrderValidator
    {
        public void ValidateOrder(Order order)
        {
            if (order == null)
                throw new Exception("Order is null");

            if (order.Total <= 0)
                throw new Exception("Invalid total");
        }
    }
}
