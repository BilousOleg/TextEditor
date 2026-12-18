namespace BPI_lab3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            removeExtraSpacesToolStripMenuItem = new ToolStripMenuItem();
            searchToolStripMenuItem = new ToolStripMenuItem();
            findFirstFullNameToolStripMenuItem = new ToolStripMenuItem();
            findSurnameWithInitialsToolStripMenuItem = new ToolStripMenuItem();
            checkCKeywordsToolStripMenuItem = new ToolStripMenuItem();
            find10LongestWordsToolStripMenuItem = new ToolStripMenuItem();
            statisticsToolStripMenuItem = new ToolStripMenuItem();
            showMainStatisticsToolStripMenuItem = new ToolStripMenuItem();
            countWordsEntriesToolStripMenuItem1 = new ToolStripMenuItem();
            getUniqueWordsToolStripMenuItem = new ToolStripMenuItem();
            newsToolStripMenuItem = new ToolStripMenuItem();
            source = new TextBox();
            filename = new TextBox();
            statistics = new TextBox();
            currentFile = new Label();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            tableLayoutPanel1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(menuStrip1, 0, 0);
            tableLayoutPanel1.Controls.Add(source, 0, 2);
            tableLayoutPanel1.Controls.Add(filename, 1, 1);
            tableLayoutPanel1.Controls.Add(statistics, 2, 2);
            tableLayoutPanel1.Controls.Add(currentFile, 0, 1);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(758, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            tableLayoutPanel1.SetColumnSpan(menuStrip1, 2);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, searchToolStripMenuItem, statisticsToolStripMenuItem, newsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(536, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(123, 22);
            newToolStripMenuItem.Text = "New";
            newToolStripMenuItem.Click += newFile_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(123, 22);
            openToolStripMenuItem.Text = "Open...";
            openToolStripMenuItem.Click += openFile_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(123, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveFile_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(123, 22);
            saveAsToolStripMenuItem.Text = "Save As...";
            saveAsToolStripMenuItem.Click += saveAs_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { removeExtraSpacesToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // removeExtraSpacesToolStripMenuItem
            // 
            removeExtraSpacesToolStripMenuItem.Name = "removeExtraSpacesToolStripMenuItem";
            removeExtraSpacesToolStripMenuItem.Size = new Size(185, 22);
            removeExtraSpacesToolStripMenuItem.Text = "Remove Extra Spaces";
            removeExtraSpacesToolStripMenuItem.Click += removeExtraSpaces_Click;
            // 
            // searchToolStripMenuItem
            // 
            searchToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { findFirstFullNameToolStripMenuItem, findSurnameWithInitialsToolStripMenuItem, checkCKeywordsToolStripMenuItem, find10LongestWordsToolStripMenuItem });
            searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            searchToolStripMenuItem.Size = new Size(54, 20);
            searchToolStripMenuItem.Text = "Search";
            // 
            // findFirstFullNameToolStripMenuItem
            // 
            findFirstFullNameToolStripMenuItem.Name = "findFirstFullNameToolStripMenuItem";
            findFirstFullNameToolStripMenuItem.Size = new Size(209, 22);
            findFirstFullNameToolStripMenuItem.Text = "Find first full name";
            findFirstFullNameToolStripMenuItem.Click += findFullName_Click;
            // 
            // findSurnameWithInitialsToolStripMenuItem
            // 
            findSurnameWithInitialsToolStripMenuItem.Name = "findSurnameWithInitialsToolStripMenuItem";
            findSurnameWithInitialsToolStripMenuItem.Size = new Size(209, 22);
            findSurnameWithInitialsToolStripMenuItem.Text = "Find surname with initials";
            findSurnameWithInitialsToolStripMenuItem.Click += findSurnameWithInitials_Click;
            // 
            // checkCKeywordsToolStripMenuItem
            // 
            checkCKeywordsToolStripMenuItem.Name = "checkCKeywordsToolStripMenuItem";
            checkCKeywordsToolStripMenuItem.Size = new Size(209, 22);
            checkCKeywordsToolStripMenuItem.Text = "Check C# keywords";
            checkCKeywordsToolStripMenuItem.Click += checkCSharpKeywords_Click;
            // 
            // find10LongestWordsToolStripMenuItem
            // 
            find10LongestWordsToolStripMenuItem.Name = "find10LongestWordsToolStripMenuItem";
            find10LongestWordsToolStripMenuItem.Size = new Size(209, 22);
            find10LongestWordsToolStripMenuItem.Text = "Find 10 longest words";
            find10LongestWordsToolStripMenuItem.Click += findLongestWords_Click;
            // 
            // statisticsToolStripMenuItem
            // 
            statisticsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { showMainStatisticsToolStripMenuItem, countWordsEntriesToolStripMenuItem1, getUniqueWordsToolStripMenuItem });
            statisticsToolStripMenuItem.Name = "statisticsToolStripMenuItem";
            statisticsToolStripMenuItem.Size = new Size(65, 20);
            statisticsToolStripMenuItem.Text = "Statistics";
            // 
            // showMainStatisticsToolStripMenuItem
            // 
            showMainStatisticsToolStripMenuItem.Name = "showMainStatisticsToolStripMenuItem";
            showMainStatisticsToolStripMenuItem.Size = new Size(181, 22);
            showMainStatisticsToolStripMenuItem.Text = "Show main statistics";
            showMainStatisticsToolStripMenuItem.Click += showStatistics;
            // 
            // countWordsEntriesToolStripMenuItem1
            // 
            countWordsEntriesToolStripMenuItem1.Name = "countWordsEntriesToolStripMenuItem1";
            countWordsEntriesToolStripMenuItem1.Size = new Size(181, 22);
            countWordsEntriesToolStripMenuItem1.Text = "Count words entries";
            countWordsEntriesToolStripMenuItem1.Click += countWordsEntries_Click;
            // 
            // getUniqueWordsToolStripMenuItem
            // 
            getUniqueWordsToolStripMenuItem.Name = "getUniqueWordsToolStripMenuItem";
            getUniqueWordsToolStripMenuItem.Size = new Size(181, 22);
            getUniqueWordsToolStripMenuItem.Text = "Get unique words";
            getUniqueWordsToolStripMenuItem.Click += findUniqueWords_Click;
            // 
            // newsToolStripMenuItem
            // 
            newsToolStripMenuItem.Name = "newsToolStripMenuItem";
            newsToolStripMenuItem.Size = new Size(48, 20);
            newsToolStripMenuItem.Text = "News";
            newsToolStripMenuItem.Click += getNews_Click;
            // 
            // source
            // 
            source.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.SetColumnSpan(source, 2);
            source.Location = new Point(11, 68);
            source.Margin = new Padding(11, 3, 25, 3);
            source.Multiline = true;
            source.Name = "source";
            source.ScrollBars = ScrollBars.Vertical;
            source.Size = new Size(500, 366);
            source.TabIndex = 3;
            // 
            // filename
            // 
            filename.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            filename.Location = new Point(85, 27);
            filename.Margin = new Padding(3, 3, 25, 3);
            filename.Name = "filename";
            filename.PlaceholderText = "Form1.cs";
            filename.Size = new Size(426, 23);
            filename.TabIndex = 2;
            // 
            // statistics
            // 
            statistics.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            statistics.Location = new Point(539, 67);
            statistics.Margin = new Padding(3, 3, 11, 3);
            statistics.Multiline = true;
            statistics.Name = "statistics";
            statistics.ReadOnly = true;
            statistics.ScrollBars = ScrollBars.Vertical;
            statistics.Size = new Size(208, 368);
            statistics.TabIndex = 5;
            // 
            // currentFile
            // 
            currentFile.AutoSize = true;
            currentFile.Location = new Point(11, 29);
            currentFile.Margin = new Padding(11, 5, 3, 5);
            currentFile.Name = "currentFile";
            currentFile.Size = new Size(68, 15);
            currentFile.TabIndex = 0;
            currentFile.Text = "Current File";
            currentFile.Click += label1_Click;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            openFileDialog.Filter = "All files|*.*";
            openFileDialog.FileOk += openFileDialog_FileOk;
            // 
            // saveFileDialog
            // 
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.AddExtension = true;
            saveFileDialog.Filter =
                "All supported files (*.txt;*.html;*.bin)|*.txt;*.html;*.bin|" +
                "Text files (*.txt)|*.txt|" +
                "HTML files (*.html)|*.html|" +
                "Binary files (*.bin)|*.bin|" +
                "All files (*.*)|*.*";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(758, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label currentFile;
        private TextBox filename;
        private TextBox source;
        private OpenFileDialog openFileDialog;
        private TextBox statistics;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem statisticsToolStripMenuItem;
        private ToolStripMenuItem removeExtraSpacesToolStripMenuItem;
        private SaveFileDialog saveFileDialog;
        private ToolStripMenuItem searchToolStripMenuItem;
        private ToolStripMenuItem findFirstFullNameToolStripMenuItem;
        private ToolStripMenuItem findSurnameWithInitialsToolStripMenuItem;
        private ToolStripMenuItem checkCKeywordsToolStripMenuItem;
        private ToolStripMenuItem find10LongestWordsToolStripMenuItem;
        private ToolStripMenuItem showMainStatisticsToolStripMenuItem;
        private ToolStripMenuItem countWordsEntriesToolStripMenuItem1;
        private ToolStripMenuItem getUniqueWordsToolStripMenuItem;
        private ToolStripMenuItem newsToolStripMenuItem;
    }
}
