using ImageGenerator.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.Fonts;
using SixLabors.ImageSharp.PixelFormats;

namespace ImageGenerator.Services;

public class ComboGeneratorService : IComboGeneratorService
{
    private readonly IImageStorageService _storageService;
    private const int ProductImageSize = 200;
    private const int Padding = 20;
    private const int TextHeight = 80;

    public ComboGeneratorService(IImageStorageService storageService)
    {
        _storageService = storageService;
    }

    public async Task<byte[]> GenerateComboImageAsync(List<Product> products)
    {
        Console.WriteLine($"📦 Gerando imagem de combo com {products.Count} produtos...");

        // Carrega todas as imagens dos produtos
        var productImages = new List<(Image image, Product product)>();
        
        foreach (var product in products)
        {
            var imagePath = _storageService.GetProductImagePath(product.Sku);
            var image = await Image.LoadAsync(imagePath);
            productImages.Add((image, product));
        }

        // Calcula o número total de imagens (considerando quantidades)
        int totalImages = products.Sum(p => p.Quantity);
        
        // Calcula dimensões da imagem final
        int imagesPerRow = Math.Min(totalImages, 5); // Máximo 5 imagens por linha
        int rows = (int)Math.Ceiling(totalImages / (double)imagesPerRow);
        
        int canvasWidth = (imagesPerRow * ProductImageSize) + ((imagesPerRow + 1) * Padding);
        int canvasHeight = (rows * ProductImageSize) + ((rows + 1) * Padding) + TextHeight;

        // Cria a imagem final
        using var canvas = new Image<Rgba32>(canvasWidth, canvasHeight);
        
        // Preenche com fundo branco
        canvas.Mutate(ctx => ctx.Fill(Color.White));

        // Posiciona as imagens dos produtos
        int currentX = Padding;
        int currentY = Padding;
        int imageCount = 0;

        foreach (var (image, product) in productImages)
        {
            // Adiciona a imagem do produto múltiplas vezes de acordo com a quantidade
            for (int i = 0; i < product.Quantity; i++)
            {
                if (imageCount > 0 && imageCount % imagesPerRow == 0)
                {
                    currentX = Padding;
                    currentY += ProductImageSize + Padding;
                }

                // Redimensiona a imagem do produto
                using var resizedImage = image.Clone(ctx => 
                    ctx.Resize(ProductImageSize, ProductImageSize));
                
                // Cola a imagem no canvas
                canvas.Mutate(ctx => ctx.DrawImage(resizedImage, new Point(currentX, currentY), 1f));
                
                currentX += ProductImageSize + Padding;
                imageCount++;
            }
        }

        // Adiciona texto descritivo na parte inferior
        var description = string.Join(" + ", products.Select(p => $"{p.Quantity} {p.Name}"));
        
        // Usa fonte do sistema
        var font = SystemFonts.CreateFont("Arial", 24, FontStyle.Bold);
        
        var textY = canvasHeight - TextHeight + 20;
        var textOptions = new RichTextOptions(font)
        {
            Origin = new PointF(canvasWidth / 2, textY),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top
        };

        canvas.Mutate(ctx => ctx.DrawText(textOptions, description, Color.Black));

        // Limpa recursos
        foreach (var (image, _) in productImages)
        {
            image.Dispose();
        }

        // Converte para byte array
        using var memoryStream = new MemoryStream();
        await canvas.SaveAsPngAsync(memoryStream);
        
        Console.WriteLine($"✅ Imagem de combo gerada com sucesso: {description}");
        
        return memoryStream.ToArray();
    }
}
