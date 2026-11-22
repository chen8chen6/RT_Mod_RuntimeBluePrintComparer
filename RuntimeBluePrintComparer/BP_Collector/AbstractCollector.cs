using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Cheats;


namespace RuntimeBlueprintComparer.BP_Collector
{
    internal abstract class AbstractCollector(Type tgtType, string exportFile)
    {
        public void Export(ref BlueprintList bps)
        {
            Logger.Trace($"---------  Export All {m_tgtType.Name}  ---------");
            if (!m_exporter.OpenFile())
                return;

            m_exporter.Write($"=========  {m_tgtType.Name} List =========");
            foreach (var bp in bps.Entries)
            {
                if (null == bp || m_tgtType != bp.Type)
                    continue;
                try
                {
                    Export(bp);
                }
                catch (Exception e)
                {
                    Logger.Error($"Export failed! Guid: {bp.Guid}:\n {e}");
                }
            }
            m_exporter.CloseFile();
        }

        protected abstract void Export(BlueprintList.Entry bp);

        protected static string EndLine => Desc.EndLine;
        protected readonly Type m_tgtType = tgtType;
        protected readonly Exporter m_exporter = new Exporter(exportFile);

        protected static string Indent => Desc.Indent;
        protected static void IncreseIndent() { Desc.IncreseIndent(); }
        protected static void DecreseIndent() { Desc.DecreseIndent(); }
        protected static string PadStr(string str) { return Desc.PadStr(str); }
        protected static string ShortenType(Type t) { return Desc.ShortenType(t); }
    }
}
