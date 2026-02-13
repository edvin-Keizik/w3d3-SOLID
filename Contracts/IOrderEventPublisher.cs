using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.Contracts
{
    public interface IOrderEventPublisher
    {
        public void Subscribe(IOrderObserver observer);
        public void Notify(Order order, ILogger logger);
    }
}
