using System.ComponentModel.DataAnnotations;

namespace OrchardTech.Models.ViewModels;

public class AccountEmailVM
{
    private string _email = "";

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [StringLength(254, ErrorMessage = "Địa chỉ email dài tối đa 254 ký tự.")]
    public string Email
    {
        get => _email;
        set => _email = value?.Trim().ToLowerInvariant() ?? "";
    }
}

public class LoginVM : AccountEmailVM
{
    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(100, ErrorMessage = "Mật khẩu dài tối đa 100 ký tự.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class RegisterVM : AccountEmailVM
{
    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150, ErrorMessage = "Họ và tên dài tối đa 150 ký tự.")]
    public string FullName { get; set; } = "";

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu phải có từ 8 đến 100 ký tự.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Xác nhận mật khẩu")]
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu.")]
    [Compare(nameof(Password), ErrorMessage = "Hai mật khẩu chưa trùng khớp.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}

public class AdminProfileVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150, ErrorMessage = "Họ tên dài tối đa 150 ký tự.")]
    public string HoTen { get; set; } = "";
}

public class ProfileVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150, ErrorMessage = "Họ tên dài tối đa 150 ký tự.")]
    public string HoTen { get; set; } = "";

    private string? _sdt;

    [RegularExpression(@"^0[35789][0-9]{8}$", ErrorMessage = "Vui lòng nhập số di động Việt Nam, ví dụ 0912345678.")]
    public string? Sdt
    {
        get => _sdt;
        set
        {
            var phone = value?.Trim().Replace(" ", "").Replace("-", "").Replace(".", "");
            _sdt = string.IsNullOrEmpty(phone) ? null :
                phone.StartsWith("+84", StringComparison.Ordinal) ? "0" + phone[3..] : phone;
        }
    }

    [StringLength(250, ErrorMessage = "Địa chỉ dài tối đa 250 ký tự.")]
    public string? DiaChi { get; set; }
}

public class ChangePasswordVM : NewPasswordVM
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    [StringLength(100, ErrorMessage = "Mật khẩu dài tối đa 100 ký tự.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = "";
}

public class ResetPasswordVM : NewPasswordVM
{
    public string? Token { get; set; }
}

public class NewPasswordVM
{
    [Display(Name = "Mật khẩu mới")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu phải có từ 8 đến 100 ký tự.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Xác nhận mật khẩu mới")]
    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu mới.")]
    [Compare(nameof(Password), ErrorMessage = "Hai mật khẩu chưa trùng khớp.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
