using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.Contracts
{
    public interface INotifier
    {
        void SendEmail(Order order, ILogger logger);
    }
}
