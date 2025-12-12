using Microsoft.AspNetCore.Mvc;
using SoapCore;
using BillingServiceDotnet.Services;

namespace BillingServiceDotnet.Controllers
{
    [ApiController]
    [Route("soap")]
    public class SoapController : ControllerBase
    {
        private readonly IBillingService _billingService;

        public SoapController(IBillingService billingService)
        {
            _billingService = billingService;
        }

        /// <summary>
        /// Endpoint SOAP exposé via SoapCore.
        /// Le middleware SoapEndpoint dans Program.cs redirige toutes les requêtes SOAP ici.
        /// </summary>
        [HttpPost]
        public IActionResult HandleSoapRequest()
        {
            // Le traitement SOAP est automatiquement géré par SoapCore.
            return Ok();
        }
    }
}
