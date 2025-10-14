using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using alarmclockkisser.AsynCUDA;

namespace alarmclockkisser.VisualizerBasic.Cuda
{
	public class CudaWrapper
	{
		public CudaService Service { get; private set; }

		public CudaRegister? Register => this.Service.Register;
		public CudaFourier? Fourier => this.Service.Fourier;
		public CudaCompiler? Compiler => this.Service.Compiler;
		public CudaExecutioner? Executioner => this.Service.Executioner;

		public string CurrentLogMessage => CudaService.CurrentLogMessage;
		public BindingList<string> LogMessages => CudaService.LogEntries;


		public CudaWrapper(string kernelsPath, int deviceIndex = -1, string? deviceName = null, bool logToFile = false, int maxLogLines = 0, bool initialCompileAll = false, bool logInitialCompile = false)
		{
			this.Service = new CudaService(kernelsPath, deviceIndex, deviceName ?? "", logToFile, initialCompileAll, logInitialCompile);
			if (maxLogLines > 0)
			{
				CudaService.MaxLogEntries = maxLogLines;
			}
		}

		




	}
}
