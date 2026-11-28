using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x200000D")]
public class StartEndPoint : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400002B")]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002C")]
	public float _startPointSeconds;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400002D")]
	public float _endPointSeconds;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002E")]
	public bool _loop;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400002F")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x0", Offset = "0x0")]
	public float _startLoopSeconds;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000030")]
	private bool _isStartQueued;

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x90247A", Offset = "0x90247A", VA = "0x90247A")]
	public StartEndPoint()
	{
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x9024A0", Offset = "0x9024A0", VA = "0x9024A0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x9024A9", Offset = "0x9024A9", VA = "0x9024A9")]
	private void Update()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x902530", Offset = "0x902530", VA = "0x902530")]
	private static bool IsVideoLoaded(MediaPlayer mp)
	{
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		int num2 = 0;
		num2++;
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x902637", Offset = "0x902637", VA = "0x902637")]
	private static void DoStart(MediaPlayer mp, float positionSeconds)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x90274A", Offset = "0x90274A", VA = "0x90274A")]
	private static void DoCheckEnd(MediaPlayer mp, float positionSeconds)
	{
		int num = 0;
		num++;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		int num2 = 0;
		num2++;
		if (num2 != 0)
		{
		}
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x9028F5", Offset = "0x9028F5", VA = "0x9028F5")]
	private static void DoCheckLoop(MediaPlayer mp, float positionSeconds, float positionLoop)
	{
		int num = 0;
		num++;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		int num2 = 0;
		num2++;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		if (num2 != 0)
		{
			int num3 = 0;
			num3++;
		}
	}
}
