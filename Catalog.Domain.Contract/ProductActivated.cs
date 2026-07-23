using Framework.Core;
using Framework.Core.Bus;

namespace Catalog.Domain.Contract
{
    public class ProductActivated : DomainEvent
    {
        public ProductActivated(Guid productId)
        {
            ProductId = productId;
        }

        public Guid ProductId { get; }
    }
}