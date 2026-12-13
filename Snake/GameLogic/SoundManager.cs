using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows.Forms;
using System.Windows.Media;

namespace Snake
{
    public static class SoundManager
    {
        private static MediaPlayer bgmPlayer = new MediaPlayer();
        private static List<MediaPlayer> eatPlayers = new List<MediaPlayer>();
        private static int eatIndex = 0;

        private static MediaPlayer gameOverPlayer;
        private static MediaPlayer teleportPlayer;
        private static MediaPlayer victoryPlayer;

        public static float MusicVolume => Properties.Settings.Default.MusicVolume / 100f;
        public static float SfxVolume => Properties.Settings.Default.SfxVolume / 100f;
        /// <summary>
        /// обработчик звука
        /// </summary>
        public static void InitializeSounds()
        {
            string eatPath = ExtractResource(Properties.Resources.eat, "eat.wav");
            if (!string.IsNullOrEmpty(eatPath))
            {
                for (int i = 0; i < 5; i++)
                {
                    var p = new MediaPlayer();
                    p.Open(new Uri(eatPath));
                    eatPlayers.Add(p);
                }
            }
            gameOverPlayer = CreateSinglePlayer(ExtractResource(Properties.Resources.gameover, "gameover.wav"));
            teleportPlayer = CreateSinglePlayer(ExtractResource(Properties.Resources.tp, "tp.wav"));
            victoryPlayer = CreateSinglePlayer(ExtractResource(Properties.Resources.victory, "victory.wav"));
        }
        /// <summary>
        /// создает плеер для одиночных звуков
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private static MediaPlayer CreateSinglePlayer(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var p = new MediaPlayer();
            p.Open(new Uri(path));
            return p;
        }
        /// <summary>
        /// метод доступа
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private static string ExtractResource(UnmanagedMemoryStream resource, string fileName)
        {
            if (resource == null) return null;
            try
            {
                string tempPath = Path.Combine(Path.GetTempPath(), "SnakeGame_" + fileName);
                if (!File.Exists(tempPath))
                {
                    using (FileStream fileStream = File.Create(tempPath))
                    {
                        resource.CopyTo(fileStream);
                    }
                }
                return tempPath;
            }
            catch { return null; }
        }
        /// <summary>
        /// включение фоновой музыки
        /// </summary>
        /// <param name="resourceStream"></param>
        /// <param name="extension"></param>
        public static void PlayBgmFromResource(UnmanagedMemoryStream resourceStream, string extension = ".wav")
        {
            try
            {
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
            }
            catch { }
        }
        /// <summary>
        /// остановка фоновой музыки
        /// </summary>
        public static void StopBgm()
        {
            bgmPlayer.Stop();
        }
        /// <summary>
        /// воспроизведение звука еды
        /// </summary>
        public static void PlayEatSound()
        {
            if (eatPlayers.Count == 0) return;
            var player = eatPlayers[eatIndex];
            eatIndex = (eatIndex + 1) % eatPlayers.Count;

            player.Position = TimeSpan.Zero;
            player.Volume = SfxVolume;
            player.Play();
        }

        public static void PlayGameOverSound() => PlaySingle(gameOverPlayer);
        public static void PlayTeleportSound() => PlaySingle(teleportPlayer);
        public static void PlayVictorySound() => PlaySingle(victoryPlayer);
        /// <summary>
        /// воспроизведение одиночного звука
        /// </summary>
        /// <param name="player"></param>
        private static void PlaySingle(MediaPlayer player)
        {
            if (player == null) return;
            player.Position = TimeSpan.Zero;
            player.Volume = SfxVolume;
            player.Play();
        }
        /// <summary>
        /// изменение звука
        /// </summary>
        public static void UpdateVolumes()
        {
            bgmPlayer.Volume = MusicVolume;
            foreach (var p in eatPlayers) p.Volume = SfxVolume;
            if (gameOverPlayer != null) gameOverPlayer.Volume = SfxVolume;
            if (teleportPlayer != null) teleportPlayer.Volume = SfxVolume;
            if (victoryPlayer != null) victoryPlayer.Volume = SfxVolume;
        }
    }
}
