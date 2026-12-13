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
        private static bool isBgmPlaying = false;

        public static float MusicVolume => Properties.Settings.Default.MusicVolume / 100f;

        public static void PlayBgmFromResource(UnmanagedMemoryStream resourceStream, string extension = ".wav")
        {
            try
            {
                if (isBgmPlaying) return;
                string tempPath = Path.Combine(Path.GetTempPath(), "SnakeGame_BGM" + extension);

                if (!File.Exists(tempPath))
                {
                    using (FileStream fileStream = File.Create(tempPath))
                    {
                        resourceStream.CopyTo(fileStream);
                    }
                }

                bgmPlayer.Open(new Uri(tempPath));
                bgmPlayer.Volume = MusicVolume;
                bgmPlayer.MediaEnded += (s, e) => { bgmPlayer.Position = TimeSpan.Zero; bgmPlayer.Play(); };
                bgmPlayer.Play();
                isBgmPlaying = true;
            }
            catch {}
        }

        public static void StopBgm()
        {
            if (!isBgmPlaying) return;
            bgmPlayer.Stop();
            bgmPlayer.Close();
            isBgmPlaying = false;
        }
        public static void PlayEatSound()
        {
            try 
            { 
                new SoundPlayer(Properties.Resources.eat).Play(); 
            }
            catch { }
        }

        public static void PlayGameOverSound()
        {
            try
            {
                new SoundPlayer(Properties.Resources.gameover).Play();
            }
            catch { }
        }
        public static void PlayTeleportSound()
        {
            try
            {
                new SoundPlayer(Properties.Resources.tp).Play();
            }
            catch { }
        }
        public static void PlayVictorySound()
        {
            try
            {
                new SoundPlayer(Properties.Resources.victory).Play();
            }
            catch { }
        }

        public static void UpdateVolumes()
        {
            bgmPlayer.Volume = MusicVolume;
        }
    }
}
