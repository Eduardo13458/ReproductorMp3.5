using NAudio.Wave;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using TagLib;

namespace ReproductorMp3._5
{
    public partial class Form1 : Form
    {
        private IWavePlayer? wavePlayer;
        private AudioFileReader? audioFileReader;
        private WaveOutEvent? _outputDevice;
        private bool isPlaying = false;
        private List<PlaylistSong> playlistTemporal = new List<PlaylistSong>();

        public Form1()
        {
            InitializeComponent();
            InitializeAudioPlayer();
            AttachEventHandlers();
            ConfigureDataGridView();
            
            // Ajustar cómo se muestra la portada en la celda
            ConfigureCoverColumn();
        }

        private void ConfigureCoverColumn()
        {
            if (dgvMediaPlayer.Columns["ColCover"] is DataGridViewImageColumn coverCol)
            {
                coverCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }

            // Ajustar altura de fila para que se vea mejor la imagen
            dgvMediaPlayer.RowTemplate.Height = 80;  // o más si quieres portadas más grandes
        }

        private void InitializeAudioPlayer()
        {
            wavePlayer = new WaveOutEvent();
            TrackBarVolume.Minimum = 0;
            TrackBarVolume.Maximum = 100;
            TrackBarVolume.Value = 20;
            lblVolume.Text = $"Volumen: {TrackBarVolume.Value}%";
        }

        private void ConfigureDataGridView()
        {
            dgvMediaPlayer.AllowUserToOrderColumns = false;
            dgvMediaPlayer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMediaPlayer.MultiSelect = true;
            dgvMediaPlayer.CellDoubleClick += DgvMediaPlayer_CellDoubleClick;
            dgvMediaPlayer.RowEnter += DgvMediaPlayer_RowEnter;
        }

        private void AttachEventHandlers()
        {
            picPlay.Click += PicPlay_Click;
            picPause.Click += PicPause_Click;
            picBack.Click += PicBack_Click;
            picNext.Click += PicNext_Click;
            TrackBarVolume.ValueChanged += TrackBarVolume_ValueChanged;
            TrackBarTimer.MouseUp += TrackBarTimer_MouseUp;
            timerTrackBarTimer.Tick += Timer1_Tick;
            timerTrackBarTimer.Interval = 500;
            this.FormClosing += Form1_FormClosing;
            btnOpenFolder.Click += BtnOpenFolder_Click;
            btnSavePlaylist.Click += BtnSavePlaylist_Click;
            btnCargarPlaylist.Click += BtnCargarPlaylist_Click;
            btnAgregarAPlaylist.Click += BtnAgregarAPlaylist_Click;
            btnLimpiarPlaylist.Click += BtnLimpiarPlaylist_Click;
            BtnBuscarLetra.Click += BtnBuscarLetra_Click;   // ← NUEVO
        }

