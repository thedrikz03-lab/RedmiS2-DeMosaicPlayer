using System.Runtime.CompilerServices;
using System.Threading;
using Cpp2IlInjected;
using UnityEngine;

namespace SimpleFileBrowser;

[Token(Token = "0x2000176")]
public class FBPermissionCallbackAndroid : AndroidJavaProxy
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DBB")]
	private object threadLock;

	[Token(Token = "0x17000437")]
	public int Result
	{
		[Token(Token = "0x6003D0C")]
		[Address(RVA = "0x947402", Offset = "0x947402", VA = "0x947402")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6003D0D")]
		[Address(RVA = "0x9473F6", Offset = "0x9473F6", VA = "0x9473F6")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x6003D0B")]
	[Address(RVA = "0x94736F", Offset = "0x94736F", VA = "0x94736F")]
	public FBPermissionCallbackAndroid(object threadLock)
	{
	}

	[Token(Token = "0x6003D0E")]
	[Address(RVA = "0x94740A", Offset = "0x94740A", VA = "0x94740A")]
	public void OnPermissionResult(int result)
	{
		//IL_0008: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_0014: Expected Obj, but got I4
		int num = 0;
		Monitor.Enter(num);
		Monitor.Pulse(num);
		Monitor.Exit(num);
	}
}
