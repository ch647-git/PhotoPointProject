using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;

namespace PhotoPoint.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ProdName { get; set; }
        //[ForeignKey]
        public List<Size> Size { get; set; }
        //public Category Category { get; set; } = new Category() { type = CategoryType.special};
        public string? Image { get; set; }
        public ICollection<Category> CategoryList{ get; set; }

        public bool IsDeleted { get; set; } = false;

    }
}
