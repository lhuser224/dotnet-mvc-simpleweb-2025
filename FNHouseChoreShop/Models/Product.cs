using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using FNHouseChoreShop.CustomValidations;

namespace FNHouseChoreShop.Models
{
	public class Product
	{
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Product()
        {
            OrderDetail = new HashSet<OrderDetail>();
        }
        [Key]
        public int product_id { get; set; }

        [Required]
        [StringLength(255)]
        public string name { get; set; }

        public string description { get; set; }

        [Required]
        public long price { get; set; }

        public int sale { get; set; }
        public int? category_id { get; set; } // Foreign key

        public string image_url { get; set; }

        [Required]
        [PositivePro(ErrorMessage = "quantity can not be smaller than 0")]
        public int stock_quantity { get; set; }

        // Navigation property
        public virtual Category Category { get; set; }
        public virtual ICollection<OrderDetail> OrderDetail { get; set; }
    }
}