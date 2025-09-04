using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace library
{
    public partial class bypass : Form
    {
        public bypass()
        {
            InitializeComponent();
        }

        private void Inject_Click(object sender, EventArgs e)
        {
            try
            {
                string caminhoExe = @"C:\Program Files (x86)\Steam\steamapps\common\Palia\Palia\Plugins\Libsodium\Source\ThirdParty\bin\x64\libsodium";
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = caminhoExe,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao executar o programa: " + ex.Message);
            }
        }

        private void Clean_Click(object sender, EventArgs e)
        {
            string caminhoBypass = @"C:\Program Files (x86)\Steam\steamapps\common\Palia\Palia\Plugins\VivoxCore\Source\ThirdParty\VivoxCoreLibrary\Windows\Release\x64\vivox.exe";
            string caminhoExe = @"C:\Program Files (x86)\Steam\steamapps\common\Palia\Palia\Plugins\Libsodium\Source\ThirdParty\bin\x64\libsodium";

            int totalDeletados = 0;
            StringBuilder erros = new StringBuilder();

            totalDeletados += DeletarLogs(caminhoBypass, erros);
            totalDeletados += DeletarLogs(caminhoExe, erros);

            string mensagemFinal = $"Foram deletados {totalDeletados} arquivos .log no total.";
            if (erros.Length > 0)
            {
                mensagemFinal += "\nErros ao deletar os seguintes arquivos:\n" + erros.ToString();
            }

            MessageBox.Show(mensagemFinal);
        }

        static int DeletarLogs(string caminhoExe, StringBuilder erros)
        {
            string pastaDoExe = Path.GetDirectoryName(caminhoExe);
            int count = 0;

            try
            {
                string[] arquivosLog = Directory.GetFiles(pastaDoExe, "*.log", SearchOption.AllDirectories);

                foreach (string arquivo in arquivosLog)
                {
                    if (DeletarArquivo(arquivo, erros))
                    {
                        count++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao acessar a pasta: " + pastaDoExe + "\n" + ex.Message);
            }

            return count;
        }

        static bool DeletarArquivo(string arquivo, StringBuilder erros)
        {
            try
            {
                File.Delete(arquivo);
                return true;
            }
            catch (Exception)
            {
                erros.AppendLine($"Não foi possível deletar: {arquivo}");
                return false;
            }
        }
    }
}
