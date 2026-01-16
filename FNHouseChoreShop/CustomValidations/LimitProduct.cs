using FNHouseChoreShop.Identity;
using FNHouseChoreShop.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FNHouseChoreShop.CustomValidations
{
	public class LimitProduct :  ValidationAttribute
	{
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            int num = Convert.ToInt16(value);
            AppDbContext db = new AppDbContext();
            var OrderDetail = (OrderDetail)validationContext.ObjectInstance;//
            int idx = OrderDetail.product_id;
            var pro = db.Products.FirstOrDefault(i=> i.product_id == idx ); 
            if (num > 0 && num <= pro.stock_quantity)
                return ValidationResult.Success;
            else
                return new ValidationResult(this.ErrorMessage);
        }
    }
}