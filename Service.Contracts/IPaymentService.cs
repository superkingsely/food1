using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.DataTransferObjects.Integrations.FlutterWave;
using Entities.DataTransferObjects.Integrations.PayStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Contracts
{
    public interface IPaymentService
    {
        Task<bool> TransactionWebhook(WebhookDto webhookModel, CancellationToken token);
        Task<bool> NombaTransactionWebhook(NombaWebHookDto webhookModel,CancellationToken token);
        Task<string> WhatsappTransactionWebhook(NombaWebHookDto webhookModel, CancellationToken token);
        Task<string> EmbedlyWebhook(EmbedlyWebhookDto webhookModel, CancellationToken token);
        Task<string> AssignWebhook(AssignWebhook webhookModel, CancellationToken token);
        Task<ServiceResponseModel<AssignResponse>> AssignDVA(string restaurantId, AssignDVA model, CancellationToken token);
        Task<bool> FlwWebhook(FlwWebhookRequest request, CancellationToken token);
        Task<string> WemaWebhook(WebhookDto webhookModel, CancellationToken token);
    }
}

