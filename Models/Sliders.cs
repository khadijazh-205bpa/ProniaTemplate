using ProniaTemplate.Models.Common;

namespace ProniaTemplate.Models;

public class Sliders : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageURL { get; set; }
    public int Discount { get; set; }
}