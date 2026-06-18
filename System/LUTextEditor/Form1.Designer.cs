using System.Drawing;

namespace TXTEDIT1
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            file1 = new ToolStripMenuItem();
            save1 = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            exit1 = new ToolStripMenuItem();
            edit1 = new ToolStripMenuItem();
            undo1 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripSeparator();
            cut1 = new ToolStripMenuItem();
            copy1 = new ToolStripMenuItem();
            paste1 = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            find1 = new ToolStripMenuItem();
            replace1 = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripSeparator();
            selectAll1 = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            toolStripMenuItem7 = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripMenuItem();
            format1 = new ToolStripMenuItem();
            fontInc1 = new ToolStripMenuItem();
            fontDec1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            font1 = new ToolStripMenuItem();
            goto1 = new ToolStripMenuItem();
            previousLesson1 = new ToolStripMenuItem();
            nextLesson1 = new ToolStripMenuItem();
            error1 = new ToolStripMenuItem();
            textBox1 = new RichTextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            save2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            cut2 = new ToolStripMenuItem();
            copy2 = new ToolStripMenuItem();
            paste2 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripSeparator();
            font2 = new ToolStripMenuItem();
            fontDialog1 = new FontDialog();
            toolStrip1 = new ToolStrip();
            imageList1 = new ImageList(components);
            save10 = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            cut10 = new ToolStripButton();
            copy10 = new ToolStripButton();
            paste10 = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            fontInc10 = new ToolStripButton();
            fontDec10 = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            previousLesson10 = new ToolStripButton();
            nextLesson10 = new ToolStripButton();
            error10 = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            cap1 = new ToolStripStatusLabel();
            num1 = new ToolStripStatusLabel();
            modified1 = new ToolStripStatusLabel();
            position1 = new ToolStripStatusLabel();
            hint1 = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            splitContainer1 = new SplitContainer();
            pictureBox1 = new PictureBox();
            menuStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { file1, edit1, format1, goto1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1036, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked_1;
            // 
            // file1
            // 
            file1.DropDownItems.AddRange(new ToolStripItem[] { save1, toolStripMenuItem1, exit1 });
            file1.ImageTransparentColor = Color.Magenta;
            file1.Name = "file1";
            file1.Size = new Size(37, 20);
            file1.Text = "&File";
            // 
            // save1
            // 
            save1.ImageTransparentColor = Color.Magenta;
            save1.Name = "save1";
            save1.ShortcutKeys = Keys.Control | Keys.S;
            save1.Size = new Size(155, 22);
            save1.Text = "&Save All";
            save1.Click += save1_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(152, 6);
            // 
            // exit1
            // 
            exit1.Name = "exit1";
            exit1.ShortcutKeys = Keys.Alt | Keys.F4;
            exit1.Size = new Size(155, 22);
            exit1.Text = "E&xit";
            exit1.Click += exit1_Click;
            // 
            // edit1
            // 
            edit1.DropDownItems.AddRange(new ToolStripItem[] { undo1, toolStripMenuItem4, cut1, copy1, paste1, toolStripSeparator4, find1, replace1, toolStripMenuItem5, selectAll1, toolStripSeparator5, toolStripMenuItem7, toolStripMenuItem8 });
            edit1.Name = "edit1";
            edit1.Size = new Size(39, 20);
            edit1.Text = "&Edit";
            edit1.DropDownOpening += edit1_Click;
            // 
            // undo1
            // 
            undo1.Name = "undo1";
            undo1.ShortcutKeys = Keys.Control | Keys.Z;
            undo1.Size = new Size(180, 22);
            undo1.Text = "&Undo";
            undo1.Click += undo1_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(177, 6);
            // 
            // cut1
            // 
            cut1.ImageTransparentColor = Color.Magenta;
            cut1.Name = "cut1";
            cut1.ShortcutKeys = Keys.Control | Keys.X;
            cut1.Size = new Size(180, 22);
            cut1.Text = "Cu&t";
            cut1.Click += cut1_Click;
            // 
            // copy1
            // 
            copy1.ImageTransparentColor = Color.Magenta;
            copy1.Name = "copy1";
            copy1.ShortcutKeys = Keys.Control | Keys.C;
            copy1.Size = new Size(180, 22);
            copy1.Text = "&Copy";
            copy1.Click += copy1_Click;
            // 
            // paste1
            // 
            paste1.ImageTransparentColor = Color.Magenta;
            paste1.Name = "paste1";
            paste1.ShortcutKeys = Keys.Control | Keys.V;
            paste1.Size = new Size(180, 22);
            paste1.Text = "&Paste";
            paste1.Click += paste1_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(177, 6);
            // 
            // find1
            // 
            find1.Name = "find1";
            find1.ShortcutKeys = Keys.Control | Keys.F;
            find1.Size = new Size(180, 22);
            find1.Text = "Find";
            find1.Click += find1_Click;
            // 
            // replace1
            // 
            replace1.Name = "replace1";
            replace1.ShortcutKeys = Keys.Control | Keys.R;
            replace1.Size = new Size(180, 22);
            replace1.Text = "Replace";
            replace1.Click += replace1_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(177, 6);
            // 
            // selectAll1
            // 
            selectAll1.Name = "selectAll1";
            selectAll1.ShortcutKeys = Keys.Control | Keys.A;
            selectAll1.Size = new Size(180, 22);
            selectAll1.Text = "&Select All";
            selectAll1.Click += selectAll1_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(177, 6);
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.ShortcutKeys = Keys.Control | Keys.B;
            toolStripMenuItem7.Size = new Size(180, 22);
            toolStripMenuItem7.Text = "Bold tag";
            toolStripMenuItem7.Click += toolStripMenuItem7_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.ShortcutKeys = Keys.Control | Keys.I;
            toolStripMenuItem8.Size = new Size(180, 22);
            toolStripMenuItem8.Text = "Italic tag";
            toolStripMenuItem8.Click += toolStripMenuItem8_Click;
            // 
            // format1
            // 
            format1.DropDownItems.AddRange(new ToolStripItem[] { fontInc1, fontDec1, toolStripMenuItem2, font1 });
            format1.Name = "format1";
            format1.Size = new Size(57, 20);
            format1.Text = "F&ormat";
            format1.ToolTipText = "Format";
            // 
            // fontInc1
            // 
            fontInc1.Name = "fontInc1";
            fontInc1.ShortcutKeys = Keys.Control | Keys.Shift | Keys.I;
            fontInc1.Size = new Size(229, 22);
            fontInc1.Text = "&Increase Font";
            fontInc1.Click += fontInc1_Click;
            // 
            // fontDec1
            // 
            fontDec1.Name = "fontDec1";
            fontDec1.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
            fontDec1.Size = new Size(229, 22);
            fontDec1.Text = "&Decrease Font";
            fontDec1.Click += fontDec1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(226, 6);
            // 
            // font1
            // 
            font1.Name = "font1";
            font1.Size = new Size(229, 22);
            font1.Text = "&Font...";
            font1.Click += font1_Click;
            // 
            // goto1
            // 
            goto1.DropDownItems.AddRange(new ToolStripItem[] { previousLesson1, nextLesson1, error1 });
            goto1.Name = "goto1";
            goto1.Size = new Size(47, 20);
            goto1.Text = "GoTo";
            // 
            // previousLesson1
            // 
            previousLesson1.Name = "previousLesson1";
            previousLesson1.ShortcutKeyDisplayString = "Ctrl+Shift+L";
            previousLesson1.Size = new Size(230, 22);
            previousLesson1.Text = "Previous Lesson";
            previousLesson1.Click += Lprev_Click;
            // 
            // nextLesson1
            // 
            nextLesson1.Name = "nextLesson1";
            nextLesson1.ShortcutKeyDisplayString = "Ctrl+L";
            nextLesson1.Size = new Size(230, 22);
            nextLesson1.Text = "Next Lesson";
            nextLesson1.Click += Lnext_Click;
            // 
            // error1
            // 
            error1.Enabled = false;
            error1.Name = "error1";
            error1.ShortcutKeyDisplayString = "Ctrl+E";
            error1.Size = new Size(230, 22);
            error1.Text = "Error";
            error1.Click += error1_Click;
            // 
            // textBox1
            // 
            textBox1.ContextMenuStrip = contextMenuStrip1;
            textBox1.Dock = DockStyle.Fill;
            textBox1.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(0, 0);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(513, 408);
            textBox1.TabIndex = 1;
            textBox1.Text = "";
            textBox1.SelectionChanged += textBox1_SelectionChanged;
            textBox1.Click += textBox1_Click;
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.KeyDown += textBox1_KeyDown;
            textBox1.KeyUp += textBox1_KeyUp;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { save2, toolStripMenuItem3, cut2, copy2, paste2, toolStripMenuItem6, font2 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(116, 126);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // save2
            // 
            save2.Name = "save2";
            save2.Size = new Size(115, 22);
            save2.Text = "&Save All";
            save2.Click += save1_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(112, 6);
            // 
            // cut2
            // 
            cut2.Name = "cut2";
            cut2.Size = new Size(115, 22);
            cut2.Text = "Cu&t";
            cut2.Click += cut1_Click;
            // 
            // copy2
            // 
            copy2.Name = "copy2";
            copy2.Size = new Size(115, 22);
            copy2.Text = "&Copy";
            copy2.Click += copy1_Click;
            // 
            // paste2
            // 
            paste2.Name = "paste2";
            paste2.Size = new Size(115, 22);
            paste2.Text = "&Paste";
            paste2.Click += paste1_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(112, 6);
            // 
            // font2
            // 
            font2.Name = "font2";
            font2.Size = new Size(115, 22);
            font2.Text = "&Font...";
            font2.Click += font1_Click;
            // 
            // fontDialog1
            // 
            fontDialog1.Apply += fontDialog1_Apply;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageList = imageList1;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { save10, toolStripSeparator1, cut10, copy10, paste10, toolStripSeparator2, fontInc10, fontDec10, toolStripSeparator3, previousLesson10, nextLesson10, error10 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(0, 0, 2, 0);
            toolStrip1.Size = new Size(1036, 27);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth8Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "Document.bmp");
            imageList1.Images.SetKeyName(1, "OpenFolder.bmp");
            imageList1.Images.SetKeyName(2, "Save.bmp");
            imageList1.Images.SetKeyName(3, "Cut.bmp");
            imageList1.Images.SetKeyName(4, "Copy.bmp");
            imageList1.Images.SetKeyName(5, "Paste.bmp");
            imageList1.Images.SetKeyName(6, "AlignTableCellMiddleLeftJust.bmp");
            imageList1.Images.SetKeyName(7, "AlignTableCellMiddleCenter.bmp");
            imageList1.Images.SetKeyName(8, "AlignTableCellMiddleRight.bmp");
            // 
            // save10
            // 
            save10.DisplayStyle = ToolStripItemDisplayStyle.Image;
            save10.Image = LUTextEditor.Properties.Resources.Save;
            save10.ImageTransparentColor = Color.Magenta;
            save10.Name = "save10";
            save10.Size = new Size(24, 24);
            save10.Text = "toolStripButton3";
            save10.ToolTipText = "Save All (Ctrl+S)";
            save10.Click += save1_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 27);
            // 
            // cut10
            // 
            cut10.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cut10.Image = LUTextEditor.Properties.Resources.Cut;
            cut10.ImageTransparentColor = Color.Magenta;
            cut10.Name = "cut10";
            cut10.Size = new Size(24, 24);
            cut10.Text = "toolStripButton4";
            cut10.ToolTipText = "Cut (Ctrl+X)";
            cut10.Click += cut1_Click;
            // 
            // copy10
            // 
            copy10.DisplayStyle = ToolStripItemDisplayStyle.Image;
            copy10.Image = LUTextEditor.Properties.Resources.Copy;
            copy10.ImageTransparentColor = Color.Magenta;
            copy10.Name = "copy10";
            copy10.Size = new Size(24, 24);
            copy10.Text = "toolStripButton5";
            copy10.ToolTipText = "Copy (Ctrl+C)";
            copy10.Click += copy1_Click;
            // 
            // paste10
            // 
            paste10.DisplayStyle = ToolStripItemDisplayStyle.Image;
            paste10.Image = LUTextEditor.Properties.Resources.Paste;
            paste10.ImageTransparentColor = Color.Magenta;
            paste10.Name = "paste10";
            paste10.Size = new Size(24, 24);
            paste10.Text = "toolStripButton6";
            paste10.ToolTipText = "Paste (Ctrl+V)";
            paste10.Click += paste1_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 27);
            // 
            // fontInc10
            // 
            fontInc10.DisplayStyle = ToolStripItemDisplayStyle.Text;
            fontInc10.Font = new Font("Wingdings", 9F, FontStyle.Regular, GraphicsUnit.Point);
            fontInc10.Image = (Image)resources.GetObject("fontInc10.Image");
            fontInc10.ImageTransparentColor = Color.Magenta;
            fontInc10.Name = "fontInc10";
            fontInc10.Size = new Size(23, 24);
            fontInc10.Text = "";
            fontInc10.ToolTipText = "Increase Font (Ctrl+Shift+I)";
            fontInc10.Click += fontInc10_Click;
            // 
            // fontDec10
            // 
            fontDec10.DisplayStyle = ToolStripItemDisplayStyle.Text;
            fontDec10.Font = new Font("Wingdings", 9F, FontStyle.Regular, GraphicsUnit.Point);
            fontDec10.Image = (Image)resources.GetObject("fontDec10.Image");
            fontDec10.ImageTransparentColor = Color.Magenta;
            fontDec10.Name = "fontDec10";
            fontDec10.Size = new Size(23, 24);
            fontDec10.Text = "";
            fontDec10.TextAlign = ContentAlignment.BottomRight;
            fontDec10.ToolTipText = "Decrease Font (Ctrl+Shift+D)";
            fontDec10.Click += fontDec10_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 27);
            // 
            // previousLesson10
            // 
            previousLesson10.DisplayStyle = ToolStripItemDisplayStyle.Text;
            previousLesson10.Image = (Image)resources.GetObject("previousLesson10.Image");
            previousLesson10.ImageTransparentColor = Color.Magenta;
            previousLesson10.Name = "previousLesson10";
            previousLesson10.Size = new Size(23, 24);
            previousLesson10.Text = "L↑";
            previousLesson10.ToolTipText = "Goto Previous Lesson (Ctrl+Shift+L)";
            previousLesson10.Click += Lprev_Click;
            // 
            // nextLesson10
            // 
            nextLesson10.DisplayStyle = ToolStripItemDisplayStyle.Text;
            nextLesson10.Image = (Image)resources.GetObject("nextLesson10.Image");
            nextLesson10.ImageTransparentColor = Color.Magenta;
            nextLesson10.Name = "nextLesson10";
            nextLesson10.Size = new Size(23, 24);
            nextLesson10.Text = "L↓";
            nextLesson10.ToolTipText = "Goto Next Lesson (Ctrl+L)";
            nextLesson10.Click += Lnext_Click;
            // 
            // error10
            // 
            error10.Checked = true;
            error10.CheckState = CheckState.Checked;
            error10.DisplayStyle = ToolStripItemDisplayStyle.Text;
            error10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            error10.ForeColor = Color.Red;
            error10.Image = (Image)resources.GetObject("error10.Image");
            error10.ImageTransparentColor = Color.Magenta;
            error10.Name = "error10";
            error10.Size = new Size(39, 24);
            error10.Text = "Error";
            error10.ToolTipText = "GoTo Error (Ctrl+E)";
            error10.Visible = false;
            error10.Click += error1_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { cap1, num1, modified1, position1, hint1 });
            statusStrip1.Location = new Point(0, 459);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 17, 0);
            statusStrip1.Size = new Size(1036, 38);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // cap1
            // 
            cap1.AutoSize = false;
            cap1.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            cap1.BorderStyle = Border3DStyle.Sunken;
            cap1.Name = "cap1";
            cap1.Size = new Size(40, 33);
            cap1.Text = "CAP";
            // 
            // num1
            // 
            num1.AutoSize = false;
            num1.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            num1.BorderStyle = Border3DStyle.Sunken;
            num1.Name = "num1";
            num1.Size = new Size(40, 33);
            num1.Text = "NUM";
            // 
            // modified1
            // 
            modified1.AutoSize = false;
            modified1.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            modified1.BorderStyle = Border3DStyle.Sunken;
            modified1.Name = "modified1";
            modified1.Size = new Size(80, 33);
            modified1.Text = "Modified";
            // 
            // position1
            // 
            position1.AutoSize = false;
            position1.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            position1.BorderStyle = Border3DStyle.Sunken;
            position1.Name = "position1";
            position1.Size = new Size(60, 33);
            position1.Text = "1 : 1";
            // 
            // hint1
            // 
            hint1.Margin = new Padding(5, 3, 0, 2);
            hint1.Name = "hint1";
            hint1.Size = new Size(39, 33);
            hint1.Text = "Ready";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 200;
            timer1.Tick += timer1_Tick;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 51);
            splitContainer1.Margin = new Padding(2, 1, 2, 1);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(textBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(pictureBox1);
            splitContainer1.Size = new Size(1036, 408);
            splitContainer1.SplitterDistance = 513;
            splitContainer1.SplitterWidth = 2;
            splitContainer1.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(2, 1, 2, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(521, 408);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1036, 497);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Text Editor";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private RichTextBox textBox1;
        private ToolStripMenuItem file1;
        private ToolStripMenuItem save1;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem exit1;
        private ToolStripMenuItem format1;
        private ToolStripMenuItem fontInc1;
        private ToolStripMenuItem fontDec1;
        private ToolStripSeparator toolStripMenuItem2;
        private FontDialog fontDialog1;
        private ToolStripMenuItem font1;
        private ToolStripMenuItem edit1;
        private ToolStripMenuItem undo1;
        private ToolStripSeparator toolStripMenuItem4;
        private ToolStripMenuItem cut1;
        private ToolStripMenuItem copy1;
        private ToolStripMenuItem paste1;
        private ToolStripSeparator toolStripMenuItem5;
        private ToolStripMenuItem selectAll1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem cut2;
        private ToolStripMenuItem copy2;
        private ToolStripMenuItem paste2;
        private ToolStripSeparator toolStripMenuItem6;
        private ToolStripMenuItem font2;
        private ToolStrip toolStrip1;
        private ToolStripButton save10;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton cut10;
        private ToolStripButton copy10;
        private ToolStripButton paste10;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton fontInc10;
        private ToolStripButton fontDec10;
        private ToolStripSeparator toolStripSeparator3;
        private ImageList imageList1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel cap1;
        private ToolStripStatusLabel num1;
        private ToolStripStatusLabel modified1;
        private ToolStripStatusLabel hint1;
        private System.Windows.Forms.Timer timer1;
        private ToolStripStatusLabel position1;
        private ToolStripMenuItem save2;
        private ToolStripSeparator toolStripMenuItem3;
        private SplitContainer splitContainer1;
        private PictureBox pictureBox1;
        private ToolStripButton nextLesson10;
        private ToolStripButton previousLesson10;
        private ToolStripMenuItem goto1;
        private ToolStripMenuItem previousLesson1;
        private ToolStripMenuItem nextLesson1;
        private ToolStripMenuItem error1;
        private ToolStripButton error10;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem find1;
        private ToolStripMenuItem replace1;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem toolStripMenuItem7;
        private ToolStripMenuItem toolStripMenuItem8;
    }
}

