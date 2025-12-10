using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BitsEFClasses.Models
{
    public partial class SupplierAddress
    {
        public int SupplierId { get; set; }
        public int AddressId { get; set; }
        public int AddressTypeId { get; set; }

        [JsonIgnore]
        public virtual Address Address { get; set; } = null!;

        public virtual AddressType AddressType { get; set; } = null!;
        public virtual Supplier Supplier { get; set; } = null!;
    }
}
