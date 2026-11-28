using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SimpleFileBrowser;

[Token(Token = "0x2000177")]
public class FileBrowser : MonoBehaviour, IListViewAdapter
{
	[Token(Token = "0x2000178")]
	public enum Permission
	{
		[Token(Token = "0x4000DFB")]
		Denied,
		[Token(Token = "0x4000DFC")]
		Granted,
		[Token(Token = "0x4000DFD")]
		ShouldAsk
	}

	[Serializable]
	[Token(Token = "0x2000179")]
	private struct FiletypeIcon
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000DFE")]
		public string extension;

		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000DFF")]
		public Sprite icon;
	}

	[Serializable]
	[Token(Token = "0x200017A")]
	private struct QuickLink
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E00")]
		public Environment.SpecialFolder target;

		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000E01")]
		public string name;

		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E02")]
		public Sprite icon;
	}

	[Token(Token = "0x200017B")]
	public class Filter
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E03")]
		public readonly string name;

		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000E04")]
		public readonly HashSet<string> extensions;

		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E05")]
		public readonly string defaultExtension;

		[Token(Token = "0x6003D5E")]
		[Address(RVA = "0x94D9A9", Offset = "0x94D9A9", VA = "0x94D9A9")]
		internal Filter(string name)
		{
			int num = 0;
		}

		[Token(Token = "0x6003D5F")]
		[Address(RVA = "0x94D9E4", Offset = "0x94D9E4", VA = "0x94D9E4")]
		public Filter(string name, string extension)
		{
			int num = 0;
		}

		[Token(Token = "0x6003D60")]
		[Address(RVA = "0x94DAB3", Offset = "0x94DAB3", VA = "0x94DAB3")]
		public Filter(string name, params string[] extensions)
		{
			int num = 0;
			num++;
			if (num < (nint)extensions)
			{
				if ((nint)extensions <= num)
				{
					int num2 = 0;
				}
				if (name == null)
				{
				}
				string text = default;
				if (text != null && text == null)
				{
					int num3 = 0;
				}
				int num4 = 0;
			}
			int num5 = 0;
		}

		[Token(Token = "0x6003D61")]
		[Address(RVA = "0x94DC1D", Offset = "0x94DC1D", VA = "0x94DC1D", Slot = "3")]
		public override string ToString()
		{
			//IL_000f: Expected Obj, but got I4
			//IL_0023: Expected Obj, but got I4
			//IL_0033: Expected Obj, but got I4
			string text2 = default;
			while (true)
			{
				int num = 0;
				int num2 = 0;
				if (this == null)
				{
					break;
				}
				string text = (string)0 + text2;
				if (this != null)
				{
				}
				if (0 > 0)
				{
					if (false)
					{
					}
					string text3 = (string)0 + text;
					if (false)
					{
						int num3 = 0;
					}
					return (string)0 + text;
				}
			}
			string result = default;
			return result;
		}
	}

	[Token(Token = "0x200017C")]
	public delegate void OnSuccess(string path);

	[Token(Token = "0x200017D")]
	public delegate void OnCancel();

	[Token(Token = "0x4000DBD")]
	private const string ALL_FILES_FILTER_TEXT = "All Files (.*)";

	[Token(Token = "0x4000DBE")]
	private const string FOLDERS_FILTER_TEXT = "Folders";

	[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000DBF")]
	private string DEFAULT_PATH;

	[Token(Token = "0x4000DC3")]
	private static bool m_askPermissions;

	[Token(Token = "0x4000DC4")]
	private static bool m_singleClickMode;

	[Token(Token = "0x4000DC5")]
	private static FileBrowser m_instance;

	[Token(Token = "0x4000DC6")]
	private static AndroidJavaClass m_ajc;

	[Token(Token = "0x4000DC7")]
	private static AndroidJavaObject m_context;

	[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DC8")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	private FileBrowserItem itemPrefab;

	[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000DC9")]
	[SerializeField]
	private FileBrowserQuickLink quickLinkPrefab;

	[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DCA")]
	private List<FileSystemInfo> allItems;

	[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000DCB")]
	private List<FileSystemInfo> validItems;

	[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DCC")]
	[SerializeField]
	private Text titleText;

	[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000DCD")]
	[SerializeField]
	private InputField pathInputField;

	[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DCE")]
	[SerializeField]
	private InputField searchInputField;

	[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000DCF")]
	[SerializeField]
	private RectTransform quickLinksContainer;

	[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DD0")]
	[SerializeField]
	private RectTransform filesContainer;

	[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000DD1")]
	[SerializeField]
	private ScrollRect filesScrollRect;

	[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000DD2")]
	[SerializeField]
	private RecycledListView listView;

	[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000DD3")]
	[SerializeField]
	private InputField filenameInputField;

	[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000DD4")]
	[SerializeField]
	private Image filenameImage;

	[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000DD5")]
	[SerializeField]
	private Dropdown filtersDropdown;

	[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000DD6")]
	[SerializeField]
	private RectTransform filtersDropdownContainer;

	[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000DD7")]
	[SerializeField]
	private Text filterItemTemplate;

	[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000DD8")]
	[SerializeField]
	private Toggle showHiddenFilesToggle;

	[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000DD9")]
	[SerializeField]
	private Text submitButtonText;

	[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000DDA")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	private Sprite folderIcon;

	[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000DDB")]
	[SerializeField]
	private Sprite driveIcon;

	[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000DDC")]
	[SerializeField]
	private Sprite defaultIcon;

	[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000DDD")]
	[SerializeField]
	private FiletypeIcon[] filetypeIcons;

	[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000DDE")]
	private Dictionary<string, Sprite> filetypeToIcon;

	[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000DDF")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	public Color normalFileColor;

	[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000DE0")]
	public Color hoveredFileColor;

	[Cpp2IlInjected.FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000DE1")]
	public Color selectedFileColor;

	[Cpp2IlInjected.FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000DE2")]
	public Color wrongFilenameColor;

	[Cpp2IlInjected.FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000DE3")]
	public int minWidth;

	[Cpp2IlInjected.FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000DE4")]
	public int minHeight;

	[Cpp2IlInjected.FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000DE5")]
	[SerializeField]
	private string[] excludeExtensions;

	[Cpp2IlInjected.FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000DE6")]
	[SerializeField]
	private QuickLink[] quickLinks;

	[Cpp2IlInjected.FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000DE7")]
	private HashSet<string> excludedExtensionsSet;

	[Cpp2IlInjected.FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000DE8")]
	private HashSet<string> addedQuickLinksSet;

	[Cpp2IlInjected.FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000DE9")]
	[SerializeField]
	private bool generateQuickLinksForDrives;

	[Cpp2IlInjected.FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000DEA")]
	private FileAttributes ignoredFileAttributes;

	[Cpp2IlInjected.FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x4000DEB")]
	private List<Filter> filters;

	[Cpp2IlInjected.FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000DEC")]
	private Filter allFilesFilter;

	[Cpp2IlInjected.FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000DED")]
	private bool showAllFilesFilter;

	[Cpp2IlInjected.FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000DEE")]
	private int currentPathIndex;

	[Cpp2IlInjected.FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x4000DEF")]
	private List<string> pathsFollowed;

	[Cpp2IlInjected.FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000DF0")]
	private PointerEventData nullPointerEventData;

	[Cpp2IlInjected.FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x4000DF1")]
	private string m_currentPath;

	[Cpp2IlInjected.FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000DF2")]
	private string m_searchString;

	[Cpp2IlInjected.FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x4000DF3")]
	private int m_selectedFilePosition;

	[Cpp2IlInjected.FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000DF4")]
	private FileBrowserItem m_selectedFile;

	[Cpp2IlInjected.FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x4000DF5")]
	private bool m_acceptNonExistingFilename;

	[Cpp2IlInjected.FieldOffset(Offset = "0xF5")]
	[Token(Token = "0x4000DF6")]
	private bool m_folderSelectMode;

	[Cpp2IlInjected.FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000DF7")]
	private OnSuccess onSuccess;

	[Cpp2IlInjected.FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x4000DF8")]
	private OnCancel onCancel;

	[Token(Token = "0x17000438")]
	public static bool IsOpen
	{
		[Token(Token = "0x6003D10")]
		[Address(RVA = "0x947762", Offset = "0x947762", VA = "0x947762")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D11")]
		[Address(RVA = "0x9477BF", Offset = "0x9477BF", VA = "0x9477BF")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000439")]
	public static bool Success
	{
		[Token(Token = "0x6003D12")]
		[Address(RVA = "0x947823", Offset = "0x947823", VA = "0x947823")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D13")]
		[Address(RVA = "0x947881", Offset = "0x947881", VA = "0x947881")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700043A")]
	public static string Result
	{
		[Token(Token = "0x6003D14")]
		[Address(RVA = "0x9478E6", Offset = "0x9478E6", VA = "0x9478E6")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D15")]
		[Address(RVA = "0x947943", Offset = "0x947943", VA = "0x947943")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700043B")]
	public static bool AskPermissions
	{
		[Token(Token = "0x6003D16")]
		[Address(RVA = "0x9479A8", Offset = "0x9479A8", VA = "0x9479A8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D17")]
		[Address(RVA = "0x947A06", Offset = "0x947A06", VA = "0x947A06")]
		set
		{
		}
	}

	[Token(Token = "0x1700043C")]
	public static bool SingleClickMode
	{
		[Token(Token = "0x6003D18")]
		[Address(RVA = "0x947A6B", Offset = "0x947A6B", VA = "0x947A6B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D19")]
		[Address(RVA = "0x947AC9", Offset = "0x947AC9", VA = "0x947AC9")]
		set
		{
		}
	}

	[Token(Token = "0x1700043D")]
	private static FileBrowser Instance
	{
		[Token(Token = "0x6003D1A")]
		[Address(RVA = "0x947B2E", Offset = "0x947B2E", VA = "0x947B2E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700043E")]
	private static AndroidJavaClass AJC
	{
		[Token(Token = "0x6003D1B")]
		[Address(RVA = "0x947D17", Offset = "0x947D17", VA = "0x947D17")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700043F")]
	private static AndroidJavaObject Context
	{
		[Token(Token = "0x6003D1C")]
		[Address(RVA = "0x947DEB", Offset = "0x947DEB", VA = "0x947DEB")]
		get
		{
			int num2;
			do
			{
				int num = 0;
				num2 = 0;
				int num3 = 0;
				num3++;
			}
			while (num2 == 0);
			int num4 = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000440")]
	private string CurrentPath
	{
		[Token(Token = "0x6003D1D")]
		[Address(RVA = "0x947FBF", Offset = "0x947FBF", VA = "0x947FBF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D1E")]
		[Address(RVA = "0x947FCA", Offset = "0x947FCA", VA = "0x947FCA")]
		set
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000441")]
	private string SearchString
	{
		[Token(Token = "0x6003D1F")]
		[Address(RVA = "0x948DF1", Offset = "0x948DF1", VA = "0x948DF1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D20")]
		[Address(RVA = "0x948DFC", Offset = "0x948DFC", VA = "0x948DFC")]
		set
		{
			int num = 0;
			bool flag = default;
			if (flag)
			{
				int num2 = 0;
			}
		}
	}

	[Token(Token = "0x17000442")]
	public int SelectedFilePosition
	{
		[Token(Token = "0x6003D21")]
		[Address(RVA = "0x948EB8", Offset = "0x948EB8", VA = "0x948EB8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000443")]
	private FileBrowserItem SelectedFile
	{
		[Token(Token = "0x6003D22")]
		[Address(RVA = "0x948EC3", Offset = "0x948EC3", VA = "0x948EC3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D23")]
		[Address(RVA = "0x948ECE", Offset = "0x948ECE", VA = "0x948ECE")]
		set
		{
			int num = 0;
			bool flag = default;
			if (flag)
			{
				int num2 = 0;
				bool flag2 = default;
				if (!flag2)
				{
				}
			}
			int num3 = 0;
			bool flag3 = default;
			if (flag3)
			{
			}
			bool flag4 = default;
			if (!flag4)
			{
				int num4 = 0;
			}
			string text = default;
			if (text != null)
			{
			}
		}
	}

	[Token(Token = "0x17000444")]
	private bool AcceptNonExistingFilename
	{
		[Token(Token = "0x6003D24")]
		[Address(RVA = "0x949131", Offset = "0x949131", VA = "0x949131")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D25")]
		[Address(RVA = "0x94913D", Offset = "0x94913D", VA = "0x94913D")]
		set
		{
		}
	}

	[Token(Token = "0x17000445")]
	private bool FolderSelectMode
	{
		[Token(Token = "0x6003D26")]
		[Address(RVA = "0x94914C", Offset = "0x94914C", VA = "0x94914C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D27")]
		[Address(RVA = "0x949158", Offset = "0x949158", VA = "0x949158")]
		set
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000446")]
	private string Title
	{
		[Token(Token = "0x6003D28")]
		[Address(RVA = "0x94935F", Offset = "0x94935F", VA = "0x94935F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D29")]
		[Address(RVA = "0x9493A2", Offset = "0x9493A2", VA = "0x9493A2")]
		set
		{
		}
	}

	[Token(Token = "0x17000447")]
	private string SubmitButtonText
	{
		[Token(Token = "0x6003D2A")]
		[Address(RVA = "0x9493E7", Offset = "0x9493E7", VA = "0x9493E7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D2B")]
		[Address(RVA = "0x94942A", Offset = "0x94942A", VA = "0x94942A")]
		set
		{
		}
	}

	[Token(Token = "0x17000448")]
	public OnItemClickedHandler OnItemClicked
	{
		[Token(Token = "0x6003D2E")]
		[Address(RVA = "0x949F6D", Offset = "0x949F6D", VA = "0x949F6D", Slot = "4")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
		[Token(Token = "0x6003D2F")]
		[Address(RVA = "0x949F70", Offset = "0x949F70", VA = "0x949F70", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x17000449")]
	public int Count
	{
		[Token(Token = "0x6003D30")]
		[Address(RVA = "0x949F71", Offset = "0x949F71", VA = "0x949F71", Slot = "6")]
		get
		{
			int result = default;
			return result;
		}
	}

	[Token(Token = "0x1700044A")]
	public float ItemHeight
	{
		[Token(Token = "0x6003D31")]
		[Address(RVA = "0x949FD4", Offset = "0x949FD4", VA = "0x949FD4", Slot = "7")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D32")]
		[Address(RVA = "0x9497E9", Offset = "0x9497E9", VA = "0x9497E9")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x6003D0F")]
	[Address(RVA = "0x947499", Offset = "0x947499", VA = "0x947499")]
	public FileBrowser()
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x6003D2C")]
	[Address(RVA = "0x94946F", Offset = "0x94946F", VA = "0x94946F")]
	private void Awake()
	{
		Transform transform = default;
		if ((object)transform != null)
		{
			int num = 0;
		}
		int num2 = 0;
		if ((object)transform != null)
		{
			int num3 = 0;
		}
		int num4 = 0;
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		int num5 = 0;
		int num6 = 0;
		Delegate obj = default;
		if (obj != null)
		{
			int num7 = 0;
			int num8 = 0;
		}
		if (false)
		{
		}
	}

	[Token(Token = "0x6003D2D")]
	[Address(RVA = "0x949F3F", Offset = "0x949F3F", VA = "0x949F3F")]
	private void OnApplicationFocus(bool focus)
	{
	}

	[Token(Token = "0x6003D33")]
	[Address(RVA = "0x949FDF", Offset = "0x949FDF", VA = "0x949FDF", Slot = "8")]
	public ListItem CreateItem()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D34")]
	[Address(RVA = "0x94A088", Offset = "0x94A088", VA = "0x94A088", Slot = "9")]
	public void SetItemContent(ListItem item)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D35")]
	[Address(RVA = "0x9497FC", Offset = "0x9497FC", VA = "0x9497FC")]
	private void InitializeFiletypeIcons()
	{
		int num = 0;
		num++;
		int num2 = 0;
	}

	[Token(Token = "0x6003D36")]
	[Address(RVA = "0x949B22", Offset = "0x949B22", VA = "0x949B22")]
	private void InitializeQuickLinks()
	{
		int num = 0;
		AndroidJavaClass aJC = AJC;
		int num2 = 0;
		if (aJC == null)
		{
		}
		int num3 = default;
		string[] array = default;
		if (num3 > 0)
		{
			int num4 = 0;
			int num5 = 0;
			num5++;
			int num6 = 0;
			num6++;
			if (array == null)
			{
			}
			int length = array.Length;
			if (num6 < length)
			{
				if (num4 == 1)
				{
					if (length <= num6)
					{
						int num7 = 0;
					}
					string text = array[num6];
				}
				ulong num8 = default;
				if (num8 == 1)
				{
				}
				int num9 = 0;
				num9++;
				if (array == null)
				{
				}
				if (array.Length <= num6)
				{
					int num10 = 0;
				}
				string text2 = array[num6];
			}
		}
		int num11 = 0;
		if (array != null)
		{
		}
	}

	[Token(Token = "0x6003D37")]
	[Address(RVA = "0x94A607", Offset = "0x94A607", VA = "0x94A607")]
	public void OnBackButtonPressed()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D38")]
	[Address(RVA = "0x94A692", Offset = "0x94A692", VA = "0x94A692")]
	public void OnForwardButtonPressed()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D39")]
	[Address(RVA = "0x94A74E", Offset = "0x94A74E", VA = "0x94A74E")]
	public void OnUpButtonPressed()
	{
		//IL_0006: Expected Obj, but got I4
		if (Directory.GetParent((string)0) == null)
		{
		}
	}

	[Token(Token = "0x6003D3A")]
	[Address(RVA = "0x94A7A2", Offset = "0x94A7A2", VA = "0x94A7A2")]
	public void OnSubmitButtonClicked()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D3B")]
	[Address(RVA = "0x94AB84", Offset = "0x94AB84", VA = "0x94AB84")]
	public void OnCancelButtonClicked()
	{
	}

	[Token(Token = "0x6003D3C")]
	[Address(RVA = "0x94AAD9", Offset = "0x94AAD9", VA = "0x94AAD9")]
	private void OnOperationSuccessful(string path)
	{
		Success = false;
		int num = 0;
	}

	[Token(Token = "0x6003D3D")]
	[Address(RVA = "0x94ABAA", Offset = "0x94ABAA", VA = "0x94ABAA")]
	private void OnOperationCanceled(bool invokeCancelCallback)
	{
		int num = 0;
		Success = false;
	}

	[Token(Token = "0x6003D3E")]
	[Address(RVA = "0x94AD22", Offset = "0x94AD22", VA = "0x94AD22")]
	public void OnPathChanged(string newPath)
	{
	}

	[Token(Token = "0x6003D3F")]
	[Address(RVA = "0x94AD4A", Offset = "0x94AD4A", VA = "0x94AD4A")]
	public void OnSearchStringChanged(string newSearchString)
	{
	}

	[Token(Token = "0x6003D40")]
	[Address(RVA = "0x94AD72", Offset = "0x94AD72", VA = "0x94AD72")]
	public void OnFilterChanged()
	{
	}

	[Token(Token = "0x6003D41")]
	[Address(RVA = "0x94AD98", Offset = "0x94AD98", VA = "0x94AD98")]
	public void OnShowHiddenFilesToggleChanged()
	{
	}

	[Token(Token = "0x6003D42")]
	[Address(RVA = "0x94ADBE", Offset = "0x94ADBE", VA = "0x94ADBE")]
	public void OnQuickLinkSelected(FileBrowserQuickLink quickLink)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
	}

	[Token(Token = "0x6003D43")]
	[Address(RVA = "0x94AE9C", Offset = "0x94AE9C", VA = "0x94AE9C")]
	public void OnItemSelected(FileBrowserItem item)
	{
	}

	[Token(Token = "0x6003D44")]
	[Address(RVA = "0x94AEC4", Offset = "0x94AEC4", VA = "0x94AEC4")]
	public void OnItemOpened(FileBrowserItem item)
	{
		//IL_000d: Expected Obj, but got I4
		//IL_0015: Expected Obj, but got I4
		bool flag = default;
		if (flag)
		{
			int num = 0;
			string text2 = default;
			string text = Path.Combine((string)num, text2);
			BHOHBCCAIAD.KJGGMMPECLK((string)num, text2);
		}
	}

	[Token(Token = "0x6003D45")]
	[Address(RVA = "0x94AFE8", Offset = "0x94AFE8", VA = "0x94AFE8")]
	public char OnValidateFilenameInput(string text, int charIndex, char addedChar)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D46")]
	[Address(RVA = "0x94B018", Offset = "0x94B018", VA = "0x94B018")]
	public void Show(string initialPath)
	{
		if (AskPermissions)
		{
			Permission permission = RequestPermission();
		}
		int num = 0;
		Color white = Color.white;
		IsOpen = false;
		int num2 = 0;
		Success = false;
		GameObject gameObject = default;
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6003D47")]
	[Address(RVA = "0x94AC50", Offset = "0x94AC50", VA = "0x94AC50")]
	public void Hide()
	{
		IsOpen = false;
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x6003D48")]
	[Address(RVA = "0x94860D", Offset = "0x94860D", VA = "0x94860D")]
	public void RefreshFiles(bool pathChanged)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D49")]
	[Address(RVA = "0x94A39A", Offset = "0x94A39A", VA = "0x94A39A")]
	private bool AddQuickLink(Sprite icon, string name, string path, ref Vector2 anchoredPos)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D4A")]
	[Address(RVA = "0x9483EE", Offset = "0x9483EE", VA = "0x9483EE")]
	private string GetPathWithoutTrailingDirectorySeparator(string path)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			string text = default;
			if (text != null)
			{
				int num3 = 0;
			}
		}
		string result = default;
		return result;
	}

	[Token(Token = "0x6003D4B")]
	[Address(RVA = "0x94B68B", Offset = "0x94B68B", VA = "0x94B68B")]
	private int CalculateLengthOfDropdownText(string str)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		FontStyle fontStyle = default;
		if (fontStyle == FontStyle.Normal)
		{
		}
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		num7 += num6;
		num6++;
		int num8 = default;
		if (num6 < num8)
		{
			if (num6 == 0)
			{
			}
			int num9 = 0;
		}
		return num7;
	}

	[Token(Token = "0x6003D4C")]
	[Address(RVA = "0x94B595", Offset = "0x94B595", VA = "0x94B595")]
	private string GetInitialPath(string initialPath)
	{
		bool flag = default;
		bool flag2 = default;
		int num2 = default;
		while (true)
		{
			int num = 0;
			if ((flag || !flag2) && num2 != 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6003D4D")]
	[Address(RVA = "0x94B877", Offset = "0x94B877", VA = "0x94B877")]
	public static bool ShowSaveDialog(OnSuccess onSuccess, OnCancel onCancel, [Optional][DefaultParameterValue(false)] bool folderMode, [Optional] string initialPath, string title = "Save", string saveButtonText = "Save")
	{
		//IL_0070: Expected I4, but got Obj
		GameObject gameObject = default;
		bool flag = default;
		while (true)
		{
			if ((object)Instance == null)
			{
			}
			if ((object)gameObject == null)
			{
			}
			if (flag)
			{
				int num = 0;
				int num2 = 0;
			}
			if ((object)Instance == null)
			{
			}
			if ((object)Instance == null)
			{
			}
			if ((object)Instance == null)
			{
			}
			FileBrowser instance = Instance;
			if ((object)instance == null)
			{
			}
			if ((object)instance.titleText == null)
			{
			}
			FileBrowser instance2 = Instance;
			if ((object)instance2 == null)
			{
			}
			if ((object)instance2.submitButtonText == null)
			{
			}
			FileBrowser instance3 = Instance;
			if ((object)instance3 == null)
			{
			}
			instance3.m_acceptNonExistingFilename = (byte)(int)instance3 != 0;
			if ((object)Instance == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6003D4E")]
	[Address(RVA = "0x94BABF", Offset = "0x94BABF", VA = "0x94BABF")]
	public static bool ShowLoadDialog(OnSuccess onSuccess, OnCancel onCancel, [Optional][DefaultParameterValue(false)] bool folderMode, [Optional] string initialPath, string title = "Load", string loadButtonText = "Select")
	{
		GameObject gameObject = default;
		bool flag = default;
		while (true)
		{
			if ((object)Instance == null)
			{
			}
			if ((object)gameObject == null)
			{
			}
			if (flag)
			{
				int num = 0;
				int num2 = 0;
			}
			if ((object)Instance == null)
			{
			}
			if ((object)Instance == null)
			{
			}
			if ((object)Instance == null)
			{
			}
			FileBrowser instance = Instance;
			if ((object)instance == null)
			{
			}
			if ((object)instance.titleText == null)
			{
			}
			FileBrowser instance2 = Instance;
			if ((object)instance2 == null)
			{
			}
			if ((object)instance2.submitButtonText == null)
			{
			}
			FileBrowser instance3 = Instance;
			if ((object)instance3 == null)
			{
			}
			instance3.m_acceptNonExistingFilename = false;
			if ((object)Instance == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6003D4F")]
	[Address(RVA = "0x94BD02", Offset = "0x94BD02", VA = "0x94BD02")]
	public static void HideDialog(bool invokeCancelCallback = false)
	{
		if ((object)Instance != null)
		{
		}
	}

	[Token(Token = "0x6003D50")]
	[Address(RVA = "0x94BD81", Offset = "0x94BD81", VA = "0x94BD81")]
	[DebuggerHidden]
	public static IEnumerator WaitForSaveDialog([Optional][DefaultParameterValue(false)] bool folderMode, [Optional] string initialPath, string title = "Save", string saveButtonText = "Save")
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003D51")]
	[Address(RVA = "0x94BE39", Offset = "0x94BE39", VA = "0x94BE39")]
	[DebuggerHidden]
	public static IEnumerator WaitForLoadDialog([Optional][DefaultParameterValue(false)] bool folderMode, [Optional] string initialPath, string title = "Load", string loadButtonText = "Select")
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003D52")]
	[Address(RVA = "0x94BEF1", Offset = "0x94BEF1", VA = "0x94BEF1")]
	public static bool AddQuickLink(string name, string path, [Optional] Sprite icon)
	{
		int num = 0;
		FileBrowser instance = Instance;
		if ((object)instance == null)
		{
		}
		if ((object)instance.quickLinksContainer == null)
		{
		}
		int num2 = 0;
		if ((object)Instance == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			FileBrowser instance2 = Instance;
			if ((object)instance2 == null)
			{
			}
			RectTransform rectTransform = instance2.quickLinksContainer;
			int num3 = 0;
			if ((object)rectTransform != null)
			{
			}
		}
		int num4 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003D53")]
	[Address(RVA = "0x949909", Offset = "0x949909", VA = "0x949909")]
	public static void SetExcludedExtensions(params string[] excludedExtensions)
	{
		FileBrowser instance = Instance;
		if ((object)instance == null)
		{
		}
		if ((long)instance.excludedExtensionsSet != 0)
		{
			FileBrowser instance2 = Instance;
			if ((object)instance2 == null)
			{
			}
			if (instance2.excludedExtensionsSet != null)
			{
			}
		}
		if ((object)Instance == null)
		{
		}
		int num = 0;
		FileBrowser instance3 = Instance;
		if ((object)instance3 == null)
		{
		}
		HashSet<string> hashSet = instance3.excludedExtensionsSet;
		if ((nint)instance3.DEFAULT_PATH <= num)
		{
			int num2 = 0;
		}
		if ((object)instance3 == null)
		{
		}
		int num3 = 0;
		if (hashSet == null)
		{
		}
		num++;
	}

	[Token(Token = "0x6003D54")]
	[Address(RVA = "0x94C0A8", Offset = "0x94C0A8", VA = "0x94C0A8")]
	public static void SetFilters(bool showAllFilesFilter, IEnumerable<string> filters)
	{
		SetFiltersPreProcessing(showAllFilesFilter: false);
		int num = 0;
		if (num + 1 == 0)
		{
		}
		int num2 = 0;
		num = num2;
		num2++;
		if (num == 0)
		{
		}
		int num3 = 0;
		num = num3;
		num3++;
		while (num == 0)
		{
		}
		int num4 = default;
		while (num4 <= 0)
		{
		}
		if ((object)Instance == null)
		{
		}
		int num5 = 0;
		int num6 = 0;
		int num7 = default;
		if (num3 != 0)
		{
			num7 = 0;
			num7++;
		}
		if (num7 != 0)
		{
			int num8 = 0;
		}
		SetFiltersPostProcessing();
	}

	[Token(Token = "0x6003D55")]
	[Address(RVA = "0x94C9AA", Offset = "0x94C9AA", VA = "0x94C9AA")]
	public static void SetFilters(bool showAllFilesFilter, params string[] filters)
	{
		SetFiltersPreProcessing(showAllFilesFilter: false);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = default;
		if (num4 > 0)
		{
			FileBrowser instance = Instance;
			if ((object)instance == null)
			{
			}
			List<Filter> list = instance.filters;
			int num5 = 0;
			int num6 = 0;
		}
		num++;
		SetFiltersPostProcessing();
	}

	[Token(Token = "0x6003D56")]
	[Address(RVA = "0x94CB93", Offset = "0x94CB93", VA = "0x94CB93")]
	public static void SetFilters(bool showAllFilesFilter, IEnumerable<Filter> filters)
	{
		SetFiltersPreProcessing(showAllFilesFilter: false);
		int num = 0;
		if (num + 1 == 0)
		{
		}
		int num2 = 0;
		num = num2;
		num2++;
		if (num == 0)
		{
		}
		int num3 = 0;
		num = num3;
		num3++;
		while (num == 0)
		{
		}
		if (num3 == 0)
		{
		}
		int num4 = default;
		while (num4 <= 0)
		{
		}
		FileBrowser instance = Instance;
		if ((object)instance == null)
		{
		}
		if ((object)instance == null)
		{
		}
		int num5 = 0;
		int num6 = default;
		if (num3 != 0 && (object)instance != null)
		{
			num6 = 0;
			num6++;
		}
		if (num6 != 0)
		{
			int num7 = 0;
		}
		SetFiltersPostProcessing();
	}

	[Token(Token = "0x6003D57")]
	[Address(RVA = "0x94CF02", Offset = "0x94CF02", VA = "0x94CF02")]
	public static void SetFilters(bool showAllFilesFilter, params Filter[] filters)
	{
		SetFiltersPreProcessing(showAllFilesFilter: false);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = default;
		if (num4 > 0)
		{
			FileBrowser instance = Instance;
			if ((object)instance == null)
			{
			}
			List<Filter> list = instance.filters;
			int num5 = 0;
			if (list != null)
			{
			}
		}
		num++;
		SetFiltersPostProcessing();
	}

	[Token(Token = "0x6003D58")]
	[Address(RVA = "0x94C437", Offset = "0x94C437", VA = "0x94C437")]
	private static void SetFiltersPreProcessing(bool showAllFilesFilter)
	{
		//IL_0011: Expected I4, but got Obj
		FileBrowser instance = Instance;
		if ((object)instance == null)
		{
		}
		instance.showAllFilesFilter = (byte)(int)instance != 0;
		FileBrowser instance2 = Instance;
		if ((object)instance2 == null)
		{
		}
		if (instance2.filters == null)
		{
		}
		FileBrowser instance3 = Instance;
		if ((object)instance3 == null)
		{
		}
		List<Filter> list = instance3.filters;
		FileBrowser instance4 = Instance;
		if ((object)instance4 == null)
		{
		}
		Filter filter = instance4.allFilesFilter;
		if (list != null)
		{
		}
	}

	[Token(Token = "0x6003D59")]
	[Address(RVA = "0x94C574", Offset = "0x94C574", VA = "0x94C574")]
	private static void SetFiltersPostProcessing()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D5A")]
	[Address(RVA = "0x94D0C8", Offset = "0x94D0C8", VA = "0x94D0C8")]
	public static bool SetDefaultFilter(string defaultFilter)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D5B")]
	[Address(RVA = "0x94D372", Offset = "0x94D372", VA = "0x94D372")]
	public static Permission CheckPermission()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D5C")]
	[Address(RVA = "0x94B27A", Offset = "0x94B27A", VA = "0x94B27A")]
	public static Permission RequestPermission()
	{
		//IL_0006: Expected Obj, but got I4
		//IL_0037: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I4
		//IL_0054: Expected Obj, but got I4
		Monitor.Enter(0);
		AndroidJavaClass aJC = AJC;
		AndroidJavaObject context = Context;
		if (context != null && context == null)
		{
			int num = 0;
		}
		int num2 = 0;
		if (context == null)
		{
			int num3 = 0;
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		bool flag = Monitor.Wait(0);
		int num8 = 0;
		int num9 = default;
		if (num9 != 0)
		{
			int num10 = 0;
			PlayerPrefs.Save();
		}
		Monitor.Exit(0);
		Monitor.Exit(0);
		int num11 = 0;
		/*Error: End of method reached without returning.*/;
	}
}
