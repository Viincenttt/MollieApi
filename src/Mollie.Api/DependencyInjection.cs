using System;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Mollie.Api.Client;
using Mollie.Api.Client.Abstract;
using Mollie.Api.Framework;
using Mollie.Api.Framework.Authentication;
using Mollie.Api.Framework.Authentication.Abstract;
using Mollie.Api.Framework.RequestSigning;
using Mollie.Api.Options;
using Polly;

namespace Mollie.Api {
    public static class DependencyInjection {
        public static IServiceCollection AddMollieApi(
            this IServiceCollection services,
            Action<MollieOptions> mollieOptionsDelegate) {

            MollieOptions mollieOptions = new();
            mollieOptionsDelegate.Invoke(mollieOptions);

            if (mollieOptions.CustomMollieSecretManager != null) {
                services.AddScoped(typeof(IMollieSecretManager), mollieOptions.CustomMollieSecretManager);
            }
            else {
                services.AddScoped<IMollieSecretManager, DefaultMollieSecretManager>(_ =>
                    new DefaultMollieSecretManager(mollieOptions.ApiKey));
            }

            MollieClientOptions mollieClientOptions = new() {
                ApiKey = mollieOptions.ApiKey,
                ClientId = mollieOptions.ClientId,
                ClientSecret = mollieOptions.ClientSecret,
                CustomUserAgent = mollieOptions.CustomUserAgent,
                Testmode = mollieOptions.Testmode,
                ProfileId = mollieOptions.ProfileId,
                ApiBaseUrl = mollieOptions.ApiBaseUrl,
                ConnectTokenEndPoint = mollieOptions.ConnectTokenEndPoint,
                ConnectOAuthAuthorizeEndPoint = mollieOptions.ConnectOAuthAuthorizeEndPoint
            };
            services.AddSingleton(mollieClientOptions);

            RegisterMollieApiClient<IBalanceClient, BalanceClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IDelayedRoutingClient, DelayedRoutingClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<ICaptureClient, CaptureClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IChargebackClient, ChargebackClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IConnectClient, ConnectClient>(services,  mollieOptions.RetryPolicy);
            RegisterMollieApiClient<ICustomerClient, CustomerClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IInvoiceClient, InvoiceClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IMandateClient, MandateClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IOnboardingClient, OnboardingClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
#pragma warning disable CS0618
            RegisterMollieApiClient<IOrderClient, OrderClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
#pragma warning restore CS0618
            RegisterMollieApiClient<IOrganizationClient, OrganizationClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IPaymentClient, PaymentClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IPaymentLinkClient, PaymentLinkClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IPaymentMethodClient, PaymentMethodClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IPermissionClient, PermissionClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IProfileClient, ProfileClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IRefundClient, RefundClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<ISettlementClient, SettlementClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<ISessionClient, SessionClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IShipmentClient, ShipmentClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<ISubscriptionClient, SubscriptionClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<ITerminalClient, TerminalClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IClientLinkClient, ClientLinkClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IWalletClient, WalletClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IClientClient, ClientClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<ICapabilityClient, CapabilityClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<ISalesInvoiceClient, SalesInvoiceClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IWebhookClient, WebhookClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IWebhookEventClient, WebhookEventClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IBalanceTransferClient, BalanceTransferClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);
            RegisterMollieApiClient<IPayoutClient, PayoutClient>(services, mollieOptions.RetryPolicy, mollieOptions.RequestSigner);

            return services;
        }

        static void RegisterMollieApiClient<TInterface, TImplementation>(
            IServiceCollection services,
            Action<ResiliencePipelineBuilder<HttpResponseMessage>>? retryPolicy = null,
            IMollieRequestSigner? requestSigner = null)
            where TInterface : class
            where TImplementation : class, TInterface {

            IHttpClientBuilder clientBuilder = services.AddHttpClient<TInterface, TImplementation>();
            if (retryPolicy != null) {
                var pipelineBuilder = new ResiliencePipelineBuilder<HttpResponseMessage>();
                retryPolicy(pipelineBuilder);
                ResiliencePipeline<HttpResponseMessage> pipeline = pipelineBuilder.Build();
                clientBuilder.AddHttpMessageHandler(() => new ResiliencePipelineHandler(pipeline));
            }

            // Added after the retry policy, so that every retry gets a new signature
            if (requestSigner != null) {
                clientBuilder.AddHttpMessageHandler(() => new MollieRequestSigningHandler(requestSigner));
            }
        }
    }
}
