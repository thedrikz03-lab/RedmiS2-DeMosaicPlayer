using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000C2")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MaterialDropdown : UIBehaviour, ACJLHJGDKKI
{
	[Token(Token = "0x20000C3")]
	public enum OCNPIMKOMNA
	{
		[Token(Token = "0x400049F")]
		BelowBase,
		[Token(Token = "0x40004A0")]
		Top,
		[Token(Token = "0x40004A1")]
		FirstItem,
		[Token(Token = "0x40004A2")]
		Center,
		[Token(Token = "0x40004A3")]
		LastItem,
		[Token(Token = "0x40004A4")]
		Bottom,
		[Token(Token = "0x40004A5")]
		AboveBase
	}

	[Token(Token = "0x20000C4")]
	public enum KBPKAJNCAHI
	{
		[Token(Token = "0x40004A7")]
		Left,
		[Token(Token = "0x40004A8")]
		Center,
		[Token(Token = "0x40004A9")]
		Right
	}

	[Token(Token = "0x20000C5")]
	public enum LPELPJPBOPK
	{
		[Token(Token = "0x40004AB")]
		ExpandFromNothing,
		[Token(Token = "0x40004AC")]
		ExpandFromBaseTransformWidth,
		[Token(Token = "0x40004AD")]
		ExpandFromBaseTransformHeight,
		[Token(Token = "0x40004AE")]
		ExpandFromBaseTransformSize
	}

	[Serializable]
	[Token(Token = "0x20000C6")]
	public class DropdownListItem
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004AF")]
		public RectTransform m_RectTransform;

		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004B0")]
		public CanvasGroup m_CanvasGroup;

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004B1")]
		public Text m_Text;

		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004B2")]
		public Graphic m_Image;

		[Token(Token = "0x170001A2")]
		public RectTransform rectTransform
		{
			[Token(Token = "0x60018BC")]
			[Address(RVA = "0xAF2753", Offset = "0xAF2753", VA = "0xAF2753")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60018B5")]
			[Address(RVA = "0xAF2707", Offset = "0xAF2707", VA = "0xAF2707")]
			set
			{
			}
		}

		[Token(Token = "0x170001A3")]
		public CanvasGroup canvasGroup
		{
			[Token(Token = "0x60018A7")]
			[Address(RVA = "0xAF266F", Offset = "0xAF266F", VA = "0xAF266F")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60018BF")]
			[Address(RVA = "0xAF276F", Offset = "0xAF276F", VA = "0xAF276F")]
			set
			{
			}
		}

		[Token(Token = "0x170001A4")]
		public Text text
		{
			[Token(Token = "0x60018BD")]
			[Address(RVA = "0xAF275B", Offset = "0xAF275B", VA = "0xAF275B")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60018C4")]
			[Address(RVA = "0xAF27B9", Offset = "0xAF27B9", VA = "0xAF27B9")]
			set
			{
			}
		}

		[Token(Token = "0x170001A5")]
		public Graphic image
		{
			[Token(Token = "0x60018AC")]
			[Address(RVA = "0xAF26A3", Offset = "0xAF26A3", VA = "0xAF26A3")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60018AB")]
			[Address(RVA = "0xAF2697", Offset = "0xAF2697", VA = "0xAF2697")]
			set
			{
			}
		}

		[SpecialName]
		[Token(Token = "0x60018A8")]
		[Address(RVA = "0xAF2677", Offset = "0xAF2677", VA = "0xAF2677")]
		public RectTransform JLMENOPFDKJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60018A9")]
		[Address(RVA = "0xAF267F", Offset = "0xAF267F", VA = "0xAF267F")]
		public void CJGFNGNOHCO(RectTransform PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018AA")]
		[Address(RVA = "0xAF268B", Offset = "0xAF268B", VA = "0xAF268B")]
		public void CHLCIGLPLJB(RectTransform PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018AD")]
		[Address(RVA = "0xAF26AB", Offset = "0xAF26AB", VA = "0xAF26AB")]
		public void DNJGKPELPJN(CanvasGroup PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018AE")]
		[Address(RVA = "0xAF26B7", Offset = "0xAF26B7", VA = "0xAF26B7")]
		public RectTransform OIPGIEKJOMM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60018AF")]
		[Address(RVA = "0xAF26BF", Offset = "0xAF26BF", VA = "0xAF26BF")]
		public void ILCNDIEJMHC(Text PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B0")]
		[Address(RVA = "0xAF26CB", Offset = "0xAF26CB", VA = "0xAF26CB")]
		public void DEEPFHCBPJF(CanvasGroup PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B1")]
		[Address(RVA = "0xAF26D7", Offset = "0xAF26D7", VA = "0xAF26D7")]
		public void LLJPEAFAJAA(CanvasGroup PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B2")]
		[Address(RVA = "0xAF26E3", Offset = "0xAF26E3", VA = "0xAF26E3")]
		public void BGIEHAHMDGB(Graphic PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B3")]
		[Address(RVA = "0xAF26EF", Offset = "0xAF26EF", VA = "0xAF26EF")]
		public void JHNNKALIMLC(CanvasGroup PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B4")]
		[Address(RVA = "0xAF26FB", Offset = "0xAF26FB", VA = "0xAF26FB")]
		public void JKOIHADIDBB(CanvasGroup PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B6")]
		[Address(RVA = "0xAF2713", Offset = "0xAF2713", VA = "0xAF2713")]
		public Graphic OOHHBBKFDPB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60018B7")]
		[Address(RVA = "0xAF271B", Offset = "0xAF271B", VA = "0xAF271B")]
		public void EGDHEICEMPK(Text PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B8")]
		[Address(RVA = "0xAF2727", Offset = "0xAF2727", VA = "0xAF2727")]
		public void KGLHHJANADF(Graphic PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018B9")]
		[Address(RVA = "0xAF2733", Offset = "0xAF2733", VA = "0xAF2733")]
		public Text OEIGDKNAPEL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60018BA")]
		[Address(RVA = "0xAF273B", Offset = "0xAF273B", VA = "0xAF273B")]
		public void KJIAGPNFMCE(Text PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018BB")]
		[Address(RVA = "0xAF2747", Offset = "0xAF2747", VA = "0xAF2747")]
		public void PIPGMGPJCBM(Text PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018BE")]
		[Address(RVA = "0xAF2763", Offset = "0xAF2763", VA = "0xAF2763")]
		public void FHONGEBIKBM(CanvasGroup PIABGLFGICC)
		{
		}

		[Token(Token = "0x60018C0")]
		[Address(RVA = "0xAF277B", Offset = "0xAF277B", VA = "0xAF277B")]
		public DropdownListItem()
		{
		}

		[SpecialName]
		[Token(Token = "0x60018C1")]
		[Address(RVA = "0xAF27A1", Offset = "0xAF27A1", VA = "0xAF27A1")]
		public RectTransform PHAMLPGKNLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60018C2")]
		[Address(RVA = "0xAF27A9", Offset = "0xAF27A9", VA = "0xAF27A9")]
		public Text ICMKFNACBFD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60018C3")]
		[Address(RVA = "0xAF27B1", Offset = "0xAF27B1", VA = "0xAF27B1")]
		public CanvasGroup CCECAEDCLKC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60018C5")]
		[Address(RVA = "0xAF27C5", Offset = "0xAF27C5", VA = "0xAF27C5")]
		public void FKLFLJFCMMM(RectTransform PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018C6")]
		[Address(RVA = "0xAF27D1", Offset = "0xAF27D1", VA = "0xAF27D1")]
		public void AGBLBCJCANI(Text PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60018C7")]
		[Address(RVA = "0xAF27DD", Offset = "0xAF27DD", VA = "0xAF27DD")]
		public Graphic FMEPIHELJKC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Serializable]
	[Token(Token = "0x20000C7")]
	public class MaterialDropdownEvent : UnityEvent<int>
	{
		[Token(Token = "0x60018C8")]
		[Address(RVA = "0xAF2EEB", Offset = "0xAF2EEB", VA = "0xAF2EEB")]
		public MaterialDropdownEvent()
		{
		}
	}

	[Token(Token = "0x20000C8")]
	[CompilerGenerated]
	private sealed class JHHAJPIKDIB
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B3")]
		internal CanvasGroup HLOOPMOJKDF;

		[Token(Token = "0x60018C9")]
		[Address(RVA = "0xAF27E5", Offset = "0xAF27E5", VA = "0xAF27E5")]
		internal void ECFCAOGNKLG(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018CA")]
		[Address(RVA = "0xAF2835", Offset = "0xAF2835", VA = "0xAF2835")]
		internal void MCDGADBPILM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018CB")]
		[Address(RVA = "0xAF2885", Offset = "0xAF2885", VA = "0xAF2885")]
		internal void CEMBBGGALLB(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018CC")]
		[Address(RVA = "0xAF28D5", Offset = "0xAF28D5", VA = "0xAF28D5")]
		internal void ICHLELCHMGD(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018CD")]
		[Address(RVA = "0xAF2925", Offset = "0xAF2925", VA = "0xAF2925")]
		internal void ICMENEMFCFF(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018CE")]
		[Address(RVA = "0xAF2975", Offset = "0xAF2975", VA = "0xAF2975")]
		internal void CLABLKFIJDM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018CF")]
		[Address(RVA = "0xAF29C5", Offset = "0xAF29C5", VA = "0xAF29C5")]
		internal void CGMCPMGBOLM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D0")]
		[Address(RVA = "0xAF2A15", Offset = "0xAF2A15", VA = "0xAF2A15")]
		internal void BJKKADEDEOO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D1")]
		[Address(RVA = "0xAF2A65", Offset = "0xAF2A65", VA = "0xAF2A65")]
		internal void IOMGPBECODI(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D2")]
		[Address(RVA = "0xAF2AB5", Offset = "0xAF2AB5", VA = "0xAF2AB5")]
		internal void PENJCGFEIGD(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D3")]
		[Address(RVA = "0xAF2B05", Offset = "0xAF2B05", VA = "0xAF2B05")]
		internal void OPDMNLLABBH(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D4")]
		[Address(RVA = "0xAF2B55", Offset = "0xAF2B55", VA = "0xAF2B55")]
		internal void PIOLIHOBHGC(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D5")]
		[Address(RVA = "0xAF2BA5", Offset = "0xAF2BA5", VA = "0xAF2BA5")]
		internal void DMMPMCFILDO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D6")]
		[Address(RVA = "0xAF2BF5", Offset = "0xAF2BF5", VA = "0xAF2BF5")]
		internal void DHJDPFOMCFP(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D7")]
		[Address(RVA = "0xAF2C45", Offset = "0xAF2C45", VA = "0xAF2C45")]
		internal void NMCDNFEOFBK(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D8")]
		[Address(RVA = "0xAF2C95", Offset = "0xAF2C95", VA = "0xAF2C95")]
		internal void LCPJPFDGBIC(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018D9")]
		[Address(RVA = "0xAF2CE5", Offset = "0xAF2CE5", VA = "0xAF2CE5")]
		internal void BAMEONGECJM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018DA")]
		[Address(RVA = "0xAF2D35", Offset = "0xAF2D35", VA = "0xAF2D35")]
		internal void DBGJEGIJBKG(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018DB")]
		[Address(RVA = "0xAF2D85", Offset = "0xAF2D85", VA = "0xAF2D85")]
		internal void ACGDHNEEDBM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018DC")]
		[Address(RVA = "0xAF2DD5", Offset = "0xAF2DD5", VA = "0xAF2DD5")]
		internal void DOJMAKINLDG(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018DD")]
		[Address(RVA = "0xAF2E25", Offset = "0xAF2E25", VA = "0xAF2E25")]
		public JHHAJPIKDIB()
		{
		}

		[Token(Token = "0x60018DE")]
		[Address(RVA = "0xAF2E4B", Offset = "0xAF2E4B", VA = "0xAF2E4B")]
		internal void ONMKMEGJIDD(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018DF")]
		[Address(RVA = "0xAF2E9B", Offset = "0xAF2E9B", VA = "0xAF2E9B")]
		internal void KGLEGAHENOE(float IKMFIFIMNBJ)
		{
		}
	}

	[Token(Token = "0x20000C9")]
	[CompilerGenerated]
	private sealed class CELDIPJMJEH
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B4")]
		internal CanvasGroup HLOOPMOJKDF;

		[Token(Token = "0x60018E0")]
		[Address(RVA = "0xAF1659", Offset = "0xAF1659", VA = "0xAF1659")]
		internal void CJBGOJACOAE(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E1")]
		[Address(RVA = "0xAF16A9", Offset = "0xAF16A9", VA = "0xAF16A9")]
		internal void PIOLIHOBHGC(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E2")]
		[Address(RVA = "0xAF16F9", Offset = "0xAF16F9", VA = "0xAF16F9")]
		internal void PNALHKFGJIA(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E3")]
		[Address(RVA = "0xAF1749", Offset = "0xAF1749", VA = "0xAF1749")]
		internal void ECFCAOGNKLG(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E4")]
		[Address(RVA = "0xAF1799", Offset = "0xAF1799", VA = "0xAF1799")]
		internal void OEOCODEOFMB(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E5")]
		[Address(RVA = "0xAF17E9", Offset = "0xAF17E9", VA = "0xAF17E9")]
		internal void DPMJOAOEBKL(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E6")]
		[Address(RVA = "0xAF1839", Offset = "0xAF1839", VA = "0xAF1839")]
		internal void DJIJOINGDPM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E7")]
		[Address(RVA = "0xAF1889", Offset = "0xAF1889", VA = "0xAF1889")]
		internal void GIOAOOHBHEO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E8")]
		[Address(RVA = "0xAF18D9", Offset = "0xAF18D9", VA = "0xAF18D9")]
		internal void PENJCGFEIGD(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018E9")]
		[Address(RVA = "0xAF1929", Offset = "0xAF1929", VA = "0xAF1929")]
		internal void CLABLKFIJDM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018EA")]
		[Address(RVA = "0xAF1979", Offset = "0xAF1979", VA = "0xAF1979")]
		internal void DBGJEGIJBKG(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018EB")]
		[Address(RVA = "0xAF19C9", Offset = "0xAF19C9", VA = "0xAF19C9")]
		internal void HOHDEKDIFOJ(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018EC")]
		[Address(RVA = "0xAF1A19", Offset = "0xAF1A19", VA = "0xAF1A19")]
		internal void IOMGPBECODI(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018ED")]
		[Address(RVA = "0xAF1A69", Offset = "0xAF1A69", VA = "0xAF1A69")]
		internal void DMMPMCFILDO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018EE")]
		[Address(RVA = "0xAF1AB9", Offset = "0xAF1AB9", VA = "0xAF1AB9")]
		public CELDIPJMJEH()
		{
		}

		[Token(Token = "0x60018EF")]
		[Address(RVA = "0xAF1ADF", Offset = "0xAF1ADF", VA = "0xAF1ADF")]
		internal void MMKEDFLHAHA(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F0")]
		[Address(RVA = "0xAF1B2F", Offset = "0xAF1B2F", VA = "0xAF1B2F")]
		internal void BJKKADEDEOO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F1")]
		[Address(RVA = "0xAF1B7F", Offset = "0xAF1B7F", VA = "0xAF1B7F")]
		internal void LCPJPFDGBIC(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F2")]
		[Address(RVA = "0xAF1BCF", Offset = "0xAF1BCF", VA = "0xAF1BCF")]
		internal void GLIKGAPKOPE(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F3")]
		[Address(RVA = "0xAF1C1F", Offset = "0xAF1C1F", VA = "0xAF1C1F")]
		internal void ANIDBAHMPIK(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F4")]
		[Address(RVA = "0xAF1C6F", Offset = "0xAF1C6F", VA = "0xAF1C6F")]
		internal void ICMENEMFCFF(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F5")]
		[Address(RVA = "0xAF1CBF", Offset = "0xAF1CBF", VA = "0xAF1CBF")]
		internal void ECLJMLBMOPO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F6")]
		[Address(RVA = "0xAF1D0F", Offset = "0xAF1D0F", VA = "0xAF1D0F")]
		internal void DOJMAKINLDG(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F7")]
		[Address(RVA = "0xAF1D5F", Offset = "0xAF1D5F", VA = "0xAF1D5F")]
		internal void ICHLELCHMGD(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F8")]
		[Address(RVA = "0xAF1DAF", Offset = "0xAF1DAF", VA = "0xAF1DAF")]
		internal void DNBMLCBOPNO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018F9")]
		[Address(RVA = "0xAF1DFF", Offset = "0xAF1DFF", VA = "0xAF1DFF")]
		internal void OPDMNLLABBH(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018FA")]
		[Address(RVA = "0xAF1E4F", Offset = "0xAF1E4F", VA = "0xAF1E4F")]
		internal void JHDCMKBNGDO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018FB")]
		[Address(RVA = "0xAF1E9F", Offset = "0xAF1E9F", VA = "0xAF1E9F")]
		internal void BBDOMGEBPCE(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018FC")]
		[Address(RVA = "0xAF1EEF", Offset = "0xAF1EEF", VA = "0xAF1EEF")]
		internal void ONMKMEGJIDD(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018FD")]
		[Address(RVA = "0xAF1F3F", Offset = "0xAF1F3F", VA = "0xAF1F3F")]
		internal void OIJJOLEDDFJ(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018FE")]
		[Address(RVA = "0xAF1F8F", Offset = "0xAF1F8F", VA = "0xAF1F8F")]
		internal void MBHMODNLPJG(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x60018FF")]
		[Address(RVA = "0xAF1FDF", Offset = "0xAF1FDF", VA = "0xAF1FDF")]
		internal void NDOBCFNEFNL(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001900")]
		[Address(RVA = "0xAF202F", Offset = "0xAF202F", VA = "0xAF202F")]
		internal void OHAFEDFFFPD(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001901")]
		[Address(RVA = "0xAF207F", Offset = "0xAF207F", VA = "0xAF207F")]
		internal void MCDGADBPILM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001902")]
		[Address(RVA = "0xAF20CF", Offset = "0xAF20CF", VA = "0xAF20CF")]
		internal void KDFFCLOGDFN(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001903")]
		[Address(RVA = "0xAF211F", Offset = "0xAF211F", VA = "0xAF211F")]
		internal void DDMKEEEALFI(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001904")]
		[Address(RVA = "0xAF216F", Offset = "0xAF216F", VA = "0xAF216F")]
		internal void CEMBBGGALLB(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001905")]
		[Address(RVA = "0xAF21BF", Offset = "0xAF21BF", VA = "0xAF21BF")]
		internal void MAJAKAEIJIA(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001906")]
		[Address(RVA = "0xAF220F", Offset = "0xAF220F", VA = "0xAF220F")]
		internal void HNOINEPKPCH(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001907")]
		[Address(RVA = "0xAF225F", Offset = "0xAF225F", VA = "0xAF225F")]
		internal void KPHHFPOOELO(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001908")]
		[Address(RVA = "0xAF22AF", Offset = "0xAF22AF", VA = "0xAF22AF")]
		internal void LPMNJNIGNIB(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001909")]
		[Address(RVA = "0xAF22FF", Offset = "0xAF22FF", VA = "0xAF22FF")]
		internal void BAMEONGECJM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x600190A")]
		[Address(RVA = "0xAF234F", Offset = "0xAF234F", VA = "0xAF234F")]
		internal void EKKPILCEPMF(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x600190B")]
		[Address(RVA = "0xAF239F", Offset = "0xAF239F", VA = "0xAF239F")]
		internal void NMCDNFEOFBK(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x600190C")]
		[Address(RVA = "0xAF23EF", Offset = "0xAF23EF", VA = "0xAF23EF")]
		internal void NPGNMNNAOFP(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x600190D")]
		[Address(RVA = "0xAF243F", Offset = "0xAF243F", VA = "0xAF243F")]
		internal void DHJDPFOMCFP(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x600190E")]
		[Address(RVA = "0xAF248F", Offset = "0xAF248F", VA = "0xAF248F")]
		internal void ACGDHNEEDBM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x600190F")]
		[Address(RVA = "0xAF24DF", Offset = "0xAF24DF", VA = "0xAF24DF")]
		internal void KGLEGAHENOE(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001910")]
		[Address(RVA = "0xAF252F", Offset = "0xAF252F", VA = "0xAF252F")]
		internal void FNEJABCHHOA(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001911")]
		[Address(RVA = "0xAF257F", Offset = "0xAF257F", VA = "0xAF257F")]
		internal void FBBHBJMOPGI(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001912")]
		[Address(RVA = "0xAF25CF", Offset = "0xAF25CF", VA = "0xAF25CF")]
		internal void GANIGLNNMLM(float IKMFIFIMNBJ)
		{
		}

		[Token(Token = "0x6001913")]
		[Address(RVA = "0xAF261F", Offset = "0xAF261F", VA = "0xAF261F")]
		internal void CGMCPMGBOLM(float IKMFIFIMNBJ)
		{
		}
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000476")]
	[SerializeField]
	private OCNPIMKOMNA m_VerticalPivotType;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000477")]
	[SerializeField]
	private KBPKAJNCAHI m_HorizontalPivotType;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000478")]
	[SerializeField]
	private LPELPJPBOPK m_ExpandStartType;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000479")]
	[SerializeField]
	private float m_IgnoreInputAfterShowTimer;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400047A")]
	[SerializeField]
	private float m_MaxHeight;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400047B")]
	[SerializeField]
	private bool m_CapitalizeButtonText;

	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x400047C")]
	[SerializeField]
	private bool m_HighlightCurrentlySelected;

	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x400047D")]
	[SerializeField]
	private bool m_UpdateHeader;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400047E")]
	[SerializeField]
	private float m_AnimationDuration;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400047F")]
	[SerializeField]
	private float m_MinDistanceFromEdge;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000480")]
	[SerializeField]
	private Color m_PanelColor;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000481")]
	[SerializeField]
	private RippleData m_ItemRippleData;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000482")]
	[SerializeField]
	private Color m_ItemTextColor;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000483")]
	[SerializeField]
	private Color m_ItemIconColor;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000484")]
	[SerializeField]
	private RectTransform m_BaseTransform;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000485")]
	[SerializeField]
	private Selectable m_BaseSelectable;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000486")]
	[SerializeField]
	private Text m_ButtonTextContent;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000487")]
	[SerializeField]
	private Graphic m_ButtonImageContent;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000488")]
	[SerializeField]
	private int m_CurrentlySelected;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000489")]
	[SerializeField]
	private OptionDataList m_OptionDataList;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400048A")]
	[SerializeField]
	private MaterialDropdownEvent m_OnItemSelected;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x400048B")]
	private List<DropdownListItem> OIDBHEJPOMH;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400048C")]
	private MaterialUIScaler DCMEIHKCLKD;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x400048D")]
	private RectTransform HEPFFAAKAKG;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400048E")]
	private RectTransform CALEOFFEHBP;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400048F")]
	private CanvasGroup OKJHFLBIBLO;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000490")]
	private Canvas GPFNGLMNGHF;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000491")]
	private CanvasGroup FOBDFPALBBM;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000492")]
	private DropdownListItem JJHPJHODOEI;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000493")]
	private RectTransform DJLGNELHIFB;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000494")]
	private Vector2 PEDDJFJKHJO;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000495")]
	private Vector3 NIPOKFPHDHO;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000496")]
	private float MLNBBINLAEK;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000497")]
	private bool EFNKHMIKMCH;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000498")]
	private float IKBHLHOCONH;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000499")]
	private float NOABOMPBHJA;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x400049A")]
	private float HFOFDDGGPLI;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400049B")]
	private GameObject PFMIJLMNIPJ;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x400049C")]
	private List<int> JFGCAAHODLP;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400049D")]
	private List<int> JKGJCCNMFII;

	[Token(Token = "0x1700018B")]
	public OCNPIMKOMNA LMDPNHBMABM
	{
		[Token(Token = "0x600186B")]
		[Address(RVA = "0xC74067", Offset = "0xC74067", VA = "0xC74067")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600184D")]
		[Address(RVA = "0xC6F5F6", Offset = "0xC6F5F6", VA = "0xC6F5F6")]
		set
		{
		}
	}

	[Token(Token = "0x1700018C")]
	public KBPKAJNCAHI OGMIKHIGLEO
	{
		[Token(Token = "0x600185F")]
		[Address(RVA = "0xC73D48", Offset = "0xC73D48", VA = "0xC73D48")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001864")]
		[Address(RVA = "0xC73D6C", Offset = "0xC73D6C", VA = "0xC73D6C")]
		set
		{
		}
	}

	[Token(Token = "0x1700018D")]
	public LPELPJPBOPK BLHJHOOJGPA
	{
		[Token(Token = "0x600189F")]
		[Address(RVA = "0xC75940", Offset = "0xC75940", VA = "0xC75940")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600187D")]
		[Address(RVA = "0xC745D5", Offset = "0xC745D5", VA = "0xC745D5")]
		set
		{
		}
	}

	[Token(Token = "0x1700018E")]
	public float KGKGGCBLOJF
	{
		[Token(Token = "0x6001875")]
		[Address(RVA = "0xC740E4", Offset = "0xC740E4", VA = "0xC740E4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001884")]
		[Address(RVA = "0xC747BB", Offset = "0xC747BB", VA = "0xC747BB")]
		set
		{
		}
	}

	[Token(Token = "0x1700018F")]
	public float MMFBAMFLOOK
	{
		[Token(Token = "0x6001862")]
		[Address(RVA = "0xC73D58", Offset = "0xC73D58", VA = "0xC73D58")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001894")]
		[Address(RVA = "0xC74A39", Offset = "0xC74A39", VA = "0xC74A39")]
		set
		{
		}
	}

	[Token(Token = "0x17000190")]
	public bool CAIOIEBLMHJ
	{
		[Token(Token = "0x60018A1")]
		[Address(RVA = "0xC75954", Offset = "0xC75954", VA = "0xC75954")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600187B")]
		[Address(RVA = "0xC745C9", Offset = "0xC745C9", VA = "0xC745C9")]
		set
		{
		}
	}

	[Token(Token = "0x17000191")]
	public bool NLCFEMKHAID
	{
		[Token(Token = "0x6001873")]
		[Address(RVA = "0xC740D3", Offset = "0xC740D3", VA = "0xC740D3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001886")]
		[Address(RVA = "0xC747D7", Offset = "0xC747D7", VA = "0xC747D7")]
		set
		{
		}
	}

	[Token(Token = "0x17000192")]
	public bool PNNIFMNBFMD
	{
		[Token(Token = "0x6001855")]
		[Address(RVA = "0xC72511", Offset = "0xC72511", VA = "0xC72511")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600184A")]
		[Address(RVA = "0xC6F45C", Offset = "0xC6F45C", VA = "0xC6F45C")]
		set
		{
		}
	}

	[Token(Token = "0x17000193")]
	public float EAKPFFJJHKD
	{
		[Token(Token = "0x600188D")]
		[Address(RVA = "0xC74866", Offset = "0xC74866", VA = "0xC74866")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60018A2")]
		[Address(RVA = "0xC7595D", Offset = "0xC7595D", VA = "0xC7595D")]
		set
		{
		}
	}

	[Token(Token = "0x17000194")]
	public float LGCKKCEGDLP
	{
		[Token(Token = "0x6001847")]
		[Address(RVA = "0xC6F3F9", Offset = "0xC6F3F9", VA = "0xC6F3F9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001897")]
		[Address(RVA = "0xC74D08", Offset = "0xC74D08", VA = "0xC74D08")]
		set
		{
		}
	}

	[Token(Token = "0x17000195")]
	public Color NJANKNDACJM
	{
		[Token(Token = "0x600186E")]
		[Address(RVA = "0xC74083", Offset = "0xC74083", VA = "0xC74083")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001856")]
		[Address(RVA = "0xC7251A", Offset = "0xC7251A", VA = "0xC7251A")]
		set
		{
		}
	}

	[Token(Token = "0x17000196")]
	public RippleData PDHCLNHIEGM
	{
		[Token(Token = "0x6001841")]
		[Address(RVA = "0xC6A435", Offset = "0xC6A435", VA = "0xC6A435")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600189C")]
		[Address(RVA = "0xC758C6", Offset = "0xC758C6", VA = "0xC758C6")]
		set
		{
		}
	}

	[Token(Token = "0x17000197")]
	public Color OOEIAOKAIBJ
	{
		[Token(Token = "0x6001852")]
		[Address(RVA = "0xC72477", Offset = "0xC72477", VA = "0xC72477")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60018A3")]
		[Address(RVA = "0xC7596D", Offset = "0xC7596D", VA = "0xC7596D")]
		set
		{
		}
	}

	[Token(Token = "0x17000198")]
	public Color LNMJNFPFLEO
	{
		[Token(Token = "0x6001890")]
		[Address(RVA = "0xC74A13", Offset = "0xC74A13", VA = "0xC74A13")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600189D")]
		[Address(RVA = "0xC758D2", Offset = "0xC758D2", VA = "0xC758D2")]
		set
		{
		}
	}

	[Token(Token = "0x17000199")]
	public RectTransform DPAGCFBEDMD
	{
		[Token(Token = "0x6001874")]
		[Address(RVA = "0xC740DC", Offset = "0xC740DC", VA = "0xC740DC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001878")]
		[Address(RVA = "0xC745AC", Offset = "0xC745AC", VA = "0xC745AC")]
		set
		{
		}
	}

	[Token(Token = "0x1700019A")]
	public Selectable CKDAJFAKHFD
	{
		[Token(Token = "0x6001848")]
		[Address(RVA = "0xC6F401", Offset = "0xC6F401", VA = "0xC6F401")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001863")]
		[Address(RVA = "0xC73D60", Offset = "0xC73D60", VA = "0xC73D60")]
		set
		{
		}
	}

	[Token(Token = "0x1700019B")]
	public Text HPPNPPJPBNM
	{
		[Token(Token = "0x6001851")]
		[Address(RVA = "0xC7246F", Offset = "0xC7246F", VA = "0xC7246F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600187E")]
		[Address(RVA = "0xC745E1", Offset = "0xC745E1", VA = "0xC745E1")]
		set
		{
		}
	}

	[Token(Token = "0x1700019C")]
	public Graphic FMFANFBCPON
	{
		[Token(Token = "0x600186D")]
		[Address(RVA = "0xC7407B", Offset = "0xC7407B", VA = "0xC7407B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001885")]
		[Address(RVA = "0xC747CB", Offset = "0xC747CB", VA = "0xC747CB")]
		set
		{
		}
	}

	[Token(Token = "0x1700019D")]
	public int GNHIDBJCAMD
	{
		[Token(Token = "0x600184B")]
		[Address(RVA = "0xC6F468", Offset = "0xC6F468", VA = "0xC6F468")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600189A")]
		[Address(RVA = "0xC74D20", Offset = "0xC74D20", VA = "0xC74D20")]
		set
		{
			//IL_003c: Expected Obj, but got VT
			//IL_0073: Expected Obj, but got VT
			//IL_0056: Expected Obj, but got I4
			List<OptionData> list = default;
			if (list == null)
			{
			}
			int count = ((List<T>)(object)list).Count;
			int value2 = 0;
			int max = 0;
			if (Mathf.Clamp(value2, 0, max) != int.MinValue)
			{
				return;
			}
			int num = 0;
			bool flag = default;
			OptionData optionData = default;
			int num2 = default;
			if (flag)
			{
				if (count == 0)
				{
				}
				List<OptionData> list2 = default;
				if (list2 == null)
				{
				}
				optionData = (OptionData)((List<T>)(object)list2).get_Item(0);
				if (optionData == null)
				{
				}
				num2 = 0;
				ImageData imageData = optionData.imageData;
				((Graphic)num2).ALBFOEDFEHA(imageData);
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				if (optionData == null)
				{
				}
				List<OptionData> list3 = default;
				if (list3 == null)
				{
				}
				OptionData optionData2 = (OptionData)((List<T>)(object)list3).get_Item(num2);
				if (optionData2 == null)
				{
				}
				string text = optionData2.text;
				if (text == null)
				{
				}
				string text2 = text.ToUpper();
				if (num2 != 0)
				{
				}
			}
		}
	}

	[Token(Token = "0x1700019E")]
	public OptionDataList JPNEIFBOMHB
	{
		[Token(Token = "0x6001865")]
		[Address(RVA = "0xC73D78", Offset = "0xC73D78", VA = "0xC73D78", Slot = "17")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600184F")]
		[Address(RVA = "0xC70D8D", Offset = "0xC70D8D", VA = "0xC70D8D", Slot = "18")]
		set
		{
		}
	}

	[Token(Token = "0x1700019F")]
	public MaterialDropdownEvent GKAOFGEBHBG
	{
		[Token(Token = "0x6001883")]
		[Address(RVA = "0xC747B3", Offset = "0xC747B3", VA = "0xC747B3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600188F")]
		[Address(RVA = "0xC74A07", Offset = "0xC74A07", VA = "0xC74A07")]
		set
		{
		}
	}

	[Token(Token = "0x170001A0")]
	public List<DropdownListItem> MDDAMADALPI
	{
		[Token(Token = "0x6001877")]
		[Address(RVA = "0xC745A4", Offset = "0xC745A4", VA = "0xC745A4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001846")]
		[Address(RVA = "0xC6F3ED", Offset = "0xC6F3ED", VA = "0xC6F3ED")]
		set
		{
		}
	}

	[Token(Token = "0x170001A1")]
	private MaterialUIScaler HPHCIPBEOMM
	{
		[Token(Token = "0x600185B")]
		[Address(RVA = "0xC6C5E2", Offset = "0xC6C5E2", VA = "0xC6C5E2")]
		get
		{
			//IL_0010: Expected Obj, but got I4
			bool flag = default;
			do
			{
				int num = 0;
			}
			while (!flag);
			Transform transform = default;
			if ((object)transform != null)
			{
			}
			return MaterialUIScaler.GetRootScaler((Transform)0);
		}
	}

	[Token(Token = "0x6001840")]
	[Address(RVA = "0xC6A321", Offset = "0xC6A321", VA = "0xC6A321")]
	public void ClearData()
	{
		List<OptionData> list = default;
		if (list == null)
		{
		}
		if (list == null)
		{
		}
		List<OptionData> list2 = default;
		if (list2 == null)
		{
		}
		int num = 0;
		int num2 = Mathf.Clamp(0, 0, 0);
	}

	[Token(Token = "0x6001842")]
	[Address(RVA = "0xC6A43D", Offset = "0xC6A43D", VA = "0xC6A43D")]
	public void Show()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001843")]
	[Address(RVA = "0xC6F194", Offset = "0xC6F194", VA = "0xC6F194")]
	public void BJPKNMNBGNG(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001844")]
	[Address(RVA = "0xC6F1AF", Offset = "0xC6F1AF", VA = "0xC6F1AF")]
	public void AddData(OptionData[] POHHONDPJEJ)
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6001845")]
	[Address(RVA = "0xC6F2A8", Offset = "0xC6F2A8", VA = "0xC6F2A8")]
	private void NBKFOJOJOFF(Vector3 CKJEADCIAHB)
	{
		int num = 0;
	}

	[Token(Token = "0x6001849")]
	[Address(RVA = "0xC6F409", Offset = "0xC6F409", VA = "0xC6F409")]
	[CompilerGenerated]
	private void DJEPHFNCEOK(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x600184C")]
	[Address(RVA = "0xC6F470", Offset = "0xC6F470", VA = "0xC6F470")]
	public void RemoveData(OptionData[] POHHONDPJEJ)
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x600184E")]
	[Address(RVA = "0xC6F602", Offset = "0xC6F602", VA = "0xC6F602")]
	private Vector3 IILMLICFDOJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001850")]
	[Address(RVA = "0xC70D99", Offset = "0xC70D99", VA = "0xC70D99")]
	private Vector3 MMJHCHDJKEB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001853")]
	[Address(RVA = "0xC72495", Offset = "0xC72495", VA = "0xC72495")]
	private void HEJDIPFOLKJ(Vector2 EDCCEMLLEGH)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001854")]
	[Address(RVA = "0xC724F6", Offset = "0xC724F6", VA = "0xC724F6")]
	public void KOFIJLJMOLL(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001857")]
	[Address(RVA = "0xC72535", Offset = "0xC72535", VA = "0xC72535")]
	private DropdownListItem CHFFJCMEJFE(OptionData POHHONDPJEJ, int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001858")]
	[Address(RVA = "0xC73108", Offset = "0xC73108", VA = "0xC73108")]
	private void IICJFPMNHBK(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x6001859")]
	[Address(RVA = "0xC7315B", Offset = "0xC7315B", VA = "0xC7315B")]
	public void NIJHDAPJDPK()
	{
		List<OptionData> list = default;
		if (list == null)
		{
		}
		if (list == null)
		{
		}
		List<OptionData> list2 = default;
		if (list2 == null)
		{
		}
		int num = 0;
		int num2 = Mathf.Clamp(0, 0, 0);
	}

	[Token(Token = "0x600185A")]
	[Address(RVA = "0xC7326E", Offset = "0xC7326E", VA = "0xC7326E")]
	public void Select(int OAHEAHKGKNF, bool MAFGDMPDMEG = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600185C")]
	[Address(RVA = "0xC73C66", Offset = "0xC73C66", VA = "0xC73C66")]
	public void GBMGEKDGPEF(OptionData POHHONDPJEJ)
	{
		List<OptionData> list = default;
		if (list != null)
		{
		}
	}

	[Token(Token = "0x600185D")]
	[Address(RVA = "0xC73CF5", Offset = "0xC73CF5", VA = "0xC73CF5")]
	[CompilerGenerated]
	private void IFCJLCKDDKN(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x600185E")]
	[Address(RVA = "0xC6C69F", Offset = "0xC6C69F", VA = "0xC6C69F")]
	private DropdownListItem HIDCKPFODHH(OptionData POHHONDPJEJ, int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001860")]
	[Address(RVA = "0xC73D50", Offset = "0xC73D50", VA = "0xC73D50")]
	public Selectable INECFGABIKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001861")]
	[Address(RVA = "0xC73725", Offset = "0xC73725", VA = "0xC73725")]
	public void Hide()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001866")]
	[Address(RVA = "0xC73D80", Offset = "0xC73D80", VA = "0xC73D80")]
	private void IGDNKIABFKJ(Vector3 CKJEADCIAHB)
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001867")]
	[Address(RVA = "0xC73EC9", Offset = "0xC73EC9", VA = "0xC73EC9")]
	public void MEAACIMAKFG(OCNPIMKOMNA PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001868")]
	[Address(RVA = "0xC73ED5", Offset = "0xC73ED5", VA = "0xC73ED5")]
	public void GHOGBBFOFDC(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001869")]
	[Address(RVA = "0xC73EE1", Offset = "0xC73EE1", VA = "0xC73EE1")]
	[CompilerGenerated]
	private void NJDHKLLGFMC()
	{
		//IL_0019: Expected Obj, but got I4
		int dBHDLFBECFB = 0;
		int num = 0;
		TweenManager.EndTween(dBHDLFBECFB);
		if (num + 1 == 0)
		{
		}
		UnityEngine.Object.Destroy((UnityEngine.Object)0);
	}

	[Token(Token = "0x600186A")]
	[Address(RVA = "0xC74006", Offset = "0xC74006", VA = "0xC74006")]
	[CompilerGenerated]
	private void BPENGIDKBEB(Vector2 EDCCEMLLEGH)
	{
	}

	[SpecialName]
	[Token(Token = "0x600186C")]
	[Address(RVA = "0xC7406F", Offset = "0xC7406F", VA = "0xC7406F", Slot = "19")]
	public void EBBKMJHAIAM(OptionDataList PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600186F")]
	[Address(RVA = "0xC740A1", Offset = "0xC740A1", VA = "0xC740A1")]
	public MaterialDropdownEvent MDCCDNODOIK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001870")]
	[Address(RVA = "0xC6F219", Offset = "0xC6F219", VA = "0xC6F219")]
	public void AddData(OptionData POHHONDPJEJ)
	{
		List<OptionData> list = default;
		if (list != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001871")]
	[Address(RVA = "0xC740A9", Offset = "0xC740A9", VA = "0xC740A9")]
	public Color MFPDIOCJCPD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001872")]
	[Address(RVA = "0xC740C7", Offset = "0xC740C7", VA = "0xC740C7", Slot = "20")]
	public void KINNKEEJLFL(OptionDataList PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001876")]
	[Address(RVA = "0xC740EC", Offset = "0xC740EC", VA = "0xC740EC")]
	public void DKBIKIJONFN(int OAHEAHKGKNF, bool MAFGDMPDMEG = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001879")]
	[Address(RVA = "0xC745B8", Offset = "0xC745B8", VA = "0xC745B8")]
	public bool JBAMCLDENMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600187A")]
	[Address(RVA = "0xC745C1", Offset = "0xC745C1", VA = "0xC745C1")]
	public float JAJKNCDPMBG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600187C")]
	[Address(RVA = "0xC6F4DA", Offset = "0xC6F4DA", VA = "0xC6F4DA")]
	public void RemoveData(OptionData POHHONDPJEJ)
	{
		List<OptionData> list = default;
		if (list == null)
		{
		}
		if (list == null)
		{
		}
		List<OptionData> list2 = default;
		if (list2 == null)
		{
		}
		int num = 0;
		int num2 = Mathf.Clamp(0, 0, 0);
	}

	[SpecialName]
	[Token(Token = "0x600187F")]
	[Address(RVA = "0xC745ED", Offset = "0xC745ED", VA = "0xC745ED")]
	public LPELPJPBOPK DGCLCCNNKNM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001880")]
	[Address(RVA = "0xC745F5", Offset = "0xC745F5", VA = "0xC745F5")]
	public RectTransform AGJEJOCAKFF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001881")]
	[Address(RVA = "0xC745FD", Offset = "0xC745FD", VA = "0xC745FD")]
	[CompilerGenerated]
	private void NEOHDLFJNKE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
		int num4 = Mathf.RoundToInt(0f);
		int num5 = 0;
		int num6 = Mathf.RoundToInt(0f);
		int num7 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001882")]
	[Address(RVA = "0xC747A3", Offset = "0xC747A3", VA = "0xC747A3")]
	public void BOMDIGMEKON(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001887")]
	[Address(RVA = "0xC747E3", Offset = "0xC747E3", VA = "0xC747E3")]
	public void MDNFLBONIDO(LPELPJPBOPK PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001888")]
	[Address(RVA = "0xC747EF", Offset = "0xC747EF", VA = "0xC747EF")]
	public int JICEBNKOKAH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001889")]
	[Address(RVA = "0xC747F7", Offset = "0xC747F7", VA = "0xC747F7")]
	[CompilerGenerated]
	private void IPKFFIMGPCA(float IKMFIFIMNBJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x600188A")]
	[Address(RVA = "0xC7484A", Offset = "0xC7484A", VA = "0xC7484A")]
	public float NIMDADGBEPA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600188B")]
	[Address(RVA = "0xC74852", Offset = "0xC74852", VA = "0xC74852")]
	public void JCAEOMOOBMA(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600188C")]
	[Address(RVA = "0xC7485E", Offset = "0xC7485E", VA = "0xC7485E")]
	public KBPKAJNCAHI LFBGFICCIKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600188E")]
	[Address(RVA = "0xC7486E", Offset = "0xC7486E", VA = "0xC7486E")]
	public MaterialDropdown()
	{
		int num = 0;
		Color white = Color.white;
		Color color = CMAFGEEMMGP.LLJIHHNADBC;
		Color color2 = CMAFGEEMMGP.NMKANENHODE;
	}

	[Token(Token = "0x6001891")]
	[Address(RVA = "0xC6D242", Offset = "0xC6D242", VA = "0xC6D242")]
	private float NFJCKKDEEIB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001892")]
	[Address(RVA = "0xC70CD0", Offset = "0xC70CD0", VA = "0xC70CD0")]
	private MaterialUIScaler AKBNDOOOMPP()
	{
		//IL_0010: Expected Obj, but got I4
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		Transform transform = default;
		if ((object)transform != null)
		{
		}
		return MaterialUIScaler.FLMBGIBGLFM((Transform)0);
	}

	[SpecialName]
	[Token(Token = "0x6001893")]
	[Address(RVA = "0xC74A31", Offset = "0xC74A31", VA = "0xC74A31")]
	public float CLMACMEGNKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001895")]
	[Address(RVA = "0xC74A49", Offset = "0xC74A49", VA = "0xC74A49", Slot = "6")]
	protected override void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001896")]
	[Address(RVA = "0xC74C79", Offset = "0xC74C79", VA = "0xC74C79")]
	public void NNKELOAGEHI(OptionData POHHONDPJEJ)
	{
		List<OptionData> list = default;
		if (list != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001898")]
	[Address(RVA = "0xC74D18", Offset = "0xC74D18", VA = "0xC74D18")]
	public Text BEJJECBPJKG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001899")]
	[Address(RVA = "0xC6DAA6", Offset = "0xC6DAA6", VA = "0xC6DAA6")]
	private Vector3 CCHFKJHCKPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600189B")]
	[Address(RVA = "0xC74FBB", Offset = "0xC74FBB", VA = "0xC74FBB")]
	private float BHPJMAHDIFP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600189E")]
	[Address(RVA = "0xC758ED", Offset = "0xC758ED", VA = "0xC758ED")]
	[CompilerGenerated]
	private void LLLBOICMCFK(float IKMFIFIMNBJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x60018A0")]
	[Address(RVA = "0xC75948", Offset = "0xC75948", VA = "0xC75948")]
	public void LKCEMGJLDEO(RippleData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60018A4")]
	[Address(RVA = "0xC75988", Offset = "0xC75988", VA = "0xC75988")]
	public RippleData CFIKDGOKKBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60018A5")]
	[Address(RVA = "0xC75990", Offset = "0xC75990", VA = "0xC75990")]
	public void EJNCEGLOKMG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60018A6")]
	[Address(RVA = "0xC7599C", Offset = "0xC7599C", VA = "0xC7599C", Slot = "21")]
	public void PJHJIMOINHF(OptionDataList PIABGLFGICC)
	{
	}
}
