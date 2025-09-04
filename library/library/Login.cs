using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace library
{
    public partial class Login : Form
    {
        private const string ID_PROCESSADOR_VALIDO = "BFEBFBFF000806D1";
        public Login()
        {
            InitializeComponent();
        }

        public static string ID_PROCESSADOR_VALIDO1 => ID_PROCESSADOR_VALIDO;

        private void button1_Click(object sender, EventArgs e)
        {
            string idProcessador = ObterIdDoProcessador();

            if (idProcessador == ID_PROCESSADOR_VALIDO)
            {
                // Abrir o novo form (bypass) em outro contexto e fechar Form1 corretamente
                this.Hide(); // Esconde o Form1 primeiro

                bypass formBypass = new bypass();
                formBypass.FormClosed += (s, args) => this.Close(); // Fecha Form1 quando bypass for fechado
                formBypass.Show();
            }
            else
            {
                MessageBox.Show("Processador não autorizado.", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string ObterIdDoProcessador()
        {
            try
            {
                string id = "";
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("select ProcessorId from Win32_Processor");

                foreach (ManagementObject obj in searcher.Get())
                {
                    id = obj["ProcessorId"]?.ToString();
                    break;
                }

                return id;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao obter ID do processador: " + ex.Message);
                return "";
            }
        }
    }
}

