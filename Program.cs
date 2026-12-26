using System;

namespace ArtGalleryLab16_DependencyInjection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  ONLINE ART GALLERY - DEPENDENCY INJECTION (LAB 16)");
            Console.WriteLine("=====================================================================\n");

            // Shared dependencies (Composition Root)
            IArtworkRepository repository = new InMemoryArtworkRepository();
            ILogger logger = new ConsoleLogger();

            // [1] Inject StripePaymentGateway
            Console.WriteLine("[1] Constructor Injection with StripePaymentGateway:");
            IPaymentGateway stripe = new StripePaymentGateway();
            GalleryCheckoutService cardCheckout = new GalleryCheckoutService(repository, stripe, logger);
            cardCheckout.Checkout(501, 850.00m, "Usman Waseem");

            // [2] Swap to CodPaymentGateway WITHOUT modifying GalleryCheckoutService
            Console.WriteLine("\n[2] Swapping Dependency to CodPaymentGateway:");
            IPaymentGateway cod = new CodPaymentGateway();
            GalleryCheckoutService codCheckout = new GalleryCheckoutService(repository, cod, logger);
            codCheckout.Checkout(502, 420.00m, "Hafiza Samina");
        }
    }
}
