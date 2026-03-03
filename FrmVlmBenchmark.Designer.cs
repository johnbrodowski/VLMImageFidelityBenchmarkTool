namespace VLMImageFidelityBenchmarkTool
{
    partial class FrmVlmBenchmark
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            selectModelToolStripMenuItem = new ToolStripMenuItem();
            modelToolStripMenuItem = new ToolStripMenuItem();
            projToolStripMenuItem = new ToolStripMenuItem();
            loadModelToolStripMenuItem = new ToolStripMenuItem();
            resetDefaultsToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statsLabel = new ToolStripStatusLabel();
            lblSystemPrompt = new Label();
            txtSystemPrompt = new TextBox();
            rtbChat = new RichTextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            btnStop = new Button();
            pbOriginal = new PictureBox();
            pbPreview = new PictureBox();
            trkScale = new TrackBar();
            trkQuality = new TrackBar();
            lblScale = new Label();
            lblQuality = new Label();
            txtImagePath = new TextBox();
            btnImage = new Button();
            btnResetImage = new Button();
            lvRunLog = new ListView();
            colTime = new ColumnHeader();
            colFile = new ColumnHeader();
            colTokens = new ColumnHeader();
            colTps = new ColumnHeader();
            colTtft = new ColumnHeader();
            colSize = new ColumnHeader();
            colScale = new ColumnHeader();
            colQuality = new ColumnHeader();
            colStopped = new ColumnHeader();
            btnSaveReport = new Button();
            lblTestPrompt = new Label();
            txtTestPrompt = new TextBox();
            lblQualityStep = new Label();
            nudQualityStep = new NumericUpDown();
            lblQualityPasses = new Label();
            nudQualityPasses = new NumericUpDown();
            lblScaleStep = new Label();
            nudScaleStep = new NumericUpDown();
            lblScalePasses = new Label();
            nudScalePasses = new NumericUpDown();
            lblScaleStart = new Label();
            nudScaleStart = new NumericUpDown();
            lblScaleEnd = new Label();
            nudScaleEnd = new NumericUpDown();
            lblQualityStart = new Label();
            nudQualityStart = new NumericUpDown();
            lblQualityEnd = new Label();
            nudQualityEnd = new NumericUpDown();
            btnRunTest = new Button();
            btnStopTest = new Button();
            toolTip1 = new ToolTip(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkScale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkQuality).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityPasses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScalePasses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleEnd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityEnd).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(884, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { selectModelToolStripMenuItem, loadModelToolStripMenuItem, resetDefaultsToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // selectModelToolStripMenuItem
            // 
            selectModelToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { modelToolStripMenuItem, projToolStripMenuItem });
            selectModelToolStripMenuItem.Name = "selectModelToolStripMenuItem";
            selectModelToolStripMenuItem.Size = new Size(148, 22);
            selectModelToolStripMenuItem.Text = "&Select Models";
            // 
            // modelToolStripMenuItem
            // 
            modelToolStripMenuItem.Name = "modelToolStripMenuItem";
            modelToolStripMenuItem.Size = new Size(137, 22);
            modelToolStripMenuItem.Text = "Model…";
            // 
            // projToolStripMenuItem
            // 
            projToolStripMenuItem.Name = "projToolStripMenuItem";
            projToolStripMenuItem.Size = new Size(137, 22);
            projToolStripMenuItem.Text = "Projection…";
            // 
            // loadModelToolStripMenuItem
            // 
            loadModelToolStripMenuItem.Name = "loadModelToolStripMenuItem";
            loadModelToolStripMenuItem.Size = new Size(148, 22);
            loadModelToolStripMenuItem.Text = "&Load Model";
            // 
            // resetDefaultsToolStripMenuItem
            // 
            resetDefaultsToolStripMenuItem.Name = "resetDefaultsToolStripMenuItem";
            resetDefaultsToolStripMenuItem.Size = new Size(148, 22);
            resetDefaultsToolStripMenuItem.Text = "Reset &Defaults";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel, statsLabel });
            statusStrip1.Location = new Point(0, 639);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(884, 22);
            statusStrip1.TabIndex = 1;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(869, 17);
            statusLabel.Spring = true;
            statusLabel.Text = "Ready";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statsLabel
            // 
            statsLabel.Name = "statsLabel";
            statsLabel.Size = new Size(0, 17);
            statsLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSystemPrompt
            // 
            lblSystemPrompt.AutoSize = true;
            lblSystemPrompt.Location = new Point(8, 32);
            lblSystemPrompt.Name = "lblSystemPrompt";
            lblSystemPrompt.Size = new Size(91, 15);
            lblSystemPrompt.TabIndex = 0;
            lblSystemPrompt.Text = "System Prompt:";
            // 
            // txtSystemPrompt
            // 
            txtSystemPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSystemPrompt.Location = new Point(104, 32);
            txtSystemPrompt.Multiline = true;
            txtSystemPrompt.Name = "txtSystemPrompt";
            txtSystemPrompt.Size = new Size(165, 44);
            txtSystemPrompt.TabIndex = 2;
            txtSystemPrompt.Text = "You are a helpful assistant.";
            toolTip1.SetToolTip(txtSystemPrompt, "System prompt sent with every message");
            // 
            // rtbChat
            // 
            rtbChat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbChat.BorderStyle = BorderStyle.None;
            rtbChat.Location = new Point(4, 82);
            rtbChat.Name = "rtbChat";
            rtbChat.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbChat.Size = new Size(263, 230);
            rtbChat.TabIndex = 3;
            rtbChat.Text = "";
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Location = new Point(4, 320);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "message";
            txtMessage.Size = new Size(178, 62);
            txtMessage.TabIndex = 4;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSend.Location = new Point(188, 354);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 5;
            btnSend.Text = "Send";
            toolTip1.SetToolTip(btnSend, "Send message to the model");
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += button1_Click;
            // 
            // btnStop
            // 
            btnStop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStop.Enabled = false;
            btnStop.Location = new Point(188, 325);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 6;
            btnStop.Text = "Stop";
            toolTip1.SetToolTip(btnStop, "Stop generation without unloading model");
            btnStop.UseVisualStyleBackColor = true;
            // 
            // pbOriginal
            // 
            pbOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pbOriginal.Location = new Point(275, 32);
            pbOriginal.Name = "pbOriginal";
            pbOriginal.Size = new Size(294, 280);
            pbOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pbOriginal.TabIndex = 7;
            pbOriginal.TabStop = false;
            toolTip1.SetToolTip(pbOriginal, "Original image");
            // 
            // pbPreview
            // 
            pbPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pbPreview.Location = new Point(575, 32);
            pbPreview.Name = "pbPreview";
            pbPreview.Size = new Size(303, 280);
            pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pbPreview.TabIndex = 8;
            pbPreview.TabStop = false;
            toolTip1.SetToolTip(pbPreview, "Modified preview — this is what gets sent to the model");
            // 
            // trkScale
            // 
            trkScale.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            trkScale.AutoSize = false;
            trkScale.LargeChange = 10;
            trkScale.Location = new Point(349, 319);
            trkScale.Maximum = 200;
            trkScale.Minimum = 10;
            trkScale.Name = "trkScale";
            trkScale.Size = new Size(529, 20);
            trkScale.SmallChange = 5;
            trkScale.TabIndex = 7;
            trkScale.TickFrequency = 10;
            toolTip1.SetToolTip(trkScale, "Left = smaller, Right = larger. Center (100%) = original size");
            trkScale.Value = 100;
            // 
            // trkQuality
            // 
            trkQuality.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            trkQuality.AutoSize = false;
            trkQuality.Location = new Point(349, 341);
            trkQuality.Maximum = 100;
            trkQuality.Minimum = 1;
            trkQuality.Name = "trkQuality";
            trkQuality.Size = new Size(529, 20);
            trkQuality.TabIndex = 8;
            trkQuality.TickFrequency = 5;
            toolTip1.SetToolTip(trkQuality, "Left = lower quality/grainy, Right = higher quality/sharp");
            trkQuality.Value = 95;
            // 
            // lblScale
            // 
            lblScale.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblScale.AutoSize = true;
            lblScale.Location = new Point(275, 319);
            lblScale.Name = "lblScale";
            lblScale.Size = new Size(68, 15);
            lblScale.TabIndex = 9;
            lblScale.Text = "Scale: 100%";
            // 
            // lblQuality
            // 
            lblQuality.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblQuality.AutoSize = true;
            lblQuality.Location = new Point(275, 346);
            lblQuality.Name = "lblQuality";
            lblQuality.Size = new Size(63, 15);
            lblQuality.TabIndex = 10;
            lblQuality.Text = "Quality: 95";
            // 
            // txtImagePath
            // 
            txtImagePath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtImagePath.Location = new Point(275, 364);
            txtImagePath.Name = "txtImagePath";
            txtImagePath.PlaceholderText = "image path";
            txtImagePath.ReadOnly = true;
            txtImagePath.Size = new Size(437, 23);
            txtImagePath.TabIndex = 9;
            toolTip1.SetToolTip(txtImagePath, "Path to the selected image");
            // 
            // btnImage
            // 
            btnImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImage.Location = new Point(718, 363);
            btnImage.Name = "btnImage";
            btnImage.Size = new Size(75, 23);
            btnImage.TabIndex = 10;
            btnImage.Text = "Image…";
            btnImage.UseVisualStyleBackColor = true;
            // 
            // btnResetImage
            // 
            btnResetImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetImage.Location = new Point(799, 363);
            btnResetImage.Name = "btnResetImage";
            btnResetImage.Size = new Size(75, 23);
            btnResetImage.TabIndex = 11;
            btnResetImage.Text = "Reset";
            toolTip1.SetToolTip(btnResetImage, "Reset scale to 100% and quality to 95");
            btnResetImage.UseVisualStyleBackColor = true;
            // 
            // lvRunLog
            // 
            lvRunLog.AllowColumnReorder = true;
            lvRunLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvRunLog.BorderStyle = BorderStyle.None;
            lvRunLog.Columns.AddRange(new ColumnHeader[] { colTime, colFile, colTokens, colTps, colTtft, colSize, colScale, colQuality, colStopped });
            lvRunLog.FullRowSelect = true;
            lvRunLog.GridLines = true;
            lvRunLog.Location = new Point(0, 473);
            lvRunLog.Name = "lvRunLog";
            lvRunLog.Size = new Size(884, 163);
            lvRunLog.TabIndex = 19;
            lvRunLog.UseCompatibleStateImageBehavior = false;
            lvRunLog.View = View.Details;
            // 
            // colTime
            // 
            colTime.Text = "Time";
            colTime.Width = 70;
            // 
            // colFile
            // 
            colFile.Text = "File";
            colFile.Width = 160;
            // 
            // colTokens
            // 
            colTokens.Text = "Tokens";
            colTokens.Width = 65;
            // 
            // colTps
            // 
            colTps.Text = "Tok/s";
            colTps.Width = 65;
            // 
            // colTtft
            // 
            colTtft.Text = "TTFT (ms)";
            colTtft.Width = 75;
            // 
            // colSize
            // 
            colSize.Text = "Size";
            colSize.Width = 90;
            // 
            // colScale
            // 
            colScale.Text = "Scale %";
            colScale.Width = 65;
            // 
            // colQuality
            // 
            colQuality.Text = "Quality";
            colQuality.Width = 65;
            // 
            // colStopped
            // 
            colStopped.Text = "Stopped";
            // 
            // btnSaveReport
            // 
            btnSaveReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveReport.Location = new Point(783, 442);
            btnSaveReport.Name = "btnSaveReport";
            btnSaveReport.Size = new Size(95, 23);
            btnSaveReport.TabIndex = 20;
            btnSaveReport.Text = "Save Report…";
            toolTip1.SetToolTip(btnSaveReport, "Save run log as CSV (sorted by tok/s descending)");
            btnSaveReport.UseVisualStyleBackColor = true;
            // 
            // lblTestPrompt
            // 
            lblTestPrompt.AutoSize = true;
            lblTestPrompt.Location = new Point(4, 395);
            lblTestPrompt.Name = "lblTestPrompt";
            lblTestPrompt.Size = new Size(74, 15);
            lblTestPrompt.TabIndex = 12;
            lblTestPrompt.Text = "Test Prompt:";
            // 
            // txtTestPrompt
            // 
            txtTestPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTestPrompt.Location = new Point(89, 391);
            txtTestPrompt.Name = "txtTestPrompt";
            txtTestPrompt.Size = new Size(795, 23);
            txtTestPrompt.TabIndex = 12;
            txtTestPrompt.Text = "Describe what is in this image.";
            toolTip1.SetToolTip(txtTestPrompt, "Prompt used for each auto-test run");
            // 
            // lblQualityStep
            // 
            lblQualityStep.AutoSize = true;
            lblQualityStep.Location = new Point(4, 422);
            lblQualityStep.Name = "lblQualityStep";
            lblQualityStep.Size = new Size(45, 15);
            lblQualityStep.TabIndex = 13;
            lblQualityStep.Text = "Q Step:";
            // 
            // nudQualityStep
            // 
            nudQualityStep.BorderStyle = BorderStyle.None;
            nudQualityStep.Location = new Point(59, 419);
            nudQualityStep.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudQualityStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQualityStep.Name = "nudQualityStep";
            nudQualityStep.Size = new Size(55, 19);
            nudQualityStep.TabIndex = 13;
            toolTip1.SetToolTip(nudQualityStep, "Quality decrement per pass");
            nudQualityStep.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblQualityPasses
            // 
            lblQualityPasses.AutoSize = true;
            lblQualityPasses.Location = new Point(122, 422);
            lblQualityPasses.Name = "lblQualityPasses";
            lblQualityPasses.Size = new Size(56, 15);
            lblQualityPasses.TabIndex = 14;
            lblQualityPasses.Text = "Q Passes:";
            // 
            // nudQualityPasses
            // 
            nudQualityPasses.BorderStyle = BorderStyle.None;
            nudQualityPasses.Location = new Point(189, 419);
            nudQualityPasses.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudQualityPasses.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQualityPasses.Name = "nudQualityPasses";
            nudQualityPasses.Size = new Size(55, 19);
            nudQualityPasses.TabIndex = 14;
            toolTip1.SetToolTip(nudQualityPasses, "Number of quality steps at each scale level");
            nudQualityPasses.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // lblScaleStep
            // 
            lblScaleStep.AutoSize = true;
            lblScaleStep.Location = new Point(252, 422);
            lblScaleStep.Name = "lblScaleStep";
            lblScaleStep.Size = new Size(63, 15);
            lblScaleStep.TabIndex = 15;
            lblScaleStep.Text = "Scale Step:";
            // 
            // nudScaleStep
            // 
            nudScaleStep.BorderStyle = BorderStyle.None;
            nudScaleStep.Location = new Point(324, 419);
            nudScaleStep.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudScaleStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScaleStep.Name = "nudScaleStep";
            nudScaleStep.Size = new Size(55, 19);
            nudScaleStep.TabIndex = 15;
            toolTip1.SetToolTip(nudScaleStep, "Scale decrement per scale pass (%)");
            nudScaleStep.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // lblScalePasses
            // 
            lblScalePasses.AutoSize = true;
            lblScalePasses.Location = new Point(387, 422);
            lblScalePasses.Name = "lblScalePasses";
            lblScalePasses.Size = new Size(74, 15);
            lblScalePasses.TabIndex = 16;
            lblScalePasses.Text = "Scale Passes:";
            // 
            // nudScalePasses
            // 
            nudScalePasses.BorderStyle = BorderStyle.None;
            nudScalePasses.Location = new Point(469, 419);
            nudScalePasses.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudScalePasses.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScalePasses.Name = "nudScalePasses";
            nudScalePasses.Size = new Size(55, 19);
            nudScalePasses.TabIndex = 16;
            toolTip1.SetToolTip(nudScalePasses, "Number of scale levels to test");
            nudScalePasses.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // lblScaleStart
            // 
            lblScaleStart.AutoSize = true;
            lblScaleStart.Location = new Point(4, 445);
            lblScaleStart.Name = "lblScaleStart";
            lblScaleStart.Size = new Size(37, 15);
            lblScaleStart.TabIndex = 30;
            lblScaleStart.Text = "Scale:";
            // 
            // nudScaleStart
            // 
            nudScaleStart.BackColor = SystemColors.Window;
            nudScaleStart.BorderStyle = BorderStyle.None;
            nudScaleStart.Location = new Point(46, 442);
            nudScaleStart.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudScaleStart.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScaleStart.Name = "nudScaleStart";
            nudScaleStart.Size = new Size(55, 19);
            nudScaleStart.TabIndex = 31;
            toolTip1.SetToolTip(nudScaleStart, "Scale % to start sweep from");
            nudScaleStart.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblScaleEnd
            // 
            lblScaleEnd.AutoSize = true;
            lblScaleEnd.Location = new Point(106, 445);
            lblScaleEnd.Name = "lblScaleEnd";
            lblScaleEnd.Size = new Size(18, 15);
            lblScaleEnd.TabIndex = 32;
            lblScaleEnd.Text = "to";
            // 
            // nudScaleEnd
            // 
            nudScaleEnd.BorderStyle = BorderStyle.None;
            nudScaleEnd.Location = new Point(124, 442);
            nudScaleEnd.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudScaleEnd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScaleEnd.Name = "nudScaleEnd";
            nudScaleEnd.Size = new Size(55, 19);
            nudScaleEnd.TabIndex = 33;
            toolTip1.SetToolTip(nudScaleEnd, "Scale % to end sweep at");
            nudScaleEnd.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblQualityStart
            // 
            lblQualityStart.AutoSize = true;
            lblQualityStart.Location = new Point(194, 445);
            lblQualityStart.Name = "lblQualityStart";
            lblQualityStart.Size = new Size(48, 15);
            lblQualityStart.TabIndex = 34;
            lblQualityStart.Text = "Quality:";
            // 
            // nudQualityStart
            // 
            nudQualityStart.BorderStyle = BorderStyle.None;
            nudQualityStart.Location = new Point(246, 442);
            nudQualityStart.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQualityStart.Name = "nudQualityStart";
            nudQualityStart.Size = new Size(55, 19);
            nudQualityStart.TabIndex = 35;
            toolTip1.SetToolTip(nudQualityStart, "Quality value to start sweep from");
            nudQualityStart.Value = new decimal(new int[] { 95, 0, 0, 0 });
            // 
            // lblQualityEnd
            // 
            lblQualityEnd.AutoSize = true;
            lblQualityEnd.Location = new Point(306, 445);
            lblQualityEnd.Name = "lblQualityEnd";
            lblQualityEnd.Size = new Size(18, 15);
            lblQualityEnd.TabIndex = 36;
            lblQualityEnd.Text = "to";
            // 
            // nudQualityEnd
            // 
            nudQualityEnd.BorderStyle = BorderStyle.None;
            nudQualityEnd.Location = new Point(324, 444);
            nudQualityEnd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQualityEnd.Name = "nudQualityEnd";
            nudQualityEnd.Size = new Size(55, 19);
            nudQualityEnd.TabIndex = 37;
            toolTip1.SetToolTip(nudQualityEnd, "Quality value to end sweep at");
            nudQualityEnd.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnRunTest
            // 
            btnRunTest.Location = new Point(532, 418);
            btnRunTest.Name = "btnRunTest";
            btnRunTest.Size = new Size(90, 23);
            btnRunTest.TabIndex = 17;
            btnRunTest.Text = "Run Test";
            toolTip1.SetToolTip(btnRunTest, "Start automated scale/quality test");
            btnRunTest.UseVisualStyleBackColor = true;
            // 
            // btnStopTest
            // 
            btnStopTest.Enabled = false;
            btnStopTest.Location = new Point(628, 418);
            btnStopTest.Name = "btnStopTest";
            btnStopTest.Size = new Size(90, 23);
            btnStopTest.TabIndex = 18;
            btnStopTest.Text = "Stop Test";
            toolTip1.SetToolTip(btnStopTest, "Cancel the running auto-test");
            btnStopTest.UseVisualStyleBackColor = true;
            // 
            // FrmVlmBenchmark
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 661);
            Controls.Add(lblSystemPrompt);
            Controls.Add(txtSystemPrompt);
            Controls.Add(rtbChat);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            Controls.Add(btnStop);
            Controls.Add(pbOriginal);
            Controls.Add(pbPreview);
            Controls.Add(lblScale);
            Controls.Add(trkScale);
            Controls.Add(lblQuality);
            Controls.Add(trkQuality);
            Controls.Add(txtImagePath);
            Controls.Add(btnImage);
            Controls.Add(btnResetImage);
            Controls.Add(lblTestPrompt);
            Controls.Add(txtTestPrompt);
            Controls.Add(lblQualityStep);
            Controls.Add(nudQualityStep);
            Controls.Add(lblQualityPasses);
            Controls.Add(nudQualityPasses);
            Controls.Add(lblScaleStep);
            Controls.Add(nudScaleStep);
            Controls.Add(lblScalePasses);
            Controls.Add(nudScalePasses);
            Controls.Add(btnRunTest);
            Controls.Add(btnStopTest);
            Controls.Add(lblScaleStart);
            Controls.Add(nudScaleStart);
            Controls.Add(lblScaleEnd);
            Controls.Add(nudScaleEnd);
            Controls.Add(lblQualityStart);
            Controls.Add(nudQualityStart);
            Controls.Add(lblQualityEnd);
            Controls.Add(nudQualityEnd);
            Controls.Add(lvRunLog);
            Controls.Add(btnSaveReport);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(900, 700);
            Name = "FrmVlmBenchmark";
            Text = "FrmApiTests";
            Load += FrmApiTests_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkScale).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkQuality).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityPasses).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScalePasses).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleEnd).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityEnd).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem selectModelToolStripMenuItem;
        private ToolStripMenuItem modelToolStripMenuItem;
        private ToolStripMenuItem projToolStripMenuItem;
        private ToolStripMenuItem loadModelToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel statsLabel;
        private Label lblSystemPrompt;
        private TextBox txtSystemPrompt;
        private RichTextBox rtbChat;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnStop;
        private PictureBox pbOriginal;
        private PictureBox pbPreview;
        private TrackBar trkScale;
        private TrackBar trkQuality;
        private Label lblScale;
        private Label lblQuality;
        private TextBox txtImagePath;
        private Button btnImage;
        private Button btnResetImage;
        private ListView lvRunLog;
        private ColumnHeader colTime;
        private ColumnHeader colFile;
        private ColumnHeader colTokens;
        private ColumnHeader colTps;
        private ColumnHeader colTtft;
        private ColumnHeader colSize;
        private ColumnHeader colScale;
        private ColumnHeader colQuality;
        private ColumnHeader colStopped;
        private Button btnSaveReport;
        private Label lblTestPrompt;
        private TextBox txtTestPrompt;
        private Label lblQualityStep;
        private NumericUpDown nudQualityStep;
        private Label lblQualityPasses;
        private NumericUpDown nudQualityPasses;
        private Label lblScaleStep;
        private NumericUpDown nudScaleStep;
        private Label lblScalePasses;
        private NumericUpDown nudScalePasses;
        private Button btnRunTest;
        private Button btnStopTest;
        private Label lblScaleStart;
        private NumericUpDown nudScaleStart;
        private Label lblScaleEnd;
        private NumericUpDown nudScaleEnd;
        private Label lblQualityStart;
        private NumericUpDown nudQualityStart;
        private Label lblQualityEnd;
        private NumericUpDown nudQualityEnd;
        private ToolTip toolTip1;
        private ToolStripMenuItem resetDefaultsToolStripMenuItem;
    }






}