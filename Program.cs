using SOLID.Contracts;
using SOLID.Infrastructure;
using SOLID.BusinessLogic.Facades;


namespace SOLID
{
    public class Program
    {
        static void Main(string[] args)
        {
            AppSettings.Instance.Environment = "Production";
            AppSettings.Instance.EnablePaymentLogging = true;

            IOrderFacade facade = new OrderFacade();

            facade.PlaceOrder(1, 859, "brown@gmail.com");
            facade.PlaceOrder(2, 279, "cowboy@yahoo.com");


        }
    }
}