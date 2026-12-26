namespace ArtGalleryLab16_DependencyInjection
{
    public interface ILogger
    {
        void Log(string message);
    }

    public interface IArtworkRepository
    {
        string GetArtworkTitle(int artworkId);
    }

    public interface IPaymentGateway
    {
        bool Process(decimal amount);
    }
}
