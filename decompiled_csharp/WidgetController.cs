using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x2000173")]
public class WidgetController : UIBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, ISubmitHandler, IEventSystemHandler
{
	[Token(Token = "0x4000DB5")]
	public static int focusFrame;

	[Token(Token = "0x4000DB6")]
	public static GameObject holdedWidget;

	[Token(Token = "0x4000DB7")]
	public static bool isSnapEnabled;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000DB8")]
	public bool isFocused;

	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x4000DB9")]
	protected bool IEJEFJHNEAA;

	[Token(Token = "0x6003C4C")]
	[Address(RVA = "0x9B2F4A", Offset = "0x9B2F4A", VA = "0x9B2F4A", Slot = "24")]
	public void EEONJEPJMKI(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		switch (inputButton)
		{
		}
	}

	[Token(Token = "0x6003C4D")]
	[Address(RVA = "0x9B2FD7", Offset = "0x9B2FD7", VA = "0x9B2FD7", Slot = "25")]
	protected virtual void BCGOMAAMABL()
	{
	}

	[Token(Token = "0x6003C4E")]
	[Address(RVA = "0x9B2FD8", Offset = "0x9B2FD8", VA = "0x9B2FD8", Slot = "26")]
	public virtual int IECDKJMEMHP()
	{
		return 0;
	}

	[Token(Token = "0x6003C4F")]
	[Address(RVA = "0x9B2FDB", Offset = "0x9B2FDB", VA = "0x9B2FDB", Slot = "27")]
	protected virtual void EEKMFONFNJF()
	{
	}

	[Token(Token = "0x6003C50")]
	[Address(RVA = "0x9B2FDC", Offset = "0x9B2FDC", VA = "0x9B2FDC", Slot = "28")]
	public void PDJKILJKEMF(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		if (inputButton != PointerEventData.InputButton.Left)
		{
		}
	}

	[Token(Token = "0x6003C51")]
	[Address(RVA = "0x9B3094", Offset = "0x9B3094", VA = "0x9B3094", Slot = "29")]
	protected virtual void AMEDHGFANGI()
	{
	}

	[Token(Token = "0x6003C52")]
	[Address(RVA = "0x9B3095", Offset = "0x9B3095", VA = "0x9B3095", Slot = "30")]
	protected virtual void PKIGCBGJBBP()
	{
	}

