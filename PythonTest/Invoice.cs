using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PythonTest
{
    public class Invoice
    {
        public string Id { get; set; }
        public string CustomerName { get; set; }
        public double Subtotal { get; set; }

        public Invoice() { }

        public void ApplyDiscount(double percent)
        {
            if (percent < 0 || percent > 1)
                throw new ArgumentOutOfRangeException(nameof(percent), "Percent must be between 0 and 1.");

            Subtotal -= Subtotal * percent;
        }
        public Invoice(string id, string customerName, double subtotal, double taxRate)
        {
            Id = id;
            CustomerName = customerName;
            Subtotal = subtotal;
        }
        public override string ToString()
        {
            return $"Invoice Id: {Id}, Customer: {CustomerName}, Subtotal: {Subtotal:C}";
        }

    }
}
