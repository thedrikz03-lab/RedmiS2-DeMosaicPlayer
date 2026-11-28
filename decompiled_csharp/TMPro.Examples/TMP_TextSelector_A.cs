using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro.Examples;

[Token(Token = "0x20001B1")]
public class TMP_TextSelector_A : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000F1F")]
	private TextMeshPro CJBJEHKJIPC;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F20")]
	private Camera PFFKOPHKPAF;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F21")]
	private bool POPEIHILDIB;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F22")]
	private int JDFFGFKEHCL;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000F23")]
	private int PCJBGONDIAO;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F24")]
	private int KBNFAIDHNNM;

	[Token(Token = "0x60045AD")]
	[Address(RVA = "0xBA01F6", Offset = "0xBA01F6", VA = "0xBA01F6", Slot = "6")]
	public void DDFJKFLPILP(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045AE")]
	[Address(RVA = "0xBA026F", Offset = "0xBA026F", VA = "0xBA026F")]
	private void NEGBMGNBAGE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045AF")]
	[Address(RVA = "0xBA031F", Offset = "0xBA031F", VA = "0xBA031F")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045B0")]
	[Address(RVA = "0xBA03CF", Offset = "0xBA03CF", VA = "0xBA03CF", Slot = "7")]
	public void BGBLNMIAHPE(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045B1")]
	[Address(RVA = "0xBA0448", Offset = "0xBA0448", VA = "0xBA0448", Slot = "8")]
	public void GGHBFGNIAPH(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045B2")]
	[Address(RVA = "0xBA04C1", Offset = "0xBA04C1", VA = "0xBA04C1")]
	private void CAJPLCJDFGE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045B3")]
	[Address(RVA = "0xBA0571", Offset = "0xBA0571", VA = "0xBA0571", Slot = "9")]
	public void NLFNKHKCJCA(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045B4")]
	[Address(RVA = "0xBA05EA", Offset = "0xBA05EA", VA = "0xBA05EA")]
	private void ODPKHCDNDML()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045B5")]
	[Address(RVA = "0xBA069A", Offset = "0xBA069A", VA = "0xBA069A")]
	private void LateUpdate()
	{
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected I8, but got Unknown
		//IL_0118: Invalid comparison between VT and I4
		//IL_02a6: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_011a;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			uint num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num16 = default;
			int num15 = num16 + 1;
			int num17 = 0;
			int num18 = 0;
			int num19 = 0;
			if (meshInfo == null)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num20 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_011a;
		IL_013a:
		int num21 = default;
		int num22 = default;
		int num23;
		if (num21 != -1 && num21 != num22)
		{
			if (num23 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num21)
			{
				int num24 = 0;
			}
			int num25 = 0;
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
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num37 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num38 = 0;
			int num39 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num40 = 0;
			}
		}
		int num41 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num42 = default;
		if (num42 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num42)
			{
				int num43 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num44 = 0;
			}
			long num45 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num46 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length == 0)
			{
				int num47 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[7];
			int num48 = 0;
			num46 += 68;
			num46 += 316;
			if (num48 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num49 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num50 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num51 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num52 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num53 = 0;
		}
		return;
		IL_0137:
		num22 = 0;
		goto IL_013a;
		IL_011a:
		num23 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num54 = default;
		if (num21 == -1)
		{
			if (num21 != -1)
			{
				goto IL_0137;
			}
			num54 = 0;
		}
		if (num21 != num54)
		{
			goto IL_0137;
		}
		goto IL_013a;
	}

	[Token(Token = "0x60045B6")]
	[Address(RVA = "0xBA17A4", Offset = "0xBA17A4", VA = "0xBA17A4")]
	private void OPHGLPBOEPF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045B7")]
	[Address(RVA = "0xBA1854", Offset = "0xBA1854", VA = "0xBA1854", Slot = "10")]
	public void FOIOMCCNNEE(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045B8")]
	[Address(RVA = "0xBA18CD", Offset = "0xBA18CD", VA = "0xBA18CD")]
	private void CFDCEINILPG()
	{
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected I8, but got Unknown
		//IL_0120: Invalid comparison between VT and I4
		//IL_0299: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0122;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			int num12 = num11;
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num13 = 0;
			}
			if (num12 == 0)
			{
			}
			int num14 = 0;
			int num15 = num11 + 1;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num19 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0122;
		IL_0142:
		int num20 = default;
		int num21 = default;
		int num22;
		if (num20 != -1 && num20 != num21)
		{
			if (num22 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num20)
			{
				int num23 = 0;
			}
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
			int num34 = 0;
			int num35 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num36 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num37 = 0;
			int num38 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num39 = 0;
			}
		}
		int num40 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num41 = default;
		if (num41 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num41)
			{
				int num42 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num43 = 0;
			}
			long num44 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num45 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length == 0)
			{
				int num46 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[7];
			if (0 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num47 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num48 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num49 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num50 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num51 = 0;
		}
		return;
		IL_013f:
		num21 = 0;
		goto IL_0142;
		IL_0122:
		num22 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num52 = default;
		if (num20 == -1)
		{
			if (num20 != -1)
			{
				goto IL_013f;
			}
			num52 = 0;
		}
		if (num20 != num52)
		{
			goto IL_013f;
		}
		goto IL_0142;
	}

	[Token(Token = "0x60045B9")]
	[Address(RVA = "0xBA29BA", Offset = "0xBA29BA", VA = "0xBA29BA", Slot = "11")]
	public void LKEJCHBNHLL(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045BA")]
	[Address(RVA = "0xBA2A33", Offset = "0xBA2A33", VA = "0xBA2A33")]
	private void CBMPNDDAOAG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045BB")]
	[Address(RVA = "0xBA2AE3", Offset = "0xBA2AE3", VA = "0xBA2AE3")]
	private void EMHINBHKCHL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045BC")]
	[Address(RVA = "0xBA2B93", Offset = "0xBA2B93", VA = "0xBA2B93")]
	private unsafe void DDACGMJKHHO()
	{
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected I8, but got Unknown
		//IL_011f: Invalid comparison between VT and I4
		//IL_0298: Expected Obj, but got I4
		//IL_0293: Expected native int or pointer, but got VT
		//IL_02c8: Expected I8, but got I4
		//IL_02cb: Invalid comparison between VT and I4
		//IL_02e4: Expected Obj, but got I4
		//IL_02df: Expected native int or pointer, but got VT
		//IL_02fb: Expected Obj, but got I4
		//IL_02f6: Expected native int or pointer, but got VT
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0121;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = 0;
			num11++;
			int num12 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num13 = 0;
			}
			int num14 = default;
			if (num14 == 0)
			{
			}
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num19 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0121;
		IL_0141:
		int num20 = default;
		int num21 = default;
		int num22;
		if (num20 != -1 && num20 != num21)
		{
			if (num22 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num20)
			{
				int num23 = 0;
			}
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
			int num34 = 0;
			int num35 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num36 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num37 = 0;
			int num38 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num39 = 0;
			}
		}
		int num40 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num41 = default;
		if (num41 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num41)
			{
				int num42 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			Transform transform = default;
			if (characterInfo3.Length <= (nint)transform)
			{
				int num43 = 0;
			}
			long num44 = transform * 316;
			if ((object)transform == null)
			{
			}
			int num45 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num46 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num47 = 0;
			int num48 = 0;
			num48++;
			int num49 = 0;
			num49++;
			int num50 = 0;
			num50++;
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->colors32, (Color32[])num40);
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= num40)
			{
				int num51 = 0;
			}
			long num52 = num40 * 316;
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num53 = 0;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num40);
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num54 = 0;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num40);
			if ((long)tMP_MeshInfo.normals <= num52)
			{
				int num55 = 0;
			}
			while ((long)tMP_MeshInfo.normals > num52)
			{
			}
			int num56 = 0;
		}
		return;
		IL_013e:
		num21 = 0;
		goto IL_0141;
		IL_0121:
		num22 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num57 = default;
		if (num20 == -1)
		{
			if (num20 != -1)
			{
				goto IL_013e;
			}
			num57 = 0;
		}
		if (num20 != num57)
		{
			goto IL_013e;
		}
		goto IL_0141;
	}

	[Token(Token = "0x60045BD")]
	[Address(RVA = "0xBA3C53", Offset = "0xBA3C53", VA = "0xBA3C53", Slot = "12")]
	public void HCIAJDOPIDC(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045BE")]
	[Address(RVA = "0xBA3CCC", Offset = "0xBA3CCC", VA = "0xBA3CCC", Slot = "13")]
	public void FAHOHAINGKG(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045BF")]
	[Address(RVA = "0xBA3D45", Offset = "0xBA3D45", VA = "0xBA3D45", Slot = "14")]
	public void OAMPHLPGODG(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045C0")]
	[Address(RVA = "0xBA3DBE", Offset = "0xBA3DBE", VA = "0xBA3DBE", Slot = "15")]
	public void LNLBAAFDLCG(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045C1")]
	[Address(RVA = "0xBA3E37", Offset = "0xBA3E37", VA = "0xBA3E37", Slot = "16")]
	public void JPCLLJMDPEJ(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045C2")]
	[Address(RVA = "0xBA3EB0", Offset = "0xBA3EB0", VA = "0xBA3EB0")]
	private void EDGLMDBHAME()
	{
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected I8, but got Unknown
		//IL_011f: Invalid comparison between VT and I4
		//IL_02ba: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0121;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = 0;
			num11++;
			int num12 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num13 = 0;
			}
			if (num11 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0121;
		IL_0141:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num46 = 0;
			num44 += 384;
			int num47 = 0;
			num47++;
			num44 += 316;
			if (num46 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num48 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num49 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num50 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num51 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num52 = 0;
		}
		return;
		IL_013e:
		num20 = 0;
		goto IL_0141;
		IL_0121:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num53 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_013e;
			}
			num53 = 0;
		}
		if (num19 != num53)
		{
			goto IL_013e;
		}
		goto IL_0141;
	}

	[Token(Token = "0x60045C3")]
	[Address(RVA = "0xBA4FB9", Offset = "0xBA4FB9", VA = "0xBA4FB9", Slot = "17")]
	public void HHIHPMBKDOA(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045C4")]
	[Address(RVA = "0xBA5032", Offset = "0xBA5032", VA = "0xBA5032")]
	private void CBLMJCFDCAN()
	{
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected I8, but got Unknown
		//IL_0128: Invalid comparison between VT and I4
		//IL_02c9: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_012a;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = 0;
			num11++;
			int num12 = UnityEngine.Random.Range(0, 0);
			int num13 = 0;
			num13++;
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num14 = 0;
			}
			int num15 = default;
			if (num15 == 0)
			{
			}
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			int num19 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num20 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_012a;
		IL_014a:
		int num21 = default;
		int num22 = default;
		int num23;
		if (num21 != -1 && num21 != num22)
		{
			if (num23 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num21)
			{
				int num24 = 0;
			}
			int num25 = 0;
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
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num37 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num38 = 0;
			int num39 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num40 = 0;
			}
		}
		int num41 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num42 = default;
		if (num42 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num42)
			{
				int num43 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num44 = 0;
			}
			long num45 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num46 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num47 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num48 = 0;
			int num49 = 0;
			num49++;
			int num50 = 0;
			num50++;
			num46 += 68;
			num46 += 316;
			if (num48 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num51 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num52 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num53 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num54 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num55 = 0;
		}
		return;
		IL_0147:
		num22 = 0;
		goto IL_014a;
		IL_012a:
		num23 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num56 = default;
		if (num21 == -1)
		{
			if (num21 != -1)
			{
				goto IL_0147;
			}
			num56 = 0;
		}
		if (num21 != num56)
		{
			goto IL_0147;
		}
		goto IL_014a;
	}

	[Token(Token = "0x60045C5")]
	[Address(RVA = "0xBA613A", Offset = "0xBA613A", VA = "0xBA613A")]
	private void FPIPAOJKBFE()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			Transform transform = default;
			if (characterInfo3.Length <= (nint)transform)
			{
				int num42 = 0;
			}
			long num43 = transform * 316;
			if ((object)transform == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num46 = 0;
			int num47 = 0;
			num47++;
			int num48 = 0;
			num48++;
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			if (tMP_TextInfo9.characterInfo == null)
			{
			}
			int num49 = 0;
			int num50 = 0;
			int num51 = 0;
			int num52 = 0;
			int num53 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num54 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num54 = 0;
		}
		if (num19 != num54)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045C6")]
	[Address(RVA = "0xBA7210", Offset = "0xBA7210", VA = "0xBA7210", Slot = "18")]
	public void OFGMNGBOMEN(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045C7")]
	[Address(RVA = "0xBA7289", Offset = "0xBA7289", VA = "0xBA7289", Slot = "19")]
	public void DCAHAKBJAEO(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045C8")]
	[Address(RVA = "0xBA7302", Offset = "0xBA7302", VA = "0xBA7302")]
	private unsafe void AMBMGPNEBAC()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		//IL_027d: Expected Obj, but got I4
		//IL_0278: Expected native int or pointer, but got VT
		//IL_02ad: Expected I8, but got I4
		//IL_02b0: Invalid comparison between VT and I4
		//IL_02c9: Expected Obj, but got I4
		//IL_02c4: Expected native int or pointer, but got VT
		//IL_02e0: Expected Obj, but got I4
		//IL_02db: Expected native int or pointer, but got VT
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			Transform transform = default;
			if (characterInfo3.Length <= (nint)transform)
			{
				int num42 = 0;
			}
			long num43 = transform * 316;
			if ((object)transform == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num46 = 0;
			int num47 = 0;
			num47++;
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num39);
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= num39)
			{
				int num48 = 0;
			}
			long num49 = num39 * 316;
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num50 = 0;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num39);
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num51 = 0;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num39);
			if ((long)tMP_MeshInfo.normals <= num49)
			{
				int num52 = 0;
			}
			Vector3[] normals3;
			do
			{
				normals3 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) > System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4));
			int num53 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num54 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num54 = 0;
		}
		if (num19 != num54)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045C9")]
	[Address(RVA = "0xBA83B5", Offset = "0xBA83B5", VA = "0xBA83B5", Slot = "20")]
	public void LJEJIALLDKB(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045CA")]
	[Address(RVA = "0xBA842E", Offset = "0xBA842E", VA = "0xBA842E")]
	private void NACFJAPIOKN()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		//IL_02a5: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num46 = 0;
			num44 += 68;
			num44 += 316;
			if (num46 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num47 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num48 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num49 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num50 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num51 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num52 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num52 = 0;
		}
		if (num19 != num52)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045CB")]
	[Address(RVA = "0xBA953E", Offset = "0xBA953E", VA = "0xBA953E")]
	private void IHDNABCBHKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045CC")]
	[Address(RVA = "0xBA95EE", Offset = "0xBA95EE", VA = "0xBA95EE", Slot = "21")]
	public void POIABFLLJEB(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045CD")]
	[Address(RVA = "0xBA9667", Offset = "0xBA9667", VA = "0xBA9667", Slot = "22")]
	public void FJNKPLNHLHD(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045CE")]
	[Address(RVA = "0xBA96E0", Offset = "0xBA96E0", VA = "0xBA96E0", Slot = "4")]
	public void OnPointerEnter(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045CF")]
	[Address(RVA = "0xBA9759", Offset = "0xBA9759", VA = "0xBA9759")]
	private void MIEAAEPMNMD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045D0")]
	[Address(RVA = "0xBA9809", Offset = "0xBA9809", VA = "0xBA9809", Slot = "23")]
	public void JDAJFILGEGI(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045D1")]
	[Address(RVA = "0xBA9882", Offset = "0xBA9882", VA = "0xBA9882")]
	private void INDGCCHNAJL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045D2")]
	[Address(RVA = "0xBA9932", Offset = "0xBA9932", VA = "0xBA9932")]
	private void KELDHBDJOCP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045D3")]
	[Address(RVA = "0xBA99E2", Offset = "0xBA99E2", VA = "0xBA99E2", Slot = "24")]
	public void KINMKPJOBDC(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045D4")]
	[Address(RVA = "0xBA9A5B", Offset = "0xBA9A5B", VA = "0xBA9A5B", Slot = "5")]
	public void OnPointerExit(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045D5")]
	[Address(RVA = "0xBA9AD4", Offset = "0xBA9AD4", VA = "0xBA9AD4")]
	private void ADMGDECADPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045D6")]
	[Address(RVA = "0xBA9B84", Offset = "0xBA9B84", VA = "0xBA9B84", Slot = "25")]
	public void KGIKNJIKMPL(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045D7")]
	[Address(RVA = "0xBA9BFD", Offset = "0xBA9BFD", VA = "0xBA9BFD", Slot = "26")]
	public void DINMOLKHKMG(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045D8")]
	[Address(RVA = "0xBA9C76", Offset = "0xBA9C76", VA = "0xBA9C76")]
	private void NEGCAIEKFPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045D9")]
	[Address(RVA = "0xBA9D26", Offset = "0xBA9D26", VA = "0xBA9D26", Slot = "27")]
	public void HCNIEPPEJGP(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045DA")]
	[Address(RVA = "0xBA9D9F", Offset = "0xBA9D9F", VA = "0xBA9D9F", Slot = "28")]
	public void KOBOHFCGNBN(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045DB")]
	[Address(RVA = "0xBA9E18", Offset = "0xBA9E18", VA = "0xBA9E18", Slot = "29")]
	public void AFPGMLPHOEN(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045DC")]
	[Address(RVA = "0xBA9E91", Offset = "0xBA9E91", VA = "0xBA9E91")]
	private void LIFEHDHDFCH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045DD")]
	[Address(RVA = "0xBA9F41", Offset = "0xBA9F41", VA = "0xBA9F41")]
	private void CPLJKLHEAMM()
	{
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected I8, but got Unknown
		//IL_011f: Invalid comparison between VT and I4
		//IL_02c0: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0121;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = 0;
			num11++;
			int num12 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num13 = 0;
			}
			if (num11 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0121;
		IL_0141:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num46 = 0;
			int num47 = 0;
			num47++;
			int num48 = 0;
			num48++;
			num44 += 68;
			num44 += 316;
			if (num46 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num49 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num50 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num51 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num52 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num53 = 0;
		}
		return;
		IL_013e:
		num20 = 0;
		goto IL_0141;
		IL_0121:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num54 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_013e;
			}
			num54 = 0;
		}
		if (num19 != num54)
		{
			goto IL_013e;
		}
		goto IL_0141;
	}

	[Token(Token = "0x60045DE")]
	[Address(RVA = "0xBAB055", Offset = "0xBAB055", VA = "0xBAB055", Slot = "30")]
	public void HAIONGDAPLK(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045DF")]
	[Address(RVA = "0xBAB0CE", Offset = "0xBAB0CE", VA = "0xBAB0CE", Slot = "31")]
	public void MGLAGJDNMLP(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045E0")]
	[Address(RVA = "0xBAB147", Offset = "0xBAB147", VA = "0xBAB147", Slot = "32")]
	public void GPIFJHAJDEB(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045E1")]
	[Address(RVA = "0xBAB1C0", Offset = "0xBAB1C0", VA = "0xBAB1C0", Slot = "33")]
	public void DIGLDFGLKOJ(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045E2")]
	[Address(RVA = "0xBAB239", Offset = "0xBAB239", VA = "0xBAB239")]
	private void JLJCGMHOJPN()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		//IL_02b9: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length == 0)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[7];
			int num46 = 0;
			int num47 = 0;
			num47++;
			int num48 = 0;
			num48++;
			num44 += 384;
			num44 += 316;
			if (num46 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num49 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num50 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num51 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num52 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num53 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num54 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num54 = 0;
		}
		if (num19 != num54)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045E3")]
	[Address(RVA = "0xBAC345", Offset = "0xBAC345", VA = "0xBAC345", Slot = "34")]
	public void CGCDFIGNIMM(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045E4")]
	[Address(RVA = "0xBAC3BE", Offset = "0xBAC3BE", VA = "0xBAC3BE")]
	private void HPHBOBFHPEE()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		//IL_02b1: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			int num46 = 0;
			num44 += 384;
			int num47 = 0;
			num47++;
			num44 += 316;
			if (num46 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num48 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num49 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num50 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num51 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num52 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num53 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num53 = 0;
		}
		if (num19 != num53)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045E5")]
	[Address(RVA = "0xBAD4C7", Offset = "0xBAD4C7", VA = "0xBAD4C7")]
	public TMP_TextSelector_A()
	{
	}

	[Token(Token = "0x60045E6")]
	[Address(RVA = "0xBAD4FA", Offset = "0xBAD4FA", VA = "0xBAD4FA", Slot = "35")]
	public void KKBAFLMPBDD(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045E7")]
	[Address(RVA = "0xBAD573", Offset = "0xBAD573", VA = "0xBAD573")]
	private unsafe void HAOKMLOIBKA()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		//IL_0285: Expected Obj, but got I4
		//IL_0280: Expected native int or pointer, but got VT
		//IL_02b5: Expected I8, but got I4
		//IL_02b8: Invalid comparison between VT and I4
		//IL_02d1: Expected Obj, but got I4
		//IL_02cc: Expected native int or pointer, but got VT
		//IL_02e8: Expected Obj, but got I4
		//IL_02e3: Expected native int or pointer, but got VT
		//IL_02ff: Expected Obj, but got I4
		//IL_02fa: Expected native int or pointer, but got VT
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			Transform transform = default;
			if (characterInfo3.Length <= (nint)transform)
			{
				int num42 = 0;
			}
			long num43 = transform * 316;
			if ((object)transform == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length == 0)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[7];
			int num46 = 0;
			int num47 = 0;
			num47++;
			int num48 = 0;
			num48++;
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num39);
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= num39)
			{
				int num49 = 0;
			}
			long num50 = num39 * 316;
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num51 = 0;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num39);
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num52 = 0;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->tangents, (Vector4[])num39);
			if ((long)tMP_MeshInfo.normals <= num50)
			{
				int num53 = 0;
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((TMP_MeshInfo*)(nint)tMP_MeshInfo)->uvs0, (Vector2[])num39);
			Vector3[] normals3;
			do
			{
				normals3 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) > System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4));
			int num54 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num55 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num55 = 0;
		}
		if (num19 != num55)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045E8")]
	[Address(RVA = "0xBAE62A", Offset = "0xBAE62A", VA = "0xBAE62A")]
	private void CMDLDJMJAMC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045E9")]
	[Address(RVA = "0xBAE6DA", Offset = "0xBAE6DA", VA = "0xBAE6DA", Slot = "36")]
	public void OACELNJCFPE(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045EA")]
	[Address(RVA = "0xBAE753", Offset = "0xBAE753", VA = "0xBAE753", Slot = "37")]
	public void MOMGBFDFBKE(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045EB")]
	[Address(RVA = "0xBAE7CC", Offset = "0xBAE7CC", VA = "0xBAE7CC")]
	private void BICEMLNHFKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60045EC")]
	[Address(RVA = "0xBAE87C", Offset = "0xBAE87C", VA = "0xBAE87C", Slot = "38")]
	public void BNAMKNNIDKG(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045ED")]
	[Address(RVA = "0xBAE8F5", Offset = "0xBAE8F5", VA = "0xBAE8F5", Slot = "39")]
	public void JCGMEEDBBBP(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045EE")]
	[Address(RVA = "0xBAE96E", Offset = "0xBAE96E", VA = "0xBAE96E", Slot = "40")]
	public void BMCKGKPBMHA(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045EF")]
	[Address(RVA = "0xBAE9E7", Offset = "0xBAE9E7", VA = "0xBAE9E7", Slot = "41")]
	public void PCFADOAFKOA(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045F0")]
	[Address(RVA = "0xBAEA60", Offset = "0xBAEA60", VA = "0xBAEA60", Slot = "42")]
	public void DJMPBKNGGKK(PointerEventData NAKODJHDHML)
	{
		int num = 0;
	}

	[Token(Token = "0x60045F1")]
	[Address(RVA = "0xBAEAD9", Offset = "0xBAEAD9", VA = "0xBAEAD9")]
	private void AAKJICFPOPD()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		//IL_02b0: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length == 0)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[7];
			int num46 = 0;
			num44 += 384;
			int num47 = 0;
			num47++;
			num44 += 316;
			if (num46 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num48 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num49 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num50 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num51 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num52 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num53 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num53 = 0;
		}
		if (num19 != num53)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045F2")]
	[Address(RVA = "0xBAFBE4", Offset = "0xBAFBE4", VA = "0xBAFBE4")]
	private void GAKPEEIJOMC()
	{
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I8, but got Unknown
		//IL_0116: Invalid comparison between VT and I4
		//IL_0290: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0118;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num12 = 0;
			}
			int num13 = default;
			if (num13 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0118;
		IL_0138:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[16];
			if (0 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num46 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num47 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num48 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num49 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num50 = 0;
		}
		return;
		IL_0135:
		num20 = 0;
		goto IL_0138;
		IL_0118:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num51 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_0135;
			}
			num51 = 0;
		}
		if (num19 != num51)
		{
			goto IL_0135;
		}
		goto IL_0138;
	}

	[Token(Token = "0x60045F3")]
	[Address(RVA = "0xBB0CA0", Offset = "0xBB0CA0", VA = "0xBB0CA0")]
	private void BMKBKMIFGCP()
	{
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected I8, but got Unknown
		//IL_011f: Invalid comparison between VT and I4
		//IL_0299: Expected I8, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0121;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = UnityEngine.Random.Range(0, 0);
			int num12 = 0;
			num12++;
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num13 = 0;
			}
			int num14 = default;
			if (num14 == 0)
			{
			}
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num19 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0121;
		IL_0141:
		int num20 = default;
		int num21 = default;
		int num22;
		if (num20 != -1 && num20 != num21)
		{
			if (num22 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num20)
			{
				int num23 = 0;
			}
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
			int num34 = 0;
			int num35 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num36 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num37 = 0;
			int num38 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num39 = 0;
			}
		}
		int num40 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num41 = default;
		if (num41 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num41)
			{
				int num42 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			Transform transform = default;
			if (characterInfo3.Length <= (nint)transform)
			{
				int num43 = 0;
			}
			long num44 = transform * 316;
			if ((object)transform == null)
			{
			}
			int num45 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length <= 1)
			{
				int num46 = 0;
			}
			int num47 = 0;
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= num40)
			{
				int num48 = 0;
			}
			long num49 = num40 * 316;
			if (num40 == 0)
			{
			}
			int num50 = 0;
			int num51 = 0;
			int num52 = 0;
			int num53 = 0;
		}
		return;
		IL_013e:
		num21 = 0;
		goto IL_0141;
		IL_0121:
		num22 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num54 = default;
		if (num20 == -1)
		{
			if (num20 != -1)
			{
				goto IL_013e;
			}
			num54 = 0;
		}
		if (num20 != num54)
		{
			goto IL_013e;
		}
		goto IL_0141;
	}

	[Token(Token = "0x60045F4")]
	[Address(RVA = "0xBB1D98", Offset = "0xBB1D98", VA = "0xBB1D98")]
	private void MEFMHABMBHD()
	{
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected I8, but got Unknown
		//IL_011f: Invalid comparison between VT and I4
		//IL_02c2: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Camera main = Camera.main;
		bool flag = default;
		if (flag)
		{
		}
		int num4 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Camera main2 = Camera.main;
		int num5 = default;
		if (num5 != -1)
		{
			int num6 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				int num7 = 0;
				if (!Input.GetKey(KeyCode.None))
				{
					goto IL_0121;
				}
			}
			if ((object)this == null)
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
				int num8 = 0;
			}
			if (tMP_TextInfo.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo2 = default;
			if (tMP_TextInfo2 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo2 = tMP_TextInfo2.characterInfo;
			if (characterInfo2 == null)
			{
			}
			if (characterInfo2.Length <= num5)
			{
				int num9 = 0;
			}
			int num10 = 0;
			int num11 = 0;
			num11++;
			int num12 = UnityEngine.Random.Range(0, 0);
			if (num10 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo3 = default;
			if (tMP_TextInfo3 == null)
			{
			}
			TMP_MeshInfo[] meshInfo = tMP_TextInfo3.meshInfo;
			if (meshInfo == null)
			{
			}
			if (meshInfo.Length <= (nint)tMP_TextInfo3)
			{
				int num13 = 0;
			}
			if (num11 == 0)
			{
			}
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (tMP_TextInfo3.characterCount == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo4 = default;
			if (tMP_TextInfo4 == null)
			{
			}
			TMP_MeshInfo[] meshInfo2 = tMP_TextInfo4.meshInfo;
			if (meshInfo2 == null)
			{
			}
			if (meshInfo2.Length <= (nint)tMP_TextInfo4)
			{
				int num18 = 0;
			}
			if (meshInfo2[(object)tMP_TextInfo4] != (TMP_MeshInfo)(object)0)
			{
			}
		}
		goto IL_0121;
		IL_0141:
		int num19 = default;
		int num20 = default;
		int num21;
		if (num19 != -1 && num19 != num20)
		{
			if (num21 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo5 = default;
			if (tMP_TextInfo5 == null)
			{
			}
			TMP_LinkInfo[] linkInfo = tMP_TextInfo5.linkInfo;
			if (linkInfo == null)
			{
			}
			if (linkInfo.Length <= num19)
			{
				int num22 = 0;
			}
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
			int num34 = 0;
			Vector3 zero = Vector3.zero;
			string text = default;
			if (text == null)
			{
			}
			int num35 = 0;
			Vector3 mousePosition3 = Input.mousePosition;
			int num36 = 0;
			int num37 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num38 = 0;
			}
		}
		int num39 = 0;
		Vector3 mousePosition4 = Input.mousePosition;
		Camera main3 = Camera.main;
		int num40 = default;
		if (num40 != -1)
		{
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo6 = default;
			if (tMP_TextInfo6 == null)
			{
			}
			TMP_WordInfo[] wordInfo = tMP_TextInfo6.wordInfo;
			if (wordInfo == null)
			{
			}
			if (wordInfo.Length <= num40)
			{
				int num41 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo7 = default;
			if (tMP_TextInfo7 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo3 = tMP_TextInfo7.characterInfo;
			if (characterInfo3 == null)
			{
			}
			if (characterInfo3.Length <= (nint)tMP_TextInfo7)
			{
				int num42 = 0;
			}
			long num43 = tMP_TextInfo7 * 316;
			if (tMP_TextInfo7 == null)
			{
			}
			int num44 = 0;
			if ((object)Camera.main == null)
			{
			}
			if ((object)this == null)
			{
			}
			TMP_TextInfo tMP_TextInfo8 = default;
			if (tMP_TextInfo8 == null)
			{
			}
			TMP_MeshInfo[] meshInfo3 = tMP_TextInfo8.meshInfo;
			if (meshInfo3 == null)
			{
			}
			if (meshInfo3.Length == 0)
			{
				int num45 = 0;
			}
			TMP_MeshInfo tMP_MeshInfo = meshInfo3[7];
			int num46 = 0;
			int num47 = 0;
			num47++;
			int num48 = 0;
			num48++;
			num44 += 384;
			num44 += 316;
			if (num46 == 0)
			{
			}
			TMP_TextInfo tMP_TextInfo9 = default;
			if (tMP_TextInfo9 == null)
			{
			}
			TMP_CharacterInfo[] characterInfo4 = tMP_TextInfo9.characterInfo;
			if (characterInfo4 == null)
			{
			}
			if (characterInfo4.Length <= (nint)tMP_TextInfo9)
			{
				int num49 = 0;
			}
			if (tMP_MeshInfo == (TMP_MeshInfo)(object)0)
			{
			}
			Vector3[] normals = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num50 = 0;
			}
			Vector3[] normals2 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals2) <= System.Runtime.CompilerServices.Unsafe.As<TMP_CharacterInfo[], UIntPtr>(ref characterInfo4))
			{
				int num51 = 0;
			}
			Vector3[] normals3 = tMP_MeshInfo.normals;
			if (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals3) <= System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9))
			{
				int num52 = 0;
			}
			Vector3[] normals4;
			do
			{
				normals4 = tMP_MeshInfo.normals;
			}
			while (System.Runtime.CompilerServices.Unsafe.As<Vector3[], UIntPtr>(ref normals4) > System.Runtime.CompilerServices.Unsafe.As<TMP_TextInfo, UIntPtr>(ref tMP_TextInfo9));
			int num53 = 0;
		}
		return;
		IL_013e:
		num20 = 0;
		goto IL_0141;
		IL_0121:
		num21 = 0;
		Vector3 mousePosition5 = Input.mousePosition;
		int num54 = default;
		if (num19 == -1)
		{
			if (num19 != -1)
			{
				goto IL_013e;
			}
			num54 = 0;
		}
		if (num19 != num54)
		{
			goto IL_013e;
		}
		goto IL_0141;
	}
}
