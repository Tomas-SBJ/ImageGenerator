using ImageGenerator.Models;

namespace ImageGenerator.Services;

public interface IComboGeneratorService
{
    /// <summary>
    /// Gera uma imagem de combo com base nos produtos fornecidos
    /// </summary>
    Task<byte[]> GenerateComboImageAsync(List<Product> products);
}
