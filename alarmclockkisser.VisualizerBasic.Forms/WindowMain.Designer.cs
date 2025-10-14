namespace alarmclockkisser.VisualizerBasic.Forms
{
    partial class WindowMain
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
			this.comboBox_cudaDevices = new ComboBox();
			this.listBox_log = new ListBox();
			this.progressBar_exec = new ProgressBar();
			this.pictureBox_preview = new PictureBox();
			this.groupBox_audio = new GroupBox();
			this.label_info_overlap = new Label();
			this.label_info_chunkSize = new Label();
			this.numericUpDown_chunkSize = new NumericUpDown();
			this.numericUpDown_overlap = new NumericUpDown();
			this.label_info_browseOutput = new Label();
			this.button_browseOutput = new Button();
			this.textBox_currentTime = new TextBox();
			this.button_playback = new Button();
			this.button_loadAudio = new Button();
			this.label_audioLoaded = new Label();
			this.comboBox_magnitudeVersion = new ComboBox();
			this.comboBox_visualizerVersion = new ComboBox();
			this.label_info_magnitudeVersion = new Label();
			this.label_info_visualizerVersion = new Label();
			this.button_process = new Button();
			this.numericUpDown_fps = new NumericUpDown();
			this.label_info_fps = new Label();
			this.comboBox_resolution = new ComboBox();
			this.label_info_resolution = new Label();
			this.comboBox_format = new ComboBox();
			this.panel_customVisualizerArguments = new Panel();
			this.checkBox_customVisualizerArguments = new CheckBox();
			this.label_info_format = new Label();
			this.vScrollBar_volume = new VScrollBar();
			this.label_volume = new Label();
			this.button_copyLog = new Button();
			this.numericUpDown_frames = new NumericUpDown();
			this.label_info_frames = new Label();
			this.label_cacheInfo = new Label();
			((System.ComponentModel.ISupportInitialize) this.pictureBox_preview).BeginInit();
			this.groupBox_audio.SuspendLayout();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_chunkSize).BeginInit();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_overlap).BeginInit();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_fps).BeginInit();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_frames).BeginInit();
			this.SuspendLayout();
			// 
			// comboBox_cudaDevices
			// 
			this.comboBox_cudaDevices.FormattingEnabled = true;
			this.comboBox_cudaDevices.Location = new Point(698, 567);
			this.comboBox_cudaDevices.Name = "comboBox_cudaDevices";
			this.comboBox_cudaDevices.Size = new Size(274, 23);
			this.comboBox_cudaDevices.TabIndex = 0;
			this.comboBox_cudaDevices.Text = "Select a CUDA Device to initialize ...";
			// 
			// listBox_log
			// 
			this.listBox_log.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point,  0);
			this.listBox_log.FormattingEnabled = true;
			this.listBox_log.ItemHeight = 13;
			this.listBox_log.Location = new Point(12, 567);
			this.listBox_log.Name = "listBox_log";
			this.listBox_log.Size = new Size(680, 173);
			this.listBox_log.TabIndex = 1;
			// 
			// progressBar_exec
			// 
			this.progressBar_exec.Location = new Point(698, 717);
			this.progressBar_exec.Name = "progressBar_exec";
			this.progressBar_exec.Size = new Size(274, 23);
			this.progressBar_exec.TabIndex = 2;
			// 
			// pictureBox_preview
			// 
			this.pictureBox_preview.BackColor = Color.White;
			this.pictureBox_preview.Location = new Point(492, 12);
			this.pictureBox_preview.Name = "pictureBox_preview";
			this.pictureBox_preview.Size = new Size(480, 360);
			this.pictureBox_preview.TabIndex = 3;
			this.pictureBox_preview.TabStop = false;
			// 
			// groupBox_audio
			// 
			this.groupBox_audio.Controls.Add(this.label_info_overlap);
			this.groupBox_audio.Controls.Add(this.label_info_chunkSize);
			this.groupBox_audio.Controls.Add(this.numericUpDown_chunkSize);
			this.groupBox_audio.Controls.Add(this.numericUpDown_overlap);
			this.groupBox_audio.Controls.Add(this.label_info_browseOutput);
			this.groupBox_audio.Controls.Add(this.button_browseOutput);
			this.groupBox_audio.Controls.Add(this.textBox_currentTime);
			this.groupBox_audio.Controls.Add(this.button_playback);
			this.groupBox_audio.Controls.Add(this.button_loadAudio);
			this.groupBox_audio.Location = new Point(698, 432);
			this.groupBox_audio.Name = "groupBox_audio";
			this.groupBox_audio.Size = new Size(257, 129);
			this.groupBox_audio.TabIndex = 4;
			this.groupBox_audio.TabStop = false;
			this.groupBox_audio.Text = "Audio";
			// 
			// label_info_overlap
			// 
			this.label_info_overlap.AutoSize = true;
			this.label_info_overlap.Location = new Point(121, 18);
			this.label_info_overlap.Name = "label_info_overlap";
			this.label_info_overlap.Size = new Size(48, 15);
			this.label_info_overlap.TabIndex = 24;
			this.label_info_overlap.Text = "Overlap";
			// 
			// label_info_chunkSize
			// 
			this.label_info_chunkSize.AutoSize = true;
			this.label_info_chunkSize.Location = new Point(35, 18);
			this.label_info_chunkSize.Name = "label_info_chunkSize";
			this.label_info_chunkSize.Size = new Size(64, 15);
			this.label_info_chunkSize.TabIndex = 23;
			this.label_info_chunkSize.Text = "Chunk size";
			// 
			// numericUpDown_chunkSize
			// 
			this.numericUpDown_chunkSize.Location = new Point(35, 36);
			this.numericUpDown_chunkSize.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
			this.numericUpDown_chunkSize.Minimum = new decimal(new int[] { 64, 0, 0, 0 });
			this.numericUpDown_chunkSize.Name = "numericUpDown_chunkSize";
			this.numericUpDown_chunkSize.Size = new Size(80, 23);
			this.numericUpDown_chunkSize.TabIndex = 21;
			this.numericUpDown_chunkSize.Value = new decimal(new int[] { 8192, 0, 0, 0 });
			// 
			// numericUpDown_overlap
			// 
			this.numericUpDown_overlap.DecimalPlaces = 2;
			this.numericUpDown_overlap.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
			this.numericUpDown_overlap.Location = new Point(121, 36);
			this.numericUpDown_overlap.Maximum = new decimal(new int[] { 9, 0, 0, 65536 });
			this.numericUpDown_overlap.Name = "numericUpDown_overlap";
			this.numericUpDown_overlap.Size = new Size(60, 23);
			this.numericUpDown_overlap.TabIndex = 22;
			this.numericUpDown_overlap.Value = new decimal(new int[] { 5, 0, 0, 65536 });
			// 
			// label_info_browseOutput
			// 
			this.label_info_browseOutput.AutoSize = true;
			this.label_info_browseOutput.Location = new Point(197, 18);
			this.label_info_browseOutput.Name = "label_info_browseOutput";
			this.label_info_browseOutput.Size = new Size(45, 15);
			this.label_info_browseOutput.TabIndex = 9;
			this.label_info_browseOutput.Text = "Output";
			// 
			// button_browseOutput
			// 
			this.button_browseOutput.Location = new Point(196, 36);
			this.button_browseOutput.Name = "button_browseOutput";
			this.button_browseOutput.Size = new Size(55, 23);
			this.button_browseOutput.TabIndex = 8;
			this.button_browseOutput.Text = "[...]";
			this.button_browseOutput.UseVisualStyleBackColor = true;
			// 
			// textBox_currentTime
			// 
			this.textBox_currentTime.Location = new Point(35, 100);
			this.textBox_currentTime.Name = "textBox_currentTime";
			this.textBox_currentTime.PlaceholderText = "0:00:00.000";
			this.textBox_currentTime.Size = new Size(80, 23);
			this.textBox_currentTime.TabIndex = 7;
			// 
			// button_playback
			// 
			this.button_playback.Location = new Point(6, 100);
			this.button_playback.Name = "button_playback";
			this.button_playback.Size = new Size(23, 23);
			this.button_playback.TabIndex = 6;
			this.button_playback.Tag = "■";
			this.button_playback.Text = "▶";
			this.button_playback.UseVisualStyleBackColor = true;
			// 
			// button_loadAudio
			// 
			this.button_loadAudio.Location = new Point(196, 99);
			this.button_loadAudio.Name = "button_loadAudio";
			this.button_loadAudio.Size = new Size(55, 23);
			this.button_loadAudio.TabIndex = 5;
			this.button_loadAudio.Text = "Load";
			this.button_loadAudio.UseVisualStyleBackColor = true;
			// 
			// label_audioLoaded
			// 
			this.label_audioLoaded.AutoSize = true;
			this.label_audioLoaded.Location = new Point(698, 414);
			this.label_audioLoaded.Name = "label_audioLoaded";
			this.label_audioLoaded.Size = new Size(98, 15);
			this.label_audioLoaded.TabIndex = 5;
			this.label_audioLoaded.Text = "No audio loaded.";
			// 
			// comboBox_magnitudeVersion
			// 
			this.comboBox_magnitudeVersion.FormattingEnabled = true;
			this.comboBox_magnitudeVersion.Location = new Point(698, 688);
			this.comboBox_magnitudeVersion.Name = "comboBox_magnitudeVersion";
			this.comboBox_magnitudeVersion.Size = new Size(70, 23);
			this.comboBox_magnitudeVersion.TabIndex = 6;
			this.comboBox_magnitudeVersion.Text = "00";
			// 
			// comboBox_visualizerVersion
			// 
			this.comboBox_visualizerVersion.FormattingEnabled = true;
			this.comboBox_visualizerVersion.Location = new Point(774, 688);
			this.comboBox_visualizerVersion.Name = "comboBox_visualizerVersion";
			this.comboBox_visualizerVersion.Size = new Size(70, 23);
			this.comboBox_visualizerVersion.TabIndex = 7;
			this.comboBox_visualizerVersion.Text = "00";
			// 
			// label_info_magnitudeVersion
			// 
			this.label_info_magnitudeVersion.AutoSize = true;
			this.label_info_magnitudeVersion.Location = new Point(698, 655);
			this.label_info_magnitudeVersion.Name = "label_info_magnitudeVersion";
			this.label_info_magnitudeVersion.Size = new Size(65, 30);
			this.label_info_magnitudeVersion.TabIndex = 8;
			this.label_info_magnitudeVersion.Text = "Magnitude\r\nVersion";
			// 
			// label_info_visualizerVersion
			// 
			this.label_info_visualizerVersion.AutoSize = true;
			this.label_info_visualizerVersion.Location = new Point(774, 655);
			this.label_info_visualizerVersion.Name = "label_info_visualizerVersion";
			this.label_info_visualizerVersion.Size = new Size(56, 30);
			this.label_info_visualizerVersion.TabIndex = 9;
			this.label_info_visualizerVersion.Text = "Visualizer\r\nVersion";
			// 
			// button_process
			// 
			this.button_process.Location = new Point(912, 688);
			this.button_process.Name = "button_process";
			this.button_process.Size = new Size(60, 23);
			this.button_process.TabIndex = 10;
			this.button_process.Text = "Process";
			this.button_process.UseVisualStyleBackColor = true;
			// 
			// numericUpDown_fps
			// 
			this.numericUpDown_fps.DecimalPlaces = 1;
			this.numericUpDown_fps.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
			this.numericUpDown_fps.Location = new Point(850, 688);
			this.numericUpDown_fps.Maximum = new decimal(new int[] { 144, 0, 0, 0 });
			this.numericUpDown_fps.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
			this.numericUpDown_fps.Name = "numericUpDown_fps";
			this.numericUpDown_fps.Size = new Size(56, 23);
			this.numericUpDown_fps.TabIndex = 11;
			this.numericUpDown_fps.Value = new decimal(new int[] { 125, 0, 0, 65536 });
			// 
			// label_info_fps
			// 
			this.label_info_fps.AutoSize = true;
			this.label_info_fps.Location = new Point(850, 670);
			this.label_info_fps.Name = "label_info_fps";
			this.label_info_fps.Size = new Size(26, 15);
			this.label_info_fps.TabIndex = 12;
			this.label_info_fps.Text = "FPS";
			// 
			// comboBox_resolution
			// 
			this.comboBox_resolution.FormattingEnabled = true;
			this.comboBox_resolution.Items.AddRange(new object[] { "3840 x 2160", "2560 x 1440", "1920 x 1080", "1280 x  720", " 854  x  480", " 640  x  360", " 256  x  144", " 128  x   72" });
			this.comboBox_resolution.Location = new Point(698, 629);
			this.comboBox_resolution.Name = "comboBox_resolution";
			this.comboBox_resolution.Size = new Size(146, 23);
			this.comboBox_resolution.TabIndex = 13;
			this.comboBox_resolution.Text = "720 x 480";
			// 
			// label_info_resolution
			// 
			this.label_info_resolution.AutoSize = true;
			this.label_info_resolution.Location = new Point(698, 611);
			this.label_info_resolution.Name = "label_info_resolution";
			this.label_info_resolution.Size = new Size(63, 15);
			this.label_info_resolution.TabIndex = 14;
			this.label_info_resolution.Text = "Resolution";
			// 
			// comboBox_format
			// 
			this.comboBox_format.FormattingEnabled = true;
			this.comboBox_format.Items.AddRange(new object[] { ".mp4", ".avi", ".gif", "Img[]" });
			this.comboBox_format.Location = new Point(850, 629);
			this.comboBox_format.Name = "comboBox_format";
			this.comboBox_format.Size = new Size(56, 23);
			this.comboBox_format.TabIndex = 15;
			this.comboBox_format.Text = "Img[]";
			// 
			// panel_customVisualizerArguments
			// 
			this.panel_customVisualizerArguments.BackColor = SystemColors.ControlLight;
			this.panel_customVisualizerArguments.Location = new Point(492, 414);
			this.panel_customVisualizerArguments.Name = "panel_customVisualizerArguments";
			this.panel_customVisualizerArguments.Size = new Size(200, 122);
			this.panel_customVisualizerArguments.TabIndex = 16;
			// 
			// checkBox_customVisualizerArguments
			// 
			this.checkBox_customVisualizerArguments.AutoSize = true;
			this.checkBox_customVisualizerArguments.Location = new Point(492, 542);
			this.checkBox_customVisualizerArguments.Name = "checkBox_customVisualizerArguments";
			this.checkBox_customVisualizerArguments.Size = new Size(182, 19);
			this.checkBox_customVisualizerArguments.TabIndex = 17;
			this.checkBox_customVisualizerArguments.Text = "Custom Visualizer Arguments";
			this.checkBox_customVisualizerArguments.UseVisualStyleBackColor = true;
			// 
			// label_info_format
			// 
			this.label_info_format.AutoSize = true;
			this.label_info_format.Location = new Point(850, 611);
			this.label_info_format.Name = "label_info_format";
			this.label_info_format.Size = new Size(45, 15);
			this.label_info_format.TabIndex = 18;
			this.label_info_format.Text = "Format";
			// 
			// vScrollBar_volume
			// 
			this.vScrollBar_volume.Location = new Point(958, 432);
			this.vScrollBar_volume.Name = "vScrollBar_volume";
			this.vScrollBar_volume.Size = new Size(17, 129);
			this.vScrollBar_volume.TabIndex = 19;
			// 
			// label_volume
			// 
			this.label_volume.AutoSize = true;
			this.label_volume.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point,  0);
			this.label_volume.Location = new Point(950, 419);
			this.label_volume.Name = "label_volume";
			this.label_volume.Size = new Size(25, 13);
			this.label_volume.TabIndex = 20;
			this.label_volume.Text = "100";
			// 
			// button_copyLog
			// 
			this.button_copyLog.Location = new Point(12, 538);
			this.button_copyLog.Name = "button_copyLog";
			this.button_copyLog.Size = new Size(75, 23);
			this.button_copyLog.TabIndex = 21;
			this.button_copyLog.Text = "Copy Log";
			this.button_copyLog.UseVisualStyleBackColor = true;
			// 
			// numericUpDown_frames
			// 
			this.numericUpDown_frames.Location = new Point(897, 393);
			this.numericUpDown_frames.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
			this.numericUpDown_frames.Name = "numericUpDown_frames";
			this.numericUpDown_frames.Size = new Size(75, 23);
			this.numericUpDown_frames.TabIndex = 22;
			// 
			// label_info_frames
			// 
			this.label_info_frames.AutoSize = true;
			this.label_info_frames.Location = new Point(897, 375);
			this.label_info_frames.Name = "label_info_frames";
			this.label_info_frames.Size = new Size(71, 15);
			this.label_info_frames.TabIndex = 23;
			this.label_info_frames.Text = "Frame index";
			// 
			// label_cacheInfo
			// 
			this.label_cacheInfo.AutoSize = true;
			this.label_cacheInfo.Location = new Point(492, 375);
			this.label_cacheInfo.Name = "label_cacheInfo";
			this.label_cacheInfo.Size = new Size(88, 15);
			this.label_cacheInfo.TabIndex = 24;
			this.label_cacheInfo.Text = "0 frames | 0 MB";
			// 
			// WindowMain
			// 
			this.AutoScaleDimensions = new SizeF(7F, 15F);
			this.AutoScaleMode = AutoScaleMode.Font;
			this.ClientSize = new Size(984, 761);
			this.Controls.Add(this.label_cacheInfo);
			this.Controls.Add(this.label_info_frames);
			this.Controls.Add(this.numericUpDown_frames);
			this.Controls.Add(this.button_copyLog);
			this.Controls.Add(this.label_volume);
			this.Controls.Add(this.vScrollBar_volume);
			this.Controls.Add(this.label_info_format);
			this.Controls.Add(this.checkBox_customVisualizerArguments);
			this.Controls.Add(this.panel_customVisualizerArguments);
			this.Controls.Add(this.comboBox_format);
			this.Controls.Add(this.label_info_resolution);
			this.Controls.Add(this.comboBox_resolution);
			this.Controls.Add(this.label_info_fps);
			this.Controls.Add(this.numericUpDown_fps);
			this.Controls.Add(this.button_process);
			this.Controls.Add(this.label_info_visualizerVersion);
			this.Controls.Add(this.label_info_magnitudeVersion);
			this.Controls.Add(this.comboBox_visualizerVersion);
			this.Controls.Add(this.comboBox_magnitudeVersion);
			this.Controls.Add(this.label_audioLoaded);
			this.Controls.Add(this.groupBox_audio);
			this.Controls.Add(this.pictureBox_preview);
			this.Controls.Add(this.progressBar_exec);
			this.Controls.Add(this.listBox_log);
			this.Controls.Add(this.comboBox_cudaDevices);
			this.MaximumSize = new Size(1000, 800);
			this.MinimumSize = new Size(1000, 800);
			this.Name = "WindowMain";
			this.Text = "VisualizerBasic (Forms)";
			((System.ComponentModel.ISupportInitialize) this.pictureBox_preview).EndInit();
			this.groupBox_audio.ResumeLayout(false);
			this.groupBox_audio.PerformLayout();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_chunkSize).EndInit();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_overlap).EndInit();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_fps).EndInit();
			((System.ComponentModel.ISupportInitialize) this.numericUpDown_frames).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private ComboBox comboBox_cudaDevices;
		private ListBox listBox_log;
		private ProgressBar progressBar_exec;
		private PictureBox pictureBox_preview;
		private GroupBox groupBox_audio;
		private Button button_playback;
		private Button button_loadAudio;
		private Label label_audioLoaded;
		private TextBox textBox_currentTime;
		private ComboBox comboBox_magnitudeVersion;
		private ComboBox comboBox_visualizerVersion;
		private Label label_info_magnitudeVersion;
		private Label label_info_visualizerVersion;
		private Button button_process;
		private NumericUpDown numericUpDown_fps;
		private Label label_info_fps;
		private ComboBox comboBox_resolution;
		private Label label_info_browseOutput;
		private Button button_browseOutput;
		private Label label_info_resolution;
		private ComboBox comboBox_format;
		private Panel panel_customVisualizerArguments;
		private CheckBox checkBox_customVisualizerArguments;
		private Label label_info_format;
		private VScrollBar vScrollBar_volume;
		private Label label_volume;
		private NumericUpDown numericUpDown_chunkSize;
		private NumericUpDown numericUpDown_overlap;
		private Label label_info_overlap;
		private Label label_info_chunkSize;
		private Button button_copyLog;
		private NumericUpDown numericUpDown_frames;
		private Label label_info_frames;
		private Label label_cacheInfo;
	}
}
