using SOLID.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.BusinessLogic.Pipeline.Steps
{
    public class PaymentExecutionStep : IPaymentStep
    {
        private readonly IPaymentStrategy _strategy;

        public PaymentExecutionStep(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public async Task Handle(Order order, ILogger logger, Func<Task> next)
        {
            _strategy.ProcessPayment(logger, order.Total);
            await next();
        }
    }
}
