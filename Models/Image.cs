using ProniaTemplate.Models.Common;

namespace ProniaTemplate.Models;

public class Image: BaseEntity
{
    public string Url { get; set; }
    public Product Product { get; set; }
}