        private async void BtnOpenFolder_Click(object? sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    await LoadMusicFromFolder(folderDialog.SelectedPath);
                }
            }
        }

        private async Task LoadMusicFromFolder(string folderPath)
        {
            try
            {
                DebugCheckCovers(folderPath);

                dgvMediaPlayer.Rows.Clear();
                string[] musicExtensions = { "*.mp3", "*.wav", "*.flac", "*.m4a" };
                var musicFiles = new List<string>();

                foreach (var extension in musicExtensions)
                {
                    musicFiles.AddRange(Directory.GetFiles(folderPath, extension, SearchOption.AllDirectories));
                }

                // Cambia la llamada a AddSongToGrid en LoadMusicFromFolder para usar await
                foreach (var filePath in musicFiles)
                {
                    try
                    {
                        var metadata = ExtractMetadata(filePath);
                        await AddSongToGrid(metadata, filePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al procesar {Path.GetFileName(filePath)}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                MessageBox.Show($"Se cargaron {dgvMediaPlayer.Rows.Count} canciones.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la carpeta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SongMetadata ExtractMetadata(string filePath)
        {
            var file = TagLib.File.Create(filePath);
            var metadata = new SongMetadata
            {
                Title = file.Tag.Title ?? Path.GetFileNameWithoutExtension(filePath),
                Artist = file.Tag.FirstPerformer ?? "Desconocido",
                Album = file.Tag.Album ?? "Desconocido",
                Duration = file.Properties.Duration.ToString(@"mm\:ss"),
                FilePath = filePath,
                Cover = ExtractCover(file)
            };

            return metadata;
        }

        private Image? ExtractCover(TagLib.File file)
        {
            try
            {
                if (file.Tag.Pictures == null || file.Tag.Pictures.Length <= 0)
                {
                    return null;
                }

                var picture = file.Tag.Pictures[0];
                byte[] imageData = picture.Data.Data;

                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    using (Image tempImage = Image.FromStream(ms))
                    {
                        Bitmap clonedImage = new Bitmap(tempImage);
                        return clonedImage;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error extrayendo portada: {ex.Message}");
                return null;
            }
        }

        private async Task AddSongToGrid(SongMetadata metadata, string filePath)
        {
            int rowIndex = dgvMediaPlayer.Rows.Add();

            // Placeholder inicial mientras se carga portada
            dgvMediaPlayer.Rows[rowIndex].Cells["ColCover"].Value = metadata.Cover ?? GetPlaceholderImage();
            dgvMediaPlayer.Rows[rowIndex].Cells["ColTitle"].Value = metadata.Title;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColArtist"].Value = metadata.Artist;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColAlbum"].Value = metadata.Album;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColDuration"].Value = metadata.Duration;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColRute"].Value = filePath;

            // Si ya tiene portada embebida, no buscamos online
            if (metadata.Cover != null)
                return;

            // Buscar portada online de forma asíncrona
            try
            {
                string artist = metadata.Artist ?? "";
                string album = metadata.Album ?? "";
                string title = metadata.Title ?? "";

                var onlineCover = await GetOnlineCoverAsync(artist, album, title);

                if (onlineCover != null)
                {
                    // Verificar que la fila siga existiendo (no se haya limpiado la grilla)
                    if (rowIndex >= 0 && rowIndex < dgvMediaPlayer.Rows.Count)
                    {
                        dgvMediaPlayer.Rows[rowIndex].Cells["ColCover"].Value = onlineCover;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error asignando portada online: {ex.Message}");
            }
        }

        private async void AddSongToGridFromPlaylist(PlaylistSong song)
        {
            if (!System.IO.File.Exists(song.FilePath))
            {
                return;
            }

            int rowIndex = dgvMediaPlayer.Rows.Add();
            dgvMediaPlayer.Rows[rowIndex].Cells["ColCover"].Value = GetPlaceholderImage();
            dgvMediaPlayer.Rows[rowIndex].Cells["ColTitle"].Value = song.Title;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColArtist"].Value = song.Artist;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColAlbum"].Value = song.Album;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColDuration"].Value = song.Duration;
            dgvMediaPlayer.Rows[rowIndex].Cells["ColRute"].Value = song.FilePath;

            try
            {
                string artist = song.Artist ?? "";
                string album = song.Album ?? "";
                string title = song.Title ?? "";

                var onlineCover = await GetOnlineCoverAsync(artist, album, title);

                if (onlineCover != null)
                {
                    if (rowIndex >= 0 && rowIndex < dgvMediaPlayer.Rows.Count)
                    {
                        dgvMediaPlayer.Rows[rowIndex].Cells["ColCover"].Value = onlineCover;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error asignando portada online desde playlist: {ex.Message}");
            }
        }

        private void AddSongToPlaylistGrid(PlaylistSong song)
        {
            int rowIndex = dgvPlaylist.Rows.Add();
            dgvPlaylist.Rows[rowIndex].Cells["ColPlaylistTitle"].Value = song.Title;
            dgvPlaylist.Rows[rowIndex].Cells["ColPlaylistArtist"].Value = song.Artist;
            dgvPlaylist.Rows[rowIndex].Cells["ColPlaylistDuration"].Value = song.Duration;
            dgvPlaylist.Rows[rowIndex].Cells["ColPlaylistRute"].Value = song.FilePath;
        }

        private Image GetPlaceholderImage()
        {
            Bitmap placeholder = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(placeholder))
            {
                g.Clear(Color.LightGray);
                g.DrawString("♪", new Font("Arial", 48), Brushes.Gray, new PointF(20, 20));
            }
            return placeholder;
        }

        private void DgvMediaPlayer_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvMediaPlayer.Rows[e.RowIndex].Selected = true;
                PicPlay_Click(null, EventArgs.Empty);
            }
        }

        private async void DgvMediaPlayer_RowEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DisplaySongInfo(e.RowIndex);

                // Opcional: seguir mostrando info de debug
                var row = dgvMediaPlayer.Rows[e.RowIndex];
                string filePath = row.Cells["ColRute"].Value?.ToString() ?? "";
                DebugMetadata(filePath);

                // Ya NO llamamos a LoadLyricsAsync aquí
                // await LoadLyricsAsync(e.RowIndex);
            }
        }

        private void DebugMetadata(string filePath)
        {
            try
            {
                var file = TagLib.File.Create(filePath);

                Debug.WriteLine("=== INFORMACIÓN EXACTA DEL ARCHIVO ===");
                Debug.WriteLine($"Archivo: {Path.GetFileName(filePath)}");
                Debug.WriteLine($"Título (raw): '{file.Tag.Title}'");
                Debug.WriteLine($"Artista (raw): '{file.Tag.FirstPerformer}'");
                Debug.WriteLine($"Álbum (raw): '{file.Tag.Album}'");
                Debug.WriteLine($"Todos los artistas: {string.Join(", ", file.Tag.Performers ?? Array.Empty<string>())}");
                Debug.WriteLine("====================================");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al leer metadatos: {ex.Message}");
            }
        }

        private void DisplaySongInfo(int rowIndex)
        {
            var row = dgvMediaPlayer.Rows[rowIndex];
            string title = row.Cells["ColTitle"].Value?.ToString() ?? "Desconocido";
            string artist = row.Cells["ColArtist"].Value?.ToString() ?? "Desconocido";

            this.Text = $"Reproductor MP3 - {title} - {artist}";

            // NUEVO: actualizar portada principal
            var coverObj = row.Cells["ColCover"].Value;
            if (coverObj is Image img)
            {
                PicPortadaPrincipal.Image = img;
            }
            else
            {
                PicPortadaPrincipal.Image = GetPlaceholderImage();
            }
        }

        private async Task LoadLyricsAsync(int rowIndex)
        {
            try
            {
                var row = dgvMediaPlayer.Rows[rowIndex];
                string title = row.Cells["ColTitle"].Value?.ToString() ?? "";
                string artist = row.Cells["ColArtist"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(artist))
                {
                    txtLyrics.Text = "No se pudo obtener información de la canción.";
                    return;
                }

                txtLyrics.Text = "Buscando letra...";

                string? lyrics = await GetLyricsAsync(artist, title);

                if (string.IsNullOrWhiteSpace(lyrics))
                {
                    txtLyrics.Text = "Letra no disponible para esta canción.";
                    return;
                }

                txtLyrics.Text = lyrics;
            }
            catch (Exception ex)
            {
                txtLyrics.Text = $"Error al buscar letra: {ex.Message}";
            }
        }

        private async Task<string?> GetLyricsAsync(string artist, string title)
        {
            try
            {
                using var httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(15)
                };

                string cleanArtist = CleanString(artist);
                string cleanTitle = CleanString(title);

                Debug.WriteLine($"Buscando letra en lyrics.ovh: '{cleanArtist}' - '{cleanTitle}'");

                var lyrics = await TryLyricsOVH(httpClient, cleanArtist, cleanTitle);
                if (lyrics != null)
                {
                    return lyrics;
                }

                lyrics = await TryChartLyrics(httpClient, cleanArtist, cleanTitle);
                if (lyrics != null)
                {
                    return lyrics;
                }

                lyrics = await TryAZLyrics(httpClient, cleanArtist, cleanTitle);
                return lyrics;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en GetLyricsAsync: {ex.Message}");
                return null;
            }
        }

        private async Task<string?> TryLyricsOVH(HttpClient httpClient, string artist, string title)
        {
            try
            {
                string url = $"https://api.lyrics.ovh/v1/{Uri.EscapeDataString(artist)}/{Uri.EscapeDataString(title)}";
                Debug.WriteLine($"URL lyrics.ovh: {url}");

                var response = await httpClient.GetAsync(url);

                Debug.WriteLine($"Status lyrics.ovh: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                    return null;

                string jsonContent = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(jsonContent);
                if (!doc.RootElement.TryGetProperty("lyrics", out JsonElement lyricsElement))
                    return null;

                string? rawLyrics = lyricsElement.GetString();
                if (string.IsNullOrWhiteSpace(rawLyrics))
                    return null;

                // Normalizar saltos de línea
                string formatted = rawLyrics
                    .Replace("\r\n", "\n")
                    .Replace("\r", "\n")
                    .Replace("\\n", "\n")
                    .TrimEnd();

                return formatted;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"lyrics.ovh error: {ex.Message}");
                return null;
            }
        }

        private async Task<string?> TryChartLyrics(HttpClient httpClient, string artist, string title)
        {
            try
            {
                string url = $"https://api.chartlyrics.com/apiv1/search/lyric.json?artist={Uri.EscapeDataString(artist)}&song={Uri.EscapeDataString(title)}";
                Debug.WriteLine($"URL ChartLyrics: {url}");

                var response = await httpClient.GetAsync(url);

                Debug.WriteLine($"Status ChartLyrics: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                    return null;

                string jsonContent = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(jsonContent);
                if (!doc.RootElement.TryGetProperty("lyrics", out JsonElement lyricsElement))
                    return null;

                string? rawLyrics = lyricsElement.GetString();
                if (string.IsNullOrWhiteSpace(rawLyrics))
                    return null;

                // Normalizar saltos de línea
                string formatted = rawLyrics
                    .Replace("\r\n", "\n")
                    .Replace("\r", "\n")
                    .Replace("\\n", "\n")
                    .TrimEnd();

                return formatted;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ChartLyrics error: {ex.Message}");
                return null;
            }
        }

        private async Task<string?> TryAZLyrics(HttpClient httpClient, string artist, string title)
        {
            try
            {
                string url = $"https://www.azlyrics.com/lyrics/{Uri.EscapeDataString(artist)}/{Uri.EscapeDataString(title)}.html";
                Debug.WriteLine($"URL AZLyrics: {url}");

                var response = await httpClient.GetAsync(url);

                Debug.WriteLine($"Status AZLyrics: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                    return null;

                string htmlContent = await response.Content.ReadAsStringAsync();

                // Extraer la letra usando expresiones regulares
                var match = System.Text.RegularExpressions.Regex.Match(htmlContent, @"<div class=""Lyrics"".*?>(?<lyrics>.*?)</div>", System.Text.RegularExpressions.RegexOptions.Singleline);
                if (!match.Success)
                    return null;

                string rawLyrics = match.Groups["lyrics"].Value;

                // Limpiar la letra extraída
                string cleanedLyrics = System.Text.RegularExpressions.Regex.Replace(rawLyrics, "<.*?>", "").Trim();

                return cleanedLyrics;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AZLyrics error: {ex.Message}");
                return null;
            }
        }

        private string CleanString(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            // Remover: (feat. Artist), [Remix], etc.
            var cleaned = System.Text.RegularExpressions.Regex.Replace(
                input, 
                @"\s*[\(\[].*?[\)\]].*?$|feat\.|ft\.|remix|remaster|version", 
                "", 
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            ).Trim();

            // Remover espacios múltiples
            cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"\s+", " ");

            return cleaned;
        }

        private void PicPlay_Click(object? sender, EventArgs e)
        {
            if (dgvMediaPlayer.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor selecciona una canción.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? rutaArchivo = dgvMediaPlayer.SelectedRows[0].Cells["ColRute"].Value?.ToString();

            if (string.IsNullOrEmpty(rutaArchivo) || !System.IO.File.Exists(rutaArchivo))
            {
                MessageBox.Show("Archivo no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (wavePlayer?.PlaybackState == PlaybackState.Paused && isPlaying)
            {
                wavePlayer.Play();
            }
            else
            {
                StopPlayback();
                audioFileReader = new AudioFileReader(rutaArchivo);
                audioFileReader.Volume = TrackBarVolume.Value / 100f;

                wavePlayer?.Init(audioFileReader);
                wavePlayer?.Play();
                isPlaying = true;
                timerTrackBarTimer.Start();
            }
        }

        private void PicPause_Click(object? sender, EventArgs e)
        {
            if (wavePlayer?.PlaybackState == PlaybackState.Playing)
            {
                wavePlayer.Pause();
                timerTrackBarTimer.Stop();
            }
        }

        private void PicBack_Click(object? sender, EventArgs e)
        {
            StopPlayback();
            if (dgvMediaPlayer.SelectedRows.Count > 0)
            {
                int currentIndex = dgvMediaPlayer.SelectedRows[0].Index;
                if (currentIndex > 0)
                {
                    dgvMediaPlayer.ClearSelection();
                    dgvMediaPlayer.Rows[currentIndex - 1].Selected = true;
                }
            }
        }

        private void PicNext_Click(object? sender, EventArgs e)
        {
            StopPlayback();
            if (dgvMediaPlayer.SelectedRows.Count > 0)
            {
                int currentIndex = dgvMediaPlayer.SelectedRows[0].Index;
                if (currentIndex < dgvMediaPlayer.Rows.Count - 1)
                {
                    dgvMediaPlayer.ClearSelection();
                    dgvMediaPlayer.Rows[currentIndex + 1].Selected = true;
                }
            }
        }

        private void StopPlayback()
        {
            wavePlayer?.Stop();
            isPlaying = false;
            timerTrackBarTimer.Stop();

            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
                audioFileReader = null;
            }

            foreach (DataGridViewRow row in dgvMediaPlayer.Rows)
            {
                if (row.Cells["ColCover"].Value is Image img && !(img is Bitmap))
                {
                    img?.Dispose();
                }
            }
        }

        private void TrackBarVolume_ValueChanged(object? sender, EventArgs e)
        {
            if (audioFileReader != null)
            {
                audioFileReader.Volume = TrackBarVolume.Value / 100f;
            }

            lblVolume.Text = $"Volumen: {TrackBarVolume.Value}%";
        }

        private void TrackBarTimer_MouseUp(object? sender, MouseEventArgs e)
        {
            if (audioFileReader != null)
            {
                audioFileReader.CurrentTime = TimeSpan.FromSeconds(TrackBarTimer.Value);
            }
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            if (audioFileReader != null && wavePlayer?.PlaybackState == PlaybackState.Playing)
            {
                TrackBarTimer.Maximum = (int)audioFileReader.TotalTime.TotalSeconds;
                TrackBarTimer.Value = (int)audioFileReader.CurrentTime.TotalSeconds;

                string currentTime = FormatTime(audioFileReader.CurrentTime);
                string totalTime = FormatTime(audioFileReader.TotalTime);
                lblTiempoActual.Text = $"{currentTime} / {totalTime}";
            }
        }

        private string FormatTime(TimeSpan time)
        {
            return $"{(int)time.TotalMinutes}:{time.Seconds:D2}";
        }

        private void BtnAgregarAPlaylist_Click(object? sender, EventArgs e)
        {
            if (dgvMediaPlayer.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor selecciona al menos una canción.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvMediaPlayer.SelectedRows)
            {
                var song = new PlaylistSong
                {
                    Title = row.Cells["ColTitle"].Value?.ToString() ?? "Desconocido",
                    Artist = row.Cells["ColArtist"].Value?.ToString() ?? "Desconocido",
                    Album = row.Cells["ColAlbum"].Value?.ToString() ?? "Desconocido",
                    Duration = row.Cells["ColDuration"].Value?.ToString() ?? "00:00",
                    FilePath = row.Cells["ColRute"].Value?.ToString() ?? ""
                };

                if (!playlistTemporal.Any(s => s.FilePath == song.FilePath))
                {
                    playlistTemporal.Add(song);
                    AddSongToPlaylistGrid(song);
                }
            }

            lblPlaylistCanciones.Text = $"Canciones en playlist: {playlistTemporal.Count}";
            MessageBox.Show($"Se agregaron {dgvMediaPlayer.SelectedRows.Count} canción(es) a la playlist.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLimpiarPlaylist_Click(object? sender, EventArgs e)
        {
            if (playlistTemporal.Count == 0)
            {
                MessageBox.Show("La playlist ya está vacía.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            playlistTemporal.Clear();
            dgvPlaylist.Rows.Clear();
            lblPlaylistCanciones.Text = "Canciones en playlist: 0";
            MessageBox.Show("Playlist limpiada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSavePlaylist_Click(object? sender, EventArgs e)
        {
            if (playlistTemporal.Count == 0)
            {
                MessageBox.Show("La playlist está vacía. Agrega canciones primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Playlist JSON (*.json)|*.json|M3U Playlist (*.m3u)|*.m3u";
                saveDialog.DefaultExt = "json";
                saveDialog.FileName = "Mi_Playlist";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (saveDialog.FileName.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase))
                        {
                            SavePlaylistM3U(saveDialog.FileName, playlistTemporal);
                        }
                        else
                        {
                            SavePlaylistJSON(saveDialog.FileName, playlistTemporal);
                        }

                        MessageBox.Show($"Playlist guardada correctamente con {playlistTemporal.Count} canciones.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al guardar la playlist: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnCargarPlaylist_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "Playlist Files (*.json;*.m3u)|*.json;*.m3u|JSON Playlist (*.json)|*.json|M3U Playlist (*.m3u)|*.m3u";
                openDialog.DefaultExt = "json";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<PlaylistSong>? songs = null;

                        if (openDialog.FileName.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase))
                        {
                            songs = LoadPlaylistM3U(openDialog.FileName);
                        }
                        else
                        {
                            songs = LoadPlaylistJSON(openDialog.FileName);
                        }

                        if (songs != null && songs.Count > 0)
                        {
                            dgvMediaPlayer.Rows.Clear();

                            foreach (var song in songs)
                            {
                                AddSongToGridFromPlaylist(song);
                            }

                            MessageBox.Show($"Playlist cargada correctamente con {songs.Count} canciones.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("La playlist no contiene canciones válidas.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar la playlist: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SavePlaylistJSON(string filePath, List<PlaylistSong> songs)
        {
            var playlist = new { Canciones = songs };
            var json = JsonSerializer.Serialize(playlist, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(filePath, json);
        }

        private void SavePlaylistM3U(string filePath, List<PlaylistSong> songs)
        {
            var lines = new List<string> { "#EXTM3U" };

            foreach (var song in songs)
            {
                lines.Add($"#EXTINF:-1,{song.Artist} - {song.Title}");
                lines.Add(song.FilePath);
            }

            System.IO.File.WriteAllLines(filePath, lines);
        }

        private List<PlaylistSong> LoadPlaylistJSON(string filePath)
        {
            var json = System.IO.File.ReadAllText(filePath);
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                var songs = new List<PlaylistSong>();
                var canciones = doc.RootElement.GetProperty("Canciones");

                foreach (var item in canciones.EnumerateArray())
                {
                    songs.Add(new PlaylistSong
                    {
                        Title = item.GetProperty("Title").GetString() ?? "Desconocido",
                        Artist = item.GetProperty("Artist").GetString() ?? "Desconocido",
                        Album = item.GetProperty("Album").GetString() ?? "Desconocido",
                        Duration = item.GetProperty("Duration").GetString() ?? "00:00",
                        FilePath = item.GetProperty("FilePath").GetString() ?? ""
                    });
                }

                return songs;
            }
        }

        private List<PlaylistSong> LoadPlaylistM3U(string filePath)
        {
            var songs = new List<PlaylistSong>();
            var lines = System.IO.File.ReadAllLines(filePath);
            var currentTitle = "";

            foreach (var line in lines)
            {
                if (line.StartsWith("#EXTINF:"))
                {
                    var parts = line.Split(',');
                    if (parts.Length > 1)
                    {
                        currentTitle = parts[1].Trim();
                    }
                }
                else if (!line.StartsWith("#") && !string.IsNullOrWhiteSpace(line))
                {
                    var fileInfo = new FileInfo(line);
                    songs.Add(new PlaylistSong
                    {
                        Title = currentTitle.Contains(" - ") ? currentTitle.Split(" - ")[1] : currentTitle,
                        Artist = currentTitle.Contains(" - ") ? currentTitle.Split(" - ")[0] : "Desconocido",
                        Album = "Desconocido",
                        Duration = "00:00",
                        FilePath = line
                    });
                }
            }

            return songs;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopPlayback();
            wavePlayer?.Dispose();
        }

        private void TrackBarVolume_Scroll(object? sender, EventArgs e)
        {
            TrackBarVolume_ValueChanged(sender, e);
        }

        private void btnOpenWindowsMedia_Click(object? sender, EventArgs e)
        {
            try
            {
                if (wavePlayer?.PlaybackState == PlaybackState.Playing)
                {
                    try
                    {
                        wavePlayer.Pause();
                    }
                    catch
                    {
                    }
                }

                if (dgvMediaPlayer.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecciona una canción para abrirla externamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var pathObj = dgvMediaPlayer.SelectedRows[0].Cells["ColRute"].Value;
                string? path = pathObj?.ToString();

                if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                {
                    MessageBox.Show("Archivo no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    var psi = new ProcessStartInfo(path)
                    {
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo abrir el archivo en el reproductor externo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir en reproductor externo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DebugCheckCovers(string folderPath)
        {
            try
            {
                var files = Directory.GetFiles(folderPath, "*.mp3", SearchOption.TopDirectoryOnly);

                foreach (var filePath in files)
                {
                    try
                    {
                        var file = TagLib.File.Create(filePath);
                        bool hasCover = file.Tag.Pictures != null && file.Tag.Pictures.Length > 0;
                        Debug.WriteLine($"{Path.GetFileName(filePath)}: Portada = {(hasCover ? "SÍ" : "NO")}");
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void btnOpenWindowsMedia_Click_1(object sender, EventArgs e)
        {
            btnOpenWindowsMedia_Click(sender, e);
        }

        private async void BtnBuscarLetra_Click(object? sender, EventArgs e)
        {
            if (dgvMediaPlayer.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una canción primero.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = dgvMediaPlayer.SelectedRows[0].Index;
            await LoadLyricsAsync(rowIndex);
        }

        private async Task<Image?> GetOnlineCoverAsync(string artist, string album, string title)
{
    try
    {
        using var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("ReproductorMp3.5/1.0 (https://github.com/)");

        // 1. Buscar release en MusicBrainz por artista + álbum (preferido)
        string query = string.Empty;

        if (!string.IsNullOrWhiteSpace(artist) && !string.IsNullOrWhiteSpace(album) && album != "Desconocido")
        {
            query = $"artist:{artist} AND release:{album}";
        }
        else if (!string.IsNullOrWhiteSpace(artist) && !string.IsNullOrWhiteSpace(title))
        {
            // Fallback: artista + título
            query = $"artist:{artist} AND recording:{title}";
        }
        else
        {
            return null;
        }

        string mbUrl = $"https://musicbrainz.org/ws/2/release/?query={Uri.EscapeDataString(query)}&fmt=json&limit=1";
        Debug.WriteLine($"MusicBrainz URL: {mbUrl}");

        var mbResponse = await httpClient.GetAsync(mbUrl);
        if (!mbResponse.IsSuccessStatusCode)
            return null;

        string mbJson = await mbResponse.Content.ReadAsStringAsync();
        using JsonDocument mbDoc = JsonDocument.Parse(mbJson);

        if (!mbDoc.RootElement.TryGetProperty("releases", out JsonElement releases) ||
            releases.GetArrayLength() == 0)
        {
            return null;
        }

        string? releaseId = releases[0].GetProperty("id").GetString();
        if (string.IsNullOrWhiteSpace(releaseId))
            return null;

        // 2. Cover Art Archive: obtener portada frontal
        string coverUrl = $"https://coverartarchive.org/release/{releaseId}/front-250";
        Debug.WriteLine($"CoverArt URL: {coverUrl}");

        var coverResponse = await httpClient.GetAsync(coverUrl);
        if (!coverResponse.IsSuccessStatusCode)
            return null;

        await using var coverStream = await coverResponse.Content.ReadAsStreamAsync();
        return Image.FromStream(coverStream);
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"GetOnlineCoverAsync error: {ex.Message}");
        return null;
    }
}
    }

    public class SongMetadata
    {
        public string? Title { get; set; }
        public string? Artist { get; set; }
        public string? Album { get; set; }
        public string? Duration { get; set; }
        public string? FilePath { get; set; }
        public Image? Cover { get; set; }
    }

    public class PlaylistSong
    {
        public string? Title { get; set; }
        public string? Artist { get; set; }
        public string? Album { get; set; }
        public string? Duration { get; set; }
        public string? FilePath { get; set; }
    }
}
