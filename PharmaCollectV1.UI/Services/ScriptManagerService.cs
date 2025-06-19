using System.Text;

namespace PharmaCollectV1.UI.Services
{
    public interface IScriptManagerService
    {
        void AddScript(string scriptContent);
        void AddScriptFile(string scriptPath);
        string GetAllScripts();
        void Clear();
    }

    public class ScriptManagerService : IScriptManagerService
    {
        private readonly List<string> _scripts = new();
        private readonly List<string> _scriptFiles = new();

        public void AddScript(string scriptContent)
        {
            if (!string.IsNullOrEmpty(scriptContent) && !_scripts.Contains(scriptContent))
            {
                _scripts.Add(scriptContent);
            }
        }

        public void AddScriptFile(string scriptPath)
        {
            if (!string.IsNullOrEmpty(scriptPath) && !_scriptFiles.Contains(scriptPath))
            {
                _scriptFiles.Add(scriptPath);
            }
        }

        public string GetAllScripts()
        {
            var result = new StringBuilder();
            
            // Script dosyalarını ekle
            foreach (var file in _scriptFiles)
            {
                result.AppendLine($"<script src=\"{file}\"></script>");
            }
            
            // Inline script'leri ekle
            if (_scripts.Any())
            {
                result.AppendLine("<script>");
                foreach (var script in _scripts)
                {
                    result.AppendLine(script);
                }
                result.AppendLine("</script>");
            }
            
            return result.ToString();
        }

        public void Clear()
        {
            _scripts.Clear();
            _scriptFiles.Clear();
        }
    }
} 