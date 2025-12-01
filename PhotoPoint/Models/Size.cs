using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;

namespace PhotoPoint.Models
{
    public class Size
    {
        //[key]
        public int Id { get; set; }

        public string Option { get; set; }

        public int Price { get; set; }
    }
}
