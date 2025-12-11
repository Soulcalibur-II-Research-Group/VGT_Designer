using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ExplorerBar;

namespace VGT_Designer.ImageFmt
{
    internal class VGT
    {
        public class Header
        {

            // Constructor that takes no arguments:
            public Header()
            {
                Magic = 0;
                Version = 4;
                Unk0 = 0;
                TexCount = 0;
                Unk1 = 0;
                HeaderLen = 0;
                HeaderBlockSize = 0;

                dOffset = 0;
            }

            // Constructor that takes one argument:
            public Header(IO.FileData br)
            {
                Magic = br.ReadUInt();
                Version = br.ReadByte();
                Unk0 = br.ReadUShort();
                LoadedIngame = br.ReadByte();
                TexCount = br.ReadUInt();
                Unk1 = br.ReadUInt();
                HeaderLen = br.ReadUInt();
                HeaderBlockSize = br.ReadUInt();

                dOffset = 0;
            }

            // Auto-implemented readonly property:
            public uint Magic { get; }
            public byte Version { get; }
            public ushort Unk0 { get; }
            public byte LoadedIngame { get; }
            public uint TexCount { get; }
            public uint Unk1 { get; }
            public uint HeaderLen { get; }
            public uint HeaderBlockSize { get; }

            public long dOffset { get; set; } // Texture header offset in file
        }
    }
}
