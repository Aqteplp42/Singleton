using System;
using System.IO;
using System.Linq;
using System.Text;

namespace SingletonLib
{
    public sealed class DocumentSaver
    {
        private static DocumentSaver _instance;
        private static readonly object _sync = new object();
        private readonly object _fileSync = new object();

        public string RepositoryPath { get; private set; }

        private DocumentSaver()
        {
            RepositoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Repository");
            Directory.CreateDirectory(RepositoryPath);
        }

        public static DocumentSaver GetInstance()
        {
            if (_instance == null)
            {
                lock (_sync)
                {
                    if (_instance == null)
                        _instance = new DocumentSaver();
                }
            }
            return _instance;
        }

        private string GetFullPath(string fileName)
        {
            return Path.Combine(RepositoryPath, Path.GetFileName(fileName));
        }

        public string SaveDocument(string fileName, string content)
        {
            lock (_fileSync)
            {
                string path = GetFullPath(fileName);
                File.WriteAllText(path, content, Encoding.UTF8);
                return path;
            }
        }

        public void AppendLine(string fileName, string line)
        {
            lock (_fileSync)
            {
                File.AppendAllText(GetFullPath(fileName), line + Environment.NewLine, Encoding.UTF8);
            }
        }

        public string LoadDocument(string fileName)
        {
            lock (_fileSync)
            {
                string path = GetFullPath(fileName);
                return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : string.Empty;
            }
        }

        public string[] GetDocumentList()
        {
            return new DirectoryInfo(RepositoryPath).GetFiles().Select(f => f.Name).ToArray();
        }
    }
}