using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stripe;
using Stripe.Checkout;

namespace MyApp.Namespace
{
    public class CheckoutModel : PageModel
    {
        [BindProperty]
        public string ProductName { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnPost()
        {
            try
            {
                if (string.IsNullOrEmpty(ProductName))
                {
                    ErrorMessage = "No product selected.";
                    return Page();
                }

                var priceInPaise = ProductName switch
                {
                    "Wheel Covers" => 45000,
                    "Seat Covers" => 350000,
                    "Floor Mats" => 150000,
                    "Car Fresheners" => 25000,
                    "Car Cleaning Kit" => 28000,
                    _ => 10000
                };

                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "inr",
                            UnitAmount = priceInPaise,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = ProductName
                            },
                        },
                        Quantity = 1,
                    },
                },
                    Mode = "payment",
                    SuccessUrl = $"{Request.Scheme}://{Request.Host}/Success",
                    CancelUrl = $"{Request.Scheme}://{Request.Host}/Product",
                };

                var service = new SessionService();
                var session = service.Create(options);

                Response.Headers.Add("Location", session.Url);
                return new StatusCodeResult(303);
            }
            catch (StripeException stripeEx)
            {
                ErrorMessage = "Payment setup failed. Try again.";
                return Page();
            }
            catch (Exception)
            {
                ErrorMessage = "Something went wrong. Please try again.";
                return Page();
            }
        }
    }
}
