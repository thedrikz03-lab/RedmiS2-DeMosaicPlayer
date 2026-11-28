using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace SimpleFileBrowser;

[Token(Token = "0x2000185")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
public class ListItem : MonoBehaviour
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000E28")]
	private IListViewAdapter adapter;

	[Token(Token = "0x17000456")]
	public object Tag
	{
		[Token(Token = "0x6003D98")]
		[Address(RVA = "0x94FB50", Offset = "0x94FB50", VA = "0x94FB50")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D99")]
		[Address(RVA = "0x94FB58", Offset = "0x94FB58", VA = "0x94FB58")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x17000457")]
	public int Position
	{
		[Token(Token = "0x6003D9A")]
		[Address(RVA = "0x94EAC7", Offset = "0x94EAC7", VA = "0x94EAC7")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D9B")]
		[Address(RVA = "0x94FB64", Offset = "0x94FB64", VA = "0x94FB64")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x6003D97")]
	[Address(RVA = "0x94E74E", Offset = "0x94E74E", VA = "0x94E74E")]
	public ListItem()
	{
	}

	[Token(Token = "0x6003D9C")]
	[Address(RVA = "0x94FB70", Offset = "0x94FB70", VA = "0x94FB70")]
	internal void SetAdapter(IListViewAdapter listView)
	{
	}

	[Token(Token = "0x6003D9D")]
	[Address(RVA = "0x94FB7C", Offset = "0x94FB7C", VA = "0x94FB7C")]
	public void OnClick()
	{
		int num = 0;
		int num2 = default;
		if (num + 1 != 0)
		{
			num2 = 0;
			num2++;
		}
		if (num2 != 0)
		{
		}
	}
}
