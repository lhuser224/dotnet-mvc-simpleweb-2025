using FNHouseChoreShop.CustomValidations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FNHouseChoreShop.Models
{
	public class OrderDetail
	{
        [Key]
        public int order_detail_id { get; set; }
        public int order_id { get; set; } // Foreign key

        [Required]
        public int product_id { get; set; } // Foreign key

        [Required]
        [LimitProduct(ErrorMessage = "Quantity can no be lager than number_in_stock.")]
        [Positive(ErrorMessage = "quantity can not be smaller than 1")]
        public int quantity { get; set; }

        [Required]
        public long price { get; set; }

        // Navigation properties
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
    }
}