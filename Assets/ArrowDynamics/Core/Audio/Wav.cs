using System;

namespace ArrowDynamics.Core
{
    /// <summary>Minimal RIFF/WAVE (16-bit PCM) reader and writer. Used for the on-disk audio cache and by the analysis tool.</summary>
    public static class Wav
    {
        /// <summary>Encodes interleaved float samples (-1..1) as a 16-bit PCM WAV file image.</summary>
        public static byte[] Encode(float[] samples, int sampleRate, int channels)
        {
            if (samples == null) throw new ArgumentNullException(nameof(samples));
            if (channels < 1) channels = 1;
            int dataBytes = samples.Length * 2;
            var b = new byte[44 + dataBytes];
            WriteAscii(b, 0, "RIFF");
            WriteInt(b, 4, 36 + dataBytes);
            WriteAscii(b, 8, "WAVE");
            WriteAscii(b, 12, "fmt ");
            WriteInt(b, 16, 16);
            WriteShort(b, 20, 1);
            WriteShort(b, 22, (short)channels);
            WriteInt(b, 24, sampleRate);
            WriteInt(b, 28, sampleRate * channels * 2);
            WriteShort(b, 32, (short)(channels * 2));
            WriteShort(b, 34, 16);
            WriteAscii(b, 36, "data");
            WriteInt(b, 40, dataBytes);
            int o = 44;
            for (int i = 0; i < samples.Length; i++)
            {
                float f = samples[i];
                if (!(f > -1f)) f = -1f;
                else if (f > 1f) f = 1f;
                int v = (int)Math.Round(f * 32767.0);
                b[o++] = (byte)(v & 0xFF);
                b[o++] = (byte)((v >> 8) & 0xFF);
            }
            return b;
        }

        /// <summary>Decodes a 16-bit PCM WAV image produced by <see cref="Encode"/>. Returns null if the data is not such a file.</summary>
        public static float[] Decode(byte[] wav, out int sampleRate, out int channels)
        {
            sampleRate = 0;
            channels = 0;
            if (wav == null || wav.Length < 44) return null;
            if (wav[0] != 'R' || wav[1] != 'I' || wav[2] != 'F' || wav[3] != 'F') return null;
            if (wav[8] != 'W' || wav[9] != 'A' || wav[10] != 'V' || wav[11] != 'E') return null;
            int pos = 12;
            int bits = 0;
            while (pos + 8 <= wav.Length)
            {
                int size = ReadInt(wav, pos + 4);
                int body = pos + 8;
                if (size < 0 || body + size > wav.Length) size = wav.Length - body;
                if (wav[pos] == 'f' && wav[pos + 1] == 'm' && wav[pos + 2] == 't')
                {
                    if (size < 16 || (wav[body] | (wav[body + 1] << 8)) != 1) return null;
                    channels = wav[body + 2] | (wav[body + 3] << 8);
                    sampleRate = ReadInt(wav, body + 4);
                    bits = wav[body + 14] | (wav[body + 15] << 8);
                }
                else if (wav[pos] == 'd' && wav[pos + 1] == 'a' && wav[pos + 2] == 't' && wav[pos + 3] == 'a')
                {
                    if (bits != 16 || channels < 1) return null;
                    int n = size / 2;
                    var s = new float[n];
                    for (int i = 0; i < n; i++)
                    {
                        short v = (short)(wav[body + i * 2] | (wav[body + i * 2 + 1] << 8));
                        s[i] = v / 32767f;
                    }
                    return s;
                }
                pos = body + size + (size & 1);
            }
            return null;
        }

        private static void WriteAscii(byte[] b, int o, string s)
        {
            for (int i = 0; i < s.Length; i++) b[o + i] = (byte)s[i];
        }

        private static void WriteInt(byte[] b, int o, int v)
        {
            b[o] = (byte)v; b[o + 1] = (byte)(v >> 8); b[o + 2] = (byte)(v >> 16); b[o + 3] = (byte)(v >> 24);
        }

        private static void WriteShort(byte[] b, int o, short v)
        {
            b[o] = (byte)v; b[o + 1] = (byte)(v >> 8);
        }

        private static int ReadInt(byte[] b, int o) => b[o] | (b[o + 1] << 8) | (b[o + 2] << 16) | (b[o + 3] << 24);
    }
}
