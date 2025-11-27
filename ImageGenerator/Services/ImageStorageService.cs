namespace ImageGenerator.Services;

public class ImageStorageService : IImageStorageService
{
    private readonly string _productsDirectory;
    private readonly string _combosDirectory;

    public ImageStorageService(string baseDirectory)
    {
        _productsDirectory = Path.Combine(baseDirectory, "Images", "Produtos");
        _combosDirectory = Path.Combine(baseDirectory, "Images", "Combos");
        
        // Garante que os diretórios existam
        Directory.CreateDirectory(_productsDirectory);
        Directory.CreateDirectory(_combosDirectory);
    }

    public bool ImageExists(string sku)
    {
        var imagePath = GetProductImagePath(sku);
        return File.Exists(imagePath);
    }

    public string GetProductImagePath(string sku)
    {
        return Path.Combine(_productsDirectory, $"{sku}.png");
    }

    public async Task SaveProductImageAsync(string sku, byte[] imageData)
    {
        var imagePath = GetProductImagePath(sku);
        await File.WriteAllBytesAsync(imagePath, imageData);
        Console.WriteLine($"✅ Imagem do produto '{sku}' salva em: {imagePath}");
    }

    public async Task SaveComboImageAsync(string comboName, byte[] imageData)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var imagePath = Path.Combine(_combosDirectory, $"combo_{comboName}_{timestamp}.png");
        await File.WriteAllBytesAsync(imagePath, imageData);
        Console.WriteLine($"✅ Imagem do combo salva em: {imagePath}");
    }

    public string GetProductsDirectory() => _productsDirectory;

    public string GetCombosDirectory() => _combosDirectory;
}
