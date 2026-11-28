using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Serializable]
[Token(Token = "0x20000B3")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogButtonSection
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400041C")]
	private Action m_OnAffirmativeButtonClicked;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400041D")]
	private Action m_OnDismissiveButtonClicked;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400041E")]
	[SerializeField]
	private MaterialButton m_AffirmativeButton;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400041F")]
	[SerializeField]
	private MaterialButton m_DismissiveButton;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000420")]
	private bool m_ShowDismissiveButton;

	[Token(Token = "0x1700014E")]
	public Action onAffirmativeButtonClicked
	{
		[Token(Token = "0x6001483")]
		[Address(RVA = "0xFF6FA3", Offset = "0xFF6FA3", VA = "0xFF6FA3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700014F")]
	public Action onDismissiveButtonClicked
	{
		[Token(Token = "0x6001487")]
		[Address(RVA = "0xFF70B2", Offset = "0xFF70B2", VA = "0xFF70B2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000150")]
	public MaterialButton affirmativeButton
	{
		[Token(Token = "0x600148C")]
		[Address(RVA = "0xFF749F", Offset = "0xFF749F", VA = "0xFF749F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000151")]
	public MaterialButton dismissiveButton
	{
		[Token(Token = "0x60014E8")]
		[Address(RVA = "0xFF8454", Offset = "0xFF8454", VA = "0xFF8454")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6001467")]
	[Address(RVA = "0xFF5907", Offset = "0xFF5907", VA = "0xFF5907")]
	public void AOPMCCEAPOG(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001468")]
	[Address(RVA = "0xFF6AC6", Offset = "0xFF6AC6", VA = "0xFF6AC6")]
	public Action HDMIICKLKOO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001469")]
	[Address(RVA = "0xFF6ACE", Offset = "0xFF6ACE", VA = "0xFF6ACE")]
	public MaterialButton BHPJKPINJCD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600146A")]
	[Address(RVA = "0xFF6AD6", Offset = "0xFF6AD6", VA = "0xFF6AD6")]
	public MaterialButton HOBEDJBPBOD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600146B")]
	[Address(RVA = "0xFF6ADE", Offset = "0xFF6ADE", VA = "0xFF6ADE")]
	public void OEAGFGEEBDJ()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x600146C")]
	[Address(RVA = "0xFF1873", Offset = "0xFF1873", VA = "0xFF1873")]
	public void EFHBLFDLJAF()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x600146D")]
	[Address(RVA = "0xFF6B09", Offset = "0xFF6B09", VA = "0xFF6B09")]
	public MaterialButton FCMPDBPPNJH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600146E")]
	[Address(RVA = "0xFF19B4", Offset = "0xFF19B4", VA = "0xFF19B4")]
	public void KNOKKKDNNDK()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x600146F")]
	[Address(RVA = "0xFF6B11", Offset = "0xFF6B11", VA = "0xFF6B11")]
	public MaterialButton CNIBMCIBFLB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001470")]
	[Address(RVA = "0xFF6B19", Offset = "0xFF6B19", VA = "0xFF6B19")]
	public Action CHDKANOIGKB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001471")]
	[Address(RVA = "0xFF6B21", Offset = "0xFF6B21", VA = "0xFF6B21")]
	public Action MPAAEIOCLAB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001472")]
	[Address(RVA = "0xFF6B29", Offset = "0xFF6B29", VA = "0xFF6B29")]
	public void PPMDJDMDOIA()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x6001473")]
	[Address(RVA = "0xFF6B54", Offset = "0xFF6B54", VA = "0xFF6B54")]
	public MaterialButton GFJLEHIDCGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001474")]
	[Address(RVA = "0xFF6B5C", Offset = "0xFF6B5C", VA = "0xFF6B5C")]
	public MaterialButton FMLOACMHFFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001475")]
	[Address(RVA = "0xFF2055", Offset = "0xFF2055", VA = "0xFF2055")]
	public void FOKLNBEPGJP(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001476")]
	[Address(RVA = "0xFF6B64", Offset = "0xFF6B64", VA = "0xFF6B64")]
	public void JPOOJALCHMA()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x6001477")]
	[Address(RVA = "0xFF6B8F", Offset = "0xFF6B8F", VA = "0xFF6B8F")]
	public void PNIDHIFLGKD(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[Token(Token = "0x6001478")]
	[Address(RVA = "0xFF6C63", Offset = "0xFF6C63", VA = "0xFF6C63")]
	public void KIMFDAFGLKI(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[Token(Token = "0x6001479")]
	[Address(RVA = "0xFF6CD9", Offset = "0xFF6CD9", VA = "0xFF6CD9")]
	public void ALCDJPEBCML(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600147A")]
	[Address(RVA = "0xFF6DAD", Offset = "0xFF6DAD", VA = "0xFF6DAD")]
	public Action MLPKAJMNCCE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600147B")]
	[Address(RVA = "0xFF6DB5", Offset = "0xFF6DB5", VA = "0xFF6DB5")]
	public Action KKGOICCJJMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600147C")]
	[Address(RVA = "0xFF6DBD", Offset = "0xFF6DBD", VA = "0xFF6DBD")]
	public void LNHDFIJFAHE(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x600147D")]
	[Address(RVA = "0xFF6F50", Offset = "0xFF6F50", VA = "0xFF6F50")]
	public Action FFLEAOAKGDG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600147E")]
	[Address(RVA = "0xFF6F58", Offset = "0xFF6F58", VA = "0xFF6F58")]
	public Action BLHONHJGBBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600147F")]
	[Address(RVA = "0xFF6F60", Offset = "0xFF6F60", VA = "0xFF6F60")]
	public Action PPJKIANNJJG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001480")]
	[Address(RVA = "0xFF6F68", Offset = "0xFF6F68", VA = "0xFF6F68")]
	public Action BOIIJICAOFK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001481")]
	[Address(RVA = "0xFF6F70", Offset = "0xFF6F70", VA = "0xFF6F70")]
	public void JBJNFPJEBFE()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x6001482")]
	[Address(RVA = "0xFF6F9B", Offset = "0xFF6F9B", VA = "0xFF6F9B")]
	public Action OOBICPIPCPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001484")]
	[Address(RVA = "0xFF6FAB", Offset = "0xFF6FAB", VA = "0xFF6FAB")]
	public void EJIFIEOHFGH(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001485")]
	[Address(RVA = "0xFF707F", Offset = "0xFF707F", VA = "0xFF707F")]
	public MaterialButton MFCDGDHACKP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001486")]
	[Address(RVA = "0xFF7087", Offset = "0xFF7087", VA = "0xFF7087")]
	public void OFDIIMCMJCI()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x6001488")]
	[Address(RVA = "0xFF70BA", Offset = "0xFF70BA", VA = "0xFF70BA")]
	public Action AOGMGJEEKGM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001489")]
	[Address(RVA = "0xFF70C2", Offset = "0xFF70C2", VA = "0xFF70C2")]
	public MaterialButton BNAJIGEKIIF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600148A")]
	[Address(RVA = "0xFF1A39", Offset = "0xFF1A39", VA = "0xFF1A39")]
	public void JFKFACGNJCK()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x600148B")]
	[Address(RVA = "0xFF70CA", Offset = "0xFF70CA", VA = "0xFF70CA")]
	public void GHBCMBPADIF(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600148D")]
	[Address(RVA = "0xFF5185", Offset = "0xFF5185", VA = "0xFF5185")]
	public void PAIDKODKIMG(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x600148E")]
	[Address(RVA = "0xFF751D", Offset = "0xFF751D", VA = "0xFF751D")]
	public void LPMIEGJJEKB(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[Token(Token = "0x600148F")]
	[Address(RVA = "0xFF75F1", Offset = "0xFF75F1", VA = "0xFF75F1")]
	public void AKHGLLAHHLJ(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[Token(Token = "0x6001490")]
	[Address(RVA = "0xFF76C5", Offset = "0xFF76C5", VA = "0xFF76C5")]
	public void NHNDBOIOAJL()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x6001491")]
	[Address(RVA = "0xFF76F0", Offset = "0xFF76F0", VA = "0xFF76F0")]
	public Action FJDICOCFKBH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001492")]
	[Address(RVA = "0xFF76F8", Offset = "0xFF76F8", VA = "0xFF76F8")]
	public void BHPPHGPPHEB(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[Token(Token = "0x6001493")]
	[Address(RVA = "0xFF5D63", Offset = "0xFF5D63", VA = "0xFF5D63")]
	public DialogButtonSection()
	{
	}

	[Token(Token = "0x6001494")]
	[Address(RVA = "0xFF6E06", Offset = "0xFF6E06", VA = "0xFF6E06")]
	public void DKJAHADFOPF(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[Token(Token = "0x6001495")]
	[Address(RVA = "0xFF48FE", Offset = "0xFF48FE", VA = "0xFF48FE")]
	public void IOIMNGBEFKE(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001496")]
	[Address(RVA = "0xFF77CC", Offset = "0xFF77CC", VA = "0xFF77CC")]
	public MaterialButton BMAKAIJGIGL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001497")]
	[Address(RVA = "0xFF77D4", Offset = "0xFF77D4", VA = "0xFF77D4")]
	public MaterialButton EPBLOJGPBGI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001498")]
	[Address(RVA = "0xFF77DC", Offset = "0xFF77DC", VA = "0xFF77DC")]
	public void FJIEFLFLNPL()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x6001499")]
	[Address(RVA = "0xFF7807", Offset = "0xFF7807", VA = "0xFF7807")]
	public MaterialButton EAOJAGBGCAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600149A")]
	[Address(RVA = "0xFF1923", Offset = "0xFF1923", VA = "0xFF1923")]
	public void CAOJIOGHEDH()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x600149B")]
	[Address(RVA = "0xFF2D29", Offset = "0xFF2D29", VA = "0xFF2D29")]
	public void EMHEMIGFNLK(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x600149C")]
	[Address(RVA = "0xFF7885", Offset = "0xFF7885", VA = "0xFF7885")]
	public Action PNEAKOBOEGI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600149D")]
	[Address(RVA = "0xFF788D", Offset = "0xFF788D", VA = "0xFF788D")]
	public MaterialButton ODPNIMCKMDK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600149E")]
	[Address(RVA = "0xFF7895", Offset = "0xFF7895", VA = "0xFF7895")]
	public Action ANJMGMJLMOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600149F")]
	[Address(RVA = "0xFF789D", Offset = "0xFF789D", VA = "0xFF789D")]
	public void HMMECNPJFCP()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x60014A0")]
	[Address(RVA = "0xFF78C8", Offset = "0xFF78C8", VA = "0xFF78C8")]
	public Action AINGDJIKDFG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014A1")]
	[Address(RVA = "0xFF78D0", Offset = "0xFF78D0", VA = "0xFF78D0")]
	public void PEJNCPMHEEN(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[Token(Token = "0x60014A2")]
	[Address(RVA = "0xFF39AB", Offset = "0xFF39AB", VA = "0xFF39AB")]
	public void PBEBCGNNCEI()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x60014A3")]
	[Address(RVA = "0xFF7946", Offset = "0xFF7946", VA = "0xFF7946")]
	public Action MGDEFCCEIKI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014A4")]
	[Address(RVA = "0xFF200C", Offset = "0xFF200C", VA = "0xFF200C")]
	public void FKJAOAHEFOH(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x60014A5")]
	[Address(RVA = "0xFF79C4", Offset = "0xFF79C4", VA = "0xFF79C4")]
	public void MBLCBDBAIAL(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60014A6")]
	[Address(RVA = "0xFF7A3A", Offset = "0xFF7A3A", VA = "0xFF7A3A")]
	public MaterialButton CPCGFKKGJJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014A7")]
	[Address(RVA = "0xFF7A42", Offset = "0xFF7A42", VA = "0xFF7A42")]
	public MaterialButton ONNIHGJKEHB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014A8")]
	[Address(RVA = "0xFF401A", Offset = "0xFF401A", VA = "0xFF401A")]
	public void PGPHOONKLEC()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014A9")]
	[Address(RVA = "0xFF7A4A", Offset = "0xFF7A4A", VA = "0xFF7A4A")]
	public void CHCDLNLEKPI(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[Token(Token = "0x60014AA")]
	[Address(RVA = "0xFF34F7", Offset = "0xFF34F7", VA = "0xFF34F7")]
	public void DFHDGJDDLEN(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014AB")]
	[Address(RVA = "0xFF7AC0", Offset = "0xFF7AC0", VA = "0xFF7AC0")]
	public Action GDLGDELALKM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014AC")]
	[Address(RVA = "0xFF7AC8", Offset = "0xFF7AC8", VA = "0xFF7AC8")]
	public MaterialButton NEMKMABMLDE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014AD")]
	[Address(RVA = "0xFF7AD0", Offset = "0xFF7AD0", VA = "0xFF7AD0")]
	public MaterialButton MIAHEFIDGMO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014AE")]
	[Address(RVA = "0xFF7AD8", Offset = "0xFF7AD8", VA = "0xFF7AD8")]
	public Action NLOFOHAIMCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014AF")]
	[Address(RVA = "0xFF7AE0", Offset = "0xFF7AE0", VA = "0xFF7AE0")]
	public void CGBONNOAOEI(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x60014B0")]
	[Address(RVA = "0xFF272E", Offset = "0xFF272E", VA = "0xFF272E")]
	public void PAFKEHLOIMP(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014B1")]
	[Address(RVA = "0xFF7BFD", Offset = "0xFF7BFD", VA = "0xFF7BFD")]
	public MaterialButton LOELEEEGLKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014B2")]
	[Address(RVA = "0xFF7C05", Offset = "0xFF7C05", VA = "0xFF7C05")]
	public void AGLNDKOFHFM(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014B3")]
	[Address(RVA = "0xFF7D22", Offset = "0xFF7D22", VA = "0xFF7D22")]
	public MaterialButton DAJIOIGCBGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014B4")]
	[Address(RVA = "0xFF7D2A", Offset = "0xFF7D2A", VA = "0xFF7D2A")]
	public Action HPNIBEKOBNA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014B5")]
	[Address(RVA = "0xFF7D32", Offset = "0xFF7D32", VA = "0xFF7D32")]
	public void LHOCOLBBJDK()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014B6")]
	[Address(RVA = "0xFF7C4E", Offset = "0xFF7C4E", VA = "0xFF7C4E")]
	public void HJBGLFIKOCD(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60014B7")]
	[Address(RVA = "0xFF7D5D", Offset = "0xFF7D5D", VA = "0xFF7D5D")]
	public Action FJFAHILEBGN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014B8")]
	[Address(RVA = "0xFF51CE", Offset = "0xFF51CE", VA = "0xFF51CE")]
	public void JGDPBIMFAMK(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014B9")]
	[Address(RVA = "0xFF2483", Offset = "0xFF2483", VA = "0xFF2483")]
	public void FLMCOOKAEAO()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014BA")]
	[Address(RVA = "0xFF7D65", Offset = "0xFF7D65", VA = "0xFF7D65")]
	public void GCJFNKAPDLO()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014BB")]
	[Address(RVA = "0xFF7D90", Offset = "0xFF7D90", VA = "0xFF7D90")]
	public void ECAOAOFCKII()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014BC")]
	[Address(RVA = "0xFF7DBB", Offset = "0xFF7DBB", VA = "0xFF7DBB")]
	public void OJPOKNEIDDI()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014BD")]
	[Address(RVA = "0xFF32A3", Offset = "0xFF32A3", VA = "0xFF32A3")]
	public void GKILMNHFPGN()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014BE")]
	[Address(RVA = "0xFF7DE6", Offset = "0xFF7DE6", VA = "0xFF7DE6")]
	public void OPEFGIHEMEA()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014BF")]
	[Address(RVA = "0xFF794E", Offset = "0xFF794E", VA = "0xFF794E")]
	public void IFKJLHNIHHL(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[Token(Token = "0x60014C0")]
	[Address(RVA = "0xFF74A7", Offset = "0xFF74A7", VA = "0xFF74A7")]
	public void JCFPJLPIBFO(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60014C1")]
	[Address(RVA = "0xFF7E11", Offset = "0xFF7E11", VA = "0xFF7E11")]
	public MaterialButton AHALELKDDFF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014C2")]
	[Address(RVA = "0xFF1ACA", Offset = "0xFF1ACA", VA = "0xFF1ACA")]
	public void GENKMJLMBML()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x60014C3")]
	[Address(RVA = "0xFF7E19", Offset = "0xFF7E19", VA = "0xFF7E19")]
	public Action GBFHFDCJLKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014C4")]
	[Address(RVA = "0xFF3C07", Offset = "0xFF3C07", VA = "0xFF3C07")]
	public void AHDLPFEMGHI(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x60014C5")]
	[Address(RVA = "0xFF7E21", Offset = "0xFF7E21", VA = "0xFF7E21")]
	public void DCGMKBBKFDD(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x60014C6")]
	[Address(RVA = "0xFF4F31", Offset = "0xFF4F31", VA = "0xFF4F31")]
	public void OKEBJJLGDLN()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x60014C7")]
	[Address(RVA = "0xFF7E6A", Offset = "0xFF7E6A", VA = "0xFF7E6A")]
	public Action GCAGBHOGDEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014C8")]
	[Address(RVA = "0xFF7E72", Offset = "0xFF7E72", VA = "0xFF7E72")]
	public MaterialButton CMLDCFKOHIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014C9")]
	[Address(RVA = "0xFF3C50", Offset = "0xFF3C50", VA = "0xFF3C50")]
	public void BFCNOOGDHEG(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014CA")]
	[Address(RVA = "0xFF7E7A", Offset = "0xFF7E7A", VA = "0xFF7E7A")]
	public MaterialButton GGODNLAINLG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014CB")]
	[Address(RVA = "0xFF437B", Offset = "0xFF437B", VA = "0xFF437B")]
	public void FAGHBNJMLOD()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014CC")]
	[Address(RVA = "0xFF58BE", Offset = "0xFF58BE", VA = "0xFF58BE")]
	public void OEBEEMAHIKG(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014CD")]
	[Address(RVA = "0xFF7E82", Offset = "0xFF7E82", VA = "0xFF7E82")]
	public Action MFIHGIDGBLA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014CE")]
	[Address(RVA = "0xFF7E8A", Offset = "0xFF7E8A", VA = "0xFF7E8A")]
	public Action ONCCKPBNHLM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014CF")]
	[Address(RVA = "0xFF7E92", Offset = "0xFF7E92", VA = "0xFF7E92")]
	public Action NANIKMNDOCJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014D0")]
	[Address(RVA = "0xFF189E", Offset = "0xFF189E", VA = "0xFF189E")]
	public void HFFMBHLBILM()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x60014D1")]
	[Address(RVA = "0xFF7E9A", Offset = "0xFF7E9A", VA = "0xFF7E9A")]
	public MaterialButton IPNMEKBLNGJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014D2")]
	[Address(RVA = "0xFF7EA2", Offset = "0xFF7EA2", VA = "0xFF7EA2")]
	public void NPBIOAINODE()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x60014D3")]
	[Address(RVA = "0xFF7ECD", Offset = "0xFF7ECD", VA = "0xFF7ECD")]
	public Action KEOEPDIBEMA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014D4")]
	[Address(RVA = "0xFF7ED5", Offset = "0xFF7ED5", VA = "0xFF7ED5")]
	public void HPOBCHLBGJH()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014D5")]
	[Address(RVA = "0xFF7F00", Offset = "0xFF7F00", VA = "0xFF7F00")]
	public void MFONFFGINLA(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[Token(Token = "0x60014D6")]
	[Address(RVA = "0xFF6E7C", Offset = "0xFF6E7C", VA = "0xFF6E7C")]
	public void NJKJKCEAEEB(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60014D7")]
	[Address(RVA = "0xFF7F76", Offset = "0xFF7F76", VA = "0xFF7F76")]
	public MaterialButton GKAMCGMIOBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014D8")]
	[Address(RVA = "0xFF7F7E", Offset = "0xFF7F7E", VA = "0xFF7F7E")]
	public MaterialButton OKDAODAEOFK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014D9")]
	[Address(RVA = "0xFF7F86", Offset = "0xFF7F86", VA = "0xFF7F86")]
	public Action NIKHCAINGPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014DA")]
	[Address(RVA = "0xFF4F06", Offset = "0xFF4F06", VA = "0xFF4F06")]
	public void IEDOPHFGPLJ()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[Token(Token = "0x60014DB")]
	[Address(RVA = "0xFF3540", Offset = "0xFF3540", VA = "0xFF3540")]
	public void BNGFPENDBMA(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014DC")]
	[Address(RVA = "0xFF7F8E", Offset = "0xFF7F8E", VA = "0xFF7F8E")]
	public void BNCODBPAPLE(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014DD")]
	[Address(RVA = "0xFF7FD7", Offset = "0xFF7FD7", VA = "0xFF7FD7")]
	public MaterialButton FFLGPFMOBCN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014DE")]
	[Address(RVA = "0xFF7FDF", Offset = "0xFF7FDF", VA = "0xFF7FDF")]
	public void FNOBAHHJKFK(RectTransform EHANEFICABO)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014DF")]
	[Address(RVA = "0xFF83B6", Offset = "0xFF83B6", VA = "0xFF83B6")]
	public void FGOGOPJGJHJ(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60014E0")]
	[Address(RVA = "0xFF842C", Offset = "0xFF842C", VA = "0xFF842C")]
	public Action EJMKCOCKFGG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014E1")]
	[Address(RVA = "0xFF48B5", Offset = "0xFF48B5", VA = "0xFF48B5")]
	public void MIMBCOENCMO(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x60014E2")]
	[Address(RVA = "0xFF7B29", Offset = "0xFF7B29", VA = "0xFF7B29")]
	public void OACFDCPOKOP(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		int num = 0;
		bool flag = default;
		Text text = default;
		if (!flag && (object)text != null)
		{
		}
	}

	[Token(Token = "0x60014E3")]
	[Address(RVA = "0xFF26E5", Offset = "0xFF26E5", VA = "0xFF26E5")]
	public void GOKCAMHOIDK(Action JIMDJHELFMA, string JNLAEEBNDIN, Action NPKCJCKCPMI, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014E4")]
	[Address(RVA = "0xFF8434", Offset = "0xFF8434", VA = "0xFF8434")]
	public Action GKEJJPGCNPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014E5")]
	[Address(RVA = "0xFF843C", Offset = "0xFF843C", VA = "0xFF843C")]
	public Action HCBMBKECEKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014E6")]
	[Address(RVA = "0xFF8444", Offset = "0xFF8444", VA = "0xFF8444")]
	public Action CHOIHDANGCN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014E7")]
	[Address(RVA = "0xFF844C", Offset = "0xFF844C", VA = "0xFF844C")]
	public MaterialButton AEFEDNBDMNK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014E9")]
	[Address(RVA = "0xFF780F", Offset = "0xFF780F", VA = "0xFF780F")]
	public void GLAHNCNGJKM(Action MDIIFCGHMAA, string ELDBMMDGMEL)
	{
		Text text = default;
		if ((object)text != null)
		{
		}
	}

	[Token(Token = "0x60014EA")]
	[Address(RVA = "0xFF845C", Offset = "0xFF845C", VA = "0xFF845C")]
	public void EAPMMJBOBAO()
	{
		//IL_0006: Expected Obj, but got I4
		((Action)0).PGMIFDBBBPC();
	}

	[SpecialName]
	[Token(Token = "0x60014EB")]
	[Address(RVA = "0xFF8487", Offset = "0xFF8487", VA = "0xFF8487")]
	public Action BFIGOLADHKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014EC")]
	[Address(RVA = "0xFF848F", Offset = "0xFF848F", VA = "0xFF848F")]
	public Action NGOHLFJMDMI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
