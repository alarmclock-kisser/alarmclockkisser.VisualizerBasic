using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace alarmclockkisser.VisualizerBasic.Core
{
	public static class ImageSharpSytemDrawingConverter
	{
		public enum TargetFormat
		{
			Png, // Standard und Fallback (lossless, unterstützt Alpha)
			Jpeg, // verlustbehaftet
			Bmp  // verlustfrei, oft größer
		}

		// Convert System.Drawing.Image <-> ImageSharp.Image<Rgba32>
		[SupportedOSPlatform("windows")]
		public static async Task<SixLabors.ImageSharp.Image<Rgba32>?> ToImageSharpAsync(System.Drawing.Image? image, string conversionFormat = "png")
		{
			if (image == null)
			{
				return null;
			}

			conversionFormat = conversionFormat.Trim().ToLowerInvariant();

			// Switch on format asynchronously
			using var ms = new MemoryStream();

			// System.Drawing.Image.Save(...) hat keine asynchrone API.
			await Task.Run(() =>
			{
				switch (conversionFormat)
				{
					case "png":
						image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
						break;
					case "jpg":
					case "jpeg":
						image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
						break;
					case "bmp":
						image.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
						break;
					case "gif":
						image.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
						break;
					case "tiff":
					case "tif":
						image.Save(ms, System.Drawing.Imaging.ImageFormat.Tiff);
						break;
					default:
						image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
						break;
				}

				// Position vor dem Auslesen zurücksetzen
				ms.Seek(0, SeekOrigin.Begin);
			}).ConfigureAwait(false);

			// ImageSharp hat ein echtes async-API, das wir weiterhin awaiten.
			var imgSharp = await SixLabors.ImageSharp.Image.LoadAsync<Rgba32>(ms).ConfigureAwait(false);

			return imgSharp;
		}

		[SupportedOSPlatform("windows")]
		public static async Task<System.Drawing.Image?> ToSystemDrawingAsync(SixLabors.ImageSharp.Image<Rgba32>? image, string conversionFormat = "png")
		{
			if (image == null)
			{
				return null;
			}

			conversionFormat = conversionFormat.Trim().ToLowerInvariant();

			using var ms = new MemoryStream();

			await image.SaveAsync(ms, conversionFormat switch
			{
				"png" => new SixLabors.ImageSharp.Formats.Png.PngEncoder(),
				"jpg" or "jpeg" => new SixLabors.ImageSharp.Formats.Jpeg.JpegEncoder(),
				"bmp" => new SixLabors.ImageSharp.Formats.Bmp.BmpEncoder(),
				"gif" => new SixLabors.ImageSharp.Formats.Gif.GifEncoder(),
				"tiff" or "tif" => new SixLabors.ImageSharp.Formats.Tiff.TiffEncoder(),
				_ => new SixLabors.ImageSharp.Formats.Png.PngEncoder(),
			}).ConfigureAwait(false);

			ms.Seek(0, SeekOrigin.Begin);

			// Image.FromStream benötigt die Daten während der Lebenszeit des Image.
			// Deshalb sofort in eine unabhängige Bitmap klonen und diese zurückgeben.
			System.Drawing.Image sysDrawImage = await Task.Run(() =>
			{
				using var tmp = System.Drawing.Image.FromStream(ms);
				var clone = new System.Drawing.Bitmap(tmp);
				return (System.Drawing.Image) clone;
			}).ConfigureAwait(false);

			return sysDrawImage;
		}

		[SupportedOSPlatform("windows")]
		public static async Task<System.Drawing.Image[]> ToSystemDrawingFromRawBytesParallelAsync(
	IEnumerable<byte[]> rawRgbaDataChunks,
	int width,
	int height,
	TargetFormat format = TargetFormat.Png)
		{
			if (rawRgbaDataChunks == null) return Array.Empty<System.Drawing.Image>();

			var conversionTasks = rawRgbaDataChunks.Select(rawBytes => Task.Run(() =>
			{
				const int bytesPerPixel = 4;
				if (rawBytes.Length != width * height * bytesPerPixel)
				{
					Console.WriteLine($"Skipping image: Raw data length ({rawBytes.Length}) does not match dimensions ({width}x{height}x4).");
					return null;
				}

				try
				{
					// 1. Laden und ggf. BGRA/RGBA-Swap
					using var msEncoded = new MemoryStream();

					// Lade die Rohdaten als Rgba32
					using var imageSharp = SixLabors.ImageSharp.Image.LoadPixelData<Rgba32>(rawBytes, width, height);

					Image<Rgba32> usedImage = imageSharp;

					// Optionaler Swap-Test des Nutzers (beibehalten, aber vereinfacht)
					// Statt HasVisibleAlpha, prüfen wir ob die Zuweisung zum swapped-Array erfolgt
					bool swapped = false;

					// Hinweis: Der HasVisibleAlpha-Check ist sehr unzuverlässig und sollte ersetzt werden.
					// Derzeitige Annahme: Wenn keine sichtbaren Alpha-Pixel gefunden, wird BGRA angenommen.
					if (!HasVisibleAlpha(imageSharp))
					{
						// BGRA -> RGBA Swap
						var swapBuffer = new byte[rawBytes.Length];
						for (int i = 0; i < rawBytes.Length; i += 4)
						{
							swapBuffer[i + 0] = rawBytes[i + 2]; // R
							swapBuffer[i + 1] = rawBytes[i + 1]; // G
							swapBuffer[i + 2] = rawBytes[i + 0]; // B
							swapBuffer[i + 3] = rawBytes[i + 3]; // A
						}

						// Neu laden mit den korrigierten Bytes
						usedImage = SixLabors.ImageSharp.Image.LoadPixelData<Rgba32>(swapBuffer, width, height);
						swapped = true;
					}

					// 2. ALPHA-KANAL KORREKTUR: Erzwinge volle Opazität (A=255)
					// Dies behebt den Fehler des "weißen/leeren" Bildes durch Transparenz.
					usedImage.ProcessPixelRows(row =>
					{
						for (int y = 0; y < row.Height; y++)
						{
							var span = row.GetRowSpan(y);
							for (int x = 0; x < span.Length; x++)
							{
								span[x].A = 255;
							}
						}
					});

					// 3. Encodieren
					IImageEncoder encoder = format switch
					{
						TargetFormat.Jpeg => new JpegEncoder() { Quality = 85 },
						TargetFormat.Bmp => new BmpEncoder(),
						_ => (IImageEncoder) new PngEncoder()
					};

					usedImage.Save(msEncoded, encoder);

					// Dispose der manuell erstellten usedImage-Instanz (nur wenn geswapped)
					if (swapped)
					{
						usedImage.Dispose();
					}

					msEncoded.Position = 0;

					// 4. System.Drawing-Konvertierung (Klonen zur Sicherheit)
					using var tmp = System.Drawing.Image.FromStream(msEncoded);
					var bitmap = new System.Drawing.Bitmap(tmp);
					return bitmap;
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Error during parallel image conversion: {ex.Message}");
					return null;
				}
			})).ToArray();

			var results = await Task.WhenAll(conversionTasks);
			return results.Where(img => img != null).ToArray()!;
		}

		private static bool HasVisibleAlpha(SixLabors.ImageSharp.Image<Rgba32> image)
		{
			// Verwende ProcessPixelRows, um auf die Pixel zuzugreifen
			bool hasAlpha = false;
			image.ProcessPixelRows(accessor =>
			{
				for (int y = 0; y < accessor.Height; y++)
				{
					var rowSpan = accessor.GetRowSpan(y);
					for (int x = 0; x < rowSpan.Length; x++)
					{
						if (rowSpan[x].A < 255)
						{
							hasAlpha = true;
							return; // Frühzeitiger Abbruch
						}
					}
					if (hasAlpha) break;
				}
			});
			return hasAlpha;
		}
	}
}
