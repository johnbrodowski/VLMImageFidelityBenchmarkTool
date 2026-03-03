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
            toolTip1 = new ToolTip(components);
            txtSystemPrompt = new TextBox();
            btnStop = new Button();
            btnSend = new Button();
            pbOriginal = new PictureBox();
            pbPreview = new PictureBox();
            trkScale = new TrackBar();
            trkQuality = new TrackBar();
            txtImagePath = new TextBox();
            btnResetImage = new Button();
            txtTestPrompt = new TextBox();
            chkSweepScale = new CheckBox();
            nudScaleStart = new NumericUpDown();
            nudScaleEnd = new NumericUpDown();
            nudScaleStep = new NumericUpDown();
            chkSweepQuality = new CheckBox();
            nudQualityStart = new NumericUpDown();
            nudQualityEnd = new NumericUpDown();
            nudQualityStep = new NumericUpDown();
            chkSweepTemp = new CheckBox();
            nudTempStart = new NumericUpDown();
            nudTempEnd = new NumericUpDown();
            nudTempStep = new NumericUpDown();
            btnRunTest = new Button();
            btnStopTest = new Button();
            btnSaveReport = new Button();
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
            rtbChat = new RichTextBox();
            txtMessage = new TextBox();
            lblScale = new Label();
            lblQuality = new Label();
            btnImage = new Button();
            grpTest = new GroupBox();
            lblTestPrompt = new Label();
            lblScaleFrom = new Label();
            lblScaleTo = new Label();
            lblScaleStep = new Label();
            lblQualityFrom = new Label();
            lblQualityTo = new Label();
            lblQualityStep = new Label();
            lblTempFrom = new Label();
            lblTempTo = new Label();
            lblTempStep = new Label();
            lvRunLog = new ListView();
            colTime = new ColumnHeader();
            colFile = new ColumnHeader();
            colTokens = new ColumnHeader();
            colTps = new ColumnHeader();
            colTtft = new ColumnHeader();
            colSize = new ColumnHeader();
            colScale = new ColumnHeader();
            colQuality = new ColumnHeader();
            colTemp = new ColumnHeader();
            colStopped = new ColumnHeader();
            nudScalePasses = new NumericUpDown();
            nudQualityPasses = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pbOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkScale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkQuality).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleEnd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityEnd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTempStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTempEnd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTempStep).BeginInit();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            grpTest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudScalePasses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityPasses).BeginInit();
            SuspendLayout();
            // 
            // txtSystemPrompt
            // 
            txtSystemPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSystemPrompt.Location = new Point(104, 30);
            txtSystemPrompt.Multiline = true;
            txtSystemPrompt.Name = "txtSystemPrompt";
            txtSystemPrompt.Size = new Size(163, 44);
            txtSystemPrompt.TabIndex = 2;
            txtSystemPrompt.Text = "You are a helpful assistant.";
            toolTip1.SetToolTip(txtSystemPrompt, "System prompt sent with every message");
            // 
            // btnStop
            // 
            btnStop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStop.Enabled = false;
            btnStop.Location = new Point(188, 331);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 5;
            btnStop.Text = "Stop";
            toolTip1.SetToolTip(btnStop, "Stop generation without unloading model");
            btnStop.UseVisualStyleBackColor = true;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSend.Location = new Point(188, 359);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 6;
            btnSend.Text = "Send";
            toolTip1.SetToolTip(btnSend, "Send message to the model");
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += button1_Click;
            // 
            // pbOriginal
            // 
            pbOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pbOriginal.Location = new Point(275, 30);
            pbOriginal.Name = "pbOriginal";
            pbOriginal.Size = new Size(330, 270);
            pbOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pbOriginal.TabIndex = 7;
            pbOriginal.TabStop = false;
            toolTip1.SetToolTip(pbOriginal, "Original image");
            // 
            // pbPreview
            // 
            pbPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pbPreview.Location = new Point(613, 30);
            pbPreview.Name = "pbPreview";
            pbPreview.Size = new Size(340, 270);
            pbPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pbPreview.TabIndex = 8;
            pbPreview.TabStop = false;
            toolTip1.SetToolTip(pbPreview, "Modified preview — what gets sent to the model");
            // 
            // trkScale
            // 
            trkScale.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            trkScale.AutoSize = false;
            trkScale.LargeChange = 10;
            trkScale.Location = new Point(378, 306);
            trkScale.Maximum = 200;
            trkScale.Minimum = 10;
            trkScale.Name = "trkScale";
            trkScale.Size = new Size(575, 20);
            trkScale.SmallChange = 5;
            trkScale.TabIndex = 10;
            trkScale.TickFrequency = 10;
            toolTip1.SetToolTip(trkScale, "Left = smaller, Right = larger. 100% = original size");
            trkScale.Value = 100;
            // 
            // trkQuality
            // 
            trkQuality.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            trkQuality.AutoSize = false;
            trkQuality.Location = new Point(378, 330);
            trkQuality.Maximum = 100;
            trkQuality.Minimum = 1;
            trkQuality.Name = "trkQuality";
            trkQuality.Size = new Size(575, 20);
            trkQuality.TabIndex = 12;
            trkQuality.TickFrequency = 5;
            toolTip1.SetToolTip(trkQuality, "Left = lower quality/grainy, Right = higher quality/sharp");
            trkQuality.Value = 95;
            // 
            // txtImagePath
            // 
            txtImagePath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtImagePath.Location = new Point(275, 356);
            txtImagePath.Name = "txtImagePath";
            txtImagePath.PlaceholderText = "image path";
            txtImagePath.ReadOnly = true;
            txtImagePath.Size = new Size(476, 23);
            txtImagePath.TabIndex = 13;
            toolTip1.SetToolTip(txtImagePath, "Path to the selected image");
            // 
            // btnResetImage
            // 
            btnResetImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetImage.Location = new Point(838, 355);
            btnResetImage.Name = "btnResetImage";
            btnResetImage.Size = new Size(115, 23);
            btnResetImage.TabIndex = 15;
            btnResetImage.Text = "Reset Scale/Quality";
            toolTip1.SetToolTip(btnResetImage, "Reset scale to 100% and quality to 95");
            btnResetImage.UseVisualStyleBackColor = true;
            // 
            // txtTestPrompt
            // 
            txtTestPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTestPrompt.Location = new Point(82, 19);
            txtTestPrompt.Name = "txtTestPrompt";
            txtTestPrompt.Size = new Size(855, 23);
            txtTestPrompt.TabIndex = 1;
            txtTestPrompt.Text = "Describe what is in this image.";
            toolTip1.SetToolTip(txtTestPrompt, "Prompt used for each auto-test run");
            // 
            // chkSweepScale
            // 
            chkSweepScale.AutoSize = true;
            chkSweepScale.Checked = true;
            chkSweepScale.CheckState = CheckState.Checked;
            chkSweepScale.Location = new Point(6, 50);
            chkSweepScale.Name = "chkSweepScale";
            chkSweepScale.Size = new Size(103, 19);
            chkSweepScale.TabIndex = 2;
            chkSweepScale.Text = "Sweep Scale %";
            toolTip1.SetToolTip(chkSweepScale, "Include image scale in the sweep");
            // 
            // nudScaleStart
            // 
            nudScaleStart.BorderStyle = BorderStyle.None;
            nudScaleStart.Location = new Point(181, 50);
            nudScaleStart.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudScaleStart.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScaleStart.Name = "nudScaleStart";
            nudScaleStart.Size = new Size(58, 19);
            nudScaleStart.TabIndex = 4;
            toolTip1.SetToolTip(nudScaleStart, "Scale % to start sweep from (high end)");
            nudScaleStart.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // nudScaleEnd
            // 
            nudScaleEnd.BorderStyle = BorderStyle.None;
            nudScaleEnd.Location = new Point(275, 50);
            nudScaleEnd.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudScaleEnd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScaleEnd.Name = "nudScaleEnd";
            nudScaleEnd.Size = new Size(57, 19);
            nudScaleEnd.TabIndex = 6;
            toolTip1.SetToolTip(nudScaleEnd, "Scale % to end sweep at (low end)");
            nudScaleEnd.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // nudScaleStep
            // 
            nudScaleStep.BorderStyle = BorderStyle.None;
            nudScaleStep.Location = new Point(389, 50);
            nudScaleStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudScaleStep.Name = "nudScaleStep";
            nudScaleStep.Size = new Size(58, 19);
            nudScaleStep.TabIndex = 8;
            toolTip1.SetToolTip(nudScaleStep, "Step size between scale values");
            nudScaleStep.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // chkSweepQuality
            // 
            chkSweepQuality.AutoSize = true;
            chkSweepQuality.Checked = true;
            chkSweepQuality.CheckState = CheckState.Checked;
            chkSweepQuality.Location = new Point(6, 72);
            chkSweepQuality.Name = "chkSweepQuality";
            chkSweepQuality.Size = new Size(114, 19);
            chkSweepQuality.TabIndex = 9;
            chkSweepQuality.Text = "Sweep Quality %";
            toolTip1.SetToolTip(chkSweepQuality, "Include JPEG quality in the sweep");
            // 
            // nudQualityStart
            // 
            nudQualityStart.BorderStyle = BorderStyle.None;
            nudQualityStart.Location = new Point(181, 72);
            nudQualityStart.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQualityStart.Name = "nudQualityStart";
            nudQualityStart.Size = new Size(58, 19);
            nudQualityStart.TabIndex = 11;
            toolTip1.SetToolTip(nudQualityStart, "Quality value to start sweep from (high end)");
            nudQualityStart.Value = new decimal(new int[] { 95, 0, 0, 0 });
            // 
            // nudQualityEnd
            // 
            nudQualityEnd.BorderStyle = BorderStyle.None;
            nudQualityEnd.Location = new Point(275, 72);
            nudQualityEnd.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQualityEnd.Name = "nudQualityEnd";
            nudQualityEnd.Size = new Size(57, 19);
            nudQualityEnd.TabIndex = 13;
            toolTip1.SetToolTip(nudQualityEnd, "Quality value to end sweep at (low end)");
            nudQualityEnd.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudQualityStep
            // 
            nudQualityStep.BorderStyle = BorderStyle.None;
            nudQualityStep.Location = new Point(389, 72);
            nudQualityStep.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudQualityStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQualityStep.Name = "nudQualityStep";
            nudQualityStep.Size = new Size(58, 19);
            nudQualityStep.TabIndex = 15;
            toolTip1.SetToolTip(nudQualityStep, "Step size between quality values");
            nudQualityStep.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // chkSweepTemp
            // 
            chkSweepTemp.AutoSize = true;
            chkSweepTemp.Location = new Point(6, 94);
            chkSweepTemp.Name = "chkSweepTemp";
            chkSweepTemp.Size = new Size(130, 19);
            chkSweepTemp.TabIndex = 16;
            chkSweepTemp.Text = "Sweep Temperature";
            toolTip1.SetToolTip(chkSweepTemp, "Include sampling temperature in the sweep");
            // 
            // nudTempStart
            // 
            nudTempStart.BorderStyle = BorderStyle.None;
            nudTempStart.DecimalPlaces = 2;
            nudTempStart.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudTempStart.Location = new Point(181, 94);
            nudTempStart.Maximum = new decimal(new int[] { 200, 0, 0, 131072 });
            nudTempStart.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudTempStart.Name = "nudTempStart";
            nudTempStart.Size = new Size(58, 19);
            nudTempStart.TabIndex = 18;
            toolTip1.SetToolTip(nudTempStart, "Temperature to start sweep from");
            nudTempStart.Value = new decimal(new int[] { 100, 0, 0, 131072 });
            // 
            // nudTempEnd
            // 
            nudTempEnd.BorderStyle = BorderStyle.None;
            nudTempEnd.DecimalPlaces = 2;
            nudTempEnd.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudTempEnd.Location = new Point(275, 94);
            nudTempEnd.Maximum = new decimal(new int[] { 200, 0, 0, 131072 });
            nudTempEnd.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudTempEnd.Name = "nudTempEnd";
            nudTempEnd.Size = new Size(57, 19);
            nudTempEnd.TabIndex = 20;
            toolTip1.SetToolTip(nudTempEnd, "Temperature to end sweep at");
            nudTempEnd.Value = new decimal(new int[] { 10, 0, 0, 131072 });
            // 
            // nudTempStep
            // 
            nudTempStep.BorderStyle = BorderStyle.None;
            nudTempStep.DecimalPlaces = 2;
            nudTempStep.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudTempStep.Location = new Point(389, 94);
            nudTempStep.Maximum = new decimal(new int[] { 100, 0, 0, 131072 });
            nudTempStep.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudTempStep.Name = "nudTempStep";
            nudTempStep.Size = new Size(58, 19);
            nudTempStep.TabIndex = 22;
            toolTip1.SetToolTip(nudTempStep, "Step size between temperature values");
            nudTempStep.Value = new decimal(new int[] { 10, 0, 0, 131072 });
            // 
            // btnRunTest
            // 
            btnRunTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRunTest.Location = new Point(718, 46);
            btnRunTest.Name = "btnRunTest";
            btnRunTest.Size = new Size(106, 28);
            btnRunTest.TabIndex = 23;
            btnRunTest.Text = "▶  Run Test";
            toolTip1.SetToolTip(btnRunTest, "Start automated sweep");
            btnRunTest.UseVisualStyleBackColor = true;
            // 
            // btnStopTest
            // 
            btnStopTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStopTest.Enabled = false;
            btnStopTest.Location = new Point(830, 46);
            btnStopTest.Name = "btnStopTest";
            btnStopTest.Size = new Size(106, 28);
            btnStopTest.TabIndex = 24;
            btnStopTest.Text = "■  Stop Test";
            toolTip1.SetToolTip(btnStopTest, "Cancel the running auto-test");
            btnStopTest.UseVisualStyleBackColor = true;
            // 
            // btnSaveReport
            // 
            btnSaveReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveReport.Location = new Point(830, 80);
            btnSaveReport.Name = "btnSaveReport";
            btnSaveReport.Size = new Size(106, 28);
            btnSaveReport.TabIndex = 25;
            btnSaveReport.Text = "Save Report…";
            toolTip1.SetToolTip(btnSaveReport, "Save run log as CSV");
            btnSaveReport.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(964, 24);
            menuStrip1.TabIndex = 0;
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
            statusStrip1.Location = new Point(0, 697);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(964, 22);
            statusStrip1.TabIndex = 1;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(949, 17);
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
            lblSystemPrompt.Location = new Point(6, 32);
            lblSystemPrompt.Name = "lblSystemPrompt";
            lblSystemPrompt.Size = new Size(91, 15);
            lblSystemPrompt.TabIndex = 1;
            lblSystemPrompt.Text = "System Prompt:";
            // 
            // rtbChat
            // 
            rtbChat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbChat.BorderStyle = BorderStyle.None;
            rtbChat.Location = new Point(4, 80);
            rtbChat.Name = "rtbChat";
            rtbChat.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbChat.Size = new Size(263, 243);
            rtbChat.TabIndex = 3;
            rtbChat.Text = "";
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Location = new Point(4, 331);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Type a message…";
            txtMessage.Size = new Size(178, 52);
            txtMessage.TabIndex = 4;
            // 
            // lblScale
            // 
            lblScale.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblScale.AutoSize = true;
            lblScale.Location = new Point(275, 308);
            lblScale.Name = "lblScale";
            lblScale.Size = new Size(68, 15);
            lblScale.TabIndex = 9;
            lblScale.Text = "Scale: 100%";
            // 
            // lblQuality
            // 
            lblQuality.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblQuality.AutoSize = true;
            lblQuality.Location = new Point(275, 332);
            lblQuality.Name = "lblQuality";
            lblQuality.Size = new Size(63, 15);
            lblQuality.TabIndex = 11;
            lblQuality.Text = "Quality: 95";
            // 
            // btnImage
            // 
            btnImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImage.Location = new Point(757, 355);
            btnImage.Name = "btnImage";
            btnImage.Size = new Size(75, 23);
            btnImage.TabIndex = 14;
            btnImage.Text = "Image…";
            btnImage.UseVisualStyleBackColor = true;
            // 
            // grpTest
            // 
            grpTest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpTest.Controls.Add(lblTestPrompt);
            grpTest.Controls.Add(txtTestPrompt);
            grpTest.Controls.Add(chkSweepScale);
            grpTest.Controls.Add(lblScaleFrom);
            grpTest.Controls.Add(nudScaleStart);
            grpTest.Controls.Add(lblScaleTo);
            grpTest.Controls.Add(nudScaleEnd);
            grpTest.Controls.Add(lblScaleStep);
            grpTest.Controls.Add(nudScaleStep);
            grpTest.Controls.Add(chkSweepQuality);
            grpTest.Controls.Add(lblQualityFrom);
            grpTest.Controls.Add(nudQualityStart);
            grpTest.Controls.Add(lblQualityTo);
            grpTest.Controls.Add(nudQualityEnd);
            grpTest.Controls.Add(lblQualityStep);
            grpTest.Controls.Add(nudQualityStep);
            grpTest.Controls.Add(chkSweepTemp);
            grpTest.Controls.Add(lblTempFrom);
            grpTest.Controls.Add(nudTempStart);
            grpTest.Controls.Add(lblTempTo);
            grpTest.Controls.Add(nudTempEnd);
            grpTest.Controls.Add(lblTempStep);
            grpTest.Controls.Add(nudTempStep);
            grpTest.Controls.Add(btnRunTest);
            grpTest.Controls.Add(btnStopTest);
            grpTest.Controls.Add(btnSaveReport);
            grpTest.Location = new Point(0, 385);
            grpTest.Name = "grpTest";
            grpTest.Size = new Size(953, 122);
            grpTest.TabIndex = 16;
            grpTest.TabStop = false;
            grpTest.Text = "Auto-Test Settings";
            // 
            // lblTestPrompt
            // 
            lblTestPrompt.AutoSize = true;
            lblTestPrompt.Location = new Point(6, 22);
            lblTestPrompt.Name = "lblTestPrompt";
            lblTestPrompt.Size = new Size(74, 15);
            lblTestPrompt.TabIndex = 0;
            lblTestPrompt.Text = "Test Prompt:";
            // 
            // lblScaleFrom
            // 
            lblScaleFrom.AutoSize = true;
            lblScaleFrom.Location = new Point(139, 51);
            lblScaleFrom.Name = "lblScaleFrom";
            lblScaleFrom.Size = new Size(35, 15);
            lblScaleFrom.TabIndex = 3;
            lblScaleFrom.Text = "From";
            // 
            // lblScaleTo
            // 
            lblScaleTo.AutoSize = true;
            lblScaleTo.Location = new Point(249, 51);
            lblScaleTo.Name = "lblScaleTo";
            lblScaleTo.Size = new Size(18, 15);
            lblScaleTo.TabIndex = 5;
            lblScaleTo.Text = "to";
            // 
            // lblScaleStep
            // 
            lblScaleStep.AutoSize = true;
            lblScaleStep.Location = new Point(348, 51);
            lblScaleStep.Name = "lblScaleStep";
            lblScaleStep.Size = new Size(30, 15);
            lblScaleStep.TabIndex = 7;
            lblScaleStep.Text = "Step";
            // 
            // lblQualityFrom
            // 
            lblQualityFrom.AutoSize = true;
            lblQualityFrom.Location = new Point(139, 73);
            lblQualityFrom.Name = "lblQualityFrom";
            lblQualityFrom.Size = new Size(35, 15);
            lblQualityFrom.TabIndex = 10;
            lblQualityFrom.Text = "From";
            // 
            // lblQualityTo
            // 
            lblQualityTo.AutoSize = true;
            lblQualityTo.Location = new Point(248, 73);
            lblQualityTo.Name = "lblQualityTo";
            lblQualityTo.Size = new Size(18, 15);
            lblQualityTo.TabIndex = 12;
            lblQualityTo.Text = "to";
            // 
            // lblQualityStep
            // 
            lblQualityStep.AutoSize = true;
            lblQualityStep.Location = new Point(348, 73);
            lblQualityStep.Name = "lblQualityStep";
            lblQualityStep.Size = new Size(30, 15);
            lblQualityStep.TabIndex = 14;
            lblQualityStep.Text = "Step";
            // 
            // lblTempFrom
            // 
            lblTempFrom.AutoSize = true;
            lblTempFrom.Location = new Point(139, 95);
            lblTempFrom.Name = "lblTempFrom";
            lblTempFrom.Size = new Size(35, 15);
            lblTempFrom.TabIndex = 17;
            lblTempFrom.Text = "From";
            // 
            // lblTempTo
            // 
            lblTempTo.AutoSize = true;
            lblTempTo.Location = new Point(248, 95);
            lblTempTo.Name = "lblTempTo";
            lblTempTo.Size = new Size(18, 15);
            lblTempTo.TabIndex = 19;
            lblTempTo.Text = "to";
            // 
            // lblTempStep
            // 
            lblTempStep.AutoSize = true;
            lblTempStep.Location = new Point(348, 95);
            lblTempStep.Name = "lblTempStep";
            lblTempStep.Size = new Size(30, 15);
            lblTempStep.TabIndex = 21;
            lblTempStep.Text = "Step";
            // 
            // lvRunLog
            // 
            lvRunLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvRunLog.BorderStyle = BorderStyle.None;
            lvRunLog.Columns.AddRange(new ColumnHeader[] { colTime, colFile, colTokens, colTps, colTtft, colSize, colScale, colQuality, colTemp, colStopped });
            lvRunLog.FullRowSelect = true;
            lvRunLog.GridLines = true;
            lvRunLog.Location = new Point(0, 514);
            lvRunLog.Name = "lvRunLog";
            lvRunLog.Size = new Size(960, 183);
            lvRunLog.TabIndex = 17;
            lvRunLog.UseCompatibleStateImageBehavior = false;
            lvRunLog.View = View.Details;
            // 
            // colTime
            // 
            colTime.Text = "Time";
            colTime.Width = 68;
            // 
            // colFile
            // 
            colFile.Text = "File";
            colFile.Width = 160;
            // 
            // colTokens
            // 
            colTokens.Text = "Tokens";
            colTokens.Width = 58;
            // 
            // colTps
            // 
            colTps.Text = "Tok/s";
            colTps.Width = 58;
            // 
            // colTtft
            // 
            colTtft.Text = "TTFT (ms)";
            colTtft.Width = 72;
            // 
            // colSize
            // 
            colSize.Text = "Size";
            colSize.Width = 82;
            // 
            // colScale
            // 
            colScale.Text = "Scale %";
            colScale.Width = 55;
            // 
            // colQuality
            // 
            colQuality.Text = "Quality";
            colQuality.Width = 55;
            // 
            // colTemp
            // 
            colTemp.Text = "Temp";
            colTemp.Width = 50;
            // 
            // colStopped
            // 
            colStopped.Text = "Stopped";
            colStopped.Width = 55;
            // 
            // nudScalePasses
            // 
            nudScalePasses.Location = new Point(0, 0);
            nudScalePasses.Name = "nudScalePasses";
            nudScalePasses.Size = new Size(120, 23);
            nudScalePasses.TabIndex = 0;
            // 
            // nudQualityPasses
            // 
            nudQualityPasses.Location = new Point(0, 0);
            nudQualityPasses.Name = "nudQualityPasses";
            nudQualityPasses.Size = new Size(120, 23);
            nudQualityPasses.TabIndex = 0;
            // 
            // FrmVlmBenchmark
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 719);
            Controls.Add(menuStrip1);
            Controls.Add(lblSystemPrompt);
            Controls.Add(txtSystemPrompt);
            Controls.Add(rtbChat);
            Controls.Add(txtMessage);
            Controls.Add(btnStop);
            Controls.Add(btnSend);
            Controls.Add(pbOriginal);
            Controls.Add(pbPreview);
            Controls.Add(lblScale);
            Controls.Add(trkScale);
            Controls.Add(lblQuality);
            Controls.Add(trkQuality);
            Controls.Add(txtImagePath);
            Controls.Add(btnImage);
            Controls.Add(btnResetImage);
            Controls.Add(grpTest);
            Controls.Add(lvRunLog);
            Controls.Add(statusStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(980, 726);
            Name = "FrmVlmBenchmark";
            Text = "VLM Image Fidelity Benchmark";
            Load += FrmApiTests_Load;
            ((System.ComponentModel.ISupportInitialize)pbOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkScale).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkQuality).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleEnd).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScaleStep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityEnd).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityStep).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTempStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTempEnd).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTempStep).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            grpTest.ResumeLayout(false);
            grpTest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudScalePasses).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQualityPasses).EndInit();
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
        private ToolStripMenuItem resetDefaultsToolStripMenuItem;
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
        private GroupBox grpTest;
        private Label lblTestPrompt;
        private TextBox txtTestPrompt;
        private CheckBox chkSweepScale;
        private Label lblScaleFrom;
        private NumericUpDown nudScaleStart;
        private Label lblScaleTo;
        private NumericUpDown nudScaleEnd;
        private Label lblScaleStep;
        private NumericUpDown nudScaleStep;
        private CheckBox chkSweepQuality;
        private Label lblQualityFrom;
        private NumericUpDown nudQualityStart;
        private Label lblQualityTo;
        private NumericUpDown nudQualityEnd;
        private Label lblQualityStep;
        private NumericUpDown nudQualityStep;
        private CheckBox chkSweepTemp;
        private Label lblTempFrom;
        private NumericUpDown nudTempStart;
        private Label lblTempTo;
        private NumericUpDown nudTempEnd;
        private Label lblTempStep;
        private NumericUpDown nudTempStep;
        private Button btnRunTest;
        private Button btnStopTest;
        private Button btnSaveReport;
        private ListView lvRunLog;
        private ColumnHeader colTime;
        private ColumnHeader colFile;
        private ColumnHeader colTokens;
        private ColumnHeader colTps;
        private ColumnHeader colTtft;
        private ColumnHeader colSize;
        private ColumnHeader colScale;
        private ColumnHeader colQuality;
        private ColumnHeader colTemp;
        private ColumnHeader colStopped;
        private NumericUpDown nudScalePasses;
        private NumericUpDown nudQualityPasses;
        private ToolTip toolTip1;
    }
}