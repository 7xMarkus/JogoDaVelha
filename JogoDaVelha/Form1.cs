namespace JogoDaVelha
{
    public partial class Form1 : Form
    {

        int counter = 0;
        int vitoriascontadorX;
        int vitoriascontadorO;
        public Form1()
        {
            InitializeComponent();
        }

        private void limparBtns(object sender, EventArgs e)
        {
            col1lin1.Text = "";
            col1lin2.Text = "";
            col1lin3.Text = "";
            col2lin1.Text = "";
            col2lin2.Text = "";
            col2lin3.Text = "";
            col3lin1.Text = "";
            col3lin2.Text = "";
            col3lin3.Text = "";
        }

        private void pararBtns(object sender, EventArgs e)
        {
            col1lin1.Enabled = false;
            col1lin2.Enabled = false;
            col1lin3.Enabled = false;
            col2lin1.Enabled = false;
            col2lin2.Enabled = false;
            col2lin3.Enabled = false;
            col3lin1.Enabled = false;
            col3lin2.Enabled = false;
            col3lin3.Enabled = false;

        }

        private void vencedor(object sender, EventArgs e)
        {
            if (col1lin1.Text == "X" && col2lin1.Text == "X" && col3lin1.Text == "X" || //horizontal superior
                col1lin1.Text == "X" && col1lin2.Text == "X" && col1lin3.Text == "X" || //vertical esquerda
                col1lin2.Text == "X" && col2lin2.Text == "X" && col3lin2.Text == "X" || //horizontal centro
                col2lin1.Text == "X" && col2lin2.Text == "X" && col2lin3.Text == "X" || //vertical centro
                col1lin3.Text == "X" && col2lin3.Text == "X" && col3lin3.Text == "X" || //horizontal inferior
                col3lin1.Text == "X" && col3lin2.Text == "X" && col3lin3.Text == "X" || //vertical direita
                col1lin1.Text == "X" && col2lin2.Text == "X" && col3lin3.Text == "X" || //cruzando canto sup direito ao inf esquerdo
                col3lin1.Text == "X" && col2lin2.Text == "X" && col1lin3.Text == "X")   //cruzando canto sup esquerdo ao inf direito
            {
                mensagem.Text = "X é o vencedor!";
                counter = 0;
                vitoriascontadorX++;
                vitoriasX.Text = vitoriascontadorX.ToString();
                vezDe.Text = "";
                pararBtns(sender, e);
            }
            else if (col1lin1.Text == "o" && col2lin1.Text == "o" && col3lin1.Text == "o" ||
                col1lin1.Text == "o" && col1lin2.Text == "o" && col1lin3.Text == "o" ||
                col1lin2.Text == "o" && col2lin2.Text == "o" && col3lin2.Text == "o" ||
                col2lin1.Text == "o" && col2lin2.Text == "o" && col2lin3.Text == "o" ||
                col1lin3.Text == "o" && col2lin3.Text == "o" && col3lin3.Text == "o" ||
                col3lin1.Text == "o" && col3lin2.Text == "o" && col3lin3.Text == "o" ||
                col1lin1.Text == "o" && col2lin2.Text == "o" && col3lin3.Text == "o" ||
                col3lin1.Text == "o" && col2lin2.Text == "o" && col1lin3.Text == "o")
            {
                mensagem.Text = "O é o vencedor!";
                counter = 0;
                vitoriascontadorO++;
                vitoriasO.Text = vitoriascontadorX.ToString();
                vezDe.Text = "";
                pararBtns(sender, e);
            }
            else if (counter == 9)
            {
                mensagem.Text = "Velha!";
                counter = 0;
                vezDe.Text = "";
                pararBtns(sender, e);
            }
        }

        private bool vezDoX(object sender, EventArgs e)
        {
            if (counter % 2 == 0 || counter == 0)
            {
                vezDe.Text = "X";
                return false;
            }
            else
            {
                vezDe.Text = "O";
                return true;
            }
        }

        private void col1lin1_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col1lin1.Text = "X";
            else
                col1lin1.Text = "o";
            vencedor(sender, e);
        }

        private void col2lin1_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col2lin1.Text = "X";
            else
                col2lin1.Text = "o";
            vencedor(sender, e);
        }

        private void col3lin1_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col3lin1.Text = "X";
            else
                col3lin1.Text = "o";
            vencedor(sender, e);
        }

        private void col1lin2_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col1lin2.Text = "X";
            else
                col1lin2.Text = "o";
            vencedor(sender, e);
        }

        private void col2lin2_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col2lin2.Text = "X";
            else
                col2lin2.Text = "o";
            vencedor(sender, e);
        }

        private void col3lin2_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col3lin2.Text = "X";
            else
                col3lin2.Text = "o";
            vencedor(sender, e);
        }

        private void col1lin3_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col1lin3.Text = "X";
            else
                col1lin3.Text = "o";
            vencedor(sender, e);
        }

        private void col2lin3_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col2lin3.Text = "X";
            else
                col2lin3.Text = "o";
            vencedor(sender, e);
        }

        private void col3lin3_Click(object sender, EventArgs e)
        {
            counter++;
            if (vezDoX(sender, e))
                col3lin3.Text = "X";
            else
                col3lin3.Text = "o";
            vencedor(sender, e);
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            limparBtns(sender, e);
            counter = 0;
            col1lin1.Enabled = true;
            col1lin2.Enabled = true;
            col1lin3.Enabled = true;
            col2lin1.Enabled = true;
            col2lin2.Enabled = true;
            col2lin3.Enabled = true;
            col3lin1.Enabled = true;
            col3lin2.Enabled = true;
            col3lin3.Enabled = true;
        }

        private void sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
