using System;
using System.Linq;
using System.Web.Mvc;
using FNHouseChoreShop.PayModels;
using System.Configuration;
using FNHouseChoreShop.Models;
using FNHouseChoreShop.Identity;


namespace FNHouseChoreShop.Controllers
{
    [Authorize]
    public class VnpayController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();

        // 1. Trang thanh toán
        public ActionResult PaymentPage(Order order)
        {
            // Lấy các thông tin cấu hình từ web.config
            string vnp_Version = ConfigurationManager.AppSettings["VERSION"];
            string vnp_TmnCode = ConfigurationManager.AppSettings["TmnCode"];
            string vnp_HashSecret = ConfigurationManager.AppSettings["HashSecret"];
            string vnp_Url = ConfigurationManager.AppSettings["BaseUrl"];
            string vnp_Returnurl = ConfigurationManager.AppSettings["ReturnUrl"];

            if (string.IsNullOrEmpty(vnp_TmnCode) || string.IsNullOrEmpty(vnp_HashSecret))
            {
                ViewBag.Message = "Vui lòng cấu hình các tham số: vnp_TmnCode, vnp_HashSecret trong file web.config";
                return View("Error");
            }


            //var order = new Order
            //{
            //    //user_id = 1,  // Ví dụ gán user_id (nếu có thông tin người dùng)
            //    order_date = DateTime.Now,
            //    total_amount = 100000,  // Số tiền thanh toán, ví dụ là 100,000 VND
            //    status = "0",  // Trạng thái "chờ thanh toán"
            //    OrderDesc = "Nhập nội dung thanh toán",
            //    //BillingMobile = "0901234567",  // Thông tin liên lạc giả lập
            //    //BillingEmail = "email@example.com"
            //};

            // Lưu đơn hàng vào DB (giả lập hoặc thêm vào cơ sở dữ liệu)
            //db.Orders.Add(order);
            //db.SaveChanges();
            var user = db.Users.FirstOrDefault(u => u.Id == order.User_id);
            order.User = user;

            // Xây dựng URL thanh toán từ VnPay
            VnPayLibrary vnpay = new VnPayLibrary();
            vnpay.AddRequestData("vnp_Version", vnp_Version);
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
            vnpay.AddRequestData("vnp_Amount", (order.total_amount * 100).ToString());  // Tiền phải nhân với 100

            vnpay.AddRequestData("vnp_CreateDate", order.order_date.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", Utils.GetIpAddress());

            vnpay.AddRequestData("vnp_Locale", "vn");

            vnpay.AddRequestData("vnp_OrderInfo", "Thanh toán đơn hàng: " + order.order_id +";Cus: "+order.User.UserName);  // Lấy order_id từ DB
            vnpay.AddRequestData("vnp_OrderType", "other");  // Loại đơn hàng, có thể thay đổi tùy ý
            vnpay.AddRequestData("vnp_ReturnUrl", vnp_Returnurl);
            vnpay.AddRequestData("vnp_TxnRef", order.order_id.ToString());  // Lấy order_id từ DB

            vnpay.AddRequestData("vnp_ExpireDate", DateTime.Now.AddMinutes(10).ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_Bill_Mobile", order.User.PhoneNumber);
            vnpay.AddRequestData("vnp_Bill_Email", order.User.Email);


            string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);

            return Redirect(paymentUrl);
        }

        // 2. Trang callback nhận kết quả thanh toán IPN RETURN
        public ActionResult Callback()
        {
            string returnContent = string.Empty;

            // Lấy các thông tin từ VNPAY gửi về
            string vnp_HashSecret = ConfigurationManager.AppSettings["HashSecret"];
            var vnpayData = Request.QueryString;

            VnPayLibrary vnpay = new VnPayLibrary();
            foreach (string s in vnpayData)
            {
                if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(s, vnpayData[s]);
                }
            }

            long orderId = Convert.ToInt64(vnpay.GetResponseData("vnp_TxnRef"));
            long vnp_Amount = Convert.ToInt64(vnpay.GetResponseData("vnp_Amount")) / 100;  // Lấy số tiền (chia cho 100)
            string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
            string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
            string vnp_SecureHash = Request.QueryString["vnp_SecureHash"];

            bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

            if (checkSignature)
            {
                // Cập nhật kết quả thanh toán vào DB
                var order = db.Orders.FirstOrDefault(o => o.order_id == orderId);

                if (order != null)
                {
                    if (order.total_amount == vnp_Amount)
                    {
                        if (order.status != "Success")  // Nếu trạng thái ko là "thành công" vì defalu là Failed, còn chờ là cho COD
                        {
                            if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                            {
                                order.status="Success";
                                db.SaveChanges();
                                returnContent= "VNPay Payment Success for Oder "+order.order_id;
                            }
                            else
                            {
                                order.status = "Failed";  // Đánh dấu trạng thái là thất bại
                                db.SaveChanges();
                                returnContent = "Transaction Failed";
                            }
                        }
                        else
                        {
                            returnContent = "Order already confirmed Failed";
                        }
                    }
                    else
                    {
                        returnContent = "Invalid amount Failed";
                    }
                }
                else
                {
                    returnContent = "Order not found Failed";
                }
            }
            else
            {
                returnContent = "Invalid signature Failed";
            }
            return RedirectToAction("Cusvnp", "CusOrder", new { orderId= orderId, rs = returnContent });

        }

        // 3. Trang xác nhận kết quả giao dịch Return URL
        public ActionResult PaymentConfirmation()
        {
            string message = "Có lỗi xảy ra trong quá trình xử lý";

            if (Request.QueryString.Count > 0)
            {
                string vnp_HashSecret = ConfigurationManager.AppSettings["HashSecret"];
                var vnpayData = Request.QueryString;

                VnPayLibrary vnpay = new VnPayLibrary();
                foreach (string s in vnpayData)
                {
                    if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                    {
                        vnpay.AddResponseData(s, vnpayData[s]);
                    }
                }

                string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                string vnp_SecureHash = Request.QueryString["vnp_SecureHash"];
                bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

                if (checkSignature)
                {
                    if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                    {
                        message = "Giao dịch thành công. Cảm ơn bạn đã sử dụng dịch vụ.";
                    }
                    else
                    {
                        message = "Có lỗi xảy ra trong quá trình xử lý. Mã lỗi: " + vnp_ResponseCode;
                    }
                }
                else
                {
                    message = "Lỗi xác thực chữ ký.";
                }
            }

            ViewBag.Message = message;
            return RedirectToAction("Accept"); ;
        }
    }
}
