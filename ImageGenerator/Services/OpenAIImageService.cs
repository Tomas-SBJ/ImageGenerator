using OpenAI.Images;

namespace ImageGenerator.Services;

public class OpenAIImageService : IOpenAIImageService
{
    private readonly ImageClient _imageClient;

    public OpenAIImageService(string apiKey)
    {
        _imageClient = new ImageClient("dall-e-3", apiKey);
    }

    public async Task<byte[]> GenerateProductImageAsync(string productName)
    {
        Console.WriteLine($"🎨 Gerando imagem via IA para o produto: {productName}");
        
        var prompt = $"A professional product photo of {productName} beverage bottle on a white background, studio lighting, high quality, commercial photography style";
        
        var imageGenerationOptions = new ImageGenerationOptions
        {
            Quality = GeneratedImageQuality.Standard,
            Size = GeneratedImageSize.W1024xH1024,
            Style = GeneratedImageStyle.Natural,
            ResponseFormat = GeneratedImageFormat.Bytes
        };

        var result = await _imageClient.GenerateImageAsync(prompt, imageGenerationOptions);
        
        Console.WriteLine($"✅ Imagem gerada com sucesso para: {productName}");
        
        return result.Value.ImageBytes.ToArray();
    }
}