	[Token(Token = "0x6003C53")]
	[Address(RVA = "0x9B3096", Offset = "0x9B3096", VA = "0x9B3096", Slot = "17")]
	public void OnDrop(PointerEventData NAKODJHDHML)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003C54")]
	[Address(RVA = "0x9B34EB", Offset = "0x9B34EB", VA = "0x9B34EB", Slot = "31")]
	public void PKCFOMJNHGK(BaseEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x6003C55")]
	[Address(RVA = "0x9B35CC", Offset = "0x9B35CC", VA = "0x9B35CC", Slot = "32")]
	protected virtual void FIECMGKAOBP(bool CGAEOPFMMII)
	{
	}

	[Token(Token = "0x6003C56")]
	[Address(RVA = "0x9B35CD", Offset = "0x9B35CD", VA = "0x9B35CD", Slot = "33")]
	protected virtual void DMKHMOLEJDL()
	{
	}

	[Token(Token = "0x6003C57")]
	[Address(RVA = "0x9B35CE", Offset = "0x9B35CE", VA = "0x9B35CE", Slot = "34")]
	public virtual void DJPNDCCOHJB(int IEEAKPOBBOI)
	{
	}

	[Token(Token = "0x6003C58")]
	[Address(RVA = "0x9B35CF", Offset = "0x9B35CF", VA = "0x9B35CF", Slot = "35")]
	protected virtual void KIGKMCOJANE()
	{
	}

	[Token(Token = "0x6003C59")]
	[Address(RVA = "0x9B35D0", Offset = "0x9B35D0", VA = "0x9B35D0", Slot = "36")]
	protected virtual void FABKMPHEBPB()
	{
	}

	[Token(Token = "0x6003C5A")]
	[Address(RVA = "0x9B35D1", Offset = "0x9B35D1", VA = "0x9B35D1")]
	public bool LGHOPLCLDHA()
	{
		return true;
	}

	[Token(Token = "0x6003C5B")]
	[Address(RVA = "0x9B35E7", Offset = "0x9B35E7", VA = "0x9B35E7", Slot = "37")]
	protected virtual void OAJAFMGNAKL()
	{
	}

	[Token(Token = "0x6003C5C")]
	[Address(RVA = "0x9B35E8", Offset = "0x9B35E8", VA = "0x9B35E8", Slot = "38")]
	protected virtual void CBEJPPKIOCG()
	{
	}

	[Token(Token = "0x6003C5D")]
	[Address(RVA = "0x9B35E9", Offset = "0x9B35E9", VA = "0x9B35E9", Slot = "39")]
	public virtual int DOGDPEIPIPL()
	{
		int num = 0;
		return num + 1;
	}

	[Token(Token = "0x6003C5E")]
	[Address(RVA = "0x9B35ED", Offset = "0x9B35ED", VA = "0x9B35ED", Slot = "40")]
	protected virtual void IAPJCBPADKA()
	{
	}

	[Token(Token = "0x6003C5F")]
	[Address(RVA = "0x9B35EE", Offset = "0x9B35EE", VA = "0x9B35EE", Slot = "19")]
	public void OnPointerExit(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		int frameCount = Time.frameCount;
		int num2 = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6003C60")]
	[Address(RVA = "0x9B3704", Offset = "0x9B3704", VA = "0x9B3704", Slot = "41")]
	public virtual void CMFBOAAOLCB(int IEEAKPOBBOI)
	{
	}

	[Token(Token = "0x6003C61")]
	[Address(RVA = "0x9B3705", Offset = "0x9B3705", VA = "0x9B3705", Slot = "42")]
	protected virtual void AAMFKIPLJGP()
	{
	}

	[Token(Token = "0x6003C62")]
	[Address(RVA = "0x9B3706", Offset = "0x9B3706", VA = "0x9B3706", Slot = "43")]
	public void MPDHAFBGGIB(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		int frameCount = Time.frameCount;
		int num2 = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6003C63")]
	[Address(RVA = "0x9B381E", Offset = "0x9B381E", VA = "0x9B381E", Slot = "44")]
	public virtual int Get()
	{
		return 0;
	}

	[Token(Token = "0x6003C64")]
	[Address(RVA = "0x9B3821", Offset = "0x9B3821", VA = "0x9B3821", Slot = "45")]
	protected virtual void IDGGKFDJFLI(bool CGAEOPFMMII)
	{
	}

	[Token(Token = "0x6003C65")]
	[Address(RVA = "0x9B3822", Offset = "0x9B3822", VA = "0x9B3822", Slot = "46")]
	protected virtual void ICIMNHIFMBC()
	{
		if (!Input.GetMouseButtonDown(0))
		{
		}
	}

	[Token(Token = "0x6003C66")]
	[Address(RVA = "0x9B38B4", Offset = "0x9B38B4", VA = "0x9B38B4", Slot = "47")]
	protected virtual void PBHPKCNNAJM()
	{
	}

	[Token(Token = "0x6003C67")]
	[Address(RVA = "0x9B38B5", Offset = "0x9B38B5", VA = "0x9B38B5", Slot = "48")]
	public virtual int OKBLPHKONKM()
	{
		int num = 0;
		return num + 1;
	}

	[Token(Token = "0x6003C68")]
	[Address(RVA = "0x9B38B9", Offset = "0x9B38B9", VA = "0x9B38B9", Slot = "49")]
	public virtual void IJNGJNCNDAE(int IEEAKPOBBOI)
	{
	}

	[Token(Token = "0x6003C69")]
	[Address(RVA = "0x9B38BA", Offset = "0x9B38BA", VA = "0x9B38BA")]
	public bool UnFocus()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003C6A")]
	[Address(RVA = "0x9B38D2", Offset = "0x9B38D2", VA = "0x9B38D2")]
	public WidgetController()
	{
	}

	[Token(Token = "0x6003C6B")]
	[Address(RVA = "0x9B38F8", Offset = "0x9B38F8", VA = "0x9B38F8", Slot = "50")]
	protected virtual void GNJBOJNIEKA()
	{
	}

	[Token(Token = "0x6003C6C")]
	[Address(RVA = "0x9B38F9", Offset = "0x9B38F9", VA = "0x9B38F9", Slot = "51")]
	protected virtual void Update()
	{
		if (!Input.GetMouseButtonDown(0))
		{
		}
	}

	[Token(Token = "0x6003C6D")]
	[Address(RVA = "0x9B398B", Offset = "0x9B398B", VA = "0x9B398B", Slot = "52")]
	protected virtual void HLKIMDLLKPM()
	{
	}

	[Token(Token = "0x6003C6E")]
	[Address(RVA = "0x9B398C", Offset = "0x9B398C", VA = "0x9B398C", Slot = "53")]
	protected virtual void HEMNAKJJNJM()
	{
	}

	[Token(Token = "0x6003C6F")]
	[Address(RVA = "0x9B398D", Offset = "0x9B398D", VA = "0x9B398D", Slot = "54")]
	protected virtual void IPEKBDEILHB()
	{
	}

	[Token(Token = "0x6003C70")]
	[Address(RVA = "0x9B398E", Offset = "0x9B398E", VA = "0x9B398E", Slot = "55")]
	protected virtual void JBIFGEMHGLO()
	{
	}

	[Token(Token = "0x6003C71")]
	[Address(RVA = "0x9B398F", Offset = "0x9B398F", VA = "0x9B398F", Slot = "56")]
	protected virtual void OPIPFAKPEGL()
	{
	}

	[Token(Token = "0x6003C72")]
	[Address(RVA = "0x9B3990", Offset = "0x9B3990", VA = "0x9B3990", Slot = "57")]
	protected virtual void OFCJBLOJMMG()
	{
	}

	[Token(Token = "0x6003C73")]
	[Address(RVA = "0x9B3991", Offset = "0x9B3991", VA = "0x9B3991", Slot = "23")]
	public void OnSubmit(BaseEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x6003C74")]
	[Address(RVA = "0x9B3A72", Offset = "0x9B3A72", VA = "0x9B3A72", Slot = "58")]
	protected virtual void JNFGOHPCPHB()
	{
	}

	[Token(Token = "0x6003C75")]
	[Address(RVA = "0x9B3A73", Offset = "0x9B3A73", VA = "0x9B3A73", Slot = "59")]
	protected virtual void CEKFLCCMJHJ()
	{
	}

	[Token(Token = "0x6003C76")]
	[Address(RVA = "0x9B3A74", Offset = "0x9B3A74", VA = "0x9B3A74", Slot = "60")]
	public void BFAGMMGHGNG(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		switch (inputButton)
		{
		}
	}

	[Token(Token = "0x6003C77")]
	[Address(RVA = "0x9B3AE5", Offset = "0x9B3AE5", VA = "0x9B3AE5", Slot = "61")]
	protected virtual void MCHLLHDCLLF()
	{
		if (!Input.GetMouseButtonDown(0))
		{
		}
	}

	[Token(Token = "0x6003C78")]
	[Address(RVA = "0x9B3B77", Offset = "0x9B3B77", VA = "0x9B3B77", Slot = "62")]
	protected virtual void FJODMPANIMC()
	{
	}

	[Token(Token = "0x6003C79")]
	[Address(RVA = "0x9B3B78", Offset = "0x9B3B78", VA = "0x9B3B78", Slot = "63")]
	protected virtual void HFPBKPBBAGC(bool CGAEOPFMMII)
	{
	}

	[Token(Token = "0x6003C7A")]
	[Address(RVA = "0x9B3B79", Offset = "0x9B3B79", VA = "0x9B3B79", Slot = "64")]
	public virtual void CLCIEOJLHIP(int IEEAKPOBBOI)
	{
	}

	[Token(Token = "0x6003C7B")]
	[Address(RVA = "0x9B3B7A", Offset = "0x9B3B7A", VA = "0x9B3B7A", Slot = "65")]
	protected virtual void LEDDFNAPCCC()
	{
	}

	[Token(Token = "0x6003C7C")]
	[Address(RVA = "0x9B3B7B", Offset = "0x9B3B7B", VA = "0x9B3B7B", Slot = "66")]
	protected virtual void CNIKCLDLGFE()
	{
	}

	[Token(Token = "0x6003C7D")]
	[Address(RVA = "0x9B3B7C", Offset = "0x9B3B7C", VA = "0x9B3B7C", Slot = "67")]
	protected virtual void NKLPGBPKAIJ()
	{
	}

	[Token(Token = "0x6003C7E")]
	[Address(RVA = "0x9B3B7D", Offset = "0x9B3B7D", VA = "0x9B3B7D", Slot = "68")]
	public void HHJNABIIDND(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		switch (inputButton)
		{
		}
	}

	[Token(Token = "0x6003C7F")]
	[Address(RVA = "0x9B3BF3", Offset = "0x9B3BF3", VA = "0x9B3BF3", Slot = "69")]
	public void KAECMLBLJLH(PointerEventData NAKODJHDHML)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003C80")]
	[Address(RVA = "0x9B4048", Offset = "0x9B4048", VA = "0x9B4048", Slot = "70")]
	protected virtual void HAFPFKFFIOC()
	{
	}

	[Token(Token = "0x6003C81")]
	[Address(RVA = "0x9B4049", Offset = "0x9B4049", VA = "0x9B4049", Slot = "71")]
	protected virtual void HFBBIBHFKCO()
	{
	}

	[Token(Token = "0x6003C82")]
	[Address(RVA = "0x9B404A", Offset = "0x9B404A", VA = "0x9B404A", Slot = "72")]
	protected virtual void BHGOMONDMFN()
	{
	}

	[Token(Token = "0x6003C83")]
	[Address(RVA = "0x9B404B", Offset = "0x9B404B", VA = "0x9B404B", Slot = "21")]
	public void OnPointerUp(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		if (inputButton != PointerEventData.InputButton.Left)
		{
		}
	}

	[Token(Token = "0x6003C84")]
	[Address(RVA = "0x9B40AF", Offset = "0x9B40AF", VA = "0x9B40AF")]
	public bool HJCGIKPPHME()
	{
		return true;
	}

	[Token(Token = "0x6003C85")]
	[Address(RVA = "0x9B40C5", Offset = "0x9B40C5", VA = "0x9B40C5", Slot = "73")]
	protected virtual void PCAKMDAGFEJ()
	{
	}

	[Token(Token = "0x6003C86")]
	[Address(RVA = "0x9B40C6", Offset = "0x9B40C6", VA = "0x9B40C6", Slot = "74")]
	protected virtual void FIGCMBFBCEP()
	{
	}

	[Token(Token = "0x6003C87")]
	[Address(RVA = "0x9B40C7", Offset = "0x9B40C7", VA = "0x9B40C7", Slot = "20")]
	public void OnPointerDown(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		if (inputButton != PointerEventData.InputButton.Left)
		{
		}
	}

	[Token(Token = "0x6003C88")]
	[Address(RVA = "0x9B417F", Offset = "0x9B417F", VA = "0x9B417F", Slot = "75")]
	public void DMCLNEFIECF(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		int frameCount = Time.frameCount;
		int num2 = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6003C89")]
	[Address(RVA = "0x9B4295", Offset = "0x9B4295", VA = "0x9B4295", Slot = "76")]
	protected virtual void NBEFBIJEBBI()
	{
	}

	[Token(Token = "0x6003C8A")]
	[Address(RVA = "0x9B4296", Offset = "0x9B4296", VA = "0x9B4296", Slot = "77")]
	protected virtual void FAGOJKLJHNC()
	{
	}

	[Token(Token = "0x6003C8B")]
	[Address(RVA = "0x9B4297", Offset = "0x9B4297", VA = "0x9B4297", Slot = "78")]
	protected virtual void MJLCPKPNKHO()
	{
	}

	[Token(Token = "0x6003C8C")]
	[Address(RVA = "0x9B4298", Offset = "0x9B4298", VA = "0x9B4298", Slot = "79")]
	protected virtual void NKLMPOHILJC()
	{
	}

	[Token(Token = "0x6003C8D")]
	[Address(RVA = "0x9B4299", Offset = "0x9B4299", VA = "0x9B4299", Slot = "80")]
	protected virtual void OFACFAHNDFA(bool CGAEOPFMMII)
	{
	}

	[Token(Token = "0x6003C8E")]
	[Address(RVA = "0x9B429A", Offset = "0x9B429A", VA = "0x9B429A", Slot = "81")]
	protected virtual void KPLKKHHMGKG()
	{
	}

	[Token(Token = "0x6003C8F")]
	[Address(RVA = "0x9B429B", Offset = "0x9B429B", VA = "0x9B429B", Slot = "82")]
	protected virtual void PDPPIBAFGKO()
	{
	}

	[Token(Token = "0x6003C90")]
	[Address(RVA = "0x9B429C", Offset = "0x9B429C", VA = "0x9B429C", Slot = "83")]
	protected virtual void DJEFPGGOLDF(bool CGAEOPFMMII)
	{
	}

	[Token(Token = "0x6003C91")]
	[Address(RVA = "0x9B345E", Offset = "0x9B345E", VA = "0x9B345E", Slot = "22")]
	public void OnPointerClick(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		switch (inputButton)
		{
		}
	}

	[Token(Token = "0x6003C92")]
	[Address(RVA = "0x9B429D", Offset = "0x9B429D", VA = "0x9B429D", Slot = "84")]
	protected virtual void DIGLANBCNBH()
	{
	}

	[Token(Token = "0x6003C93")]
	[Address(RVA = "0x9B429E", Offset = "0x9B429E", VA = "0x9B429E", Slot = "85")]
	protected virtual void EGMBADLHGOD()
	{
	}

	[Token(Token = "0x6003C94")]
	[Address(RVA = "0x9B429F", Offset = "0x9B429F", VA = "0x9B429F", Slot = "86")]
	public virtual void Set(int IEEAKPOBBOI)
	{
	}

	[Token(Token = "0x6003C95")]
	[Address(RVA = "0x9B42A0", Offset = "0x9B42A0", VA = "0x9B42A0", Slot = "87")]
	protected virtual void DBBEGHOOMBA()
	{
	}

	[Token(Token = "0x6003C96")]
	[Address(RVA = "0x9B3FBB", Offset = "0x9B3FBB", VA = "0x9B3FBB", Slot = "88")]
	public void KGNAKDGFHNE(PointerEventData NAKODJHDHML)
	{
		PointerEventData.InputButton inputButton = default;
		switch (inputButton)
		{
		}
	}

	[Token(Token = "0x6003C97")]
	[Address(RVA = "0x9B42A1", Offset = "0x9B42A1", VA = "0x9B42A1", Slot = "89")]
	protected virtual void JOOELJIGDFA()
	{
	}

	[Token(Token = "0x6003C98")]
	[Address(RVA = "0x9B42A2", Offset = "0x9B42A2", VA = "0x9B42A2", Slot = "18")]
	public void OnPointerEnter(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		int frameCount = Time.frameCount;
	}

	[Token(Token = "0x6003C9A")]
	[Address(RVA = "0x9B43F9", Offset = "0x9B43F9", VA = "0x9B43F9", Slot = "90")]
	protected virtual void JNGLLFDKKPD()
	{
		if (!Input.GetMouseButtonDown(0))
		{
		}
	}

	[Token(Token = "0x6003C9B")]
	[Address(RVA = "0x9B448A", Offset = "0x9B448A", VA = "0x9B448A", Slot = "91")]
	public virtual void FJFHBCMKBMH(int IEEAKPOBBOI)
	{
	}
}
