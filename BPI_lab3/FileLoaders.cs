using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace BPI_lab3
{
    public interface IFileLoader
    {
        string Load(string path);
    }

    public abstract class Loader : IFileLoader
    {
        public abstract string Load(string path);
    }

    public class TXTLoader : Loader
    {
        public override string Load(string path)
        {
            return File.ReadAllText(path, Encoding.UTF8);
        }
    }

    public class HTMLLoader : Loader
    {
        public override string Load(string path)
        {
            string html = File.ReadAllText(path, Encoding.UTF8);

            html = Regex.Replace(
                html,
                @"<head\b[^>]*>[\s\S]*?</head\s*>",
                "",
                RegexOptions.IgnoreCase
            );

            html = Regex.Replace(
                html,
                @"<\s*br\s*/?\s*>",
                "\n",
                RegexOptions.IgnoreCase
            );

            html = Regex.Replace(
                html,
                @"</\s*p\s*>",
                "\n",
                RegexOptions.IgnoreCase
            );

            html = Regex.Replace(html, @"<[^>]+>", "");

            html = WebUtility.HtmlDecode(html);

            string[] lines = html.Split(
                new[] { "\r\n", "\n", "\r" },
                StringSplitOptions.RemoveEmptyEntries
            );

            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = lines[i].Trim();
            }

            return string.Join(
                Environment.NewLine,
                Array.FindAll(lines, line => line.Length > 0)
            );
        }
    }

    public class BINLoader : Loader
    {
        public override string Load(string path)
        {
            using (BinaryReader reader = new BinaryReader(
                File.Open(path, FileMode.Open)))
            {
                return reader.ReadString();
            }
        }
    }
}
