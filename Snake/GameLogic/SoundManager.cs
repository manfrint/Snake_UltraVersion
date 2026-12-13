using System;
using System.IO;
using System.Media;
using System.Windows.Forms;
using System.Windows.Media;

namespace Snake
{
    public static class SoundManager
    {
        private static MediaPlayer bgmPlayer = new MediaPlayer();

        public static float MusicVolume => Properties.Settings.Default.MusicVolume / 100f;

        public static void PlayBgm(string filePath)
        {
            try
            {
                bgmPlayer.Open(new Uri(Path.GetFullPath(filePath)));
                bgmPlayer.Volume = MusicVolume;
                bgmPlayer.MediaEnded += (s, e) => { bgmPlayer.Position = TimeSpan.Zero; bgmPlayer.Play(); };
                bgmPlayer.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка музыки: {ex.Message}");
            }
        }

        public static void StopBgm()
        {
            bgmPlayer.Stop();
            bgmPlayer.Close();
        }

        public static void PlayEatSound()
        {
            PlayEffect("Sounds/eat.wav");
        }

        public static void PlayGameOverSound()
        {
            PlayEffect("Sounds/gameover.wav");
        }

        private static void PlayEffect(string soundPath)
        {
            try
            {
                using (var player = new SoundPlayer(soundPath))
                {
                    player.Play();
                }
            }
            catch { }
        }

        public static void UpdateVolumes()
        {
            bgmPlayer.Volume = MusicVolume;
        }
    }
}
