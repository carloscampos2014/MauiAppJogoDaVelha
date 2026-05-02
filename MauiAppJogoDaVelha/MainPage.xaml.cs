namespace MauiAppJogoDaVelha;

public partial class MainPage : ContentPage
{
    private string vez = "X";
    private Color cor = Colors.Red;

    public MainPage()
    {
        InitializeComponent();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Button btr = (Button)sender;
        btr.Text = vez;
        btr.TextColor = cor;
        btr.IsEnabled = false;

        if (VerificarVitoria(vez))
        {
            DisplayAlertAsync("Fim de Jogo", $"Jogador {vez} venceu!", "OK");
            ReiniciarJogo();
        }
        else if (VerificarEmpate())
        {
            DisplayAlertAsync("Fim de Jogo", "Empate!", "OK");
            ReiniciarJogo();
        }
        else
        {
            vez = (vez == "X") ? "O" : "X";
            cor = (cor == Colors.Red) ? Colors.Blue : Colors.Red;
        }
    }

    private bool VerificarVitoria(string vez)
    {
        // Verificar linhas, colunas e diagonais
        return (btn10.Text == vez && btn11.Text == vez && btn12.Text == vez) ||
               (btn20.Text == vez && btn21.Text == vez && btn22.Text == vez) ||
               (btn30.Text == vez && btn31.Text == vez && btn32.Text == vez) ||
               (btn10.Text == vez && btn20.Text == vez && btn30.Text == vez) ||
               (btn11.Text == vez && btn21.Text == vez && btn31.Text == vez) ||
               (btn12.Text == vez && btn22.Text == vez && btn32.Text == vez) ||
               (btn10.Text == vez && btn21.Text == vez && btn32.Text == vez) ||
               (btn12.Text == vez && btn21.Text == vez && btn30.Text == vez);
    }

    private bool VerificarEmpate()
    {
        return !btn10.IsEnabled && !btn11.IsEnabled && !btn12.IsEnabled &&
               !btn20.IsEnabled && !btn21.IsEnabled && !btn22.IsEnabled &&
               !btn30.IsEnabled && !btn31.IsEnabled && !btn32.IsEnabled;
    }

    private void ReiniciarJogo()
    {
        btn10.Text = btn11.Text = btn12.Text = "";
        btn20.Text = btn21.Text = btn22.Text = "";
        btn30.Text = btn31.Text = btn32.Text = "";
        btn10.IsEnabled = btn11.IsEnabled = btn12.IsEnabled =
        btn20.IsEnabled = btn21.IsEnabled = btn22.IsEnabled =
        btn30.IsEnabled = btn31.IsEnabled = btn32.IsEnabled = true;
        vez = "X";
        cor = Colors.Red;
    }
}
