using calculatrice;
namespace labo6._1B

{
    public partial class Form1 : Form
    {
        Class1 calc;
        public Form1()
        {
            InitializeComponent();
            calc = new Class1();
                    
           

        }

        private void btm_plus_Click(object sender, EventArgs e)
        {
            calc.Precision = int.Parse( txt_pré.Text);

            double a = Convert.ToDouble(txt1.Text);
            double b = Convert.ToDouble(txt2.Text);

             calc.Additionner(a, b);

            lblresultat.Text = calc.Resultat;
        }

        private void btm_moin_Click(object sender, EventArgs e)
        {
            calc.Precision = int.Parse(txt_pré.Text);

            double a = Convert.ToDouble(txt1.Text);
            double b = Convert.ToDouble(txt2.Text);

            calc.Soustraire(a, b);

            lblresultat.Text = calc.Resultat;
        }

        private void btm_multi_Click(object sender, EventArgs e)
        {
            calc.Precision = int.Parse(txt_pré.Text);

            double a = Convert.ToDouble(txt1.Text);
            double b = Convert.ToDouble(txt2.Text);

            calc.Multiplier(a, b);

            lblresultat.Text = calc.Resultat;
        }

        private void btm_div_Click(object sender, EventArgs e)
        {
            calc.Precision = int.Parse(txt_pré.Text);

            double a = Convert.ToDouble(txt1.Text);
            double b = Convert.ToDouble(txt2.Text);

            calc.Diviser(a, b);

            lblresultat.Text = calc.Resultat;
        }
    }
}
