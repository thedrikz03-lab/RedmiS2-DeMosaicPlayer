using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Serializable]
[Token(Token = "0x20000D3")]
public class OptionData
{
	[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400056A")]
	[SerializeField]
	private string m_Text;

	[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400056B")]
	[SerializeField]
	private ImageData m_ImageData;

	[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400056C")]
	private Action m_OnOptionSelected;

	[Token(Token = "0x1700021D")]
	public string text
	{
		[Token(Token = "0x6001CD9")]
		[Address(RVA = "0xA1C429", Offset = "0xA1C429", VA = "0xA1C429")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001CDB")]
		[Address(RVA = "0xA1C439", Offset = "0xA1C439", VA = "0xA1C439")]
		set
		{
		}
	}

	[Token(Token = "0x1700021E")]
	public ImageData imageData
	{
		[Token(Token = "0x6001CE1")]
		[Address(RVA = "0xA1C471", Offset = "0xA1C471", VA = "0xA1C471")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001CEE")]
		[Address(RVA = "0xA1C518", Offset = "0xA1C518", VA = "0xA1C518")]
		set
		{
		}
	}

	[Token(Token = "0x1700021F")]
	public Action onOptionSelected
	{
		[Token(Token = "0x6001CCF")]
		[Address(RVA = "0xA1C38F", Offset = "0xA1C38F", VA = "0xA1C38F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001CE4")]
		[Address(RVA = "0xA1C48D", Offset = "0xA1C48D", VA = "0xA1C48D")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001CC4")]
	[Address(RVA = "0xA1C2F9", Offset = "0xA1C2F9", VA = "0xA1C2F9")]
	public void KLPMBLBJLHK(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CC5")]
	[Address(RVA = "0xA1C305", Offset = "0xA1C305", VA = "0xA1C305")]
	public void FHDCIPMECHI(Action PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001CC6")]
	[Address(RVA = "0xA1C311", Offset = "0xA1C311", VA = "0xA1C311")]
	public OptionData()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CC7")]
	[Address(RVA = "0xA1C337", Offset = "0xA1C337", VA = "0xA1C337")]
	public void EIONPEEODJD(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CC8")]
	[Address(RVA = "0xA1C343", Offset = "0xA1C343", VA = "0xA1C343")]
	public string HKOJBENMIFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CC9")]
	[Address(RVA = "0xA1C34B", Offset = "0xA1C34B", VA = "0xA1C34B")]
	public void MMCENPCILDM(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CCA")]
	[Address(RVA = "0xA1C357", Offset = "0xA1C357", VA = "0xA1C357")]
	public void IAIEPAMDMAM(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CCB")]
	[Address(RVA = "0xA1C363", Offset = "0xA1C363", VA = "0xA1C363")]
	public Action JGKLKMDIJNM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CCC")]
	[Address(RVA = "0xA1C36B", Offset = "0xA1C36B", VA = "0xA1C36B")]
	public void FNLAMKEGLMA(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CCD")]
	[Address(RVA = "0xA1C377", Offset = "0xA1C377", VA = "0xA1C377")]
	public void ADIECPIFIGP(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CCE")]
	[Address(RVA = "0xA1C383", Offset = "0xA1C383", VA = "0xA1C383")]
	public void FOLFFEDOKGH(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CD0")]
	[Address(RVA = "0xA1C397", Offset = "0xA1C397", VA = "0xA1C397")]
	public void DBAOMKEDHJA(string PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001CD1")]
	[Address(RVA = "0xA1C3A3", Offset = "0xA1C3A3", VA = "0xA1C3A3")]
	public OptionData(string ELDBMMDGMEL, ImageData BIMAGFHOCCP, [Optional] Action LLIAHGNOEDL)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CD2")]
	[Address(RVA = "0xA1C3E5", Offset = "0xA1C3E5", VA = "0xA1C3E5")]
	public Action ACIEDJENPPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CD3")]
	[Address(RVA = "0xA1C3ED", Offset = "0xA1C3ED", VA = "0xA1C3ED")]
	public void DJFDBIPPFLA(Action PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CD4")]
	[Address(RVA = "0xA1C3F9", Offset = "0xA1C3F9", VA = "0xA1C3F9")]
	public string EHNPDJBKCFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CD5")]
	[Address(RVA = "0xA1C401", Offset = "0xA1C401", VA = "0xA1C401")]
	public string ONNCMOCAMCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CD6")]
	[Address(RVA = "0xA1C409", Offset = "0xA1C409", VA = "0xA1C409")]
	public void LHPNCCCFBCE(Action PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CD7")]
	[Address(RVA = "0xA1C415", Offset = "0xA1C415", VA = "0xA1C415")]
	public void ADOPLDCLEGD(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CD8")]
	[Address(RVA = "0xA1C421", Offset = "0xA1C421", VA = "0xA1C421")]
	public string JDDGFCNHJFO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CDA")]
	[Address(RVA = "0xA1C431", Offset = "0xA1C431", VA = "0xA1C431")]
	public string BGLAPAMGKPA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CDC")]
	[Address(RVA = "0xA1C445", Offset = "0xA1C445", VA = "0xA1C445")]
	public void ILCNDIEJMHC(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CDD")]
	[Address(RVA = "0xA1C451", Offset = "0xA1C451", VA = "0xA1C451")]
	public string ICMKFNACBFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CDE")]
	[Address(RVA = "0xA1C459", Offset = "0xA1C459", VA = "0xA1C459")]
	public ImageData NCGLJECOJIC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CDF")]
	[Address(RVA = "0xA1C461", Offset = "0xA1C461", VA = "0xA1C461")]
	public string APOLBDDHOPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CE0")]
	[Address(RVA = "0xA1C469", Offset = "0xA1C469", VA = "0xA1C469")]
	public string MEOJFPPJLNL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CE2")]
	[Address(RVA = "0xA1C479", Offset = "0xA1C479", VA = "0xA1C479")]
	public ImageData JKFLEJEFGAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CE3")]
	[Address(RVA = "0xA1C481", Offset = "0xA1C481", VA = "0xA1C481")]
	public void JIIFEBFCNEI(ImageData PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001CE5")]
	[Address(RVA = "0xA1C499", Offset = "0xA1C499", VA = "0xA1C499")]
	public OptionData(string ELDBMMDGMEL)
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001CE6")]
	[Address(RVA = "0xA1C4D4", Offset = "0xA1C4D4", VA = "0xA1C4D4")]
	public Action EMNGFHEJGJO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CE7")]
	[Address(RVA = "0xA1C4DC", Offset = "0xA1C4DC", VA = "0xA1C4DC")]
	public string CHEAANKDGKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CE8")]
	[Address(RVA = "0xA1C4E4", Offset = "0xA1C4E4", VA = "0xA1C4E4")]
	public ImageData JMNJKJKCEIN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CE9")]
	[Address(RVA = "0xA1C4EC", Offset = "0xA1C4EC", VA = "0xA1C4EC")]
	public void HDABKGPHBCM(Action PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CEA")]
	[Address(RVA = "0xA1C4F8", Offset = "0xA1C4F8", VA = "0xA1C4F8")]
	public Action MLHHPAMDFNN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CEB")]
	[Address(RVA = "0xA1C500", Offset = "0xA1C500", VA = "0xA1C500")]
	public Action FEMOBFDEBCF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CEC")]
	[Address(RVA = "0xA1C508", Offset = "0xA1C508", VA = "0xA1C508")]
	public Action GIABLEJICFF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CED")]
	[Address(RVA = "0xA1C510", Offset = "0xA1C510", VA = "0xA1C510")]
	public ImageData MOMKALDNBLC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CEF")]
	[Address(RVA = "0xA1C524", Offset = "0xA1C524", VA = "0xA1C524")]
	public void OEDCDJDBFKC(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CF0")]
	[Address(RVA = "0xA1C530", Offset = "0xA1C530", VA = "0xA1C530")]
	public void PINIFEEHBLI(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001CF1")]
	[Address(RVA = "0xA1C53C", Offset = "0xA1C53C", VA = "0xA1C53C")]
	public Action CENIBLCBKGM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CF2")]
	[Address(RVA = "0xA1C544", Offset = "0xA1C544", VA = "0xA1C544")]
	public ImageData MDLJMAAOGDJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001CF3")]
	[Address(RVA = "0xA1C54C", Offset = "0xA1C54C", VA = "0xA1C54C")]
	public void KFFHBODHJJI(ImageData PIABGLFGICC)
	{
	}
}
