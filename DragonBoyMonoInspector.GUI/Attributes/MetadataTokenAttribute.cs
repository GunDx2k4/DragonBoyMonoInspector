namespace MonoInspector.GUI.Attributes
{
    public class MetadataTokenAttribute : Attribute
    {
        public Int32 Token { get; }

        public MetadataTokenAttribute(Int32 token)
        {
            Token = token;
        }
    }
}
