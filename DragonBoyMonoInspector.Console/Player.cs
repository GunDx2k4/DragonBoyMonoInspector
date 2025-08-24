using MonoInspector;

namespace DragonBoyMonoInspector.Console
{
    public class Player : MemoryObject
    {
        [MetadataToken(0x04000BC2)]
        public IntPtr MyChar
        {
            get => GetFieldStaticValueByToken<IntPtr>();
        }

        [MetadataToken(0x04000B34)]
        public string? Name
        {
            get => GetFieldValueByToken<string>(MyChar);
        }

        [MetadataToken(0x04000AF9)]
        public int X
        {
            get => GetFieldValueByToken<int>(MyChar);
        }

        [MetadataToken(0x04000AFA)]
        public int Y
        {
            get => GetFieldValueByToken<int>(MyChar);
        }

        [MetadataToken(0x04000AF6)]
        public long Power
        {
            get => GetFieldValueByToken<long>(MyChar);
        }

        public Player(Inspector inspector) : base(inspector)
        {
        }

    }
}
