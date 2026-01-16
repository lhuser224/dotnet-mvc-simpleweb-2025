using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FNHouseChoreShop.Models
{
	public class Address
	{
        [Key]
        public int Id { get; set; }

        [Required]
        public string Province { get; set; }  // Tỉnh/Thành phố

        [Required]
        public string District { get; set; }  // Quận/Huyện

        [Required]
        public string Ward { get; set; }      // Phường/Xã

        [Required]
        public string Street { get; set; }    // Số nhà/Tên đường
    }
}