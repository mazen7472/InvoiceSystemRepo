using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceSystem.Infrastructure.Hubs
{
    [Authorize]
    public class InvoiceHub : Hub
    {
        public async Task RefreshInvoices()
        {
            await Clients.All.SendAsync("RefreshInvoices");
        }
    }
}
