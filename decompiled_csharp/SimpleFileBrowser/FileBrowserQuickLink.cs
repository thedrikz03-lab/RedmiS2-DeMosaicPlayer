using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SimpleFileBrowser;

[Token(Token = "0x2000182")]
public class FileBrowserQuickLink : FileBrowserItem, IPointerClickHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000E25")]
	private string m_targetPath;

	[Token(Token = "0x17000452")]
	public string TargetPath
	{
		[Token(Token = "0x6003D8A")]
		[Address(RVA = "0x94FADA", Offset = "0x94FADA", VA = "0x94FADA")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6003D89")]
	[Address(RVA = "0x94FAAC", Offset = "0x94FAAC", VA = "0x94FAAC")]
	public FileBrowserQuickLink()
	{
	}

	[Token(Token = "0x6003D8B")]
	[Address(RVA = "0x94FAE2", Offset = "0x94FAE2", VA = "0x94FAE2")]
	public void SetQuickLink(Sprite icon, string name, string targetPath)
	{
	}

	[Token(Token = "0x6003D8C")]
	[Address(RVA = "0x94FB16", Offset = "0x94FB16", VA = "0x94FB16", Slot = "4")]
	public new void OnPointerClick(PointerEventData eventData)
	{
	}
}
