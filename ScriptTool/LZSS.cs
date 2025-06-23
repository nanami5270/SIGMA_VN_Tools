using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScriptTool
{
    public class LZSS
    {
        public static byte[] Decompress(byte[] data, int capacity)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream(capacity);

            var window = new byte[0x800];
            var windowPos = 0x7E8;

            uint flags = 0;

            while (input.Position < input.Length)
            {
                var needFlags = (flags & 0x200) == 0;

                flags >>= 1;

                if (needFlags)
                {
                    var b = input.ReadByte();

                    if (b == -1)
                        throw new EndOfStreamException();

                    flags = (uint)(b | 0xFF00);
                }

                var oneByte = (flags & 1) != 0;

                if (oneByte)
                {
                    var b = input.ReadByte();

                    if (b == -1)
                        throw new EndOfStreamException();

                    window[windowPos] = (byte)b;
                    windowPos = (windowPos + 1) & 0x7FF;

                    output.WriteByte((byte)b);
                }
                else
                {
                    var lo = input.ReadByte();

                    if (lo == -1)
                        throw new EndOfStreamException();

                    var hi = input.ReadByte();

                    if (hi == -1)
                        throw new EndOfStreamException();

                    var offset = ((hi & 0xE0) << 3) | lo;
                    var length = (hi & 0x1F) + 2;

                    for (var i = 0; i < length; i++)
                    {
                        var b = window[(i + offset) & 0x7FF];

                        window[windowPos] = b;
                        windowPos = (windowPos + 1) & 0x7FF;

                        output.WriteByte(b);
                    }
                }
            }

            return output.ToArray();
        }
    }
}
