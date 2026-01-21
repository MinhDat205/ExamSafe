namespace ExamSafe.API.Models
{
    // Class này chỉ dùng để hứng dữ liệu đăng nhập, không tạo bảng trong DB
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}