using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000A0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
public class SpriteSwapper : UIBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400039B")]
	[SerializeField]
	private Image m_TargetImage;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400039C")]
	[SerializeField]
	private MaterialUIScaler m_RootScaler;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400039D")]
	[SerializeField]
	private Sprite m_Sprite1X;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400039E")]
	[SerializeField]
	private Sprite m_Sprite2X;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400039F")]
	[SerializeField]
	private Sprite m_Sprite4X;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003A0")]
	private Sprite HNHAKEGIANI;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40003A1")]
	private Sprite BPMJFEAGOBL;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003A2")]
	private Sprite GJJMABINOIG;

	[Token(Token = "0x170000D1")]
	public Image OFOGDEHCEBI
	{
		[Token(Token = "0x6000DD8")]
		[Address(RVA = "0xE6F39C", Offset = "0xE6F39C", VA = "0xE6F39C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DBE")]
		[Address(RVA = "0xE6EF28", Offset = "0xE6EF28", VA = "0xE6EF28")]
		set
		{
		}
	}

	[Token(Token = "0x170000D2")]
	public MaterialUIScaler HBLPDPJFBKD
	{
		[Token(Token = "0x6000DB7")]
		[Address(RVA = "0xE6EBA2", Offset = "0xE6EBA2", VA = "0xE6EBA2")]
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

	[Token(Token = "0x170000D3")]
	public Sprite FNLHOIPEGDG
	{
		[Token(Token = "0x6000DCC")]
		[Address(RVA = "0xE6F36C", Offset = "0xE6F36C", VA = "0xE6F36C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DC6")]
		[Address(RVA = "0xE6F2E6", Offset = "0xE6F2E6", VA = "0xE6F2E6")]
		set
		{
		}
	}

	[Token(Token = "0x170000D4")]
	public Sprite KFIJFFBIKNI
	{
		[Token(Token = "0x6000DD7")]
		[Address(RVA = "0xE6F3A4", Offset = "0xE6F3A4", VA = "0xE6F3A4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DC4")]
		[Address(RVA = "0xE6F2B6", Offset = "0xE6F2B6", VA = "0xE6F2B6")]
		set
		{
		}
	}

	[Token(Token = "0x170000D5")]
	public Sprite KILDJFCILAI
	{
		[Token(Token = "0x6000DC0")]
		[Address(RVA = "0xE6F13F", Offset = "0xE6F13F", VA = "0xE6F13F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DC1")]
		[Address(RVA = "0xE6F147", Offset = "0xE6F147", VA = "0xE6F147")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DB6")]
	[Address(RVA = "0xE6EB9A", Offset = "0xE6EB9A", VA = "0xE6EB9A")]
	public Image PKAHMJFLLPN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DB8")]
	[Address(RVA = "0xE6EC56", Offset = "0xE6EC56", VA = "0xE6EC56")]
	public Image MDMDBIPIFGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DB9")]
	[Address(RVA = "0xE6EC5E", Offset = "0xE6EC5E", VA = "0xE6EC5E")]
	public void AJEMAHLJIMM(Sprite PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000DBA")]
	[Address(RVA = "0xE6ED3D", Offset = "0xE6ED3D", VA = "0xE6ED3D", Slot = "17")]
	protected virtual void AFIELOHINMP()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			MaterialUIScaler.CanvasAreaChangedEvent canvasAreaChangedEvent = default;
			if (canvasAreaChangedEvent != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DBB")]
	[Address(RVA = "0xE6EF10", Offset = "0xE6EF10", VA = "0xE6EF10")]
	public Sprite NBLMBNDOAJA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DBC")]
	[Address(RVA = "0xE6EF18", Offset = "0xE6EF18", VA = "0xE6EF18")]
	public Sprite PKGKIOANOHJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DBD")]
	[Address(RVA = "0xE6EF20", Offset = "0xE6EF20", VA = "0xE6EF20")]
	public Sprite AIJIDHODOAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DBF")]
	[Address(RVA = "0xE6EF50", Offset = "0xE6EF50", VA = "0xE6EF50")]
	public void ANLHLAAJMCH()
	{
		int num = 0;
		bool flag = default;
		MaterialUIScaler materialUIScaler = default;
		if (!flag && (object)materialUIScaler != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DC2")]
	[Address(RVA = "0xE6F16F", Offset = "0xE6F16F", VA = "0xE6F16F")]
	public void EHGMFFENPNA(Sprite PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000DC3")]
	[Address(RVA = "0xE6F197", Offset = "0xE6F197", VA = "0xE6F197", Slot = "18")]
	protected virtual void EDMLIHJLHPB()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			MaterialUIScaler.CanvasAreaChangedEvent canvasAreaChangedEvent = default;
			if (canvasAreaChangedEvent != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DC5")]
	[Address(RVA = "0xE6F2DE", Offset = "0xE6F2DE", VA = "0xE6F2DE")]
	public Sprite JMLNLLAIOJH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DC7")]
	[Address(RVA = "0xE6F30E", Offset = "0xE6F30E", VA = "0xE6F30E")]
	public void GFFOOCPKLBG(Sprite PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000DC8")]
	[Address(RVA = "0xE6F336", Offset = "0xE6F336", VA = "0xE6F336")]
	public Sprite GEADDOKBEIE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DC9")]
	[Address(RVA = "0xE6F33E", Offset = "0xE6F33E", VA = "0xE6F33E")]
	public SpriteSwapper()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000DCA")]
	[Address(RVA = "0xE6F364", Offset = "0xE6F364", VA = "0xE6F364")]
	public Sprite OJPGONAFBAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DCB")]
	[Address(RVA = "0xE6EE5C", Offset = "0xE6EE5C", VA = "0xE6EE5C")]
	public MaterialUIScaler HGJEMJHDECI()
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
	[Token(Token = "0x6000DCD")]
	[Address(RVA = "0xE6F374", Offset = "0xE6F374", VA = "0xE6F374")]
	public void BOMELIOGHAB(Image PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000DCE")]
	[Address(RVA = "0xE6F007", Offset = "0xE6F007", VA = "0xE6F007")]
	private void IKFBCNBHEFK(float LMHGMBICDEO)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		bool flag2 = default;
		if ((flag ? 1 : 0) > (false ? 1 : 0))
		{
			int num2 = 0;
			if (!flag2)
			{
			}
		}
		if ((flag2 ? 1 : 0) > (false ? 1 : 0))
		{
			int num3 = 0;
			bool flag3 = default;
			if (!flag3)
			{
			}
		}
	}

	[Token(Token = "0x6000DCF")]
	[Address(RVA = "0xE6F3AC", Offset = "0xE6F3AC", VA = "0xE6F3AC", Slot = "6")]
	protected override void Start()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			MaterialUIScaler.CanvasAreaChangedEvent canvasAreaChangedEvent = default;
			if (canvasAreaChangedEvent != null)
			{
			}
		}
	}

	[Token(Token = "0x6000DD0")]
	[Address(RVA = "0xE6F4CB", Offset = "0xE6F4CB", VA = "0xE6F4CB")]
	private void LOMGNCACPOI(bool CPKBLIAJLOE, bool OHOMONHBJKH)
	{
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler != null)
		{
		}
	}

	[Token(Token = "0x6000DD1")]
	[Address(RVA = "0xE6F65E", Offset = "0xE6F65E", VA = "0xE6F65E", Slot = "5")]
	protected override void OnEnable()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DD2")]
	[Address(RVA = "0xE6EC86", Offset = "0xE6EC86", VA = "0xE6EC86")]
	public void RefreshSprite()
	{
		int num = 0;
		bool flag = default;
		MaterialUIScaler materialUIScaler = default;
		if (!flag && (object)materialUIScaler != null)
		{
		}
	}

	[Token(Token = "0x6000DD3")]
	[Address(RVA = "0xE6F71D", Offset = "0xE6F71D", VA = "0xE6F71D")]
	[CompilerGenerated]
	private void PJJGDEDGFKD(bool CPKBLIAJLOE, bool OHOMONHBJKH)
	{
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DD4")]
	[Address(RVA = "0xE6F778", Offset = "0xE6F778", VA = "0xE6F778")]
	public Sprite HHHOBHHNBOM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DD5")]
	[Address(RVA = "0xE6F780", Offset = "0xE6F780", VA = "0xE6F780")]
	public void ODFDOPPGDEH(Sprite PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000DD6")]
	[Address(RVA = "0xE6F526", Offset = "0xE6F526", VA = "0xE6F526")]
	private void IHAJCHHCLFJ(float LMHGMBICDEO)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		bool flag2 = default;
		if ((flag ? 1 : 0) > (false ? 1 : 0))
		{
			int num2 = 0;
			if (!flag2)
			{
			}
		}
		if ((flag2 ? 1 : 0) > (false ? 1 : 0))
		{
			int num3 = 0;
			bool flag3 = default;
			if (!flag3)
			{
			}
		}
	}
}
