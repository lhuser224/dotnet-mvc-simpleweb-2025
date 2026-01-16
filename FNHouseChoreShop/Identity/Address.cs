using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FNHouseChoreShop.Identity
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

        [ForeignKey("User")]
        public string UserId { get; set; }

        // Navigation property
        public virtual AppUser User { get; set; }

        public class ProvinceApiDto
        {
            public string code { get; set; }
            public string name { get; set; }
            public List<DistrictApiDto> districts { get; set; } // Thêm thuộc tính này
        }

        public class DistrictApiDto
        {
            public string code { get; set; }
            public string name { get; set; }
            public string province_code { get; set; }
            public List<WardApiDto> wards { get; set; } // Thêm thuộc tính này
        }

        public class WardApiDto
        {
            public string code { get; set; }
            public string name { get; set; }
            public string district_code { get; set; }
        }
    }
}