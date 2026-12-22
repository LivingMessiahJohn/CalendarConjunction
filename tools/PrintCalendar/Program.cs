using CalendarApp.Enums;
using Microsoft.Playwright;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PrintCalendar;

public static class Program
{
	private const string DefaultOutputDir = @"C:\Source\SDLC\999-Calendar\049-print-parasha";
	private const string DefaultBaseUrl = "http://localhost:5173";
	private const string Author = "Living Messiah Ministries";
	private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png"];

	public static async Task<int> Main(string[] args)
	{
		if (args.Any(arg => arg is "--help" or "-h"))
		{
			Console.WriteLine(Options.Usage);
			return 0;
		}

		Options options;
		try
		{
			options = Options.Parse(args);
		}
		catch (Exception ex)
		{
			Console.Error.WriteLine(ex.Message);
			Console.Error.WriteLine();
			Console.Error.WriteLine(Options.Usage);
			return 1;
		}

		var minYear = YearHelper.MinDate.Year;
		var maxYear = YearHelper.MaxDate.Year;
		if (options.GregorianYear < minYear || options.GregorianYear > maxYear)
		{
			Console.Error.WriteLine($"GregorianYear must be {minYear}-{maxYear} (YearHelper.MinDate through MaxDate).");
			return 1;
		}

		IReadOnlyList<string>? inserts = null;
		if (options.IncludeInserts)
		{
			try
			{
				inserts = ListInserts(options.InsertsDir ?? DefaultInsertsDir());
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine(ex.Message);
				return 1;
			}

			Console.WriteLine($"inserts {inserts.Count} from {Path.GetDirectoryName(inserts[0])}");
			foreach (var insert in inserts)
			{
				Console.WriteLine($"  {Path.GetFileName(insert)}");
			}
		}

		if (!await CalendarAppIsUp(options.BaseUrl))
		{
			Console.Error.WriteLine($"CalendarApp is not reachable at {options.BaseUrl}.");
			Console.Error.WriteLine("Start it with:");
			Console.Error.WriteLine("  $env:ASPNETCORE_ENVIRONMENT = \"Development\"");
			Console.Error.WriteLine("  dotnet run --project CalendarApp/CalendarApp.csproj --launch-profile http --no-build");
			return 1;
		}

		Directory.CreateDirectory(options.OutputDir);

		using var playwright = await Playwright.CreateAsync();
		await using var browser = await LaunchChromium(playwright);
		var page = await browser.NewPageAsync(new()
		{
			ViewportSize = new() { Width = 1056, Height = 816 }
		});

		var monthFiles = new List<string>();
		for (var month = 1; month <= 12; month++)
		{
			var url = $"{options.BaseUrl}/{options.GregorianYear}/{month}";
			await GotoPrintReady(page, url, ".days .day-cell");

			var cells = await page.Locator(".days .day-cell").CountAsync();
			var parasha = await page.Locator(".print-parasha-week .print-parasha-torah").CountAsync();
			var file = Path.Combine(options.OutputDir, $"{options.GregorianYear}-{month:00}.pdf");
			await WritePdf(page, file);

			monthFiles.Add(file);
			Console.WriteLine($"{options.GregorianYear}-{month:00} cells={cells} parasha={parasha} {file}");
		}

		var summaryUrl = $"{options.BaseUrl}/{options.GregorianYear}/summary";
		await GotoPrintReady(page, summaryUrl, ".print-year-summary");
		var feastRows = await page.Locator(".summary-table").Nth(0).Locator("tbody tr").CountAsync();
		var moonRows = await page.Locator(".summary-table").Nth(1).Locator("tbody tr").CountAsync();
		var summaryFile = Path.Combine(options.OutputDir, $"{options.GregorianYear}-summary.pdf");
		await WritePdf(page, summaryFile);
		Console.WriteLine($"{options.GregorianYear}-summary feasts={feastRows} rosh-kodesh={moonRows} {summaryFile}");

		var combined = Path.Combine(options.OutputDir, $"{options.GregorianYear}-calendar.pdf");
		var pages = AssemblePages(monthFiles, inserts);
		pages.Add(summaryFile);
		WriteCombined(pages, combined, options.GregorianYear);
		for (var i = 0; i < pages.Count; i++)
		{
			Console.WriteLine($"page {i + 1,2} {Path.GetFileName(pages[i])}");
		}

		Console.WriteLine($"combined {pages.Count} pages {combined}");
		return 0;
	}

