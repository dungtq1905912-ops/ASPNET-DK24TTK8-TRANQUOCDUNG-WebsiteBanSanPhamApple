namespace OrchardTech.Models
{
    public class ErrorViewModel
    {
        public string Message { get; set; } = "Đã xảy ra lỗi khi xử lý yêu cầu. Vui lòng thử lại sau.";
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
