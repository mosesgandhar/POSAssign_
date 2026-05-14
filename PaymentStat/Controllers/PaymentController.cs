// PaymentController.cs
using PaymentsModel;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

public class PaymentController : ApiController
{
    [HttpPost]
    [Route("api/payment/send")]
    public async Task<IHttpActionResult> SendPayment(PaymentsModel.PaymentRequest request)
    {
        //for testing purpose
        // For testing, return a fake transaction response
        var fakeResponse = new PaymentResponse
        {
            TransactionId = Guid.NewGuid().ToString(), // generates a unique ID
            Status = "Success"
        };

        return Ok(fakeResponse);

        // Example: call payment gateway REST API
        using (var client = new HttpClient())
        {
            client.BaseAddress = new Uri("https://paymentsgateway.com/");
            var response = await client.PostAsJsonAsync("payments", request);

            if (!response.IsSuccessStatusCode)
                return BadRequest("Payment failed");

            var result = await response.Content.ReadAsAsync<PaymentsModel.PaymentResponse>();
            return Ok(result);
        }
    }

    [HttpGet]
    [Route("api/payment/status/{id}")]
    public async Task<IHttpActionResult> GetStatus(string id)
    {
        using (var client = new HttpClient())
        {
            client.BaseAddress = new Uri("https://paymentsgateway.com/");
            var response = await client.GetAsync($"payments/{id}/status");

            if (!response.IsSuccessStatusCode)
                return BadRequest("Status fetch failed");

            var result = await response.Content.ReadAsAsync<PaymentsModel.PaymentStatus>();
            return Ok(result);
        }
    }
}