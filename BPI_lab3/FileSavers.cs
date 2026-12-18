using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace BPI_lab3
{
    public interface IFileSaver
    {
        void Save(string text, string path);
    }

    public abstract class Saver : IFileSaver
    {
        public abstract void Save(string text, string path);
    }

    public class TXTSaver : Saver
    {
        public override void Save(string text, string path)
        {
            File.WriteAllText(path, text, Encoding.UTF8);
        }
    }

    public class HTMLSaver : Saver
    {
        public override void Save(string text, string path)
        {
            string[] paragraphs = text.Split(
                new[] { "\r\n", "\n", "\r" },
                StringSplitOptions.RemoveEmptyEntries
            );

            StringBuilder html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang=\"ru\">");
            html.AppendLine("<head>");
            html.AppendLine("    <meta charset=\"UTF-8\">");
            html.AppendLine("    <title>Document</title>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            foreach (string paragraph in paragraphs)
            {
                html.AppendLine("    <p>");
                html.AppendLine("        " + WebUtility.HtmlEncode(paragraph));
                html.AppendLine("    </p>");
            }

            html.AppendLine("</body>");
            html.AppendLine("</html>");

            File.WriteAllText(path, html.ToString(), Encoding.UTF8);
        }
    }

    public class BINSaver : Saver
    {
        public override void Save(string text, string path)
        {
            using (BinaryWriter writer = new BinaryWriter(
                File.Open(path, FileMode.Create)))
            {
                writer.Write(text);
            }
        }
    }
}
