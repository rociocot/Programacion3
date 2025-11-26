using Opera3;
using System;
using System.Windows.Forms;

namespace Opera3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = Convert.ToInt32(txtNum1.Text);
                int num2 = Convert.ToInt32(txtNum2.Text);

                int resultado = 0;

                switch (cmbOperacion.SelectedItem.ToString())
                {
                    case "Sumar":
                        resultado = Calculadora.Sumar(num1, num2);
                        break;
                    case "Restar":
                        resultado = Calculadora.Restar(num1, num2);
                        break;
                    case "Multiplicar":
                        resultado = Calculadora.Multiplicar(num1, num2);
                        break;
                    case "Dividir":
                        resultado = Calculadora.Dividir(num1, num2);
                        break;
                }

                txtResultado.Text = resultado.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

