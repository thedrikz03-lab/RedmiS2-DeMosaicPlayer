using System.Collections.Generic;
using Cpp2IlInjected;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android;

[Token(Token = "0x2000073")]
internal class CustomNativeTemplateClient : ICustomNativeTemplateClient
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000274")]
	private AndroidJavaObject customNativeAd;

	[Token(Token = "0x6000491")]
	[Address(RVA = "0x8A4301", Offset = "0x8A4301", VA = "0x8A4301")]
	public CustomNativeTemplateClient(AndroidJavaObject customNativeAd)
	{
	}

	[Token(Token = "0x6000492")]
	[Address(RVA = "0x8A6092", Offset = "0x8A6092", VA = "0x8A6092", Slot = "6")]
	public List<string> GetAvailableAssetNames()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000493")]
	[Address(RVA = "0x8A6141", Offset = "0x8A6141", VA = "0x8A6141", Slot = "4")]
	public string GetTemplateId()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000494")]
	[Address(RVA = "0x8A61C2", Offset = "0x8A61C2", VA = "0x8A61C2", Slot = "5")]
	public byte[] GetImageByteArray(string key)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000495")]
	[Address(RVA = "0x8A62C8", Offset = "0x8A62C8", VA = "0x8A62C8", Slot = "7")]
	public string GetText(string key)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000496")]
	[Address(RVA = "0x8A6405", Offset = "0x8A6405", VA = "0x8A6405", Slot = "8")]
	public void PerformClick(string assetName)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6000497")]
	[Address(RVA = "0x8A64E8", Offset = "0x8A64E8", VA = "0x8A64E8", Slot = "9")]
	public void RecordImpression()
	{
		int num = 0;
	}
}
