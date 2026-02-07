using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using System.IO;


namespace ReproductorMp32
{
    public partial class Form1 : Form
    {
        // 🔹 VARIABLES GLOBALES
        WaveOutEvent outputDevice;
        AudioFileReader audioFile;
        List<string> listaCanciones = new List<string>();
        int indiceActual = 0;


        public Form1()
        {
            InitializeComponent();
            tbVolumen.Value = 50;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9F);


            // 🎵 Lista de canciones
            lstCanciones.BackColor = Color.FromArgb(45, 45, 45);
            lstCanciones.ForeColor = Color.White;
            lstCanciones.BorderStyle = BorderStyle.None;

            // 🎛 TrackBar volumen
            tbVolumen.BackColor = Color.FromArgb(30, 30, 30);
            tbVolumen.TickStyle = TickStyle.None;

            // ▶️ Botón Play (principal)
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.BackColor = Color.FromArgb(0, 120, 215);
            btnPlay.ForeColor = Color.White;

            // ⏸ Botón Pause
            btnPause.FlatStyle = FlatStyle.Flat;
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.BackColor = Color.FromArgb(60, 60, 60);
            btnPause.ForeColor = Color.White;

            // ⏮ Botón Anterior
            btnAnterior.FlatStyle = FlatStyle.Flat;
            btnAnterior.FlatAppearance.BorderSize = 0;
            btnAnterior.BackColor = Color.FromArgb(60, 60, 60);
            btnAnterior.ForeColor = Color.White;

            // ⏭ Botón Siguiente
            btnSiguiente.FlatStyle = FlatStyle.Flat;
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnSiguiente.BackColor = Color.FromArgb(60, 60, 60);
            btnSiguiente.ForeColor = Color.White;

            // 📂 Botón Cargar
            btnCargar.FlatStyle = FlatStyle.Flat;
            btnCargar.FlatAppearance.BorderSize = 0;
            btnCargar.BackColor = Color.FromArgb(80, 80, 80);
            btnCargar.ForeColor = Color.White;

            // 🏷 Labels
            lblCancion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCancion.ForeColor = Color.LightGreen;

        }
        // ▶️ MÉTODO PARA REPRODUCIR
        void Reproducir(string ruta)
        {
            outputDevice?.Stop();
            outputDevice?.Dispose();
            audioFile?.Dispose();

            outputDevice = new WaveOutEvent();
            audioFile = new AudioFileReader(ruta);
            audioFile.Volume = tbVolumen.Value / 100f;

            outputDevice.Init(audioFile);
            outputDevice.Play();

            lblCancion.Text = "Canción actual: " + Path.GetFileName(ruta);
        }


        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos MP3 (*.mp3)|*.mp3";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                listaCanciones = ofd.FileNames.ToList();
                lstCanciones.Items.Clear();

                foreach (var c in listaCanciones)
                    lstCanciones.Items.Add(Path.GetFileName(c));

                indiceActual = 0;
                Reproducir(listaCanciones[indiceActual]);

            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            outputDevice?.Play();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            outputDevice?.Pause();
        }

        private void tbVolumen_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
                audioFile.Volume = tbVolumen.Value / 100f;
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (listaCanciones.Count == 0) return;

            indiceActual = (indiceActual + 1) % listaCanciones.Count;
            Reproducir(listaCanciones[indiceActual]);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (listaCanciones.Count == 0) return;

            indiceActual--;
            if (indiceActual < 0)
                indiceActual = listaCanciones.Count - 1;

            Reproducir(listaCanciones[indiceActual]);
        }

        private void lstCanciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCanciones.SelectedIndex >= 0)
            {
                indiceActual = lstCanciones.SelectedIndex;
                Reproducir(listaCanciones[indiceActual]);
            }
        }
    }
}
