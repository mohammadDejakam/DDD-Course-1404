using System;
using System.Collections.Generic;
using Framework.Domain;

namespace Catalog.Domain.Product
{
    public class ProductCode : ValueObject
    {
        private ProductCode()
        { }

        public string Value { get; private set; }

        public ProductCode(string categoryCode, string countryCode)
        {
            if (string.IsNullOrEmpty(categoryCode))
                throw new ArgumentException();
            if (string.IsNullOrEmpty(countryCode))
                throw new ArgumentException();

            Value = $"{countryCode}{categoryCode}";
        }

        protected override IEnumerable<object> GetEqualityAttribute()
        {
            yield return Value;
        }
    }
}