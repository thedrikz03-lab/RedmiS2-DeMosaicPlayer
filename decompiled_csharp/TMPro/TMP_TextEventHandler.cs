using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace TMPro;

[Token(Token = "0x20001AA")]
public class TMP_TextEventHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	[Serializable]
	[Token(Token = "0x20001AB")]
	public class CharacterSelectionEvent : UnityEvent<char, int>
	{
		[Token(Token = "0x60045A7")]
		[Address(RVA = "0xF32582", Offset = "0xF32582", VA = "0xF32582")]
		public CharacterSelectionEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001AC")]
	public class SpriteSelectionEvent : UnityEvent<char, int>
	{
		[Token(Token = "0x60045A8")]
		[Address(RVA = "0xF325D2", Offset = "0xF325D2", VA = "0xF325D2")]
		public SpriteSelectionEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001AD")]
	public class WordSelectionEvent : UnityEvent<string, int, int>
	{
		[Token(Token = "0x60045A9")]
		[Address(RVA = "0xF32622", Offset = "0xF32622", VA = "0xF32622")]
		public WordSelectionEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001AE")]
	public class LineSelectionEvent : UnityEvent<string, int, int>
	{
		[Token(Token = "0x60045AA")]
		[Address(RVA = "0xF32672", Offset = "0xF32672", VA = "0xF32672")]
		public LineSelectionEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001AF")]
	public class LinkSelectionEvent : UnityEvent<string, string, int>
	{
		[Token(Token = "0x60045AB")]
		[Address(RVA = "0xF326C2", Offset = "0xF326C2", VA = "0xF326C2")]
		public LinkSelectionEvent()
		{
		}
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000F0A")]
	[SerializeField]
	private CharacterSelectionEvent m_OnCharacterSelection;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F0B")]
	[SerializeField]
	private SpriteSelectionEvent m_OnSpriteSelection;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F0C")]
	[SerializeField]
	private WordSelectionEvent m_OnWordSelection;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F0D")]
	[SerializeField]
	private LineSelectionEvent m_OnLineSelection;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000F0E")]
	[SerializeField]
	private LinkSelectionEvent m_OnLinkSelection;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F0F")]
	private TMP_Text MCJALBNGOHH;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000F10")]
	private Camera PFFKOPHKPAF;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F11")]
	private Canvas CODLJKCIPKM;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000F12")]
	private int JDFFGFKEHCL;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F13")]
	private int PCJBGONDIAO;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000F14")]
	private int KBNFAIDHNNM;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000F15")]
	private int CENDPGPDKAO;

	[Token(Token = "0x1700046C")]
	public CharacterSelectionEvent HANJIJCNMBC
	{
		[Token(Token = "0x6004580")]
		[Address(RVA = "0xF32257", Offset = "0xF32257", VA = "0xF32257")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600457B")]
		[Address(RVA = "0xF32712", Offset = "0xF32712", VA = "0xF32712")]
		set
		{
		}
	}

	[Token(Token = "0x1700046D")]
	public SpriteSelectionEvent ADBNDELDEPF
	{
		[Token(Token = "0x6004587")]
		[Address(RVA = "0xF327B6", Offset = "0xF327B6", VA = "0xF327B6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6004591")]
		[Address(RVA = "0xF329D5", Offset = "0xF329D5", VA = "0xF329D5")]
		set
		{
		}
	}

	[Token(Token = "0x1700046E")]
	public WordSelectionEvent ICOPADIEFOC
	{
		[Token(Token = "0x600457E")]
		[Address(RVA = "0xF322CB", Offset = "0xF322CB", VA = "0xF322CB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60045A2")]
		[Address(RVA = "0xF34705", Offset = "0xF34705", VA = "0xF34705")]
		set
		{
		}
	}

	[Token(Token = "0x1700046F")]
	public LineSelectionEvent LEEBIEPMNBN
	{
		[Token(Token = "0x6004582")]
		[Address(RVA = "0xF3217A", Offset = "0xF3217A", VA = "0xF3217A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60045A0")]
		[Address(RVA = "0xF346F9", Offset = "0xF346F9", VA = "0xF346F9")]
		set
		{
		}
	}

	[Token(Token = "0x17000470")]
	public LinkSelectionEvent JDHIOPFHKKI
	{
		[Token(Token = "0x600459A")]
		[Address(RVA = "0xF328F5", Offset = "0xF328F5", VA = "0xF328F5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6004596")]
		[Address(RVA = "0xF32A63", Offset = "0xF32A63", VA = "0xF32A63")]
		set
		{
		}
	}

	[Token(Token = "0x600456D")]
	[Address(RVA = "0xF320ED", Offset = "0xF320ED", VA = "0xF320ED", Slot = "6")]
	public void GPNFKEBFEOL(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x600456E")]
	[Address(RVA = "0xF320EE", Offset = "0xF320EE", VA = "0xF320EE")]
	public LineSelectionEvent AGEHDOOFLPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600456F")]
	[Address(RVA = "0xF320F6", Offset = "0xF320F6", VA = "0xF320F6")]
	public void ALILHBGEPBI(LineSelectionEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6004570")]
	[Address(RVA = "0xF32102", Offset = "0xF32102", VA = "0xF32102")]
	public LineSelectionEvent DJDOHICKOFM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6004571")]
	[Address(RVA = "0xF3210A", Offset = "0xF3210A", VA = "0xF3210A")]
	public void JFELHMKDJID(WordSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6004572")]
	[Address(RVA = "0xF32116", Offset = "0xF32116", VA = "0xF32116")]
	private void HNKBPKNDMAF(string PNCKCAMKBMD, int FGOCLILFIEH, int JOKOEFGLKGI)
	{
	}

	[Token(Token = "0x6004573")]
	[Address(RVA = "0xF32182", Offset = "0xF32182", VA = "0xF32182")]
	private void JJFPDGNDALC(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[Token(Token = "0x6004574")]
	[Address(RVA = "0xF321F4", Offset = "0xF321F4", VA = "0xF321F4", Slot = "7")]
	public void OFGMNGBOMEN(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004575")]
	[Address(RVA = "0xF321F5", Offset = "0xF321F5", VA = "0xF321F5")]
	private void LOBMEDPANMN(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[Token(Token = "0x6004576")]
	[Address(RVA = "0xF32267", Offset = "0xF32267", VA = "0xF32267")]
	private void PPFJIBLPKCH(string AFGMNCGLLON, int FGOCLILFIEH, int JOKOEFGLKGI)
	{
	}

	[Token(Token = "0x6004577")]
	[Address(RVA = "0xF322D3", Offset = "0xF322D3", VA = "0xF322D3", Slot = "4")]
	public void OnPointerEnter(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004578")]
	[Address(RVA = "0xF322D4", Offset = "0xF322D4", VA = "0xF322D4")]
	private void MLGDJHGLJKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6004579")]
	[Address(RVA = "0xF32494", Offset = "0xF32494", VA = "0xF32494")]
	public TMP_TextEventHandler()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x600457A")]
	[Address(RVA = "0xF321E4", Offset = "0xF321E4", VA = "0xF321E4")]
	public SpriteSelectionEvent BBONFBKPMJF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600457C")]
	[Address(RVA = "0xF3271E", Offset = "0xF3271E", VA = "0xF3271E", Slot = "8")]
	public void NGCGEABFLDH(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600457D")]
	[Address(RVA = "0xF3271F", Offset = "0xF3271F", VA = "0xF3271F", Slot = "9")]
	public void GGDNEMIHOIN(PointerEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x600457F")]
	[Address(RVA = "0xF32720", Offset = "0xF32720", VA = "0xF32720")]
	public void OLGPNMFHMKG(SpriteSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6004581")]
	[Address(RVA = "0xF3272C", Offset = "0xF3272C", VA = "0xF3272C")]
	private void DBPHMAMCOCG(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[SpecialName]
	[Token(Token = "0x6004583")]
	[Address(RVA = "0xF3278E", Offset = "0xF3278E", VA = "0xF3278E")]
	public WordSelectionEvent ECELLCFGNGD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6004584")]
	[Address(RVA = "0xF32796", Offset = "0xF32796", VA = "0xF32796")]
	public LineSelectionEvent FPHAFBHLBEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6004585")]
	[Address(RVA = "0xF3279E", Offset = "0xF3279E", VA = "0xF3279E")]
	public void NPPPLPFMICA(WordSelectionEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6004586")]
	[Address(RVA = "0xF327AA", Offset = "0xF327AA", VA = "0xF327AA")]
	public void NHIDIDIFNOD(LineSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6004588")]
	[Address(RVA = "0xF327BE", Offset = "0xF327BE", VA = "0xF327BE")]
	private void DBFFBDHCEPC(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[Token(Token = "0x6004589")]
	[Address(RVA = "0xF32820", Offset = "0xF32820", VA = "0xF32820")]
	private void GEHGAOHGLCF(string AFGMNCGLLON, int FGOCLILFIEH, int JOKOEFGLKGI)
	{
	}

	[SpecialName]
	[Token(Token = "0x600458A")]
	[Address(RVA = "0xF32884", Offset = "0xF32884", VA = "0xF32884")]
	public void MKMHKIKDCCJ(WordSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x600458B")]
	[Address(RVA = "0xF32890", Offset = "0xF32890", VA = "0xF32890", Slot = "5")]
	public void OnPointerExit(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600458C")]
	[Address(RVA = "0xF32891", Offset = "0xF32891", VA = "0xF32891")]
	private void INJLBPOJOLD(string IILKOFELLOE, string JAAJEDBDJEG, int LDGPNPAKNPB)
	{
	}

	[Token(Token = "0x600458D")]
	[Address(RVA = "0xF328FD", Offset = "0xF328FD", VA = "0xF328FD")]
	private void CLACIAPKOFL(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[SpecialName]
	[Token(Token = "0x600458E")]
	[Address(RVA = "0xF3295F", Offset = "0xF3295F", VA = "0xF3295F")]
	public CharacterSelectionEvent PFCMBIMMLBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600458F")]
	[Address(RVA = "0xF32967", Offset = "0xF32967", VA = "0xF32967")]
	public void APEJEEPDBAF(LinkSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6004590")]
	[Address(RVA = "0xF32973", Offset = "0xF32973", VA = "0xF32973")]
	private void DOHCCOJNDFO(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[SpecialName]
	[Token(Token = "0x6004592")]
	[Address(RVA = "0xF329E1", Offset = "0xF329E1", VA = "0xF329E1")]
	public void MOGKOFDHADF(LineSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6004593")]
	[Address(RVA = "0xF329ED", Offset = "0xF329ED", VA = "0xF329ED")]
	private void OFJIAEIHEFC(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[SpecialName]
	[Token(Token = "0x6004594")]
	[Address(RVA = "0xF32A4F", Offset = "0xF32A4F", VA = "0xF32A4F")]
	public CharacterSelectionEvent PBJPJJAGAIN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6004595")]
	[Address(RVA = "0xF32A57", Offset = "0xF32A57", VA = "0xF32A57")]
	public void KILPKBOHKBO(LineSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6004597")]
	[Address(RVA = "0xF32A6F", Offset = "0xF32A6F", VA = "0xF32A6F")]
	private void GAKPEEIJOMC()
	{
		//IL_0059: Expected I8, but got I4
		//IL_012a: Expected I8, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		TMP_TextInfo tMP_TextInfo2 = default;
		int num5 = default;
		if (num5 != -1)
		{
			if (num4 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo = default;
			if (tMP_TextInfo == null)
			{
			}
			TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
			if (characterInfo == null)
			{
			}
			if (characterInfo.Length <= num5)
			{
				int num6 = 0;
			}
			long num7 = num5 * 316;
			if ((long)"{il2cpp array field local24->}" == 0)
			{
				if (characterInfo == null)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num5)
				{
					int num8 = 0;
				}
				TMP_CharacterInfo tMP_CharacterInfo = characterInfo2[(object)tMP_TextInfo2];
			}
		}
		int num9 = 0;
		Vector3 mousePosition3 = Input.mousePosition;
		int num10 = default;
		num5 = num10;
		if (num5 != -1 && num5 != (nint)tMP_TextInfo2.linkInfo)
		{
			if (num9 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo3.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num5)
			{
				int num11 = 0;
			}
		}
		int num12 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		int num13 = default;
		num5 = num13;
		if (num5 != -1 && num5 != (nint)tMP_TextInfo2.lineInfo)
		{
			if (num12 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_LineInfo[] lineInfo = tMP_TextInfo4.lineInfo;
			if (lineInfo == null)
			{
			}
			if (lineInfo.Length <= num5)
			{
				int num14 = 0;
			}
			long num15 = num5 * 92;
			int num16 = 0;
			if (lineInfo == null)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo5.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (1 < characterInfo3.Length)
			{
				if (characterInfo3 == null)
				{
				}
				TMP_TextInfo tMP_TextInfo6 = default;
				if (tMP_TextInfo6 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo6.characterInfo;
				if (characterInfo4 == null)
				{
				}
				int num17 = default;
				if (characterInfo4.Length <= (nint)tMP_TextInfo6)
				{
					num17 = 0;
				}
				if (tMP_TextInfo6 == null)
				{
				}
				if (tMP_TextInfo6.characterCount <= num17)
				{
					int num18 = 0;
				}
				num16 += 2;
			}
			int num19 = 0;
		}
		int num20 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num21 = default;
		if (num21 != -1)
		{
			if (num20 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo7.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num21)
			{
				int num22 = 0;
			}
			int num23 = 0;
			int num24 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6004598")]
	[Address(RVA = "0xF3225F", Offset = "0xF3225F", VA = "0xF3225F")]
	public CharacterSelectionEvent BOIHILCDOBF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6004599")]
	[Address(RVA = "0xF3331B", Offset = "0xF3331B", VA = "0xF3331B")]
	private void ANFDBAGLEPJ()
	{
		//IL_01f3: Expected VT, but got I4
		//IL_01fc: Invalid comparison between VT and I4
		//IL_0059: Expected I8, but got I4
		//IL_0071: Invalid comparison between VT and I4
		//IL_0169: Expected I8, but got I4
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected I8, but got Unknown
		bool flag = default;
		int num5 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		TMP_CharacterInfo[] characterInfo3 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		int num11 = default;
		int num14 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		TMP_TextInfo tMP_TextInfo6 = default;
		TMP_TextInfo tMP_TextInfo7 = default;
		int num22 = default;
		TMP_TextInfo tMP_TextInfo8 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if (!flag)
			{
				break;
			}
			int num4 = 0;
			Vector3 mousePosition2 = Input.mousePosition;
			if (num5 != -1)
			{
				if (num4 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num5)
				{
					int num6 = 0;
				}
				long num7 = num5 * 316;
				if ((long)tMP_TextInfo == 1)
				{
					continue;
				}
				if (tMP_TextInfo == null)
				{
					if (characterInfo[4] == (TMP_CharacterInfo)(object)0)
					{
					}
					if (tMP_TextInfo2 == null)
					{
					}
					TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
					if (characterInfo2 == null)
					{
					}
					if (characterInfo2.Length <= num5)
					{
						int num8 = 0;
					}
					if (characterInfo2[num7].materialReferenceIndex == 0)
					{
					}
					if (tMP_TextInfo3 == null)
					{
					}
					characterInfo3 = tMP_TextInfo3.characterInfo;
					if (characterInfo3 == null)
					{
					}
					if (characterInfo3.Length <= num5)
					{
						int num9 = 0;
					}
					TMP_CharacterInfo tMP_CharacterInfo = characterInfo3[num7];
				}
			}
			TMP_CharacterInfo tMP_CharacterInfo2 = characterInfo3[4];
			int num10 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			if (num11 != -1 && num11 != unchecked((nint)"{il2cpp array field local43->}"))
			{
				if (num10 == 0)
				{
				}
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_WordInfo[] wordInfo = tMP_TextInfo4.wordInfo;
				if (wordInfo == null)
				{
				}
				if (wordInfo.Length <= num11)
				{
					int num12 = 0;
				}
			}
			int num13 = 0;
			Vector3 mousePosition4 = Input.mousePosition;
			num11 = num14;
			if (num11 != -1 && num11 != unchecked((nint)"{il2cpp array field local43->}"))
			{
				if (num13 == 0)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				TMP_LineInfo[] lineInfo = tMP_TextInfo5.lineInfo;
				if (lineInfo == null)
				{
				}
				if (lineInfo.Length <= num11)
				{
					int num15 = 0;
				}
				long num16 = num11 * 92;
				if (lineInfo == null)
				{
				}
				if (tMP_TextInfo6 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo6.characterInfo;
				if (characterInfo4 == null)
				{
				}
				if (characterInfo4.Length > 1)
				{
					if (tMP_TextInfo6.lineCount == 0)
					{
					}
					if (tMP_TextInfo7 == null)
					{
					}
					TMP_CharacterInfo[] characterInfo5 = tMP_TextInfo7.characterInfo;
					if (characterInfo5 == null)
					{
					}
					if (characterInfo5.Length <= (nint)characterInfo3)
					{
						int num17 = 0;
					}
					long num18 = characterInfo3 * 316;
					int num19 = 0;
				}
				int num20 = 0;
			}
			int num21 = 0;
			Vector3 mousePosition5 = Input.mousePosition;
			TMP_CharacterInfo tMP_CharacterInfo3 = characterInfo3[5];
			if (num22 != -1 && num22 != unchecked((nint)"{il2cpp array field local43->}"))
			{
				characterInfo3[7] = (TMP_CharacterInfo)num22;
				if (characterInfo3[4] == (TMP_CharacterInfo)(object)0)
				{
				}
				if (tMP_TextInfo8 == null)
				{
				}
				TMP_LinkInfo[] linkInfo = tMP_TextInfo8.linkInfo;
				if (linkInfo == null)
				{
				}
				if (linkInfo.Length <= num22)
				{
					int num23 = 0;
				}
				int num24 = 0;
				int num25 = 0;
			}
			break;
		}
	}

	[SpecialName]
	[Token(Token = "0x600459B")]
	[Address(RVA = "0xF33C74", Offset = "0xF33C74", VA = "0xF33C74")]
	public void KOFEFIMNPFJ(LinkSelectionEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x600459C")]
	[Address(RVA = "0xF33C80", Offset = "0xF33C80", VA = "0xF33C80")]
	private void LateUpdate()
	{
		//IL_0059: Expected I8, but got I4
		//IL_0071: Invalid comparison between VT and I4
		//IL_0169: Expected I8, but got I4
		//IL_01de: Expected I4, but got Obj
		bool flag = default;
		int num5 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		TMP_CharacterInfo[] characterInfo3 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		int num11 = default;
		int num14 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		TMP_TextInfo tMP_TextInfo6 = default;
		TMP_TextInfo tMP_TextInfo7 = default;
		int num22 = default;
		TMP_TextInfo tMP_TextInfo8 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if (!flag)
			{
				break;
			}
			int num4 = 0;
			Vector3 mousePosition2 = Input.mousePosition;
			if (num5 != -1)
			{
				if (num4 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num5)
				{
					int num6 = 0;
				}
				long num7 = num5 * 316;
				if ((long)tMP_TextInfo == 1)
				{
					continue;
				}
				if (tMP_TextInfo == null)
				{
					if (characterInfo[4] == (TMP_CharacterInfo)(object)0)
					{
					}
					if (tMP_TextInfo2 == null)
					{
					}
					TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
					if (characterInfo2 == null)
					{
					}
					if (characterInfo2.Length <= num5)
					{
						int num8 = 0;
					}
					if (characterInfo2[num7].materialReferenceIndex == 0)
					{
					}
					if (tMP_TextInfo3 == null)
					{
					}
					characterInfo3 = tMP_TextInfo3.characterInfo;
					if (characterInfo3 == null)
					{
					}
					if (characterInfo3.Length <= num5)
					{
						int num9 = 0;
					}
					TMP_CharacterInfo tMP_CharacterInfo = characterInfo3[num7];
				}
			}
			TMP_CharacterInfo tMP_CharacterInfo2 = characterInfo3[4];
			int num10 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			if (num11 != -1 && num11 != unchecked((nint)"{il2cpp array field local43->}"))
			{
				if (num10 == 0)
				{
				}
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_WordInfo[] wordInfo = tMP_TextInfo4.wordInfo;
				if (wordInfo == null)
				{
				}
				if (wordInfo.Length <= num11)
				{
					int num12 = 0;
				}
			}
			int num13 = 0;
			Vector3 mousePosition4 = Input.mousePosition;
			num11 = num14;
			if (num11 != -1 && num11 != unchecked((nint)"{il2cpp array field local43->}"))
			{
				if (num13 == 0)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				TMP_LineInfo[] lineInfo = tMP_TextInfo5.lineInfo;
				if (lineInfo == null)
				{
				}
				if (lineInfo.Length <= num11)
				{
					int num15 = 0;
				}
				long num16 = num11 * 92;
				if (num11 > 0)
				{
					int num17 = 0;
					if (lineInfo == null)
					{
					}
					if (tMP_TextInfo6 == null)
					{
					}
					TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo6.characterInfo;
					if (characterInfo4 == null)
					{
					}
					if (num17 < characterInfo4.Length)
					{
						if (tMP_TextInfo6.lineCount == 0)
						{
						}
						if (tMP_TextInfo7 == null)
						{
						}
						TMP_CharacterInfo[] characterInfo5 = tMP_TextInfo7.characterInfo;
						if (characterInfo5 == null)
						{
						}
						if (characterInfo5.Length <= (nint)tMP_TextInfo7)
						{
							int num18 = 0;
						}
						if (tMP_TextInfo7 == null)
						{
						}
						if (tMP_TextInfo7.characterCount <= num17)
						{
							int num19 = 0;
						}
						tMP_TextInfo7.spriteCount = (int)characterInfo5;
						num17++;
					}
				}
				int num20 = 0;
			}
			int num21 = 0;
			Vector3 mousePosition5 = Input.mousePosition;
			if (num22 != -1)
			{
				if (num21 == 0)
				{
				}
				if (tMP_TextInfo8 == null)
				{
				}
				TMP_LinkInfo[] linkInfo = tMP_TextInfo8.linkInfo;
				if (linkInfo == null)
				{
				}
				if (linkInfo.Length <= num22)
				{
					int num23 = 0;
				}
				int num24 = 0;
				int num25 = 0;
			}
			break;
		}
	}

	[Token(Token = "0x600459D")]
	[Address(RVA = "0xF33C10", Offset = "0xF33C10", VA = "0xF33C10")]
	private void NLAMNMBDJBC(string PNCKCAMKBMD, int FGOCLILFIEH, int JOKOEFGLKGI)
	{
	}

	[Token(Token = "0x600459E")]
	[Address(RVA = "0xF33BAE", Offset = "0xF33BAE", VA = "0xF33BAE")]
	private void FMPBLGBHOON(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[Token(Token = "0x600459F")]
	[Address(RVA = "0xF34539", Offset = "0xF34539", VA = "0xF34539")]
	private void DBPHHJPKMJJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045A1")]
	[Address(RVA = "0xF332B9", Offset = "0xF332B9", VA = "0xF332B9")]
	private void MMEPJGHFAAJ(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[SpecialName]
	[Token(Token = "0x60045A3")]
	[Address(RVA = "0xF321EC", Offset = "0xF321EC", VA = "0xF321EC")]
	public SpriteSelectionEvent CFAJHMLNNND()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045A4")]
	[Address(RVA = "0xF34711", Offset = "0xF34711", VA = "0xF34711")]
	private void BPLNPPCEMBG(char CFEMBOCBPNC, int JJLNBKBHJHH)
	{
	}

	[Token(Token = "0x60045A5")]
	[Address(RVA = "0xF34773", Offset = "0xF34773", VA = "0xF34773")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045A6")]
	[Address(RVA = "0xF34933", Offset = "0xF34933", VA = "0xF34933")]
	private void PGIKHADFAPH()
	{
		//IL_0059: Expected I8, but got I4
		//IL_012a: Expected I8, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		TMP_TextInfo tMP_TextInfo2 = default;
		int num5 = default;
		if (num5 != -1)
		{
			if (num4 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo = default;
			if (tMP_TextInfo == null)
			{
			}
			TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
			if (characterInfo == null)
			{
			}
			if (characterInfo.Length <= num5)
			{
				int num6 = 0;
			}
			long num7 = num5 * 316;
			if ((long)"{il2cpp array field local24->}" == 0)
			{
				if (characterInfo == null)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num5)
				{
					int num8 = 0;
				}
				TMP_CharacterInfo tMP_CharacterInfo = characterInfo2[(object)tMP_TextInfo2];
			}
		}
		int num9 = 0;
		Vector3 mousePosition3 = Input.mousePosition;
		int num10 = default;
		num5 = num10;
		if (num5 != -1 && num5 != (nint)tMP_TextInfo2.linkInfo)
		{
			if (num9 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo3.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num5)
			{
				int num11 = 0;
			}
		}
		int num12 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		int num13 = default;
		num5 = num13;
		if (num5 != -1 && num5 != (nint)tMP_TextInfo2.lineInfo)
		{
			if (num12 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_LineInfo[] lineInfo = tMP_TextInfo4.lineInfo;
			if (lineInfo == null)
			{
			}
			if (lineInfo.Length <= num5)
			{
				int num14 = 0;
			}
			long num15 = num5 * 92;
			int num16 = 0;
			if (lineInfo == null)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo5.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (1 < characterInfo3.Length)
			{
				if (characterInfo3 == null)
				{
				}
				TMP_TextInfo tMP_TextInfo6 = default;
				if (tMP_TextInfo6 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo6.characterInfo;
				if (characterInfo4 == null)
				{
				}
				int num17 = default;
				if (characterInfo4.Length <= (nint)tMP_TextInfo6)
				{
					num17 = 0;
				}
				if (tMP_TextInfo6 == null)
				{
				}
				if (tMP_TextInfo6.characterCount <= num17)
				{
					int num18 = 0;
				}
				num16 += 2;
			}
			int num19 = 0;
		}
		int num20 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num21 = default;
		if (num21 != -1)
		{
			if (num20 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo7.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num21)
			{
				int num22 = 0;
			}
			int num23 = 0;
			int num24 = 0;
		}
	}
}
