using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x200013F")]
public abstract class InstantiationHelper : MonoBehaviour
{
	[Token(Token = "0x4000B29")]
	public const int optionNone = -1;

	[Token(Token = "0x60031E4")]
	[Address(RVA = "0xC57A5C", Offset = "0xC57A5C", VA = "0xC57A5C")]
	protected InstantiationHelper()
	{
	}

	[Token(Token = "0x60031E5")]
	[Address(RVA = "0xC56792", Offset = "0xC56792", VA = "0xC56792", Slot = "4")]
	public virtual void HelpInstantiate(params int[] LADHFJLPELE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