	internal static List<string> AssemblePages(IReadOnlyList<string> monthFiles, IReadOnlyList<string>? inserts)
	{
		if (inserts is null || inserts.Count == 0)
		{
			return [.. monthFiles];
		}

		var pages = new List<string>(inserts.Count + monthFiles.Count) { inserts[0] };
		var lastMonth = monthFiles.Count - 1;
		for (var i = 0; i < monthFiles.Count; i++)
		{
			if (i == lastMonth)
			{
				for (var extra = monthFiles.Count; extra < inserts.Count; extra++)
				{
					pages.Add(inserts[extra]);
				}
			}

			pages.Add(monthFiles[i]);
			var insertAfter = i + 1;
			if (i != lastMonth && insertAfter < inserts.Count)
			{
				pages.Add(inserts[insertAfter]);
			}
		}

		return pages;
	}

	private static List<string> ListInserts(string directory)
	{
		if (!Directory.Exists(directory))
		{
			throw new InvalidOperationException($"Inserts folder not found: {directory}");
		}

		var files = Directory.GetFiles(directory)
			.Where(path => ImageExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
			.OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
			.ToList();
		if (files.Count == 0)
		{
			throw new InvalidOperationException($"No insert images in {directory}");
		}

		return files;
	}

	private static string DefaultInsertsDir()
	{
		return Path.Combine(FindRepoRoot(), "CalendarApp", "wwwroot", "images", "calendar-inserts");
	}

	private static string FindRepoRoot()
	{
		var dir = new DirectoryInfo(AppContext.BaseDirectory);
		while (dir is not null)
		{
			if (File.Exists(Path.Combine(dir.FullName, "CalendarConjunction.sln")))
			{
				return dir.FullName;
			}

			dir = dir.Parent;
		}

		throw new InvalidOperationException("Could not find CalendarConjunction.sln to locate calendar-inserts.");
	}

	private static async Task<bool> CalendarAppIsUp(string baseUrl)
	{
		try
		{
			using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
			using var response = await http.GetAsync(baseUrl);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static async Task GotoPrintReady(IPage page, string url, string waitSelector)
	{
		await page.GotoAsync(url, new()
		{
			WaitUntil = WaitUntilState.DOMContentLoaded,
			Timeout = 30_000
		});
		await page.WaitForSelectorAsync(waitSelector, new() { Timeout = 20_000 });
		await page.EvaluateAsync("() => document.fonts.ready");
		await Task.Delay(800);
	}

	private static Task WritePdf(IPage page, string file) =>
		page.PdfAsync(new()
		{
			Path = file,
			Format = "Letter",
			Landscape = true,
			PrintBackground = true,
			DisplayHeaderFooter = false,
			Margin = new()
			{
				Top = "0.28in",
				Bottom = "0.28in",
				Left = "0.3in",
				Right = "0.3in"
			}
		});

	private static async Task<IBrowser> LaunchChromium(IPlaywright playwright)
	{
		try
		{
			return await playwright.Chromium.LaunchAsync(new() { Headless = true });
		}
		catch (PlaywrightException ex) when (ex.Message.Contains("Executable doesn't exist", StringComparison.OrdinalIgnoreCase))
		{
			Console.WriteLine("Installing Playwright Chromium...");
			var code = Microsoft.Playwright.Program.Main(["install", "chromium"]);
			if (code != 0)
			{
				throw new InvalidOperationException("Playwright Chromium install failed.");
			}

			return await playwright.Chromium.LaunchAsync(new() { Headless = true });
		}
	}

	private static void WriteCombined(IReadOnlyList<string> pages, string combinedPath, int gregorianYear)
	{
		using var output = new PdfDocument();
		output.Info.Title = $"Conjunction Calendar {gregorianYear}";
		output.Info.Author = Author;
		foreach (var path in pages)
		{
			if (ImageExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
			{
				AddImagePage(output, path);
			}
			else
			{
				AddPdfPages(output, path);
			}
		}

		output.Save(combinedPath);
	}

	private static void AddPdfPages(PdfDocument output, string path)
	{
		using var input = PdfReader.Open(path, PdfDocumentOpenMode.Import);
		if (input.PageCount != 1)
		{
			Console.Error.WriteLine($"warning: {Path.GetFileName(path)} has {input.PageCount} pages");
		}

		for (var i = 0; i < input.PageCount; i++)
		{
			output.AddPage(input.Pages[i]);
		}
	}

	private static void AddImagePage(PdfDocument output, string path)
	{
		var page = output.AddPage();
		page.Size = PageSize.Letter;
		page.Orientation = PageOrientation.Landscape;
		using var gfx = XGraphics.FromPdfPage(page);
		using var image = XImage.FromFile(path);
		gfx.DrawImage(image, 0, 0, page.Width.Point, page.Height.Point);
	}

	private sealed record Options(int GregorianYear, string OutputDir, string BaseUrl, bool IncludeInserts, string? InsertsDir)
	{
		public static string Usage =>
			$"""
			Print CalendarApp months for one Gregorian year as landscape letter PDFs,
			then append the year summary as the last page.
			CalendarApp must already be running on --base-url.

			Usage:
			  dotnet run --project tools/PrintCalendar -- --GregorianYear 2027
			  dotnet run --project tools/PrintCalendar -- --GregorianYear 2027 --inserts
			  dotnet run --project tools/PrintCalendar -- 2027 --out C:\path

			Options:
			  --GregorianYear, -y   Gregorian year (required). {YearHelper.MinDate.Year}-{YearHelper.MaxDate.Year}.
			  --out, -o             Output folder. Default {DefaultOutputDir}
			  --base-url            CalendarApp URL. Default {DefaultBaseUrl}
			  --inserts             Interleave JPGs from CalendarApp/wwwroot/images/calendar-inserts
			  --inserts-dir         Inserts folder (implies --inserts). Alphabetical file order.
			""";

		public static Options Parse(string[] args)
		{
			int? year = null;
			var outputDir = DefaultOutputDir;
			var baseUrl = DefaultBaseUrl;
			var includeInserts = false;
			string? insertsDir = null;

			for (var i = 0; i < args.Length; i++)
			{
				var arg = args[i];
				switch (arg)
				{
					case "--GregorianYear":
					case "--gregorian-year":
					case "-y":
						year = ReadInt(args, ref i, arg);
						break;
					case "--out":
					case "-o":
						outputDir = ReadValue(args, ref i, arg);
						break;
					case "--base-url":
						baseUrl = ReadValue(args, ref i, arg);
						break;
					case "--inserts":
						includeInserts = true;
						break;
					case "--inserts-dir":
						includeInserts = true;
						insertsDir = ReadValue(args, ref i, arg);
						break;
					default:
						if (arg.StartsWith('-'))
						{
							throw new ArgumentException($"Unknown option: {arg}");
						}

						if (year is not null)
						{
							throw new ArgumentException($"Unexpected argument: {arg}");
						}

						if (!int.TryParse(arg, out var positional) || positional < 1)
						{
							throw new ArgumentException($"GregorianYear must be an integer, not '{arg}'.");
						}

						year = positional;
						break;
				}
			}

			if (year is null)
			{
				throw new ArgumentException("GregorianYear is required.");
			}

			return new Options(year.Value, outputDir, baseUrl.TrimEnd('/'), includeInserts, insertsDir);
		}

		private static string ReadValue(string[] args, ref int i, string option)
		{
			if (i + 1 >= args.Length)
			{
				throw new ArgumentException($"{option} needs a value.");
			}

			return args[++i];
		}

		private static int ReadInt(string[] args, ref int i, string option)
		{
			var value = ReadValue(args, ref i, option);
			if (!int.TryParse(value, out var parsed) || parsed < 1)
			{
				throw new ArgumentException($"{option} must be an integer, not '{value}'.");
			}

			return parsed;
		}
	}
}
