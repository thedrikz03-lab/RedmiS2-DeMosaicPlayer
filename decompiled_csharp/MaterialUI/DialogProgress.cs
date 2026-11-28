using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000AE")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogProgress : MaterialDialog
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000401")]
	[SerializeField]
	private DialogTitleSection m_TitleSection;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000402")]
	[SerializeField]
	private Text m_BodyText;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000403")]
	private ProgressIndicator BDCONKJIMEB;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000404")]
	[SerializeField]
	private ProgressIndicator m_LinearIndicator;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000405")]
	[SerializeField]
	private ProgressIndicator m_CircularIndicator;

	[Token(Token = "0x17000136")]
	public DialogTitleSection FINCCEEBPLO
	{
		[Token(Token = "0x600127A")]
		[Address(RVA = "0xAAB619", Offset = "0xAAB619", VA = "0xAAB619")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600122B")]
		[Address(RVA = "0xAA92EB", Offset = "0xAA92EB", VA = "0xAA92EB")]
		set
		{
		}
	}

	[Token(Token = "0x17000137")]
	public Text CDMOCJCOLGK
	{
		[Token(Token = "0x6001224")]
		[Address(RVA = "0xAA90F9", Offset = "0xAA90F9", VA = "0xAA90F9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000138")]
	public ProgressIndicator MELJPJJLGHO
	{
		[Token(Token = "0x6001278")]
		[Address(RVA = "0xAAB609", Offset = "0xAAB609", VA = "0xAAB609")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60011F9")]
		[Address(RVA = "0xAA8524", Offset = "0xAA8524", VA = "0xAA8524")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60011EC")]
	[Address(RVA = "0xAA7E4D", Offset = "0xAA7E4D", VA = "0xAA7E4D")]
	public void APCLKDEFFJK(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011ED")]
	[Address(RVA = "0xAA7E59", Offset = "0xAA7E59", VA = "0xAA7E59")]
	public ProgressIndicator DFDJAPHBLFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011EE")]
	[Address(RVA = "0xAA7E61", Offset = "0xAA7E61", VA = "0xAA7E61")]
	public void KGFFCPMDJLE(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011EF")]
	[Address(RVA = "0xAA7FFF", Offset = "0xAA7FFF", VA = "0xAA7FFF")]
	public Text GJKGGNMPLOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011F0")]
	[Address(RVA = "0xAA8007", Offset = "0xAA8007", VA = "0xAA8007")]
	public void PCOHMICAJMH(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011F1")]
	[Address(RVA = "0xAA81A5", Offset = "0xAA81A5", VA = "0xAA81A5")]
	public ProgressIndicator IEKKCEPFNLK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011F2")]
	[Address(RVA = "0xAA81AD", Offset = "0xAA81AD", VA = "0xAA81AD")]
	public DialogTitleSection IJFAGCBOFPO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011F3")]
	[Address(RVA = "0xAA81B5", Offset = "0xAA81B5", VA = "0xAA81B5")]
	public void BIKBOBLFGLD(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011F4")]
	[Address(RVA = "0xAA81C1", Offset = "0xAA81C1", VA = "0xAA81C1")]
	public ProgressIndicator FDEFAEEJDKK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011F5")]
	[Address(RVA = "0xAA81C9", Offset = "0xAA81C9", VA = "0xAA81C9")]
	public void CPNPEFMANGE(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011F6")]
	[Address(RVA = "0xAA48CD", Offset = "0xAA48CD", VA = "0xAA48CD")]
	public void DJLFAOPAFHH(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011F7")]
	[Address(RVA = "0xAA8362", Offset = "0xAA8362", VA = "0xAA8362")]
	public void NFJNKOOOMNI(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			gameObject.SetActive(value: true);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60011F8")]
	[Address(RVA = "0xAA8518", Offset = "0xAA8518", VA = "0xAA8518")]
	public void FGMAMHGOAHA(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60011FA")]
	[Address(RVA = "0xAA8530", Offset = "0xAA8530", VA = "0xAA8530")]
	public ProgressIndicator PGEGHOONBGI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60011FB")]
	[Address(RVA = "0xAA8538", Offset = "0xAA8538", VA = "0xAA8538")]
	public void KNMANBLKCHC(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60011FC")]
	[Address(RVA = "0xAA8544", Offset = "0xAA8544", VA = "0xAA8544")]
	public void POEIEAOHAOK(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60011FD")]
	[Address(RVA = "0xAA86FA", Offset = "0xAA86FA", VA = "0xAA86FA")]
	public Text BJHIEFLFCAH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60011FE")]
	[Address(RVA = "0xAA8702", Offset = "0xAA8702", VA = "0xAA8702")]
	public void HCPJFPOELAI(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60011FF")]
	[Address(RVA = "0xAA88B8", Offset = "0xAA88B8", VA = "0xAA88B8")]
	public void PKFKIGPMJDK(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001200")]
	[Address(RVA = "0xAA88C4", Offset = "0xAA88C4", VA = "0xAA88C4")]
	public void OCGFGOEHCDN(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001201")]
	[Address(RVA = "0xAA88D0", Offset = "0xAA88D0", VA = "0xAA88D0")]
	public Text OFDHOGGDODL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001202")]
	[Address(RVA = "0xAA88D8", Offset = "0xAA88D8", VA = "0xAA88D8")]
	public DialogTitleSection GFINDJEIACJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001203")]
	[Address(RVA = "0xAA88E0", Offset = "0xAA88E0", VA = "0xAA88E0")]
	public Text HOAPMKAPMJL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001204")]
	[Address(RVA = "0xAA88E8", Offset = "0xAA88E8", VA = "0xAA88E8")]
	public void LCEFCCFFHNL(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001205")]
	[Address(RVA = "0xAA88F4", Offset = "0xAA88F4", VA = "0xAA88F4")]
	public DialogTitleSection LHPBDPLMPBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001206")]
	[Address(RVA = "0xAA88FC", Offset = "0xAA88FC", VA = "0xAA88FC")]
	public void BAKIPOOLLCH(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001207")]
	[Address(RVA = "0xAA8908", Offset = "0xAA8908", VA = "0xAA8908")]
	public Text ALECONPBMFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001208")]
	[Address(RVA = "0xAA8910", Offset = "0xAA8910", VA = "0xAA8910")]
	public Text PAEHBMBHAIC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001209")]
	[Address(RVA = "0xAA8918", Offset = "0xAA8918", VA = "0xAA8918")]
	public DialogTitleSection DHPFFCLFBHG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600120A")]
	[Address(RVA = "0xAA8920", Offset = "0xAA8920", VA = "0xAA8920")]
	public DialogTitleSection EGLEDHGDCEG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600120B")]
	[Address(RVA = "0xAA8928", Offset = "0xAA8928", VA = "0xAA8928")]
	public void OPDKKCPANKF(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600120C")]
	[Address(RVA = "0xAA8934", Offset = "0xAA8934", VA = "0xAA8934")]
	public ProgressIndicator HACKMNMNPBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600120D")]
	[Address(RVA = "0xAA893C", Offset = "0xAA893C", VA = "0xAA893C")]
	public void CDOHFDDPAHO(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600120E")]
	[Address(RVA = "0xAA8948", Offset = "0xAA8948", VA = "0xAA8948")]
	public void DKOAMPHLMAA(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x600120F")]
	[Address(RVA = "0xAA8954", Offset = "0xAA8954", VA = "0xAA8954")]
	public void LGAPJCPKGLP(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001210")]
	[Address(RVA = "0xAA8AED", Offset = "0xAA8AED", VA = "0xAA8AED")]
	public ProgressIndicator KGGCNEIJHPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001211")]
	[Address(RVA = "0xAA8AF5", Offset = "0xAA8AF5", VA = "0xAA8AF5")]
	public void AJHBOPGHJEJ(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001212")]
	[Address(RVA = "0xAA8B01", Offset = "0xAA8B01", VA = "0xAA8B01")]
	public void FOGMGJOOKEN(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6001213")]
	[Address(RVA = "0xAA8CB7", Offset = "0xAA8CB7", VA = "0xAA8CB7")]
	public void AJCOACEJPAL(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001214")]
	[Address(RVA = "0xAA8E50", Offset = "0xAA8E50", VA = "0xAA8E50")]
	public ProgressIndicator NIBOAHFBFAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001215")]
	[Address(RVA = "0xAA8E58", Offset = "0xAA8E58", VA = "0xAA8E58")]
	public DialogTitleSection IMIEFHMMMMO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001216")]
	[Address(RVA = "0xAA8E60", Offset = "0xAA8E60", VA = "0xAA8E60")]
	public Text PPABNBPGJIC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001217")]
	[Address(RVA = "0xAA8E68", Offset = "0xAA8E68", VA = "0xAA8E68")]
	public DialogProgress()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001218")]
	[Address(RVA = "0xAA8ED7", Offset = "0xAA8ED7", VA = "0xAA8ED7")]
	public ProgressIndicator OKHCDALJMEO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001219")]
	[Address(RVA = "0xAA8EDF", Offset = "0xAA8EDF", VA = "0xAA8EDF")]
	public void LBGPFJCOEKH(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600121A")]
	[Address(RVA = "0xAA8EEB", Offset = "0xAA8EEB", VA = "0xAA8EEB")]
	public ProgressIndicator LDMGKILACIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600121B")]
	[Address(RVA = "0xAA8EF3", Offset = "0xAA8EF3", VA = "0xAA8EF3")]
	public void AHJKDGBAKID(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600121C")]
	[Address(RVA = "0xAA8EFF", Offset = "0xAA8EFF", VA = "0xAA8EFF")]
	public ProgressIndicator ABKJPPOBPGJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600121D")]
	[Address(RVA = "0xAA8F07", Offset = "0xAA8F07", VA = "0xAA8F07")]
	public Text FKMCEFKDBBF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600121E")]
	[Address(RVA = "0xAA8F0F", Offset = "0xAA8F0F", VA = "0xAA8F0F")]
	public void MABMPKFHFLB(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x600121F")]
	[Address(RVA = "0xAA8F1B", Offset = "0xAA8F1B", VA = "0xAA8F1B")]
	public void JOCHAAMDCGP(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001220")]
	[Address(RVA = "0xAA90D1", Offset = "0xAA90D1", VA = "0xAA90D1")]
	public Text BDJCMLGDFKE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001221")]
	[Address(RVA = "0xAA90D9", Offset = "0xAA90D9", VA = "0xAA90D9")]
	public DialogTitleSection JLJOFGJANHJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001222")]
	[Address(RVA = "0xAA90E1", Offset = "0xAA90E1", VA = "0xAA90E1")]
	public void HLEFPBEFAJL(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001223")]
	[Address(RVA = "0xAA90ED", Offset = "0xAA90ED", VA = "0xAA90ED")]
	public void GMIINDBHPCF(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001225")]
	[Address(RVA = "0xAA9101", Offset = "0xAA9101", VA = "0xAA9101")]
	public DialogTitleSection IAPHIMDOCCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001226")]
	[Address(RVA = "0xAA9109", Offset = "0xAA9109", VA = "0xAA9109")]
	public void IDKPCPBMIFC(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			gameObject.SetActive(value: true);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001227")]
	[Address(RVA = "0xAA92BF", Offset = "0xAA92BF", VA = "0xAA92BF")]
	public void BNFDJHHEEMB(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001228")]
	[Address(RVA = "0xAA92CB", Offset = "0xAA92CB", VA = "0xAA92CB")]
	public void ECABHHFMKGB(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001229")]
	[Address(RVA = "0xAA92D7", Offset = "0xAA92D7", VA = "0xAA92D7")]
	public void EKKNGPBIBCM(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600122A")]
	[Address(RVA = "0xAA92E3", Offset = "0xAA92E3", VA = "0xAA92E3")]
	public Text GHHPJADKPJJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600122C")]
	[Address(RVA = "0xAA92F7", Offset = "0xAA92F7", VA = "0xAA92F7")]
	public void JCIGALJHKCE(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x600122D")]
	[Address(RVA = "0xAA9303", Offset = "0xAA9303", VA = "0xAA9303")]
	public void AAMANOPKEPM(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			gameObject.SetActive(value: true);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600122E")]
	[Address(RVA = "0xAA94B9", Offset = "0xAA94B9", VA = "0xAA94B9")]
	public ProgressIndicator AMMHBLJHHLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600122F")]
	[Address(RVA = "0xAA94C1", Offset = "0xAA94C1", VA = "0xAA94C1")]
	public ProgressIndicator OJONKMAEBOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001230")]
	[Address(RVA = "0xAA94C9", Offset = "0xAA94C9", VA = "0xAA94C9")]
	public void NLNMOPKNEFA(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001231")]
	[Address(RVA = "0xAA9662", Offset = "0xAA9662", VA = "0xAA9662")]
	public void OMNIKPEOKNC(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001232")]
	[Address(RVA = "0xAA966E", Offset = "0xAA966E", VA = "0xAA966E")]
	public DialogTitleSection NMPFHLEAFMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001233")]
	[Address(RVA = "0xAA9676", Offset = "0xAA9676", VA = "0xAA9676")]
	public void DMCHBDCNGNH(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001234")]
	[Address(RVA = "0xAA980F", Offset = "0xAA980F", VA = "0xAA980F")]
	public ProgressIndicator COGFKHCIENG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001235")]
	[Address(RVA = "0xAA9817", Offset = "0xAA9817", VA = "0xAA9817")]
	public void JEDHLIGKFOL(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001236")]
	[Address(RVA = "0xAA9823", Offset = "0xAA9823", VA = "0xAA9823")]
	public DialogTitleSection EDGAEPCDOPP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001237")]
	[Address(RVA = "0xAA982B", Offset = "0xAA982B", VA = "0xAA982B")]
	public Text JEJDKEAGGKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001238")]
	[Address(RVA = "0xAA9833", Offset = "0xAA9833", VA = "0xAA9833")]
	public void EAENHAEJDAC(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001239")]
	[Address(RVA = "0xAA983F", Offset = "0xAA983F", VA = "0xAA983F")]
	public DialogTitleSection EIGJJAEBPPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600123A")]
	[Address(RVA = "0xAA25E0", Offset = "0xAA25E0", VA = "0xAA25E0")]
	public void Initialize(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x600123B")]
	[Address(RVA = "0xAA9847", Offset = "0xAA9847", VA = "0xAA9847")]
	public DialogTitleSection ICKHGGNOJMK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600123C")]
	[Address(RVA = "0xAA984F", Offset = "0xAA984F", VA = "0xAA984F")]
	public void OAFHOODOOOJ(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600123D")]
	[Address(RVA = "0xAA985B", Offset = "0xAA985B", VA = "0xAA985B")]
	public void FDJACBKNCFM(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x600123E")]
	[Address(RVA = "0xAA9867", Offset = "0xAA9867", VA = "0xAA9867")]
	public void NOKMMILOPKC(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600123F")]
	[Address(RVA = "0xAA9A00", Offset = "0xAA9A00", VA = "0xAA9A00")]
	public void PPJAPOPHHGA(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001240")]
	[Address(RVA = "0xAA9A0C", Offset = "0xAA9A0C", VA = "0xAA9A0C")]
	public Text IJPGLLOEEJG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001241")]
	[Address(RVA = "0xAA9A14", Offset = "0xAA9A14", VA = "0xAA9A14")]
	public Text CDKALMIPPCO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001242")]
	[Address(RVA = "0xAA9A1C", Offset = "0xAA9A1C", VA = "0xAA9A1C")]
	public void ENGCJBAEKHK(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001243")]
	[Address(RVA = "0xAA9BD2", Offset = "0xAA9BD2", VA = "0xAA9BD2")]
	public void AFEDPHPAFAA(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001244")]
	[Address(RVA = "0xAA9BDE", Offset = "0xAA9BDE", VA = "0xAA9BDE")]
	public DialogTitleSection ICNAOGPFKPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001245")]
	[Address(RVA = "0xAA9BE6", Offset = "0xAA9BE6", VA = "0xAA9BE6")]
	public void FLCCGPDNLHI(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001246")]
	[Address(RVA = "0xAA9D9C", Offset = "0xAA9D9C", VA = "0xAA9D9C")]
	public Text KNILMEFDDEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001247")]
	[Address(RVA = "0xAA9DA4", Offset = "0xAA9DA4", VA = "0xAA9DA4")]
	public void GDHLGJDNPPO(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001248")]
	[Address(RVA = "0xAA9F42", Offset = "0xAA9F42", VA = "0xAA9F42")]
	public DialogTitleSection LHLBCGLFIEJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001249")]
	[Address(RVA = "0xAA9F4A", Offset = "0xAA9F4A", VA = "0xAA9F4A")]
	public void IOMCPGEPPKK(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x600124A")]
	[Address(RVA = "0xAA9F56", Offset = "0xAA9F56", VA = "0xAA9F56")]
	public void KPBAFJIDHOI(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600124B")]
	[Address(RVA = "0xAAA10C", Offset = "0xAAA10C", VA = "0xAAA10C")]
	public DialogTitleSection BBBDOAFGHIO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600124C")]
	[Address(RVA = "0xAAA114", Offset = "0xAAA114", VA = "0xAAA114")]
	public Text OKBPIIHMKFL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600124D")]
	[Address(RVA = "0xAAA11C", Offset = "0xAAA11C", VA = "0xAAA11C")]
	public void GMHMFLKNLHD(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600124E")]
	[Address(RVA = "0xAAA128", Offset = "0xAAA128", VA = "0xAAA128")]
	public void FDEGCAJJLDI(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x600124F")]
	[Address(RVA = "0xAA4CC9", Offset = "0xAA4CC9", VA = "0xAA4CC9")]
	public void IBCJNOOEPGK(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6001250")]
	[Address(RVA = "0xAAA134", Offset = "0xAAA134", VA = "0xAAA134")]
	public void GGFPCKKAHCK(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001251")]
	[Address(RVA = "0xAAA2CD", Offset = "0xAAA2CD", VA = "0xAAA2CD")]
	public ProgressIndicator BCBFCPMEHGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001252")]
	[Address(RVA = "0xAAA2D5", Offset = "0xAAA2D5", VA = "0xAAA2D5")]
	public ProgressIndicator MLHGCEFPFEN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001253")]
	[Address(RVA = "0xAAA2DD", Offset = "0xAAA2DD", VA = "0xAAA2DD")]
	public void ODEENFBNKPD(ProgressIndicator PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001254")]
	[Address(RVA = "0xAAA2E9", Offset = "0xAAA2E9", VA = "0xAAA2E9")]
	public void HAPLMLCMKID(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001255")]
	[Address(RVA = "0xAAA49F", Offset = "0xAAA49F", VA = "0xAAA49F")]
	public DialogTitleSection ENELGBIBAMK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001256")]
	[Address(RVA = "0xAAA4A7", Offset = "0xAAA4A7", VA = "0xAAA4A7")]
	public void LKMFAHCLPML(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001257")]
	[Address(RVA = "0xAAA65D", Offset = "0xAAA65D", VA = "0xAAA65D")]
	public ProgressIndicator GPKFPDHLOIN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001258")]
	[Address(RVA = "0xAAA665", Offset = "0xAAA665", VA = "0xAAA665")]
	public Text ODMDGPJGFPN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001259")]
	[Address(RVA = "0xAAA66D", Offset = "0xAAA66D", VA = "0xAAA66D")]
	public DialogTitleSection KIECKBGLJDP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600125A")]
	[Address(RVA = "0xAAA675", Offset = "0xAAA675", VA = "0xAAA675")]
	public DialogTitleSection LEPPOCJEENA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600125B")]
	[Address(RVA = "0xAAA67D", Offset = "0xAAA67D", VA = "0xAAA67D")]
	public DialogTitleSection BDJPIJBCBPL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600125C")]
	[Address(RVA = "0xAAA685", Offset = "0xAAA685", VA = "0xAAA685")]
	public void ONBFJGKHOED(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x600125D")]
	[Address(RVA = "0xAAA691", Offset = "0xAAA691", VA = "0xAAA691")]
	public void CMECJCDMEJG(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600125E")]
	[Address(RVA = "0xAAA82A", Offset = "0xAAA82A", VA = "0xAAA82A")]
	public void DKGDHOPDBBM(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600125F")]
	[Address(RVA = "0xAAA9E0", Offset = "0xAAA9E0", VA = "0xAAA9E0")]
	public Text ENBADDOIKMN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001260")]
	[Address(RVA = "0xAAA9E8", Offset = "0xAAA9E8", VA = "0xAAA9E8")]
	public void MOHMANICGKD(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001261")]
	[Address(RVA = "0xAA2DF6", Offset = "0xAA2DF6", VA = "0xAA2DF6")]
	public void SetupIndicator(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001262")]
	[Address(RVA = "0xAAAB86", Offset = "0xAAAB86", VA = "0xAAAB86")]
	public Text AMIGJCNJNNL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001263")]
	[Address(RVA = "0xAAAB8E", Offset = "0xAAAB8E", VA = "0xAAAB8E")]
	public Text HIODPDIDIPC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001264")]
	[Address(RVA = "0xAAAB96", Offset = "0xAAAB96", VA = "0xAAAB96")]
	public void HEEPJOHDMDK(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001265")]
	[Address(RVA = "0xAAABA2", Offset = "0xAAABA2", VA = "0xAAABA2")]
	public Text DNAONELBPEC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001266")]
	[Address(RVA = "0xAAABAA", Offset = "0xAAABAA", VA = "0xAAABAA")]
	public DialogTitleSection HOLKMCIBBDG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001267")]
	[Address(RVA = "0xAAABB2", Offset = "0xAAABB2", VA = "0xAAABB2")]
	public void LNLDMJPEHHK(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001268")]
	[Address(RVA = "0xAAAD50", Offset = "0xAAAD50", VA = "0xAAAD50")]
	public void ALOKLPDFLCA(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001269")]
	[Address(RVA = "0xAAAD5C", Offset = "0xAAAD5C", VA = "0xAAAD5C")]
	public void PBIHMNENLHC(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600126A")]
	[Address(RVA = "0xAAAEFA", Offset = "0xAAAEFA", VA = "0xAAAEFA")]
	public void OLHIOKCHHLH(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			gameObject.SetActive(value: true);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600126B")]
	[Address(RVA = "0xAAB0B0", Offset = "0xAAB0B0", VA = "0xAAB0B0")]
	public DialogTitleSection NKCODNBKIOA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600126C")]
	[Address(RVA = "0xAAB0B8", Offset = "0xAAB0B8", VA = "0xAAB0B8")]
	public void BJDBGOBNOOJ(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600126D")]
	[Address(RVA = "0xAAB0C4", Offset = "0xAAB0C4", VA = "0xAAB0C4")]
	public ProgressIndicator HPNIJICAFNK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600126E")]
	[Address(RVA = "0xAAB0CC", Offset = "0xAAB0CC", VA = "0xAAB0CC")]
	public void CNFLLEMHNGO(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600126F")]
	[Address(RVA = "0xAAB0D8", Offset = "0xAAB0D8", VA = "0xAAB0D8")]
	public void EOPMMBKFABG(ProgressIndicator PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001270")]
	[Address(RVA = "0xAAB0E4", Offset = "0xAAB0E4", VA = "0xAAB0E4")]
	public void LKHAOPADBEC(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			gameObject.SetActive(value: true);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6001271")]
	[Address(RVA = "0xAAB29A", Offset = "0xAAB29A", VA = "0xAAB29A")]
	public void HDKNBDJGLFM(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001272")]
	[Address(RVA = "0xAAB433", Offset = "0xAAB433", VA = "0xAAB433")]
	public void PFBGPNCAOOC(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001273")]
	[Address(RVA = "0xAAB5E9", Offset = "0xAAB5E9", VA = "0xAAB5E9")]
	public ProgressIndicator PJKICDIFFPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001274")]
	[Address(RVA = "0xAAB5F1", Offset = "0xAAB5F1", VA = "0xAAB5F1")]
	public ProgressIndicator LFLHGAFMHFN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001275")]
	[Address(RVA = "0xAAB5F9", Offset = "0xAAB5F9", VA = "0xAAB5F9")]
	public ProgressIndicator ANEBNGKCNNJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001276")]
	[Address(RVA = "0xAAB601", Offset = "0xAAB601", VA = "0xAAB601")]
	public ProgressIndicator KJLLFBNCKDN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001277")]
	[Address(RVA = "0xAA6343", Offset = "0xAA6343", VA = "0xAA6343")]
	public void EPOKOAEKFNJ(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001279")]
	[Address(RVA = "0xAAB611", Offset = "0xAAB611", VA = "0xAAB611")]
	public DialogTitleSection IFFMGIMPGHC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600127B")]
	[Address(RVA = "0xAAB621", Offset = "0xAAB621", VA = "0xAAB621")]
	public void ALIMKMDAIJP(ProgressIndicator PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600127C")]
	[Address(RVA = "0xAAB62D", Offset = "0xAAB62D", VA = "0xAAB62D")]
	public void OJCNEFLIPDE(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600127D")]
	[Address(RVA = "0xAAB639", Offset = "0xAAB639", VA = "0xAAB639")]
	public ProgressIndicator LOIHCGFFGLM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600127E")]
	[Address(RVA = "0xAA77DC", Offset = "0xAA77DC", VA = "0xAA77DC")]
	public void LPGNDLCPFBK(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			int active = 0;
			gameObject.SetActive((byte)active != 0);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600127F")]
	[Address(RVA = "0xAAB641", Offset = "0xAAB641", VA = "0xAAB641")]
	public void MHFBLCDICOK(ProgressIndicator PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001280")]
	[Address(RVA = "0xAAB64D", Offset = "0xAAB64D", VA = "0xAAB64D")]
	public void PBONJEGJMBG(bool LEKIFPHDEPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001281")]
	[Address(RVA = "0xAAB7E6", Offset = "0xAAB7E6", VA = "0xAAB7E6")]
	public void NHNEAEIFIDI(ProgressIndicator PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001282")]
	[Address(RVA = "0xAAB7F2", Offset = "0xAAB7F2", VA = "0xAAB7F2")]
	public void KGKNPGOPBAE(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			gameObject.SetActive(value: true);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001283")]
	[Address(RVA = "0xAAB9A8", Offset = "0xAAB9A8", VA = "0xAAB9A8")]
	public DialogTitleSection ACEDAJMEEAJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001284")]
	[Address(RVA = "0xAAB9B0", Offset = "0xAAB9B0", VA = "0xAAB9B0")]
	public void IJIAMPELHGN(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = true)
	{
		//IL_0006: Expected Obj, but got I4
		GameObject gameObject = default;
		if (string.IsNullOrEmpty((string)0))
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			Transform parent = transform.parent;
			if ((object)parent == null)
			{
			}
			gameObject = parent.gameObject;
			if ((object)gameObject == null)
			{
			}
			gameObject.SetActive(value: true);
		}
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001285")]
	[Address(RVA = "0xAABB66", Offset = "0xAABB66", VA = "0xAABB66")]
	public void BHAGHNGKNCH(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001286")]
	[Address(RVA = "0xAABB72", Offset = "0xAABB72", VA = "0xAABB72")]
	public DialogTitleSection CIKNMMFEKDP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001287")]
	[Address(RVA = "0xAABB7A", Offset = "0xAABB7A", VA = "0xAABB7A")]
	public DialogTitleSection OGGDJMDOCAD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001288")]
	[Address(RVA = "0xAABB82", Offset = "0xAABB82", VA = "0xAABB82")]
	public DialogTitleSection JOHCDKGPOIJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
