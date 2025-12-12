using System.Collections.Generic;
using BillingServiceDotnet.Models;

namespace BillingServiceDotnet.DTOs
{
    public class GetAllFeesResponse
    {
        public List<Fee> Fees { get; set; }
    }
}
