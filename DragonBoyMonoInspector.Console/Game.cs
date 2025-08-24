using MonoInspector;

namespace DragonBoyMonoInspector.Console
{
    public class Game : MemoryObject
    {
        [MetadataToken(0x020000CE)]
        public IntPtr GameCanvasClass
        {
            get => GetClassAddressByToken();
        }

        [MetadataToken(0x0400146E)]
        public IntPtr ServerScreenInGameCanvas
        {
            get => GetFieldValueByToken<IntPtr>(GameCanvasClass);
        }

        [MetadataToken(0x020000C6)]
        public IntPtr ServerListScreenClass
        {
            get => GetClassAddressByToken();
        }

        [MetadataToken(0x06000A11)]
        public IntPtr Login_NewFunction
        {
            get => GetMethodAddressByToken(ServerListScreenClass);
        }


        public Game(Inspector inspector) : base(inspector)
        {
        }
    }
}
