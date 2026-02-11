namespace ReproductorMp3._5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgvMediaPlayer = new DataGridView();
            ColCover = new DataGridViewImageColumn();
            ColTitle = new DataGridViewTextBoxColumn();
            ColArtist = new DataGridViewTextBoxColumn();
            ColAlbum = new DataGridViewTextBoxColumn();
            ColDuration = new DataGridViewTextBoxColumn();
            ColRute = new DataGridViewTextBoxColumn();
            picNext = new PictureBox();
            picPause = new PictureBox();
            picBack = new PictureBox();
            picPlay = new PictureBox();
            TrackBarVolume = new TrackBar();
            TrackBarTimer = new TrackBar();
            timerTrackBarTimer = new System.Windows.Forms.Timer(components);
            btnOpenFolder = new Button();
            btnSavePlaylist = new Button();
            btnCargarPlaylist = new Button();
            btnOpenWindowsMedia = new Button();
            txtLyrics = new TextBox();
            lblVolume = new Label();
            lblTiempoActual = new Label();
            btnAgregarAPlaylist = new Button();
            btnLimpiarPlaylist = new Button();
            dgvPlaylist = new DataGridView();
            ColPlaylistTitle = new DataGridViewTextBoxColumn();
            ColPlaylistArtist = new DataGridViewTextBoxColumn();
            ColPlaylistDuration = new DataGridViewTextBoxColumn();
            ColPlaylistRute = new DataGridViewTextBoxColumn();
            lblPlaylistCanciones = new Label();
            BtnBuscarLetra = new Button();
            PicPortadaPrincipal = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvMediaPlayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picNext).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPause).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBack).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPlay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrackBarVolume).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrackBarTimer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPlaylist).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicPortadaPrincipal).BeginInit();
            SuspendLayout();
            // 
            // dgvMediaPlayer
            // 
            dgvMediaPlayer.AllowUserToAddRows = false;
            dgvMediaPlayer.AllowUserToDeleteRows = false;
            dgvMediaPlayer.AllowUserToOrderColumns = true;
            dgvMediaPlayer.BackgroundColor = SystemColors.Highlight;
            dgvMediaPlayer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMediaPlayer.Columns.AddRange(new DataGridViewColumn[] { ColCover, ColTitle, ColArtist, ColAlbum, ColDuration, ColRute });
            dgvMediaPlayer.GridColor = Color.PowderBlue;
            dgvMediaPlayer.Location = new Point(50, 329);
            dgvMediaPlayer.Name = "dgvMediaPlayer";
            dgvMediaPlayer.RowHeadersWidth = 51;
            dgvMediaPlayer.RowTemplate.Height = 80;
            dgvMediaPlayer.Size = new Size(794, 287);
            dgvMediaPlayer.TabIndex = 0;
            // 
            // ColCover
            // 
            ColCover.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            ColCover.HeaderText = "Portada";
            ColCover.MinimumWidth = 6;
            ColCover.Name = "ColCover";
            ColCover.SortMode = DataGridViewColumnSortMode.Automatic;
            ColCover.Width = 125;
            // 
            // ColTitle
            // 
            ColTitle.HeaderText = "Titulo";
            ColTitle.MinimumWidth = 6;
            ColTitle.Name = "ColTitle";
            ColTitle.Width = 125;
            // 
            // ColArtist
            // 
            ColArtist.HeaderText = "Artista";
            ColArtist.MinimumWidth = 6;
            ColArtist.Name = "ColArtist";
            ColArtist.Width = 125;
            // 
            // ColAlbum
            // 
            ColAlbum.HeaderText = "Album";
            ColAlbum.MinimumWidth = 6;
            ColAlbum.Name = "ColAlbum";
            ColAlbum.Width = 125;
            // 
            // ColDuration
            // 
            ColDuration.HeaderText = "Duracion";
            ColDuration.MinimumWidth = 6;
            ColDuration.Name = "ColDuration";
            ColDuration.Width = 125;
            // 
            // ColRute
            // 
            ColRute.HeaderText = "Ruta";
            ColRute.MinimumWidth = 6;
            ColRute.Name = "ColRute";
            ColRute.Width = 125;
            // 
            // picNext
            // 
            picNext.Image = (Image)resources.GetObject("picNext.Image");
            picNext.Location = new Point(462, 642);
            picNext.Name = "picNext";
            picNext.Size = new Size(32, 32);
            picNext.SizeMode = PictureBoxSizeMode.AutoSize;
            picNext.TabIndex = 1;
            picNext.TabStop = false;
            // 
            // picPause
            // 
            picPause.Image = (Image)resources.GetObject("picPause.Image");
            picPause.Location = new Point(424, 642);
            picPause.Name = "picPause";
            picPause.Size = new Size(32, 32);
            picPause.SizeMode = PictureBoxSizeMode.AutoSize;
            picPause.TabIndex = 2;
            picPause.TabStop = false;
            // 
            // picBack
            // 
            picBack.Image = (Image)resources.GetObject("picBack.Image");
            picBack.Location = new Point(348, 642);
            picBack.Name = "picBack";
            picBack.Size = new Size(32, 32);
            picBack.SizeMode = PictureBoxSizeMode.AutoSize;
            picBack.TabIndex = 3;
            picBack.TabStop = false;
            // 
            // picPlay
            // 
            picPlay.Image = (Image)resources.GetObject("picPlay.Image");
            picPlay.Location = new Point(386, 642);
            picPlay.Name = "picPlay";
            picPlay.Size = new Size(32, 32);
            picPlay.SizeMode = PictureBoxSizeMode.AutoSize;
            picPlay.TabIndex = 4;
            picPlay.TabStop = false;
            // 
            // TrackBarVolume
            // 
            TrackBarVolume.BackColor = Color.DodgerBlue;
            TrackBarVolume.Location = new Point(128, 693);
            TrackBarVolume.Maximum = 100;
            TrackBarVolume.Name = "TrackBarVolume";
            TrackBarVolume.Size = new Size(171, 56);
            TrackBarVolume.TabIndex = 5;
            TrackBarVolume.Value = 20;
            // 
            // TrackBarTimer
            // 
            TrackBarTimer.BackColor = Color.DodgerBlue;
            TrackBarTimer.Location = new Point(477, 693);
            TrackBarTimer.Name = "TrackBarTimer";
            TrackBarTimer.Size = new Size(217, 56);
            TrackBarTimer.TabIndex = 6;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new Point(128, 755);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(111, 29);
            btnOpenFolder.TabIndex = 7;
            btnOpenFolder.Text = "Abrir carpeta";
            btnOpenFolder.UseVisualStyleBackColor = true;
            // 
            // btnSavePlaylist
            // 
            btnSavePlaylist.Location = new Point(245, 755);
            btnSavePlaylist.Name = "btnSavePlaylist";
            btnSavePlaylist.Size = new Size(139, 29);
            btnSavePlaylist.TabIndex = 8;
            btnSavePlaylist.Text = "Guardar Playlist";
            btnSavePlaylist.UseVisualStyleBackColor = true;
            // 
            // btnCargarPlaylist
            // 
            btnCargarPlaylist.Location = new Point(390, 755);
            btnCargarPlaylist.Name = "btnCargarPlaylist";
            btnCargarPlaylist.Size = new Size(111, 29);
            btnCargarPlaylist.TabIndex = 9;
            btnCargarPlaylist.Text = "Cargar Playlist";
            btnCargarPlaylist.UseVisualStyleBackColor = true;
            // 
            // btnOpenWindowsMedia
            // 
            btnOpenWindowsMedia.Location = new Point(507, 755);
            btnOpenWindowsMedia.Name = "btnOpenWindowsMedia";
            btnOpenWindowsMedia.Size = new Size(218, 29);
            btnOpenWindowsMedia.TabIndex = 10;
            btnOpenWindowsMedia.Text = "Reproductor Windows media";
            btnOpenWindowsMedia.UseVisualStyleBackColor = true;
            btnOpenWindowsMedia.Click += btnOpenWindowsMedia_Click_1;
            // 
            // txtLyrics
            // 
            txtLyrics.Location = new Point(862, 12);
            txtLyrics.Multiline = true;
            txtLyrics.Name = "txtLyrics";
            txtLyrics.ReadOnly = true;
            txtLyrics.Size = new Size(534, 318);
            txtLyrics.TabIndex = 11;
            txtLyrics.TextAlign = HorizontalAlignment.Center;
            // 
            // lblVolume
            // 
            lblVolume.AutoSize = true;
            lblVolume.BackColor = Color.WhiteSmoke;
            lblVolume.ForeColor = SystemColors.ActiveCaptionText;
            lblVolume.Location = new Point(305, 706);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new Size(91, 20);
            lblVolume.TabIndex = 12;
            lblVolume.Text = "Volume 20%";
            lblVolume.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTiempoActual
            // 
            lblTiempoActual.AutoSize = true;
            lblTiempoActual.BackColor = Color.WhiteSmoke;
            lblTiempoActual.ForeColor = SystemColors.ActiveCaptionText;
            lblTiempoActual.Location = new Point(700, 706);
            lblTiempoActual.Name = "lblTiempoActual";
            lblTiempoActual.Size = new Size(44, 20);
            lblTiempoActual.TabIndex = 13;
            lblTiempoActual.Text = "00:00";
            lblTiempoActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAgregarAPlaylist
            // 
            btnAgregarAPlaylist.Location = new Point(105, 831);
            btnAgregarAPlaylist.Name = "btnAgregarAPlaylist";
            btnAgregarAPlaylist.Size = new Size(218, 29);
            btnAgregarAPlaylist.TabIndex = 14;
            btnAgregarAPlaylist.Text = "Agregar a playlist";
            btnAgregarAPlaylist.UseVisualStyleBackColor = true;
            // 
            // btnLimpiarPlaylist
            // 
            btnLimpiarPlaylist.Location = new Point(329, 831);
            btnLimpiarPlaylist.Name = "btnLimpiarPlaylist";
            btnLimpiarPlaylist.Size = new Size(218, 29);
            btnLimpiarPlaylist.TabIndex = 15;
            btnLimpiarPlaylist.Text = "Limpiar Playlist";
            btnLimpiarPlaylist.UseVisualStyleBackColor = true;
            // 
            // dgvPlaylist
            // 
            dgvPlaylist.AllowUserToAddRows = false;
            dgvPlaylist.AllowUserToDeleteRows = false;
            dgvPlaylist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlaylist.Columns.AddRange(new DataGridViewColumn[] { ColPlaylistTitle, ColPlaylistArtist, ColPlaylistDuration, ColPlaylistRute });
            dgvPlaylist.Location = new Point(862, 336);
            dgvPlaylist.Name = "dgvPlaylist";
            dgvPlaylist.ReadOnly = true;
            dgvPlaylist.RowHeadersWidth = 51;
            dgvPlaylist.Size = new Size(534, 280);
            dgvPlaylist.TabIndex = 16;
            // 
            // ColPlaylistTitle
            // 
            ColPlaylistTitle.HeaderText = "Titulo";
            ColPlaylistTitle.MinimumWidth = 6;
            ColPlaylistTitle.Name = "ColPlaylistTitle";
            ColPlaylistTitle.ReadOnly = true;
            ColPlaylistTitle.Width = 125;
            // 
            // ColPlaylistArtist
            // 
            ColPlaylistArtist.HeaderText = "Artista";
            ColPlaylistArtist.MinimumWidth = 6;
            ColPlaylistArtist.Name = "ColPlaylistArtist";
            ColPlaylistArtist.ReadOnly = true;
            ColPlaylistArtist.Width = 125;
            // 
            // ColPlaylistDuration
            // 
            ColPlaylistDuration.HeaderText = "Numero";
            ColPlaylistDuration.MinimumWidth = 6;
            ColPlaylistDuration.Name = "ColPlaylistDuration";
            ColPlaylistDuration.ReadOnly = true;
            ColPlaylistDuration.Width = 125;
            // 
            // ColPlaylistRute
            // 
            ColPlaylistRute.HeaderText = "Ruta";
            ColPlaylistRute.MinimumWidth = 6;
            ColPlaylistRute.Name = "ColPlaylistRute";
            ColPlaylistRute.ReadOnly = true;
            ColPlaylistRute.Width = 125;
            // 
            // lblPlaylistCanciones
            // 
            lblPlaylistCanciones.AutoSize = true;
            lblPlaylistCanciones.BackColor = SystemColors.AppWorkspace;
            lblPlaylistCanciones.Location = new Point(1402, 341);
            lblPlaylistCanciones.Name = "lblPlaylistCanciones";
            lblPlaylistCanciones.Size = new Size(175, 20);
            lblPlaylistCanciones.TabIndex = 17;
            lblPlaylistCanciones.Text = "Canciones en la playlist 0";
            lblPlaylistCanciones.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BtnBuscarLetra
            // 
            BtnBuscarLetra.Location = new Point(553, 831);
            BtnBuscarLetra.Name = "BtnBuscarLetra";
            BtnBuscarLetra.Size = new Size(218, 29);
            BtnBuscarLetra.TabIndex = 18;
            BtnBuscarLetra.Text = "Buscar Letra";
            BtnBuscarLetra.UseVisualStyleBackColor = true;
            // 
            // PicPortadaPrincipal
            // 
            PicPortadaPrincipal.BackgroundImageLayout = ImageLayout.Center;
            PicPortadaPrincipal.Location = new Point(50, 12);
            PicPortadaPrincipal.Name = "PicPortadaPrincipal";
            PicPortadaPrincipal.Size = new Size(794, 311);
            PicPortadaPrincipal.TabIndex = 19;
            PicPortadaPrincipal.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1859, 1055);
            Controls.Add(PicPortadaPrincipal);
            Controls.Add(BtnBuscarLetra);
            Controls.Add(lblPlaylistCanciones);
            Controls.Add(dgvPlaylist);
            Controls.Add(btnLimpiarPlaylist);
            Controls.Add(btnAgregarAPlaylist);
            Controls.Add(lblTiempoActual);
            Controls.Add(lblVolume);
            Controls.Add(txtLyrics);
            Controls.Add(btnOpenWindowsMedia);
            Controls.Add(btnCargarPlaylist);
            Controls.Add(btnSavePlaylist);
            Controls.Add(btnOpenFolder);
            Controls.Add(TrackBarTimer);
            Controls.Add(TrackBarVolume);
            Controls.Add(picPlay);
            Controls.Add(picBack);
            Controls.Add(picPause);
            Controls.Add(picNext);
            Controls.Add(dgvMediaPlayer);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvMediaPlayer).EndInit();
            ((System.ComponentModel.ISupportInitialize)picNext).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPause).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBack).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPlay).EndInit();
            ((System.ComponentModel.ISupportInitialize)TrackBarVolume).EndInit();
            ((System.ComponentModel.ISupportInitialize)TrackBarTimer).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPlaylist).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicPortadaPrincipal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMediaPlayer;
        private PictureBox picNext;
        private PictureBox picPause;
        private PictureBox picBack;
        private PictureBox picPlay;
        private TrackBar TrackBarVolume;
        private TrackBar TrackBarTimer;
        private System.Windows.Forms.Timer timerTrackBarTimer;
        private Button btnOpenFolder;
        private Button btnSavePlaylist;
        private Button btnCargarPlaylist;
        private Button btnOpenWindowsMedia;
        private TextBox txtLyrics;
        private Label lblVolume;
        private Label lblTiempoActual;
        private Button btnAgregarAPlaylist;
        private Button btnLimpiarPlaylist;
        private DataGridView dgvPlaylist;
        private Label lblPlaylistCanciones;
        private DataGridViewTextBoxColumn ColPlaylistTitle;
        private DataGridViewTextBoxColumn ColPlaylistArtist;
        private DataGridViewTextBoxColumn ColPlaylistDuration;
        private DataGridViewTextBoxColumn ColPlaylistRute;
        private DataGridViewImageColumn ColCover;
        private DataGridViewTextBoxColumn ColTitle;
        private DataGridViewTextBoxColumn ColArtist;
        private DataGridViewTextBoxColumn ColAlbum;
        private DataGridViewTextBoxColumn ColDuration;
        private DataGridViewTextBoxColumn ColRute;
        private Button BtnBuscarLetra;
        private PictureBox PicPortadaPrincipal;
    }
}
