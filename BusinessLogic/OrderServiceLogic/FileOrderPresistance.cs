using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public class FileOrderPresistance : IFileOrderPresistance
    {
        public void SaveOrderId(Order order, IOrderRepository repository)
        {
            repository.Save(order);
        }
    }
}
