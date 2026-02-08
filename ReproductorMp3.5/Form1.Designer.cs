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
            ((System.ComponentModel.ISupportInitialize)dgvMediaPlayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picNext).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPause).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBack).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPlay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrackBarVolume).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrackBarTimer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPlaylist).BeginInit();
            SuspendLayout();
            // 
            // dgvMediaPlayer
            // 
            dgvMediaPlayer.AllowUserToAddRows = false;
            dgvMediaPlayer.AllowUserToDeleteRows = false;
            dgvMediaPlayer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMediaPlayer.Columns.AddRange(new DataGridViewColumn[] { ColCover, ColTitle, ColArtist, ColAlbum, ColDuration, ColRute });
            dgvMediaPlayer.Location = new Point(12, 12);
            dgvMediaPlayer.Name = "dgvMediaPlayer";
            dgvMediaPlayer.ReadOnly = true;
            dgvMediaPlayer.RowHeadersWidth = 51;
            dgvMediaPlayer.Size = new Size(802, 318);
            dgvMediaPlayer.TabIndex = 0;
            // 
            // ColCover
            // 
            ColCover.HeaderText = "Portada";
            ColCover.MinimumWidth = 6;
            ColCover.Name = "ColCover";
            ColCover.ReadOnly = true;
            ColCover.Width = 125;
            // 
            // ColTitle
            // 
            ColTitle.HeaderText = "Titulo";
            ColTitle.MinimumWidth = 6;
            ColTitle.Name = "ColTitle";
            ColTitle.ReadOnly = true;
            ColTitle.Width = 125;
            // 
            // ColArtist
            // 
            ColArtist.HeaderText = "Artista";
            ColArtist.MinimumWidth = 6;
            ColArtist.Name = "ColArtist";
            ColArtist.ReadOnly = true;
            ColArtist.Width = 125;
            // 
            // ColAlbum
            // 
            ColAlbum.HeaderText = "Album";
            ColAlbum.MinimumWidth = 6;
            ColAlbum.Name = "ColAlbum";
            ColAlbum.ReadOnly = true;
            ColAlbum.Width = 125;
            // 
            // ColDuration
            // 
            ColDuration.HeaderText = "Duracion";
            ColDuration.MinimumWidth = 6;
            ColDuration.Name = "ColDuration";
            ColDuration.ReadOnly = true;
            ColDuration.Width = 125;
            // 
            // ColRute
            // 
            ColRute.HeaderText = "Ruta";
            ColRute.MinimumWidth = 6;
            ColRute.Name = "ColRute";
            ColRute.ReadOnly = true;
            ColRute.Width = 125;
            // 
            // picNext
            // 
            picNext.Image = (Image)resources.GetObject("picNext.Image");
            picNext.Location = new Point(335, 341);
            picNext.Name = "picNext";
            picNext.Size = new Size(32, 32);
            picNext.SizeMode = PictureBoxSizeMode.AutoSize;
            picNext.TabIndex = 1;
            picNext.TabStop = false;
            // 
            // picPause
            // 
            picPause.Image = (Image)resources.GetObject("picPause.Image");
            picPause.Location = new Point(297, 341);
            picPause.Name = "picPause";
            picPause.Size = new Size(32, 32);
            picPause.SizeMode = PictureBoxSizeMode.AutoSize;
            picPause.TabIndex = 2;
            picPause.TabStop = false;
            // 
            // picBack
            // 
            picBack.Image = (Image)resources.GetObject("picBack.Image");
            picBack.Location = new Point(221, 341);
            picBack.Name = "picBack";
            picBack.Size = new Size(32, 32);
            picBack.SizeMode = PictureBoxSizeMode.AutoSize;
            picBack.TabIndex = 3;
            picBack.TabStop = false;
            // 
            // picPlay
            // 
            picPlay.Image = (Image)resources.GetObject("picPlay.Image");
            picPlay.Location = new Point(259, 341);
            picPlay.Name = "picPlay";
            picPlay.Size = new Size(32, 32);
            picPlay.SizeMode = PictureBoxSizeMode.AutoSize;
            picPlay.TabIndex = 4;
            picPlay.TabStop = false;
            // 
            // TrackBarVolume
            // 
            TrackBarVolume.BackColor = SystemColors.ActiveBorder;
            TrackBarVolume.Location = new Point(12, 388);
            TrackBarVolume.Maximum = 100;
            TrackBarVolume.Name = "TrackBarVolume";
            TrackBarVolume.Size = new Size(169, 56);
            TrackBarVolume.TabIndex = 5;
            // 
            // TrackBarTimer
            // 
            TrackBarTimer.BackColor = SystemColors.ActiveBorder;
            TrackBarTimer.Location = new Point(359, 388);
            TrackBarTimer.Name = "TrackBarTimer";
            TrackBarTimer.Size = new Size(217, 56);
            TrackBarTimer.TabIndex = 6;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new Point(10, 450);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(111, 29);
            btnOpenFolder.TabIndex = 7;
            btnOpenFolder.Text = "Abrir carpeta";
            btnOpenFolder.UseVisualStyleBackColor = true;
            // 
            // btnSavePlaylist
            // 
            btnSavePlaylist.Location = new Point(127, 450);
            btnSavePlaylist.Name = "btnSavePlaylist";
            btnSavePlaylist.Size = new Size(139, 29);
            btnSavePlaylist.TabIndex = 8;
            btnSavePlaylist.Text = "Guardar Playlist";
            btnSavePlaylist.UseVisualStyleBackColor = true;
            // 
            // btnCargarPlaylist
            // 
            btnCargarPlaylist.Location = new Point(272, 450);
            btnCargarPlaylist.Name = "btnCargarPlaylist";
            btnCargarPlaylist.Size = new Size(111, 29);
            btnCargarPlaylist.TabIndex = 9;
            btnCargarPlaylist.Text = "Cargar Playlist";
            btnCargarPlaylist.UseVisualStyleBackColor = true;
            // 
            // btnOpenWindowsMedia
            // 
            btnOpenWindowsMedia.Location = new Point(389, 450);
            btnOpenWindowsMedia.Name = "btnOpenWindowsMedia";
            btnOpenWindowsMedia.Size = new Size(218, 29);
            btnOpenWindowsMedia.TabIndex = 10;
            btnOpenWindowsMedia.Text = "Reproductor Windows media";
            btnOpenWindowsMedia.UseVisualStyleBackColor = true;
            // 
            // txtLyrics
            // 
            txtLyrics.Location = new Point(829, 12);
            txtLyrics.Multiline = true;
            txtLyrics.Name = "txtLyrics";
            txtLyrics.Size = new Size(402, 318);
            txtLyrics.TabIndex = 11;
            // 
            // lblVolume
            // 
            lblVolume.AutoSize = true;
            lblVolume.BackColor = SystemColors.AppWorkspace;
            lblVolume.Location = new Point(187, 401);
            lblVolume.Name = "lblVolume";
            lblVolume.Size = new Size(91, 20);
            lblVolume.TabIndex = 12;
            lblVolume.Text = "Volume 50%";
            lblVolume.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTiempoActual
            // 
            lblTiempoActual.AutoSize = true;
            lblTiempoActual.BackColor = SystemColors.AppWorkspace;
            lblTiempoActual.Location = new Point(582, 401);
            lblTiempoActual.Name = "lblTiempoActual";
            lblTiempoActual.Size = new Size(44, 20);
            lblTiempoActual.TabIndex = 13;
            lblTiempoActual.Text = "00:00";
            lblTiempoActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAgregarAPlaylist
            // 
            btnAgregarAPlaylist.Location = new Point(10, 509);
            btnAgregarAPlaylist.Name = "btnAgregarAPlaylist";
            btnAgregarAPlaylist.Size = new Size(218, 29);
            btnAgregarAPlaylist.TabIndex = 14;
            btnAgregarAPlaylist.Text = "Agregar a playlist";
            btnAgregarAPlaylist.UseVisualStyleBackColor = true;
            // 
            // btnLimpiarPlaylist
            // 
            btnLimpiarPlaylist.Location = new Point(234, 509);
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
            dgvPlaylist.Location = new Point(729, 370);
            dgvPlaylist.Name = "dgvPlaylist";
            dgvPlaylist.ReadOnly = true;
            dgvPlaylist.RowHeadersWidth = 51;
            dgvPlaylist.Size = new Size(597, 318);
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
            lblPlaylistCanciones.Location = new Point(477, 513);
            lblPlaylistCanciones.Name = "lblPlaylistCanciones";
            lblPlaylistCanciones.Size = new Size(99, 20);
            lblPlaylistCanciones.TabIndex = 17;
            lblPlaylistCanciones.Text = "Volume 100%";
            lblPlaylistCanciones.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1624, 700);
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
        private DataGridViewImageColumn ColCover;
        private DataGridViewTextBoxColumn ColTitle;
        private DataGridViewTextBoxColumn ColArtist;
        private DataGridViewTextBoxColumn ColAlbum;
        private DataGridViewTextBoxColumn ColDuration;
        private DataGridViewTextBoxColumn ColRute;
        private Label lblTiempoActual;
        private Button btnAgregarAPlaylist;
        private Button btnLimpiarPlaylist;
        private DataGridView dgvPlaylist;
        private Label lblPlaylistCanciones;
        private DataGridViewTextBoxColumn ColPlaylistTitle;
        private DataGridViewTextBoxColumn ColPlaylistArtist;
        private DataGridViewTextBoxColumn ColPlaylistDuration;
        private DataGridViewTextBoxColumn ColPlaylistRute;
    }
}
