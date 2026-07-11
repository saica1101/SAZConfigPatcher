using SAZConfigPatcher.Core;
using System.Globalization;

var tests = new (string Name, Action Body)[]
{
	("Player.txtは指定3項目だけを書き換える", PlayerTextPatchesTargetValuesOnly),
	("display.cfgは解像度2項目だけを書き換える", DisplayConfigPatchesTargetValuesOnly),
	("CRLF行末のPlayer.txtも書き換える", PlayerTextPatchesCrLfLines),
	("CRLF行末のdisplay.cfgも書き換える", DisplayConfigPatchesCrLfLines),
	("libraryfolders.vdfからSAZ候補パスを作る", LibraryFoldersBuildsCandidatePaths),
	("SAZフォルダ内の2ファイルを書き換える", InstallDirectoryPatchesFiles),
	("対話的な起動では終了前に待機する", InteractiveConsoleWaitsBeforeExit),
	("リダイレクト実行では終了前に待機しない", RedirectedConsoleDoesNotWait),
	("日本語カルチャでは日本語メッセージを使う", JapaneseCultureUsesJapaneseMessages),
	("日本語以外のカルチャでは英語メッセージを使う", NonJapaneseCultureUsesEnglishMessages),
	("既知エラー詳細をカルチャに応じて表示する", KnownFailureDetailsUseCulture),
	("メインメニューの選択を解釈する", MainMenuParsesSelections),
	("サポート用システム情報テキストを整形する", SystemInfoSupportTextIsFormatted),
	("日本語メッセージにメニューと案内文を含める", JapaneseMessagesIncludeMenuText),
	("英語メッセージにメニューと案内文を含める", EnglishMessagesIncludeMenuText),
};

var failedCount = 0;

foreach (var test in tests)
{
	try
	{
		test.Body();
		Console.WriteLine($"PASS {test.Name}");
	}
	catch (Exception ex)
	{
		failedCount++;
		Console.WriteLine($"FAIL {test.Name}");
		Console.WriteLine(ex.Message);
	}
}

if (failedCount > 0)
{
	return 1;
}

Console.WriteLine("All tests passed.");
return 0;

void PlayerTextPatchesTargetValuesOnly()
{
	const string input = """
	[AutoOptionSetting]
	LODLight = 2
	VSyncOnFlip = 0
	AntiAliasingType = 0
	DisPlayMode = 1
	Brightness = 30
	LODShadows = 1
	ModelNewOldLevel = 1
	ScreenWidth 	= 2560
	ScreenHeight 	= 1440
	MaxFPS= 144
	FirstRun= 0

	[Language]
	TextLanguage = "jp"
	""";

	const string expected = """
	[AutoOptionSetting]
	LODLight = 2
	VSyncOnFlip = 0
	AntiAliasingType = 0
	DisPlayMode = 0
	Brightness = 30
	LODShadows = 1
	ModelNewOldLevel = 1
	ScreenWidth 	= 800
	ScreenHeight 	= 600
	MaxFPS= 144
	FirstRun= 0

	[Language]
	TextLanguage = "jp"
	""";

	var actual = ConfigPatcher.PatchPlayerText(input);

	AssertEqual(expected, actual);
}

void DisplayConfigPatchesTargetValuesOnly()
{
	const string input = """
	"LODWorldShadows" "2"
	"screenwidth" "2560"
	"screenHeight" "1440"
	"VSyncOnFlip" "0"
	"AntiAliasing" "0"
	""";

	const string expected = """
	"LODWorldShadows" "2"
	"screenwidth" "800"
	"screenHeight" "600"
	"VSyncOnFlip" "0"
	"AntiAliasing" "0"
	""";

	var actual = ConfigPatcher.PatchDisplayConfig(input);

	AssertEqual(expected, actual);
}

void PlayerTextPatchesCrLfLines()
{
	var input = string.Join(
		"\r\n",
		[
			"[AutoOptionSetting]",
			"DisPlayMode = 1",
			"ScreenWidth \t= 1920",
			"ScreenHeight \t= 1080",
			"",
			"[Language]",
			"TextLanguage = \"jp\"",
			""
		]);
	var expected = string.Join(
		"\r\n",
		[
			"[AutoOptionSetting]",
			"DisPlayMode = 0",
			"ScreenWidth \t= 800",
			"ScreenHeight \t= 600",
			"",
			"[Language]",
			"TextLanguage = \"jp\"",
			""
		]);

	var actual = ConfigPatcher.PatchPlayerText(input);

	AssertEqual(expected, actual);
}

