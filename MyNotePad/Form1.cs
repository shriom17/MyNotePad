namespace MyNotePad
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";
        private bool isTextChanged = false;
        private float defaultFontSize = 11F;
        private float currentZoomFactor = 1.0f;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Set initial window title
            UpdateTitle();
            // Initialize status bar
            UpdateStatusBar();
            // Store default font size
            defaultFontSize = textBox1.Font.Size;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckForUnsavedChanges())
            {
                textBox1.Clear();
                currentFilePath = "";
                isTextChanged = false;
                UpdateTitle();
                UpdateStatusBar();
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckForUnsavedChanges())
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    openFileDialog.Title = "Open Text File";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            string fileContent = File.ReadAllText(openFileDialog.FileName);
                            textBox1.Text = fileContent;
                            currentFilePath = openFileDialog.FileName;
                            isTextChanged = false;
                            UpdateTitle();
                            UpdateStatusBar();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error opening file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileAs();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CheckForUnsavedChanges())
            {
                this.Close();
            }
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.CanUndo)
            {
                textBox1.Undo();
            }
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Note: Standard TextBox doesn't have built-in Redo functionality
            // This is a limitation of the basic TextBox control
            MessageBox.Show("Redo functionality is not available with the standard TextBox control.", 
                          "Feature Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0)
            {
                textBox1.Cut();
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0)
            {
                textBox1.Copy();
            }
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                textBox1.Paste();
            }
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
        }

        private void wordWrapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.WordWrap = wordWrapToolStripMenuItem.Checked;
            
            // Adjust scroll bars based on word wrap setting
            if (wordWrapToolStripMenuItem.Checked)
            {
                textBox1.ScrollBars = ScrollBars.Vertical;
            }
            else
            {
                textBox1.ScrollBars = ScrollBars.Both;
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FontDialog fontDialog = new FontDialog())
            {
                fontDialog.Font = textBox1.Font;
                fontDialog.ShowEffects = false; // Disable effects for text editor
                
                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Font = fontDialog.Font;
                    defaultFontSize = fontDialog.Font.Size;
                    currentZoomFactor = 1.0f; // Reset zoom when font changes
                }
            }
        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentZoomFactor < 5.0f) // Max zoom 500%
            {
                currentZoomFactor += 0.1f;
                ApplyZoom();
            }
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentZoomFactor > 0.2f) // Min zoom 20%
            {
                currentZoomFactor -= 0.1f;
                ApplyZoom();
            }
        }

        private void restoreDefaultZoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentZoomFactor = 1.0f;
            ApplyZoom();
        }

        private void statusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip1.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!isTextChanged)
            {
                isTextChanged = true;
                UpdateTitle();
            }
            UpdateStatusBar();
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            UpdateStatusBar();
        }

        private void textBox1_MouseUp(object sender, MouseEventArgs e)
        {
            UpdateStatusBar();
        }

        private void ApplyZoom()
        {
            float newSize = defaultFontSize * currentZoomFactor;
            Font currentFont = textBox1.Font;
            textBox1.Font = new Font(currentFont.FontFamily, newSize, currentFont.Style);
        }

        private void UpdateStatusBar()
        {
            if (statusStrip1.Visible)
            {
                // Calculate line and column numbers
                int selectionStart = textBox1.SelectionStart;
                string textUpToSelection = textBox1.Text.Substring(0, selectionStart);
                
                int lineNumber = textUpToSelection.Split('\n').Length;
                int columnNumber = selectionStart - textUpToSelection.LastIndexOf('\n');
                
                // Show zoom percentage
                int zoomPercentage = (int)(currentZoomFactor * 100);
                
                statusLabel.Text = $"Ln {lineNumber}, Col {columnNumber}    Zoom: {zoomPercentage}%";
            }
        }

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileAs();
            }
            else
            {
                try
                {
                    File.WriteAllText(currentFilePath, textBox1.Text);
                    isTextChanged = false;
                    UpdateTitle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFileAs()
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                saveFileDialog.Title = "Save Text File";
                saveFileDialog.DefaultExt = "txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(saveFileDialog.FileName, textBox1.Text);
                        currentFilePath = saveFileDialog.FileName;
                        isTextChanged = false;
                        UpdateTitle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private bool CheckForUnsavedChanges()
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show(
                    "Do you want to save changes to your document?",
                    "MyNotePad",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    SaveFile();
                    return !isTextChanged; // Return true only if save was successful
                }
                else if (result == DialogResult.Cancel)
                {
                    return false; // Cancel the operation
                }
            }
            return true; // No changes or user chose not to save
        }

        private void UpdateTitle()
        {
            string fileName = string.IsNullOrEmpty(currentFilePath) ? "Untitled" : Path.GetFileName(currentFilePath);
            string changedIndicator = isTextChanged ? "*" : "";
            this.Text = $"{fileName}{changedIndicator} - MyNotePad";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!CheckForUnsavedChanges())
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
    }
}
