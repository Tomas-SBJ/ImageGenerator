namespace ImageGenerator.Services;

public interface IOpenAIImageService
{
    /// <summary>
    /// Gera uma imagem de produto usando IA
    /// </summary>
    Task<byte[]> GenerateProductImageAsync(string productName);
}
