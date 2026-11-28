using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x200000E")]
public class VideoTrigger : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000031")]
	[SerializeField]
	private MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000032")]
	[SerializeField]
	private float _fadeTimeMs;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000033")]
	private float _fade;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000034")]
	private float _fadeDirection;

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x904A1B", Offset = "0x904A1B", VA = "0x904A1B")]
	public VideoTrigger()
	{
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x904A49", Offset = "0x904A49", VA = "0x904A49")]
	private void OnTriggerEnter(Collider other)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x904AE5", Offset = "0x904AE5", VA = "0x904AE5")]
	private void OnTriggerExit(Collider other)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x904B5F", Offset = "0x904B5F", VA = "0x904B5F")]
	private void Update()
	{
		int num = 0;
		float deltaTime = Time.deltaTime;
		int num2 = 0;
		float num3 = Mathf.Clamp01(0f);
		bool flag = default;
		if (flag)
		{
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			int num4 = 0;
			num4++;
		}
	}
}
