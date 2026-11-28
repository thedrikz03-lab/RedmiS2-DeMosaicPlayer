using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x20000B6")]
public abstract class MaterialDialog : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400042B")]
	private RectTransform LCCJFBKCPBN;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400042C")]
	private CanvasGroup HNOLNLPLBHI;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400042D")]
	private KOFIHMCFBEI MAANGKFMLBG;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400042E")]
	private bool LDHFJLBLBNL;

	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x400042F")]
	private bool GDOPKGEGNEJ;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000430")]
	private Action JEDPEOFBAPE;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000431")]
	private Action KGNBLOMKCGB;

	[Token(Token = "0x1700015A")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x6001562")]
		[Address(RVA = "0xC69A31", Offset = "0xC69A31", VA = "0xC69A31")]
		get
		{
			bool flag = default;
			Transform transform = default;
			while (true)
			{
				int num = 0;
				if (flag && (object)transform != null)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x1700015B")]
	public CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x6001563")]
		[Address(RVA = "0xC69AD7", Offset = "0xC69AD7", VA = "0xC69AD7")]
		get
		{
			//IL_000c: Expected Obj, but got I4
			int num;
			bool flag = default;
			do
			{
				num = 0;
			}
			while (!flag);
			if ((object)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num) == null)
			{
			}
			int num2 = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x1700015C")]
	public KOFIHMCFBEI FMKDEOBFHJI
	{
		[Token(Token = "0x6001564")]
		[Address(RVA = "0xC69B9D", Offset = "0xC69B9D", VA = "0xC69B9D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001565")]
		[Address(RVA = "0xC69C11", Offset = "0xC69C11", VA = "0xC69C11")]
		set
		{
		}
	}

	[Token(Token = "0x1700015D")]
	public CanvasGroup PNLMEBGJDMI
	{
		[Token(Token = "0x6001566")]
		[Address(RVA = "0xC69C1D", Offset = "0xC69C1D", VA = "0xC69C1D")]
		get
		{
			KOFIHMCFBEI kOFIHMCFBEI = default;
			KOFIHMCFBEI kOFIHMCFBEI2 = default;
			if (kOFIHMCFBEI == null || kOFIHMCFBEI2 == null)
			{
			}
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x1700015E")]
	public bool PFKIKMBOINE
	{
		[Token(Token = "0x6001567")]
		[Address(RVA = "0xC69C72", Offset = "0xC69C72", VA = "0xC69C72")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001568")]
		[Address(RVA = "0xC69C7B", Offset = "0xC69C7B", VA = "0xC69C7B")]
		set
		{
		}
	}

	[Token(Token = "0x1700015F")]
	public bool KAEEMIEMJMK
	{
		[Token(Token = "0x6001569")]
		[Address(RVA = "0xC69C87", Offset = "0xC69C87", VA = "0xC69C87")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600156A")]
		[Address(RVA = "0xC69C90", Offset = "0xC69C90", VA = "0xC69C90")]
		set
		{
		}
	}

	[Token(Token = "0x17000160")]
	public Action BIKEIFKKDAG
	{
		[Token(Token = "0x600156B")]
		[Address(RVA = "0xC69C9C", Offset = "0xC69C9C", VA = "0xC69C9C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600156C")]
		[Address(RVA = "0xC69CA4", Offset = "0xC69CA4", VA = "0xC69CA4")]
		set
		{
		}
	}

	[Token(Token = "0x17000161")]
	public Action KFBKEJAAIND
	{
		[Token(Token = "0x600156D")]
		[Address(RVA = "0xC69CB0", Offset = "0xC69CB0", VA = "0xC69CB0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600156E")]
		[Address(RVA = "0xC69CB8", Offset = "0xC69CB8", VA = "0xC69CB8")]
		set
		{
		}
	}

	[Token(Token = "0x6001561")]
	[Address(RVA = "0xC69A06", Offset = "0xC69A06", VA = "0xC69A06")]
	protected MaterialDialog()
	{
	}

	[Token(Token = "0x600156F")]
	[Address(RVA = "0xC69CC4", Offset = "0xC69CC4", VA = "0xC69CC4", Slot = "4")]
	public virtual void Initialize()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = DialogManager.NONFPINJOEI;
		if ((object)rectTransform == null)
		{
		}
		if ((nint)rectTransform > 0)
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		RectTransform rectTransform5 = default;
		if ((nint)rectTransform4 > 0)
		{
			int num4 = 0;
			if ((object)rectTransform5 != null)
			{
			}
		}
		int num5 = 0;
		if ((object)rectTransform5 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num6 = 0;
	}

	[Token(Token = "0x6001570")]
	[Address(RVA = "0xC69F64", Offset = "0xC69F64", VA = "0xC69F64")]
	public void ShowModal()
	{
	}

	[Token(Token = "0x6001571")]
	[Address(RVA = "0xC69F96", Offset = "0xC69F96", VA = "0xC69F96", Slot = "5")]
	public virtual void Show()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		KOFIHMCFBEI kOFIHMCFBEI = default;
		if (kOFIHMCFBEI == null)
		{
		}
		KOFIHMCFBEI kOFIHMCFBEI2 = default;
		if (kOFIHMCFBEI2 == null)
		{
		}
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup != null)
		{
		}
	}

	[Token(Token = "0x6001572")]
	[Address(RVA = "0xC6A0E1", Offset = "0xC6A0E1", VA = "0xC6A0E1", Slot = "6")]
	public virtual void Hide()
	{
		KOFIHMCFBEI kOFIHMCFBEI = default;
		if (kOFIHMCFBEI == null)
		{
		}
		int num = 0;
		int num2 = 0;
		KOFIHMCFBEI kOFIHMCFBEI2 = default;
		if (kOFIHMCFBEI2 == null)
		{
		}
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		int num3 = 0;
	}

	[Token(Token = "0x6001573")]
	[Address(RVA = "0xC6A1E0", Offset = "0xC6A1E0", VA = "0xC6A1E0", Slot = "7")]
	public virtual void OnBackgroundClick()
	{
	}

	[Token(Token = "0x6001574")]
	[Address(RVA = "0xC6A214", Offset = "0xC6A214", VA = "0xC6A214")]
	[CompilerGenerated]
	private void JDIHMIJDNFC()
	{
		//IL_0007: Expected Obj, but got I4
		//IL_0010: Expected Obj, but got I4
		GameObject gameObject = default;
		if ((UnityEngine.Object)0 != gameObject)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
			GameObject gameObject2 = default;
			if ((object)gameObject2 == null)
			{
			}
			int active = 0;
			gameObject2.SetActive((byte)active != 0);
		}
	}
}
