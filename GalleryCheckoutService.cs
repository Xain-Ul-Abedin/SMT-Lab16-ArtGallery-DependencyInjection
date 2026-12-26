namespace ArtGalleryLab16_DependencyInjection
{
    // High-level service depends ONLY on abstractions injected via constructor
    public class GalleryCheckoutService
    {
        private readonly IArtworkRepository _repo;
        private readonly IPaymentGateway _gateway;
        private readonly ILogger _logger;

        public GalleryCheckoutService(
            IArtworkRepository repo,
            IPaymentGateway gateway,
            ILogger logger)
        {
            _repo = repo;
            _gateway = gateway;
            _logger = logger;
        }

        public void Checkout(int artworkId, decimal price, string buyerName)
        {
            string title = _repo.GetArtworkTitle(artworkId);
            _logger.Log($"Starting checkout for '{title}' by {buyerName}.");
            bool paid = _gateway.Process(price);
            _logger.Log(paid
                ? $"Order confirmed for '{title}'."
                : $"Payment failed for '{title}'.");
        }
    }
}
