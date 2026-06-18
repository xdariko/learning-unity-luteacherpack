namespace LUTextEditor
{
    partial class FindReplaceDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelFind = new Label();
            textBoxSearch = new TextBox();
            groupBoxOptions = new GroupBox();
            checkBoxPromptOnReplace = new CheckBox();
            checkWholeWord = new CheckBox();
            checkCaseSensitive = new CheckBox();
            checkRegex = new CheckBox();
            btnFindNext = new Button();
            btnCancel = new Button();
            textBoxReplace = new TextBox();
            labelReplace = new Label();
            btnReplace = new Button();
            btnReplaceAll = new Button();
            groupBoxScope = new GroupBox();
            radioButtonSelectedText = new RadioButton();
            radioButtonGlobal = new RadioButton();
            groupBoxDirection = new GroupBox();
            radioButtonBackward = new RadioButton();
            radioButtonForward = new RadioButton();
            groupBoxOrigin = new GroupBox();
            radioButtonEntireScope = new RadioButton();
            radioButtonFromCursor = new RadioButton();
            groupBoxOptions.SuspendLayout();
            groupBoxScope.SuspendLayout();
            groupBoxDirection.SuspendLayout();
            groupBoxOrigin.SuspendLayout();
            SuspendLayout();
            // 
            // labelFind
            // 
            labelFind.AutoSize = true;
            labelFind.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            labelFind.Location = new Point(13, 15);
            labelFind.Name = "labelFind";
            labelFind.Size = new Size(69, 15);
            labelFind.TabIndex = 0;
            labelFind.Text = "Text to find:";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(96, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(268, 23);
            textBoxSearch.TabIndex = 1;
            // 
            // groupBoxOptions
            // 
            groupBoxOptions.Controls.Add(checkBoxPromptOnReplace);
            groupBoxOptions.Controls.Add(checkWholeWord);
            groupBoxOptions.Controls.Add(checkCaseSensitive);
            groupBoxOptions.Controls.Add(checkRegex);
            groupBoxOptions.Location = new Point(13, 77);
            groupBoxOptions.Name = "groupBoxOptions";
            groupBoxOptions.Size = new Size(171, 93);
            groupBoxOptions.TabIndex = 3;
            groupBoxOptions.TabStop = false;
            groupBoxOptions.Text = "Options";
            // 
            // checkBoxPromptOnReplace
            // 
            checkBoxPromptOnReplace.AutoSize = true;
            checkBoxPromptOnReplace.Location = new Point(5, 70);
            checkBoxPromptOnReplace.Margin = new Padding(3, 2, 3, 2);
            checkBoxPromptOnReplace.Name = "checkBoxPromptOnReplace";
            checkBoxPromptOnReplace.Size = new Size(140, 19);
            checkBoxPromptOnReplace.TabIndex = 6;
            checkBoxPromptOnReplace.Text = "Promt on replace [F5]";
            checkBoxPromptOnReplace.UseVisualStyleBackColor = true;
            // 
            // checkWholeWord
            // 
            checkWholeWord.AutoSize = true;
            checkWholeWord.Location = new Point(5, 37);
            checkWholeWord.Name = "checkWholeWord";
            checkWholeWord.Size = new Size(144, 19);
            checkWholeWord.TabIndex = 4;
            checkWholeWord.Text = "Whole words only [F3]";
            checkWholeWord.UseVisualStyleBackColor = true;
            // 
            // checkCaseSensitive
            // 
            checkCaseSensitive.AutoSize = true;
            checkCaseSensitive.Location = new Point(5, 20);
            checkCaseSensitive.Name = "checkCaseSensitive";
            checkCaseSensitive.Size = new Size(122, 19);
            checkCaseSensitive.TabIndex = 3;
            checkCaseSensitive.Text = "Case sensitive [F2]";
            checkCaseSensitive.UseVisualStyleBackColor = true;
            // 
            // checkRegex
            // 
            checkRegex.AutoSize = true;
            checkRegex.Location = new Point(5, 54);
            checkRegex.Name = "checkRegex";
            checkRegex.Size = new Size(99, 19);
            checkRegex.TabIndex = 5;
            checkRegex.Text = "Use regex [F4]";
            checkRegex.UseVisualStyleBackColor = true;
            // 
            // btnFindNext
            // 
            btnFindNext.Location = new Point(189, 248);
            btnFindNext.Name = "btnFindNext";
            btnFindNext.Size = new Size(88, 22);
            btnFindNext.TabIndex = 15;
            btnFindNext.Text = "Find";
            btnFindNext.UseVisualStyleBackColor = true;
            btnFindNext.Click += btnFindNext_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(280, 248);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 22);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // textBoxReplace
            // 
            textBoxReplace.Location = new Point(96, 43);
            textBoxReplace.Name = "textBoxReplace";
            textBoxReplace.Size = new Size(268, 23);
            textBoxReplace.TabIndex = 2;
            // 
            // labelReplace
            // 
            labelReplace.AutoSize = true;
            labelReplace.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            labelReplace.Location = new Point(13, 46);
            labelReplace.Name = "labelReplace";
            labelReplace.Size = new Size(77, 15);
            labelReplace.TabIndex = 5;
            labelReplace.Text = "Replace with:";
            // 
            // btnReplace
            // 
            btnReplace.Location = new Point(85, 248);
            btnReplace.Name = "btnReplace";
            btnReplace.Size = new Size(88, 22);
            btnReplace.TabIndex = 16;
            btnReplace.Text = "Replace";
            btnReplace.UseVisualStyleBackColor = true;
            btnReplace.Click += btnReplace_Click;
            // 
            // btnReplaceAll
            // 
            btnReplaceAll.Location = new Point(179, 248);
            btnReplaceAll.Name = "btnReplaceAll";
            btnReplaceAll.Size = new Size(97, 22);
            btnReplaceAll.TabIndex = 17;
            btnReplaceAll.Text = "Replace All [F9]";
            btnReplaceAll.UseVisualStyleBackColor = true;
            btnReplaceAll.Click += btnReplaceAll_Click;
            // 
            // groupBoxScope
            // 
            groupBoxScope.Controls.Add(radioButtonSelectedText);
            groupBoxScope.Controls.Add(radioButtonGlobal);
            groupBoxScope.Location = new Point(13, 176);
            groupBoxScope.Name = "groupBoxScope";
            groupBoxScope.Size = new Size(171, 65);
            groupBoxScope.TabIndex = 10;
            groupBoxScope.TabStop = false;
            groupBoxScope.Text = "Scope [F7]";
            // 
            // radioButtonSelectedText
            // 
            radioButtonSelectedText.AutoSize = true;
            radioButtonSelectedText.Location = new Point(7, 42);
            radioButtonSelectedText.Margin = new Padding(3, 2, 3, 2);
            radioButtonSelectedText.Name = "radioButtonSelectedText";
            radioButtonSelectedText.Size = new Size(91, 19);
            radioButtonSelectedText.TabIndex = 12;
            radioButtonSelectedText.TabStop = true;
            radioButtonSelectedText.Text = "Selected text";
            radioButtonSelectedText.UseVisualStyleBackColor = true;
            // 
            // radioButtonGlobal
            // 
            radioButtonGlobal.AutoSize = true;
            radioButtonGlobal.Location = new Point(7, 20);
            radioButtonGlobal.Margin = new Padding(3, 2, 3, 2);
            radioButtonGlobal.Name = "radioButtonGlobal";
            radioButtonGlobal.Size = new Size(59, 19);
            radioButtonGlobal.TabIndex = 11;
            radioButtonGlobal.TabStop = true;
            radioButtonGlobal.Text = "Global";
            radioButtonGlobal.UseVisualStyleBackColor = true;
            // 
            // groupBoxDirection
            // 
            groupBoxDirection.Controls.Add(radioButtonBackward);
            groupBoxDirection.Controls.Add(radioButtonForward);
            groupBoxDirection.Location = new Point(193, 77);
            groupBoxDirection.Name = "groupBoxDirection";
            groupBoxDirection.Size = new Size(171, 93);
            groupBoxDirection.TabIndex = 7;
            groupBoxDirection.TabStop = false;
            groupBoxDirection.Text = "Direction [F6]";
            // 
            // radioButtonBackward
            // 
            radioButtonBackward.AutoSize = true;
            radioButtonBackward.Location = new Point(8, 54);
            radioButtonBackward.Margin = new Padding(3, 2, 3, 2);
            radioButtonBackward.Name = "radioButtonBackward";
            radioButtonBackward.Size = new Size(76, 19);
            radioButtonBackward.TabIndex = 9;
            radioButtonBackward.TabStop = true;
            radioButtonBackward.Text = "Backward";
            radioButtonBackward.UseVisualStyleBackColor = true;
            radioButtonBackward.CheckedChanged += radioButtonOrigin_CheckedChanged;
            // 
            // radioButtonForward
            // 
            radioButtonForward.AutoSize = true;
            radioButtonForward.Location = new Point(8, 20);
            radioButtonForward.Margin = new Padding(3, 2, 3, 2);
            radioButtonForward.Name = "radioButtonForward";
            radioButtonForward.Size = new Size(68, 19);
            radioButtonForward.TabIndex = 8;
            radioButtonForward.TabStop = true;
            radioButtonForward.Text = "Forward";
            radioButtonForward.UseVisualStyleBackColor = true;
            radioButtonForward.CheckedChanged += radioButtonOrigin_CheckedChanged;
            // 
            // groupBoxOrigin
            // 
            groupBoxOrigin.Controls.Add(radioButtonEntireScope);
            groupBoxOrigin.Controls.Add(radioButtonFromCursor);
            groupBoxOrigin.Location = new Point(193, 176);
            groupBoxOrigin.Name = "groupBoxOrigin";
            groupBoxOrigin.Size = new Size(171, 65);
            groupBoxOrigin.TabIndex = 13;
            groupBoxOrigin.TabStop = false;
            groupBoxOrigin.Text = "Origin [F8]";
            // 
            // radioButtonEntireScope
            // 
            radioButtonEntireScope.AutoSize = true;
            radioButtonEntireScope.Location = new Point(7, 42);
            radioButtonEntireScope.Margin = new Padding(3, 2, 3, 2);
            radioButtonEntireScope.Name = "radioButtonEntireScope";
            radioButtonEntireScope.Size = new Size(89, 19);
            radioButtonEntireScope.TabIndex = 15;
            radioButtonEntireScope.TabStop = true;
            radioButtonEntireScope.Text = "Entire scope";
            radioButtonEntireScope.UseVisualStyleBackColor = true;
            radioButtonEntireScope.CheckedChanged += radioButtonOrigin_CheckedChanged;
            // 
            // radioButtonFromCursor
            // 
            radioButtonFromCursor.AutoSize = true;
            radioButtonFromCursor.Location = new Point(7, 20);
            radioButtonFromCursor.Margin = new Padding(3, 2, 3, 2);
            radioButtonFromCursor.Name = "radioButtonFromCursor";
            radioButtonFromCursor.Size = new Size(89, 19);
            radioButtonFromCursor.TabIndex = 14;
            radioButtonFromCursor.TabStop = true;
            radioButtonFromCursor.Text = "From cursor";
            radioButtonFromCursor.UseVisualStyleBackColor = true;
            radioButtonFromCursor.CheckedChanged += radioButtonOrigin_CheckedChanged;
            // 
            // FindReplaceDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 273);
            Controls.Add(groupBoxOrigin);
            Controls.Add(groupBoxDirection);
            Controls.Add(groupBoxScope);
            Controls.Add(btnReplaceAll);
            Controls.Add(btnReplace);
            Controls.Add(textBoxReplace);
            Controls.Add(labelReplace);
            Controls.Add(btnCancel);
            Controls.Add(btnFindNext);
            Controls.Add(groupBoxOptions);
            Controls.Add(textBoxSearch);
            Controls.Add(labelFind);
            Name = "FindReplaceDialog";
            KeyDown += FindReplaceDialog_KeyDown;
            groupBoxOptions.ResumeLayout(false);
            groupBoxOptions.PerformLayout();
            groupBoxScope.ResumeLayout(false);
            groupBoxScope.PerformLayout();
            groupBoxDirection.ResumeLayout(false);
            groupBoxDirection.PerformLayout();
            groupBoxOrigin.ResumeLayout(false);
            groupBoxOrigin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFind;
        private TextBox textBoxSearch;
        private GroupBox groupBoxOptions;
        private CheckBox checkRegex;
        private Button btnFindNext;
        private Button btnCancel;
        private TextBox textBoxReplace;
        private Label labelReplace;
        private Button btnReplace;
        private Button btnReplaceAll;
        private CheckBox checkWholeWord;
        private CheckBox checkCaseSensitive;
        private GroupBox groupBoxScope;
        private CheckBox checkBoxPromptOnReplace;
        private GroupBox groupBoxDirection;
        private RadioButton radioButtonBackward;
        private RadioButton radioButtonForward;
        private RadioButton radioButtonSelectedText;
        private RadioButton radioButtonGlobal;
        private GroupBox groupBoxOrigin;
        private RadioButton radioButtonEntireScope;
        private RadioButton radioButtonFromCursor;
    }
}