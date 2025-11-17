namespace Cda.Header.Documentation
{
    public class ServiceEventGenerator
    {
        private readonly PerformerGenerator _performerGen;

        public ServiceEventGenerator(PerformerGenerator gen)
        {
            _performerGen = gen;
        }

        public ServiceEvent Create()
        {
            return new ServiceEvent
            {
                EffectiveTime = new Timestamp { Value = "202401011200" },
                Performer = _performerGen.Create()
            };
        }
    }
}
