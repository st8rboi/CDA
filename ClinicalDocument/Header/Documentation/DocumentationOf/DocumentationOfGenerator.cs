namespace Cda.Header.Documentation
{
    public class DocumentationOfGenerator
    {
        private readonly ServiceEventGenerator _serviceEventGen;

        public DocumentationOfGenerator(ServiceEventGenerator gen)
        {
            _serviceEventGen = gen;
        }

        public DocumentationOf Create()
        {
            return new DocumentationOf
            {
                ServiceEvent = _serviceEventGen.Create()
            };
        }
    }
}
