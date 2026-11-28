using System.Collections.Generic;
using Cpp2IlInjected;

namespace GoogleMobileAds.Common;

[Token(Token = "0x2000069")]
public interface ICustomNativeTemplateClient
{
	[Token(Token = "0x6000429")]
	[Address(Slot = "0")]
	string GetTemplateId();

	[Token(Token = "0x600042A")]
	[Address(Slot = "1")]
	byte[] GetImageByteArray(string key);

	[Token(Token = "0x600042B")]
	[Address(Slot = "2")]
	List<string> GetAvailableAssetNames();

	[Token(Token = "0x600042C")]
	[Address(Slot = "3")]
	string GetText(string key);

	[Token(Token = "0x600042D")]
	[Address(Slot = "4")]
	void PerformClick(string assetName);

	[Token(Token = "0x600042E")]
	[Address(Slot = "5")]
	void RecordImpression();
}
