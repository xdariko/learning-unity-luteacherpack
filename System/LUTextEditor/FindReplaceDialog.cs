using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LUTextEditor
{
    public partial class FindReplaceDialog : Form
    {
        public string SearchText => textBoxSearch.Text;
        public string ReplaceText => textBoxReplace.Text;
        public bool MatchCase => checkCaseSensitive.Checked;
        public bool WholeWord => checkWholeWord.Checked;
        public bool UseRegex => checkRegex.Checked;
        public bool PromptOnReplace => checkBoxPromptOnReplace.Checked;
        public bool GlobalScope => radioButtonGlobal.Checked;
        public bool SelectedTextScope => radioButtonSelectedText.Checked;
        public bool SearchForward => radioButtonForward.Checked;
        public bool SearchBackward => radioButtonBackward.Checked;
        public bool SearchFromCursor => radioButtonFromCursor.Checked;
        public bool SearchFromEntireScope => radioButtonEntireScope.Checked;

        public event EventHandler FindNextClicked;
        public event EventHandler ReplaceClicked;
        public event EventHandler ReplaceAllClicked;
        public event EventHandler SearchOriginChanged;

        public FindReplaceDialog()
        {
            InitializeComponent();

            radioButtonForward.Checked = true;
            radioButtonGlobal.Checked = true;
            radioButtonFromCursor.Checked = true;

            KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Hide();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };
        }


        public void UpdateScopeAvailability(bool hasSelection)
        {
            radioButtonSelectedText.Enabled = hasSelection;
            if (!hasSelection)
            {
                radioButtonGlobal.Checked = true;
            }
        }

        public void SetReplaceMode(bool isReplaceMode)
        {
            btnFindNext.Visible = !isReplaceMode;
            labelReplace.Visible = isReplaceMode;
            textBoxReplace.Visible = isReplaceMode;
            btnReplace.Visible = isReplaceMode;
            btnReplaceAll.Visible = isReplaceMode;

            this.AcceptButton = isReplaceMode ? btnReplace : btnFindNext;
            this.CancelButton = btnCancel;

            if (isReplaceMode)
            {
                this.Text = "Replace Text";
            }
            else
            {
                this.Text = "Find Text";
            }
        }

        public void SetSearchText(string text)
        {
            textBoxSearch.Text = text;
        }

        private void btnFindNext_Click(object sender, EventArgs e)
        {
            FindNextClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            ReplaceClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnReplaceAll_Click(object sender, EventArgs e)
        {
            ReplaceAllClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
        }

        private void radioButtonOrigin_CheckedChanged(object sender, EventArgs e)
        {
            SearchOriginChanged?.Invoke(this, EventArgs.Empty);
        }

        private void radioButtonDirection_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonEntireScope.Checked)
            {
                SearchOriginChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void FocusSearchAndSelectAll()
        {
            textBoxSearch.Focus();
            textBoxSearch.SelectAll();
        }

        public void FocusReplaceAndSelectAll()
        {
            textBoxReplace.Focus();
            textBoxReplace.SelectAll();
        }

        public void ApplySettings(string search, string replace, bool matchCase, bool wholeWord, bool regex, bool prompt, bool selectedScope, bool forward, bool fromCursor) { textBoxSearch.Text = search ?? ""; textBoxReplace.Text = replace ?? ""; checkCaseSensitive.Checked = matchCase; checkWholeWord.Checked = wholeWord; checkRegex.Checked = regex; checkBoxPromptOnReplace.Checked = prompt; radioButtonSelectedText.Checked = selectedScope; radioButtonGlobal.Checked = !selectedScope; radioButtonForward.Checked = forward; radioButtonBackward.Checked = !forward; radioButtonFromCursor.Checked = fromCursor; radioButtonEntireScope.Checked = !fromCursor; }

        private void FindReplaceDialog_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    checkCaseSensitive.Checked = !checkCaseSensitive.Checked;
                    break;

                case Keys.F3:
                    checkWholeWord.Checked = !checkWholeWord.Checked;

                    break;

                case Keys.F4:
                    checkRegex.Checked = !checkRegex.Checked;
                    break;

                case Keys.F5:
                    checkBoxPromptOnReplace.Checked = !checkBoxPromptOnReplace.Checked;
                    break;

                case Keys.F6:
                    if (radioButtonForward.Checked) radioButtonBackward.Checked = true;
                    else radioButtonForward.Checked = true;

                    SearchOriginChanged?.Invoke(this, EventArgs.Empty);
                    break;

                case Keys.F7:
                    if (radioButtonSelectedText.Enabled)
                    {
                        if (radioButtonGlobal.Checked) radioButtonSelectedText.Checked = true;
                        else radioButtonGlobal.Checked = true;

                        SearchOriginChanged?.Invoke(this, EventArgs.Empty);
                    }
                    break;

                case Keys.F8:
                    if (radioButtonFromCursor.Checked) radioButtonEntireScope.Checked = true;
                    else radioButtonFromCursor.Checked = true;

                    SearchOriginChanged?.Invoke(this, EventArgs.Empty);
                    break;

                case Keys.F9:
                    if (btnReplaceAll.Visible && btnReplaceAll.Enabled)
                    {
                        btnReplaceAll.PerformClick();
                    }
                    break;
            }
        }
    }
}
