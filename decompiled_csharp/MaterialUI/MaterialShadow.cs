using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MaterialUI;

[Token(Token = "0x200009E")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MaterialShadow : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IEventSystemHandler
{
	[Token(Token = "0x200009F")]
	public enum CABLKIODCKA
	{
		[Token(Token = "0x4000399")]
		Hovered,
		[Token(Token = "0x400039A")]
		Clicked
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000392")]
	[SerializeField]
	private AnimatedShadow[] m_AnimatedShadows;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000393")]
	[SerializeField]
	[Attribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	private int m_ShadowNormalSize;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000394")]
	[Attribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	[SerializeField]
	private int m_ShadowActiveSize;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000395")]
	[SerializeField]
	private CABLKIODCKA m_ShadowsActiveWhen;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000396")]
	[SerializeField]
	private bool m_IsEnabled;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000397")]
	private int HEMPJLHJMHO;

	[Token(Token = "0x170000CC")]
	public AnimatedShadow[] PFOEKKBELAK
	{
		[Token(Token = "0x6000D8D")]
		[Address(RVA = "0xA04C54", Offset = "0xA04C54", VA = "0xA04C54")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DB2")]
		[Address(RVA = "0xA05176", Offset = "0xA05176", VA = "0xA05176")]
		set
		{
		}
	}

	[Token(Token = "0x170000CD")]
	public int JHMGFBIPIKB
	{
		[Token(Token = "0x6000D87")]
		[Address(RVA = "0xA048B4", Offset = "0xA048B4", VA = "0xA048B4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DA4")]
		[Address(RVA = "0xA04F05", Offset = "0xA04F05", VA = "0xA04F05")]
		set
		{
		}
	}

	[Token(Token = "0x170000CE")]
	public int MDLNPLOOJOI
	{
		[Token(Token = "0x6000D80")]
		[Address(RVA = "0xA0486F", Offset = "0xA0486F", VA = "0xA0486F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DA8")]
		[Address(RVA = "0xA04F90", Offset = "0xA04F90", VA = "0xA04F90")]
		set
		{
		}
	}

	[Token(Token = "0x170000CF")]
	public CABLKIODCKA JFGHFKGGFPN
	{
		[Token(Token = "0x6000D7F")]
		[Address(RVA = "0xA04867", Offset = "0xA04867", VA = "0xA04867")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000D89")]
		[Address(RVA = "0xA04BC4", Offset = "0xA04BC4", VA = "0xA04BC4")]
		set
		{
		}
	}

	[Token(Token = "0x170000D0")]
	public bool HLFBCBJGBLJ
	{
		[Token(Token = "0x6000DA2")]
		[Address(RVA = "0xA04EF0", Offset = "0xA04EF0", VA = "0xA04EF0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000D8E")]
		[Address(RVA = "0xA04C5C", Offset = "0xA04C5C", VA = "0xA04C5C")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000D81")]
	[Address(RVA = "0xA04877", Offset = "0xA04877", VA = "0xA04877")]
	public void DCCFABKOMFE(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000D82")]
	[Address(RVA = "0xA04883", Offset = "0xA04883", VA = "0xA04883")]
	private void Update()
	{
	}

	[Token(Token = "0x6000D83")]
	[Address(RVA = "0xA0497E", Offset = "0xA0497E", VA = "0xA0497E", Slot = "10")]
	public void KHMAJPCPOKA(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000D84")]
	[Address(RVA = "0xA04A76", Offset = "0xA04A76", VA = "0xA04A76", Slot = "11")]
	public void LKFHJJFCKLO(PointerEventData POHHONDPJEJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000D85")]
	[Address(RVA = "0xA04B65", Offset = "0xA04B65", VA = "0xA04B65")]
	public bool LDKKCAJAMLF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000D86")]
	[Address(RVA = "0xA04B6E", Offset = "0xA04B6E", VA = "0xA04B6E", Slot = "12")]
	public void EHAJIKGPFHI(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000D88")]
	[Address(RVA = "0xA04B9C", Offset = "0xA04B9C", VA = "0xA04B9C", Slot = "7")]
	public void OnPointerExit(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000D8A")]
	[Address(RVA = "0xA04BD0", Offset = "0xA04BD0", VA = "0xA04BD0", Slot = "4")]
	public void OnPointerEnter(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000D8B")]
	[Address(RVA = "0xA04BFE", Offset = "0xA04BFE", VA = "0xA04BFE", Slot = "6")]
	public void OnPointerUp(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000D8C")]
	[Address(RVA = "0xA04C2C", Offset = "0xA04C2C", VA = "0xA04C2C", Slot = "13")]
	public void FAHOHAINGKG(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000D8F")]
	[Address(RVA = "0xA04C68", Offset = "0xA04C68", VA = "0xA04C68", Slot = "8")]
	public void OnSelect(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000D90")]
	[Address(RVA = "0xA049AC", Offset = "0xA049AC", VA = "0xA049AC")]
	public CABLKIODCKA BHBJFONIALC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000D91")]
	[Address(RVA = "0xA04C96", Offset = "0xA04C96", VA = "0xA04C96")]
	public AnimatedShadow[] NLHCCMJFEJE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000D92")]
	[Address(RVA = "0xA04C9E", Offset = "0xA04C9E", VA = "0xA04C9E", Slot = "5")]
	public void OnPointerDown(PointerEventData POHHONDPJEJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000D93")]
	[Address(RVA = "0xA04CCC", Offset = "0xA04CCC", VA = "0xA04CCC")]
	public void HDJOFJAEPOG(CABLKIODCKA PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000D94")]
	[Address(RVA = "0xA04AAC", Offset = "0xA04AAC", VA = "0xA04AAC")]
	public void DIKLNPOIGDK(int OHBAGIDDBFJ)
	{
		int num = 0;
		int num2 = 0;
		num++;
	}

	[Token(Token = "0x6000D95")]
	[Address(RVA = "0xA04CE1", Offset = "0xA04CE1", VA = "0xA04CE1")]
	public MaterialShadow()
	{
	}

	[Token(Token = "0x6000D96")]
	[Address(RVA = "0xA04D21", Offset = "0xA04D21", VA = "0xA04D21", Slot = "9")]
	public void OnDeselect(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000D97")]
	[Address(RVA = "0xA04D49", Offset = "0xA04D49", VA = "0xA04D49")]
	public void NDAFOINKNKB(AnimatedShadow[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000D98")]
	[Address(RVA = "0xA04D55", Offset = "0xA04D55", VA = "0xA04D55")]
	public int FKCJCKBKDHB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000D99")]
	[Address(RVA = "0xA04D5D", Offset = "0xA04D5D", VA = "0xA04D5D")]
	private void JDEIPGIKPIA()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000D9A")]
	[Address(RVA = "0xA04DB4", Offset = "0xA04DB4", VA = "0xA04DB4")]
	public int BAOOOICHMJJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000D9B")]
	[Address(RVA = "0xA04DBC", Offset = "0xA04DBC", VA = "0xA04DBC", Slot = "14")]
	public void OAILHAMNGDM(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000D9C")]
	[Address(RVA = "0xA04DF2", Offset = "0xA04DF2", VA = "0xA04DF2")]
	private void FNPEFLECJMD()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000D9D")]
	[Address(RVA = "0xA04AA4", Offset = "0xA04AA4", VA = "0xA04AA4")]
	public int PPEDHHKEEDN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000D9E")]
	[Address(RVA = "0xA04CD8", Offset = "0xA04CD8", VA = "0xA04CD8")]
	public bool EIEDOFDNCBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000D9F")]
	[Address(RVA = "0xA04E49", Offset = "0xA04E49", VA = "0xA04E49", Slot = "15")]
	public void GKBBFMDKEDA(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000DA0")]
	[Address(RVA = "0xA04E71", Offset = "0xA04E71", VA = "0xA04E71")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000DA1")]
	[Address(RVA = "0xA04EC8", Offset = "0xA04EC8", VA = "0xA04EC8", Slot = "16")]
	public void JAGLLPNIJID(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000DA3")]
	[Address(RVA = "0xA04EF9", Offset = "0xA04EF9", VA = "0xA04EF9")]
	public void CHKCHADDJLH(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000DA5")]
	[Address(RVA = "0xA048BC", Offset = "0xA048BC", VA = "0xA048BC")]
	private void FNGMJAGNFHN()
	{
		int num = 0;
		int num2 = 0;
		num++;
		int num3 = 0;
	}

	[Token(Token = "0x6000DA6")]
	[Address(RVA = "0xA04F11", Offset = "0xA04F11", VA = "0xA04F11")]
	private void CCIKAFCKLHG()
	{
	}

	[Token(Token = "0x6000DA7")]
	[Address(RVA = "0xA04F68", Offset = "0xA04F68", VA = "0xA04F68", Slot = "17")]
	public void DLAEKHJJALP(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000DA9")]
	[Address(RVA = "0xA04F9C", Offset = "0xA04F9C", VA = "0xA04F9C")]
	private void JLGGNFOKMNM()
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6000DAA")]
	[Address(RVA = "0xA05093", Offset = "0xA05093", VA = "0xA05093", Slot = "18")]
	public void JCFFHPKNMPG(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000DAB")]
	[Address(RVA = "0xA050C1", Offset = "0xA050C1", VA = "0xA050C1", Slot = "19")]
	public void KKBAFLMPBDD(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000DAC")]
	[Address(RVA = "0xA050EF", Offset = "0xA050EF", VA = "0xA050EF", Slot = "20")]
	public void EPLFDEHBCBP(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000DAD")]
	[Address(RVA = "0xA0511D", Offset = "0xA0511D", VA = "0xA0511D", Slot = "21")]
	public void NGCGEABFLDH(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6000DAE")]
	[Address(RVA = "0xA05145", Offset = "0xA05145", VA = "0xA05145", Slot = "22")]
	public void AKCGAAJEMHA(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000DAF")]
	[Address(RVA = "0xA04DEA", Offset = "0xA04DEA", VA = "0xA04DEA")]
	public int CJBHOECPDOF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DB0")]
	[Address(RVA = "0xA0516D", Offset = "0xA0516D", VA = "0xA0516D")]
	public bool AEEAIOKEDOE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DB1")]
	[Address(RVA = "0xA049B4", Offset = "0xA049B4", VA = "0xA049B4")]
	public void SetShadows(int OHBAGIDDBFJ)
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[SpecialName]
	[Token(Token = "0x6000DB3")]
	[Address(RVA = "0xA05182", Offset = "0xA05182", VA = "0xA05182")]
	public AnimatedShadow[] GNFDFKLHHEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DB4")]
	[Address(RVA = "0xA0518A", Offset = "0xA0518A", VA = "0xA0518A")]
	private void MDFDFNPICEM()
	{
		int num = 0;
		int num2 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6000DB5")]
	[Address(RVA = "0xA05245", Offset = "0xA05245", VA = "0xA05245")]
	public void BICBOOBGIOJ(bool PIABGLFGICC)
	{
	}
}
