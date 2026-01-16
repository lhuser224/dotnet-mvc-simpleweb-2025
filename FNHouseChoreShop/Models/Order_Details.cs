namespace FNHouseChoreShop.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using FNHouseChoreShop.CustomValidations;

    public partial class Order_Details
    {
        [Key]
        public int order_detail_id { get; set; }

        public int? order_id { get; set; }

        public int? product_id { get; set; }
        [Required(ErrorMessage = "Quantity is required.")]
        [LimitProduct(ErrorMessage = "Quantity can no be lager than number_in_stock.")]
        [Positive(ErrorMessage = "quantity can not be smaller than 1")]
        public int quantity { get; set; }
        
        public int price { get; set; }

        public virtual Order Order { get; set; }

        public virtual Product Product { get; set; }
    }
}
