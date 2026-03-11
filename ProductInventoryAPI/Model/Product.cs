

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductInventoryAPI.Model
{
    public class Product
    {
        [Required]
        public int Id { get; set; }

        [Required()]
        public string Name { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required()]
        public int stock { get; set; }


    }
}
