using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Kitchen;

namespace SmartCateenManagement.Domain.Kitchen;

public interface IQrCheckinService
{
    Task<ApiResponse<QrCheckinResponse>> VerifyAndCheckinAsync(int scannedByUserId, QrVerifyRequest request);
    Task<ApiResponse<QrCheckinResponse>> ConfirmPaymentAndPickupAsync(int scannedByUserId, ConfirmPaymentPickupRequest request);
    Task<ApiResponse<List<QrCheckinResponse>>> GetPaymentHistoryAsync();
}
