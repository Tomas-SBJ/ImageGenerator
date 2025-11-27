using ImageGenerator.Models;
using ImageGenerator.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ImageGenerator;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("🚀 ImageGenerator - Gerador de Imagens com IA\n");

        // Carrega configuração
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var apiKey = configuration["OpenAI:ApiKey"];
        if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_OPENAI_API_KEY_HERE")
        {
            Console.WriteLine("❌ Erro: Configure sua API Key da OpenAI no arquivo appsettings.json");
            return;
        }

        var baseDirectory = configuration["Paths:BaseDirectory"] ?? Directory.GetCurrentDirectory();
        var fullBaseDirectory = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), baseDirectory));

        // Configura serviços
        var serviceProvider = new ServiceCollection()
            .AddSingleton<IImageStorageService>(new ImageStorageService(fullBaseDirectory))
            .AddSingleton<IOpenAIImageService>(new OpenAIImageService(apiKey))
            .AddSingleton<IComboGeneratorService, ComboGeneratorService>()
            .BuildServiceProvider();

        var storageService = serviceProvider.GetRequiredService<IImageStorageService>();
        var aiService = serviceProvider.GetRequiredService<IOpenAIImageService>();
        var comboService = serviceProvider.GetRequiredService<IComboGeneratorService>();

        Console.WriteLine($"📁 Diretório de Produtos: {storageService.GetProductsDirectory()}");
        Console.WriteLine($"📁 Diretório de Combos: {storageService.GetCombosDirectory()}\n");

        // Exemplo de uso - Lista de produtos
        var products = new List<Product>
        {
            new Product { Name = "Budweiser", Sku = "BUD001", Quantity = 5 },
            new Product { Name = "Skol", Sku = "SKL001", Quantity = 2 }
        };

        Console.WriteLine("📋 Produtos recebidos:");
        foreach (var product in products)
        {
            Console.WriteLine($"   - {product.Name} (SKU: {product.Sku}) - Quantidade: {product.Quantity}");
        }
        Console.WriteLine();

        // Processa cada produto
        foreach (var product in products)
        {
            Console.WriteLine($"🔍 Processando produto: {product.Name} (SKU: {product.Sku})");
            
            if (storageService.ImageExists(product.Sku))
            {
                Console.WriteLine($"✅ Imagem já existe para o SKU {product.Sku}");
                Console.WriteLine($"   Caminho: {storageService.GetProductImagePath(product.Sku)}\n");
            }
            else
            {
                Console.WriteLine($"❌ Imagem não encontrada para o SKU {product.Sku}");
                
                try
                {
                    // Gera imagem via IA
                    var imageData = await aiService.GenerateProductImageAsync(product.Name);
                    
                    // Salva a imagem
                    await storageService.SaveProductImageAsync(product.Sku, imageData);
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro ao gerar imagem: {ex.Message}\n");
                    return;
                }
            }
        }

        // Gera imagem do combo
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("📦 GERANDO IMAGEM DO COMBO");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");

        try
        {
            var comboImage = await comboService.GenerateComboImageAsync(products);
            
            // Salva imagem do combo
            var comboName = string.Join("_", products.Select(p => p.Sku));
            await storageService.SaveComboImageAsync(comboName, comboImage);
            
            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine("✅ PROCESSO CONCLUÍDO COM SUCESSO!");
            Console.WriteLine("═══════════════════════════════════════════════════════════");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Erro ao gerar combo: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
        }
    }
}
