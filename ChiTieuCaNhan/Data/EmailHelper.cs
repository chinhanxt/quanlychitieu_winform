using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ChiTieuCaNhan
{
    public static class EmailHelper
    {
        // Cấu hình Email gửi đi (Nên là email phụ của bạn)
        private static string senderEmail = "nguyenchinhan.15102005@gmail.com";
        private static string senderPassword = "pvba liax bufv kddg"; // Mật khẩu ứng dụng 16 ký tự

        public static bool SendOTP(string toEmail, string otpCode)
        {
            try
            {
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(senderEmail, senderPassword),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail, "Chi Tieu Ca Nhan App"),
                    Subject = "Mã xác nhận quên mật khẩu",
                    Body = $"Mã OTP của bạn là: <h1>{otpCode}</h1>\nMã này có hiệu lực trong 5 phút.",
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(toEmail);
                smtpClient.Send(mailMessage);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
