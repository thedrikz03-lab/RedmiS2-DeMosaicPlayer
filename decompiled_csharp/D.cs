using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000156")]
public class D : MonoBehaviour
{
	[Token(Token = "0x4000C2F")]
	private static D _instance;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000C30")]
	public Text log;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C31")]
	public Text[] watch;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C32")]
	private bool[] reqClear;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C33")]
	private GameObject watchPanel;

	[Token(Token = "0x1700041F")]
	public static D P
	{
		[Token(Token = "0x600354A")]
		[Address(RVA = "0x83D386", Offset = "0x83D386", VA = "0x83D386")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6003549")]
	[Address(RVA = "0x83D360", Offset = "0x83D360", VA = "0x83D360")]
	public D()
	{
	}

	[Token(Token = "0x600354B")]
	[Address(RVA = "0x83D3C9", Offset = "0x83D3C9", VA = "0x83D3C9")]
	private void Awake()
	{
		int num = 0;
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		if ((object)transform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num2 = 0;
		if ((object)gameObject == null)
		{
		}
		int num3 = 0;
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x600354C")]
	[Address(RVA = "0x83D580", Offset = "0x83D580", VA = "0x83D580")]
	private void Update()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x600354D")]
	[Address(RVA = "0x83D6BE", Offset = "0x83D6BE", VA = "0x83D6BE")]
	public void SetDisp(bool flag)
	{
	}

	[Token(Token = "0x600354E")]
	[Address(RVA = "0x83D6BF", Offset = "0x83D6BF", VA = "0x83D6BF")]
	public void L(string txt)
	{
	}

	[Token(Token = "0x600354F")]
	[Address(RVA = "0x83D6C0", Offset = "0x83D6C0", VA = "0x83D6C0")]
	public void W(int id, string txt, bool needClear = false)
	{
	}

	[Token(Token = "0x6003550")]
	[Address(RVA = "0x83D6C1", Offset = "0x83D6C1", VA = "0x83D6C1")]
	public void W(int id, float fval, bool needClear = false)
	{
	}

	[Token(Token = "0x6003551")]
	[Address(RVA = "0x83D6C2", Offset = "0x83D6C2", VA = "0x83D6C2")]
	public void W(int id, int ival, bool needClear = false)
	{
	}
}
