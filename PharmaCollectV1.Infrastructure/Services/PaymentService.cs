using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;

namespace PharmaCollectV1.Infrastructure.Services
{
    public interface IPaymentService
    {
        Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
        Task<PaymentResult> RefundPaymentAsync(string transactionId, decimal amount);
        Task<PaymentStatus> GetPaymentStatusAsync(string transactionId);
    }

    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentService> _logger;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public PaymentService(HttpClient httpClient, ILogger<PaymentService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
            _apiKey = configuration["Payment:ApiKey"] ?? "test-api-key";
            _baseUrl = configuration["Payment:BaseUrl"] ?? "https://api.iyzico.com";
        }

        public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            try
            {
                _logger.LogInformation("Ödeme işlemi başlatılıyor: {TransactionId}", request.TransactionId);

                // Mock ödeme işlemi - Gerçek entegrasyon için iyzico/stripe API çağrısı yapılacak
                await Task.Delay(2000); // Gerçek API çağrısını simüle et

                // Demo için %90 başarı oranı
                var isSuccess = new Random().Next(1, 11) <= 9;

                if (isSuccess)
                {
                    _logger.LogInformation("Ödeme başarılı: {TransactionId}", request.TransactionId);
                    return new PaymentResult
                    {
                        IsSuccess = true,
                        TransactionId = request.TransactionId,
                        PaymentId = Guid.NewGuid().ToString(),
                        Amount = request.Amount,
                        Message = "Ödeme başarıyla gerçekleştirildi",
                        ProcessedAt = DateTime.Now
                    };
                }
                else
                {
                    _logger.LogWarning("Ödeme başarısız: {TransactionId}", request.TransactionId);
                    return new PaymentResult
                    {
                        IsSuccess = false,
                        TransactionId = request.TransactionId,
                        Amount = request.Amount,
                        Message = "Ödeme işlemi başarısız. Lütfen kart bilgilerinizi kontrol ediniz.",
                        ProcessedAt = DateTime.Now
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ödeme işlemi sırasında hata: {TransactionId}", request.TransactionId);
                return new PaymentResult
                {
                    IsSuccess = false,
                    TransactionId = request.TransactionId,
                    Amount = request.Amount,
                    Message = "Ödeme işlemi sırasında teknik bir hata oluştu",
                    ProcessedAt = DateTime.Now
                };
            }
        }

        public async Task<PaymentResult> RefundPaymentAsync(string transactionId, decimal amount)
        {
            try
            {
                _logger.LogInformation("İade işlemi başlatılıyor: {TransactionId}", transactionId);

                // Mock iade işlemi
                await Task.Delay(1500);

                return new PaymentResult
                {
                    IsSuccess = true,
                    TransactionId = transactionId,
                    Amount = amount,
                    Message = "İade işlemi başarıyla gerçekleştirildi",
                    ProcessedAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İade işlemi sırasında hata: {TransactionId}", transactionId);
                throw;
            }
        }

        public async Task<PaymentStatus> GetPaymentStatusAsync(string transactionId)
        {
            try
            {
                // Mock durum sorgulama
                await Task.Delay(500);

                return new PaymentStatus
                {
                    TransactionId = transactionId,
                    Status = "COMPLETED",
                    Message = "İşlem tamamlandı"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ödeme durumu sorgulanırken hata: {TransactionId}", transactionId);
                throw;
            }
        }
    }

    public class PaymentRequest
    {
        public string TransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "TRY";
        public string CardNumber { get; set; } = string.Empty;
        public string CardHolderName { get; set; } = string.Empty;
        public string ExpiryMonth { get; set; } = string.Empty;
        public string ExpiryYear { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "CREDIT_CARD";
        public string Description { get; set; } = string.Empty;
        public int EczaneId { get; set; }
    }

    public class PaymentResult
    {
        public bool IsSuccess { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
        public string? ErrorCode { get; set; }
    }

    public class PaymentStatus
    {
        public string TransactionId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CheckedAt { get; set; } = DateTime.Now;
    }
} 