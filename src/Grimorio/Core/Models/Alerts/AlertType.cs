using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grimorio.Core.Models.Alerts
{
    public enum AlertType
    {
        NewIncident, 
        SlaRisk, 
        SlaBreached,
        StaleTicket, 
        AwaitingResponse, 
        HighPriority, 
        Escalated
    }
}
