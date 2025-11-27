namespace ImageGenerator.Services;

public interface IImageStorageService
{
    /// <summary>
    /// Verifica se existe uma imagem para o SKU especificado
    /// </summary>
    bool ImageExists(string sku);
    
    /// <summary>
    /// Obtém o caminho completo da imagem do produto
    /// </summary>
    string GetProductImagePath(string sku);
    
    /// <summary>
    /// Salva uma imagem de produto
    /// </summary>
    Task SaveProductImageAsync(string sku, byte[] imageData);
    
    /// <summary>
    /// Salva uma imagem de combo
    /// </summary>
    Task SaveComboImageAsync(string comboName, byte[] imageData);
    
    /// <summary>
    /// Obtém o caminho do diretório de produtos
    /// </summary>
    string GetProductsDirectory();
    
    /// <summary>
    /// Obtém o caminho do diretório de combos
    /// </summary>
    string GetCombosDirectory();
}
