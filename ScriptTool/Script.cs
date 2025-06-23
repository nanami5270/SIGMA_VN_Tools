using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScriptTool
{
    public class Script
    {
        private readonly static byte[] Signature = Encoding.ASCII.GetBytes("SVS");

        public void Load(string filePath, Encoding encoding)
        {
            var reader = new BinaryReader(File.OpenRead(filePath));

            var signature = reader.ReadBytes(Signature.Length);

            if (!signature.SequenceEqual(Signature))
            {
                throw new Exception("This is not a valid script file.");
            }

            var scriptData = Array.Empty<byte>();

            reader.BaseStream.Position = 0x10;
            var compressionFlag = reader.ReadInt32();

            if (compressionFlag == 1)
            {
                reader.BaseStream.Position = 0xC;
                var originalFileSize = reader.ReadInt32();

                reader.BaseStream.Position = 0x14;
                var codeSectionPos = reader.ReadInt32();

                reader.BaseStream.Position = 0x1C;
                var codeSectionSize = reader.ReadInt32();

                reader.BaseStream.Position = codeSectionPos;
                var compressedCodeSection = reader.ReadBytes(codeSectionSize);

                if (compressedCodeSection.Length != codeSectionSize)
                {
                    throw new EndOfStreamException();
                }

                var originalCodeSectionSize = originalFileSize - codeSectionPos;
                var codeSection = LZSS.Decompress(compressedCodeSection, originalCodeSectionSize);

                if (codeSection.Length != originalCodeSectionSize)
                {
                    throw new Exception("Failed to uncompress string section.");
                }

                scriptData = new byte[codeSectionPos + originalCodeSectionSize];

                reader.BaseStream.Position = 0;
                var count = reader.Read(scriptData, 0, codeSectionPos);

                if (count != codeSectionPos)
                {
                    throw new EndOfStreamException();
                }

                Buffer.BlockCopy(codeSection, 0, scriptData, codeSectionPos, codeSection.Length);
            }
            else
            {
                var fileSize = Convert.ToInt32(reader.BaseStream.Length);
                reader.BaseStream.Position = 0;
                scriptData = reader.ReadBytes(fileSize);

                if (scriptData.Length != fileSize)
                {
                    throw new EndOfStreamException();
                }
            }

            File.WriteAllBytes(filePath+".d", scriptData);

            reader.Close();

            Parse(scriptData);
            
            // +4 OEP
        }

        void Parse(byte[] scriptData)
        {
            var stream = new MemoryStream(scriptData);
            var reader = new BinaryReader(stream);

            stream.Position = 0x1020;

            while (stream.Position < stream.Length)
            {
                var addr = stream.Position;
                var code = reader.ReadUInt16();

                if (code >= 0x1000 && code <= 0x17FF)
                {
                    code &= 0x7FF;
                    Func(stream, reader, addr, code);
                    continue;
                }

                switch (code)
                {
                    case 0x200:
                    {
                        Expr(stream, reader);
                        break;
                    }
                    case 0x314:
                    {
                        Debug.WriteLine($"{addr:X8} | push $r");
                        break;
                    }
                    default:
                    {
                        throw new Exception($"Unknow code {code:X4} at {addr:X8}");
                    }
                }
            }
        }

        void Expr(Stream stream, BinaryReader reader)
        {
            while (stream.Position < stream.Length)
            {
                var addr = stream.Position;
                var code = reader.ReadUInt16();

                if (code == 0x19F)
                {
                    Debug.WriteLine($"{addr:X8} | end_expr");
                    break;
                }

                Debug.WriteLine($"{addr:X8} | start_expr");

                switch (code)
                {
                    case 0x100:
                    {
                        var value = reader.ReadInt32();
                        Debug.WriteLine($"{addr:X8} | load 0x{value:X}");
                        break;
                    }
                    case 0x101:
                    {
                        Expr(stream, reader);
                        break;
                    }
                    case 0x180:
                    {
                        Debug.WriteLine($"{addr:X8} | mul");
                        break;
                    }
                    case 0x200:
                    {
                        Expr(stream, reader);
                        // v14 = last_calc_result;
                        break;
                    }
                    default:
                    {
                        throw new Exception($"Unknow code {code:X4} at {addr:X8}");
                    }
                }
            }
        }

        void Func(Stream stream, BinaryReader reader, long addr, int code)
        {
            Debug.WriteLine($"{addr:X8} | func_{code:X4}");

            switch (code)
            {
                case 0:
                    //result = sub_429AD0();
                    break;
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 9:
                case 0xC:
                case 0xD:
                case 0xE:
                case 0x14:
                case 0x15:
                case 0x16:
                case 0x17:
                case 0x19:
                case 0x1A:
                case 0x1F:
                case 0x21:
                case 0x23:
                case 0x26:
                case 0x2A:
                case 0x3E:
                case 0x3F:
                case 0x47:
                case 0x4A:
                case 0x4B:
                case 0x4C:
                case 0x4D:
                case 0x4E:
                case 0x4F:
                case 0x5F:
                case 0x64:
                case 0x6C:
                case 0x6E:
                case 0x70:
                case 0x73:
                case 0x76:
                case 0x7B:
                case 0x7C:
                case 0x7D:
                case 0x7E:
                case 0x8A:
                case 0x8B:
                case 0x8C:
                case 0x8D:
                case 0x8E:
                case 0x95:
                case 0x9D:
                case 0x9E:
                case 0x9F:
                case 0xA8:
                case 0xA9:
                case 0xAA:
                case 0xAB:
                case 0xAF:
                case 0xBA:
                case 0xBB:
                case 0xCB:
                case 0xCE:
                case 0xD3:
                case 0xD5:
                case 0xD6:
                case 0xD7:
                case 0xDC:
                case 0xDD:
                case 0xDE:
                case 0xDF:
                case 0xE5:
                case 0xF4:
                case 0xF5:
                case 0xF6:
                case 0xF7:
                case 0xF8:
                case 0xF9:
                case 0xFA:
                case 0xFB:
                case 0xFC:
                case 0xFD:
                case 0xFE:
                case 0xFF:
                case 0x105:
                case 0x106:
                case 0x107:
                case 0x108:
                case 0x109:
                case 0x10A:
                case 0x10B:
                case 0x10C:
                case 0x10D:
                case 0x10E:
                case 0x10F:
                case 0x111:
                case 0x112:
                case 0x113:
                case 0x114:
                case 0x115:
                case 0x116:
                case 0x117:
                case 0x118:
                case 0x119:
                case 0x11A:
                case 0x11B:
                case 0x11C:
                case 0x11D:
                case 0x11E:
                case 0x11F:
                case 0x121:
                case 0x122:
                case 0x123:
                case 0x124:
                case 0x125:
                case 0x126:
                case 0x127:
                case 0x128:
                case 0x129:
                case 0x12A:
                case 0x12B:
                case 0x12C:
                case 0x12D:
                case 0x12E:
                case 0x12F:
                case 0x131:
                case 0x132:
                case 0x133:
                case 0x134:
                case 0x135:
                case 0x136:
                case 0x137:
                case 0x138:
                case 0x139:
                case 0x13A:
                case 0x13B:
                case 0x13C:
                case 0x13D:
                case 0x13E:
                case 0x13F:
                case 0x144:
                case 0x145:
                case 0x146:
                case 0x147:
                case 0x148:
                case 0x149:
                case 0x14A:
                case 0x14B:
                case 0x14C:
                case 0x14D:
                case 0x14E:
                case 0x14F:
                case 0x153:
                case 0x154:
                case 0x155:
                case 0x156:
                case 0x157:
                case 0x15B:
                case 0x161:
                case 0x162:
                case 0x163:
                case 0x166:
                case 0x167:
                case 0x16B:
                case 0x16C:
                case 0x16D:
                case 0x16E:
                case 0x172:
                case 0x173:
                case 0x174:
                case 0x175:
                case 0x176:
                case 0x177:
                case 0x178:
                case 0x179:
                case 0x17A:
                case 0x17B:
                case 0x17C:
                case 0x17D:
                case 0x17E:
                case 0x17F:
                case 0x181:
                case 0x182:
                case 0x183:
                case 0x184:
                case 0x185:
                case 0x186:
                case 0x187:
                case 0x188:
                case 0x189:
                case 0x18A:
                case 0x18B:
                case 0x18C:
                case 0x18D:
                case 0x18E:
                case 0x18F:
                case 0x193:
                case 0x194:
                case 0x195:
                case 0x196:
                case 0x197:
                case 0x198:
                case 0x199:
                case 0x19A:
                case 0x19B:
                case 0x19C:
                case 0x19D:
                case 0x19E:
                case 0x19F:
                case 0x1A1:
                case 0x1A2:
                case 0x1A3:
                case 0x1A4:
                case 0x1A5:
                case 0x1A6:
                case 0x1A7:
                case 0x1A8:
                case 0x1A9:
                case 0x1AA:
                case 0x1AB:
                case 0x1AC:
                case 0x1AD:
                case 0x1AE:
                case 0x1AF:
                case 0x1B4:
                case 0x1B5:
                case 0x1B6:
                case 0x1B7:
                case 0x1B8:
                case 0x1B9:
                case 0x1BA:
                case 0x1BB:
                case 0x1BC:
                case 0x1BD:
                case 0x1BE:
                case 0x1BF:
                case 0x1C0:
                case 0x1C1:
                case 0x1C2:
                case 0x1C3:
                case 0x1C4:
                case 0x1C5:
                case 0x1C6:
                case 0x1C7:
                case 0x1C8:
                case 0x1C9:
                case 0x1CA:
                case 0x1CB:
                case 0x1CC:
                case 0x1CD:
                case 0x1CE:
                case 0x1CF:
                case 0x1D0:
                case 0x1D1:
                case 0x1D2:
                case 0x1D3:
                case 0x1D4:
                case 0x1D5:
                case 0x1D6:
                case 0x1D7:
                case 0x1D8:
                case 0x1D9:
                case 0x1DA:
                case 0x1DB:
                case 0x1DC:
                case 0x1DD:
                case 0x1DE:
                case 0x1DF:
                case 0x1E0:
                case 0x1E1:
                case 0x1E2:
                case 0x1E3:
                case 0x1E4:
                case 0x1E5:
                case 0x1E6:
                case 0x1E7:
                case 0x1E8:
                case 0x1E9:
                case 0x1EA:
                case 0x1EB:
                case 0x1EC:
                case 0x1ED:
                case 0x1EE:
                case 0x1EF:
                case 0x1F0:
                case 0x1F1:
                case 0x1F2:
                case 0x1F3:
                case 0x1F4:
                case 0x1F5:
                case 0x1F6:
                case 0x1F7:
                case 0x1F8:
                case 0x1F9:
                case 0x1FA:
                case 0x1FB:
                case 0x1FC:
                case 0x1FD:
                case 0x1FE:
                case 0x1FF:
                    //result = sub_429AC0();
                    break;
                case 8:
                    //result = sub_429AE0(this);
                    break;
                case 0xA:
                    //result = sub_429B10(this);
                    break;
                case 0xB:
                    //result = sub_429B40(this);
                    break;
                case 0xF:
                    //result = sub_429B80();                    // get local time
                    break;
                case 0x10:
                    //result = sub_429BD0(this);
                    break;
                case 0x11:
                    //result = sub_429C50((int)this);
                    break;
                case 0x12:
                    //result = sub_429CF0(this);
                    break;
                case 0x13:
                    //result = sub_429D30(this);
                    break;
                case 0x18:
                    //result = sub_429D60(this);
                    break;
                case 0x1B:
                    //result = sub_42A300(this);
                    break;
                case 0x1C:
                    //result = sub_42A330(this);
                    break;
                case 0x1D:
                    //result = sub_429FE0(this);
                    break;
                case 0x1E:
                    //result = sub_42A180(this);
                    break;
                case 0x20:
                    //result = sub_42A400(this);
                    break;
                case 0x22:
                    //result = sub_42A680(this);
                    break;
                case 0x24:
                    //result = sub_42A750(this);
                    break;
                case 0x25:
                    //result = sub_42A780(this);
                    break;
                case 0x27:
                    //result = sub_42A7F0(this);
                    break;
                case 0x28:
                    //result = sub_42D730(this);
                    break;
                case 0x29:
                    //result = sub_42D7E0(this);
                    break;
                case 0x2B:
                    //result = sub_42DAF0(this);
                    break;
                case 0x2C:
                    //result = sub_42DAC0(this);
                    break;
                case 0x2D:
                    //result = sub_42DA90(this);
                    break;
                case 0x2E:
                    //result = sub_42CFD0(this);
                    break;
                case 0x2F:
                    //result = sub_42DA70(this);
                    break;
                case 0x30:
                    //result = sub_42CDF0((int)this);
                    break;
                case 0x31:
                    //result = vm_op_load_script(this);         // load script
                    break;
                case 0x32:
                    //result = sub_42CEC0(this);
                    break;
                case 0x33:
                    //result = sub_42CF00(this);
                    break;
                case 0x34:
                    //result = sub_42CF40(this);
                    break;
                case 0x35:
                    //result = sub_42CF80(this);
                    break;
                case 0x36:
                    //result = sub_42D000(this);
                    break;
                case 0x37:
                    //result = sub_42D320(this);
                    break;
                case 0x38:
                    //result = sub_42DB40(this);
                    break;
                case 0x39:
                    //result = sub_42DBE0(this);
                    break;
                case 0x3A:
                    //result = sub_42DC80(this);
                    break;
                case 0x3B:
                    //result = sub_42DD00(this);
                    break;
                case 0x3C:
                    //result = sub_42DD50(this);
                    break;
                case 0x3D:
                    //result = sub_42DDA0(this);
                    break;
                case 0x40:
                    //result = sub_431830(this);
                    break;
                case 0x41:
                    //result = sub_431890(this);
                    break;
                case 0x42:
                    //result = sub_431920(this);
                    break;
                case 0x43:
                    //result = sub_431980(this);
                    break;
                case 0x44:
                    //result = sub_4319E0(this);
                    break;
                case 0x45:
                    //result = sub_431A40(this);
                    break;
                case 0x46:
                    //result = sub_431AA0(this);
                    break;
                case 0x48:
                    //result = sub_432520(this);
                    break;
                case 0x49:
                    //result = sub_432540(this);
                    break;
                case 0x50:
                    //result = sub_42A990(this);
                    break;
                case 0x51:
                    //result = sub_42AED0(this);
                    break;
                case 0x52:
                    //result = sub_42AF80(this);
                    break;
                case 0x53:
                    //result = sub_42AFF0(this);
                    break;
                case 0x54:
                    //result = sub_42B150(this);
                    break;
                case 0x55:
                    //result = sub_42B260(this);
                    break;
                case 0x56:
                    //result = sub_42B2D0(this);
                    break;
                case 0x57:
                    //result = sub_42B390(this);
                    break;
                case 0x58:
                    //result = sub_42B420(this);
                    break;
                case 0x59:
                    //result = sub_42B490(this);
                    break;
                case 0x5A:
                    //result = sub_42B570(this);
                    break;
                case 0x5B:
                    //result = sub_42B600(this);
                    break;
                case 0x5C:
                    //result = sub_42B690(this);
                    break;
                case 0x5D:
                    //result = sub_42B7B0(this);
                    break;
                case 0x5E:
                    //result = sub_42B830(this);
                    break;
                case 0x60:
                    //result = sub_42B8B0(this);
                    break;
                case 0x61:
                    //result = sub_42BE60(this);
                    break;
                case 0x62:
                    //result = sub_42BEF0(this);
                    break;
                case 0x63:
                    //result = sub_42BF50(this);
                    break;
                case 0x65:
                    //result = sub_42B900(this);
                    break;
                case 0x66:
                    //result = sub_42BA90(this);
                    break;
                case 0x67:
                    //result = sub_42BC00(this);
                    break;
                case 0x68:
                    //result = sub_42BC70(this);
                    break;
                case 0x69:
                    //result = sub_42BD20(this);
                    break;
                case 0x6A:
                    //result = sub_42BCC0(this);
                    break;
                case 0x6B:
                    //result = sub_42BDD0(this);
                    break;
                case 0x6D:
                    //result = sub_42B720(this);
                    break;
                case 0x6F:
                    //result = sub_42B500(this);
                    break;
                case 0x71:
                    //result = sub_42BFB0(this);
                    break;
                case 0x72:
                    //result = sub_42C240(this);
                    break;
                case 0x74:
                    //result = sub_42AA70(this);
                    break;
                case 0x75:
                    //result = sub_42AC00(this);
                    break;
                case 0x77:
                    //result = sub_42C3D0(this);
                    break;
                case 0x78:
                    //result = sub_42C420(this);
                    break;
                case 0x79:
                    //result = sub_42C7F0(this);
                    break;
                case 0x7A:
                    //result = sub_42CA20(this);
                    break;
                case 0x7F:
                    //result = sub_42DB20(this);
                    break;
                case 0x80:
                    //result = sub_42C520(this);
                    break;
                case 0x81:
                    //result = sub_42C8F0(this);
                    break;
                case 0x82:
                    //result = sub_42C940(this);
                    break;
                case 0x83:
                    //result = sub_42C980(this);
                    break;
                case 0x84:
                    //result = sub_42CA50(this);
                    break;
                case 0x85:
                    //result = sub_42CB10(this);
                    break;
                case 0x86:
                    //result = sub_42C690(this);
                    break;
                case 0x87:
                    //result = sub_42CBB0(this);
                    break;
                case 0x88:
                    //result = sub_431F50(this);
                    break;
                case 0x89:
                    //result = sub_4321E0(this);
                    break;
                case 0x8F:
                    //result = sub_4324E0(this);
                    break;
                case 0x90:
                    //result = sub_42DDF0(this);
                    break;
                case 0x91:
                    //result = sub_42DEB0(this);
                    break;
                case 0x92:
                    //result = sub_42DF00(this);
                    break;
                case 0x93:
                    //result = sub_42DF30(this);
                    break;
                case 0x94:
                    //result = sub_42DEE0(this);
                    break;
                case 0x96:
                    //result = sub_42DF90(this);
                    break;
                case 0x97:
                    //result = sub_42E000(this);
                    break;
                case 0x98:
                    //result = sub_4326A0(this);
                    break;
                case 0x99:
                    //result = sub_4327D0(this);
                    break;
                case 0x9A:
                    //result = sub_432810(this);
                    break;
                case 0x9B:
                    //result = sub_432840(this);
                    break;
                case 0x9C:
                    //result = sub_432920(this);
                    break;
                case 0xA0:
                    //result = sub_42E030(this);
                    break;
                case 0xA1:
                    //result = sub_42E040(this);
                    break;
                case 0xA2:
                    //result = sub_42E060(this);
                    break;
                case 0xA3:
                    //result = sub_42E100(this);
                    break;
                case 0xA4:
                    //result = sub_42E160(this);
                    break;
                case 0xA5:
                    //result = sub_42E190(this);
                    break;
                case 0xA6:
                    //result = sub_42E1C0(this);
                    break;
                case 0xA7:
                    //result = sub_42E210(this);
                    break;
                case 0xAC:
                    //result = sub_42E240(this);
                    break;
                case 0xAD:
                    //result = sub_42E380(this);
                    break;
                case 0xAE:
                    //result = sub_42E390(this);
                    break;
                case 0xB0:
                    //result = sub_42E550(this);
                    break;
                case 0xB1:
                    //result = sub_42E6A0(this);
                    break;
                case 0xB2:
                    //result = sub_42E790(this);
                    break;
                case 0xB3:
                    //result = sub_42E900(this);
                    break;
                case 0xB4:
                    //result = sub_42E9F0(this);
                    break;
                case 0xB5:
                    //result = sub_42EAA0(this);
                    break;
                case 0xB6:
                    //result = sub_42EB40(this);
                    break;
                case 0xB7:
                    //result = sub_42EBE0(this);
                    break;
                case 0xB8:
                    //result = sub_42ECA0(this);
                    break;
                case 0xB9:
                    //result = sub_42ED50(this);
                    break;
                case 0xBC:
                    //result = sub_42EE00(this);
                    break;
                case 0xBD:
                    //result = sub_42EFC0(this);
                    break;
                case 0xBE:
                    //result = sub_42F160(this);
                    break;
                case 0xBF:
                    //result = sub_42F200(this);
                    break;
                case 0xC0:
                    //result = sub_42F4B0(this);
                    break;
                case 0xC1:
                    //result = sub_42F980(this);
                    break;
                case 0xC2:
                    //result = sub_42FA80(this);
                    break;
                case 0xC3:
                    //result = sub_42F660(this);
                    break;
                case 0xC4:
                    //result = sub_42F6B0(this);
                    break;
                case 0xC5:
                    //result = sub_42F700(this);
                    break;
                case 0xC6:
                    //result = sub_42F770(this);
                    break;
                case 0xC7:
                    //result = sub_42F850(this);
                    break;
                case 0xC8:
                    //result = sub_42F8F0(this);
                    break;
                case 0xC9:
                    //result = sub_42FC80(this);
                    break;
                case 0xCA:
                    //result = sub_42F7E0(this);
                    break;
                case 0xCC:
                    //result = sub_42F280(this);
                    break;
                case 0xCD:
                    //result = sub_42F430(this);
                    break;
                case 0xCF:
                    //result = sub_42F8A0(this);
                    break;
                case 0xD0:
                    //result = sub_42E3C0(this);
                    break;
                case 0xD1:
                    //result = sub_42E420(this);
                    break;
                case 0xD2:
                    //result = sub_42E4B0(this);
                    break;
                case 0xD4:
                    //result = sub_42E530(this);
                    break;
                case 0xD8:
                    //result = sub_431B30(this);
                    break;
                case 0xD9:
                    //result = sub_431B60(this);
                    break;
                case 0xDA:
                    //result = sub_431B80(this);
                    break;
                case 0xDB:
                    //result = sub_431D20(this);
                    break;
                case 0xE0:
                    //result = sub_430DB0(this);
                    break;
                case 0xE1:
                    //result = sub_430DD0(this);
                    break;
                case 0xE2:
                    //result = sub_431090(this);
                    break;
                case 0xE3:
                    //result = sub_4310D0(this);
                    break;
                case 0xE4:
                    //result = sub_430E80(this);
                    break;
                case 0xE6:
                    //result = sub_431150(this);
                    break;
                case 0xE7:
                    //result = sub_431110(this);
                    break;
                case 0xE8:
                    //result = sub_431700(this);
                    break;
                case 0xE9:
                    //result = sub_4316F0(this);
                    break;
                case 0xEA:
                    //result = sub_4311C0(this);
                    break;
                case 0xEB:
                    //result = sub_4312E0(this);
                    break;
                case 0xEC:
                    //result = sub_431310(this);
                    break;
                case 0xED:
                    //result = sub_431340(this);
                    break;
                case 0xEE:
                    //result = sub_4314E0(this);
                    break;
                case 0xEF:
                    //result = sub_4316A0(this);
                    break;
                case 0xF0:
                    //result = sub_432560(this);
                    break;
                case 0xF1:
                    //result = sub_432590(this);
                    break;
                case 0xF2:
                    //result = sub_4325D0(this);
                    break;
                case 0xF3:
                    //result = sub_432620(this);
                    break;
                case 0x100:
                    //result = sub_432950(this);
                    break;
                case 0x101:
                    //result = sub_432970(this);
                    break;
                case 0x102:
                    //result = sub_4329A0(this);
                    break;
                case 0x103:
                    //result = sub_432A00(this);
                    break;
                case 0x104:
                    //result = sub_432A60(this);
                    break;
                case 0x110:
                    //result = sub_432CE0(this);
                    break;
                case 0x120:
                    //result = sub_432DF0(this);
                    break;
                case 0x130:
                    //result = sub_432F00(this);
                    break;
                case 0x140:
                    //result = sub_433010(this);
                    break;
                case 0x141:
                    //result = sub_4330E0(this);
                    break;
                case 0x142:
                    //result = sub_4331B0(this);
                    break;
                case 0x143:
                    //result = sub_433280(this);
                    break;
                case 0x150:
                    //result = sub_42FD20(this);
                    break;
                case 0x151:
                    //result = sub_42FDD0(this);
                    break;
                case 0x152:
                    //result = sub_42FE50(this);
                    break;
                case 0x158:
                    //result = sub_430370(this);
                    break;
                case 0x159:
                    //result = sub_4304C0(this);
                    break;
                case 0x15A:
                    //result = sub_430820(this);
                    break;
                case 0x15C:
                    //result = sub_4305A0(this);
                    break;
                case 0x15D:
                    //result = sub_430700(this);
                    break;
                case 0x15E:
                    //result = sub_430690(this);
                    break;
                case 0x15F:
                    //result = sub_430610(this);
                    break;
                case 0x160:
                    //result = sub_430650(this);
                    break;
                case 0x164:
                    //result = sub_430A20(this);
                    break;
                case 0x165:
                    //result = sub_430B30(this);
                    break;
                case 0x168:
                    //result = sub_430880(this);
                    break;
                case 0x169:
                    //result = sub_4308B0(this);
                    break;
                case 0x16A:
                    //result = sub_4308F0(this);
                    break;
                case 0x16F:
                    //result = sub_4309D0(this);
                    break;
                case 0x170:
                    //result = sub_432B00(this);
                    break;
                case 0x171:
                    //result = sub_432C40(this);
                    break;
                case 0x180:
                    //result = sub_431710(this);
                    break;
                case 0x190:
                    //result = sub_431750(this);
                    break;
                case 0x191:
                    //result = sub_431770(this);
                    break;
                case 0x192:
                    //result = sub_4317F0(this);
                    break;
                case 0x1A0:
                    //result = sub_432CA0(this);
                    break;
                case 0x1B0:
                    //result = sub_42CC00(this);
                    break;
                case 0x1B1:
                    //result = sub_42CDB0(this);
                    break;
                case 0x1B2:
                    //result = sub_42CDD0(this);
                    break;
                case 0x1B3:
                    //result = sub_42CCB0(this);
                    break;
                default:
                    //result = 0;
                    throw new Exception($"Unknown function {code:X4} at {addr:X8}");
            }
        }
    }
}
