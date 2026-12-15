static partial class Program
{
    // <correlation_handler>
    static HttpClient CreateClientWithCorrelationHandler()
    {
        var transport = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(2)
        };

        return new HttpClient(new CorrelationIdHandler(transport));
    }

    sealed class CorrelationIdHandler(HttpMessageHandler innerHandler)
        : DelegatingHandler(innerHandler)
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            const string headerName = "X-Correlation-ID";
            if (!request.Headers.Contains(headerName))
            {
                request.Headers.Add(headerName, Guid.NewGuid().ToString("D"));
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
    // </correlation_handler>
}