void DisplayConfigPatchesCrLfLines()
{
	var input = string.Join(
		"\r\n",
		[
			"\"screenwidth\" \"1920\"",
			"\"screenheight\" \"1080\"",
			""
		]);
	var expected = string.Join(
		"\r\n",
		[
			"\"screenwidth\" \"800\"",
			"\"screenheight\" \"600\"",
			""
		]);

	var actual = ConfigPatcher.PatchDisplayConfig(input);

	AssertEqual(expected, actual);
}

void LibraryFoldersBuildsCandidatePaths()
{
	var steamRoot = Path.Combine("C:", "Program Files (x86)", "Steam");

	const string vdf = """
	"libraryfolders"
	{
		"0"
		{
			"path"		"C:\\Program Files (x86)\\Steam"
		}
		"1"
		{
			"path"		"D:\\SteamLibrary"
		}
	}
	""";

	var candidates = SazFolderFinder.BuildCandidateInstallPaths(steamRoot, vdf);

	AssertSequenceEqual(
		[
			Path.Combine(
				"C:\\Program Files (x86)\\Steam",
				"steamapps",
				"common",
				"SuddenAttackZeroPoint_Playtest"),
			Path.Combine(
				"D:\\SteamLibrary",
				"steamapps",
				"common",
				"SuddenAttackZeroPoint_Playtest")
		],
		candidates);
}

void InstallDirectoryPatchesFiles()
{
	var installDirectory = Path.Combine(
		Path.GetTempPath(),
		$"saz-config-patcher-test-{Guid.NewGuid():N}");

	try
	{
		var profilesDirectory = Path.Combine(installDirectory, "Profiles");
		Directory.CreateDirectory(profilesDirectory);

		var displayPath = Path.Combine(installDirectory, "display.cfg");
		var playerPath = Path.Combine(profilesDirectory, "Player.txt");

		File.WriteAllText(
			displayPath,
			"""
			"LODWorldShadows" "2"
			"screenwidth" "3840"
			"screenheight" "2160"
			""");
		File.WriteAllText(
			playerPath,
			"""
			[AutoOptionSetting]
			DisPlayMode = 1
			ScreenWidth 	= 3840
			ScreenHeight 	= 2160

			[Language]
			TextLanguage = "jp"
			""");

		SazConfigFilePatcher.PatchInstallDirectory(installDirectory);

		AssertEqual(
			"""
			"LODWorldShadows" "2"
			"screenwidth" "800"
			"screenheight" "600"
			""",
			File.ReadAllText(displayPath));
		AssertEqual(
			"""
			[AutoOptionSetting]
			DisPlayMode = 0
			ScreenWidth 	= 800
			ScreenHeight 	= 600

			[Language]
			TextLanguage = "jp"
			""",
			File.ReadAllText(playerPath));
	}
	finally
	{
		if (Directory.Exists(installDirectory))
		{
			Directory.Delete(installDirectory, recursive: true);
		}
	}
}

void InteractiveConsoleWaitsBeforeExit()
{
	var shouldWait = ConsoleExitPause.ShouldWaitForKey(
		isInputRedirected: false);

	AssertBoolEqual(true, shouldWait);
}

void RedirectedConsoleDoesNotWait()
{
	var shouldWait = ConsoleExitPause.ShouldWaitForKey(
		isInputRedirected: true);

	AssertBoolEqual(false, shouldWait);
}

void JapaneseCultureUsesJapaneseMessages()
{
	var messages = LocalizedMessages.ForCulture(
		CultureInfo.GetCultureInfo("ja-JP"));

	AssertEqual("SAZ設定変更ツール", messages.Title);
	AssertEqual(
		"Enterキーを押すとメインメニューに戻ります...",
		messages.PressEnterToReturn);
}

