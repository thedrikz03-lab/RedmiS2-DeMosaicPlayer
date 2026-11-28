using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000002")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
public class AutoRotate : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000001")]
	private float x;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000002")]
	private float y;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000003")]
	private float z;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000004")]
	private float _timer;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x8F9A95", Offset = "0x8F9A95", VA = "0x8F9A95")]
	public AutoRotate()
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x8F9ABB", Offset = "0x8F9ABB", VA = "0x8F9ABB")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x8F9B55", Offset = "0x8F9B55", VA = "0x8F9B55")]
	private void Update()
	{
		int num = 0;
		float deltaTime = Time.deltaTime;
		float deltaTime2 = Time.deltaTime;
		float deltaTime3 = Time.deltaTime;
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		float deltaTime4 = Time.deltaTime;
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x8F9ADC", Offset = "0x8F9ADC", VA = "0x8F9ADC")]
	private void Randomise()
	{
		//IL_0009: Expected F4, but got I4
		//IL_0009: Expected F4, but got I4
		//IL_0012: Expected F4, but got I4
		//IL_0012: Expected F4, but got I4
		//IL_001c: Expected F4, but got I4
		//IL_001c: Expected F4, but got I4
		//IL_0029: Expected F4, but got I4
		int num = 0;
		uint num3 = default;
		float num2 = Random.Range((float)num, (float)(int)num3);
		uint num5 = default;
		float num4 = Random.Range((float)num, (float)(int)num5);
		uint num7 = default;
		float num6 = Random.Range((float)num, (float)(int)num7);
		float num8 = Random.Range(num, 5f);
	}
}
