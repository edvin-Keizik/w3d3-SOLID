using SOLID.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.BusinessLogic.Pipeline
{
    public class PaymentPipeline
    {
        private readonly List<IPaymentStep> _steps = new();

        public void AddStep(IPaymentStep step) => _steps.Add(step);

        public async Task Execute(Order order, ILogger logger)
        {
            int index = 0;

            async Task Next()
            {
                if (index < _steps.Count)
                {
                    var step = _steps[index];
                    index++;
                    await step.Handle(order, logger, Next);
                }
            }

            await Next();
        }
    }
}
