using System;
using System.IO;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Minimal animated GIF89a writer for shareable replays: fixed 6×7×6 colour cube palette with
    /// ordered dithering (so quantising a frame is a table lookup, cheap enough for a phone) and
    /// standard variable-width LZW. Pure managed code, runs on a worker thread.
    /// </summary>
    public sealed class GifEncoder
    {
        private const int RLevels = 6, GLevels = 7, BLevels = 6; // 252 colours
        private readonly Stream _out;
        private readonly int _w, _h;
        private bool _finished;

        private static readonly int[] Bayer =
        {
             0,  8,  2, 10,
            12,  4, 14,  6,
             3, 11,  1,  9,
            15,  7, 13,  5,
        };

        public GifEncoder(Stream output, int width, int height, bool loop = true)
        {
            _out = output;
            _w = width;
            _h = height;
            WriteAscii("GIF89a");
            WriteShort(width);
            WriteShort(height);
            _out.WriteByte(0xF7); // global colour table, 8 bits per channel, 256 entries
            _out.WriteByte(0);    // background colour index
            _out.WriteByte(0);    // pixel aspect ratio
            byte[] palette = BuildPalette();
            _out.Write(palette, 0, palette.Length);
            if (loop)
            {
                _out.WriteByte(0x21); _out.WriteByte(0xFF); _out.WriteByte(11);
                WriteAscii("NETSCAPE2.0");
                _out.WriteByte(3); _out.WriteByte(1); WriteShort(0); _out.WriteByte(0);
            }
        }

        public static byte[] BuildPalette()
        {
            var p = new byte[256 * 3];
            int i = 0;
            for (int r = 0; r < RLevels; r++)
                for (int g = 0; g < GLevels; g++)
                    for (int b = 0; b < BLevels; b++)
                    {
                        p[i++] = (byte)(r * 255 / (RLevels - 1));
                        p[i++] = (byte)(g * 255 / (GLevels - 1));
                        p[i++] = (byte)(b * 255 / (BLevels - 1));
                    }
            return p;
        }

        /// <summary>
        /// Converts RGB565 pixels (row 0 at the BOTTOM, as GPU read-backs deliver them) to palette
        /// indices with row 0 at the top, as GIF wants them.
        /// </summary>
        public static void Quantise565(ushort[] src, byte[] dst, int w, int h)
        {
            for (int y = 0; y < h; y++)
            {
                int srcRow = (h - 1 - y) * w, dstRow = y * w;
                for (int x = 0; x < w; x++)
                {
                    ushort c = src[srcRow + x];
                    int r = ((c >> 11) & 31) * 255 / 31, g = ((c >> 5) & 63) * 255 / 63, b = (c & 31) * 255 / 31;
                    int d = Bayer[(y & 3) * 4 + (x & 3)]; // 0..15
                    int ri = (r * (RLevels - 1) * 16 + d * 255) / (255 * 16);
                    int gi = (g * (GLevels - 1) * 16 + d * 255) / (255 * 16);
                    int bi = (b * (BLevels - 1) * 16 + d * 255) / (255 * 16);
                    if (ri >= RLevels) ri = RLevels - 1;
                    if (gi >= GLevels) gi = GLevels - 1;
                    if (bi >= BLevels) bi = BLevels - 1;
                    dst[dstRow + x] = (byte)((ri * GLevels + gi) * BLevels + bi);
                }
            }
        }

        /// <summary>Appends one frame of palette indices (width × height, top row first).</summary>
        public void AddFrame(byte[] indices, int delayCentiseconds)
        {
            if (_finished) throw new InvalidOperationException("GIF already finished.");
            if (indices.Length < _w * _h) throw new ArgumentException("Frame is smaller than the image.");

            // Graphic control extension: delay, no transparency, no disposal.
            _out.WriteByte(0x21); _out.WriteByte(0xF9); _out.WriteByte(4);
            _out.WriteByte(0);
            WriteShort(Math.Max(2, delayCentiseconds));
            _out.WriteByte(0); _out.WriteByte(0);

            // Image descriptor.
            _out.WriteByte(0x2C);
            WriteShort(0); WriteShort(0); WriteShort(_w); WriteShort(_h);
            _out.WriteByte(0);

            WriteLzw(indices, _w * _h);
        }

        public void Finish()
        {
            if (_finished) return;
            _finished = true;
            _out.WriteByte(0x3B);
            _out.Flush();
        }

        private void WriteAscii(string s) { for (int i = 0; i < s.Length; i++) _out.WriteByte((byte)s[i]); }
        private void WriteShort(int v) { _out.WriteByte((byte)(v & 0xFF)); _out.WriteByte((byte)((v >> 8) & 0xFF)); }

        // ------------------------------------------------------------------ LZW
        private const int MinCodeSize = 8;
        private const int HashSize = 5003;

        private readonly int[] _hashKey = new int[HashSize];
        private readonly int[] _hashCode = new int[HashSize];
        private readonly byte[] _block = new byte[255];
        private int _blockLen;
        private int _bitBuffer, _bitCount;

        private void WriteLzw(byte[] data, int count)
        {
            _out.WriteByte(MinCodeSize);
            const int clear = 1 << MinCodeSize, eoi = clear + 1;
            int codeSize = MinCodeSize + 1, next = eoi + 1, maxCode = (1 << codeSize);
            _blockLen = 0; _bitBuffer = 0; _bitCount = 0;
            for (int i = 0; i < HashSize; i++) _hashKey[i] = -1;

            Emit(clear, codeSize);
            int prefix = data[0];
            for (int i = 1; i < count; i++)
            {
                int c = data[i];
                int key = (c << 12) | prefix;
                int h = (c << 4) ^ prefix;
                if (h >= HashSize) h %= HashSize;
                bool found = false;
                while (_hashKey[h] != -1)
                {
                    if (_hashKey[h] == key) { prefix = _hashCode[h]; found = true; break; }
                    h++;
                    if (h == HashSize) h = 0;
                }
                if (found) continue;

                Emit(prefix, codeSize);
                if (next < 4096)
                {
                    _hashKey[h] = key;
                    _hashCode[h] = next;
                    if (next == maxCode && codeSize < 12) { codeSize++; maxCode = 1 << codeSize; }
                    next++;
                }
                else
                {
                    // Table full: reset.
                    Emit(clear, codeSize);
                    for (int k = 0; k < HashSize; k++) _hashKey[k] = -1;
                    codeSize = MinCodeSize + 1; maxCode = 1 << codeSize; next = eoi + 1;
                }
                prefix = c;
            }
            Emit(prefix, codeSize);
            Emit(eoi, codeSize);
            if (_bitCount > 0) AddByte((byte)(_bitBuffer & 0xFF));
            FlushBlock();
            _out.WriteByte(0); // block terminator
        }

        private void Emit(int code, int size)
        {
            _bitBuffer |= code << _bitCount;
            _bitCount += size;
            while (_bitCount >= 8)
            {
                AddByte((byte)(_bitBuffer & 0xFF));
                _bitBuffer >>= 8;
                _bitCount -= 8;
            }
        }

        private void AddByte(byte b)
        {
            _block[_blockLen++] = b;
            if (_blockLen == 255) FlushBlock();
        }

        private void FlushBlock()
        {
            if (_blockLen == 0) return;
            _out.WriteByte((byte)_blockLen);
            _out.Write(_block, 0, _blockLen);
            _blockLen = 0;
        }
    }
}
