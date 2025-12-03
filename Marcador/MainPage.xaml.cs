namespace Marcador
{
    public partial class MainPage : ContentPage
    {
        int equipo1 = 0;

        int equipo2 = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void PuntoEq1Clicked(object sender, EventArgs e)
        {
            try
            {
                equipo1++;
                lblPuntosEq1.Text = equipo1.ToString();
                NombreEquipo1.Unfocus();
                NombreEquipo2.Unfocus();
            }
            catch (Exception ex)
            {

            }
        }

        private void PuntoEq2Clicked(object sender, EventArgs e)
        {
            try
            {
                equipo2++;
                lblPuntosEq2.Text = equipo2.ToString();
                NombreEquipo1.Unfocus();
                NombreEquipo2.Unfocus();
            }
            catch (Exception ex)
            {

            }
        }

        private void PuntoMenosEq1Clicked(object sender, EventArgs e)
        {
            try
            {
                if (equipo1 > 0)
                {
                    equipo1--;
                    lblPuntosEq1.Text = equipo1.ToString();
                    NombreEquipo1.Unfocus();
                    NombreEquipo2.Unfocus();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void PuntoMenosEq2Clicked(object sender, EventArgs e)
        {
            try
            {
                if (equipo2 > 0)
                {
                    equipo2--;
                    lblPuntosEq2.Text = equipo2.ToString();
                    NombreEquipo1.Unfocus();
                    NombreEquipo2.Unfocus();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void ReiniciarClicked(object sender, EventArgs e)
        {
            try
            {
                equipo1 = 0;
                equipo2 = 0;
                lblPuntosEq1.Text = equipo1.ToString();
                lblPuntosEq2.Text = equipo2.ToString();
                NombreEquipo1.Text = "";
                NombreEquipo2.Text = "";
                
            }
            catch (Exception ex)
            {
            }

        }

        private async void TerminarClicked(object sender, EventArgs e)
        {
            try
            {
                string nEquipo1 = string.IsNullOrWhiteSpace(NombreEquipo1.Text) ? "Equipo 1" : NombreEquipo1.Text;
                string nEquipo2 = string.IsNullOrWhiteSpace(NombreEquipo2.Text) ? "Equipo 2" : NombreEquipo2.Text;

                string mensaje;

                if (equipo1 > equipo2)
                    mensaje = $"🏆 {nEquipo1} ganó con {equipo1} puntos contra {equipo2}.";
                else if (equipo2 > equipo1)
                    mensaje = $"🏆 {nEquipo2} ganó con {equipo2} puntos contra {equipo1}.";
                else
                    mensaje = $"🤝 Empate entre {nEquipo1} y {nEquipo2} con {equipo1} puntos.";

                await Application.Current.MainPage.DisplayAlert("Resultado final", mensaje, "OK");
            }
            catch (Exception ex)
            {

            }
        }

    }
}
