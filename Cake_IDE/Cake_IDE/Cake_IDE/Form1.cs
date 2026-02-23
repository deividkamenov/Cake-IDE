using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Cake_IDE
{
    public partial class Cake_IDEMain : Form
    {
        public Cake_IDEMain()
        {
            InitializeComponent();
            toolStrip1.Renderer = new ToolStripStripeRemoval();
            menuStrip1.Renderer = new SelectionRenderer();
            Editor.KeyDown += Editor_KeyDown; // UNDO REDO STACK
            Editor.DragDrop += new DragEventHandler(Editor_DragDrop); // DRAG DROP
            Editor.AllowDrop = true; // DRAG ROP
            args = Environment.GetCommandLineArgs();
        }

        // ********************************************************************** RENDERING
        // TOOLSTRIP STRIPE REMOVAL
        public class ToolStripStripeRemoval : ToolStripSystemRenderer
        {
            public ToolStripStripeRemoval() { }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                // ToolStripStripeRemoval
            }
        }

        // MENUSTRIP RENDERER
        private class SelectionRenderer : ToolStripProfessionalRenderer
        {
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs myMenu)
            {
                if (!myMenu.Item.Selected)
                {
                    base.OnRenderMenuItemBackground(myMenu);
                }
                else
                {
                    Rectangle menuRectangle = new Rectangle(Point.Empty, myMenu.Item.Size);
                    myMenu.Graphics.FillRectangle(Brushes.DodgerBlue, menuRectangle);
                    myMenu.Graphics.DrawRectangle(Pens.DeepSkyBlue, 1, 0, menuRectangle.Width - 2, menuRectangle.Height - 1);
                }
            }
        }


        // ********************************************************************** ONLOAD
        private void Form1_Load(object sender, EventArgs e)
        {           
            if (args.Length > 1)
            {
                Editor.Clear();
                using (StreamReader sr = new StreamReader(args[1]))
                {
                    Editor.Text = sr.ReadToEnd();
                    sr.Close();
                }
                Cake_IDE.Properties.Settings.Default.LastFileOpened = args[1];
                tabPage1.Text = Path.GetFileName(args[1]);
                OriginalText = true;
            }
            else if (Cake_IDE.Properties.Settings.Default.AutoOpenLastFile == "ON")
            {
                if (Cake_IDE.Properties.Settings.Default.LastFileOpened != null && !string.IsNullOrWhiteSpace(Cake_IDE.Properties.Settings.Default.LastFileOpened))
                {
                    if (File.Exists(Cake_IDE.Properties.Settings.Default.LastFileOpened))
                    {
                        Editor.Clear();
                        using (StreamReader sr = new StreamReader(Cake_IDE.Properties.Settings.Default.LastFileOpened))
                        {
                            Editor.Text = sr.ReadToEnd();
                            sr.Close();
                        }
                        tabPage1.Text = Path.GetFileName(Cake_IDE.Properties.Settings.Default.LastFileOpened);
                        OriginalText = true;
                    }
                }
            }
            else
            {
                Cake_IDE.Properties.Settings.Default.LastFileOpened = "";
            }
            if (Cake_IDE.Properties.Settings.Default.AutoTextSize == "ON")
            {
                Editor.Font = new System.Drawing.Font("Consolas", Cake_IDE.Properties.Settings.Default.TextSize);
                FontSize = Cake_IDE.Properties.Settings.Default.TextSize;
            }
            if (Cake_IDE.Properties.Settings.Default.WordWrap == "ON")
            {
                Editor.WordWrap = true;
            }
            else
            {
                Editor.WordWrap = false;
            }
            Cake_IDE.Properties.Settings.Default.Save();
            Editor.Focus();
        }

        // ********************************************************************** DECLARE STATIC VARIABLES BOOLEANS AND STACKS
        public static string Syntax { get; private set; }
        public string[] args;
        public string Run;
        public int FontSize = 10;
        public int line = 0;
        public int column = 0;
        public bool OriginalText = true;
        public bool UndoRedoClick = false;
        public bool PreviosTextState = false;
        public static bool isCharClosed = false;
        private Stack<Func<object>> undoStack = new Stack<Func<object>>();
        private Stack<Func<object>> redoStack = new Stack<Func<object>>();

        // ********************************************************************** UNDO/REDO STACK
        private void StackPush(object sender, Stack<Func<object>> stack)
        {
            if (UndoRedoClick != true)
            {
                RichTextBox RichTextBox = (RichTextBox)sender;
                Func<RichTextBox> tBT = RichTextBox.Text(Editor.Text, Editor.SelectionStart);
                stack.Push(tBT);
            }
            UndoRedoClick = false;
        }

        private void Editor_KeyDown(object sender, KeyEventArgs e)
        {
            // HOTKEY ZOOM IN AND OUT
            if (e.Control && e.KeyCode == Keys.Oemplus)
            {
                if (FontSize < 50)
                {
                    int originalIndex = Editor.SelectionStart;
                    int originalLength = Editor.SelectionLength;
                    FontSize = FontSize + 1;
                    Editor.SelectAll();
                    Editor.SelectionFont = new Font("Consolas", FontSize);
                    Editor.SelectionStart = originalIndex;
                    Editor.SelectionLength = originalLength;
                    TextSizeLabel.Text = "Text size: " + FontSize.ToString();
                    TextSizeLabel.Visible = true;
                    TextSizeShow.Enabled = true;
                    Cake_IDE.Properties.Settings.Default.TextSize = FontSize;
                    Cake_IDE.Properties.Settings.Default.Save();
                }
            }
            if (e.Control && e.KeyCode == Keys.OemMinus)
            {
                if (FontSize > 2)
                {
                    int originalIndex = Editor.SelectionStart;
                    int originalLength = Editor.SelectionLength;
                    FontSize = FontSize - 1;
                    Editor.SelectAll();
                    Editor.SelectionFont = new Font("Consolas", FontSize);
                    Editor.SelectionStart = originalIndex;
                    Editor.SelectionLength = originalLength;
                    TextSizeLabel.Text = "Text size: " + FontSize.ToString();
                    TextSizeLabel.Visible = true;
                    TextSizeShow.Enabled = true;
                    Cake_IDE.Properties.Settings.Default.TextSize = FontSize;
                    Cake_IDE.Properties.Settings.Default.Save();
                }
            }
            if (Cake_IDE.Properties.Settings.Default.AutoIndention == "ON")
            {
                int sel = Editor.SelectionStart;
                if (e.KeyCode == Keys.Enter)
                {
                    if (isCharClosed == true)
                    {
                        isCharClosed = false;
                    }
                }
            }

            // UNDO/REDO
            if (e.KeyCode == Keys.ControlKey && ModifierKeys == Keys.Control) { }
            else if (e.KeyCode == Keys.Z && ModifierKeys == Keys.Control)
            {
                if (undoStack.Count > 0)
                {
                    StackPush(sender, redoStack);
                    undoStack.Pop()();
                }
            }
            else if (e.KeyCode == Keys.Y && ModifierKeys == Keys.Control)
            {
                if (redoStack.Count > 0)
                {
                    StackPush(sender, undoStack);
                    redoStack.Pop()();
                }
            }
            else
            {
                redoStack.Clear();
                StackPush(sender, undoStack);
            }
        }


        // AUTO INDENTION
        private void Editor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Cake_IDE.Properties.Settings.Default.AutoIndention == "ON")
            {
                string s = e.KeyChar.ToString();
                int sel = Editor.SelectionStart;
                switch (s)
                {
                    case "(":
                        Editor.Text = Editor.Text.Insert(sel, "()");
                        e.Handled = true;
                        Editor.SelectionStart = sel + 1;
                        break;

                    case "{":
                        string t = "{}";
                        Editor.Text = Editor.Text.Insert(sel, t);
                        e.Handled = true;
                        Editor.SelectionStart = sel + t.Length - 1;
                        isCharClosed = true;
                        break;

                    case "[":
                        Editor.Text = Editor.Text.Insert(sel, "[]");
                        e.Handled = true;
                        Editor.SelectionStart = sel + 1;
                        break;

                    case "<":
                        Editor.Text = Editor.Text.Insert(sel, "<>");
                        e.Handled = true;
                        Editor.SelectionStart = sel + 1;
                        break;

                    case "\"":
                        Editor.Text = Editor.Text.Insert(sel, "\"\"");
                        e.Handled = true;
                        Editor.SelectionStart = sel + 1;
                        break;

                    case "'":
                        Editor.Text = Editor.Text.Insert(sel, "''");
                        e.Handled = true;
                        Editor.SelectionStart = sel + 1;
                        break;
                }
            }
        }

        // AUTOSAVE
        private void Editor_KeyUp(object sender, KeyEventArgs e)
        {
            if (Cake_IDE.Properties.Settings.Default.AutoSave == "OFF")
            {
                saveToolStripMenuItem.PerformClick();
            }
        }

        // ********************************************************************** CURSOR MAP
        private void CursorMap_Tick(object sender, EventArgs e)
        {
            line = 1 + Editor.GetLineFromCharIndex(Editor.GetFirstCharIndexOfCurrentLine());
            column = 1 + Editor.SelectionStart - Editor.GetFirstCharIndexOfCurrentLine();
            LineAndColumn.Text = "line: " + line.ToString() + " | column: " + column.ToString();
        }

        // ********************************************************************** TEXT CHANGED
        private void Editor_TextChanged(object sender, EventArgs e)
        {
            OriginalText = false;
            CodeColoring();
        }

        // ********************************************************************** SEARCH
        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Search.Focus();
        }
        private void Search_TextChanged(object sender, EventArgs e)
        {
            SearchMethod();
        }
        private void findAndReplaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Find.Focus();
        }
        private void ReplaceButton_Click(object sender, EventArgs e)
        {
            if (Find.Text != null && !string.IsNullOrWhiteSpace(Find.Text) && Replace.Text != null && !string.IsNullOrWhiteSpace(Replace.Text))
            {
                Editor.Text = Editor.Text.Replace(Find.Text, Replace.Text);
                Find.Text = "";
                Replace.Text = "";
            }
        }
        private void jumpToTopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editor.SelectionStart = 0;
            Editor.ScrollToCaret();
        }
        private void jumpToBottomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editor.SelectionStart = Editor.Text.Length;
            Editor.ScrollToCaret();
        }

        // ********************************************************************** FILE
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (OriginalText == false)
            {
                Editor.Clear();
            }
        }
        private void NewToolStripButton_Click(object sender, EventArgs e)
        {
            newToolStripMenuItem.PerformClick();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog
            {
                Title = "Open a file.."
            };
            if (openfile.ShowDialog() == DialogResult.OK)
            {
                Editor.Clear();
                using (StreamReader sr = new StreamReader(openfile.FileName))
                {
                    Editor.Text = sr.ReadToEnd();
                    sr.Close();
                }
            }

            Cake_IDE.Properties.Settings.Default.LastFileOpened = openfile.FileName;
            Cake_IDE.Properties.Settings.Default.Save();

            tabPage1.Text = Path.GetFileName(Cake_IDE.Properties.Settings.Default.LastFileOpened);
            OriginalText = true;
        }
        private void OpenToolStripButton_Click(object sender, EventArgs e)
        {
            openToolStripMenuItem.PerformClick();
        }
        private void Editor_DragDrop(object sender, DragEventArgs e)
        {
            object FileName = e.Data.GetData("FileDrop");

            if (OriginalText == false)
            {
                DialogResult dialogResult = MessageBox.Show("Save the file before exiting?", "Save file", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    saveToolStripMenuItem.PerformClick();
                    Dispose(true);
                    Application.Exit();
                }
            }
            if (FileName != null)
            {
                string[] list = FileName as string[];

                if (list != null && !string.IsNullOrWhiteSpace(list[0]))
                {
                    Editor.Clear();
                    Editor.Text = File.OpenText(list[0]).ReadToEnd();
                }
                Cake_IDE.Properties.Settings.Default.LastFileOpened = list[0];
                Cake_IDE.Properties.Settings.Default.Save();

                tabPage1.Text = Path.GetFileName(Cake_IDE.Properties.Settings.Default.LastFileOpened);
                OriginalText = true;
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (File.Exists(Cake_IDE.Properties.Settings.Default.LastFileOpened))
            {
                if (OriginalText == false)
                {
                    StreamWriter txtoutput = new StreamWriter(Cake_IDE.Properties.Settings.Default.LastFileOpened);
                    txtoutput.Write(Editor.Text);
                    txtoutput.Close();
                    OriginalText = true;
                }
            }
            else
            {
                saveAsToolStripMenuItem.PerformClick();
            }
        }
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog
            {
                Title = "Save file as..",
                Filter = "Cake Files (.cake)|"
            };
            if (savefile.ShowDialog() == DialogResult.OK)
            {
                StreamWriter txtoutput = new StreamWriter(savefile.FileName);
                txtoutput.Write(Editor.Text);
                txtoutput.Close();
                Cake_IDE.Properties.Settings.Default.LastFileOpened = savefile.FileName;
                Cake_IDE.Properties.Settings.Default.Save();
                tabPage1.Text = Path.GetFileName(Cake_IDE.Properties.Settings.Default.LastFileOpened);
                OriginalText = true;
            }
        }
        private void SaveToolStripButton_Click(object sender, EventArgs e)
        {
            saveToolStripMenuItem.PerformClick();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (OriginalText == false)
            {
                DialogResult dialogResult = MessageBox.Show("Save the file before exiting?", "Save file", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    saveToolStripMenuItem.PerformClick();
                    Dispose(true);
                    Application.Exit();
                }
                else if (dialogResult == DialogResult.No)
                {
                    Dispose(true);
                    Application.Exit();
                }
            }
            else
            {
                Dispose(true);
                Application.Exit();
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (OriginalText == false)
            {
                DialogResult dialogResult = MessageBox.Show("Save the file before exiting?", "Save file", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                base.OnFormClosing(e);
                if (dialogResult == DialogResult.Yes)
                {
                    saveToolStripMenuItem.PerformClick();
                    Dispose(true);
                    Application.Exit();
                }
                else if (dialogResult == DialogResult.No)
                {
                    Dispose(true);
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

        // ********************************************************************** EDIT
        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UndoRedoClick = true;
            if (undoStack.Count > 0)
            {
                StackPush(sender, redoStack);
                undoStack.Pop()();
            }
        }
        private void UndoToolStripButton_Click(object sender, EventArgs e)
        {
            undoToolStripMenuItem.PerformClick();
        }
        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UndoRedoClick = true;
            if (redoStack.Count > 0)
            {
                redoStack.Pop()();
                StackPush(sender, undoStack);
                redoStack.Pop()();
            }
        }
        private void RedoToolStripButton_Click(object sender, EventArgs e)
        {
            redoToolStripMenuItem.PerformClick();
        }
        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editor.Clear();
        }
        private void ClearToolStripButton_Click(object sender, EventArgs e)
        {
            Editor.Clear();
        }
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editor.Cut();
        }
        private void CutToolStripButton_Click(object sender, EventArgs e)
        {
            Editor.Cut();
        }
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editor.Copy();
        }
        private void CopyToolStripButton_Click(object sender, EventArgs e)
        {
            Editor.Copy();
        }
        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editor.Paste();
        }
        private void PasteToolStripButton_Click(object sender, EventArgs e)
        {
            Editor.Paste();
        }
        private void selectAllToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Editor.SelectAll();
        }
        private void SelectAllToolStripButton_Click(object sender, EventArgs e)
        {
            Editor.SelectAll();
        }

        // ********************************************************************** CONSOLE AND EXECUTION
        private void Execute_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                Execute.Paste();
            }
            if (e.Control && e.KeyCode == Keys.C)
            {
                Execute.Copy();
            }

            if (e.KeyCode == Keys.Enter)
            {
                string execute = Execute.Text;
                string Command = execute.Split(' ').First();
                if (Command == "cd")
                {
                    string[] directory = execute.Split('"');
                    if (Directory.Exists(directory[1]))
                    {
                        Directory.SetCurrentDirectory(directory[1]);
                    }
                }
                Process process = new Process();
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    FileName = "cmd.exe",
                    Arguments = " /C \"" + execute + "\""
                };
                process.StartInfo = startInfo;
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                Console.Text = Console.Text + Execute.Text;
                Console.Text = Console.Text + output;
                process.WaitForExit();
            }
        }
        private void Execute_TextChanged(object sender, EventArgs e)
        {
            Execute.SelectionStart = Execute.Text.Length;
            Execute.ScrollToCaret();
        }

        // ********************************************************************** CHANGE FONTSIZE
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Editor.ZoomFactor = 0.5F;
        }
        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Editor.ZoomFactor = 0.75F;
        }
        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Editor.ZoomFactor = 1;
        }
        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Editor.ZoomFactor = 1.5F;
        }
        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Editor.ZoomFactor = 2;
        }
        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            Editor.ZoomFactor = 3;
        }
        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            Editor.ZoomFactor = 5;
        }
        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            toolStripMenuItem2.PerformClick();
        }
        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            toolStripMenuItem3.PerformClick();
        }
        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            toolStripMenuItem4.PerformClick();
        }
        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            toolStripMenuItem5.PerformClick();
        }
        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            toolStripMenuItem6.PerformClick();
        }
        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            toolStripMenuItem7.PerformClick();
        }
        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {
            toolStripMenuItem8.PerformClick();
        }
        private void TextSizeShow_Tick(object sender, EventArgs e)
        {
            TextSizeLabel.Visible = false;
            TextSizeShow.Enabled = false;
        }

        // ********************************************************************** SETTINGS
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings();
            settings.ShowDialog();
            ApplySettings.Enabled = true;
        }
        private void ApplySettings_Tick(object sender, EventArgs e)
        {
            if (Cake_IDE.Properties.Settings.Default.AutoSyntaxHighlight == "ON")
            {

            }
            if (Cake_IDE.Properties.Settings.Default.AutoSyntaxHighlight == "OFF")
            {

            }
            if (Cake_IDE.Properties.Settings.Default.WordWrap == "ON")
            {
                Editor.WordWrap = true;
            }
            else
            {
                Editor.WordWrap = false;
            }
            ApplySettings.Enabled = false;
        }

        // ********************************************************************** COMPILER
        private void compileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TextSizeLabel.Text = "Compiling";
            TextSizeLabel.Visible = true;
            TextSizeShow.Enabled = true;

            // SET COMPILER
            statusStrip3.BackColor = Color.Chartreuse;
            CompileTimer.Enabled = true;


            if (Cake_IDE.Properties.Settings.Default.LastFileOpened != null && !string.IsNullOrWhiteSpace(Cake_IDE.Properties.Settings.Default.LastFileOpened))
            {

                Process runprogram = new Process();
                ProcessStartInfo programinfo = new ProcessStartInfo
                {
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    FileName = "cmd.exe",
                    Arguments = " /C \"\"" + "java -jar" + Cake_IDE.Properties.Settings.Default.LastFileOpened + "\"\""
                };
                runprogram.StartInfo = programinfo;
                runprogram.Start();
                string output = runprogram.StandardOutput.ReadToEnd();
                Console.Text = Console.Text + "\n" + Directory.GetCurrentDirectory() + ">" + "\"" + Cake_IDE.Properties.Settings.Default.LastFileOpened + ".exe" + "\"\n" + output;
                runprogram.WaitForExit();
                TabSwitcher.SelectedIndex = 1;
                /*
                if (!File.Exists(Run))
                {
                    statusStrip3.BackColor = Color.OrangeRed;
                    CompileTimer.Enabled = true;
                    DialogResult dialogResult = MessageBox.Show("The tool cannot find " + Cake_IDE.Properties.Settings.Default.LastFileOpened + ".exe\n\nThis could be a compiler error, however if your output file exist ignore this.", "Compile error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                */
            }
            else
            {
                statusStrip3.BackColor = Color.OrangeRed;
                TextSizeLabel.Text = "Error";
                CompileTimer.Enabled = true;
                DialogResult dialogResult = MessageBox.Show("The file is not saved! Save file before compiling!", "The file is not saved", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CompileToolStripButton_Click(object sender, EventArgs e)
        {
            compileToolStripMenuItem.PerformClick();
        }
        private void CompileTimer_Tick(object sender, EventArgs e)
        {
            statusStrip3.BackColor = Color.DodgerBlue;
            CompileTimer.Enabled = false;
        }



        private void CodeColoring()
        {

            string keywords = @"\b(class|public|if|null|as|use|new|global|public|groupscoped|local|private|for|while|foreach)\b";
            MatchCollection keywordMatches = Regex.Matches(Editor.Text, keywords);

            string types = @"\b(bool|void|string|int|real)\b";
            MatchCollection typeMatches = Regex.Matches(Editor.Text, types);

            string comments = @"(\/\/.+?$|\/\*.+?\+*\/)";
            MatchCollection commentMatches = Regex.Matches(Editor.Text, comments, RegexOptions.Multiline);

            string warnings = @"(#pragma .+?$|\/\*.+?\*\/)";
            MatchCollection warningsMatches = Regex.Matches(Editor.Text, warnings, RegexOptions.Multiline);

            string strings = "\".+?\"";
            MatchCollection stringMatches = Regex.Matches(Editor.Text, strings);

            int originalIndex = Editor.SelectionStart;
            int originalLength = Editor.SelectionLength;
            Color originalColor = Color.WhiteSmoke;

            // Stops blinking
            toolStrip1.Focus();

            Editor.SelectionStart = 0;
            Editor.SelectionLength = Editor.Text.Length;
            Editor.SelectionColor = originalColor;

            foreach (Match m in keywordMatches)
            {
                Editor.SelectionStart = m.Index;
                Editor.SelectionLength = m.Length;
                Editor.SelectionColor = Color.DodgerBlue;
            }

            foreach (Match m in typeMatches)
            {
                Editor.SelectionStart = m.Index;
                Editor.SelectionLength = m.Length;
                Editor.SelectionColor = Color.Aqua;
            }

            foreach (Match m in warningsMatches)
            {
                Editor.SelectionStart = m.Index;
                Editor.SelectionLength = m.Length;
                Editor.SelectionColor = Color.Gray;
            }

            foreach (Match m in commentMatches)
            {
                Editor.SelectionStart = m.Index;
                Editor.SelectionLength = m.Length;
                Editor.SelectionColor = Color.Green;
            }

            foreach (Match m in stringMatches)
            {
                Editor.SelectionStart = m.Index;
                Editor.SelectionLength = m.Length;
                Editor.SelectionColor = Color.LightSalmon;
            }

            Editor.SelectionStart = originalIndex;
            Editor.SelectionLength = originalLength;
            Editor.SelectionColor = originalColor;

            Editor.Focus();
        }

        private void SearchMethod()
        {
            string keywords = Search.Text;
            MatchCollection keywordMatches = Regex.Matches(Editor.Text, keywords);

            int originalIndex = Editor.SelectionStart;
            int originalLength = Editor.SelectionLength;

            // Stops blinking
            Search.Focus();

            Editor.SelectionStart = 0;
            Editor.SelectionLength = Editor.Text.Length;
            Editor.SelectionBackColor = Color.FromArgb(30, 30, 30);

            foreach (Match m in keywordMatches)
            {
                Editor.SelectionStart = m.Index;
                Editor.SelectionLength = m.Length;
                Editor.SelectionColor = Color.White;
                Editor.SelectionBackColor = Color.Orange;
            }

            Editor.SelectionStart = originalIndex;
            Editor.SelectionLength = originalLength;
            Editor.SelectionBackColor = Color.FromArgb(30, 30, 30);

            CodeColoring();
            Search.Focus();
        }

    }
    public static class Extensions
    {
        // UNDO REDO STACK
        public static Func<RichTextBox> Text(this RichTextBox Editor, string text, int sel)
        {
            return () =>
            {
                Editor.Text = text;
                Editor.SelectionStart = sel;
                return Editor;
            };
        }
    }
}
