# ImageGenerator - Gerador de Imagens com IA

Sistema de geração de imagens de produtos e combos utilizando OpenAI DALL-E 3.

## 📋 Descrição

O ImageGenerator é uma aplicação .NET que:

1. **Recebe uma lista de produtos** (nome, SKU e quantidade)
2. **Verifica se já existe imagem** para cada produto na pasta local (baseado no SKU)
3. **Gera imagens via IA** (OpenAI DALL-E 3) caso não encontre
4. **Salva as imagens** dos produtos localmente
5. **Cria uma imagem de combo** juntando todos os produtos com suas respectivas quantidades
6. **Adiciona descrição textual** na imagem do combo (ex: "5 Budweiser + 2 Skol")

## 🏗️ Estrutura do Projeto

```
ImageGenerator/
├── ImageGenerator.sln
├── Images/
│   ├── Produtos/           # Imagens individuais dos produtos
│   └── Combos/             # Imagens dos combos gerados
└── ImageGenerator/
    ├── Models/
    │   └── Product.cs      # Modelo de produto
    ├── Services/
    │   ├── IImageStorageService.cs
    │   ├── ImageStorageService.cs
    │   ├── IOpenAIImageService.cs
    │   ├── OpenAIImageService.cs
    │   ├── IComboGeneratorService.cs
    │   └── ComboGeneratorService.cs
    ├── appsettings.json    # Configurações (API Key)
    └── Program.cs          # Aplicação principal
```

## 🚀 Tecnologias Utilizadas

- **.NET 9.0**
- **OpenAI SDK** (2.7.0) - Geração de imagens via DALL-E 3
- **SixLabors.ImageSharp** (3.1.12) - Manipulação e composição de imagens
- **Microsoft.Extensions.Configuration** - Gerenciamento de configurações
- **Microsoft.Extensions.DependencyInjection** - Injeção de dependências

## ⚙️ Configuração

### 1. Obter API Key da OpenAI

1. Acesse [https://platform.openai.com/api-keys](https://platform.openai.com/api-keys)
2. Crie uma nova API Key
3. Copie a chave gerada

### 2. Configurar o Projeto

Edite o arquivo `ImageGenerator/appsettings.json`:

```json
{
  "OpenAI": {
    "ApiKey": "sk-proj-sua-api-key-aqui"
  },
  "Paths": {
    "BaseDirectory": "../../"
  }
}
```

## 🎯 Como Usar

### Executar o Projeto

```bash
cd ImageGenerator/ImageGenerator
dotnet run
```

### Exemplo de Uso no Código

```csharp
var products = new List<Product>
{
    new Product { Name = "Budweiser", Sku = "BUD001", Quantity = 5 },
    new Product { Name = "Skol", Sku = "SKL001", Quantity = 2 }
};
```

## 📦 Funcionalidades Detalhadas

### 1. Verificação de Imagens Existentes

O sistema verifica se já existe uma imagem para o SKU do produto:
- **Caminho**: `Images/Produtos/{SKU}.png`
- Se existir: utiliza a imagem local
- Se não existir: gera nova imagem via IA

### 2. Geração de Imagens via IA

Utiliza DALL-E 3 para gerar imagens profissionais:
- **Resolução**: 1024x1024 pixels
- **Estilo**: Fotografia comercial com fundo branco
- **Qualidade**: Standard
- **Formato**: PNG

### 3. Criação de Imagem de Combo

Combina as imagens dos produtos:
- Redimensiona cada produto para 200x200 pixels
- Organiza em grid (máximo 5 produtos por linha)
- Adiciona texto descritivo: "5 Budweiser + 2 Skol"
- Fundo branco com espaçamento adequado

### 4. Armazenamento

As imagens são salvas em:
- **Produtos**: `Images/Produtos/{SKU}.png`
- **Combos**: `Images/Combos/combo_{SKUs}_{timestamp}.png`

## 🔧 Serviços

### ImageStorageService
- Gerencia o armazenamento local das imagens
- Verifica existência de imagens
- Salva produtos e combos

### OpenAIImageService
- Integração com OpenAI DALL-E 3
- Geração de imagens baseada em prompts
- Retorna imagens em formato binário

### ComboGeneratorService
- Carrega imagens dos produtos
- Cria composição visual
- Adiciona texto descritivo
- Gera imagem final do combo

## 📝 Exemplo de Saída

```
🚀 ImageGenerator - Gerador de Imagens com IA

📁 Diretório de Produtos: /path/to/Images/Produtos
📁 Diretório de Combos: /path/to/Images/Combos

📋 Produtos recebidos:
   - Budweiser (SKU: BUD001) - Quantidade: 5
   - Skol (SKU: SKL001) - Quantidade: 2

🔍 Processando produto: Budweiser (SKU: BUD001)
🎨 Gerando imagem via IA para o produto: Budweiser
✅ Imagem gerada com sucesso para: Budweiser
✅ Imagem do produto 'BUD001' salva em: /path/to/Images/Produtos/BUD001.png

🔍 Processando produto: Skol (SKU: SKL001)
🎨 Gerando imagem via IA para o produto: Skol
✅ Imagem gerada com sucesso para: Skol
✅ Imagem do produto 'SKL001' salva em: /path/to/Images/Produtos/SKL001.png

═══════════════════════════════════════════════════════════
📦 GERANDO IMAGEM DO COMBO
═══════════════════════════════════════════════════════════

📦 Gerando imagem de combo com 2 produtos...
✅ Imagem de combo gerada com sucesso: 5 Budweiser + 2 Skol
✅ Imagem do combo salva em: /path/to/Images/Combos/combo_BUD001_SKL001_20251127_091500.png

═══════════════════════════════════════════════════════════
✅ PROCESSO CONCLUÍDO COM SUCESSO!
═══════════════════════════════════════════════════════════
```

## 💰 Custos da API OpenAI

**DALL-E 3 Pricing** (Novembro 2024):
- Standard 1024×1024: $0.040 por imagem
- Standard 1024×1792 / 1792×1024: $0.080 por imagem

**Exemplo de custo para o caso de uso:**
- 2 produtos novos = 2 imagens = $0.08
- Se as imagens já existirem localmente = $0.00

## 🛠️ Melhorias Futuras

- [ ] Adicionar suporte para diferentes modelos de IA
- [ ] Implementar cache de prompts
- [ ] Adicionar validação de entrada
- [ ] Criar API REST para integração
- [ ] Suporte para diferentes formatos de imagem
- [ ] Otimização de qualidade/custo
- [ ] Interface web para visualização
- [ ] Logs estruturados

## 📄 Licença

Este projeto está sob a licença MIT.

## 👨‍💻 Autor

Desenvolvido para geração automatizada de imagens de produtos e combos utilizando IA.
