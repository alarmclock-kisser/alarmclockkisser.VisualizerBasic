using alarmclockkisser.AsynCUDA;
using alarmclockkisser.SerializableMediaTypes;
using alarmclockkisser.VisualizerBasic.Core;
using alarmclockkisser.VisualizerBasic.Cuda;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace alarmclockkisser.VisualizerBasic.Forms
{
	internal static  class WindowMethods
	{
		internal static Form? _windowMain { get; set; } = null;
		internal static CudaWrapper _cudaWrapper { get; set; } = null!;

		private static System.Windows.Forms.Timer? _playbackTimer = null;
		private static CancellationToken? _playbackCancellationToken = null;
		private static TextBox? _boundTextBoxTime = null;
		private const int TIMER_INTERVAL_MS = 50;

		private static Dictionary<string, Process?> explorerProcesses = [];


		private static Dictionary<string, Control> namedArgumentInputs { get; set; } = [];
		internal static Dictionary<string, object> _customArgumentValues => namedArgumentInputs.Values.Aggregate(new Dictionary<string, object>(), (dict, ctrl) =>
		{
			if (ctrl is NumericUpDown nud && nud.Tag is KeyValuePair<string, Type> argDef)
			{
				dict[argDef.Key] = Convert.ChangeType(nud.Value, argDef.Value);
			}
			return dict;
		});
		public static Dictionary<string, string> _customArgumentValuesBase64 => namedArgumentInputs.Values.Aggregate(new Dictionary<string, string>(), (dict, ctrl) =>
		{
			if (ctrl is NumericUpDown nud && nud.Tag is KeyValuePair<string, Type> argDef)
			{
				string value = Convert.ChangeType(nud.Value, argDef.Value).ToString() ?? "0";
				dict[argDef.Key] = value;
			}
			return dict;
		});


		
		private static bool TryDetachTagTuple<TA, TB>(Control control, Action<TA, TB> detachAction)
		{
			if (control == null)
			{
				return false;
			}

			if (control.Tag is Tuple<TA, TB> previous)
			{
				try
				{
					detachAction(previous.Item1, previous.Item2);
				}
				catch
				{
					// Ignoriere Fehler beim Abmelden
				}
				control.Tag = null;
				return true;
			}
			return false;
		}



		internal static void FillDevicesComboBox(ComboBox comboBox)
		{
			// Bewahre aktuellen Text als "default text", damit wir ihn nach Dispose wiederherstellen können
			string defaultText = comboBox.Text ?? string.Empty;

			// sichere Device-Einträge (falls null)
			string[] deviceEntries = (_cudaWrapper.Service.DeviceEntries?.ToArray()) ?? [];

			// Safe: Pause rendering of combobox / layout update
			comboBox.BeginUpdate();

			try
			{
				// Entferne vorherigen SelectedIndexChanged-Handler (generisch)
				TryDetachTagTuple<EventHandler, string?>(comboBox, (h, s) => comboBox.SelectedIndexChanged -= h);

				comboBox.Items.Clear();

				// Füge Device-Einträge hinzu
				comboBox.Items.AddRange(deviceEntries);

				// Optional: Dispose-Eintrag ans Ende anhängen
				comboBox.Items.Add(" - No Device - ");

				// If wrapper has a selected device, select it in the combobox (nur, wenn Index innerhalb Device-Einträge liegt)
				if (_cudaWrapper.Service.Index >= 0 && _cudaWrapper.Service.Index < deviceEntries.Length)
				{
					comboBox.SelectedIndex = _cudaWrapper.Service.Index;
					if (_cudaWrapper.Service.Initialized == true)
					{
						// Text color green
						comboBox.ForeColor = Color.Green;
					}
					else
					{
						// Text color red
						comboBox.ForeColor = Color.Red;
					}
				}
				else
				{
					// Text color black
					comboBox.ForeColor = Color.Black;
				}

				// Add selectedIndexChanged event handler (einzelner, entfernbar über comboBox.Tag)
				EventHandler handler = (sender, e) =>
				{
					// Wenn kein gültiger Index ausgewählt -> schwarz und Default-Text
					if (comboBox.SelectedIndex < 0)
					{
						comboBox.ForeColor = Color.Black;
						comboBox.Text = defaultText;
						return;
					}

					// Normaler Initialisierungs-Flow für Device-Indizes (nur innerhalb deviceEntries)
					if (comboBox.SelectedIndex >= 0 && comboBox.SelectedIndex < deviceEntries.Length)
					{
						_cudaWrapper.Service.Initialize(comboBox.SelectedIndex);
						if (_cudaWrapper.Service.Initialized == true)
						{
							// Text color green
							comboBox.ForeColor = Color.Green;
						}
						else
						{
							// Text color red
							comboBox.ForeColor = Color.Red;
						}
					}
					else if (comboBox.SelectedIndex == deviceEntries.Length)
					{
						_cudaWrapper.Service.Dispose();

						// Setze Text auf Default
						comboBox.ForeColor = Color.Black;
					}
					else
					{
						// Fallback
						comboBox.ForeColor = Color.Black;
					}
				};

				comboBox.SelectedIndexChanged += handler;
				// Speichere Handler im Tag, damit er beim nächsten Aufruf entfernt werden kann
				comboBox.Tag = Tuple.Create(handler, (string?) null);
			}
			finally
			{
				// Safe:  Resume rendering of combobox / layout update
				comboBox.EndUpdate();
			}
		}

		internal static void BindLogToListBox(ListBox listBox, bool autoScrollToBottom = false)
		{
			// Safe: Pause rendering of listbox / layout update
			listBox.BeginUpdate();

			try
			{
				// If previously bound, remove old handler to avoid duplicates (generisch)
				TryDetachTagTuple<BindingList<string>, ListChangedEventHandler>(listBox, (logList, handler) =>
				{
					try { logList.ListChanged -= handler; } catch { }
				});

				// Use a BindingSource as an intermediary for cleaner binding management
				var sourceList = CudaService.LogEntries;
				var bs = new BindingSource(sourceList, null);
				listBox.DataSource = bs;

				if (autoScrollToBottom)
				{
					// Thread-safe handler: marshal all updates to the UI thread via BeginInvoke on the control.
					ListChangedEventHandler handler = (sender, e) =>
					{
						// If the control handle isn't ready or control disposed, skip.
						if (!listBox.IsHandleCreated || listBox.IsDisposed) return;

						try
						{
							listBox.BeginInvoke((Action) (() =>
							{
								try
								{
									// Zustand vor dem Update lesen
									int oldCount = listBox.Items.Count;
									int oldTop = listBox.TopIndex;

									// Anzahl an sichtbaren Items schätzen (ItemHeight kann 0 sein, daher Schutz)
									int itemHeight = Math.Max(1, listBox.ItemHeight);
									int visibleItems = Math.Max(1, listBox.ClientSize.Height / itemHeight);

									// War der Benutzer am "Ende" (oder sehr nah dran)?
									bool wasAtBottom = oldCount == 0 || oldTop >= oldCount - visibleItems - 1;

									// Aktualisiere die Bindings
									bs.ResetBindings(false);

									// Nur bei neuem Eintrag und wenn der Benutzer zuvor am Ende war, scrollen
									if (e.ListChangedType == ListChangedType.ItemAdded && wasAtBottom)
									{
										if (listBox.Items.Count > 0)
											listBox.TopIndex = Math.Max(0, listBox.Items.Count - 1);
									}
									// sonst: Benutzer-Position beibehalten (kein "snap down")
								}
								catch
								{
									// Ignoriere UI-Fehler (Control closing usw.)
								}
							}));
						}
						catch
						{
							// ignore BeginInvoke errors
						}
					};

					// Subscribe to the actual BindingList's ListChanged so we get notified even when
					// updates come from background threads (GPU thread).
					sourceList.ListChanged += handler;

					// Store the original BindingList + handler so we can detach next time this method is called
					listBox.Tag = Tuple.Create(sourceList, handler);
				}
				else
				{
					// Clear tag if not auto-scrolling (ensures no stale handler remains)
					listBox.Tag = Tuple.Create(sourceList, (ListChangedEventHandler?) null);
				}
			}
			finally
			{
				// Safe:  Resume rendering of listbox / layout update
				listBox.EndUpdate();
			}
		}

		internal static void RegisterButtonToCopyLogToClipboard(Button button, bool msgBoxNotify = false)
		{
			EventHandler handler = (sender, e) =>
			{
				try
				{
					if (CudaService.LogEntries != null && CudaService.LogEntries.Count > 0)
					{
						string logText = string.Join(Environment.NewLine, CudaService.LogEntries);
						Clipboard.SetText(logText);
						if (msgBoxNotify)
						{
							MessageBox.Show($"Copied {CudaService.LogEntries.Count} log messages to clipboard.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					}
					else
					{
						MessageBox.Show("No log messages to copy.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Failed to copy log to clipboard:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			};

			// Remove prev
			TryDetachTagTuple<EventHandler, string?>(button, (h, s) => button.Click -= h);
			button.Click += handler;
			button.Tag = Tuple.Create(handler, (string?) null);
		}


		internal static void FillKernelVersionsComboBox(ComboBox comboBox, string kernelBaseName, bool selectHightest = false)
		{
			var ptxFiles = _cudaWrapper.Compiler?.GetPtxFiles() ?? [];

			// Get all ptx files, from that where filename starts with kernelBaseName (by tolower)
			var kernelsWithBaseName = ptxFiles.Select(f => Path.GetFileNameWithoutExtension(f))
				.Where(k => k.StartsWith(kernelBaseName, StringComparison.CurrentCultureIgnoreCase) && k.Length == kernelBaseName.Length + 2)
				.ToArray();

			string[] versionCodes = kernelsWithBaseName?
				.Select(f => f.Split('.').FirstOrDefault()?.Substring(kernelBaseName.Length) ?? "")
				.Where(s => s.Length == 2 && s.All(c => char.IsDigit(c))) // filter valid version codes (2 digits)
				.ToArray() ?? [];

			// Safe: Pause rendering of combobox / layout update
			comboBox.BeginUpdate();
			comboBox.Items.AddRange(versionCodes);
			if (selectHightest)
			{
				string? highest = versionCodes.OrderByDescending(v => v).FirstOrDefault();
				if (highest != null)
				{
					comboBox.SelectedItem = highest;
				}
				else
				{
					comboBox.SelectedIndex = -1;
				}
			}
			else
			{
				comboBox.SelectedIndex = comboBox.Items.Count > 0 ? 0 : -1;
			}

			comboBox.EndUpdate();
		}

		internal static void RegisterCheckBoxToBuildCustomKernelArgumentInputs(CheckBox checkBox, Panel argumentsPanel, ComboBox kernelVersionComboBox, string kernelBaseName, IEnumerable<string>? excludeSpecificArgumentNames = null, bool silent = false)
		{
			EventHandler handler = (sender, e) =>
			{
				if (checkBox.Checked)
				{
					string kernelName = kernelBaseName + kernelVersionComboBox.SelectedItem?.ToString() ?? "";

					// Try get kernel argDefinitions by name
					var argDefinitions = _cudaWrapper.Service?.GetKernelArguments(kernelName).Where(a => !a.Value.Name.Contains('*'))
						.ToDictionary(kv => kv.Key, kv => kv.Value) ?? null;

					// Refine by specificArgumentNames if provided
					if (excludeSpecificArgumentNames != null && argDefinitions != null)
					{
						var nameSet = new HashSet<string>(excludeSpecificArgumentNames.Select(e => e.ToLowerInvariant()));
						argDefinitions = argDefinitions.Where(arg => !nameSet.Contains(arg.Key.ToLowerInvariant())).ToDictionary(kv => kv.Key, kv => kv.Value);
					}

					// Foreach argDefinition, create a label + numericUpDown (decimals switch type (kvp.Value) (int, byte, long -> 0, float -> 5, double, decimal -> 12)) in the panel
					argumentsPanel.Controls.Clear();
					int x, y = 5; // Margin 5px
					double inputWidthFactor = 0.33;
					int inputWidth = (int)(argumentsPanel.Width * inputWidthFactor);
					foreach (var argDef in argDefinitions ?? [])
					{
						string typeName = argDef.Value?.ToString()?.ToLowerInvariant().Replace("system.", "") ?? "";

						Label label = new()
						{
							Text = $"{argDef.Key} ({typeName})",
							AutoSize = true,
							Location = new Point(5, y + 3) // 3px offset for better vertical alignment
						};
						argumentsPanel.Controls.Add(label);
						x = label.Right + 5; // 5px margin

						int decimalPlaces = typeName switch
						{
							"single" or "float" => 5,
							"double" or "double" or "Decimal" or "decimal" => 12,
							"byte" or "sbyte" or "int16" or "short" or "uint16" or "ushort" or "int32" or "int" or "uint32" or "uint" or "int64" or "long" or "uint64" or "ulong" => 0,
							_ => 0
						};

						decimal minimum = typeName switch
						{
							"byte" or "byte" => -128,
							"sbyte" or "sbyte" => 0,
							"int16" or "short" => 0,
							"uint16" or "ushort" => 0,
							"int32" or "int" => -65535,
							"uint32" or "uint" => 0,
							"int64" or "long" => -2147483648,
							"uint64" or "ulong" => 0,
							"single" or "float" => -100,
							"double" => -100000,
							"decimal" => -100000,
							_ => 0
						};

						decimal maximum = typeName switch
						{
							"byte" => 255,
							"sbyte" => 127,
							"int16" or "short" => 65535,
							"uint16" or "ushort" => 65535,
							"int32" or "int" => 2147483647,
							"uint32" or "uint" => 4294967295,
							"int64" or "long" => 9223372036854775807,
							"uint64" or "ulong" => 18446744073709551615,
							"single" or "float" => 100,
							"double" => 100000,
							"decimal" => 100000,
							_ => 10
						};

						decimal increment = typeName switch
						{
							"byte" or "sbyte" or "int16" or "short" or "uint16" or "ushort" or "int32" or "int" or "uint32" or "uint" or "int64" or "long" or "uint64" or "ulong" => 1,
							"single" or "float" => 0.1M,
							"double" => 0.005M,
							"decimal" => 0.0001M,
							_ => 1
						};

						NumericUpDown numericUpDown = new()
						{
							Name = "numericUpDown_" + argDef.Key,
							Width = inputWidth,
							Location = new Point(argumentsPanel.Width - (int)(argumentsPanel.Width * inputWidthFactor) - 5, y),
							DecimalPlaces = decimalPlaces,
							Minimum = minimum,
							Maximum = maximum,
							Increment = increment,
							Value = 0,
							Tag = argDef
						};
						argumentsPanel.Controls.Add(numericUpDown);
						namedArgumentInputs[argDef.Key] = numericUpDown;
						y += numericUpDown.Height + 5; // Move down for next control, with margin
					}

					// If higher than panel height, enable AutoScroll
					argumentsPanel.AutoScroll = y > argumentsPanel.Height;
					argumentsPanel.BackColor = SystemColors.Control;
				}
				else
				{
					// Clear controls if unchecked
					argumentsPanel.Controls.Clear();
					namedArgumentInputs.Clear();
					argumentsPanel.AutoScroll = false;
					argumentsPanel.BackColor = SystemColors.ControlLight;
				}
			};

			// Detach previous handler if any (generisch) from checkBox and kernelVersionComboBox
			TryDetachTagTuple<EventHandler, string?>(checkBox, (h, s) => checkBox.CheckedChanged -= h);
			TryDetachTagTuple<EventHandler, string?>(kernelVersionComboBox, (h, s) => kernelVersionComboBox.SelectedIndexChanged -= h);

			// Attach new handler to checkBox and kernelVersionComboBox
			checkBox.CheckedChanged += handler;
			kernelVersionComboBox.SelectedIndexChanged += handler;
		}


		internal static void RegisterButtonImportAudio(Button button)
		{
			EventHandler handler = async (sender, e) =>
			{
				using OpenFileDialog ofd = new()
				{
					Title = "Import an Audio File",
					Filter = "Audio Files|*.mp3;*.wav;*.flac",
					Multiselect = false,
					CheckFileExists = true,
					CheckPathExists = true,
					RestoreDirectory = true
				};

				if (ofd.ShowDialog() == DialogResult.OK)
				{
					try
					{
						var audio = await AudioObj.LoadFromFileAsync(ofd.FileName);
						if (audio != null)
						{
							WindowMain.Track = audio;

							if (_windowMain is WindowMain wm)
							{
								// Ruft die Methode auf, die die Label/Button/TextBox aktualisiert
								wm.NotifyTrackChanged();
							}
						}
						else
						{
							MessageBox.Show("Failed to load audio file.", "Import Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Error importing audio file:\n{ex.Message}", "Import Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			};

			// Remove prev
			TryDetachTagTuple<EventHandler, string?>(button, (h, s) => button.Click -= h);

			button.Click += handler;
			button.Tag = Tuple.Create(handler, (string?) null);
		}

		internal static void RegisterButtonToOpenOutputExplorer(Button button, string? targetDir = null)
		{
			// 1. Pfad bestimmen
			if (string.IsNullOrEmpty(targetDir))
			{
				// Setze auf den Standard-Video-Pfad
				targetDir = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
			}

			// Stellen Sie sicher, dass der Pfad existiert oder erstellen Sie ihn
			if (!Directory.Exists(targetDir))
			{
				try
				{
					Directory.CreateDirectory(targetDir);
				}
				catch (Exception ex)
				{
					CudaService.Log($"Fehler beim Erstellen des Verzeichnisses '{targetDir}': {ex.Message}", "Explorer", 3);
					// Wenn der Pfad nicht erstellt werden kann, beenden
					return;
				}
			}

			// Der Schlüssel für das Prozess-Tracking
			string processKey = targetDir.ToLowerInvariant();

			// 2. Cleanup: Vorherigen Handler entfernen (falls vorhanden)
			TryDetachTagTuple<EventHandler, string?>(button, (h, s) => button.Click -= h);

			// 3. Event-Handler erstellen
			EventHandler handler = (sender, e) =>
			{
				// Prüfen, ob bereits ein Prozess für diesen Pfad registriert und aktiv ist
				if (explorerProcesses.TryGetValue(processKey, out Process? currentProcess) &&
					currentProcess != null && !currentProcess.HasExited)
				{
					// --- Toggle: Schließen ---
					try
					{
						currentProcess.CloseMainWindow();
						// Warte kurz, um sicherzustellen, dass das Fenster schließt
						if (!currentProcess.WaitForExit(500))
						{
							currentProcess.Kill(); // Notfalls beenden
						}
						currentProcess.Dispose();
					}
					catch (Exception ex)
					{
						CudaService.Log($"Fehler beim Schließen des Explorers: {ex.Message}", "Explorer", 2);
					}
					explorerProcesses[processKey] = null;
					button.Text = "Open Explorer"; // Text zurücksetzen
				}
				else
				{
					// --- Toggle: Öffnen ---
					try
					{
						ProcessStartInfo startInfo = new ProcessStartInfo
						{
							FileName = "explorer.exe",
							Arguments = targetDir,
							UseShellExecute = true
						};

						Process newProcess = Process.Start(startInfo) ?? throw new InvalidOperationException("Process.Start gab null zurück.");

						// Speichern und Button-Text aktualisieren
						explorerProcesses[processKey] = newProcess;
						button.Text = "Close Explorer";
					}
					catch (Exception ex)
					{
						CudaService.Log($"Fehler beim Starten des Explorers: {ex.Message}", "Explorer", 3);
						explorerProcesses[processKey] = null;
						button.Text = "Open Explorer";
					}
				}
			};

			// 4. Handler an den Button binden und im Tag speichern
			button.Click += handler;
			button.Tag = Tuple.Create(handler, targetDir);

			// Initialer Text setzen
			button.Text = "Open Explorer";
		}


		internal static void RegisterElementsToShowTrackInfo(Label labelTrackInfo, Button? buttonPlayback = null, TextBox? textBoxTime = null)
		{
			// 1. Cleanup: Vorherige Bindings und Timer entfernen/entsorgen
			// Detach previous PropertyChanged handler (generisch) vom vorherigen Track
			// Wir verwenden labelTrackInfo als Anker für das Tag.
			TryDetachTagTuple<AudioObj, PropertyChangedEventHandler>(labelTrackInfo, (prevTrack, prevHandler) =>
			{
				if (prevTrack != null)
				{
					try { prevTrack.PropertyChanged -= prevHandler; } catch { }
				}
			});

			// Timer entsorgen
			_playbackTimer?.Stop();
			_playbackTimer?.Dispose();
			_playbackTimer = null;
			_boundTextBoxTime = null;


			// Die aktuelle Track-Instanz (wird als AudioObj erwartet)
			// Annahme: WindowMain.Track liefert die aktuelle AudioObj Instanz (z.B. über ein Property)
			var track = WindowMain.Track as AudioObj;

			if (track == null)
			{
				if (labelTrackInfo != null)
				{
					labelTrackInfo.Text = "No track loaded.";
				}

				if (buttonPlayback != null)
				{
					buttonPlayback.Text = "▶ Play";
				}

				if (textBoxTime != null)
				{
					textBoxTime.Text = "00:00 / 00:00";
				}

				if (labelTrackInfo != null)
				{
					labelTrackInfo.Tag = null;
				}

				return;
			}

			// Speichere die TextBox für den Timer-Tick
			_boundTextBoxTime = textBoxTime;

			// Lokale Hilfsfunktion zur Aktualisierung aller UI-Elemente
			Action updateControls = () =>
			{
				
				// 1. Label aktualisieren (Metadaten)
				if (labelTrackInfo != null)
				{
					string shortenedName = track.Name.Length > 30 ? track.Name.Substring(0, 27) + "..." : track.Name;
					labelTrackInfo.Text = $"Track: {shortenedName} ({track.Duration:mm\\:ss})";
				}

				// 2. Button aktualisieren (Play/Pause Zustand)
				if (buttonPlayback != null)
				{
					buttonPlayback.Text = track.Playing ? buttonPlayback.Tag?.ToString() ?? "X" : "▶";
				}

				// 3. TextBox aktualisieren (Zeit)
				if (textBoxTime != null)
				{
					textBoxTime.Text = $"{track.CurrentTime:h\\:mm\\:ss\\.fff}";
				}
			};

			// 4. PropertyChanged Handler (Meta-Updates und Timer-Steuerung)
			PropertyChangedEventHandler handler = null!;
			handler = (sender, e) =>
			{
				Control? primaryControl = labelTrackInfo as Control ?? buttonPlayback as Control ?? textBoxTime as Control;
				if (primaryControl == null)
				{
					return;
				}

				// Sicherstellen, dass die Ausführung im UI-Thread erfolgt (InvokeRequired check)
				if (primaryControl.InvokeRequired)
				{
					// BeginInvoke, um den UI-Thread nicht zu blockieren
					primaryControl.BeginInvoke(handler, sender, e);
					return;
				}

				// Ausführung im UI-Thread: UI aktualisieren
				updateControls();

				// 5. Timer-Logik: Start/Stop bei Statuswechsel
				if (e.PropertyName == "Playing")
				{
					dynamic dynamicTrack = track;
					if (dynamicTrack.Playing)
					{
						// Timer starten
						_playbackTimer?.Dispose(); // Vorherigen entsorgen, falls er aus irgendeinem Grund noch lief
						_playbackTimer = new System.Windows.Forms.Timer
						{
							Interval = TIMER_INTERVAL_MS // Variable Tickrate (hier 50ms)
						};
						_playbackTimer.Tick += PlaybackTimer_Tick;
						_playbackTimer.Start();
					}
					else
					{
						// Timer stoppen und entsorgen
						_playbackTimer?.Stop();
						_playbackTimer?.Dispose();
						_playbackTimer = null;
					}
				}
			};

			// 6. Handler an die aktuelle Track-Instanz binden
			track.PropertyChanged += handler;

			// 7. Handler und Track-Instanz im Tag speichern (für späteren Detach)
			if (labelTrackInfo != null)
			{
				labelTrackInfo.Tag = Tuple.Create(track, handler);
			}

			// 8. Initiales Laden der UI-Elemente
			updateControls();
		}

		internal static void RegisterButtonAsPlaybackToggle(Button button, string? playText = "▶", string? stopText = "■")
		{
			// Create a click event handler that toggles WindowMain.Track? (async )play/pause call depending on current state and optionally if given update button text
			EventHandler handler = async (sender, e) =>
			{
				var track = WindowMain.Track as AudioObj;
				if (track == null)
				{
					return;
				}

				try
				{
					if (track.Playing)
					{
						track.Stop();
						_playbackTimer?.Stop();
						_playbackTimer?.Dispose();
						_playbackTimer = null;

						if (button != null && stopText != null)
						{
							if (playText != null)
							{
								button.Text = playText;
							}
						}
					}
					else
					{
						try
						{
							// Dispose alten Timer falls vorhanden
							_playbackTimer?.Dispose();

							_playbackTimer = new System.Windows.Forms.Timer
							{
								Interval = TIMER_INTERVAL_MS
							};
							_playbackTimer.Tick += PlaybackTimer_Tick;
							_playbackTimer.Start();
						}
						catch
						{
							// Timer-Fehler nicht kritisch für Playback
						}

						// ct
						_playbackCancellationToken ??= new CancellationToken();
						await track.Play(_playbackCancellationToken.Value);

						if (button != null && playText != null)
						{
							if (stopText != null)
							{
								button.Text = stopText;
							}
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Error toggling playback:\n{ex.Message}", "Playback Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			};

			TryDetachTagTuple<EventHandler, string?>(button, (h, s) => button.Click -= h);
			button.Click += handler;
			button.Tag = Tuple.Create((EventHandler) handler, (string?) null);
		}

		internal static void RegisterVScrollBarAsVolumeSlider(VScrollBar vScrollBar, Label? labelVolume = null, bool invertValue = true, float min = 0.0f, float max = 1.0f, int steps = 100)
		{
			// 1. Berechnung der Scrollbar-Skala
			// 'steps' definiert die Granularität für eine 1.0f Änderung (z.B. 100 Schritte = 1% Präzision).
			// Die maximale Scrollbar-Position wird auf das 'max' Volumen hochskaliert.
			// Bsp: max=2.0f, steps=100 -> TotalSteps = 200
			int totalSliderSteps = (int) Math.Ceiling(max * steps);

			// Setze den Bereich
			vScrollBar.Minimum = 0;
			vScrollBar.Maximum = totalSliderSteps;

			// 2. Initialen Wert setzen (Standard 1.0f, geklemmt auf max, falls max < 1.0f)
			float initialVolume = Math.Clamp(1.0f, min, max);
			int initialValue = (int) (initialVolume * steps);

			// Setze den Wert unter Berücksichtigung der Invertierung
			vScrollBar.Value = invertValue ? (vScrollBar.Maximum - initialValue) : initialValue;

			// 3. Cleanup: Vorherigen Handler entfernen (generisch)
			TryDetachTagTuple<ScrollEventHandler, string?>(vScrollBar, (h, s) => vScrollBar.Scroll -= h);


			// 4. Event handler zur Aktualisierung des Volumens
			ScrollEventHandler handler = (sender, e) =>
			{
				// Annahme, dass WindowMain.Track eine AudioObj Instanz zurückgibt, die SetVolume(float) hat.
				var track = WindowMain.Track as AudioObj;
				if (track == null)
				{
					return;
				}
				try
				{
					// Aktuellen Slider-Wert (von 0 bis totalSliderSteps) abrufen, ggf. invertiert
					int volumeSliderValue = invertValue ? (vScrollBar.Maximum - vScrollBar.Value) : vScrollBar.Value;

					// Wert auf Volume mappen: volume = SliderValue / steps (steps ist der Multiplikator für 1.0f)
					// Bsp: 150 / 100 = 1.5f
					float volume = volumeSliderValue / (float) steps;

					// Volume auf min/max klemmen (max sollte durch vScrollBar.Maximum begrenzt sein, aber sicher ist sicher)
					volume = Math.Clamp(volume, min, max);

					// Volume setzen
					// Annahme: track.SetVolume(float) ist vorhanden
					track.SetVolume(volume);

					if (labelVolume != null)
					{
						// Anzeige des tatsächlichen Volume-Faktors (z.B. "1.50x" oder "0.85x")
						labelVolume.Text = volume.ToString("0.00x");
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex);
				}
			};

			// 5. Handler anhängen
			vScrollBar.Scroll += handler;
			vScrollBar.Tag = Tuple.Create(handler, (string?) null);

			// 6. Initiales Update der Volume und des Labels
			handler(vScrollBar, new ScrollEventArgs(ScrollEventType.EndScroll, vScrollBar.Value));
		}


		internal static void RegisterButtonEtcToExecuteVisualizer(Button button, ComboBox resolutionComboBox, NumericUpDown fpsNumeric, ComboBox formatComboBox, ComboBox magnitudeVersionComboBox, ComboBox visualizerVersionComboBox, NumericUpDown chunkSizeNumeric, NumericUpDown overlapNumeric, ProgressBar? progressBar = null)
		{
			EventHandler handler = async (sender, e) =>
			{
				// Check cuda initialized
				if (!_cudaWrapper.Service.Initialized)
				{
					MessageBox.Show("No CUDA device initialized. Please select and initialize a device first.", "CUDA Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				// Check (&clone) current track
				var track = WindowMain.Track as AudioObj;
				if (track == null)
				{
					MessageBox.Show("No audio track loaded. Please import an audio file first.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				AudioObj audio = track.Clone();


				int height, width;
				try
				{
					(width, height) = ParseResolutionString(resolutionComboBox.SelectedItem?.ToString() ?? "1920x1080");
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Invalid resolution format:\n{ex.Message}", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				double fps = (double) fpsNumeric.Value;
				string format = (formatComboBox.SelectedItem?.ToString() ?? "mp4").Trim('.').Trim().ToLowerInvariant();
				if (format != "mp4" && format != "avi" && format != "gif" && format != "img[]")
				{
					MessageBox.Show("Unsupported format. Supported formats are: mp4, avi, gif. (Was: '" + format + "')", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				string magnitudeVersion = magnitudeVersionComboBox.SelectedItem?.ToString() ?? "00";
				string visualizerVersion = visualizerVersionComboBox.SelectedItem?.ToString() ?? "00";
				int chunkSize = (int) BitOperations.RoundUpToPowerOf2((uint) Math.Clamp((int) chunkSizeNumeric.Value, 64, 32768) | 64);
				float overlap = (float) Math.Clamp(overlapNumeric.Value, 0, 0.90m);

				// IProgress<int> (Report(1) til all frames done)
				int totalFrames = (int) Math.Ceiling(audio.Duration.TotalSeconds * fps);
				IProgress<int>? progress = null;
				if (progress != null)
				{
					progress = new Progress<int>(value =>
					{
						if (progressBar != null && !progressBar.IsDisposed)
						{
							int val = progressBar.Value + value;
							progressBar.Value = Math.Min(progressBar.Maximum, Math.Max(progressBar.Minimum, val));
						}
					});

					if (progressBar != null && !progressBar.IsDisposed)
					{
						progressBar.Minimum = 0;
						progressBar.Maximum = totalFrames;
						progressBar.Value = 0;
					}
				}

				// EXEC call
				string? outputFile = null;
				if (format == "img[]")
				{
					var rgbas = await _cudaWrapper.Service.GenerateVisualizerFramesAsync(audio, magnitudeVersion, visualizerVersion,
						width, height, fps, chunkSize, overlap, _customArgumentValuesBase64);
					if (rgbas == null || !rgbas.Any())
					{
						MessageBox.Show("Failed to generate visualizer frames.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}

					// Set Images
					var newImages = (await ImageSharpSytemDrawingConverter.ToSystemDrawingFromRawBytesParallelAsync(rgbas, width, height, ImageSharpSytemDrawingConverter.TargetFormat.Png)).ToList();

					// Wenn bereits eine BindingList vorhanden ist: Inhalte aktualisieren (Handler bleiben erhalten).
					if (WindowMain.Images is BindingList<Image> existingList)
					{
						// Wir befinden uns in einem UI-Eventhandler; trotzdem sicherstellen, dass wir im UI-Thread arbeiten.
						void UpdateExisting()
						{
							// Temporär ListChanged-Events pausieren, Bulk-Update durchführen, dann ResetBindings aufrufen
							existingList.RaiseListChangedEvents = false;
							try
							{
								existingList.Clear();
								foreach (var img in newImages) existingList.Add(img);
							}
							finally
							{
								existingList.RaiseListChangedEvents = true;
								existingList.ResetBindings();
							}
						}

						// Falls wir auf einem Control/Window den UI-Thread marshallen müssen, nutze BeginInvoke.
						if (_windowMain is Control ctrl && ctrl.IsHandleCreated && ctrl.InvokeRequired)
						{
							ctrl.BeginInvoke((Action) UpdateExisting);
						}
						else
						{
							UpdateExisting();
						}
					}
					else
					{
						// Keine vorhandene BindingList: neu setzen (Handler müssen ggf. neu registriert werden)
						if (_windowMain is Control ctrl2 && ctrl2.IsHandleCreated && ctrl2.InvokeRequired)
						{
							ctrl2.BeginInvoke((Action) (() => WindowMain.Images = new BindingList<Image>(newImages)));
						}
						else
						{
							WindowMain.Images = new BindingList<Image>(newImages);
						}
					}
				}
				else
				{
					outputFile = await _cudaWrapper.Service.GenerateVisualizerVideoAsync(audio, magnitudeVersion, visualizerVersion,
						width, height, fps, null, chunkSize, overlap, format, 100, _customArgumentValuesBase64);

					if (outputFile != null)
					{
						MessageBox.Show($"Visualizer video generated successfully:\n{outputFile}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

						// Copy file to MyVideos
						try
						{
							string videosPath = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
							// Fix: Prüfe, ob outputFile nicht null ist, bevor Path.GetFileName verwendet wird
							if (!string.IsNullOrEmpty(outputFile))
							{
								string destFile = Path.Combine(videosPath, Path.GetFileName(outputFile));
								File.Copy(outputFile, destFile, true);
								MessageBox.Show($"Output file copied to:\n{destFile}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
							}
							else
							{
								MessageBox.Show("Output file path is null. Cannot copy file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show($"Failed to copy output file to My Videos:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
					else
					{
						MessageBox.Show("Failed to generate visualizer video.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}

				if (progressBar != null && !progressBar.IsDisposed)
				{
					progressBar.Value = progressBar.Minimum;
				}
			};
			
			// Remove prev
			TryDetachTagTuple<EventHandler, string?>(button, (h, s) => button.Click -= h);
			button.Click += handler;
			button.Tag = Tuple.Create((EventHandler) handler, (string?) null);
		}


		internal static void RegisterNumericToPowerOfTwo(NumericUpDown numericUpDown, int min = 0, int max = 262144)
		{
			// Ensure min/max not swapped
			if (min < 0 || max < 1 || min > max)
			{
				throw new ArgumentException("Invalid min/max values. Ensure 0 <= min <= max and max >= 1.");
			}

			// Write initial value in tag
			numericUpDown.Value = Math.Clamp(numericUpDown.Value, min, max);
			numericUpDown.Tag = (int) numericUpDown.Value;

			// Event handler to snap to power of two on value change (+1 next, -1 previous)
			EventHandler handler = (sender, e) =>
			{
				int currentValue = (int) numericUpDown.Value;
				int previousValue = (int) (numericUpDown.Tag ?? currentValue);
				if (currentValue == previousValue)
				{
					return; // No change
				}

				// Determine next/previous power of two
				int newValue;
				if (currentValue > previousValue)
				{
					// Next power of two
					newValue = previousValue <= 0 ? 1 : previousValue * 2;
				}
				else
				{
					// Previous power of two
					newValue = previousValue <= 1 ? 1 : previousValue / 2;
				}
				
				// Clamp to min/max
				newValue = Math.Clamp(newValue, min, max);
				
				// Update value and tag
				numericUpDown.Value = newValue;
				numericUpDown.Tag = newValue;
			};

			// Remove prev
			TryDetachTagTuple<EventHandler, string?>(numericUpDown, (h, s) => numericUpDown.ValueChanged -= h);
			numericUpDown.ValueChanged += handler;
			numericUpDown.Tag = Tuple.Create((EventHandler) handler, (string?) null);
		}

		internal static void RegisterNumericToShowImages(NumericUpDown numericUpDown, PictureBox pictureBox)
		{
			// Entferne vorherige Handler (wir speichern Tuple<ListChangedEventHandler, EventHandler> im Tag)
			TryDetachTagTuple<ListChangedEventHandler, EventHandler>(numericUpDown, (listHandler, valueHandler) =>
			{
				try { if (WindowMain.Images is BindingList<Image> prevBl && listHandler != null) prevBl.ListChanged -= listHandler; } catch { }
				try { if (valueHandler != null) numericUpDown.ValueChanged -= valueHandler; } catch { }
			});

			// Hilfsfunktionen
			int GetCount()
			{
				var imgs = WindowMain.Images;
				if (imgs == null) return 0;
				if (imgs is ICollection<ImageObj> coll) return coll.Count;
				return imgs.Count();
			}

			Image? GetAtIndex(int idx)
			{
				if (WindowMain.Images == null) return null;
				if (WindowMain.Images is IList<Image> listLike)
				{
					if (idx >= 0 && idx < listLike.Count) return listLike[idx];
					return null;
				}
				return WindowMain.Images.ElementAtOrDefault(idx);
			}

			void SetPictureSafe(System.Drawing.Image? img)
			{
				if (pictureBox.IsDisposed) return;
				try
				{
					var prev = pictureBox.Image;
					pictureBox.Image = img;
					try { prev?.Dispose(); } catch { }
				}
				catch { }
			}

			void UpdateMaxAndClamp()
			{
				try
				{
					int count = GetCount();
					numericUpDown.Minimum = 0;
					// Maximum repräsentiert letzten Index (count-1)
					numericUpDown.Maximum = Math.Max(0, count - 1);
					numericUpDown.Enabled = count > 0;
					if (numericUpDown.Value > numericUpDown.Maximum)
						numericUpDown.Value = numericUpDown.Maximum;
				}
				catch { }
			}

			// Event-Handler: Wertwechsel -> Bild (async void ist für Eventhandler ok)
			EventHandler valueChangedHandler = (s, e) =>
			{
				try
				{
					int idx = (int) numericUpDown.Value;
					var found = GetAtIndex(idx);
					SetPictureSafe(found);
				}
				catch { }
			};

			// Wenn wir eine BindingList vorfinden, binden wir an ListChanged, damit Maximum immer aktuell ist.
			ListChangedEventHandler? listChangedHandler = null;
			if (WindowMain.Images is BindingList<Image> bl)
			{
				listChangedHandler = (s, e) =>
				{
					// Aktualisiere Maximum und Bild auf UI-Thread
					if (numericUpDown.IsHandleCreated && !numericUpDown.IsDisposed)
					{
						numericUpDown.BeginInvoke((Action) (() =>
						{
							UpdateMaxAndClamp();
							SetPictureSafe(GetAtIndex((int) numericUpDown.Value));
						}));
					}
					else
					{
						UpdateMaxAndClamp();
						SetPictureSafe(GetAtIndex((int) numericUpDown.Value));
					}
				};

				try { bl.ListChanged += listChangedHandler; } catch { listChangedHandler = null; }
			}

			// Attach handlers
			try { numericUpDown.ValueChanged += valueChangedHandler; } catch { }

			// Speichere Handler im Tag, damit TryDetachTagTuple später entfernen kann
			numericUpDown.Tag = Tuple.Create(listChangedHandler, (EventHandler) valueChangedHandler);

			// Initiale Synchronisation
			UpdateMaxAndClamp();
			SetPictureSafe(GetAtIndex((int) numericUpDown.Value));
		}

		// Other methods (private)
		private static void PlaybackTimer_Tick(object? sender, EventArgs e)
		{
			// Diese Methode läuft bereits im UI-Thread (da es ein WinForms.Timer ist)
			var track = WindowMain.Track as AudioObj;
			if (track == null || _boundTextBoxTime == null || _boundTextBoxTime.IsDisposed)
			{
				return;
			}

			try
			{
				// Wir müssen nur die Textbox-Zeit aktualisieren
				TimeSpan current = track.CurrentTime;

				// Aktualisiere nur die Textbox
				_boundTextBoxTime.Text = $"{current:h\\:mm\\:ss\\.fff}";
			}
			catch (Exception)
			{
				// Fehler beim Zugriff auf Track.CurrentTime ignorieren (z.B. wenn Objekt disposed wird)
			}
		}





		// Helpers (private)
		private static (int, int) ParseResolutionString(string resolution)
		{
			if (string.IsNullOrWhiteSpace(resolution))
			{
				throw new ArgumentException("Resolution string is null or empty.");
			}
			var parts = resolution.ToLowerInvariant().Split('x');
			return parts.Length != 2 ||
				!int.TryParse(parts[0].Trim(), out int width) ||
				!int.TryParse(parts[1].Trim(), out int height) ||
				width <= 0 || height <= 0
				?             throw new FormatException("Invalid resolution format. Expected format: 'WIDTHxHEIGHT' (e.g., '1920x1080'). Was: '" + resolution + "'")
				: ((Int32, Int32)) (width, height);
		}

	}
}
