using SOLID.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.BusinessLogic.Pipeline.Steps
{
    public class PaymentValidationStep : IPaymentStep
    {
        private readonly IOrderValidator _validator;
        public PaymentValidationStep(IOrderValidator validator) => _validator = validator;

        public async Task Handle(Order order, ILogger logger, Func<Task> next)
        {
            _validator.ValidateOrder(order);

            if (order.Total <= 0)
                throw new ArgumentException("Amount must be positive");

            logger.Log("[pipeline] Validation passed");
            await next();
        }
    }
}
