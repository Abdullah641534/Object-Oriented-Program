
using System;
using System.IO;
using NAudio.Wave;

namespace Space_Shooter
{
    public static class MusicManager
    {
        private static AudioFileReader audioFile;
        private static WaveOutEvent outputDevice;

        public static void PlayMusic()
        {
            if (outputDevice != null)
            {
                if (outputDevice.PlaybackState == PlaybackState.Playing)
                    return;
            }

            string musicPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Music",
                "Beyond_the_Gravity_Well.mp3"
            );

            if (!File.Exists(musicPath))
                return;

            audioFile = new AudioFileReader(musicPath);

            outputDevice = new WaveOutEvent();

            outputDevice.Init(new LoopStream(audioFile));

            outputDevice.Volume = 0.9f;

            outputDevice.Play();
        }

        public static void StopMusic()
        {
            if (outputDevice != null)
            {
                outputDevice.Stop();
                outputDevice.Dispose();
                outputDevice = null;
            }

            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }
        }
    }

    public class LoopStream : WaveStream
    {
        private readonly WaveStream sourceStream;

        public LoopStream(WaveStream source)
        {
            sourceStream = source;
        }

        public override WaveFormat WaveFormat
        {
            get { return sourceStream.WaveFormat; }
        }

        public override long Length
        {
            get { return sourceStream.Length; }
        }

        public override long Position
        {
            get { return sourceStream.Position; }
            set { sourceStream.Position = value; }
        }

        public override int Read(
            byte[] buffer, int offset, int count)
        {
            int totalBytesRead = 0;

            while (totalBytesRead < count)
            {
                int bytesRead = sourceStream.Read(
                    buffer,
                    offset + totalBytesRead,
                    count - totalBytesRead
                );

                if (bytesRead == 0)
                {
                    sourceStream.Position = 0;
                    break;
                }

                totalBytesRead += bytesRead;
            }

            return totalBytesRead;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}
