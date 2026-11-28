using System.IO;
using Cpp2IlInjected;
using MaterialUI;
using UnityEngine;

[Token(Token = "0x20000FD")]
public static class HNJJJFEALBF
{
	[Token(Token = "0x4000A77")]
	public static int AJJMNMJOPOH;

	[Token(Token = "0x4000A78")]
	public const string KEJOKHAHNIL = "Assets/MaterialUI/Fonts/Resources/Material Design Icons";

	[Token(Token = "0x4000A79")]
	public const string IAIODLGHFHO = "MaterialUI Icons";

	[Token(Token = "0x4000A7A")]
	public const string BGMLJCEHEBG = "Material Design Icons";

	[Token(Token = "0x4000A7B")]
	private const string NBGHJDBABEK = "PREF_FONT_ICON_DESTINATION_FOLDER";

	[Token(Token = "0x170002ED")]
	public static string NJECPBFCKEG
	{
		[Token(Token = "0x600273A")]
		[Address(RVA = "0x7EF03C", Offset = "0x7EF03C", VA = "0x7EF03C")]
		get
		{
			//IL_0009: Expected Obj, but got I4
			//IL_0009: Expected Obj, but got I4
			//IL_0011: Expected Obj, but got I4
			int num = 0;
			string text = PlayerPrefs.GetString((string)num, (string)num);
			return (string)num + text;
		}
		[Token(Token = "0x600273B")]
		[Address(RVA = "0x7EF0C7", Offset = "0x7EF0C7", VA = "0x7EF0C7")]
		set
		{
			int num = 0;
			PlayerPrefs.Save();
		}
	}

	[Token(Token = "0x600273C")]
	[Address(RVA = "0x7EF124", Offset = "0x7EF124", VA = "0x7EF124")]
	private static bool LEEEMMJKJOO()
	{
		//IL_0016: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		int num = 0;
		string dataPath = Application.dataPath;
		string text = NJECPBFCKEG;
		string text2 = (string)num + dataPath + text;
		return Directory.Exists((string)num);
	}

	[Token(Token = "0x600273D")]
	[Address(RVA = "0x7EF1CC", Offset = "0x7EF1CC", VA = "0x7EF1CC")]
	private static string[] KAINJELDKGC(string HIFLCKAGKNN)
	{
		while (!LEEEMMJKJOO())
		{
		}
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600273E")]
	[Address(RVA = "0x7EF23B", Offset = "0x7EF23B", VA = "0x7EF23B")]
	public static string[] FAFKMFAPNAL()
	{
		//IL_0016: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		int num = 0;
		string dataPath = Application.dataPath;
		string text = NJECPBFCKEG;
		string text2 = (string)num + dataPath + text;
		string[] array = KAINJELDKGC((string)num);
		if (array == null)
		{
		}
		if (array == null)
		{
		}
		int num2 = 0;
		if (array.Length == 0)
		{
			int num3 = 0;
		}
		int num4 = 0;
		if (array.Length <= 1)
		{
			int num5 = 0;
		}
		array[2] = (string)(object)array;
		if (array == null)
		{
		}
		int num6 = 0;
		int num7 = 0;
		string text3 = default;
		if (text3 == null)
		{
		}
		int num8 = 0;
		int num9 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600273F")]
	[Address(RVA = "0x7EF535", Offset = "0x7EF535", VA = "0x7EF535")]
	public static bool OILJFMGJMJN(string ILBIEIFHDCK)
	{
		int num = 0;
		bool result = default;
		return result;
	}

	[Token(Token = "0x6002740")]
	[Address(RVA = "0x7EF5AD", Offset = "0x7EF5AD", VA = "0x7EF5AD")]
	public static bool AGIIDCOAKNO(string ILBIEIFHDCK)
	{
		int num = 0;
		bool result = default;
		return result;
	}

	[Token(Token = "0x6002741")]
	[Address(RVA = "0x7EF625", Offset = "0x7EF625", VA = "0x7EF625")]
	public static Font EBAJALGIKIJ(string DBELFMLGKPM)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002742")]
	[Address(RVA = "0x7EF6B1", Offset = "0x7EF6B1", VA = "0x7EF6B1")]
	public static VectorImageSet FJPPHMIONNA(string DBELFMLGKPM)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002743")]
	[Address(RVA = "0x7EF772", Offset = "0x7EF772", VA = "0x7EF772")]
	public static string KPLCFOCDLGC(string DBELFMLGKPM, string DIBDKMHDOAM = "*")
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002744")]
	[Address(RVA = "0x7EFC81", Offset = "0x7EFC81", VA = "0x7EFC81")]
	public static string FPGFNLCOAOM(string OBMBDFOPOKM, string DIBDKMHDOAM = "*")
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
