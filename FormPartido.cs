namespace GestionPartidoFutbol
{
    public partial class FormPartido : Form
    {
      
        private int golesLocal = 0;
        private int golesVisitante = 0;
        private int minuto = 0;
        private int contadorEventos = 0;
        private bool partidoFinalizado = false;

        public FormPartido()
        {
            InitializeComponent();
        }

       

        private void mnuNuevo_Click(object? sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
                "¿Deseas iniciar un nuevo partido? Se perderán los datos actuales.",
                "Nuevo partido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            golesLocal = 0;
            golesVisitante = 0;
            minuto = 0;
            contadorEventos = 0;
            partidoFinalizado = false;

            lblGolesLocal.Text = "0";
            lblGolesVisitante.Text = "0";
            lblEventos.Text = "0";
            txtMinuto.Text = "0";
            lblUltimoEvento.Text = "(sin eventos registrados)";

            lblEstado.Text = "PARTIDO EN CURSO";
            lblEstado.BackColor = Color.LightGreen;

            txtEquipoLocal.Text = "Equipo Local";
            txtEquipoVisitante.Text = "Equipo Visitante";
            txtArbitro.Clear();
            txtEstadio.Clear();

            timer1.Start();
            lblEstadoSistema.Text = "Nuevo partido iniciado";
        }

        private void mnuGuardar_Click(object? sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

            string resumen =
                $"RESUMEN DEL PARTIDO{Environment.NewLine}" +
                $"====================={Environment.NewLine}" +
                $"{txtEquipoLocal.Text} {golesLocal} - {golesVisitante} {txtEquipoVisitante.Text}{Environment.NewLine}" +
                $"Árbitro: {txtArbitro.Text}{Environment.NewLine}" +
                $"Estadio: {txtEstadio.Text}{Environment.NewLine}" +
                $"Minuto: {minuto}{Environment.NewLine}" +
                $"Estado: {lblEstado.Text}{Environment.NewLine}" +
                $"Eventos registrados: {contadorEventos}{Environment.NewLine}" +
                $"Último evento: {lblUltimoEvento.Text}{Environment.NewLine}";

            try
            {
                File.WriteAllText(saveFileDialog1.FileName, resumen);
                lblEstadoSistema.Text = "Partido guardado en " + saveFileDialog1.FileName;
                MessageBox.Show("El partido se guardó correctamente.", "Guardar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el archivo: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuSalir_Click(object? sender, EventArgs e)
        {
            var confirmar = MessageBox.Show("¿Deseas salir de la aplicación?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                Close();
            }
        }

        private void tsbFinalizar_Click(object? sender, EventArgs e)
        {
            FinalizarPartido();
        }

        private void FinalizarPartido()
        {
            if (partidoFinalizado) return;

            var confirmar = MessageBox.Show("¿Deseas finalizar el partido?", "Finalizar partido",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;

            partidoFinalizado = true;
            timer1.Stop();
            lblEstado.Text = "PARTIDO FINALIZADO";
            lblEstado.BackColor = Color.LightCoral;
            lblEstadoSistema.Text = "Partido finalizado en el minuto " + minuto;
        }


        private void mnuConfigurarEquipos_Click(object? sender, EventArgs e)
        {
            txtEquipoLocal.Focus();
            txtEquipoLocal.SelectAll();
            MessageBox.Show("Edita los nombres de los equipos en los cuadros de texto del marcador.",
                "Configurar equipos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuCambiarColor_Click(object? sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                BackColor = colorDialog1.Color;
            }
        }

        private void mnuAcercaDe_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Sistema de Gestión de Partido de Fútbol" + Environment.NewLine +
                "Tarea de C# Windows Forms - Semana 3",
                "Acerca de",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        

        private void btnGolLocal_Click(object? sender, EventArgs e)
        {
            if (!PuedeRegistrarEvento()) return;

            golesLocal++;
            lblGolesLocal.Text = golesLocal.ToString();
            RegistrarEvento($"Gol de {txtEquipoLocal.Text} (min {minuto})");
        }

        private void btnGolVisitante_Click(object? sender, EventArgs e)
        {
            if (!PuedeRegistrarEvento()) return;

            golesVisitante++;
            lblGolesVisitante.Text = golesVisitante.ToString();
            RegistrarEvento($"Gol de {txtEquipoVisitante.Text} (min {minuto})");
        }

        private void btnTarjetaAmarilla_Click(object? sender, EventArgs e)
        {
            if (!PuedeRegistrarEvento()) return;

            string equipo = PreguntarEquipo();
            if (equipo == string.Empty) return;

            RegistrarEvento($"Tarjeta amarilla para {equipo} (min {minuto})");
        }

        private void btnTarjetaRoja_Click(object? sender, EventArgs e)
        {
            if (!PuedeRegistrarEvento()) return;

            string equipo = PreguntarEquipo();
            if (equipo == string.Empty) return;

            RegistrarEvento($"Tarjeta roja para {equipo} (min {minuto})");
        }

        private void btnReiniciar_Click(object? sender, EventArgs e)
        {
            var confirmar = MessageBox.Show("¿Deseas reiniciar el marcador a 0 - 0?", "Reiniciar marcador",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;

            golesLocal = 0;
            golesVisitante = 0;
            lblGolesLocal.Text = "0";
            lblGolesVisitante.Text = "0";
            RegistrarEvento("Marcador reiniciado");
        }

        private string PreguntarEquipo()
        {
            var resultado = MessageBox.Show(
                $"¿Sí para {txtEquipoLocal.Text} (Local) o No para {txtEquipoVisitante.Text} (Visitante)?",
                "Seleccionar equipo",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes) return txtEquipoLocal.Text;
            if (resultado == DialogResult.No) return txtEquipoVisitante.Text;
            return string.Empty;
        }

        private bool PuedeRegistrarEvento()
        {
            if (partidoFinalizado)
            {
                MessageBox.Show("El partido ya finalizó, no se pueden registrar más eventos.",
                    "Partido finalizado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void RegistrarEvento(string texto)
        {
            contadorEventos++;
            lblUltimoEvento.Text = texto;
            lblEventos.Text = contadorEventos.ToString();
            lblEstadoSistema.Text = "Evento registrado: " + texto;
        }

        

        private void timer1_Tick(object? sender, EventArgs e)
        {
            if (partidoFinalizado) return;

            minuto++;
            txtMinuto.Text = minuto.ToString();

            if (minuto >= 90)
            {
                timer1.Stop();
                partidoFinalizado = true;
                lblEstado.Text = "PARTIDO FINALIZADO";
                lblEstado.BackColor = Color.LightCoral;
                lblEstadoSistema.Text = "Partido finalizado automáticamente (minuto 90)";
            }
        }
    }
}

