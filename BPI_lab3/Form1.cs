using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace BPI_lab3
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;
        private TextEditorSubject textEditorSubject = new TextEditorSubject();

        public Form1()
        {
            InitializeComponent();
            textEditorSubject.Subscribe(new RealNumberObserver());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void openFile_Click(object sender, EventArgs e)
        {
            openFileDialog.ShowDialog();
        }

        private void newFile_Click(object sender, EventArgs e)
        {
            source.Clear();
            filename.Text = "Untitled";
            currentFilePath = null;

            statistics.Clear();
        }

        private void saveAs_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog.FileName;

                try
                {
                    IFileFactory factory = GetFactory(path);
                    IFileSaver saver = factory.CreateSaver();

                    saver.Save(source.Text, path);

                    MessageBox.Show(
                        "Data in file updated.",
                        "Saving",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    currentFilePath = path;
                    this.Text = Path.GetFileName(currentFilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error while saving file: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void saveFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                saveAs_Click(sender, e);
                return;
            }

            try
            {
                IFileFactory factory = GetFactory(currentFilePath);
                IFileSaver saver = factory.CreateSaver();

                saver.Save(source.Text, currentFilePath);

                MessageBox.Show(
                    "Data in file updated.",
                    "Saving",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error while saving file: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void openFileDialog_FileOk(object sender, CancelEventArgs e)
        {
            string fullPathname = openFileDialog.FileName;

            try
            {
                IFileFactory factory = GetFactory(fullPathname);
                IFileLoader loader = factory.CreateLoader();

                source.Text = loader.Load(fullPathname);

                currentFilePath = fullPathname;
                this.Text = Path.GetFileName(currentFilePath);

                statistics.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not open file: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                e.Cancel = true;
            }
        }

        private void showStatistics(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(currentFilePath) &&
            !string.IsNullOrWhiteSpace(source.Text))
            {
                CalculateStatistics(source.Text);
            }
        }

        private void CalculateStatistics(string text)
        {
            int characters = text.Length;
            int paragraphs = 0;
            int emptyLines = 0;
            int vowels = 0;
            int consonants = 0;
            int digits = 0;
            int specialSymbols = 0;
            int punctuation = 0;
            int cyrillicLetters = 0;
            int latinLetters = 0;

            double sizeKb = Encoding.UTF8.GetByteCount(text) / 1024.0;
            double authorPages = characters / 1800.0;

            string[] separators = { "\r\n", "\n" };
            string[] lines = text.Split(separators, StringSplitOptions.None);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    emptyLines++;
                }
                else
                {
                    paragraphs++;
                }
            }

            string vowelsList =
                "аеєиіїоуюяАЕЄИІЇОУЮЯ" +
                "ёЁыЫэЭ" +
                "aeiouAEIOU";

            string consonantsList =
                "бвгґджзйклмнпрстфхцчшщБВГҐДЖЗЙКЛМНПРСТФХЦЧШЩ" +
                "bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ";

            foreach (char c in text)
            {
                if (char.IsDigit(c))
                {
                    digits++;
                }

                if (char.IsPunctuation(c))
                {
                    punctuation++;
                }

                if (vowelsList.Contains(c))
                {
                    vowels++;
                }

                if (consonantsList.Contains(c))
                {
                    consonants++;
                }

                if ((c >= 'А' && c <= 'я') || c == 'Ё' || c == 'ё')
                {
                    cyrillicLetters++;
                }

                if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
                {
                    latinLetters++;
                }

                if (!char.IsLetterOrDigit(c) &&
                    !char.IsWhiteSpace(c) &&
                    !char.IsPunctuation(c))
                {
                    specialSymbols++;
                }
            }

            statistics.Clear();

            statistics.Text =
                $"Size: {sizeKb:F2} KB{Environment.NewLine}" +
                $"Characters: {characters}{Environment.NewLine}" +
                $"Paragraphs: {paragraphs}{Environment.NewLine}" +
                $"Empty lines: {emptyLines}{Environment.NewLine}" +
                $"Author pages: {authorPages:F2}{Environment.NewLine}" +
                $"Vowels: {vowels}{Environment.NewLine}" +
                $"Consonants: {consonants}{Environment.NewLine}" +
                $"Digits: {digits}{Environment.NewLine}" +
                $"Special symbols: {specialSymbols}{Environment.NewLine}" +
                $"Punctuation: {punctuation}{Environment.NewLine}" +
                $"Cyrillic letters: {cyrillicLetters}{Environment.NewLine}" +
                $"Latin letters: {latinLetters}";
        }

        private void findFullName_Click(object sender, EventArgs e)
        {
            string pattern = @"\p{Lu}\p{Ll}+ \p{Lu}\p{Ll}+";
            Match result = Regex.Match(source.Text, pattern);

            if (result.Success)
            {
                MessageBox.Show(
                    result.Value,
                    "Search result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    "Full name not found.",
                    "Search result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void findSurnameWithInitials_Click(object sender, EventArgs e)
        {
            string pattern = @"\p{Lu}\p{Ll}+ \p{Lu}\.\p{Lu}\.";
            Match result = Regex.Match(source.Text, pattern);

            if (result.Success)
            {
                MessageBox.Show(
                    result.Value,
                    "Search result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    "Surname with initials not found.",
                    "Search result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void checkCSharpKeywords_Click(object sender, EventArgs e)
        {
            string[] keywords =
            {
                "abstract", "as", "base", "bool", "break",
                "byte", "case", "catch", "char", "checked",
                "class", "const", "continue", "decimal", "default",
                "delegate", "do", "double", "else", "enum",
                "event", "explicit", "extern", "false", "finally",
                "fixed", "float", "for", "foreach", "goto",
                "if", "implicit", "in", "int", "interface",
                "internal", "is", "lock", "long", "namespace",
                "new", "null", "object", "operator", "out",
                "override", "params", "private", "protected", "public",
                "readonly", "ref", "return", "sbyte", "sealed",
                "short", "sizeof", "stackalloc", "static", "string",
                "struct", "switch", "this", "throw", "try",
                "typeof", "uint", "ulong", "unchecked", "unsafe",
                "ushort", "using", "virtual", "void", "volatile",
                "while"
             };

            string pattern = @"\b(" + string.Join("|", keywords) + @")\b";
            bool found = Regex.IsMatch(source.Text, pattern);

            MessageBox.Show(
                found ? "C# keyword found." : "No C# keywords found.",
                "Search result",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void findLongestWords_Click(object sender, EventArgs e)
        {
            string[] words = getLongestWords(source.Text, 10);

            if (words.Length == 0)
            {
                MessageBox.Show("No words found.");
                return;
            }

            MessageBox.Show(
                string.Join(Environment.NewLine, words),
                "Search result",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private string[] getLongestWords(string text, int wordsCount)
        {
            string[] words = Regex.Matches(text, @"\p{L}+")
                .Select(match => match.Value)
                .Distinct()
                .OrderByDescending(word => word.Length)
                .ThenBy(word => word)
                .Take(wordsCount)
                .ToArray();

            return words;
        }

        private void countWordsEntries_Click(object sender, EventArgs e)
        {
            Dictionary<string, int> wordCounts = getWordsCounts(source.Text);

            if (wordCounts.Count == 0)
            {
                MessageBox.Show("No words found.");
                return;
            }

            statistics.Clear();

            foreach (var entry in wordCounts.OrderBy(entry => entry.Key))
            {
                statistics.AppendText(
                    $"{entry.Key}: {entry.Value}{Environment.NewLine}"
                );
            }
        }

        private void findUniqueWords_Click(object sender, EventArgs e)
        {
            Dictionary<string, int> wordCounts = getWordsCounts(source.Text);

            var uniqueWords = wordCounts
                .Where(entry => entry.Value == 1)
                .OrderBy(entry => entry.Key)
                .Select(entry => entry.Key)
                .ToArray();

            if (uniqueWords.Length == 0)
            {
                MessageBox.Show("No unique words found.");
                return;
            }

            statistics.Clear();

            foreach (string word in uniqueWords)
            {
                statistics.AppendText(word + Environment.NewLine);
            }
        }

        private Dictionary<string, int> getWordsCounts(string text)
        {
            string[] words = Regex.Matches(text, @"\p{L}+")
                .Select(match => match.Value)
                .ToArray();

            Dictionary<string, int> wordCounts =
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (string word in words)
            {
                if (wordCounts.ContainsKey(word))
                {
                    wordCounts[word]++;
                }
                else
                {
                    wordCounts[word] = 1;
                }
            }

            return wordCounts;
        }

        private void removeExtraSpaces_Click(object sender, EventArgs e)
        {
            string[] lines = source.Text.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.None
            );

            StringBuilder result = new StringBuilder();

            foreach (string line in lines)
            {
                string cleanedLine = line.Trim();

                if (cleanedLine.Length == 0)
                {
                    continue;
                }

                cleanedLine = Regex.Replace(cleanedLine, @"\s+", " ");
                result.AppendLine(cleanedLine);
            }

            source.Text = result.ToString();

            if (!string.IsNullOrWhiteSpace(filename.Text) &&
                !string.IsNullOrWhiteSpace(source.Text))
            {
                CalculateStatistics(source.Text);
            }
        }

        public class NewsArticle
        {
            public string Title { get; set; }
            public string Url { get; set; }
            public string Description { get; set; }
            public string Date { get; set; }
        }

        private string CleanHtml(string html)
        {
            string text = Regex.Replace(html, "<.*?>", " ");

            text = System.Net.WebUtility.HtmlDecode(text);
            text = Regex.Replace(text, @"\s+", " ");

            return text.Trim();
        }

        private NewsArticle ExtractArticleData(string html, string date)
        {
            Match titleMatch = Regex.Match(
                html,
                @"<h4[^>]*>\s*<a[^>]*href=""(?<url>[^""]+)""[^>]*>(?<title>.*?)</a>",
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );

            Match descriptionMatch = Regex.Match(
                html,
                @"<div class=""text"">\s*<p[^>]*>(?<description>.*?)</p>",
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );

            if (!titleMatch.Success)
            {
                return null;
            }

            string title = CleanHtml(titleMatch.Groups["title"].Value);
            string url = titleMatch.Groups["url"].Value;
            string description = descriptionMatch.Success
                ? CleanHtml(descriptionMatch.Groups["description"].Value)
                : "";

            if (url.StartsWith("//"))
            {
                url = "https:" + url;
            }

            return new NewsArticle
            {
                Title = title,
                Url = url,
                Description = description,
                Date = CleanHtml(date)
            };
        }

        private List<NewsArticle> ExtractArticles(string html)
        {
            List<NewsArticle> articles = new List<NewsArticle>();

            string articlePattern =
                @"<div class=""znu-2016-new"">(?<content>.*?)<div class=""date-container"">(?<date>.*?)</div>\s*</div>";

            MatchCollection matches = Regex.Matches(
                html,
                articlePattern,
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );

            foreach (Match match in matches)
            {
                string articleHtml = match.Groups["content"].Value;

                NewsArticle article = ExtractArticleData(
                    articleHtml,
                    match.Groups["date"].Value
                );

                if (article != null)
                {
                    articles.Add(article);
                }
            }

            return articles;
        }

        private static readonly HttpClient client = new HttpClient();

        private async Task<List<NewsArticle>> LoadArticlesAsync(int articleLimit)
        {
            List<NewsArticle> allArticles = new List<NewsArticle>();

            int pageSize = 10;
            string baseUrl = "https://www.znu.edu.ua/cms/index.php?action=news/view&site_id=27&lang=ukr";

            for (int start = 0; allArticles.Count < articleLimit; start += pageSize)
            {
                string url = $"{baseUrl}&start={start}";
                string html = await client.GetStringAsync(url);

                List<NewsArticle> pageArticles = ExtractArticles(html);

                if (pageArticles.Count == 0)
                {
                    break;
                }

                int remaining = articleLimit - allArticles.Count;

                allArticles.AddRange(pageArticles.Take(remaining));

                if (pageArticles.Count < pageSize)
                {
                    break;
                }
            }

            return allArticles;
        }

        private async void getNews_Click(object sender, EventArgs e)
        {
            using (var form = new NumberInputForm())
            {
                if (form.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                int articleLimit = form.Number;

                try
                {
                    List<NewsArticle> articles = await LoadArticlesAsync(articleLimit);
                    int articlesCount = articles.Count;

                    statistics.Text = $"Articles loaded: {articlesCount}";

                    foreach (NewsArticle article in articles)
                    {
                        source.Text +=
                            $"{article.Title}{Environment.NewLine}{Environment.NewLine}" +
                            $"{article.Description}{Environment.NewLine}{Environment.NewLine}" +
                            $"Date: {article.Date}{Environment.NewLine}" +
                            $"URL: {article.Url}{Environment.NewLine}" +
                            $"=========================================================={Environment.NewLine}";
                    }

                    MessageBox.Show(
                        $"Successfully loaded {articlesCount} articles!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error while loading or processing data: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        //
        private IFileFactory GetFactory(string path)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();

            switch (extension)
            {
                case ".html":
                case ".htm":
                    return new HTMLFactory();

                case ".txt":
                    return new TXTFactory();

                case ".bin":
                    return new BINFactory();

                default:
                    throw new NotSupportedException(
                        $"Формат файла {extension} не поддерживается."
                    );
            }
        }

        private void Source_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                saveFile_Click(sender, e);
            }

            int position = source.SelectionStart;

            if (position == 0)
                return;

            char lastChar = source.Text[position - 1];

            if (!char.IsWhiteSpace(lastChar) && !char.IsPunctuation(lastChar))
                return;

            string textBeforeSeparator = source.Text.Substring(0, position - 1);

            Match match = Regex.Match(
                textBeforeSeparator,
                @"[-+]?\d+(?:[.,]\d+)?$"
            );

            if (match.Success)
            {
                textEditorSubject.Notify(match.Value);
            }
        }
    }
}
