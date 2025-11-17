namespace Cda.Header.InFulfillmentOf
{
    public class InFulfillmentOfGenerator
    {
        public InFulfillmentOf Create()
        {
            return new InFulfillmentOf
            {
                Order = new Order
                {
                    Id = new Id { Root = "1.2.643.100.3", Extension = "ORD-123" }
                }
            };
        }
    }
}
