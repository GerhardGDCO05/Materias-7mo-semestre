using System.Text;
public class ProductItem
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Sku { get; set; }
}
public class Category
{
    public string Name { get; set; }
    public List<ProductItem> Products { get; set; } = new();
    public List<Category> SubCategories { get; set; } = new();
}
public class CatalogExporter
{
    public string Export(Category rootCategory, string format)
    {
        Console.WriteLine($"Exportando catálogo: {rootCategory.Name}");
        var sb = new StringBuilder();
        if (format == "csv")
        {
            sb.AppendLine("Category,SKU,Name,Price");
            foreach (var product in rootCategory.Products)
            {
                sb.AppendLine($"{rootCategory.Name},{product.Sku}," +
                              $"{product.Name},{product.Price}");
            }
            foreach (var sub in rootCategory.SubCategories)
            {
                foreach (var product in sub.Products)
                {
                    sb.AppendLine($"{sub.Name},{product.Sku}," +
                                  $"{product.Name},{product.Price}");
                }
                // No itera subcategorías de subcategorías — bug conocido
                foreach (var subSub in sub.SubCategories)
                {
                    foreach (var product in subSub.Products)
                    {
                        sb.AppendLine($"{subSub.Name},{product.Sku}," +
                                      $"{product.Name},{product.Price}");
                    }
                    // Si hay más niveles, simplemente se pierden
                }
            }
        }
        else if (format == "json")
        {
            sb.AppendLine("[");
            bool first = true;
            foreach (var product in rootCategory.Products)
            {
                if (!first) sb.AppendLine(",");
                sb.AppendLine($"  {{\"sku\":\"{product.Sku}\"," +
                              $"\"name\":\"{product.Name}\"," +
                              $"\"price\":{product.Price}," +
                              $"\"category\":\"{rootCategory.Name}\"}}");
                first = false;
            }
            foreach (var sub in rootCategory.SubCategories)
            {
                foreach (var product in sub.Products)
                {
                    if (!first) sb.AppendLine(",");
                    sb.AppendLine($"  {{\"sku\":\"{product.Sku}\"," +
                                  $"\"name\":\"{product.Name}\"," +
                                  $"\"price\":{product.Price}," +
                                  $"\"category\":\"{sub.Name}\"}}");
                    first = false;
                }
            }
            sb.AppendLine("]");
        }
        else if (format == "html")
        {
            sb.AppendLine("<table><tr><th>Categoría</th>" +
                          "<th>SKU</th><th>Nombre</th><th>Precio</th></tr>");
            foreach (var product in rootCategory.Products)
            {
                sb.AppendLine($"<tr><td>{rootCategory.Name}</td>" +
                              $"<td>{product.Sku}</td><td>{product.Name}</td>" +
                              $"<td>{product.Price}</td></tr>");
            }
            foreach (var sub in rootCategory.SubCategories)
            {
                foreach (var product in sub.Products)
                {
                    sb.AppendLine($"<tr><td>{sub.Name}</td>" +
                                  $"<td>{product.Sku}</td><td>{product.Name}</td>" +
                                  $"<td>{product.Price}</td></tr>");
                }
            }
            sb.AppendLine("</table>");
        }
        else
        {
            throw new Exception($"Formato '{format}' no soportado");
        }

        return sb.ToString();
    }
}
