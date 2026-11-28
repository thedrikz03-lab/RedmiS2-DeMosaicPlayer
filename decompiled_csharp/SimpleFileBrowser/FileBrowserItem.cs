using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SimpleFileBrowser;

[Token(Token = "0x2000180")]
public class FileBrowserItem : ListItem, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	[Token(Token = "0x4000E14")]
	private const float DOUBLE_CLICK_TIME = 0.5f;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E15")]
	protected FileBrowser fileBrowser;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000E16")]
	[SerializeField]
	private Image background;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E17")]
	[SerializeField]
	private Image icon;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000E18")]
	[SerializeField]
	private Text nameText;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E19")]
	private float prevTouchTime;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000E1A")]
	private RectTransform m_transform;

	[Token(Token = "0x1700044F")]
	public RectTransform TransformComponent
	{
		[Token(Token = "0x6003D77")]
		[Address(RVA = "0x94E774", Offset = "0x94E774", VA = "0x94E774")]
		get
		{
			bool flag = default;
			Transform transform = default;
			do
			{
				int num = 0;
			}
			while (!flag || (object)transform == null);
			int num2 = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000450")]
	public string Name
	{
		[Token(Token = "0x6003D78")]
		[Address(RVA = "0x94E870", Offset = "0x94E870", VA = "0x94E870")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000451")]
	public bool IsDirectory
	{
		[Token(Token = "0x6003D79")]
		[Address(RVA = "0x94E8B3", Offset = "0x94E8B3", VA = "0x94E8B3")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D7A")]
		[Address(RVA = "0x94E8BC", Offset = "0x94E8BC", VA = "0x94E8BC")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x6003D76")]
	[Address(RVA = "0x94E720", Offset = "0x94E720", VA = "0x94E720")]
	public FileBrowserItem()
	{
	}

	[Token(Token = "0x6003D7B")]
	[Address(RVA = "0x94E8C8", Offset = "0x94E8C8", VA = "0x94E8C8")]
	public void SetFileBrowser(FileBrowser fileBrowser)
	{
	}

	[Token(Token = "0x6003D7C")]
	[Address(RVA = "0x94E8D4", Offset = "0x94E8D4", VA = "0x94E8D4")]
	public void SetFile(Sprite icon, string name, bool isDirectory)
	{
	}

	[Token(Token = "0x6003D7D")]
	[Address(RVA = "0x94E956", Offset = "0x94E956", VA = "0x94E956", Slot = "4")]
	public void OnPointerClick(PointerEventData eventData)
	{
		int num = 0;
		if (FileBrowser.SingleClickMode)
		{
			if (num == 0)
			{
			}
			if (num != 0)
			{
			}
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (num == 0)
		{
		}
		if (num <= 0 || num == 0)
		{
		}
		int num2 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6003D7E")]
	[Address(RVA = "0x94EACF", Offset = "0x94EACF", VA = "0x94EACF", Slot = "5")]
	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6003D7F")]
	[Address(RVA = "0x94EAD0", Offset = "0x94EAD0", VA = "0x94EAD0", Slot = "6")]
	public void OnPointerExit(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6003D80")]
	[Address(RVA = "0x94EAD1", Offset = "0x94EAD1", VA = "0x94EAD1")]
	public void Select()
	{
	}

	[Token(Token = "0x6003D81")]
	[Address(RVA = "0x94EB5D", Offset = "0x94EB5D", VA = "0x94EB5D")]
	public void Deselect()
	{
	}

	[Token(Token = "0x6003D82")]
	[Address(RVA = "0x94EBE3", Offset = "0x94EBE3", VA = "0x94EBE3")]
	public void SetHidden(bool isHidden)
	{
		int num = 0;
	}
}
