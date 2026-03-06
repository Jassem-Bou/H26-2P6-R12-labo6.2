using System.Security.Cryptography.X509Certificates;
using thermostat;
namespace labo6._1A
{
    public partial class Form1 : Form
    {
        thermo thermostat;

        public Form1()
        {
            InitializeComponent();
            thermostat = new thermo();

            lbltemp.Text = thermostat.Temperature.ToString();

        }

        private void btm_Aug_Click(object sender, EventArgs e)
        {
            

            thermostat.Augmenter();
            lbltemp.Text = thermostat.Temperature.ToString();
        }



        private void btm_dim_Click(object sender, EventArgs e)
        {
            

            thermostat.Diminuer();
            lbltemp.Text = thermostat.Temperature.ToString();
        }


    }
}
