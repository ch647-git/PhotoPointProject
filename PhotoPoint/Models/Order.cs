using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoPoint.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public User user{ get; set; }
        [Required]
        public ICollection<Product> ProductList { get; set; }

    }
}
