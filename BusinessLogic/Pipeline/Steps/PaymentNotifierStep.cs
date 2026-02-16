using SOLID.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.BusinessLogic.Pipeline.Steps
{
    public class PaymentNotifierStep : IPaymentStep
    {
        private readonly IOrderEventPublisher _eventPublisher;

        public PaymentNotifierStep(IOrderEventPublisher eventPublisher) => _eventPublisher = eventPublisher;

        public async Task Handle(Order order, ILogger logger, Func<Task> next)
        {
            _eventPublisher.Notify(order, logger);
            await next();
        }
    }
}
