using System;
using System.Collections.Generic;

namespace ArtGalleryLab16_DependencyInjection
{
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"  [LOG] {message}");
        }
    }

    public class InMemoryArtworkRepository : IArtworkRepository
    {
        private readonly Dictionary<int, string> _data = new Dictionary<int, string>
        {
            { 501, "Midnight Calligraphic Reverie" },
            { 502, "Monsoon Horizon" }
        };

        public string GetArtworkTitle(int artworkId)
        {
            return _data.TryGetValue(artworkId, out string? title) ? title : "Unknown Artwork";
        }
    }

    public class StripePaymentGateway : IPaymentGateway
    {
        public bool Process(decimal amount)
        {
            Console.WriteLine($"  [Stripe Gateway] Online card charge succeeded: ${amount:F2}");
            return true;
        }
    }

    public class CodPaymentGateway : IPaymentGateway
    {
        public bool Process(decimal amount)
        {
            Console.WriteLine($"  [COD Gateway]    Cash on Delivery reserved: ${amount:F2}");
            return true;
        }
    }
}