void NonJapaneseCultureUsesEnglishMessages()
{
	var englishMessages = LocalizedMessages.ForCulture(
		CultureInfo.GetCultureInfo("en-US"));
	var frenchMessages = LocalizedMessages.ForCulture(
		CultureInfo.GetCultureInfo("fr-FR"));

	AssertEqual("SAZ Config Patcher", englishMessages.Title);
	AssertEqual(
		"Press Enter to return to the main menu...",
		englishMessages.PressEnterToReturn);
	AssertEqual("SAZ Config Patcher", frenchMessages.Title);
}

void KnownFailureDetailsUseCulture()
{
	var messages = LocalizedMessages.ForCulture(
		CultureInfo.GetCultureInfo("en-US"));
	var exception = new SazConfigException(
		SazConfigErrorCode.DisplayConfigMissing,
		"C:\\SAZ\\display.cfg");

	AssertEqual(
		"Required config file was not found: C:\\SAZ\\display.cfg",
		messages.GetFailureDetail(exception));
}

void MainMenuParsesSelections()
{
	AssertMenuActionEqual(MainMenuAction.PatchFiles, MainMenu.ParseSelection("1"));
	AssertMenuActionEqual(MainMenuAction.SystemInfo, MainMenu.ParseSelection("2"));
	AssertMenuActionEqual(MainMenuAction.Exit, MainMenu.ParseSelection("0"));
	AssertMenuActionEqual(MainMenuAction.Invalid, MainMenu.ParseSelection("x"));
}

void SystemInfoSupportTextIsFormatted()
{
	var info = new SystemInfo(
		OperatingSystem: "Windows 11 Pro",
		Cpu: "AMD Ryzen 7",
		Gpu: "NVIDIA GeForce RTX",
		Ram: "32.0 GB",
		Resolution: "2560 x 1440");

	var actual = SystemInfoFormatter.FormatSupportText(info);
	var expected = string.Join(
		Environment.NewLine,
		[
			"* In-Game Nickname : ",
			"* 17-digit Steam ID : ",
			"* PC Specs :",
			"  * OS : Windows 11 Pro",
			"  * CPU : AMD Ryzen 7",
			"  * GPU : NVIDIA GeForce RTX",
			"  * RAM : 32.0 GB",
			"  * Resolution : 2560 x 1440"
		]);

	AssertEqual(expected, actual);
}

void JapaneseMessagesIncludeMenuText()
{
	var messages = LocalizedMessages.ForCulture(
		CultureInfo.GetCultureInfo("ja-JP"));

	AssertEqual("メインメニュー", messages.MainMenuTitle);
	AssertEqual("1. ファイルの自動書き換えを行う", messages.MenuPatchFiles);
	AssertEqual(
		"SAZ運営へサポートを要請する際に利用してください。",
		messages.SystemInfoSupportNotice);
}

void EnglishMessagesIncludeMenuText()
{
	var messages = LocalizedMessages.ForCulture(
		CultureInfo.GetCultureInfo("en-US"));

	AssertEqual("Main Menu", messages.MainMenuTitle);
	AssertEqual("1. Automatically update config files", messages.MenuPatchFiles);
	AssertEqual(
		"Use this information when requesting support from SAZ operations.",
		messages.SystemInfoSupportNotice);
}

void AssertEqual(string expected, string actual)
{
	if (expected == actual)
	{
		return;
	}

	throw new InvalidOperationException($"""
	Expected:
	{expected}

	Actual:
	{actual}
	""");
}

void AssertMenuActionEqual(MainMenuAction expected, MainMenuAction actual)
{
	if (expected == actual)
	{
		return;
	}

	throw new InvalidOperationException(
		$"Expected: {expected}{Environment.NewLine}Actual: {actual}");
}

void AssertBoolEqual(bool expected, bool actual)
{
	if (expected == actual)
	{
		return;
	}

	throw new InvalidOperationException(
		$"Expected: {expected}{Environment.NewLine}Actual: {actual}");
}

void AssertSequenceEqual(
	IReadOnlyList<string> expected,
	IReadOnlyList<string> actual)
{
	if (expected.SequenceEqual(actual, StringComparer.OrdinalIgnoreCase))
	{
		return;
	}

	throw new InvalidOperationException($"""
	Expected:
	{string.Join(Environment.NewLine, expected)}

	Actual:
	{string.Join(Environment.NewLine, actual)}
	""");
}
