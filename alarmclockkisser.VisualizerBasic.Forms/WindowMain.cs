using alarmclockkisser.SerializableMediaTypes;
using alarmclockkisser.VisualizerBasic.Cuda;
using System.ComponentModel;

namespace alarmclockkisser.VisualizerBasic.Forms
{
    public partial class WindowMain : Form
    {
        private readonly CudaWrapper cuda;

        public static AudioObj? Track { get; set; } = null;
        public static BindingList<System.Drawing.Image> Images { get; set; } = [];



		public WindowMain(CudaWrapper cudaWrapper)
        {
            this.cuda = cudaWrapper;
			this.InitializeComponent();

            WindowMethods._windowMain = this;

			this.InitializeUi();
		}



		public void NotifyTrackChanged()
		{
			WindowMethods.RegisterElementsToShowTrackInfo(this.label_audioLoaded, this.button_playback, this.textBox_currentTime);
		}

		private void InitializeUi()
        {
            WindowMethods.FillDevicesComboBox(this.comboBox_cudaDevices);
            WindowMethods.BindLogToListBox(this.listBox_log, true);
            WindowMethods.RegisterButtonToCopyLogToClipboard(this.button_copyLog, true);

			WindowMethods.FillKernelVersionsComboBox(this.comboBox_magnitudeVersion, "magnitude", false);
            WindowMethods.FillKernelVersionsComboBox(this.comboBox_visualizerVersion, "visualizer", true);
            WindowMethods.RegisterCheckBoxToBuildCustomKernelArgumentInputs(this.checkBox_customVisualizerArguments, this.panel_customVisualizerArguments, this.comboBox_visualizerVersion, "visualizer", ["width", "height", "numbins", "timesincestart"], false);

            WindowMethods.RegisterButtonImportAudio(this.button_loadAudio);
            WindowMethods.RegisterButtonToOpenOutputExplorer(this.button_browseOutput);

            WindowMethods.RegisterElementsToShowTrackInfo(this.label_audioLoaded, this.button_playback, this.textBox_currentTime);
            WindowMethods.RegisterButtonAsPlaybackToggle(this.button_playback);
            WindowMethods.RegisterVScrollBarAsVolumeSlider(this.vScrollBar_volume, this.label_volume);

            WindowMethods.RegisterButtonEtcToExecuteVisualizer(this.button_process, this.comboBox_resolution, this.numericUpDown_fps, this.comboBox_format, this.comboBox_magnitudeVersion, this.comboBox_visualizerVersion, this.numericUpDown_chunkSize, this.numericUpDown_overlap, this.progressBar_exec);

            WindowMethods.RegisterNumericToShowImages(this.numericUpDown_frames, this.pictureBox_preview);

            WindowMethods.RegisterNumericToPowerOfTwo(this.numericUpDown_chunkSize, 64, 262144);

		}




	}
}
