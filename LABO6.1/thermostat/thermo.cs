namespace thermostat
{
    public class thermo
    {
        private double m_temperature ;
        public const double MAX_TEMPERATURE = 35;
        public const double MIN_TEMPERATURE = 5;
        private const double DEFAULT_TEMPERATURE = 20;


        public double Temperature { 
            get {
                return m_temperature;
            } }

        public void Augmenter()
        {
            if (Temperature + 1 > MAX_TEMPERATURE)
            {
                m_temperature = MAX_TEMPERATURE;
            }
            else
            {
                m_temperature++;
            }
        }
        public void Diminuer()
        {
            if (Temperature - 1 < MIN_TEMPERATURE)
            {
                m_temperature = MIN_TEMPERATURE;
            }
            else
            {
                m_temperature--;
            }
        }
            public thermo()
            {
            m_temperature = DEFAULT_TEMPERATURE;
        }
    }
}
