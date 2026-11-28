using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro.Examples;

[Token(Token = "0x20001B2")]
public class TMP_TextSelector_B : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IPointerUpHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000F25")]
	public RectTransform TextPopup_Prefab_01;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F26")]
	private RectTransform MFDJIIIBGPH;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F27")]
	private TextMeshProUGUI HDKPGMPINDC;

	[Token(Token = "0x4000F28")]
	private const string JJNLBOGCOHA = "You have selected link <#ffff00>";

	[Token(Token = "0x4000F29")]
	private const string LNNIGDKOPIF = "Word Index: <#ffff00>";

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F2A")]
	private TextMeshProUGUI CJBJEHKJIPC;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000F2B")]
	private Canvas CODLJKCIPKM;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F2C")]
	private Camera PFFKOPHKPAF;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000F2D")]
	private bool ODLDCECLNMA;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F2E")]
	private int MKGAFCNHNLB;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000F2F")]
	private int JDFFGFKEHCL;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F30")]
	private int FKJCFEDFPCN;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000F31")]
	private Matrix4x4 FKINNHPFLHK;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000F32")]
	private TMP_MeshInfo[] MKLCFGLOKFE;

	[Token(Token = "0x60045F5")]
	[Address(RVA = "0xBB2EAD", Offset = "0xBB2EAD", VA = "0xBB2EAD", Slot = "8")]
	public void IADBGIBAIDO(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045F6")]
	[Address(RVA = "0xBB2EAE", Offset = "0xBB2EAE", VA = "0xBB2EAE", Slot = "5")]
	public void OnPointerExit(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045F7")]
	[Address(RVA = "0xBB2EB7", Offset = "0xBB2EB7", VA = "0xBB2EB7", Slot = "9")]
	public void APOHPGGNKBI(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045F8")]
	[Address(RVA = "0xBB2EB8", Offset = "0xBB2EB8", VA = "0xBB2EB8", Slot = "10")]
	public void DFKDGBALJAK(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045F9")]
	[Address(RVA = "0xBB2EB9", Offset = "0xBB2EB9", VA = "0xBB2EB9", Slot = "11")]
	public void FOIOMCCNNEE(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045FA")]
	[Address(RVA = "0xBB2EC2", Offset = "0xBB2EC2", VA = "0xBB2EC2", Slot = "12")]
	public void OKGJKIOLPNM(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045FB")]
	[Address(RVA = "0xBB2ECB", Offset = "0xBB2ECB", VA = "0xBB2ECB", Slot = "13")]
	public void OAILHAMNGDM(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045FC")]
	[Address(RVA = "0xBB2ED4", Offset = "0xBB2ED4", VA = "0xBB2ED4")]
	private unsafe void CBLMJCFDCAN()
	{
		//IL_0068: Expected I8, but got I4
		//IL_0128: Expected F4, but got VT
		//IL_0123: Expected native int or pointer, but got VT
		//IL_0178: Expected VT, but got I4
		//IL_0190: Expected VT, but got I4
		//IL_019d: Expected VT, but got I4
		int num;
		int num3 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		Vector2 vector2 = default;
		Matrix4x4 matrix4x = default;
		Vector3 vector3 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		int num41 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		do
		{
			num = 0;
			int num2 = 0;
			Vector3 mousePosition = Input.mousePosition;
			switch (num3)
			{
			default:
			{
				if (num3 == 0)
				{
					break;
				}
				int num4 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					int num5 = 0;
					if (!Input.GetKey(KeyCode.None))
					{
						break;
					}
				}
				if (num2 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num3)
				{
					int num6 = 0;
				}
				long num7 = num3 * 316;
				if (tMP_TextInfo.wordCount == 0)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num3)
				{
					int num8 = 0;
				}
				if (num3 == 0)
				{
				}
				if (tMP_TextInfo3 == null)
				{
				}
				TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
				if (meshInfo == null)
				{
				}
				if (meshInfo.Length <= (nint)tMP_TextInfo3)
				{
					int num9 = 0;
				}
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				Vector3 vector = vector2;
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				int num18 = 0;
				int num19 = 0;
				int num20 = 0;
				int num21 = 0;
				Vector3 zero = Vector3.zero;
				int num22 = 0;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				int num23 = 0;
				int num24 = 0;
				int num25 = 0;
				int num26 = 0;
				int num27 = 0;
				int num28 = 0;
				int num29 = 0;
				int num30 = 0;
				int num31 = 0;
				int num32 = 0;
				int num33 = 0;
				((Matrix4x4*)(nint)matrix4x)->m13 = (float)vector3;
				int num34 = 0;
				int num35 = 0;
				int num36 = 0;
				int num37 = 0;
				int num38 = 0;
				if (0 == 0)
				{
				}
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num39 = 0;
				}
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num40 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)0;
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					num41 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)num41;
				int num42 = 0;
				meshInfo2[8] = (TMP_MeshInfo)num42;
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num43 = 0;
				}
				if (meshInfo2 == null)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				TMP_MeshInfo[] meshInfo3 = tMP_TextInfo5.meshInfo;
				if (meshInfo3 == null)
				{
				}
				if (meshInfo3.Length <= (nint)tMP_TextInfo5)
				{
					int num44 = 0;
				}
				if (meshInfo3 == null)
				{
				}
				int length = meshInfo3.Length;
				length += -7;
				if (meshInfo3 != null)
				{
				}
				continue;
			}
			case -1:
				break;
			}
			break;
		}
		while (num == -1);
		int num45 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60045FD")]
	[Address(RVA = "0xBB72F4", Offset = "0xBB72F4", VA = "0xBB72F4")]
	private void ODGOOBFNPJK()
	{
	}

	[Token(Token = "0x60045FE")]
	[Address(RVA = "0xBB73B7", Offset = "0xBB73B7", VA = "0xBB73B7", Slot = "6")]
	public void OnPointerClick(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x60045FF")]
	[Address(RVA = "0xBB73B8", Offset = "0xBB73B8", VA = "0xBB73B8")]
	private void BNFJDHLOMNK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6004600")]
	[Address(RVA = "0xBB75BE", Offset = "0xBB75BE", VA = "0xBB75BE")]
	private void MEMDJLHHCEG()
	{
	}

	[Token(Token = "0x6004601")]
	[Address(RVA = "0xBB7681", Offset = "0xBB7681", VA = "0xBB7681")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6004602")]
	[Address(RVA = "0xBB7887", Offset = "0xBB7887", VA = "0xBB7887", Slot = "7")]
	public void OnPointerUp(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004603")]
	[Address(RVA = "0xBB7888", Offset = "0xBB7888", VA = "0xBB7888", Slot = "14")]
	public void GGHBFGNIAPH(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004604")]
	[Address(RVA = "0xBB7891", Offset = "0xBB7891", VA = "0xBB7891")]
	private void GOEOBJDBGJA(int AFEDEFGICOJ)
	{
		//IL_00a1: Expected Obj, but got I4
		//IL_00e9: Expected VT, but got Obj
		//IL_0109: Expected VT, but got Obj
		//IL_0128: Expected VT, but got Obj
		//IL_0148: Expected VT, but got Obj
		//IL_0295: Expected Obj, but got I8
		//IL_02a9: Expected Obj, but got I8
		//IL_02b8: Expected Obj, but got I4
		//IL_02f1: Expected VT, but got Obj
		//IL_0306: Expected VT, but got Obj
		//IL_0326: Expected VT, but got Obj
		//IL_0346: Expected VT, but got Obj
		TMP_TextInfo tMP_TextInfo = default;
		if (tMP_TextInfo == null)
		{
		}
		if (tMP_TextInfo.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo2 = default;
		if (tMP_TextInfo2 == null)
		{
		}
		if (tMP_TextInfo2.characterInfo == null)
		{
		}
		int num = 0;
		if (tMP_TextInfo2.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo3 = default;
		if (tMP_TextInfo3 == null)
		{
		}
		TMP_CharacterInfo[] characterInfo = tMP_TextInfo3.characterInfo;
		if (characterInfo == null)
		{
		}
		int num2 = 0;
		if (characterInfo == null)
		{
		}
		long num3 = default;
		if (characterInfo.Length <= num3)
		{
			int num4 = 0;
		}
		if (tMP_TextInfo3.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo4 = default;
		if (tMP_TextInfo4 == null)
		{
		}
		TMP_MeshInfo[] meshInfo = tMP_TextInfo4.meshInfo;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo4)
		{
			int num5 = 0;
		}
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		tMP_TextInfo4.textComponent = (TMP_Text)(object)tMP_TextInfo4;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		tMP_TextInfo4.textComponent = (TMP_Text)0;
		if (tMP_TextInfo4 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo5 = default;
		if (tMP_TextInfo5 == null)
		{
		}
		TMP_MeshInfo[] meshInfo2 = tMP_TextInfo5.meshInfo;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num14 = 0;
		}
		int num15 = 0;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= num3)
		{
			int num16 = 0;
		}
		int num17 = 0;
		meshInfo2[0] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num18 = 0;
		}
		int num19 = 0;
		meshInfo2[1] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= num3)
		{
			int num20 = 0;
		}
		int num21 = 0;
		meshInfo2[0] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num22 = 0;
		}
		int num23 = 0;
		meshInfo2[4] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num24 = 0;
		}
		if (tMP_TextInfo5.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo6 = default;
		if (tMP_TextInfo6 == null)
		{
		}
		TMP_MeshInfo[] meshInfo3 = tMP_TextInfo6.meshInfo;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num25 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= num3)
		{
			int num26 = 0;
		}
		int num27 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= num3)
		{
			int num28 = 0;
		}
		int num29 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num30 = 0;
		}
		int num31 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num32 = 0;
		}
		int num33 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num34 = 0;
		}
		if (tMP_TextInfo6.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo7 = default;
		if (tMP_TextInfo7 == null)
		{
		}
		TMP_MeshInfo[] meshInfo4 = tMP_TextInfo7.meshInfo;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num35 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= num3)
		{
			int num36 = 0;
		}
		int num37 = 0;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= num3)
		{
			int num38 = 0;
		}
		int num39 = 0;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num40 = 0;
		}
		int num41 = 0;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num42 = 0;
		}
		int num43 = 0;
		if (meshInfo4 == null)
		{
		}
		num3 += num3;
		num3 += num3;
		int num44 = 0;
		if (meshInfo4.Length <= num3)
		{
			int num45 = 0;
		}
		tMP_TextInfo4.textComponent = (TMP_Text)num3;
		int num46 = 0;
		int num47 = 0;
		int num48 = 0;
		int num49 = 0;
		tMP_TextInfo4.textComponent = (TMP_Text)num3;
		int num50 = 0;
		int num51 = 0;
		tMP_TextInfo4.textComponent = (TMP_Text)num51;
		int num52 = 0;
		TMP_TextInfo tMP_TextInfo8 = default;
		if (tMP_TextInfo8 == null)
		{
		}
		TMP_MeshInfo[] meshInfo5 = tMP_TextInfo8.meshInfo;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo8)
		{
			int num53 = 0;
		}
		if (meshInfo5 == null)
		{
		}
		int num54 = 0;
		int num55 = 0;
		meshInfo5[0] = (TMP_MeshInfo)tMP_TextInfo8;
		if (meshInfo5 == null)
		{
		}
		int num56 = 0;
		int num57 = 0;
		meshInfo5[0] = (TMP_MeshInfo)tMP_TextInfo8;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo8)
		{
			int num58 = 0;
		}
		int num59 = 0;
		meshInfo5[5] = (TMP_MeshInfo)tMP_TextInfo8;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo8)
		{
			int num60 = 0;
		}
		int num61 = 0;
		meshInfo5[8] = (TMP_MeshInfo)tMP_TextInfo8;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo8)
		{
			int num62 = 0;
		}
		if (tMP_TextInfo8.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo9 = default;
		if (tMP_TextInfo9 == null)
		{
		}
		TMP_MeshInfo[] meshInfo6 = tMP_TextInfo9.meshInfo;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num63 = 0;
		}
		if (meshInfo6 == null)
		{
		}
		int num64 = 0;
		int num65 = 0;
		if (meshInfo6 == null)
		{
		}
		int num66 = 0;
		int num67 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num68 = 0;
		}
		int num69 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num70 = 0;
		}
		int num71 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num72 = 0;
		}
		if (tMP_TextInfo9.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo10 = default;
		if (tMP_TextInfo10 == null)
		{
		}
		TMP_MeshInfo[] meshInfo7 = tMP_TextInfo10.meshInfo;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num73 = 0;
		}
		if (meshInfo7 == null)
		{
		}
		int num74 = 0;
		int num75 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num76 = 0;
		}
		int num77 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num78 = 0;
		}
		int num79 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num80 = 0;
		}
		int num81 = 0;
		if (tMP_TextInfo10.wordCount != 0)
		{
		}
	}

	[Token(Token = "0x6004605")]
	[Address(RVA = "0xBB8B73", Offset = "0xBB8B73", VA = "0xBB8B73", Slot = "15")]
	public void EEILDBIBLEO(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004606")]
	[Address(RVA = "0xBB8B74", Offset = "0xBB8B74", VA = "0xBB8B74")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6004607")]
	[Address(RVA = "0xBB8C37", Offset = "0xBB8C37", VA = "0xBB8C37")]
	private void MLFDCODDFEI()
	{
	}

	[Token(Token = "0x6004608")]
	[Address(RVA = "0xBB8CFA", Offset = "0xBB8CFA", VA = "0xBB8CFA")]
	private void PMHFKMEPCAK(UnityEngine.Object GBOMIIOACLH)
	{
		int num = 0;
		bool flag = default;
		TMP_TextInfo tMP_TextInfo = default;
		if (flag && tMP_TextInfo != null)
		{
		}
	}

	[Token(Token = "0x6004609")]
	[Address(RVA = "0xBB8DC2", Offset = "0xBB8DC2", VA = "0xBB8DC2")]
	private void HHODDGAKHIL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600460A")]
	[Address(RVA = "0xBB8FC8", Offset = "0xBB8FC8", VA = "0xBB8FC8")]
	private void BCIMNNEEBJO()
	{
	}

	[Token(Token = "0x600460B")]
	[Address(RVA = "0xBB908B", Offset = "0xBB908B", VA = "0xBB908B", Slot = "16")]
	public void FNABGHPEJMJ(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600460C")]
	[Address(RVA = "0xBB9094", Offset = "0xBB9094", VA = "0xBB9094", Slot = "17")]
	public void MNNNFNDJILL(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600460D")]
	[Address(RVA = "0xBB9095", Offset = "0xBB9095", VA = "0xBB9095")]
	private void JGNCGINHHDP(UnityEngine.Object GBOMIIOACLH)
	{
		int num = 0;
		bool flag = default;
		TMP_TextInfo tMP_TextInfo = default;
		if (flag && tMP_TextInfo != null)
		{
		}
	}

	[Token(Token = "0x600460E")]
	[Address(RVA = "0xBB915D", Offset = "0xBB915D", VA = "0xBB915D")]
	private void EDGLMDBHAME()
	{
		//IL_0063: Expected I8, but got I4
		//IL_0159: Invalid comparison between I4 and VT
		//IL_016a: Invalid comparison between I4 and VT
		int num;
		int num3 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		Vector2 vector2 = default;
		Vector3 vector3 = default;
		Vector3 vector4 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		do
		{
			num = 0;
			int num2 = 0;
			Vector3 mousePosition = Input.mousePosition;
			switch (num3)
			{
			default:
			{
				if (num3 == 0)
				{
					break;
				}
				int num4 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					int num5 = 0;
					if (!Input.GetKey(KeyCode.None))
					{
						break;
					}
				}
				if (num2 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num3)
				{
					int num6 = 0;
				}
				long num7 = num3 * 316;
				if (tMP_TextInfo.wordCount == 0)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num3)
				{
					int num8 = 0;
				}
				if (tMP_TextInfo2.wordCount == 0)
				{
				}
				if (tMP_TextInfo3 == null)
				{
				}
				TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
				if (meshInfo == null)
				{
				}
				if (meshInfo.Length <= (nint)characterInfo2)
				{
					int num9 = 0;
				}
				if (characterInfo2 == null)
				{
					int num10 = 0;
				}
				if (characterInfo2.Length <= num7)
				{
					int num11 = 0;
				}
				if (characterInfo2.Length <= (nint)characterInfo2)
				{
					int num12 = 0;
				}
				int num13 = 0;
				Vector3 vector = vector2;
				if (characterInfo2.Length <= num7)
				{
					int num14 = 0;
				}
				int num15 = 0;
				if (characterInfo2.Length <= num7)
				{
					int num16 = 0;
				}
				long num17 = num7 + 1;
				if (characterInfo2.Length <= num17)
				{
					int num18 = 0;
				}
				int num19 = 0;
				if (characterInfo2.Length <= num17)
				{
				}
				if (characterInfo2.Length <= 3)
				{
					int num20 = 0;
				}
				int num21 = 0;
				if (characterInfo2.Length <= 5)
				{
					int num22 = 0;
				}
				characterInfo2[2] = (TMP_CharacterInfo)vector3;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)characterInfo2.Length) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector3))
				{
					int num23 = 0;
				}
				int num24 = 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)characterInfo2.Length) <= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector4))
				{
				}
				characterInfo2[2] = (TMP_CharacterInfo)vector4;
				Vector3 zero = Vector3.zero;
				int num25 = 0;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				int num26 = 0;
				int num27 = 0;
				int num28 = 0;
				int num29 = 0;
				int num30 = 0;
				int num31 = 0;
				int num32 = 0;
				int num33 = 0;
				int num34 = 0;
				int num35 = 0;
				int num36 = 0;
				int num37 = 0;
				int num38 = 0;
				int num39 = 0;
				int num40 = 0;
				int num41 = 0;
				int num42 = 0;
				int num43 = 0;
				int num44 = 0;
				if (0 == 0)
				{
				}
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
				if (meshInfo2 == null)
				{
				}
				int num45 = 0;
				if (meshInfo2 == null)
				{
				}
				int num46 = 0;
				int num47 = 0;
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num48 = 0;
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num49 = 0;
				}
				if (tMP_TextInfo4.wordCount == 0)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				if (tMP_TextInfo5.meshInfo != null)
				{
				}
				goto IL_0221;
			}
			case -1:
				break;
			}
			break;
			IL_0221:
			int num50 = 0;
		}
		while (num == -1);
		int num51 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		int num52 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600460F")]
	[Address(RVA = "0xBBB160", Offset = "0xBBB160", VA = "0xBBB160", Slot = "4")]
	public void OnPointerEnter(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004610")]
	[Address(RVA = "0xBBB169", Offset = "0xBBB169", VA = "0xBBB169")]
	private unsafe void NAEKKDIPLGG(int AFEDEFGICOJ)
	{
		//IL_00c3: Expected VT, but got Obj
		//IL_00e3: Expected VT, but got Obj
		//IL_0103: Expected VT, but got Obj
		//IL_0123: Expected VT, but got Obj
		//IL_02eb: Expected native int or pointer, but got Obj
		//IL_030f: Expected I4, but got Obj
		//IL_030a: Expected native int or pointer, but got Obj
		//IL_0329: Expected native int or pointer, but got Obj
		//IL_0348: Expected native int or pointer, but got Obj
		TMP_TextInfo tMP_TextInfo = default;
		if (tMP_TextInfo == null)
		{
		}
		int characterCount = tMP_TextInfo.characterCount;
		if (tMP_TextInfo == null)
		{
		}
		TMP_TextInfo tMP_TextInfo2 = default;
		if (tMP_TextInfo2 == null)
		{
		}
		if (tMP_TextInfo2.characterInfo == null)
		{
		}
		int num = 0;
		if (tMP_TextInfo2.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo3 = default;
		if (tMP_TextInfo3 == null)
		{
		}
		TMP_CharacterInfo[] characterInfo = tMP_TextInfo3.characterInfo;
		if (characterInfo == null)
		{
		}
		int num2 = 0;
		if (characterInfo == null)
		{
		}
		int num3 = 0;
		if (tMP_TextInfo3.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo4 = default;
		if (tMP_TextInfo4 == null)
		{
		}
		if (tMP_TextInfo4.meshInfo == null)
		{
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		long num8 = default;
		long num7 = num8 + 1;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		TMP_TextInfo tMP_TextInfo5 = default;
		if (tMP_TextInfo5 == null)
		{
		}
		TMP_MeshInfo[] meshInfo = tMP_TextInfo5.meshInfo;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= num8)
		{
			int num15 = 0;
		}
		int num16 = 0;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= num13)
		{
			int num17 = 0;
		}
		int num18 = 0;
		meshInfo[0] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo5)
		{
			int num19 = 0;
		}
		int num20 = 0;
		meshInfo[1] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo5)
		{
			int num21 = 0;
		}
		int num22 = 0;
		meshInfo[2] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo5)
		{
			int num23 = 0;
		}
		int num24 = 0;
		meshInfo[3] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo5)
		{
			int num25 = 0;
		}
		if (tMP_TextInfo5.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo6 = default;
		if (tMP_TextInfo6 == null)
		{
		}
		TMP_MeshInfo[] meshInfo2 = tMP_TextInfo6.meshInfo;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo6)
		{
			int num26 = 0;
		}
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= num13)
		{
			int num27 = 0;
		}
		int num28 = 0;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo6)
		{
			int num29 = 0;
		}
		int num30 = 0;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo6)
		{
			int num31 = 0;
		}
		int num32 = 0;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo6)
		{
			int num33 = 0;
		}
		int num34 = 0;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo6)
		{
			int num35 = 0;
		}
		if (tMP_TextInfo6.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo7 = default;
		if (tMP_TextInfo7 == null)
		{
		}
		TMP_MeshInfo[] meshInfo3 = tMP_TextInfo7.meshInfo;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo7)
		{
			int num36 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= num13)
		{
			int num37 = 0;
		}
		int num38 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo7)
		{
			int num39 = 0;
		}
		int num40 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo7)
		{
			int num41 = 0;
		}
		int num42 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo7)
		{
			int num43 = 0;
		}
		if (0 == 0)
		{
		}
		tMP_TextInfo7 = (TMP_TextInfo)(object)((object)tMP_TextInfo7 + (object)tMP_TextInfo7);
		int num44 = 0;
		int num45 = 0;
		tMP_TextInfo7.textComponent = (TMP_Text)(object)tMP_TextInfo7;
		int num46 = 0;
		int num47 = 0;
		tMP_TextInfo7.textComponent = (TMP_Text)(object)tMP_TextInfo7;
		int num48 = 0;
		int num49 = 0;
		tMP_TextInfo7.textComponent = (TMP_Text)(object)tMP_TextInfo7;
		int num50 = 0;
		int num51 = 0;
		tMP_TextInfo7.textComponent = (TMP_Text)(object)tMP_TextInfo7;
		if (tMP_TextInfo7 == null)
		{
		}
		if (tMP_TextInfo7.characterCount <= (nint)tMP_TextInfo7)
		{
			int num52 = 0;
		}
		if (tMP_TextInfo7.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo8 = default;
		if (tMP_TextInfo8 == null)
		{
		}
		TMP_MeshInfo[] meshInfo4 = tMP_TextInfo8.meshInfo;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo8)
		{
			int num53 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo8)
		{
			int num54 = 0;
		}
		int num55 = 0;
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo4)->mesh, tMP_TextInfo8);
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo8)
		{
			int num56 = 0;
		}
		int num57 = 0;
		((TMP_MeshInfo*)(nint)meshInfo4)->vertexCount = (int)tMP_TextInfo8;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo8)
		{
			int num58 = 0;
		}
		int num59 = 0;
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo4)->vertices, tMP_TextInfo8);
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo8)
		{
			int num60 = 0;
		}
		int num61 = 0;
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo4)->normals, tMP_TextInfo8);
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo8)
		{
			int num62 = 0;
		}
		if (tMP_TextInfo8.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo9 = default;
		if (tMP_TextInfo9 == null)
		{
		}
		TMP_MeshInfo[] meshInfo5 = tMP_TextInfo9.meshInfo;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo9)
		{
			int num63 = 0;
		}
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo9)
		{
			int num64 = 0;
		}
		int num65 = 0;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo9)
		{
			int num66 = 0;
		}
		int num67 = 0;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo9)
		{
			int num68 = 0;
		}
		int num69 = 0;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo9)
		{
			int num70 = 0;
		}
		int num71 = 0;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo9)
		{
			int num72 = 0;
		}
		if (tMP_TextInfo9.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo10 = default;
		if (tMP_TextInfo10 == null)
		{
		}
		TMP_MeshInfo[] meshInfo6 = tMP_TextInfo10.meshInfo;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo10)
		{
			int num73 = 0;
		}
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo10)
		{
			int num74 = 0;
		}
		int num75 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo10)
		{
			int num76 = 0;
		}
		int num77 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo10)
		{
			int num78 = 0;
		}
		int num79 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo10)
		{
			int num80 = 0;
		}
		int num81 = 0;
		if (tMP_TextInfo10.wordCount != 0)
		{
		}
	}

	[Token(Token = "0x6004611")]
	[Address(RVA = "0xBBC4C0", Offset = "0xBBC4C0", VA = "0xBBC4C0")]
	private void ADNEDPDKHGH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6004612")]
	[Address(RVA = "0xBBC6CA", Offset = "0xBBC6CA", VA = "0xBBC6CA", Slot = "18")]
	public void NCHLPJLJMKJ(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004613")]
	[Address(RVA = "0xBBC6CB", Offset = "0xBBC6CB", VA = "0xBBC6CB")]
	private void PEAHGPBDMEL()
	{
	}

	[Token(Token = "0x6004614")]
	[Address(RVA = "0xBBC78E", Offset = "0xBBC78E", VA = "0xBBC78E")]
	private unsafe void HMPFGLPFMFA()
	{
		//IL_0068: Expected I8, but got I4
		//IL_012d: Expected F4, but got VT
		//IL_0128: Expected native int or pointer, but got VT
		//IL_017e: Expected VT, but got I4
		//IL_0196: Expected VT, but got I4
		//IL_01ae: Expected VT, but got I4
		//IL_01c6: Expected VT, but got I4
		int num;
		int num3 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		Vector2 vector2 = default;
		Matrix4x4 matrix4x = default;
		Vector3 vector3 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		do
		{
			num = 0;
			int num2 = 0;
			Vector3 mousePosition = Input.mousePosition;
			switch (num3)
			{
			default:
			{
				if (num3 == 0)
				{
					break;
				}
				int num4 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					int num5 = 0;
					if (!Input.GetKey(KeyCode.None))
					{
						break;
					}
				}
				if (num2 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num3)
				{
					int num6 = 0;
				}
				long num7 = num3 * 316;
				if (tMP_TextInfo.wordCount == 0)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num3)
				{
					int num8 = 0;
				}
				if (tMP_TextInfo2.wordCount == 0)
				{
				}
				if (tMP_TextInfo3 == null)
				{
				}
				TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
				if (meshInfo == null)
				{
				}
				if (meshInfo.Length <= (nint)tMP_TextInfo3)
				{
					int num9 = 0;
				}
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				Vector3 vector = vector2;
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				int num18 = 0;
				int num19 = 0;
				int num20 = 0;
				int num21 = 0;
				Vector3 zero = Vector3.zero;
				int num22 = 0;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				int num23 = 0;
				int num24 = 0;
				int num25 = 0;
				int num26 = 0;
				int num27 = 0;
				int num28 = 0;
				int num29 = 0;
				int num30 = 0;
				int num31 = 0;
				int num32 = 0;
				int num33 = 0;
				((Matrix4x4*)(nint)matrix4x)->m13 = (float)vector3;
				int num34 = 0;
				int num35 = 0;
				int num36 = 0;
				int num37 = 0;
				int num38 = 0;
				if (0 == 0)
				{
				}
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num39 = 0;
				}
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num40 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)num37;
				if (meshInfo2.Length <= num7)
				{
					int num41 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)num37;
				if (meshInfo2.Length <= num7)
				{
					int num42 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)num37;
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num43 = 0;
				}
				meshInfo2[4] = (TMP_MeshInfo)num37;
				if (tMP_TextInfo4.wordCount == 0)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				TMP_MeshInfo[] meshInfo3 = tMP_TextInfo5.meshInfo;
				if (meshInfo3 == null)
				{
				}
				if (meshInfo3.Length <= (nint)tMP_TextInfo5)
				{
					int num44 = 0;
				}
				continue;
			}
			case -1:
				break;
			}
			break;
		}
		while (num == -1);
		int num45 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6004615")]
	[Address(RVA = "0xBB6111", Offset = "0xBB6111", VA = "0xBB6111")]
	private unsafe void HDKEJMFDHBP(int AFEDEFGICOJ)
	{
		//IL_0099: Expected native int or pointer, but got Obj
		//IL_00c8: Expected Obj, but got I4
		//IL_00c3: Expected native int or pointer, but got Obj
		//IL_00f2: Expected Obj, but got I4
		//IL_00ed: Expected native int or pointer, but got Obj
		//IL_00fb: Invalid comparison between VT and I4
		//IL_017a: Invalid comparison between I4 and VT
		//IL_0188: Invalid comparison between I4 and VT
		//IL_01a5: Invalid comparison between I4 and VT
		//IL_01b3: Invalid comparison between I4 and VT
		//IL_01d0: Invalid comparison between I4 and VT
		//IL_01de: Invalid comparison between I4 and VT
		//IL_01fb: Invalid comparison between I4 and VT
		//IL_0394: Expected native int or pointer, but got Obj
		//IL_039d: Expected native int or pointer, but got Obj
		//IL_03e3: Invalid comparison between VT and I4
		//IL_03fb: Expected VT, but got Obj
		//IL_0426: Expected VT, but got Obj
		//IL_043c: Expected VT, but got Obj
		//IL_0413: Expected VT, but got Obj
		//IL_0454: Expected VT, but got Obj
		//IL_0495: Invalid comparison between VT and I4
		//IL_04e8: Invalid comparison between VT and I4
		TMP_TextInfo tMP_TextInfo = default;
		if (tMP_TextInfo == null)
		{
		}
		if (tMP_TextInfo == null)
		{
		}
		TMP_TextInfo tMP_TextInfo2 = default;
		if (tMP_TextInfo2 == null)
		{
		}
		if (tMP_TextInfo2.characterInfo == null)
		{
		}
		int num = 0;
		if (tMP_TextInfo2.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo3 = default;
		if (tMP_TextInfo3 == null)
		{
		}
		TMP_CharacterInfo[] characterInfo = tMP_TextInfo3.characterInfo;
		if (characterInfo == null)
		{
		}
		int num2 = 0;
		if (characterInfo == null)
		{
		}
		int num3 = 0;
		if (tMP_TextInfo3.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo4 = default;
		if (tMP_TextInfo4 == null)
		{
		}
		TMP_MeshInfo[] meshInfo = tMP_TextInfo4.meshInfo;
		if (meshInfo == null)
		{
		}
		int num4 = 0;
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num5 = 0;
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num6 = 0;
		}
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num7 = 0;
		}
		int num8 = 0;
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, meshInfo);
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num9 = 0;
		}
		int num10 = default;
		if (meshInfo.Length <= (nint)meshInfo)
		{
			num10 = 0;
		}
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, (Vector3[])num10);
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num11 = 0;
		}
		int num12 = default;
		if (meshInfo.Length <= (nint)meshInfo)
		{
			num12 = 0;
		}
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, (Vector3[])num12);
		if (meshInfo[2] == (TMP_MeshInfo)(object)0)
		{
		}
		TMP_TextInfo tMP_TextInfo5 = default;
		if (tMP_TextInfo5 == null)
		{
		}
		TMP_MeshInfo[] meshInfo2 = tMP_TextInfo5.meshInfo;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num13 = 0;
		}
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo5)
		{
			int num14 = 0;
		}
		if (meshInfo2 == null)
		{
		}
		if (meshInfo == null)
		{
		}
		if (meshInfo2.Length <= (nint)meshInfo)
		{
			int num15 = 0;
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num16 = 0;
		}
		TMP_MeshInfo tMP_MeshInfo = (meshInfo2[0] = meshInfo[(object)meshInfo]);
		if (meshInfo2 == null)
		{
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo2.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo))
		{
			int num17 = 0;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo))
		{
			int num18 = 0;
		}
		TMP_MeshInfo tMP_MeshInfo2 = default;
		meshInfo2[1] = tMP_MeshInfo2;
		if (meshInfo2 == null)
		{
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo2.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo2))
		{
			int num19 = 0;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo2))
		{
			int num20 = 0;
		}
		TMP_MeshInfo tMP_MeshInfo3 = default;
		meshInfo2[1] = tMP_MeshInfo3;
		if (meshInfo2 == null)
		{
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo2.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo3))
		{
			int num21 = 0;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo3))
		{
			int num22 = 0;
		}
		TMP_MeshInfo tMP_MeshInfo4 = default;
		meshInfo2[2] = tMP_MeshInfo4;
		if (meshInfo2 == null)
		{
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo2.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo4))
		{
			int num23 = 0;
		}
		if (tMP_MeshInfo4.uvs2 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo6 = default;
		if (tMP_TextInfo6 == null)
		{
		}
		TMP_MeshInfo[] meshInfo3 = tMP_TextInfo6.meshInfo;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num24 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (meshInfo == null)
		{
		}
		if (meshInfo3.Length <= (nint)meshInfo)
		{
			int num25 = 0;
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num26 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num27 = 0;
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo6)
		{
			int num28 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num29 = 0;
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo6)
		{
			int num30 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)meshInfo)
		{
			int num31 = 0;
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num32 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num33 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo7 = default;
		if (tMP_TextInfo7 == null)
		{
		}
		TMP_MeshInfo[] meshInfo4 = tMP_TextInfo7.meshInfo;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num34 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		if (meshInfo == null)
		{
		}
		if (meshInfo4.Length <= (nint)meshInfo)
		{
			int num35 = 0;
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num36 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num37 = 0;
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo7)
		{
			int num38 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num39 = 0;
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo7)
		{
			int num40 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num41 = 0;
		}
		if (meshInfo.Length <= (nint)tMP_TextInfo7)
		{
			int num42 = 0;
		}
		if (meshInfo == null)
		{
		}
		if (meshInfo == null)
		{
		}
		if (meshInfo == null)
		{
		}
		int num43 = 0;
		if (meshInfo != null)
		{
		}
		int num44 = 0;
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, meshInfo);
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, meshInfo);
		if (meshInfo == null)
		{
		}
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num45 = 0;
		}
		if (meshInfo == null)
		{
		}
		TMP_TextInfo tMP_TextInfo8 = default;
		if (tMP_TextInfo8 == null)
		{
		}
		TMP_MeshInfo[] meshInfo5 = tMP_TextInfo8.meshInfo;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo8)
		{
			int num46 = 0;
		}
		if (meshInfo5 == null)
		{
		}
		TMP_MeshInfo tMP_MeshInfo5 = default;
		if (tMP_MeshInfo5 == (TMP_MeshInfo)(object)0)
		{
		}
		int num47 = 0;
		Vector4[] tangents = tMP_MeshInfo5.tangents;
		meshInfo5[0] = (TMP_MeshInfo)tangents;
		if (meshInfo5 != null)
		{
			Vector4[] tangents2 = tMP_MeshInfo5.tangents;
			meshInfo5[0] = (TMP_MeshInfo)tangents2;
		}
		Vector4[] tangents3 = tMP_MeshInfo5.tangents;
		meshInfo5[0] = (TMP_MeshInfo)tangents3;
		int num48 = 0;
		Vector4[] tangents4 = tMP_MeshInfo5.tangents;
		meshInfo5[0] = (TMP_MeshInfo)tangents4;
		if (meshInfo5 == null)
		{
		}
		Vector4[] tangents5 = tMP_MeshInfo5.tangents;
		meshInfo5[0] = (TMP_MeshInfo)tangents5;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tangents5)
		{
			int num49 = 0;
		}
		if (meshInfo5 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo9 = default;
		if (tMP_TextInfo9 == null)
		{
		}
		TMP_MeshInfo[] meshInfo6 = tMP_TextInfo9.meshInfo;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num50 = 0;
		}
		if (meshInfo6 == null)
		{
		}
		Vector4 vector = default;
		if (vector == (Vector4)(object)0)
		{
		}
		int num51 = 0;
		if (meshInfo6 != null)
		{
		}
		int num52 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num53 = 0;
		}
		if (meshInfo6 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo10 = default;
		if (tMP_TextInfo10 == null)
		{
		}
		TMP_MeshInfo[] meshInfo7 = tMP_TextInfo10.meshInfo;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num54 = 0;
		}
		if (meshInfo7 == null)
		{
		}
		if (vector == (Vector4)(object)0)
		{
		}
		int num55 = 0;
		if (meshInfo7 != null)
		{
		}
		int num56 = 0;
		if (meshInfo7 == null)
		{
		}
		if (tMP_TextInfo10.wordCount != 0)
		{
		}
	}

	[Token(Token = "0x6004616")]
	[Address(RVA = "0xBBFADD", Offset = "0xBBFADD", VA = "0xBBFADD")]
	private void MEFMHABMBHD()
	{
		//IL_0068: Expected I8, but got I4
		//IL_01aa: Expected VT, but got I4
		int num;
		int num3 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		Vector2 vector2 = default;
		Vector3 vector4 = default;
		Vector3 vector6 = default;
		Vector3 vector8 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		do
		{
			num = 0;
			int num2 = 0;
			Vector3 mousePosition = Input.mousePosition;
			switch (num3)
			{
			default:
			{
				if (num3 == 0)
				{
					break;
				}
				int num4 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					int num5 = 0;
					if (!Input.GetKey(KeyCode.None))
					{
						break;
					}
				}
				if (num2 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num3)
				{
					int num6 = 0;
				}
				long num7 = num3 * 316;
				if (tMP_TextInfo.wordCount == 0)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num3)
				{
					int num8 = 0;
				}
				if (tMP_TextInfo2.wordCount == 0)
				{
				}
				if (tMP_TextInfo3 == null)
				{
				}
				TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
				if (meshInfo == null)
				{
				}
				if (meshInfo.Length <= (nint)tMP_TextInfo3)
				{
					int num9 = 0;
				}
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				Vector3 vector = vector2;
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				Vector3 vector3 = vector4;
				int num17 = 0;
				int num18 = 0;
				int num19 = 0;
				int num20 = 0;
				int num21 = 0;
				Vector3 zero = Vector3.zero;
				int num22 = 0;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				int num23 = 0;
				int num24 = 0;
				int num25 = 0;
				int num26 = 0;
				int num27 = 0;
				int num28 = 0;
				int num29 = 0;
				int num30 = 0;
				int num31 = 0;
				int num32 = 0;
				Vector3 vector5 = vector6;
				int num33 = 0;
				int num34 = 0;
				Vector3 vector7 = vector8;
				int num35 = 0;
				int num36 = 0;
				int num37 = 0;
				int num38 = 0;
				if (0 == 0)
				{
				}
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num39 = 0;
				}
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num40 = 0;
				}
				if (meshInfo2.Length <= num37)
				{
					int num41 = 0;
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num42 = 0;
				}
				if (meshInfo2.Length <= 5)
				{
					int num43 = 0;
				}
				meshInfo2[5] = (TMP_MeshInfo)num37;
				if (meshInfo2 == null)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				TMP_MeshInfo[] meshInfo3 = tMP_TextInfo5.meshInfo;
				if (meshInfo3 == null)
				{
				}
				if (meshInfo3.Length <= (nint)tMP_TextInfo5)
				{
					int num44 = 0;
				}
				if (meshInfo3 == null)
				{
				}
				int length = meshInfo3.Length;
				length += -4;
				if (meshInfo3 != null)
				{
				}
				continue;
			}
			case -1:
				break;
			}
			break;
		}
		while (num == -1);
		int num45 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		int num46 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6004617")]
	[Address(RVA = "0xBC1AE6", Offset = "0xBC1AE6", VA = "0xBC1AE6")]
	private void PDDCILGMDDJ()
	{
	}

	[Token(Token = "0x6004618")]
	[Address(RVA = "0xBC1BA9", Offset = "0xBC1BA9", VA = "0xBC1BA9")]
	public TMP_TextSelector_B()
	{
	}

	[Token(Token = "0x6004619")]
	[Address(RVA = "0xBB4EE1", Offset = "0xBB4EE1", VA = "0xBB4EE1")]
	private void DIEKBDGHJMB(int AFEDEFGICOJ)
	{
		//IL_00e6: Expected VT, but got Obj
		//IL_0104: Expected VT, but got Obj
		//IL_0122: Expected VT, but got Obj
		//IL_0140: Expected VT, but got Obj
		//IL_0309: Expected VT, but got Obj
		//IL_0328: Expected VT, but got Obj
		//IL_0347: Expected VT, but got Obj
		//IL_0366: Expected VT, but got Obj
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		int num2;
		long num3 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		TMP_MeshInfo[] meshInfo;
		do
		{
			if (tMP_TextInfo == null)
			{
			}
			int characterCount = tMP_TextInfo.characterCount;
			if (tMP_TextInfo == null)
			{
			}
			if (tMP_TextInfo2 == null)
			{
			}
			if (tMP_TextInfo2.characterInfo == null)
			{
			}
			int num = 0;
			if (tMP_TextInfo2.wordCount == 0)
			{
			}
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo = tMP_TextInfo3.characterInfo;
			if (characterInfo == null)
			{
			}
			num2 = 0;
			if (characterInfo == null)
			{
			}
			if (characterInfo.Length <= num3)
			{
				int num4 = 0;
			}
			if (characterInfo == null)
			{
			}
			if (tMP_TextInfo4 == null)
			{
			}
			meshInfo = tMP_TextInfo4.meshInfo;
			if (meshInfo == null)
			{
			}
		}
		while (meshInfo.Length > num3);
		if (0 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num5 = 0;
		if (0 == 0)
		{
		}
		int num6 = 0;
		if (0 == 0)
		{
		}
		int num7 = 0;
		if (0 == 0)
		{
		}
		int num8 = 0;
		int num9 = 0;
		if (16 == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo5 = default;
		if (tMP_TextInfo5 == null)
		{
		}
		TMP_MeshInfo[] meshInfo2 = tMP_TextInfo5.meshInfo;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num10 = 0;
		}
		if (7 == 0)
		{
		}
		int num11 = 0;
		if (meshInfo2 == null)
		{
		}
		if (7 == 0)
		{
		}
		if (meshInfo2.Length <= 6)
		{
			int num12 = 0;
		}
		int num13 = 0;
		meshInfo2[0] = (TMP_MeshInfo)this;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= 6)
		{
			int num14 = 0;
		}
		int num15 = 0;
		meshInfo2[0] = (TMP_MeshInfo)this;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)this)
		{
			int num16 = 0;
		}
		int num17 = 0;
		meshInfo2[1] = (TMP_MeshInfo)this;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)this)
		{
			int num18 = 0;
		}
		int num19 = 0;
		meshInfo2[7] = (TMP_MeshInfo)this;
		TMP_MeshInfo[] mKLCFGLOKFE = MKLCFGLOKFE;
		if (mKLCFGLOKFE == null)
		{
		}
		if (mKLCFGLOKFE.Length <= (nint)this)
		{
			int num20 = 0;
		}
		TextMeshProUGUI cJBJEHKJIPC = CJBJEHKJIPC;
		if ((object)cJBJEHKJIPC == null)
		{
		}
		TMP_TextInfo textInfo = cJBJEHKJIPC.textInfo;
		if (textInfo == null)
		{
		}
		TMP_MeshInfo[] meshInfo3 = textInfo.meshInfo;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)textInfo)
		{
			int num21 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		if (7 == 0)
		{
		}
		if (meshInfo3.Length <= 6)
		{
			int num22 = 0;
		}
		int num23 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= 6)
		{
			int num24 = 0;
		}
		int num25 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)textInfo)
		{
			int num26 = 0;
		}
		int num27 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)textInfo)
		{
			int num28 = 0;
		}
		int num29 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)textInfo)
		{
			int num30 = 0;
		}
		if (textInfo.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo6 = default;
		if (tMP_TextInfo6 == null)
		{
		}
		TMP_MeshInfo[] meshInfo4 = tMP_TextInfo6.meshInfo;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo6)
		{
			int num31 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		if (7 == 0)
		{
		}
		if (meshInfo4.Length <= 6)
		{
			int num32 = 0;
		}
		int num33 = 0;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo6)
		{
			int num34 = 0;
		}
		int num35 = 0;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo6)
		{
			int num36 = 0;
		}
		int num37 = 0;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo6)
		{
			int num38 = 0;
		}
		int num39 = 0;
		if (num39 == 0)
		{
		}
		int num40 = 0;
		int num41 = 0;
		if (num39 == 0)
		{
		}
		int num42 = 0;
		int num43 = 0;
		if (num39 == 0)
		{
		}
		int num44 = 0;
		int num45 = 0;
		if (num39 == 0)
		{
		}
		int num46 = 0;
		num39 += 100;
		int num47 = 0;
		if (num39 == 0)
		{
		}
		int num48 = 0;
		if (num39 == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo7 = default;
		if (tMP_TextInfo7 == null)
		{
		}
		TMP_MeshInfo[] meshInfo5 = tMP_TextInfo7.meshInfo;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo7)
		{
			int num49 = 0;
		}
		if (meshInfo5 == null)
		{
		}
		if (num39 == 0)
		{
		}
		if (meshInfo5.Length == 0)
		{
			int num50 = 0;
		}
		int num51 = 0;
		meshInfo5[0] = (TMP_MeshInfo)tMP_TextInfo7;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length == 0)
		{
			int num52 = 0;
		}
		int num53 = 0;
		meshInfo5[0] = (TMP_MeshInfo)tMP_TextInfo7;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= 1)
		{
			int num54 = 0;
		}
		int num55 = 0;
		meshInfo5[1] = (TMP_MeshInfo)tMP_TextInfo7;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= 1)
		{
			int num56 = 0;
		}
		int num57 = 0;
		meshInfo5[1] = (TMP_MeshInfo)tMP_TextInfo7;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo7)
		{
			int num58 = 0;
		}
		if (meshInfo5 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo8 = default;
		if (tMP_TextInfo8 == null)
		{
		}
		TMP_MeshInfo[] meshInfo6 = tMP_TextInfo8.meshInfo;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo8)
		{
			int num59 = 0;
		}
		if (meshInfo6 == null)
		{
		}
		if (num39 == 0)
		{
		}
		if (meshInfo6.Length == 0)
		{
			int num60 = 0;
		}
		int num61 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= 1)
		{
			int num62 = 0;
		}
		int num63 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= 5)
		{
			int num64 = 0;
		}
		int num65 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= 1)
		{
			int num66 = 0;
		}
		int num67 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo8)
		{
			int num68 = 0;
		}
		if (meshInfo6 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo9 = default;
		if (tMP_TextInfo9 == null)
		{
		}
		TMP_MeshInfo[] meshInfo7 = tMP_TextInfo9.meshInfo;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo9)
		{
			int num69 = 0;
		}
		if (meshInfo7 == null)
		{
		}
		if (num39 == 0)
		{
		}
		if (meshInfo7.Length == 0)
		{
			int num70 = 0;
		}
		int num71 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length == 0)
		{
			int num72 = 0;
		}
		int num73 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= 2)
		{
			int num74 = 0;
		}
		int num75 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= 1)
		{
			int num76 = 0;
		}
		int num77 = 0;
		if (meshInfo7 != null)
		{
		}
	}

	[Token(Token = "0x600461A")]
	[Address(RVA = "0xBC1BDC", Offset = "0xBC1BDC", VA = "0xBC1BDC", Slot = "19")]
	public void ONFNCOKJLEN(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600461B")]
	[Address(RVA = "0xBC1BDD", Offset = "0xBC1BDD", VA = "0xBC1BDD", Slot = "20")]
	public void BNAMKNNIDKG(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600461C")]
	[Address(RVA = "0xBC1BE6", Offset = "0xBC1BE6", VA = "0xBC1BE6")]
	private void BDJODEMCOHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600461D")]
	[Address(RVA = "0xBC1DEC", Offset = "0xBC1DEC", VA = "0xBC1DEC", Slot = "21")]
	public void DJMPBKNGGKK(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x600461E")]
	[Address(RVA = "0xBC1DF5", Offset = "0xBC1DF5", VA = "0xBC1DF5")]
	private unsafe void POBKMEDOOJF()
	{
		//IL_0068: Expected I8, but got I4
		//IL_011e: Expected F4, but got I4
		//IL_0119: Expected native int or pointer, but got VT
		//IL_012c: Expected F4, but got I4
		//IL_0127: Expected native int or pointer, but got VT
		//IL_0198: Expected VT, but got Obj
		//IL_01b0: Expected VT, but got Obj
		//IL_01c7: Expected VT, but got I4
		//IL_01de: Expected VT, but got I4
		int num;
		int num3 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		Vector2 vector2 = default;
		Vector3 vector3 = default;
		Matrix4x4 matrix4x = default;
		Vector3 vector5 = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		int num47 = default;
		int num48 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		do
		{
			num = 0;
			int num2 = 0;
			Vector3 mousePosition = Input.mousePosition;
			switch (num3)
			{
			default:
			{
				if (num3 == 0)
				{
					break;
				}
				int num4 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					int num5 = 0;
					if (!Input.GetKey(KeyCode.None))
					{
						break;
					}
				}
				if (num2 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num3)
				{
					int num6 = 0;
				}
				long num7 = num3 * 316;
				if (tMP_TextInfo.wordCount == 0)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num3)
				{
					int num8 = 0;
				}
				if (num3 == 0)
				{
				}
				if (tMP_TextInfo3 == null)
				{
				}
				TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
				if (meshInfo == null)
				{
				}
				if (meshInfo.Length <= num7)
				{
					int num9 = 0;
				}
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				Vector3 vector = vector2;
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				int num18 = 0;
				int num19 = 0;
				int num20 = 0;
				int num21 = 0;
				int num22 = 0;
				float z = vector3.z;
				int num23 = 0;
				Vector3 zero = Vector3.zero;
				int num24 = 0;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				int num25 = 0;
				int num26 = 0;
				int num27 = 0;
				((Matrix4x4*)(nint)matrix4x)->m13 = 0f;
				int num28 = 0;
				int num29 = 0;
				((Matrix4x4*)(nint)matrix4x)->m13 = 0f;
				int num30 = 0;
				int num31 = 0;
				int num32 = 0;
				int num33 = 0;
				int num34 = 0;
				int num35 = 0;
				int num36 = 0;
				int num37 = 0;
				Vector3 vector4 = vector5;
				int num38 = 0;
				int num39 = 0;
				int num40 = 0;
				int num41 = 0;
				int num42 = 0;
				int num43 = 0;
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= num43)
				{
					int num44 = 0;
				}
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= num43)
				{
					int num45 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)tMP_TextInfo4;
				if (meshInfo2.Length <= num43)
				{
					int num46 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)tMP_TextInfo4;
				if (meshInfo2.Length <= 6)
				{
					num47 = 0;
				}
				meshInfo2[6] = (TMP_MeshInfo)num47;
				if (meshInfo2.Length <= 6)
				{
					num48 = 0;
				}
				meshInfo2[4] = (TMP_MeshInfo)num48;
				if (meshInfo2 == null)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				TMP_MeshInfo[] meshInfo3 = tMP_TextInfo5.meshInfo;
				if (meshInfo3 == null)
				{
				}
				if (meshInfo3.Length <= num43)
				{
					int num49 = 0;
				}
				if (meshInfo3 == null)
				{
				}
				int length = meshInfo3.Length;
				length += -6;
				if (meshInfo3 != null)
				{
				}
				continue;
			}
			case -1:
				break;
			}
			break;
		}
		while (num == -1);
		int num50 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600461F")]
	[Address(RVA = "0xBC3EA1", Offset = "0xBC3EA1", VA = "0xBC3EA1", Slot = "22")]
	public void AKLLMAODLLG(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004620")]
	[Address(RVA = "0xBC3EA2", Offset = "0xBC3EA2", VA = "0xBC3EA2", Slot = "23")]
	public void JDAJFILGEGI(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004621")]
	[Address(RVA = "0xBC3EAB", Offset = "0xBC3EAB", VA = "0xBC3EAB")]
	private unsafe void LateUpdate()
	{
		//IL_0068: Expected I8, but got I4
		//IL_011a: Expected F4, but got I4
		//IL_0115: Expected native int or pointer, but got VT
		//IL_0128: Expected F4, but got I4
		//IL_0123: Expected native int or pointer, but got VT
		//IL_0185: Expected VT, but got I4
		//IL_019d: Expected VT, but got I4
		//IL_01b5: Expected VT, but got I4
		//IL_01cd: Expected VT, but got I4
		int num;
		int num3 = default;
		TMP_TextInfo tMP_TextInfo = default;
		TMP_TextInfo tMP_TextInfo2 = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		Vector2 vector2 = default;
		Matrix4x4 matrix4x = default;
		TMP_TextInfo tMP_TextInfo4 = default;
		TMP_TextInfo tMP_TextInfo5 = default;
		do
		{
			num = 0;
			int num2 = 0;
			Vector3 mousePosition = Input.mousePosition;
			switch (num3)
			{
			default:
			{
				if (num3 == 0)
				{
					break;
				}
				int num4 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					int num5 = 0;
					if (!Input.GetKey(KeyCode.None))
					{
						break;
					}
				}
				if (num2 == 0)
				{
				}
				if (tMP_TextInfo == null)
				{
				}
				TMP_CharacterInfo[] characterInfo = tMP_TextInfo.characterInfo;
				if (characterInfo == null)
				{
				}
				if (characterInfo.Length <= num3)
				{
					int num6 = 0;
				}
				long num7 = num3 * 316;
				if (tMP_TextInfo.wordCount == 0)
				{
				}
				if (tMP_TextInfo2 == null)
				{
				}
				TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
				if (characterInfo2 == null)
				{
				}
				if (characterInfo2.Length <= num3)
				{
					int num8 = 0;
				}
				if (tMP_TextInfo2.wordCount == 0)
				{
				}
				if (tMP_TextInfo3 == null)
				{
				}
				TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
				if (meshInfo == null)
				{
				}
				if (meshInfo.Length <= (nint)tMP_TextInfo3)
				{
					int num9 = 0;
				}
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				Vector3 vector = vector2;
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				int num18 = 0;
				int num19 = 0;
				int num20 = 0;
				int num21 = 0;
				Vector3 zero = Vector3.zero;
				int num22 = 0;
				Quaternion identity = Quaternion.identity;
				Vector3 one = Vector3.one;
				int num23 = 0;
				int num24 = 0;
				int num25 = 0;
				int num26 = 0;
				int num27 = 0;
				((Matrix4x4*)(nint)matrix4x)->m13 = 0f;
				int num28 = 0;
				int num29 = 0;
				((Matrix4x4*)(nint)matrix4x)->m13 = 0f;
				int num30 = 0;
				int num31 = 0;
				int num32 = 0;
				int num33 = 0;
				int num34 = 0;
				int num35 = 0;
				int num36 = 0;
				int num37 = 0;
				int num38 = 0;
				if (0 == 0)
				{
				}
				if (tMP_TextInfo4 == null)
				{
				}
				TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num39 = 0;
				}
				if (meshInfo2 == null)
				{
				}
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num40 = 0;
				}
				meshInfo2[0] = (TMP_MeshInfo)num38;
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num41 = 0;
				}
				meshInfo2[1] = (TMP_MeshInfo)num38;
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num42 = 0;
				}
				meshInfo2[2] = (TMP_MeshInfo)num38;
				if (meshInfo2.Length <= (nint)tMP_TextInfo4)
				{
					int num43 = 0;
				}
				meshInfo2[3] = (TMP_MeshInfo)num38;
				if (tMP_TextInfo4.wordCount == 0)
				{
				}
				if (tMP_TextInfo5 == null)
				{
				}
				TMP_MeshInfo[] meshInfo3 = tMP_TextInfo5.meshInfo;
				if (meshInfo3 == null)
				{
				}
				if (meshInfo3.Length <= (nint)tMP_TextInfo5)
				{
					int num44 = 0;
				}
				continue;
			}
			case -1:
				break;
			}
			break;
		}
		while (num == -1);
		int num45 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		int num46 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6004622")]
	[Address(RVA = "0xBC5E9B", Offset = "0xBC5E9B", VA = "0xBC5E9B", Slot = "24")]
	public void DLOHAGGMLHI(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6004623")]
	[Address(RVA = "0xBBE7D3", Offset = "0xBBE7D3", VA = "0xBBE7D3")]
	private unsafe void JFEHICJFOII(int AFEDEFGICOJ)
	{
		//IL_009b: Invalid comparison between I4 and VT
		//IL_00a9: Expected Obj, but got I4
		//IL_00a4: Expected native int or pointer, but got Obj
		//IL_00e1: Expected VT, but got Obj
		//IL_00f6: Expected VT, but got Obj
		//IL_0116: Expected VT, but got Obj
		//IL_0136: Expected VT, but got Obj
		//IL_0253: Expected Obj, but got I4
		//IL_024e: Expected native int or pointer, but got Obj
		//IL_0272: Expected Obj, but got I4
		//IL_026d: Expected native int or pointer, but got Obj
		//IL_029f: Expected Obj, but got I4
		//IL_029a: Expected native int or pointer, but got Obj
		//IL_0307: Expected Obj, but got VT
		//IL_0302: Expected native int or pointer, but got Obj
		//IL_0335: Invalid comparison between I4 and VT
		//IL_0355: Invalid comparison between I4 and VT
		//IL_0375: Invalid comparison between I4 and VT
		TMP_TextInfo tMP_TextInfo = default;
		if (tMP_TextInfo == null)
		{
		}
		if (tMP_TextInfo.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo2 = default;
		if (tMP_TextInfo2 == null)
		{
		}
		if (tMP_TextInfo2.characterInfo == null)
		{
		}
		int num = 0;
		if (tMP_TextInfo2.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo3 = default;
		if (tMP_TextInfo3 == null)
		{
		}
		TMP_CharacterInfo[] characterInfo = tMP_TextInfo3.characterInfo;
		if (characterInfo == null)
		{
		}
		int num2 = 0;
		if (characterInfo == null)
		{
		}
		int num3 = 0;
		if (tMP_TextInfo3.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo4 = default;
		if (tMP_TextInfo4 == null)
		{
		}
		TMP_MeshInfo[] meshInfo = tMP_TextInfo4.meshInfo;
		if (meshInfo == null)
		{
		}
		int num4 = 0;
		if (meshInfo == null)
		{
		}
		int num5 = 0;
		long num6 = default;
		if (meshInfo.Length <= num6)
		{
			int num7 = 0;
		}
		int num8 = 0;
		if (meshInfo.Length <= (nint)meshInfo)
		{
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		TMP_MeshInfo tMP_MeshInfo = default;
		int num13 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo))
		{
			num13 = 0;
		}
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, (Vector3[])num13);
		if (tMP_MeshInfo.uvs2 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo5 = default;
		if (tMP_TextInfo5 == null)
		{
		}
		TMP_MeshInfo[] meshInfo2 = tMP_TextInfo5.meshInfo;
		if (meshInfo2 == null)
		{
		}
		int num14 = 0;
		int num15 = 0;
		if (meshInfo2 == null)
		{
		}
		int num16 = 0;
		int num17 = 0;
		meshInfo2[0] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		int num18 = 0;
		int num19 = 0;
		meshInfo2[1] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num20 = 0;
		}
		int num21 = 0;
		meshInfo2[8] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num22 = 0;
		}
		int num23 = 0;
		meshInfo2[2] = (TMP_MeshInfo)tMP_TextInfo5;
		if (meshInfo2 == null)
		{
		}
		if (meshInfo2.Length <= (nint)tMP_TextInfo5)
		{
			int num24 = 0;
		}
		if (tMP_TextInfo5.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo6 = default;
		if (tMP_TextInfo6 == null)
		{
		}
		TMP_MeshInfo[] meshInfo3 = tMP_TextInfo6.meshInfo;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num25 = 0;
		}
		if (meshInfo3 == null)
		{
		}
		int num26 = 0;
		int num27 = 0;
		if (meshInfo3 == null)
		{
		}
		int num28 = 0;
		int num29 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num30 = 0;
		}
		int num31 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num32 = 0;
		}
		int num33 = 0;
		if (meshInfo3 == null)
		{
		}
		if (meshInfo3.Length <= (nint)tMP_TextInfo6)
		{
			int num34 = 0;
		}
		if (tMP_TextInfo6.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo7 = default;
		if (tMP_TextInfo7 == null)
		{
		}
		TMP_MeshInfo[] meshInfo4 = tMP_TextInfo7.meshInfo;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num35 = 0;
		}
		if (meshInfo4 == null)
		{
		}
		int num36 = 0;
		int num37 = 0;
		if (meshInfo4 == null)
		{
		}
		int num38 = 0;
		int num39 = 0;
		if (meshInfo4 == null)
		{
		}
		if (meshInfo4.Length <= (nint)tMP_TextInfo7)
		{
			int num40 = 0;
		}
		int num41 = 0;
		if (meshInfo4 == null)
		{
		}
		int num42 = 0;
		int num43 = 0;
		if (meshInfo == null)
		{
		}
		int num44 = meshInfo.Length;
		int num45 = 0;
		if (meshInfo.Length <= num44)
		{
			int num46 = 0;
		}
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, (Vector3[])num44);
		if (num44 == 0)
		{
		}
		int num47 = 0;
		if (meshInfo.Length <= num44)
		{
			int num48 = 0;
		}
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, (Vector3[])num44);
		if (num44 == 0)
		{
		}
		int num49 = 0;
		int num50 = num44 + 1;
		int num51 = default;
		if (meshInfo.Length <= num50)
		{
			num44 = num50;
			num51 = 0;
			num50 = num44;
		}
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo)->vertices, (Vector3[])num51);
		if (num44 == 0)
		{
		}
		int num52 = 0;
		if (meshInfo.Length <= num44)
		{
			int num53 = 0;
		}
		if (num50 == 0)
		{
		}
		int num54 = 0;
		if (num50 == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo8 = default;
		if (tMP_TextInfo8 == null)
		{
		}
		TMP_MeshInfo[] meshInfo5 = tMP_TextInfo8.meshInfo;
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo8)
		{
			int num55 = 0;
		}
		if (meshInfo5 == null)
		{
		}
		if (num44 == 0)
		{
		}
		if (meshInfo5.Length <= (nint)tMP_TextInfo8)
		{
			int num56 = 0;
		}
		int num57 = 0;
		TMP_MeshInfo tMP_MeshInfo2 = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)meshInfo5)->normals, (Vector3[])tMP_MeshInfo2);
		if (meshInfo5 == null)
		{
		}
		if (meshInfo5.Length <= (nint)meshInfo)
		{
			int num58 = 0;
		}
		int num59 = 0;
		TMP_MeshInfo tMP_MeshInfo3 = default;
		meshInfo5[0] = tMP_MeshInfo3;
		if (meshInfo5 == null)
		{
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo5.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo3))
		{
			int num60 = 0;
		}
		int num61 = 0;
		TMP_MeshInfo tMP_MeshInfo4 = default;
		meshInfo5[3] = tMP_MeshInfo4;
		if (meshInfo5 == null)
		{
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo5.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo4))
		{
			int num62 = 0;
		}
		int num63 = 0;
		TMP_MeshInfo tMP_MeshInfo5 = default;
		meshInfo5[1] = tMP_MeshInfo5;
		if (meshInfo5 == null)
		{
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)meshInfo5.Length) <= System.Runtime.CompilerServices.Unsafe.As<TMP_MeshInfo, UIntPtr>(ref tMP_MeshInfo5))
		{
			int num64 = 0;
		}
		if (tMP_MeshInfo5.uvs2 == null)
		{
		}
		TMP_TextInfo tMP_TextInfo9 = default;
		if (tMP_TextInfo9 == null)
		{
		}
		TMP_MeshInfo[] meshInfo6 = tMP_TextInfo9.meshInfo;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num65 = 0;
		}
		if (meshInfo6 == null)
		{
		}
		if (num44 == 0)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num66 = 0;
		}
		int num67 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num68 = 0;
		}
		int num69 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= num69)
		{
			int num70 = 0;
		}
		int num71 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num72 = 0;
		}
		int num73 = 0;
		if (meshInfo6 == null)
		{
		}
		if (meshInfo6.Length <= (nint)tMP_TextInfo9)
		{
			int num74 = 0;
		}
		if (tMP_TextInfo9.wordCount == 0)
		{
		}
		TMP_TextInfo tMP_TextInfo10 = default;
		if (tMP_TextInfo10 == null)
		{
		}
		TMP_MeshInfo[] meshInfo7 = tMP_TextInfo10.meshInfo;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num75 = 0;
		}
		if (meshInfo7 == null)
		{
		}
		if (num44 == 0)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num76 = 0;
		}
		int num77 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num78 = 0;
		}
		int num79 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num80 = 0;
		}
		int num81 = 0;
		if (meshInfo7 == null)
		{
		}
		if (meshInfo7.Length <= (nint)tMP_TextInfo10)
		{
			int num82 = 0;
		}
		int num83 = 0;
		if (tMP_TextInfo10.wordCount != 0)
		{
		}
	}

	[Token(Token = "0x6004624")]
	[Address(RVA = "0xBC5EA4", Offset = "0xBC5EA4", VA = "0xBC5EA4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6004625")]
	[Address(RVA = "0xBC5F67", Offset = "0xBC5F67", VA = "0xBC5F67")]
	private void ODLADENLHNL()
	{
	}
}
