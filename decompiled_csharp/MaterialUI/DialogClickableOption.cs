using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MaterialUI;

[Token(Token = "0x20000AD")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogClickableOption : MonoBehaviour, IPointerClickHandler, ISubmitHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40003FF")]
	private Action<int> JPCBJLFKODC;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000400")]
	private int CHDPFLNJEKP;

	[Token(Token = "0x17000134")]
	public Action<int> NMEDLLJFDCF
	{
		[Token(Token = "0x60011B4")]
		[Address(RVA = "0xA91C0C", Offset = "0xA91C0C", VA = "0xA91C0C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600119D")]
		[Address(RVA = "0xA91C14", Offset = "0xA91C14", VA = "0xA91C14")]
		set
		{
		}
	}

	[Token(Token = "0x17000135")]
	public int AFEDEFGICOJ
	{
		[Token(Token = "0x60011C8")]
		[Address(RVA = "0xA98916", Offset = "0xA98916", VA = "0xA98916")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60011B9")]
		[Address(RVA = "0xA91C00", Offset = "0xA91C00", VA = "0xA91C00")]
		set
		{
		}
	}

	[Token(Token = "0x6001172")]
	[Address(RVA = "0xA97D9E", Offset = "0xA97D9E", VA = "0xA97D9E", Slot = "6")]
	public void FALGLDNLNIP(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001173")]
	[Address(RVA = "0xA97DF9", Offset = "0xA97DF9", VA = "0xA97DF9")]
	public int BELJHCOPDKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001174")]
	[Address(RVA = "0xA97E01", Offset = "0xA97E01", VA = "0xA97E01", Slot = "7")]
	public void IBAILDIBGMI(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001175")]
	[Address(RVA = "0xA97E5C", Offset = "0xA97E5C", VA = "0xA97E5C")]
	public Action<int> GADPDAGDDMD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001176")]
	[Address(RVA = "0xA97E64", Offset = "0xA97E64", VA = "0xA97E64", Slot = "8")]
	public void BCDMMCMPJFO(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001177")]
	[Address(RVA = "0xA97EBF", Offset = "0xA97EBF", VA = "0xA97EBF")]
	public int PNNGJEPCCLM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001178")]
	[Address(RVA = "0xA97EC7", Offset = "0xA97EC7", VA = "0xA97EC7")]
	public void AKGOIDDCKNO(Action<int> PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001179")]
	[Address(RVA = "0xA97ED3", Offset = "0xA97ED3", VA = "0xA97ED3", Slot = "9")]
	public void IIHLECPJOCC(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x600117A")]
	[Address(RVA = "0xA92334", Offset = "0xA92334", VA = "0xA92334")]
	public void LJONHOLDDNM(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600117B")]
	[Address(RVA = "0xA97F2E", Offset = "0xA97F2E", VA = "0xA97F2E")]
	public Action<int> BAOOLMCNDMM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600117C")]
	[Address(RVA = "0xA97F36", Offset = "0xA97F36", VA = "0xA97F36")]
	public void GJMLAHGADGJ(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x600117D")]
	[Address(RVA = "0xA97F42", Offset = "0xA97F42", VA = "0xA97F42", Slot = "10")]
	public void IOFDOAOLAHJ(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600117E")]
	[Address(RVA = "0xA97F9D", Offset = "0xA97F9D", VA = "0xA97F9D", Slot = "11")]
	public void DEFLDMLCLAD(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x600117F")]
	[Address(RVA = "0xA97FF8", Offset = "0xA97FF8", VA = "0xA97FF8")]
	public void ICGJMHCGCDH(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001180")]
	[Address(RVA = "0xA98004", Offset = "0xA98004", VA = "0xA98004")]
	public void PEALMIEBFOH(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001181")]
	[Address(RVA = "0xA98010", Offset = "0xA98010", VA = "0xA98010")]
	public Action<int> ENJCADFKLLK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001182")]
	[Address(RVA = "0xA98018", Offset = "0xA98018", VA = "0xA98018", Slot = "12")]
	public void GGJGDKCLBCN(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001183")]
	[Address(RVA = "0xA98073", Offset = "0xA98073", VA = "0xA98073")]
	public int FLGFBPNIHCA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001184")]
	[Address(RVA = "0xA9807B", Offset = "0xA9807B", VA = "0xA9807B")]
	public int MLPJMKCIKJO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001185")]
	[Address(RVA = "0xA98083", Offset = "0xA98083", VA = "0xA98083", Slot = "13")]
	public void MDFHCGPEGLA(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001186")]
	[Address(RVA = "0xA980DE", Offset = "0xA980DE", VA = "0xA980DE")]
	public Action<int> MOLLKKNFBFP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001187")]
	[Address(RVA = "0xA980E6", Offset = "0xA980E6", VA = "0xA980E6")]
	public void ABIMDGOOPIM(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001188")]
	[Address(RVA = "0xA95501", Offset = "0xA95501", VA = "0xA95501")]
	public void HOLKAFJHCHM(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001189")]
	[Address(RVA = "0xA980F2", Offset = "0xA980F2", VA = "0xA980F2")]
	public void GFKFCGDHOBN(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600118A")]
	[Address(RVA = "0xA980FE", Offset = "0xA980FE", VA = "0xA980FE")]
	public int NHHAKIJPCPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600118B")]
	[Address(RVA = "0xA98106", Offset = "0xA98106", VA = "0xA98106")]
	public void FFCILCMEAEF(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x600118C")]
	[Address(RVA = "0xA98112", Offset = "0xA98112", VA = "0xA98112", Slot = "5")]
	public void OnSubmit(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x600118D")]
	[Address(RVA = "0xA9816D", Offset = "0xA9816D", VA = "0xA9816D")]
	public void OPOBDOKFCMD(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600118E")]
	[Address(RVA = "0xA9338F", Offset = "0xA9338F", VA = "0xA9338F")]
	public void KIFCAKOLIOM(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600118F")]
	[Address(RVA = "0xA98179", Offset = "0xA98179", VA = "0xA98179")]
	public void GLICAOBAPOI(Action<int> PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001190")]
	[Address(RVA = "0xA98185", Offset = "0xA98185", VA = "0xA98185", Slot = "14")]
	public void PNHPOINNEKJ(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001191")]
	[Address(RVA = "0xA9232C", Offset = "0xA9232C", VA = "0xA9232C")]
	public Action<int> KKLFDEKEAKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001192")]
	[Address(RVA = "0xA915BA", Offset = "0xA915BA", VA = "0xA915BA")]
	public void HMEDMAHDHJJ(Action<int> PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001193")]
	[Address(RVA = "0xA981E0", Offset = "0xA981E0", VA = "0xA981E0", Slot = "15")]
	public void HBHOGDHGEMJ(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001194")]
	[Address(RVA = "0xA9823B", Offset = "0xA9823B", VA = "0xA9823B")]
	public Action<int> PIAJIFGLDEK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001195")]
	[Address(RVA = "0xA98243", Offset = "0xA98243", VA = "0xA98243")]
	public void GKMCLKFEDAO(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001196")]
	[Address(RVA = "0xA9824F", Offset = "0xA9824F", VA = "0xA9824F")]
	public int IFMLBGHPMDC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001197")]
	[Address(RVA = "0xA98257", Offset = "0xA98257", VA = "0xA98257", Slot = "16")]
	public void LKIAODBMLOF(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001198")]
	[Address(RVA = "0xA982B2", Offset = "0xA982B2", VA = "0xA982B2")]
	public Action<int> KOOAOFHCJDD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001199")]
	[Address(RVA = "0xA982BA", Offset = "0xA982BA", VA = "0xA982BA", Slot = "17")]
	public void DHALKHJNCEC(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x600119A")]
	[Address(RVA = "0xA98315", Offset = "0xA98315", VA = "0xA98315")]
	public int APJOPKBGAGJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600119B")]
	[Address(RVA = "0xA90E24", Offset = "0xA90E24", VA = "0xA90E24")]
	public void JPKIJGPENCJ(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600119C")]
	[Address(RVA = "0xA915B2", Offset = "0xA915B2", VA = "0xA915B2")]
	public Action<int> JDKCFEOLHJK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600119E")]
	[Address(RVA = "0xA9831D", Offset = "0xA9831D", VA = "0xA9831D", Slot = "18")]
	public void KILALPLODAA(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600119F")]
	[Address(RVA = "0xA98378", Offset = "0xA98378", VA = "0xA98378", Slot = "19")]
	public void HHAAHEOCGMF(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011A0")]
	[Address(RVA = "0xA983D3", Offset = "0xA983D3", VA = "0xA983D3")]
	public void LPCMNKLNIKK(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x60011A1")]
	[Address(RVA = "0xA983DF", Offset = "0xA983DF", VA = "0xA983DF", Slot = "20")]
	public void BJBGDCONBBI(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011A2")]
	[Address(RVA = "0xA9843A", Offset = "0xA9843A", VA = "0xA9843A")]
	public void NHGFFNDHGDD(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011A3")]
	[Address(RVA = "0xA98446", Offset = "0xA98446", VA = "0xA98446")]
	public Action<int> CEKOBMAALFG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011A4")]
	[Address(RVA = "0xA9844E", Offset = "0xA9844E", VA = "0xA9844E", Slot = "21")]
	public void EKKLCMCCOGI(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011A5")]
	[Address(RVA = "0xA984A9", Offset = "0xA984A9", VA = "0xA984A9")]
	public void NJKFNFDHGFD(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011A6")]
	[Address(RVA = "0xA984B5", Offset = "0xA984B5", VA = "0xA984B5")]
	public Action<int> DIMKJDFHAHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011A7")]
	[Address(RVA = "0xA984BD", Offset = "0xA984BD", VA = "0xA984BD")]
	public Action<int> BIKOKBPACLL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011A8")]
	[Address(RVA = "0xA984C5", Offset = "0xA984C5", VA = "0xA984C5")]
	public int LLMCPBKKAPK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011A9")]
	[Address(RVA = "0xA97CF0", Offset = "0xA97CF0", VA = "0xA97CF0")]
	public DialogClickableOption()
	{
	}

	[SpecialName]
	[Token(Token = "0x60011AA")]
	[Address(RVA = "0xA984CD", Offset = "0xA984CD", VA = "0xA984CD")]
	public void KGDLPDHICLK(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011AB")]
	[Address(RVA = "0xA954F9", Offset = "0xA954F9", VA = "0xA954F9")]
	public Action<int> OEFPOFNEPAC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011AC")]
	[Address(RVA = "0xA984D9", Offset = "0xA984D9", VA = "0xA984D9", Slot = "22")]
	public void JCKEBJGBMDN(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60011AD")]
	[Address(RVA = "0xA98534", Offset = "0xA98534", VA = "0xA98534", Slot = "23")]
	public void HFIIPIIKAGG(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011AE")]
	[Address(RVA = "0xA9858F", Offset = "0xA9858F", VA = "0xA9858F")]
	public Action<int> JOABDEEEFGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011AF")]
	[Address(RVA = "0xA98597", Offset = "0xA98597", VA = "0xA98597", Slot = "24")]
	public void MKFDPMNHDGA(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011B0")]
	[Address(RVA = "0xA96AF3", Offset = "0xA96AF3", VA = "0xA96AF3")]
	public void GBKLLNGNPLB(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011B1")]
	[Address(RVA = "0xA985F2", Offset = "0xA985F2", VA = "0xA985F2")]
	public Action<int> EOJFACEBCIL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011B2")]
	[Address(RVA = "0xA985FA", Offset = "0xA985FA", VA = "0xA985FA", Slot = "25")]
	public void JNAOKIHCNDJ(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011B3")]
	[Address(RVA = "0xA98655", Offset = "0xA98655", VA = "0xA98655")]
	public void EHLNMOKJNLI(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011B5")]
	[Address(RVA = "0xA93CE2", Offset = "0xA93CE2", VA = "0xA93CE2")]
	public void GJJIMKEPHAM(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x60011B6")]
	[Address(RVA = "0xA98661", Offset = "0xA98661", VA = "0xA98661", Slot = "26")]
	public void GOPGKGEGPHN(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60011B7")]
	[Address(RVA = "0xA986BC", Offset = "0xA986BC", VA = "0xA986BC", Slot = "4")]
	public void OnPointerClick(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011B8")]
	[Address(RVA = "0xA98717", Offset = "0xA98717", VA = "0xA98717")]
	public int FGBBELGMIAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011BA")]
	[Address(RVA = "0xA9871F", Offset = "0xA9871F", VA = "0xA9871F", Slot = "27")]
	public void KGNAKDGFHNE(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011BB")]
	[Address(RVA = "0xA915A6", Offset = "0xA915A6", VA = "0xA915A6")]
	public void DCIFOIKKDKD(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x60011BC")]
	[Address(RVA = "0xA9877A", Offset = "0xA9877A", VA = "0xA9877A", Slot = "28")]
	public void BFAGMMGHGNG(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60011BD")]
	[Address(RVA = "0xA987D5", Offset = "0xA987D5", VA = "0xA987D5", Slot = "29")]
	public void IENCBAGIMPA(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011BE")]
	[Address(RVA = "0xA98830", Offset = "0xA98830", VA = "0xA98830")]
	public void IPKMEHJLFNO(Action<int> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60011BF")]
	[Address(RVA = "0xA9883C", Offset = "0xA9883C", VA = "0xA9883C", Slot = "30")]
	public void EDMGINNPNBD(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011C0")]
	[Address(RVA = "0xA92B42", Offset = "0xA92B42", VA = "0xA92B42")]
	public void DCBEHMCKCJB(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011C1")]
	[Address(RVA = "0xA98897", Offset = "0xA98897", VA = "0xA98897")]
	public void IEFCPDNDOJN(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011C2")]
	[Address(RVA = "0xA92320", Offset = "0xA92320", VA = "0xA92320")]
	public void AINOMAIEHLK(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011C3")]
	[Address(RVA = "0xA988A3", Offset = "0xA988A3", VA = "0xA988A3")]
	public int HNGKMGIJALB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011C4")]
	[Address(RVA = "0xA988AB", Offset = "0xA988AB", VA = "0xA988AB", Slot = "31")]
	public void IJMLEMFAADB(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011C5")]
	[Address(RVA = "0xA98906", Offset = "0xA98906", VA = "0xA98906")]
	public int BGEOMGOMKLK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011C6")]
	[Address(RVA = "0xA9890E", Offset = "0xA9890E", VA = "0xA9890E")]
	public Action<int> MKMNBHIONBM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011C7")]
	[Address(RVA = "0xA96AFF", Offset = "0xA96AFF", VA = "0xA96AFF")]
	public void ENLKIODJJGF(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011C9")]
	[Address(RVA = "0xA9891E", Offset = "0xA9891E", VA = "0xA9891E")]
	public int DHBILFMPMAD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011CA")]
	[Address(RVA = "0xA98926", Offset = "0xA98926", VA = "0xA98926")]
	public int EDJGLNAKPKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011CB")]
	[Address(RVA = "0xA90E30", Offset = "0xA90E30", VA = "0xA90E30")]
	public Action<int> EBHGJKIOHNH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011CC")]
	[Address(RVA = "0xA9892E", Offset = "0xA9892E", VA = "0xA9892E")]
	public void IDJFKIEAKED(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011CD")]
	[Address(RVA = "0xA970D8", Offset = "0xA970D8", VA = "0xA970D8")]
	public void MGNIBKOCDME(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011CE")]
	[Address(RVA = "0xA9339B", Offset = "0xA9339B", VA = "0xA9339B")]
	public Action<int> HOEFNPFHFBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011CF")]
	[Address(RVA = "0xA9893A", Offset = "0xA9893A", VA = "0xA9893A", Slot = "32")]
	public void HLBPJPKGDBE(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60011D0")]
	[Address(RVA = "0xA98995", Offset = "0xA98995", VA = "0xA98995", Slot = "33")]
	public void EJIAIONAGJM(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011D1")]
	[Address(RVA = "0xA970CC", Offset = "0xA970CC", VA = "0xA970CC")]
	public void KKIIOLODNKH(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011D2")]
	[Address(RVA = "0xA989F0", Offset = "0xA989F0", VA = "0xA989F0")]
	public Action<int> HHIAJNJBBAH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011D3")]
	[Address(RVA = "0xA93CEE", Offset = "0xA93CEE", VA = "0xA93CEE")]
	public Action<int> HBBJMDIBLOM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011D4")]
	[Address(RVA = "0xA989F8", Offset = "0xA989F8", VA = "0xA989F8", Slot = "34")]
	public void IGGKAOEEHIN(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011D5")]
	[Address(RVA = "0xA92B2E", Offset = "0xA92B2E", VA = "0xA92B2E")]
	public void FMBIOJOOGDA(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x60011D6")]
	[Address(RVA = "0xA98A53", Offset = "0xA98A53", VA = "0xA98A53", Slot = "35")]
	public void OBIOGKIHHLN(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60011D7")]
	[Address(RVA = "0xA98AAE", Offset = "0xA98AAE", VA = "0xA98AAE", Slot = "36")]
	public void PENLHHFPHIG(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011D8")]
	[Address(RVA = "0xA98B09", Offset = "0xA98B09", VA = "0xA98B09")]
	public int CIDAPNMOJAC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011D9")]
	[Address(RVA = "0xA94F56", Offset = "0xA94F56", VA = "0xA94F56")]
	public void OKDJDKAEEAB(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011DA")]
	[Address(RVA = "0xA98B11", Offset = "0xA98B11", VA = "0xA98B11")]
	public int OOLKPMLIDCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011DB")]
	[Address(RVA = "0xA98B19", Offset = "0xA98B19", VA = "0xA98B19")]
	public int CCPKMLLPHCP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011DC")]
	[Address(RVA = "0xA98B21", Offset = "0xA98B21", VA = "0xA98B21", Slot = "37")]
	public void KHJIBLOBCKO(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011DD")]
	[Address(RVA = "0xA90E38", Offset = "0xA90E38", VA = "0xA90E38")]
	public void KLAMPKIHKJK(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011DE")]
	[Address(RVA = "0xA98B7C", Offset = "0xA98B7C", VA = "0xA98B7C")]
	public int CIMMAIGMFMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011DF")]
	[Address(RVA = "0xA92B3A", Offset = "0xA92B3A", VA = "0xA92B3A")]
	public Action<int> GDELBGLHBJG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011E0")]
	[Address(RVA = "0xA954ED", Offset = "0xA954ED", VA = "0xA954ED")]
	public void BLELKHMMABM(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011E1")]
	[Address(RVA = "0xA98B84", Offset = "0xA98B84", VA = "0xA98B84")]
	public int INAGALLACKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011E2")]
	[Address(RVA = "0xA94F4E", Offset = "0xA94F4E", VA = "0xA94F4E")]
	public Action<int> IBCCHHMCDDD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011E3")]
	[Address(RVA = "0xA98B8C", Offset = "0xA98B8C", VA = "0xA98B8C")]
	public int LFIOBAOHAOO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011E4")]
	[Address(RVA = "0xA93CF6", Offset = "0xA93CF6", VA = "0xA93CF6")]
	public void GMFCCOICFKF(Action<int> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60011E5")]
	[Address(RVA = "0xA98B94", Offset = "0xA98B94", VA = "0xA98B94", Slot = "38")]
	public void KGDDLODMOPM(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60011E6")]
	[Address(RVA = "0xA98BEF", Offset = "0xA98BEF", VA = "0xA98BEF", Slot = "39")]
	public void HJGCCFDMPJE(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60011E7")]
	[Address(RVA = "0xA98C4A", Offset = "0xA98C4A", VA = "0xA98C4A", Slot = "40")]
	public void FMHDMLCBNPI(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011E8")]
	[Address(RVA = "0xA98CA5", Offset = "0xA98CA5", VA = "0xA98CA5")]
	public Action<int> PHNFAFAMACF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011E9")]
	[Address(RVA = "0xA98CAD", Offset = "0xA98CAD", VA = "0xA98CAD")]
	public int MPILLIMHJGD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011EA")]
	[Address(RVA = "0xA98CB5", Offset = "0xA98CB5", VA = "0xA98CB5")]
	public Action<int> GEHAIDJOEHC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011EB")]
	[Address(RVA = "0xA98CBD", Offset = "0xA98CBD", VA = "0xA98CBD")]
	public void FJIAMMBKKMP(int PIABGLFGICC)
	{
	}
}
