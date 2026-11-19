using System.Text;

namespace RuntimeBlueprintComparer
{
    internal class Exporter
    {
        public Exporter(string filePath) { m_fileName = filePath; }

        public static string DIR;

        public bool OpenFile()
        {
            if (null != m_writer)
            {
                m_writer.Close();
                m_writer = null;
            }

            const bool TRUNC = false;
            bool isSucc = false;
            string filePath = Path.Combine(DIR, m_fileName);
            if (!Directory.Exists(DIR))
                Directory.CreateDirectory(DIR);


            try
            {
                m_writer = new StreamWriter(filePath, TRUNC, Encoding.UTF8);
                isSucc = true;
            }
            catch (Exception e)
            {
                Logger.Error("Exception: " + e.Message);
            }
            return isSucc;
        }

        public void Write(string str)
        {
            try
                { m_writer.Write(str); }
            catch (Exception e)
                { Logger.Error("Exception: " + e.Message); }
        }

        public void CloseFile()
        {
            try
                { m_writer.Close(); }
            catch (Exception e)
                { Logger.Error("Exception: " + e.Message); }
        }

        private string m_fileName = null;
        private StreamWriter m_writer = null;
    }
}
