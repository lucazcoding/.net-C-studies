using System;
using System.Drawing;
using System.Windows.Forms;

public static class ScreenDarkener
{
    private static Form darkForm;
    private static float targetOpacity = 0.5f; // Nível de escurecimento (50%)

    public static void DarkenScreen(Form parentForm)
    {
        if (darkForm != null) return; // Evita múltiplas instâncias

        darkForm = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            WindowState = FormWindowState.Maximized,
            BackColor = Color.Black,
            Opacity = targetOpacity, // Define opacidade fixa (meio escuro)
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual
        };

        // Define o formulário escuro na mesma posição do formulário principal
        darkForm.Location = parentForm.Location;
        darkForm.Size = parentForm.Size;

        // Exibe atrás do formulário principal
        darkForm.Show();
        darkForm.SendToBack();
    }

    public static void ClearScreen()
    {
        if (darkForm != null)
        {
            darkForm.Close();
            darkForm.Dispose();
            darkForm = null;
        }
    }
}
