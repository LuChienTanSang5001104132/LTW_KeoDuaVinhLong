using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; // Chỉ cần 1 dòng này
using System.Threading.Tasks;
using System.Security.Cryptography;
// using System.Text; // Dòng này bị lặp lại, xóa đi

namespace KhuyenMai
{
    internal class MaHoa
    {
        // === SỬA LỖI ===
        // 1. Bọc toàn bộ logic trong một phương thức, ví dụ: "MaHoaMatKhau"
        // 2. Phương thức này nhận 1 tham số là 'password' (chuỗi gốc)
        // 3. Phương thức này trả về 'string' (chuỗi đã băm)

        /// <summary>
        /// Băm một chuỗi đầu vào sử dụng thuật toán SHA-256.
        /// </summary>
        /// <param name="password">Mật khẩu (chuỗi gốc) cần băm.</param>
        /// <returns>Chuỗi đã được băm (dạng Hexa).</returns>
        public string MaHoaMatKhau(string password)
        {
            // Bây giờ, bạn có thể đặt code của mình ở đây
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // 2. Băm mật khẩu (chuyển string sang byte[])
                //    ComputeHash trả về một mảng byte
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // 3. Chuyển đổi mảng byte thành một chuỗi Hexa
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    // "x2" để format mỗi byte thành 2 ký tự hexa (ví dụ: "0A", "FF")
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Bạn có thể thêm các phương thức khác ở đây...
    }
}