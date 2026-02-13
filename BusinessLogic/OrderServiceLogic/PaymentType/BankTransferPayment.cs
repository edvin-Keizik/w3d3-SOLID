using SOLID.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.BusinessLogic.OrderServiceLogic.PaymentType
{
    public class BankTransferPayment : IPaymentStrategy
    {
        public void ProcessPayment(ILogger logger, decimal amount)
        {
            logger.Log($"Paid {amount}$ with bank tranfer");
        }
    }
}
