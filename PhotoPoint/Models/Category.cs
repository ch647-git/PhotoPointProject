using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;

namespace PhotoPoint.Models
{
    //public enum CategoryType
    //{
    //    special, simple
    //}
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [MinLength(3)]
        public string Name { get; set; }

        public ICollection<Product> ProductsList { get; set; }
    }
}
