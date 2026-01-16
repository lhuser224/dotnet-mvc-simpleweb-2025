using FNHouseChoreShop.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FNHouseChoreShop.Models
{
	public class Order
	{
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Order()
        {
            OrderDetail = new HashSet<OrderDetail>();
        }

        [Key]
        public int order_id { get; set; }

        public string User_id { get; set; }

        public DateTime order_date { get; set; }
        [Range(1000, long.MaxValue, ErrorMessage = "Value must be greater than or equal to 1000")]
        public long total_amount { get; set; }

        [Required]
        [StringLength(50)]
        public string status { get; set; } = "Failed";

        // Để quản lý các chi tiết đơn hàng
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetail> OrderDetail { get; set; }

        // Kết nối với đối tượng User
        [Required(ErrorMessage = "Payment type is required")]
        public string PayType { get; set; } = "COD";

        // Thêm các thuộc tính bạn cần
        public string OrderDesc { get; set; }

        // Navigation property
        public virtual AppUser User { get; set; }
        public int? AddressId { get; set; }

        // Điều này sẽ thiết lập mối quan hệ với bảng Addresses nếu cần thiết
        public virtual Address Address { get; set; }
    }
}