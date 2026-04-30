using ProniaTemplate.Models.Common;

namespace ProniaTemplate.Models;

public class Tags : BaseEntity
{
    public string Tag { get; set; }
    public List<Product> Product { get; set; }

}
