using Cpp2IlInjected;
using UnityEngine;

namespace TMPro.Examples;

[Token(Token = "0x20001B0")]
[ExecuteInEditMode]
public class TMP_TextInfoDebugTool : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000F16")]
	public bool ShowCharacters;

	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x4000F17")]
	public bool ShowWords;

	[FieldOffset(Offset = "0xE")]
	[Token(Token = "0x4000F18")]
	public bool ShowLinks;

	[FieldOffset(Offset = "0xF")]
	[Token(Token = "0x4000F19")]
	public bool ShowLines;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F1A")]
	public bool ShowMeshBounds;

	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000F1B")]
	public bool ShowTextBounds;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F1C")]
	[Space]
	[Attribute(Name = "TextAreaAttribute", RVA = "0x0", Offset = "0x0")]
	public string ObjectStats;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F1D")]
	private TMP_Text MCJALBNGOHH;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000F1E")]
	private Transform NGJPDGDOEBK;

	[Token(Token = "0x60045AC")]
	[Address(RVA = "0xBA01D0", Offset = "0xBA01D0", VA = "0xBA01D0")]
	public TMP_TextInfoDebugTool()
	{
	}
}
