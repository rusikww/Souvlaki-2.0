namespace Souvlaki.Models;

public class MenuPage
{
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public string Search { get; set; } = "";
    public int CategoryId { get; set; }
    public string Sort { get; set; } = "";
}
