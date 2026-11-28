using System;
using System.IO;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000009")]
public class LoadFromBuffer : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400001E")]
	[SerializeField]
	private MediaPlayer _mp;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001F")]
	[SerializeField]
	private string _filename;

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x8FB75F", Offset = "0x8FB75F", VA = "0x8FB75F")]
	public LoadFromBuffer()
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x8FB7D6", Offset = "0x8FB7D6", VA = "0x8FB7D6")]
	private void Start()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (!flag || File.ReadAllBytes((string)num) != null)
		{
		}
		GC.Collect();
	}
}
