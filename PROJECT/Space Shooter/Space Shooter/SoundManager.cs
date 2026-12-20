
using System;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;

namespace Space_Shooter
{
    public static class SoundManager
    {
        // NORMAL EXPLOSION SOUND
        public static void PlayExplosion()
        {
            PlaySound("BlastSound.wav");
        }

        // BOSS EXPLOSION SOUND
        public static void PlayBossExplosion()
        {
            PlaySound("FinalBlastSound.wav");
        }

        // COMMON SOUND PLAYER
        private static void PlaySound(string fileName)
        {
            string soundPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Music",
                fileName
            );

            if (!File.Exists(soundPath))
                return;

            try
            {
                AudioFileReader audio = new AudioFileReader(soundPath);
                WaveOutEvent player = new WaveOutEvent();

                player.PlaybackStopped += (s, e) =>
                {
                    player.Dispose();
                    audio.Dispose();
                };

                player.Init(audio);
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sound error: " + ex.Message
                );
            }
        }
    }
}
