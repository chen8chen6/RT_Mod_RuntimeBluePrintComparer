using Kingmaker.Cheats;
using Kingmaker.Localization;


namespace RuntimeBlueprintComparer.BP_Collector
{
    internal abstract class AbstractCollector
    {
        public abstract void Export(ref BlueprintList bps);

        protected static string EndLine => Desc.EndLine;
        protected static string Indent => Desc.Indent;

        protected static void IncreseIndent() { Desc.IncreseIndent(); }
        protected static void DecreseIndent() { Desc.DecreseIndent(); }
        public static string PadStr(string str) { return Desc.PadStr(str); }
        public static string ShortenType(Type t) { return Desc.ShortenType(t); }

    }

}
