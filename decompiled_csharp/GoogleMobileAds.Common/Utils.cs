using Cpp2IlInjected;
using UnityEngine;

namespace GoogleMobileAds.Common;

[Token(Token = "0x2000070")]
internal class Utils
{
	[Token(Token = "0x6000468")]
	[Address(RVA = "0x8B4DE1", Offset = "0x8B4DE1", VA = "0x8B4DE1")]
	public Utils()
	{
	}

	[Token(Token = "0x6000469")]
	[Address(RVA = "0x8AA5D3", Offset = "0x8AA5D3", VA = "0x8AA5D3")]
	public static void CheckInitialization()
	{
		if (!MobileAdsEventExecutor.IsActive())
		{
			int num = 0;
		}
		MobileAdsEventExecutor.Initialize();
	}

	[Token(Token = "0x600046A")]
	[Address(RVA = "0x8AD55B", Offset = "0x8AD55B", VA = "0x8AD55B")]
	public static Texture2D GetTexture2DFromByteArray(byte[] img)
	{
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			num2++;
			if (flag)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}
}
