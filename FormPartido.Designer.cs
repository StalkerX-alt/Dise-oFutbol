namespace GestionPartidoFutbol
{
    partial class FormPartido
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            mnuPartido = new ToolStripMenuItem();
            mnuNuevo = new ToolStripMenuItem();
            mnuGuardar = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuSalir = new ToolStripMenuItem();
            mnuEquipos = new ToolStripMenuItem();
            mnuConfigurarEquipos = new ToolStripMenuItem();
            mnuHerramientas = new ToolStripMenuItem();
            mnuCambiarColor = new ToolStripMenuItem();
            mnuAyuda = new ToolStripMenuItem();
            mnuAcercaDe = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tsbNuevo = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            tsbGolLocal = new ToolStripButton();
            tsbGolVisitante = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            tsbGuardar = new ToolStripButton();
            tsbFinalizar = new ToolStripButton();
            tsbSalir = new ToolStripButton();
            grpMarcador = new GroupBox();
            lblEquipoLocalCaption = new Label();
            txtEquipoLocal = new TextBox();
            lblEquipoVisitanteCaption = new Label();
            txtEquipoVisitante = new TextBox();
            lblGolesLocal = new Label();
            lblGuion = new Label();
            lblGolesVisitante = new Label();
            lblEstadoCaption = new Label();
            lblEstado = new Label();
            grpInfo = new GroupBox();
            lblArbitroCaption = new Label();
            txtArbitro = new TextBox();
            lblEstadioCaption = new Label();
            txtEstadio = new TextBox();
            lblMinutoCaption = new Label();
            txtMinuto = new TextBox();
            grpUltimoEvento = new GroupBox();
            lblUltimoEvento = new Label();
            grpEventos = new GroupBox();
            lblEventosCaption = new Label();
            lblEventos = new Label();
            btnGolLocal = new Button();
            btnGolVisitante = new Button();
            btnTarjetaAmarilla = new Button();
            btnTarjetaRoja = new Button();
            btnReiniciar = new Button();
            statusStrip1 = new StatusStrip();
            lblEstadoSistemaCaption = new ToolStripStatusLabel();
            lblEstadoSistema = new ToolStripStatusLabel();
            saveFileDialog1 = new SaveFileDialog();
            colorDialog1 = new ColorDialog();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            grpMarcador.SuspendLayout();
            grpInfo.SuspendLayout();
            grpUltimoEvento.SuspendLayout();
            grpEventos.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            
            
            
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuPartido, mnuEquipos, mnuHerramientas, mnuAyuda });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1125, 30);
            menuStrip1.TabIndex = 0;
            
            
            
            mnuPartido.DropDownItems.AddRange(new ToolStripItem[] { mnuNuevo, mnuGuardar, toolStripSeparator1, mnuSalir });
            mnuPartido.Name = "mnuPartido";
            mnuPartido.Size = new Size(70, 24);
            mnuPartido.Text = "Partido";
            
            
            
            mnuNuevo.Name = "mnuNuevo";
            mnuNuevo.Size = new Size(145, 26);
            mnuNuevo.Text = "Nuevo";
            mnuNuevo.Click += mnuNuevo_Click;
            
            
            
            mnuGuardar.Name = "mnuGuardar";
            mnuGuardar.Size = new Size(145, 26);
            mnuGuardar.Text = "Guardar";
            mnuGuardar.Click += mnuGuardar_Click;
            
            
            
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(142, 6);
            
            
            
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(145, 26);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            
            
            
            mnuEquipos.DropDownItems.AddRange(new ToolStripItem[] { mnuConfigurarEquipos });
            mnuEquipos.Name = "mnuEquipos";
            mnuEquipos.Size = new Size(76, 24);
            mnuEquipos.Text = "Equipos";
            
            
            
            mnuConfigurarEquipos.Name = "mnuConfigurarEquipos";
            mnuConfigurarEquipos.Size = new Size(219, 26);
            mnuConfigurarEquipos.Text = "Configurar Equipos";
            mnuConfigurarEquipos.Click += mnuConfigurarEquipos_Click;
            
            
            
            mnuHerramientas.DropDownItems.AddRange(new ToolStripItem[] { mnuCambiarColor });
            mnuHerramientas.Name = "mnuHerramientas";
            mnuHerramientas.Size = new Size(112, 24);
            mnuHerramientas.Text = "Herramientas";
            
            
            
            mnuCambiarColor.Name = "mnuCambiarColor";
            mnuCambiarColor.Size = new Size(251, 26);
            mnuCambiarColor.Text = "Cambiar color de fondo";
            mnuCambiarColor.Click += mnuCambiarColor_Click;
            
            
            
            mnuAyuda.DropDownItems.AddRange(new ToolStripItem[] { mnuAcercaDe });
            mnuAyuda.Name = "mnuAyuda";
            mnuAyuda.Size = new Size(65, 24);
            mnuAyuda.Text = "Ayuda";
            
            
            
            mnuAcercaDe.Name = "mnuAcercaDe";
            mnuAcercaDe.Size = new Size(158, 26);
            mnuAcercaDe.Text = "Acerca de";
            mnuAcercaDe.Click += mnuAcercaDe_Click;
            
            
            
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbNuevo, toolStripSeparator2, tsbGolLocal, tsbGolVisitante, toolStripSeparator3, tsbGuardar, tsbFinalizar, tsbSalir });
            toolStrip1.Location = new Point(0, 30);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1125, 27);
            toolStrip1.TabIndex = 1;
            
            
            
            tsbNuevo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbNuevo.Image = Properties.Resources._6244120;
            tsbNuevo.Name = "tsbNuevo";
            tsbNuevo.Size = new Size(56, 24);
            tsbNuevo.Text = "Nuevo";
            tsbNuevo.Click += mnuNuevo_Click;
            
            
            
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 27);
            
            
            
            tsbGolLocal.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbGolLocal.Name = "tsbGolLocal";
            tsbGolLocal.Size = new Size(75, 24);
            tsbGolLocal.Text = "Gol Local";
            tsbGolLocal.Click += btnGolLocal_Click;
            
            
            
            tsbGolVisitante.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbGolVisitante.Name = "tsbGolVisitante";
            tsbGolVisitante.Size = new Size(97, 24);
            tsbGolVisitante.Text = "Gol Visitante";
            tsbGolVisitante.Click += btnGolVisitante_Click;
            
            
            
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 27);
            
            
            
            tsbGuardar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbGuardar.Name = "tsbGuardar";
            tsbGuardar.Size = new Size(66, 24);
            tsbGuardar.Text = "Guardar";
            tsbGuardar.Click += mnuGuardar_Click;
            
            
            
            tsbFinalizar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbFinalizar.Name = "tsbFinalizar";
            tsbFinalizar.Size = new Size(68, 24);
            tsbFinalizar.Text = "Finalizar";
            tsbFinalizar.Click += tsbFinalizar_Click;
            
            
            
            tsbSalir.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbSalir.Name = "tsbSalir";
            tsbSalir.Size = new Size(42, 24);
            tsbSalir.Text = "Salir";
            tsbSalir.Click += mnuSalir_Click;
            
            
            
            grpMarcador.Controls.Add(lblEquipoLocalCaption);
            grpMarcador.Controls.Add(txtEquipoLocal);
            grpMarcador.Controls.Add(lblEquipoVisitanteCaption);
            grpMarcador.Controls.Add(txtEquipoVisitante);
            grpMarcador.Controls.Add(lblGolesLocal);
            grpMarcador.Controls.Add(lblGuion);
            grpMarcador.Controls.Add(lblGolesVisitante);
            grpMarcador.Controls.Add(lblEstadoCaption);
            grpMarcador.Controls.Add(lblEstado);
            grpMarcador.Location = new Point(14, 81);
            grpMarcador.Margin = new Padding(3, 4, 3, 4);
            grpMarcador.Name = "grpMarcador";
            grpMarcador.Padding = new Padding(3, 4, 3, 4);
            grpMarcador.Size = new Size(686, 347);
            grpMarcador.TabIndex = 0;
            grpMarcador.TabStop = false;
            grpMarcador.Text = "MARCADOR";
            
            
            
            lblEquipoLocalCaption.AutoSize = true;
            lblEquipoLocalCaption.Location = new Point(23, 40);
            lblEquipoLocalCaption.Name = "lblEquipoLocalCaption";
            lblEquipoLocalCaption.Size = new Size(98, 20);
            lblEquipoLocalCaption.TabIndex = 0;
            lblEquipoLocalCaption.Text = "Equipo Local:";
            
            
            
            txtEquipoLocal.Location = new Point(23, 67);
            txtEquipoLocal.Margin = new Padding(3, 4, 3, 4);
            txtEquipoLocal.Name = "txtEquipoLocal";
            txtEquipoLocal.Size = new Size(251, 27);
            txtEquipoLocal.TabIndex = 1;
            txtEquipoLocal.Text = "Equipo Local";
            
            
            
            lblEquipoVisitanteCaption.AutoSize = true;
            lblEquipoVisitanteCaption.Location = new Point(389, 40);
            lblEquipoVisitanteCaption.Name = "lblEquipoVisitanteCaption";
            lblEquipoVisitanteCaption.Size = new Size(120, 20);
            lblEquipoVisitanteCaption.TabIndex = 2;
            lblEquipoVisitanteCaption.Text = "Equipo Visitante:";
            
            
            
            txtEquipoVisitante.Location = new Point(389, 67);
            txtEquipoVisitante.Margin = new Padding(3, 4, 3, 4);
            txtEquipoVisitante.Name = "txtEquipoVisitante";
            txtEquipoVisitante.Size = new Size(251, 27);
            txtEquipoVisitante.TabIndex = 3;
            txtEquipoVisitante.Text = "Equipo Visitante";
            
            
            
            lblGolesLocal.BorderStyle = BorderStyle.FixedSingle;
            lblGolesLocal.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblGolesLocal.Location = new Point(69, 133);
            lblGolesLocal.Name = "lblGolesLocal";
            lblGolesLocal.Size = new Size(160, 106);
            lblGolesLocal.TabIndex = 4;
            lblGolesLocal.Text = "0";
            lblGolesLocal.TextAlign = ContentAlignment.MiddleCenter;
            
            
            
            lblGuion.AutoSize = true;
            lblGuion.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGuion.Location = new Point(326, 160);
            lblGuion.Name = "lblGuion";
            lblGuion.Size = new Size(34, 46);
            lblGuion.TabIndex = 5;
            lblGuion.Text = "-";
            
            
            
            lblGolesVisitante.BorderStyle = BorderStyle.FixedSingle;
            lblGolesVisitante.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblGolesVisitante.Location = new Point(457, 133);
            lblGolesVisitante.Name = "lblGolesVisitante";
            lblGolesVisitante.Size = new Size(160, 106);
            lblGolesVisitante.TabIndex = 6;
            lblGolesVisitante.Text = "0";
            lblGolesVisitante.TextAlign = ContentAlignment.MiddleCenter;
            
            
            
            lblEstadoCaption.AutoSize = true;
            lblEstadoCaption.Location = new Point(297, 260);
            lblEstadoCaption.Name = "lblEstadoCaption";
            lblEstadoCaption.Size = new Size(57, 20);
            lblEstadoCaption.TabIndex = 7;
            lblEstadoCaption.Text = "Estado:";
            
            
            
            lblEstado.BackColor = Color.LightGreen;
            lblEstado.BorderStyle = BorderStyle.FixedSingle;
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEstado.Location = new Point(171, 287);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(343, 39);
            lblEstado.TabIndex = 8;
            lblEstado.Text = "PARTIDO EN CURSO";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            
            
            
            grpInfo.Controls.Add(lblArbitroCaption);
            grpInfo.Controls.Add(txtArbitro);
            grpInfo.Controls.Add(lblEstadioCaption);
            grpInfo.Controls.Add(txtEstadio);
            grpInfo.Controls.Add(lblMinutoCaption);
            grpInfo.Controls.Add(txtMinuto);
            grpInfo.Location = new Point(720, 81);
            grpInfo.Margin = new Padding(3, 4, 3, 4);
            grpInfo.Name = "grpInfo";
            grpInfo.Padding = new Padding(3, 4, 3, 4);
            grpInfo.Size = new Size(391, 347);
            grpInfo.TabIndex = 1;
            grpInfo.TabStop = false;
            grpInfo.Text = "INFORMACIÓN DEL PARTIDO";
            
            
            
            lblArbitroCaption.AutoSize = true;
            lblArbitroCaption.Location = new Point(23, 40);
            lblArbitroCaption.Name = "lblArbitroCaption";
            lblArbitroCaption.Size = new Size(59, 20);
            lblArbitroCaption.TabIndex = 0;
            lblArbitroCaption.Text = "Árbitro:";
            
            
            
            txtArbitro.Location = new Point(23, 67);
            txtArbitro.Margin = new Padding(3, 4, 3, 4);
            txtArbitro.Name = "txtArbitro";
            txtArbitro.Size = new Size(342, 27);
            txtArbitro.TabIndex = 1;
            
            
            
            lblEstadioCaption.AutoSize = true;
            lblEstadioCaption.Location = new Point(23, 127);
            lblEstadioCaption.Name = "lblEstadioCaption";
            lblEstadioCaption.Size = new Size(61, 20);
            lblEstadioCaption.TabIndex = 2;
            lblEstadioCaption.Text = "Estadio:";
            
            
            
            txtEstadio.Location = new Point(23, 153);
            txtEstadio.Margin = new Padding(3, 4, 3, 4);
            txtEstadio.Name = "txtEstadio";
            txtEstadio.Size = new Size(342, 27);
            txtEstadio.TabIndex = 3;
            
            
            
            lblMinutoCaption.AutoSize = true;
            lblMinutoCaption.Location = new Point(23, 213);
            lblMinutoCaption.Name = "lblMinutoCaption";
            lblMinutoCaption.Size = new Size(59, 20);
            lblMinutoCaption.TabIndex = 4;
            lblMinutoCaption.Text = "Minuto:";
            
            
            
            txtMinuto.Location = new Point(23, 240);
            txtMinuto.Margin = new Padding(3, 4, 3, 4);
            txtMinuto.Name = "txtMinuto";
            txtMinuto.ReadOnly = true;
            txtMinuto.Size = new Size(114, 27);
            txtMinuto.TabIndex = 5;
            txtMinuto.Text = "0";
            txtMinuto.TextAlign = HorizontalAlignment.Center;
            
            
            
            grpUltimoEvento.Controls.Add(lblUltimoEvento);
            grpUltimoEvento.Location = new Point(14, 441);
            grpUltimoEvento.Margin = new Padding(3, 4, 3, 4);
            grpUltimoEvento.Name = "grpUltimoEvento";
            grpUltimoEvento.Padding = new Padding(3, 4, 3, 4);
            grpUltimoEvento.Size = new Size(686, 133);
            grpUltimoEvento.TabIndex = 2;
            grpUltimoEvento.TabStop = false;
            grpUltimoEvento.Text = "ÚLTIMO EVENTO";
            
            
            
            lblUltimoEvento.BorderStyle = BorderStyle.FixedSingle;
            lblUltimoEvento.Font = new Font("Segoe UI", 10F);
            lblUltimoEvento.Location = new Point(23, 40);
            lblUltimoEvento.Name = "lblUltimoEvento";
            lblUltimoEvento.Size = new Size(640, 66);
            lblUltimoEvento.TabIndex = 0;
            lblUltimoEvento.Text = "(sin eventos registrados)";
            lblUltimoEvento.TextAlign = ContentAlignment.MiddleCenter;
            
            
            
            grpEventos.Controls.Add(lblEventosCaption);
            grpEventos.Controls.Add(lblEventos);
            grpEventos.Location = new Point(720, 441);
            grpEventos.Margin = new Padding(3, 4, 3, 4);
            grpEventos.Name = "grpEventos";
            grpEventos.Padding = new Padding(3, 4, 3, 4);
            grpEventos.Size = new Size(391, 133);
            grpEventos.TabIndex = 3;
            grpEventos.TabStop = false;
            grpEventos.Text = "EVENTOS DEL PARTIDO";
            
            
            
            lblEventosCaption.AutoSize = true;
            lblEventosCaption.Location = new Point(23, 33);
            lblEventosCaption.Name = "lblEventosCaption";
            lblEventosCaption.Size = new Size(141, 20);
            lblEventosCaption.TabIndex = 0;
            lblEventosCaption.Text = "Eventos registrados:";
            
            
            
            lblEventos.BorderStyle = BorderStyle.FixedSingle;
            lblEventos.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEventos.Location = new Point(160, 60);
            lblEventos.Name = "lblEventos";
            lblEventos.Size = new Size(68, 53);
            lblEventos.TabIndex = 1;
            lblEventos.Text = "0";
            lblEventos.TextAlign = ContentAlignment.MiddleCenter;
            
            
            
            btnGolLocal.Location = new Point(14, 600);
            btnGolLocal.Margin = new Padding(3, 4, 3, 4);
            btnGolLocal.Name = "btnGolLocal";
            btnGolLocal.Size = new Size(206, 53);
            btnGolLocal.TabIndex = 4;
            btnGolLocal.Text = "Gol Local";
            btnGolLocal.Click += btnGolLocal_Click;
            
            
            
            btnGolVisitante.Location = new Point(229, 600);
            btnGolVisitante.Margin = new Padding(3, 4, 3, 4);
            btnGolVisitante.Name = "btnGolVisitante";
            btnGolVisitante.Size = new Size(206, 53);
            btnGolVisitante.TabIndex = 5;
            btnGolVisitante.Text = "Gol Visitante";
            btnGolVisitante.Click += btnGolVisitante_Click;
            
            
            
            btnTarjetaAmarilla.BackColor = Color.Gold;
            btnTarjetaAmarilla.Location = new Point(443, 600);
            btnTarjetaAmarilla.Margin = new Padding(3, 4, 3, 4);
            btnTarjetaAmarilla.Name = "btnTarjetaAmarilla";
            btnTarjetaAmarilla.Size = new Size(206, 53);
            btnTarjetaAmarilla.TabIndex = 6;
            btnTarjetaAmarilla.Text = "Tarjeta Amarilla";
            btnTarjetaAmarilla.UseVisualStyleBackColor = false;
            btnTarjetaAmarilla.Click += btnTarjetaAmarilla_Click;
            
            
            
            btnTarjetaRoja.BackColor = Color.IndianRed;
            btnTarjetaRoja.Location = new Point(658, 600);
            btnTarjetaRoja.Margin = new Padding(3, 4, 3, 4);
            btnTarjetaRoja.Name = "btnTarjetaRoja";
            btnTarjetaRoja.Size = new Size(206, 53);
            btnTarjetaRoja.TabIndex = 7;
            btnTarjetaRoja.Text = "Tarjeta Roja";
            btnTarjetaRoja.UseVisualStyleBackColor = false;
            btnTarjetaRoja.Click += btnTarjetaRoja_Click;
            
            
            
            btnReiniciar.Location = new Point(873, 600);
            btnReiniciar.Margin = new Padding(3, 4, 3, 4);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(238, 53);
            btnReiniciar.TabIndex = 8;
            btnReiniciar.Text = "Reiniciar Marcador";
            btnReiniciar.Click += btnReiniciar_Click;
            
            
            
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblEstadoSistemaCaption, lblEstadoSistema });
            statusStrip1.Location = new Point(0, 707);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(1125, 26);
            statusStrip1.TabIndex = 9;
            
            
            
            lblEstadoSistemaCaption.Name = "lblEstadoSistemaCaption";
            lblEstadoSistemaCaption.Size = new Size(136, 20);
            lblEstadoSistemaCaption.Text = "Estado del sistema:";
            
            
            
            lblEstadoSistema.Name = "lblEstadoSistema";
            lblEstadoSistema.Size = new Size(40, 20);
            lblEstadoSistema.Text = "Listo";
            
            
            
            saveFileDialog1.Filter = "Archivo de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            saveFileDialog1.Title = "Guardar resumen del partido";
            
            
            
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            
            
            
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 733);
            Controls.Add(grpMarcador);
            Controls.Add(grpInfo);
            Controls.Add(grpUltimoEvento);
            Controls.Add(grpEventos);
            Controls.Add(btnGolLocal);
            Controls.Add(btnGolVisitante);
            Controls.Add(btnTarjetaAmarilla);
            Controls.Add(btnTarjetaRoja);
            Controls.Add(btnReiniciar);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormPartido";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Partido de Fútbol";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            grpMarcador.ResumeLayout(false);
            grpMarcador.PerformLayout();
            grpInfo.ResumeLayout(false);
            grpInfo.PerformLayout();
            grpUltimoEvento.ResumeLayout(false);
            grpEventos.ResumeLayout(false);
            grpEventos.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuPartido;
        private ToolStripMenuItem mnuNuevo;
        private ToolStripMenuItem mnuGuardar;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem mnuEquipos;
        private ToolStripMenuItem mnuConfigurarEquipos;
        private ToolStripMenuItem mnuHerramientas;
        private ToolStripMenuItem mnuCambiarColor;
        private ToolStripMenuItem mnuAyuda;
        private ToolStripMenuItem mnuAcercaDe;

        private ToolStrip toolStrip1;
        private ToolStripButton tsbNuevo;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbGolLocal;
        private ToolStripButton tsbGolVisitante;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton tsbGuardar;
        private ToolStripButton tsbFinalizar;
        private ToolStripButton tsbSalir;

        private GroupBox grpMarcador;
        private Label lblEquipoLocalCaption;
        private TextBox txtEquipoLocal;
        private Label lblEquipoVisitanteCaption;
        private TextBox txtEquipoVisitante;
        private Label lblGolesLocal;
        private Label lblGuion;
        private Label lblGolesVisitante;
        private Label lblEstadoCaption;
        private Label lblEstado;

        private GroupBox grpInfo;
        private Label lblArbitroCaption;
        private TextBox txtArbitro;
        private Label lblEstadioCaption;
        private TextBox txtEstadio;
        private Label lblMinutoCaption;
        private TextBox txtMinuto;

        private GroupBox grpUltimoEvento;
        private Label lblUltimoEvento;

        private GroupBox grpEventos;
        private Label lblEventosCaption;
        private Label lblEventos;

        private Button btnGolLocal;
        private Button btnGolVisitante;
        private Button btnTarjetaAmarilla;
        private Button btnTarjetaRoja;
        private Button btnReiniciar;

        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblEstadoSistemaCaption;
        private ToolStripStatusLabel lblEstadoSistema;

        private SaveFileDialog saveFileDialog1;
        private ColorDialog colorDialog1;
        private System.Windows.Forms.Timer timer1;
    }
}


