using OrderManagement.Api.Enums;
using System.Text.Json.Serialization;

namespace OrderManagement.Api.Entities
{
    public class Order
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public decimal TotalAmount { get; set; }
        [JsonIgnore]
        public DateTime OrderedAt { get; set; }
        public string Address { get; set; }
        public Status Status { get; set; }
    }
}
