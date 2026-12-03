
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace eCommerce.Mvc.UI.Services;

public class RazorpayService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public RazorpayService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    // Create Razorpay Order
    public async Task<string> CreateOrderAsync(
        int amountInPaise,
        string receipt)
    {
        string keyId = _configuration["Razorpay:KeyId"]
            ?? throw new InvalidOperationException("Razorpay KeyId is missing.");

        string keySecret = _configuration["Razorpay:KeySecret"]
            ?? throw new InvalidOperationException("Razorpay KeySecret is missing.");

        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{keyId}:{keySecret}"));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.razorpay.com/v1/orders");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        var requestData = new
        {
            amount = amountInPaise,
            currency = "INR",
            receipt = receipt
        };

        string json = JsonSerializer.Serialize(requestData);

        request.Content = new StringContent(
            json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.SendAsync(request);

        string responseBody =
            await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(responseBody);

        return document.RootElement
            .GetProperty("id")
            .GetString()!;
    }

    // Verify Razorpay Payment Signature
    public bool VerifyPaymentSignature(
        string razorpayOrderId,
        string razorpayPaymentId,
        string razorpaySignature)
    {
        string keySecret = _configuration["Razorpay:KeySecret"]
            ?? throw new InvalidOperationException("Razorpay KeySecret is missing.");

        string message =
            $"{razorpayOrderId}|{razorpayPaymentId}";

        using var hmac = new HMACSHA256(
            Encoding.UTF8.GetBytes(keySecret));

        byte[] hash = hmac.ComputeHash(
            Encoding.UTF8.GetBytes(message));

        string expectedSignature =
            Convert.ToHexString(hash).ToLowerInvariant();

        try
        {
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(expectedSignature),
                Convert.FromHexString(razorpaySignature));
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
