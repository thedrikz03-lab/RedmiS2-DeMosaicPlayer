using System;
using System.Collections.Generic;
using System.Threading;
using Cpp2IlInjected;
using UnityEngine;

namespace GoogleMobileAds.Common;

[Token(Token = "0x200006F")]
public class MobileAdsEventExecutor : MonoBehaviour
{
	[Token(Token = "0x4000267")]
	private static MobileAdsEventExecutor instance;

	[Token(Token = "0x4000268")]
	private static List<Action> adEventsQueue;

	[Token(Token = "0x4000269")]
	private static bool adEventsQueueEmpty;

	[Token(Token = "0x6000460")]
	[Address(RVA = "0x8B4805", Offset = "0x8B4805", VA = "0x8B4805")]
	public MobileAdsEventExecutor()
	{
	}

	[Token(Token = "0x6000461")]
	[Address(RVA = "0x8AF20A", Offset = "0x8AF20A", VA = "0x8AF20A")]
	public static void Initialize()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000462")]
	[Address(RVA = "0x8B482B", Offset = "0x8B482B", VA = "0x8B482B")]
	public static bool IsActive()
	{
		int num = 0;
		bool result = default;
		return result;
	}

	[Token(Token = "0x6000463")]
	[Address(RVA = "0x8B48C2", Offset = "0x8B48C2", VA = "0x8B48C2")]
	public void Awake()
	{
		int num = 0;
	}

	[Token(Token = "0x6000464")]
	[Address(RVA = "0x8B4941", Offset = "0x8B4941", VA = "0x8B4941")]
	public static void ExecuteInUpdate(Action action)
	{
		//IL_0006: Expected Obj, but got I4
		//IL_000c: Expected Obj, but got I4
		Monitor.Enter(0);
		Monitor.Exit(0);
	}

	[Token(Token = "0x6000465")]
	[Address(RVA = "0x8B4A60", Offset = "0x8B4A60", VA = "0x8B4A60")]
	public void Update()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		uint num5 = default;
		if (num5 != 129 && num4 != 0)
		{
			int num6 = 0;
		}
	}

	[Token(Token = "0x6000466")]
	[Address(RVA = "0x8B4CFA", Offset = "0x8B4CFA", VA = "0x8B4CFA")]
	public void OnDisable()
	{
	}
}
