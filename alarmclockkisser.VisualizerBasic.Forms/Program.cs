using System.IO;
using alarmclockkisser.VisualizerBasic.Cuda;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting; // Diese using-Direktive hinzufügen
using Microsoft.Extensions.Configuration.Json;
using alarmclockkisser.AsynCUDA; // Hinzugefügt für AddJsonFile

namespace alarmclockkisser.VisualizerBasic.Forms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Build configuration
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            IConfiguration configuration = builder.Build();

			// Read setting values
            bool logToFile = configuration.GetValue<bool>("LogToFile");
            int maxLogLines = configuration.GetValue<int>("MaxLogLines", 0);
			int defaultCudaDeviceIndex = configuration.GetValue<int>("DefaultCudaDeviceIndex");
            string? defaultCudaDeviceName = configuration.GetValue<string>("DefaultCudaDeviceName");
            string kernelsPath = configuration.GetValue<string>("KernelsPath", "/Kernels");
            bool initialCompileAll = configuration.GetValue<bool>("InitialCompileAll");
            bool logInitialCompile = configuration.GetValue<bool>("LogInitialCompile");

			// Get kernels path for service
			string ensuredKernelsPath = GetKernelsPathOrTemp(kernelsPath) ?? Path.GetTempPath();


			// Add services for ctor of window
			CudaWrapper cudaWrapper = new(ensuredKernelsPath, defaultCudaDeviceIndex, defaultCudaDeviceName, logToFile, maxLogLines, initialCompileAll, logInitialCompile);
			WindowMethods._cudaWrapper = cudaWrapper;


			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			ApplicationConfiguration.Initialize();

			WindowMain windowMain = new(cudaWrapper);

			Application.Run(windowMain);
        }



        public static string? GetKernelsPathOrTemp(string? subDir = null)
        {
            subDir ??= "Kernels";

            // Interpret "./Kernels" as "suche irgendwo (unter einem erkannten base/dir) nach einem Pfad,
            // dessen Ende 'Kernels' ist" — d.h. führendes "./" bedeutet "match im Baum", nicht wörtlich.
            bool relativeMarker = subDir.StartsWith("./") || subDir.StartsWith(".\\");
            // Normalisiere Trenner
            string normalizedSub = subDir.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar).Trim();
            if (relativeMarker)
            {
                // Entferne das führende "./" für die eigentliche Vergleichs-/Suchphrase
                normalizedSub = normalizedSub.Length > 2 ? normalizedSub.Substring(2) : string.Empty;
            }
            normalizedSub = normalizedSub.Trim(Path.DirectorySeparatorChar).ToLowerInvariant();

            if (string.IsNullOrEmpty(normalizedSub))
			{
				normalizedSub = "kernels";
			}

			// Mögliche Startpunkte: AppBase und aktuelles Arbeitsverzeichnis
			string[] startRoots = new[]
            {
                AppContext.BaseDirectory ?? string.Empty,
                AppDomain.CurrentDomain.BaseDirectory ?? string.Empty,
                Directory.GetCurrentDirectory()
            }.Where(s => !string.IsNullOrEmpty(s)).Distinct().ToArray();

            string foundDir = string.Empty;
            const int maxLevelsUp = 10;

            foreach (var root in startRoots)
            {
                string current = root;
                for (int level = 0; level < maxLevelsUp && !string.IsNullOrEmpty(current); level++)
                {
                    // 1) Direkter Kandidat: <current>\<normalizedSub>
                    try
                    {
                        string directCandidate = Path.Combine(current, normalizedSub);
                        if (Directory.Exists(directCandidate))
                        {
                            foundDir = Path.GetFullPath(directCandidate);
                            CudaService.Log($"GetKernelsPath: Found Kernels directory (direct): {foundDir}");
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        CudaService.Log($"GetKernelsPath: Exception while checking direct candidate in {current}: {ex.Message}");
                    }

                    // 2) Wenn marker ("./..."), suche rekursiv nach einem Pfad, dessen Ende normalizedSub entspricht.
                    if (relativeMarker)
                    {
                        try
                        {
                            foreach (var dir in Directory.EnumerateDirectories(current, "*", SearchOption.AllDirectories))
                            {
                                string normalizedCandidate = dir.Replace('\\', Path.DirectorySeparatorChar).ToLowerInvariant().TrimEnd(Path.DirectorySeparatorChar);
                                if (normalizedCandidate.EndsWith(Path.DirectorySeparatorChar + normalizedSub) || normalizedCandidate.EndsWith(normalizedSub))
                                {
                                    foundDir = dir;
                                    CudaService.Log($"GetKernelsPath: Found Kernels directory (recursive): {foundDir}");
                                    break;
                                }
                            }
                        }
                        catch (UnauthorizedAccessException ua)
                        {
                            CudaService.Log($"GetKernelsPath: UnauthorizedAccess while searching {current}: {ua.Message}");
                        }
                        catch (IOException io)
                        {
                            CudaService.Log($"GetKernelsPath: IO error while searching {current}: {io.Message}");
                        }
                        catch (Exception ex)
                        {
                            CudaService.Log($"GetKernelsPath: Exception while searching in directory {current}: {ex.Message}");
                        }

                        if (!string.IsNullOrEmpty(foundDir))
						{
							break;
						}
					}

                    // Gehe eine Ebene nach oben
                    var parent = Directory.GetParent(current);
                    if (parent == null || string.IsNullOrEmpty(parent.FullName) || parent.FullName == current)
					{
						break;
					}

					current = parent.FullName;
                }

                if (!string.IsNullOrEmpty(foundDir))
				{
					break;
				}
			}

            // Wenn gefunden: CU / PTX sicherstellen
            if (!string.IsNullOrEmpty(foundDir) && Directory.Exists(foundDir))
            {
                try
                {
                    Directory.CreateDirectory(Path.Combine(foundDir, "CU"));
                    Directory.CreateDirectory(Path.Combine(foundDir, "PTX"));
                }
                catch (Exception ex)
                {
                    CudaService.Log($"GetKernelsPath: Failed to ensure CU/PTX in {foundDir}: {ex.Message}");
                    return null;
                }

                return foundDir;
            }

            // Nicht gefunden -> temp-Verzeichnis anlegen
            try
            {
                string tempBase = Path.Combine(Path.GetTempPath(), normalizedSub);
                Directory.CreateDirectory(tempBase);
                Directory.CreateDirectory(Path.Combine(tempBase, "CU"));
                Directory.CreateDirectory(Path.Combine(tempBase, "PTX"));
                CudaService.Log($"GetKernelsPath: Created temp Kernels directory: {tempBase}");
                return tempBase;
            }
            catch (Exception ex)
            {
                CudaService.Log($"GetKernelsPath: Failed to create temp Kernels directory: {ex.Message}");
                return null;
            }
        }
	}
}