namespace calculatrice
{
    public class Class1
    {
        private double m_resultat;
       

        public const double RESULTAT_DEFAUT = 0;

        public int Precision { get; set; }
        public string Resultat
        {
            get
            {
                return String.Format("{0:N" + Precision + "}", m_resultat);
            }
        }


        public Class1() 
        {
        m_resultat = RESULTAT_DEFAUT;
        }


        public void  Additionner(double valA, double valB)
        {
            
                m_resultat = valA + valB;

          

        }
        public void Soustraire(double valA, double valB)
        {

            m_resultat = valA - valB;

        }
        public void Multiplier(double valA, double valB)
        {

            m_resultat = valA * valB;

        }
        public void Diviser(double valA, double valB)
        {

            m_resultat = valA / valB;

        }
    }
}
