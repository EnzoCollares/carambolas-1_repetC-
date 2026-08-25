namespace Estruturas
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnTestar_Click(object sender, EventArgs e)
        {
            string usuario = "admin";
            string senha = "Tente123@";

            if (usuario == txtUsuario.Text & senha == txtSenha.Text)
            {
                frmCadastro cadastro = new frmCadastro();
                cadastro.FormBorderStyle = FormBorderStyle.None;
                cadastro.Bounds = Screen.PrimaryScreen.Bounds;
                cadastro.TopMost = true;
                cadastro.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!!", "Verificação",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
                );
                txtUsuario.Focus();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtSenha.Clear();
            txtUsuario.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            int i = 1;
            lsbMostra.Items.Clear();
            while (i <= 5)
            {
                int j = 1;
                while (j <= 10)
                {
                    lsbMostra.Items.Add(i + " x " + j + " = " + (i * j));
                    j++;
                }
                i++;
            }
        }

        private void btnDoWhile_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();
            string[] msgs = { "Wabalabadubdub", "Pindamonhangaba", "Catapimposo" };
            int i = 0;
            do
            {
                lsbMostra.Items.Add(msgs[i]);
                i++;
            } while (i < msgs.Length);
        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();
            for (int n = 2; n <= 30; n++)
            {
                bool p = true;
                for (int d = 2; d < n; d++)
                {
                    if (n % d == 0) { p = false; break; }
                }
                if (p) lsbMostra.Items.Add(n);
            }
        }

        private void btnForEach_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();
            int[] nums = { 10, 50, 2, 90, 20 };
            int maior = nums[0];
            int menor = nums[0];

            foreach (int x in nums)
            {
                if (x > maior) maior = x;
                if (x < menor) menor = x;
            }

            lsbMostra.Items.Add("Maior: " + maior);
            lsbMostra.Items.Add("Menor: " + menor);
        }

        private void btnBreak_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();
            for (int i = 50; i <= 400; i += 50)
            {
                lsbMostra.Items.Add(Math.Sqrt(i));
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();
            string caminho = @"C:\Users\alunofatec\Desktop\enzo e pedro\estruturas.Net PedrinhodoGrau & EnzoProGamerKwai123\7mw19xixwxfd1.jpeg";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(caminho) { UseShellExecute = true });
            lsbMostra.Items.Add("Imagem aberta!");
        }
    }
}