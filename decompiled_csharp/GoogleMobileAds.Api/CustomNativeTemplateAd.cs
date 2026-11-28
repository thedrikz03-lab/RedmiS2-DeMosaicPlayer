using System.Collections.Generic;
using Cpp2IlInjected;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Api;

[Token(Token = "0x200005E")]
public class CustomNativeTemplateAd
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000244")]
	private ICustomNativeTemplateClient client;

	[Token(Token = "0x600038C")]
	[Address(RVA = "0x8A432D", Offset = "0x8A432D", VA = "0x8A432D")]
	internal CustomNativeTemplateAd(ICustomNativeTemplateClient client)
	{
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x8AD3CA", Offset = "0x8AD3CA", VA = "0x8AD3CA")]
	public List<string> GetAvailableAssetNames()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600038E")]
	[Address(RVA = "0x8A457B", Offset = "0x8A457B", VA = "0x8A457B")]
	public string GetCustomTemplateId()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600038F")]
	[Address(RVA = "0x8AD486", Offset = "0x8AD486", VA = "0x8AD486")]
	public Texture2D GetTexture2D(string key)
	{
		int num = 0;
		num++;
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000390")]
	[Address(RVA = "0x8AD61A", Offset = "0x8AD61A", VA = "0x8AD61A")]
	public string GetText(string key)
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x8AD6D9", Offset = "0x8AD6D9", VA = "0x8AD6D9")]
	public void PerformClick(string assetName)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000392")]
	[Address(RVA = "0x8AD796", Offset = "0x8AD796", VA = "0x8AD796")]
	public void RecordImpression()
	{
		int num = 0;
		num++;
	}
}
