using Microsoft.AspNetCore.SignalR;
using Motor.Inquiry.Application.DTOs.InsuranceQuote;
using Motor.Inquiry.Application.ServiceContracts;

namespace Motor.Inquiry.API.Hubs
{
    public class InsuranceHub(IInsuranceQuoteService quoteService) : Hub
    {
        public async Task RequestQuote(InsuranceQuoteRequestDto request)
        {
            await foreach (var quote in quoteService.GetQuotesByTypeAsync(request))
            {
                await Clients.Caller.SendAsync("ReceiveQuote", quote, Context.ConnectionAborted);
            }
        }
    }
}
