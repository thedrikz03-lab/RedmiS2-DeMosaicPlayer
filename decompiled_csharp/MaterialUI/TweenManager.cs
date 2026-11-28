using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x2000103")]
[ExecuteInEditMode]
public class TweenManager : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000104")]
	private class TweenQueue<T> where T : ALMIPGPFCJH, new()
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB2")]
		[SerializeField]
		private Queue<T> m_Tweens;

		[Token(Token = "0x170002F6")]
		[SerializeField]
		public Queue<T> tweens
		{
			[Token(Token = "0x600291B")]
			[Address(RVA = "0x86C7A6", Offset = "0x86C7A6", VA = "0x86C7A6")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
		}

		[Token(Token = "0x600291A")]
		[Address(RVA = "0x86C720", Offset = "0x86C720", VA = "0x86C720")]
		[SerializeField]
		public T CCHCFAIKNMH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600291C")]
		[Address(RVA = "0x86C7AE", Offset = "0x86C7AE", VA = "0x86C7AE")]
		public TweenQueue()
		{
		}
	}

	[Token(Token = "0x2000105")]
	[CompilerGenerated]
	private sealed class AHEAPJGHHAA<T>
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB3")]
		internal T JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB4")]
		internal T OFAEELCGGAL;

		[Token(Token = "0x600291D")]
		[Address(RVA = "0x86C58D", Offset = "0x86C58D", VA = "0x86C58D")]
		internal T FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600291E")]
		[Address(RVA = "0x86C595", Offset = "0x86C595", VA = "0x86C595")]
		public AHEAPJGHHAA()
		{
		}

		[Token(Token = "0x600291F")]
		[Address(RVA = "0x86C5D0", Offset = "0x86C5D0", VA = "0x86C5D0")]
		internal T DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000106")]
	[CompilerGenerated]
	private sealed class IAGLKFEOELC<T>
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB5")]
		internal T OFAEELCGGAL;

		[Token(Token = "0x6002920")]
		[Address(RVA = "0x86C64F", Offset = "0x86C64F", VA = "0x86C64F")]
		public IAGLKFEOELC()
		{
		}

		[Token(Token = "0x6002921")]
		[Address(RVA = "0x86C68A", Offset = "0x86C68A", VA = "0x86C68A")]
		internal T DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000107")]
	[CompilerGenerated]
	private sealed class IGLNIFAKDDC<T>
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB6")]
		internal T JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB7")]
		internal T OFAEELCGGAL;

		[Token(Token = "0x6002922")]
		[Address(RVA = "0x86C692", Offset = "0x86C692", VA = "0x86C692")]
		internal T FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002923")]
		[Address(RVA = "0x86C69A", Offset = "0x86C69A", VA = "0x86C69A")]
		internal T DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002924")]
		[Address(RVA = "0x86C6A2", Offset = "0x86C6A2", VA = "0x86C6A2")]
		public IGLNIFAKDDC()
		{
		}
	}

	[Token(Token = "0x2000108")]
	[CompilerGenerated]
	private sealed class JEKCCPMPHCF<T>
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB8")]
		internal T OFAEELCGGAL;

		[Token(Token = "0x6002925")]
		[Address(RVA = "0x86C6DD", Offset = "0x86C6DD", VA = "0x86C6DD")]
		internal T DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002926")]
		[Address(RVA = "0x86C6E5", Offset = "0x86C6E5", VA = "0x86C6E5")]
		public JEKCCPMPHCF()
		{
		}
	}

	[Token(Token = "0x2000109")]
	[CompilerGenerated]
	private sealed class PFNLEOFKIMH
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AB9")]
		internal float JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000ABA")]
		internal float OFAEELCGGAL;

		[Token(Token = "0x6002927")]
		[Address(RVA = "0xDCB887", Offset = "0xDCB887", VA = "0xDCB887")]
		internal float OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002928")]
		[Address(RVA = "0xDCB88F", Offset = "0xDCB88F", VA = "0xDCB88F")]
		internal float BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002929")]
		[Address(RVA = "0xDCB897", Offset = "0xDCB897", VA = "0xDCB897")]
		internal float NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600292A")]
		[Address(RVA = "0xDCB89F", Offset = "0xDCB89F", VA = "0xDCB89F")]
		internal float FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600292B")]
		[Address(RVA = "0xDCB8A7", Offset = "0xDCB8A7", VA = "0xDCB8A7")]
		internal float GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600292C")]
		[Address(RVA = "0xDCB8AF", Offset = "0xDCB8AF", VA = "0xDCB8AF")]
		internal float DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600292D")]
		[Address(RVA = "0xDCB8B7", Offset = "0xDCB8B7", VA = "0xDCB8B7")]
		internal float OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600292E")]
		[Address(RVA = "0xDCB8BF", Offset = "0xDCB8BF", VA = "0xDCB8BF")]
		internal float ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600292F")]
		[Address(RVA = "0xDCB8C7", Offset = "0xDCB8C7", VA = "0xDCB8C7")]
		internal float CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002930")]
		[Address(RVA = "0xDCB8CF", Offset = "0xDCB8CF", VA = "0xDCB8CF")]
		internal float EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002931")]
		[Address(RVA = "0xDCB8D7", Offset = "0xDCB8D7", VA = "0xDCB8D7")]
		internal float KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002932")]
		[Address(RVA = "0xDCB8DF", Offset = "0xDCB8DF", VA = "0xDCB8DF")]
		public PFNLEOFKIMH()
		{
		}

		[Token(Token = "0x6002933")]
		[Address(RVA = "0xDCB905", Offset = "0xDCB905", VA = "0xDCB905")]
		internal float NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002934")]
		[Address(RVA = "0xDCB90D", Offset = "0xDCB90D", VA = "0xDCB90D")]
		internal float FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002935")]
		[Address(RVA = "0xDCB915", Offset = "0xDCB915", VA = "0xDCB915")]
		internal float DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002936")]
		[Address(RVA = "0xDCB91D", Offset = "0xDCB91D", VA = "0xDCB91D")]
		internal float HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002937")]
		[Address(RVA = "0xDCB925", Offset = "0xDCB925", VA = "0xDCB925")]
		internal float EPFHCPLEANB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002938")]
		[Address(RVA = "0xDCB92D", Offset = "0xDCB92D", VA = "0xDCB92D")]
		internal float PNNGAEIAMII()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002939")]
		[Address(RVA = "0xDCB935", Offset = "0xDCB935", VA = "0xDCB935")]
		internal float DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600293A")]
		[Address(RVA = "0xDCB93D", Offset = "0xDCB93D", VA = "0xDCB93D")]
		internal float NBEGKMDDBJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600293B")]
		[Address(RVA = "0xDCB945", Offset = "0xDCB945", VA = "0xDCB945")]
		internal float BCGHABOJFIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600293C")]
		[Address(RVA = "0xDCB94D", Offset = "0xDCB94D", VA = "0xDCB94D")]
		internal float PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600293D")]
		[Address(RVA = "0xDCB955", Offset = "0xDCB955", VA = "0xDCB955")]
		internal float CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600293E")]
		[Address(RVA = "0xDCB95D", Offset = "0xDCB95D", VA = "0xDCB95D")]
		internal float AOPCOBJJOHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600293F")]
		[Address(RVA = "0xDCB965", Offset = "0xDCB965", VA = "0xDCB965")]
		internal float BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002940")]
		[Address(RVA = "0xDCB96D", Offset = "0xDCB96D", VA = "0xDCB96D")]
		internal float LCLGMPNPGDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002941")]
		[Address(RVA = "0xDCB975", Offset = "0xDCB975", VA = "0xDCB975")]
		internal float FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002942")]
		[Address(RVA = "0xDCB97D", Offset = "0xDCB97D", VA = "0xDCB97D")]
		internal float CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002943")]
		[Address(RVA = "0xDCB985", Offset = "0xDCB985", VA = "0xDCB985")]
		internal float HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002944")]
		[Address(RVA = "0xDCB98D", Offset = "0xDCB98D", VA = "0xDCB98D")]
		internal float MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002945")]
		[Address(RVA = "0xDCB995", Offset = "0xDCB995", VA = "0xDCB995")]
		internal float LECAOOKFPNP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002946")]
		[Address(RVA = "0xDCB99D", Offset = "0xDCB99D", VA = "0xDCB99D")]
		internal float DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002947")]
		[Address(RVA = "0xDCB9A5", Offset = "0xDCB9A5", VA = "0xDCB9A5")]
		internal float JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002948")]
		[Address(RVA = "0xDCB9AD", Offset = "0xDCB9AD", VA = "0xDCB9AD")]
		internal float LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002949")]
		[Address(RVA = "0xDCB9B5", Offset = "0xDCB9B5", VA = "0xDCB9B5")]
		internal float HFEAOFBKHAM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200010A")]
	[CompilerGenerated]
	private sealed class JJGGILADKGI
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ABB")]
		internal float OFAEELCGGAL;

		[Token(Token = "0x600294A")]
		[Address(RVA = "0xF28C5D", Offset = "0xF28C5D", VA = "0xF28C5D")]
		internal float BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600294B")]
		[Address(RVA = "0xF28C65", Offset = "0xF28C65", VA = "0xF28C65")]
		internal float DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600294C")]
		[Address(RVA = "0xF28C6D", Offset = "0xF28C6D", VA = "0xF28C6D")]
		internal float IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600294D")]
		[Address(RVA = "0xF28C75", Offset = "0xF28C75", VA = "0xF28C75")]
		internal float LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600294E")]
		[Address(RVA = "0xF28C7D", Offset = "0xF28C7D", VA = "0xF28C7D")]
		internal float PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600294F")]
		[Address(RVA = "0xF28C85", Offset = "0xF28C85", VA = "0xF28C85")]
		internal float ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002950")]
		[Address(RVA = "0xF28C8D", Offset = "0xF28C8D", VA = "0xF28C8D")]
		internal float ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002951")]
		[Address(RVA = "0xF28C95", Offset = "0xF28C95", VA = "0xF28C95")]
		internal float CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002952")]
		[Address(RVA = "0xF28C9D", Offset = "0xF28C9D", VA = "0xF28C9D")]
		internal float ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002953")]
		[Address(RVA = "0xF28CA5", Offset = "0xF28CA5", VA = "0xF28CA5")]
		internal float BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002954")]
		[Address(RVA = "0xF28CAD", Offset = "0xF28CAD", VA = "0xF28CAD")]
		internal float OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002955")]
		[Address(RVA = "0xF1D15D", Offset = "0xF1D15D", VA = "0xF1D15D")]
		public JJGGILADKGI()
		{
		}

		[Token(Token = "0x6002956")]
		[Address(RVA = "0xF28CB5", Offset = "0xF28CB5", VA = "0xF28CB5")]
		internal float DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002957")]
		[Address(RVA = "0xF28CBD", Offset = "0xF28CBD", VA = "0xF28CBD")]
		internal float NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002958")]
		[Address(RVA = "0xF28CC5", Offset = "0xF28CC5", VA = "0xF28CC5")]
		internal float DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002959")]
		[Address(RVA = "0xF28CCD", Offset = "0xF28CCD", VA = "0xF28CCD")]
		internal float KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600295A")]
		[Address(RVA = "0xF28CD5", Offset = "0xF28CD5", VA = "0xF28CD5")]
		internal float ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600295B")]
		[Address(RVA = "0xF28CDD", Offset = "0xF28CDD", VA = "0xF28CDD")]
		internal float DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600295C")]
		[Address(RVA = "0xF28CE5", Offset = "0xF28CE5", VA = "0xF28CE5")]
		internal float PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600295D")]
		[Address(RVA = "0xF28CED", Offset = "0xF28CED", VA = "0xF28CED")]
		internal float ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200010B")]
	[CompilerGenerated]
	private sealed class PBPFBCLCLME
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ABC")]
		internal float JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000ABD")]
		internal float OFAEELCGGAL;

		[Token(Token = "0x600295E")]
		[Address(RVA = "0xDCB711", Offset = "0xDCB711", VA = "0xDCB711")]
		internal float OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600295F")]
		[Address(RVA = "0xDCB719", Offset = "0xDCB719", VA = "0xDCB719")]
		internal float LAAOMFHNPOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002960")]
		[Address(RVA = "0xDCB721", Offset = "0xDCB721", VA = "0xDCB721")]
		internal float DFMGCOGLKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002961")]
		[Address(RVA = "0xDCB729", Offset = "0xDCB729", VA = "0xDCB729")]
		internal float DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002962")]
		[Address(RVA = "0xDCB731", Offset = "0xDCB731", VA = "0xDCB731")]
		internal float HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002963")]
		[Address(RVA = "0xDCB739", Offset = "0xDCB739", VA = "0xDCB739")]
		internal float DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002964")]
		[Address(RVA = "0xDCB741", Offset = "0xDCB741", VA = "0xDCB741")]
		internal float GNGCEJJGOCK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002965")]
		[Address(RVA = "0xDCB749", Offset = "0xDCB749", VA = "0xDCB749")]
		internal float NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002966")]
		[Address(RVA = "0xDCB751", Offset = "0xDCB751", VA = "0xDCB751")]
		internal float HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002967")]
		[Address(RVA = "0xDCB759", Offset = "0xDCB759", VA = "0xDCB759")]
		internal float MNDDFLBAKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002968")]
		[Address(RVA = "0xDCB761", Offset = "0xDCB761", VA = "0xDCB761")]
		internal float ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002969")]
		[Address(RVA = "0xDCB769", Offset = "0xDCB769", VA = "0xDCB769")]
		internal float MNAPIIDAJOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600296A")]
		[Address(RVA = "0xDCB771", Offset = "0xDCB771", VA = "0xDCB771")]
		internal float HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600296B")]
		[Address(RVA = "0xDCB779", Offset = "0xDCB779", VA = "0xDCB779")]
		internal float NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600296C")]
		[Address(RVA = "0xDCB781", Offset = "0xDCB781", VA = "0xDCB781")]
		internal float EPFHCPLEANB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600296D")]
		[Address(RVA = "0xDCB789", Offset = "0xDCB789", VA = "0xDCB789")]
		internal float KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600296E")]
		[Address(RVA = "0xDCB791", Offset = "0xDCB791", VA = "0xDCB791")]
		internal float IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600296F")]
		[Address(RVA = "0xDCB799", Offset = "0xDCB799", VA = "0xDCB799")]
		internal float HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002970")]
		[Address(RVA = "0xDCB7A1", Offset = "0xDCB7A1", VA = "0xDCB7A1")]
		internal float OGEGPOHLHGG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002971")]
		[Address(RVA = "0xDCB7A9", Offset = "0xDCB7A9", VA = "0xDCB7A9")]
		internal float GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002972")]
		[Address(RVA = "0xDCB7B1", Offset = "0xDCB7B1", VA = "0xDCB7B1")]
		internal float HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002973")]
		[Address(RVA = "0xDCB7B9", Offset = "0xDCB7B9", VA = "0xDCB7B9")]
		internal float DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002974")]
		[Address(RVA = "0xDCB7C1", Offset = "0xDCB7C1", VA = "0xDCB7C1")]
		internal float NFMJPCCPEIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002975")]
		[Address(RVA = "0xDCB7C9", Offset = "0xDCB7C9", VA = "0xDCB7C9")]
		internal float OAIFKAMJLPG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002976")]
		[Address(RVA = "0xDCB7D1", Offset = "0xDCB7D1", VA = "0xDCB7D1")]
		internal float FIIFJKDFBAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002977")]
		[Address(RVA = "0xDCB7D9", Offset = "0xDCB7D9", VA = "0xDCB7D9")]
		internal float LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002978")]
		[Address(RVA = "0xDCB7E1", Offset = "0xDCB7E1", VA = "0xDCB7E1")]
		internal float FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002979")]
		[Address(RVA = "0xDCB7E9", Offset = "0xDCB7E9", VA = "0xDCB7E9")]
		internal float OKOAONLFBHF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600297A")]
		[Address(RVA = "0xDCB7F1", Offset = "0xDCB7F1", VA = "0xDCB7F1")]
		internal float GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600297B")]
		[Address(RVA = "0xDCB7F9", Offset = "0xDCB7F9", VA = "0xDCB7F9")]
		internal float OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600297C")]
		[Address(RVA = "0xDCB801", Offset = "0xDCB801", VA = "0xDCB801")]
		internal float BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600297D")]
		[Address(RVA = "0xDCB809", Offset = "0xDCB809", VA = "0xDCB809")]
		internal float PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600297E")]
		[Address(RVA = "0xDCB811", Offset = "0xDCB811", VA = "0xDCB811")]
		internal float LCLGMPNPGDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600297F")]
		[Address(RVA = "0xDCB819", Offset = "0xDCB819", VA = "0xDCB819")]
		internal float JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002980")]
		[Address(RVA = "0xDCB821", Offset = "0xDCB821", VA = "0xDCB821")]
		public PBPFBCLCLME()
		{
		}

		[Token(Token = "0x6002981")]
		[Address(RVA = "0xDCB847", Offset = "0xDCB847", VA = "0xDCB847")]
		internal float EICHLCIPHDH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002982")]
		[Address(RVA = "0xDCB84F", Offset = "0xDCB84F", VA = "0xDCB84F")]
		internal float NPOOAICIJBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002983")]
		[Address(RVA = "0xDCB857", Offset = "0xDCB857", VA = "0xDCB857")]
		internal float MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002984")]
		[Address(RVA = "0xDCB85F", Offset = "0xDCB85F", VA = "0xDCB85F")]
		internal float HFEAOFBKHAM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002985")]
		[Address(RVA = "0xDCB867", Offset = "0xDCB867", VA = "0xDCB867")]
		internal float NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002986")]
		[Address(RVA = "0xDCB86F", Offset = "0xDCB86F", VA = "0xDCB86F")]
		internal float DMNDLGGHKAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002987")]
		[Address(RVA = "0xDCB877", Offset = "0xDCB877", VA = "0xDCB877")]
		internal float ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002988")]
		[Address(RVA = "0xDCB87F", Offset = "0xDCB87F", VA = "0xDCB87F")]
		internal float ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200010C")]
	[CompilerGenerated]
	private sealed class AFKEHEJDLGG
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ABE")]
		internal float OFAEELCGGAL;

		[Token(Token = "0x6002989")]
		[Address(RVA = "0xF2524F", Offset = "0xF2524F", VA = "0xF2524F")]
		internal float OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600298A")]
		[Address(RVA = "0xF25257", Offset = "0xF25257", VA = "0xF25257")]
		internal float OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600298B")]
		[Address(RVA = "0xF2525F", Offset = "0xF2525F", VA = "0xF2525F")]
		internal float ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600298C")]
		[Address(RVA = "0xF25267", Offset = "0xF25267", VA = "0xF25267")]
		internal float PABHHKOHPHI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600298D")]
		[Address(RVA = "0xF2526F", Offset = "0xF2526F", VA = "0xF2526F")]
		internal float FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600298E")]
		[Address(RVA = "0xF25277", Offset = "0xF25277", VA = "0xF25277")]
		internal float FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600298F")]
		[Address(RVA = "0xF2527F", Offset = "0xF2527F", VA = "0xF2527F")]
		internal float GIOAOOHBHEO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002990")]
		[Address(RVA = "0xF25287", Offset = "0xF25287", VA = "0xF25287")]
		internal float HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002991")]
		[Address(RVA = "0xF2528F", Offset = "0xF2528F", VA = "0xF2528F")]
		internal float DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002992")]
		[Address(RVA = "0xF25297", Offset = "0xF25297", VA = "0xF25297")]
		internal float GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002993")]
		[Address(RVA = "0xF2529F", Offset = "0xF2529F", VA = "0xF2529F")]
		internal float DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002994")]
		[Address(RVA = "0xF252A7", Offset = "0xF252A7", VA = "0xF252A7")]
		internal float DJIJOINGDPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002995")]
		[Address(RVA = "0xF252AF", Offset = "0xF252AF", VA = "0xF252AF")]
		internal float NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002996")]
		[Address(RVA = "0xF252B7", Offset = "0xF252B7", VA = "0xF252B7")]
		internal float MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002997")]
		[Address(RVA = "0xF252BF", Offset = "0xF252BF", VA = "0xF252BF")]
		internal float MBHMODNLPJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002998")]
		[Address(RVA = "0xF252C7", Offset = "0xF252C7", VA = "0xF252C7")]
		internal float CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002999")]
		[Address(RVA = "0xF252CF", Offset = "0xF252CF", VA = "0xF252CF")]
		internal float LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600299A")]
		[Address(RVA = "0xF252D7", Offset = "0xF252D7", VA = "0xF252D7")]
		internal float BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600299B")]
		[Address(RVA = "0xF252DF", Offset = "0xF252DF", VA = "0xF252DF")]
		internal float LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600299C")]
		[Address(RVA = "0xF252E7", Offset = "0xF252E7", VA = "0xF252E7")]
		internal float KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600299D")]
		[Address(RVA = "0xF252EF", Offset = "0xF252EF", VA = "0xF252EF")]
		internal float CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600299E")]
		[Address(RVA = "0xF252F7", Offset = "0xF252F7", VA = "0xF252F7")]
		internal float IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600299F")]
		[Address(RVA = "0xF252FF", Offset = "0xF252FF", VA = "0xF252FF")]
		internal float EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A0")]
		[Address(RVA = "0xF25307", Offset = "0xF25307", VA = "0xF25307")]
		internal float HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A1")]
		[Address(RVA = "0xF2530F", Offset = "0xF2530F", VA = "0xF2530F")]
		internal float JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A2")]
		[Address(RVA = "0xF25317", Offset = "0xF25317", VA = "0xF25317")]
		internal float MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A3")]
		[Address(RVA = "0xF2531F", Offset = "0xF2531F", VA = "0xF2531F")]
		internal float ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A4")]
		[Address(RVA = "0xF25327", Offset = "0xF25327", VA = "0xF25327")]
		internal float MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A5")]
		[Address(RVA = "0xF2532F", Offset = "0xF2532F", VA = "0xF2532F")]
		internal float KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A6")]
		[Address(RVA = "0xF25337", Offset = "0xF25337", VA = "0xF25337")]
		internal float ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A7")]
		[Address(RVA = "0xF2533F", Offset = "0xF2533F", VA = "0xF2533F")]
		internal float DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A8")]
		[Address(RVA = "0xF25347", Offset = "0xF25347", VA = "0xF25347")]
		internal float PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029A9")]
		[Address(RVA = "0xF2534F", Offset = "0xF2534F", VA = "0xF2534F")]
		internal float PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029AA")]
		[Address(RVA = "0xF19528", Offset = "0xF19528", VA = "0xF19528")]
		public AFKEHEJDLGG()
		{
		}

		[Token(Token = "0x60029AB")]
		[Address(RVA = "0xF25357", Offset = "0xF25357", VA = "0xF25357")]
		internal float DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029AC")]
		[Address(RVA = "0xF2535F", Offset = "0xF2535F", VA = "0xF2535F")]
		internal float ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029AD")]
		[Address(RVA = "0xF25367", Offset = "0xF25367", VA = "0xF25367")]
		internal float DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029AE")]
		[Address(RVA = "0xF2536F", Offset = "0xF2536F", VA = "0xF2536F")]
		internal float GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029AF")]
		[Address(RVA = "0xF25377", Offset = "0xF25377", VA = "0xF25377")]
		internal float NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B0")]
		[Address(RVA = "0xF2537F", Offset = "0xF2537F", VA = "0xF2537F")]
		internal float ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B1")]
		[Address(RVA = "0xF25387", Offset = "0xF25387", VA = "0xF25387")]
		internal float ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B2")]
		[Address(RVA = "0xF2538F", Offset = "0xF2538F", VA = "0xF2538F")]
		internal float OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B3")]
		[Address(RVA = "0xF25397", Offset = "0xF25397", VA = "0xF25397")]
		internal float BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B4")]
		[Address(RVA = "0xF2539F", Offset = "0xF2539F", VA = "0xF2539F")]
		internal float DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B5")]
		[Address(RVA = "0xF253A7", Offset = "0xF253A7", VA = "0xF253A7")]
		internal float KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B6")]
		[Address(RVA = "0xF253AF", Offset = "0xF253AF", VA = "0xF253AF")]
		internal float NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B7")]
		[Address(RVA = "0xF253B7", Offset = "0xF253B7", VA = "0xF253B7")]
		internal float CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B8")]
		[Address(RVA = "0xF253BF", Offset = "0xF253BF", VA = "0xF253BF")]
		internal float BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029B9")]
		[Address(RVA = "0xF253C7", Offset = "0xF253C7", VA = "0xF253C7")]
		internal float DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029BA")]
		[Address(RVA = "0xF253CF", Offset = "0xF253CF", VA = "0xF253CF")]
		internal float PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029BB")]
		[Address(RVA = "0xF253D7", Offset = "0xF253D7", VA = "0xF253D7")]
		internal float OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029BC")]
		[Address(RVA = "0xF253DF", Offset = "0xF253DF", VA = "0xF253DF")]
		internal float ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029BD")]
		[Address(RVA = "0xF253E7", Offset = "0xF253E7", VA = "0xF253E7")]
		internal float CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200010D")]
	[CompilerGenerated]
	private sealed class MAFENJAKIHO
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ABF")]
		internal int JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AC0")]
		internal int OFAEELCGGAL;

		[Token(Token = "0x60029BE")]
		[Address(RVA = "0xF298A7", Offset = "0xF298A7", VA = "0xF298A7")]
		internal int OKOAONLFBHF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029BF")]
		[Address(RVA = "0xF298AF", Offset = "0xF298AF", VA = "0xF298AF")]
		internal int NIDJOLJHGLI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C0")]
		[Address(RVA = "0xF189CD", Offset = "0xF189CD", VA = "0xF189CD")]
		public MAFENJAKIHO()
		{
		}

		[Token(Token = "0x60029C1")]
		[Address(RVA = "0xF298B7", Offset = "0xF298B7", VA = "0xF298B7")]
		internal int HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C2")]
		[Address(RVA = "0xF298BF", Offset = "0xF298BF", VA = "0xF298BF")]
		internal int LECAOOKFPNP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C3")]
		[Address(RVA = "0xF298C7", Offset = "0xF298C7", VA = "0xF298C7")]
		internal int BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C4")]
		[Address(RVA = "0xF298CF", Offset = "0xF298CF", VA = "0xF298CF")]
		internal int BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C5")]
		[Address(RVA = "0xF298D7", Offset = "0xF298D7", VA = "0xF298D7")]
		internal int HKMIDFKICDA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C6")]
		[Address(RVA = "0xF298DF", Offset = "0xF298DF", VA = "0xF298DF")]
		internal int FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C7")]
		[Address(RVA = "0xF298E7", Offset = "0xF298E7", VA = "0xF298E7")]
		internal int HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C8")]
		[Address(RVA = "0xF298EF", Offset = "0xF298EF", VA = "0xF298EF")]
		internal int OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029C9")]
		[Address(RVA = "0xF298F7", Offset = "0xF298F7", VA = "0xF298F7")]
		internal int HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029CA")]
		[Address(RVA = "0xF298FF", Offset = "0xF298FF", VA = "0xF298FF")]
		internal int NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029CB")]
		[Address(RVA = "0xF29907", Offset = "0xF29907", VA = "0xF29907")]
		internal int DFMGCOGLKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029CC")]
		[Address(RVA = "0xF2990F", Offset = "0xF2990F", VA = "0xF2990F")]
		internal int ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029CD")]
		[Address(RVA = "0xF29917", Offset = "0xF29917", VA = "0xF29917")]
		internal int DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029CE")]
		[Address(RVA = "0xF2991F", Offset = "0xF2991F", VA = "0xF2991F")]
		internal int FIIFJKDFBAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029CF")]
		[Address(RVA = "0xF29927", Offset = "0xF29927", VA = "0xF29927")]
		internal int NFMJPCCPEIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D0")]
		[Address(RVA = "0xF2992F", Offset = "0xF2992F", VA = "0xF2992F")]
		internal int ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D1")]
		[Address(RVA = "0xF29937", Offset = "0xF29937", VA = "0xF29937")]
		internal int OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D2")]
		[Address(RVA = "0xF2993F", Offset = "0xF2993F", VA = "0xF2993F")]
		internal int ENCNGCNODCI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D3")]
		[Address(RVA = "0xF29947", Offset = "0xF29947", VA = "0xF29947")]
		internal int DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D4")]
		[Address(RVA = "0xF2994F", Offset = "0xF2994F", VA = "0xF2994F")]
		internal int DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D5")]
		[Address(RVA = "0xF29957", Offset = "0xF29957", VA = "0xF29957")]
		internal int PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D6")]
		[Address(RVA = "0xF2995F", Offset = "0xF2995F", VA = "0xF2995F")]
		internal int LCLGMPNPGDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D7")]
		[Address(RVA = "0xF29967", Offset = "0xF29967", VA = "0xF29967")]
		internal int ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D8")]
		[Address(RVA = "0xF2996F", Offset = "0xF2996F", VA = "0xF2996F")]
		internal int DMNDLGGHKAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029D9")]
		[Address(RVA = "0xF29977", Offset = "0xF29977", VA = "0xF29977")]
		internal int MNDDFLBAKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029DA")]
		[Address(RVA = "0xF2997F", Offset = "0xF2997F", VA = "0xF2997F")]
		internal int IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029DB")]
		[Address(RVA = "0xF29987", Offset = "0xF29987", VA = "0xF29987")]
		internal int DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029DC")]
		[Address(RVA = "0xF2998F", Offset = "0xF2998F", VA = "0xF2998F")]
		internal int GEJFKDMKKFA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029DD")]
		[Address(RVA = "0xF29997", Offset = "0xF29997", VA = "0xF29997")]
		internal int HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029DE")]
		[Address(RVA = "0xF2999F", Offset = "0xF2999F", VA = "0xF2999F")]
		internal int ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029DF")]
		[Address(RVA = "0xF299A7", Offset = "0xF299A7", VA = "0xF299A7")]
		internal int MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E0")]
		[Address(RVA = "0xF299AF", Offset = "0xF299AF", VA = "0xF299AF")]
		internal int ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E1")]
		[Address(RVA = "0xF299B7", Offset = "0xF299B7", VA = "0xF299B7")]
		internal int NPOOAICIJBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E2")]
		[Address(RVA = "0xF299BF", Offset = "0xF299BF", VA = "0xF299BF")]
		internal int HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E3")]
		[Address(RVA = "0xF299C7", Offset = "0xF299C7", VA = "0xF299C7")]
		internal int AEAHDLJIOOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E4")]
		[Address(RVA = "0xF299CF", Offset = "0xF299CF", VA = "0xF299CF")]
		internal int NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E5")]
		[Address(RVA = "0xF299D7", Offset = "0xF299D7", VA = "0xF299D7")]
		internal int FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200010E")]
	[CompilerGenerated]
	private sealed class JCFCICEOPMM
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC1")]
		internal int OFAEELCGGAL;

		[Token(Token = "0x60029E6")]
		[Address(RVA = "0xF28875", Offset = "0xF28875", VA = "0xF28875")]
		internal int ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E7")]
		[Address(RVA = "0xF2887D", Offset = "0xF2887D", VA = "0xF2887D")]
		internal int ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E8")]
		[Address(RVA = "0xF28885", Offset = "0xF28885", VA = "0xF28885")]
		internal int ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029E9")]
		[Address(RVA = "0xF2888D", Offset = "0xF2888D", VA = "0xF2888D")]
		internal int PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029EA")]
		[Address(RVA = "0xF28895", Offset = "0xF28895", VA = "0xF28895")]
		internal int OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029EB")]
		[Address(RVA = "0xF2889D", Offset = "0xF2889D", VA = "0xF2889D")]
		internal int JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029EC")]
		[Address(RVA = "0xF288A5", Offset = "0xF288A5", VA = "0xF288A5")]
		internal int PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029ED")]
		[Address(RVA = "0xF288AD", Offset = "0xF288AD", VA = "0xF288AD")]
		internal int LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029EE")]
		[Address(RVA = "0xF288B5", Offset = "0xF288B5", VA = "0xF288B5")]
		internal int BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029EF")]
		[Address(RVA = "0xF288BD", Offset = "0xF288BD", VA = "0xF288BD")]
		internal int ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F0")]
		[Address(RVA = "0xF288C5", Offset = "0xF288C5", VA = "0xF288C5")]
		internal int DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F1")]
		[Address(RVA = "0xF288CD", Offset = "0xF288CD", VA = "0xF288CD")]
		internal int BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F2")]
		[Address(RVA = "0xF288D5", Offset = "0xF288D5", VA = "0xF288D5")]
		internal int DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F3")]
		[Address(RVA = "0xF288DD", Offset = "0xF288DD", VA = "0xF288DD")]
		internal int NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F4")]
		[Address(RVA = "0xF288E5", Offset = "0xF288E5", VA = "0xF288E5")]
		internal int DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F5")]
		[Address(RVA = "0xF288ED", Offset = "0xF288ED", VA = "0xF288ED")]
		internal int GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F6")]
		[Address(RVA = "0xF288F5", Offset = "0xF288F5", VA = "0xF288F5")]
		internal int MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F7")]
		[Address(RVA = "0xF288FD", Offset = "0xF288FD", VA = "0xF288FD")]
		internal int OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F8")]
		[Address(RVA = "0xF28905", Offset = "0xF28905", VA = "0xF28905")]
		internal int LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029F9")]
		[Address(RVA = "0xF2890D", Offset = "0xF2890D", VA = "0xF2890D")]
		internal int MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029FA")]
		[Address(RVA = "0xF28915", Offset = "0xF28915", VA = "0xF28915")]
		internal int MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029FB")]
		[Address(RVA = "0xF2891D", Offset = "0xF2891D", VA = "0xF2891D")]
		internal int DJIJOINGDPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029FC")]
		[Address(RVA = "0xF28925", Offset = "0xF28925", VA = "0xF28925")]
		internal int ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029FD")]
		[Address(RVA = "0xF2892D", Offset = "0xF2892D", VA = "0xF2892D")]
		internal int DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029FE")]
		[Address(RVA = "0xF28935", Offset = "0xF28935", VA = "0xF28935")]
		internal int DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60029FF")]
		[Address(RVA = "0xF2893D", Offset = "0xF2893D", VA = "0xF2893D")]
		internal int BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A00")]
		[Address(RVA = "0xF28945", Offset = "0xF28945", VA = "0xF28945")]
		internal int KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A01")]
		[Address(RVA = "0xF2894D", Offset = "0xF2894D", VA = "0xF2894D")]
		internal int DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A02")]
		[Address(RVA = "0xF28955", Offset = "0xF28955", VA = "0xF28955")]
		internal int MBHMODNLPJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A03")]
		[Address(RVA = "0xF2895D", Offset = "0xF2895D", VA = "0xF2895D")]
		internal int OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A04")]
		[Address(RVA = "0xF1A1AD", Offset = "0xF1A1AD", VA = "0xF1A1AD")]
		public JCFCICEOPMM()
		{
		}

		[Token(Token = "0x6002A05")]
		[Address(RVA = "0xF28965", Offset = "0xF28965", VA = "0xF28965")]
		internal int KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A06")]
		[Address(RVA = "0xF2896D", Offset = "0xF2896D", VA = "0xF2896D")]
		internal int NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A07")]
		[Address(RVA = "0xF28975", Offset = "0xF28975", VA = "0xF28975")]
		internal int OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A08")]
		[Address(RVA = "0xF2897D", Offset = "0xF2897D", VA = "0xF2897D")]
		internal int CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A09")]
		[Address(RVA = "0xF28985", Offset = "0xF28985", VA = "0xF28985")]
		internal int IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A0A")]
		[Address(RVA = "0xF2898D", Offset = "0xF2898D", VA = "0xF2898D")]
		internal int NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A0B")]
		[Address(RVA = "0xF28995", Offset = "0xF28995", VA = "0xF28995")]
		internal int CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A0C")]
		[Address(RVA = "0xF2899D", Offset = "0xF2899D", VA = "0xF2899D")]
		internal int FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A0D")]
		[Address(RVA = "0xF289A5", Offset = "0xF289A5", VA = "0xF289A5")]
		internal int ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A0E")]
		[Address(RVA = "0xF289AD", Offset = "0xF289AD", VA = "0xF289AD")]
		internal int ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A0F")]
		[Address(RVA = "0xF289B5", Offset = "0xF289B5", VA = "0xF289B5")]
		internal int EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A10")]
		[Address(RVA = "0xF289BD", Offset = "0xF289BD", VA = "0xF289BD")]
		internal int HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A11")]
		[Address(RVA = "0xF289C5", Offset = "0xF289C5", VA = "0xF289C5")]
		internal int PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A12")]
		[Address(RVA = "0xF289CD", Offset = "0xF289CD", VA = "0xF289CD")]
		internal int KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A13")]
		[Address(RVA = "0xF289D5", Offset = "0xF289D5", VA = "0xF289D5")]
		internal int FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A14")]
		[Address(RVA = "0xF289DD", Offset = "0xF289DD", VA = "0xF289DD")]
		internal int HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A15")]
		[Address(RVA = "0xF289E5", Offset = "0xF289E5", VA = "0xF289E5")]
		internal int GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A16")]
		[Address(RVA = "0xF289ED", Offset = "0xF289ED", VA = "0xF289ED")]
		internal int DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A17")]
		[Address(RVA = "0xF289F5", Offset = "0xF289F5", VA = "0xF289F5")]
		internal int CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A18")]
		[Address(RVA = "0xF289FD", Offset = "0xF289FD", VA = "0xF289FD")]
		internal int CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200010F")]
	[CompilerGenerated]
	private sealed class DMDMHBAKPNE
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC2")]
		internal int JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AC3")]
		internal int OFAEELCGGAL;

		[Token(Token = "0x6002A19")]
		[Address(RVA = "0xF26635", Offset = "0xF26635", VA = "0xF26635")]
		internal int BCGHABOJFIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A1A")]
		[Address(RVA = "0xF2663D", Offset = "0xF2663D", VA = "0xF2663D")]
		internal int BFOIBGOEMBA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A1B")]
		[Address(RVA = "0xF26645", Offset = "0xF26645", VA = "0xF26645")]
		internal int LAAOMFHNPOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A1C")]
		[Address(RVA = "0xF2664D", Offset = "0xF2664D", VA = "0xF2664D")]
		internal int BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A1D")]
		[Address(RVA = "0xF26655", Offset = "0xF26655", VA = "0xF26655")]
		internal int HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A1E")]
		[Address(RVA = "0xF2665D", Offset = "0xF2665D", VA = "0xF2665D")]
		internal int PABHHKOHPHI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A1F")]
		[Address(RVA = "0xF26665", Offset = "0xF26665", VA = "0xF26665")]
		internal int AEAHDLJIOOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A20")]
		[Address(RVA = "0xF2666D", Offset = "0xF2666D", VA = "0xF2666D")]
		internal int KBKKJHOIECF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A21")]
		[Address(RVA = "0xF26675", Offset = "0xF26675", VA = "0xF26675")]
		internal int BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A22")]
		[Address(RVA = "0xF2667D", Offset = "0xF2667D", VA = "0xF2667D")]
		internal int NKGHGLEMCIM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A23")]
		[Address(RVA = "0xF26685", Offset = "0xF26685", VA = "0xF26685")]
		internal int BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A24")]
		[Address(RVA = "0xF2668D", Offset = "0xF2668D", VA = "0xF2668D")]
		internal int DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A25")]
		[Address(RVA = "0xF1F91A", Offset = "0xF1F91A", VA = "0xF1F91A")]
		public DMDMHBAKPNE()
		{
		}

		[Token(Token = "0x6002A26")]
		[Address(RVA = "0xF26695", Offset = "0xF26695", VA = "0xF26695")]
		internal int MNDDFLBAKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A27")]
		[Address(RVA = "0xF2669D", Offset = "0xF2669D", VA = "0xF2669D")]
		internal int OKOAONLFBHF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A28")]
		[Address(RVA = "0xF266A5", Offset = "0xF266A5", VA = "0xF266A5")]
		internal int DMNDLGGHKAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A29")]
		[Address(RVA = "0xF266AD", Offset = "0xF266AD", VA = "0xF266AD")]
		internal int JJKIOIOMBLD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A2A")]
		[Address(RVA = "0xF266B5", Offset = "0xF266B5", VA = "0xF266B5")]
		internal int LCLGMPNPGDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A2B")]
		[Address(RVA = "0xF266BD", Offset = "0xF266BD", VA = "0xF266BD")]
		internal int OFNNOBGAAEB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A2C")]
		[Address(RVA = "0xF266C5", Offset = "0xF266C5", VA = "0xF266C5")]
		internal int OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A2D")]
		[Address(RVA = "0xF266CD", Offset = "0xF266CD", VA = "0xF266CD")]
		internal int NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A2E")]
		[Address(RVA = "0xF266D5", Offset = "0xF266D5", VA = "0xF266D5")]
		internal int BEHDIMMDABN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A2F")]
		[Address(RVA = "0xF266DD", Offset = "0xF266DD", VA = "0xF266DD")]
		internal int EBNHDNFCNJL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A30")]
		[Address(RVA = "0xF266E5", Offset = "0xF266E5", VA = "0xF266E5")]
		internal int HKMIDFKICDA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A31")]
		[Address(RVA = "0xF266ED", Offset = "0xF266ED", VA = "0xF266ED")]
		internal int JBIGEHDPFKD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A32")]
		[Address(RVA = "0xF266F5", Offset = "0xF266F5", VA = "0xF266F5")]
		internal int DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A33")]
		[Address(RVA = "0xF266FD", Offset = "0xF266FD", VA = "0xF266FD")]
		internal int FIIFJKDFBAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A34")]
		[Address(RVA = "0xF26705", Offset = "0xF26705", VA = "0xF26705")]
		internal int DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A35")]
		[Address(RVA = "0xF2670D", Offset = "0xF2670D", VA = "0xF2670D")]
		internal int ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A36")]
		[Address(RVA = "0xF26715", Offset = "0xF26715", VA = "0xF26715")]
		internal int OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A37")]
		[Address(RVA = "0xF2671D", Offset = "0xF2671D", VA = "0xF2671D")]
		internal int OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A38")]
		[Address(RVA = "0xF26725", Offset = "0xF26725", VA = "0xF26725")]
		internal int DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A39")]
		[Address(RVA = "0xF2672D", Offset = "0xF2672D", VA = "0xF2672D")]
		internal int POFOMFIIMHH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A3A")]
		[Address(RVA = "0xF26735", Offset = "0xF26735", VA = "0xF26735")]
		internal int OAHNPJIOIIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A3B")]
		[Address(RVA = "0xF2673D", Offset = "0xF2673D", VA = "0xF2673D")]
		internal int ABKNBCHFNIG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A3C")]
		[Address(RVA = "0xF26745", Offset = "0xF26745", VA = "0xF26745")]
		internal int NBEGKMDDBJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A3D")]
		[Address(RVA = "0xF2674D", Offset = "0xF2674D", VA = "0xF2674D")]
		internal int OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A3E")]
		[Address(RVA = "0xF26755", Offset = "0xF26755", VA = "0xF26755")]
		internal int MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A3F")]
		[Address(RVA = "0xF2675D", Offset = "0xF2675D", VA = "0xF2675D")]
		internal int ALOOPBIOMHL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A40")]
		[Address(RVA = "0xF26765", Offset = "0xF26765", VA = "0xF26765")]
		internal int ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A41")]
		[Address(RVA = "0xF2676D", Offset = "0xF2676D", VA = "0xF2676D")]
		internal int DEICIIFEBFE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A42")]
		[Address(RVA = "0xF26775", Offset = "0xF26775", VA = "0xF26775")]
		internal int FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A43")]
		[Address(RVA = "0xF2677D", Offset = "0xF2677D", VA = "0xF2677D")]
		internal int HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A44")]
		[Address(RVA = "0xF26785", Offset = "0xF26785", VA = "0xF26785")]
		internal int FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A45")]
		[Address(RVA = "0xF2678D", Offset = "0xF2678D", VA = "0xF2678D")]
		internal int DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A46")]
		[Address(RVA = "0xF26795", Offset = "0xF26795", VA = "0xF26795")]
		internal int ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A47")]
		[Address(RVA = "0xF2679D", Offset = "0xF2679D", VA = "0xF2679D")]
		internal int MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A48")]
		[Address(RVA = "0xF267A5", Offset = "0xF267A5", VA = "0xF267A5")]
		internal int BJENKCMMKGN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A49")]
		[Address(RVA = "0xF267AD", Offset = "0xF267AD", VA = "0xF267AD")]
		internal int MNAPIIDAJOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A4A")]
		[Address(RVA = "0xF267B5", Offset = "0xF267B5", VA = "0xF267B5")]
		internal int PPDHEEHPFCC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A4B")]
		[Address(RVA = "0xF267BD", Offset = "0xF267BD", VA = "0xF267BD")]
		internal int AOPCOBJJOHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A4C")]
		[Address(RVA = "0xF267C5", Offset = "0xF267C5", VA = "0xF267C5")]
		internal int CPEINLFOEIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A4D")]
		[Address(RVA = "0xF267CD", Offset = "0xF267CD", VA = "0xF267CD")]
		internal int DJIJOINGDPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A4E")]
		[Address(RVA = "0xF267D5", Offset = "0xF267D5", VA = "0xF267D5")]
		internal int GIHHOFKGAJA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A4F")]
		[Address(RVA = "0xF267DD", Offset = "0xF267DD", VA = "0xF267DD")]
		internal int OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A50")]
		[Address(RVA = "0xF267E5", Offset = "0xF267E5", VA = "0xF267E5")]
		internal int AAAPIMDEBNC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A51")]
		[Address(RVA = "0xF267ED", Offset = "0xF267ED", VA = "0xF267ED")]
		internal int NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A52")]
		[Address(RVA = "0xF267F5", Offset = "0xF267F5", VA = "0xF267F5")]
		internal int HOMINNMGGCP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A53")]
		[Address(RVA = "0xF267FD", Offset = "0xF267FD", VA = "0xF267FD")]
		internal int NPOOAICIJBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A54")]
		[Address(RVA = "0xF26805", Offset = "0xF26805", VA = "0xF26805")]
		internal int EGKOOBDEFAF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A55")]
		[Address(RVA = "0xF2680D", Offset = "0xF2680D", VA = "0xF2680D")]
		internal int OGEGPOHLHGG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A56")]
		[Address(RVA = "0xF26815", Offset = "0xF26815", VA = "0xF26815")]
		internal int NFMJPCCPEIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A57")]
		[Address(RVA = "0xF2681D", Offset = "0xF2681D", VA = "0xF2681D")]
		internal int KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000110")]
	[CompilerGenerated]
	private sealed class OBJJFOKGJGB
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC4")]
		internal int OFAEELCGGAL;

		[Token(Token = "0x6002A58")]
		[Address(RVA = "0xDCB433", Offset = "0xDCB433", VA = "0xDCB433")]
		internal int IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A59")]
		[Address(RVA = "0xDCB43B", Offset = "0xDCB43B", VA = "0xDCB43B")]
		internal int BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A5A")]
		[Address(RVA = "0xDCB443", Offset = "0xDCB443", VA = "0xDCB443")]
		internal int ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A5B")]
		[Address(RVA = "0xDCB44B", Offset = "0xDCB44B", VA = "0xDCB44B")]
		internal int KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A5C")]
		[Address(RVA = "0xDCB453", Offset = "0xDCB453", VA = "0xDCB453")]
		internal int PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A5D")]
		[Address(RVA = "0xDCB45B", Offset = "0xDCB45B", VA = "0xDCB45B")]
		internal int PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A5E")]
		[Address(RVA = "0xDCB463", Offset = "0xDCB463", VA = "0xDCB463")]
		internal int DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A5F")]
		[Address(RVA = "0xDCB46B", Offset = "0xDCB46B", VA = "0xDCB46B")]
		internal int DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A60")]
		[Address(RVA = "0xDCB473", Offset = "0xDCB473", VA = "0xDCB473")]
		internal int ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A61")]
		[Address(RVA = "0xDCB47B", Offset = "0xDCB47B", VA = "0xDCB47B")]
		internal int DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A62")]
		[Address(RVA = "0xDCB483", Offset = "0xDCB483", VA = "0xDCB483")]
		public OBJJFOKGJGB()
		{
		}

		[Token(Token = "0x6002A63")]
		[Address(RVA = "0xDCB4A9", Offset = "0xDCB4A9", VA = "0xDCB4A9")]
		internal int OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000111")]
	[CompilerGenerated]
	private sealed class NAOGNDPEDHD
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC5")]
		internal Vector2 JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AC6")]
		internal Vector2 OFAEELCGGAL;

		[Token(Token = "0x6002A64")]
		[Address(RVA = "0xF2A011", Offset = "0xF2A011", VA = "0xF2A011")]
		internal Vector2 HINLHBIIAAO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A65")]
		[Address(RVA = "0xF2A025", Offset = "0xF2A025", VA = "0xF2A025")]
		internal Vector2 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A66")]
		[Address(RVA = "0xF2A039", Offset = "0xF2A039", VA = "0xF2A039")]
		internal Vector2 NIDJOLJHGLI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A67")]
		[Address(RVA = "0xF2A04D", Offset = "0xF2A04D", VA = "0xF2A04D")]
		internal Vector2 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A68")]
		[Address(RVA = "0xF2A061", Offset = "0xF2A061", VA = "0xF2A061")]
		internal Vector2 AFEDNNMNLIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A69")]
		[Address(RVA = "0xF2A075", Offset = "0xF2A075", VA = "0xF2A075")]
		internal Vector2 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A6A")]
		[Address(RVA = "0xF2A089", Offset = "0xF2A089", VA = "0xF2A089")]
		internal Vector2 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A6B")]
		[Address(RVA = "0xF2A09D", Offset = "0xF2A09D", VA = "0xF2A09D")]
		internal Vector2 KECBFKFNNOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A6C")]
		[Address(RVA = "0xF2A0B1", Offset = "0xF2A0B1", VA = "0xF2A0B1")]
		internal Vector2 DFMGCOGLKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A6D")]
		[Address(RVA = "0xF2A0C5", Offset = "0xF2A0C5", VA = "0xF2A0C5")]
		internal Vector2 BJENKCMMKGN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A6E")]
		[Address(RVA = "0xF2A0D9", Offset = "0xF2A0D9", VA = "0xF2A0D9")]
		internal Vector2 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A6F")]
		[Address(RVA = "0xF2A0ED", Offset = "0xF2A0ED", VA = "0xF2A0ED")]
		internal Vector2 KBKKJHOIECF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A70")]
		[Address(RVA = "0xF2A101", Offset = "0xF2A101", VA = "0xF2A101")]
		internal Vector2 CKINDDIECBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A71")]
		[Address(RVA = "0xF2A115", Offset = "0xF2A115", VA = "0xF2A115")]
		internal Vector2 BFOIBGOEMBA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A72")]
		[Address(RVA = "0xF2A129", Offset = "0xF2A129", VA = "0xF2A129")]
		internal Vector2 NKGHGLEMCIM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A73")]
		[Address(RVA = "0xF2A13D", Offset = "0xF2A13D", VA = "0xF2A13D")]
		internal Vector2 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A74")]
		[Address(RVA = "0xF1B3FD", Offset = "0xF1B3FD", VA = "0xF1B3FD")]
		public NAOGNDPEDHD()
		{
		}

		[Token(Token = "0x6002A75")]
		[Address(RVA = "0xF2A151", Offset = "0xF2A151", VA = "0xF2A151")]
		internal Vector2 JFHNGKEDINI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A76")]
		[Address(RVA = "0xF2A165", Offset = "0xF2A165", VA = "0xF2A165")]
		internal Vector2 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A77")]
		[Address(RVA = "0xF2A179", Offset = "0xF2A179", VA = "0xF2A179")]
		internal Vector2 EICHLCIPHDH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A78")]
		[Address(RVA = "0xF2A18D", Offset = "0xF2A18D", VA = "0xF2A18D")]
		internal Vector2 EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A79")]
		[Address(RVA = "0xF2A1A1", Offset = "0xF2A1A1", VA = "0xF2A1A1")]
		internal Vector2 NFMJPCCPEIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A7A")]
		[Address(RVA = "0xF2A1B5", Offset = "0xF2A1B5", VA = "0xF2A1B5")]
		internal Vector2 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A7B")]
		[Address(RVA = "0xF2A1C9", Offset = "0xF2A1C9", VA = "0xF2A1C9")]
		internal Vector2 BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A7C")]
		[Address(RVA = "0xF2A1DD", Offset = "0xF2A1DD", VA = "0xF2A1DD")]
		internal Vector2 BLOJAPPNBLL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A7D")]
		[Address(RVA = "0xF2A1F1", Offset = "0xF2A1F1", VA = "0xF2A1F1")]
		internal Vector2 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A7E")]
		[Address(RVA = "0xF2A205", Offset = "0xF2A205", VA = "0xF2A205")]
		internal Vector2 PLKGMFFPFJJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A7F")]
		[Address(RVA = "0xF2A219", Offset = "0xF2A219", VA = "0xF2A219")]
		internal Vector2 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A80")]
		[Address(RVA = "0xF2A22D", Offset = "0xF2A22D", VA = "0xF2A22D")]
		internal Vector2 INBEOFBBDEI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A81")]
		[Address(RVA = "0xF2A241", Offset = "0xF2A241", VA = "0xF2A241")]
		internal Vector2 KLHMFDIACLC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A82")]
		[Address(RVA = "0xF2A255", Offset = "0xF2A255", VA = "0xF2A255")]
		internal Vector2 MNDDFLBAKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A83")]
		[Address(RVA = "0xF2A269", Offset = "0xF2A269", VA = "0xF2A269")]
		internal Vector2 FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A84")]
		[Address(RVA = "0xF2A27D", Offset = "0xF2A27D", VA = "0xF2A27D")]
		internal Vector2 HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A85")]
		[Address(RVA = "0xF2A291", Offset = "0xF2A291", VA = "0xF2A291")]
		internal Vector2 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A86")]
		[Address(RVA = "0xF2A2A5", Offset = "0xF2A2A5", VA = "0xF2A2A5")]
		internal Vector2 BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A87")]
		[Address(RVA = "0xF2A2B9", Offset = "0xF2A2B9", VA = "0xF2A2B9")]
		internal Vector2 MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A88")]
		[Address(RVA = "0xF2A2CD", Offset = "0xF2A2CD", VA = "0xF2A2CD")]
		internal Vector2 NIKJADPDEHG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A89")]
		[Address(RVA = "0xF2A2E1", Offset = "0xF2A2E1", VA = "0xF2A2E1")]
		internal Vector2 HKMIDFKICDA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A8A")]
		[Address(RVA = "0xF2A2F5", Offset = "0xF2A2F5", VA = "0xF2A2F5")]
		internal Vector2 OKOAONLFBHF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A8B")]
		[Address(RVA = "0xF2A309", Offset = "0xF2A309", VA = "0xF2A309")]
		internal Vector2 ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A8C")]
		[Address(RVA = "0xF2A31D", Offset = "0xF2A31D", VA = "0xF2A31D")]
		internal Vector2 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A8D")]
		[Address(RVA = "0xF2A331", Offset = "0xF2A331", VA = "0xF2A331")]
		internal Vector2 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A8E")]
		[Address(RVA = "0xF2A345", Offset = "0xF2A345", VA = "0xF2A345")]
		internal Vector2 FEIOGKPADFG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A8F")]
		[Address(RVA = "0xF2A359", Offset = "0xF2A359", VA = "0xF2A359")]
		internal Vector2 EGKOOBDEFAF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A90")]
		[Address(RVA = "0xF2A36D", Offset = "0xF2A36D", VA = "0xF2A36D")]
		internal Vector2 GIHHOFKGAJA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A91")]
		[Address(RVA = "0xF2A381", Offset = "0xF2A381", VA = "0xF2A381")]
		internal Vector2 OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A92")]
		[Address(RVA = "0xF2A395", Offset = "0xF2A395", VA = "0xF2A395")]
		internal Vector2 FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A93")]
		[Address(RVA = "0xF2A3A9", Offset = "0xF2A3A9", VA = "0xF2A3A9")]
		internal Vector2 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A94")]
		[Address(RVA = "0xF2A3BD", Offset = "0xF2A3BD", VA = "0xF2A3BD")]
		internal Vector2 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A95")]
		[Address(RVA = "0xF2A3D1", Offset = "0xF2A3D1", VA = "0xF2A3D1")]
		internal Vector2 ENCNGCNODCI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A96")]
		[Address(RVA = "0xF2A3E5", Offset = "0xF2A3E5", VA = "0xF2A3E5")]
		internal Vector2 LECAOOKFPNP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A97")]
		[Address(RVA = "0xF2A3F9", Offset = "0xF2A3F9", VA = "0xF2A3F9")]
		internal Vector2 BCGHABOJFIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A98")]
		[Address(RVA = "0xF2A40D", Offset = "0xF2A40D", VA = "0xF2A40D")]
		internal Vector2 ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A99")]
		[Address(RVA = "0xF2A421", Offset = "0xF2A421", VA = "0xF2A421")]
		internal Vector2 NBEGKMDDBJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A9A")]
		[Address(RVA = "0xF2A435", Offset = "0xF2A435", VA = "0xF2A435")]
		internal Vector2 LAAOMFHNPOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A9B")]
		[Address(RVA = "0xF2A449", Offset = "0xF2A449", VA = "0xF2A449")]
		internal Vector2 MJLHLPOKMII()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A9C")]
		[Address(RVA = "0xF2A45D", Offset = "0xF2A45D", VA = "0xF2A45D")]
		internal Vector2 EPFHCPLEANB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A9D")]
		[Address(RVA = "0xF2A471", Offset = "0xF2A471", VA = "0xF2A471")]
		internal Vector2 GMMPLHOHAIL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A9E")]
		[Address(RVA = "0xF2A485", Offset = "0xF2A485", VA = "0xF2A485")]
		internal Vector2 GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002A9F")]
		[Address(RVA = "0xF2A499", Offset = "0xF2A499", VA = "0xF2A499")]
		internal Vector2 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA0")]
		[Address(RVA = "0xF2A4AD", Offset = "0xF2A4AD", VA = "0xF2A4AD")]
		internal Vector2 AMMEDFAAJPN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA1")]
		[Address(RVA = "0xF2A4C1", Offset = "0xF2A4C1", VA = "0xF2A4C1")]
		internal Vector2 FOPMHJDDFMA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA2")]
		[Address(RVA = "0xF2A4D5", Offset = "0xF2A4D5", VA = "0xF2A4D5")]
		internal Vector2 OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA3")]
		[Address(RVA = "0xF2A4E9", Offset = "0xF2A4E9", VA = "0xF2A4E9")]
		internal Vector2 AOPCOBJJOHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA4")]
		[Address(RVA = "0xF2A4FD", Offset = "0xF2A4FD", VA = "0xF2A4FD")]
		internal Vector2 JJKIOIOMBLD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA5")]
		[Address(RVA = "0xF2A511", Offset = "0xF2A511", VA = "0xF2A511")]
		internal Vector2 HOMINNMGGCP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA6")]
		[Address(RVA = "0xF2A525", Offset = "0xF2A525", VA = "0xF2A525")]
		internal Vector2 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA7")]
		[Address(RVA = "0xF2A539", Offset = "0xF2A539", VA = "0xF2A539")]
		internal Vector2 FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA8")]
		[Address(RVA = "0xF2A54D", Offset = "0xF2A54D", VA = "0xF2A54D")]
		internal Vector2 KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AA9")]
		[Address(RVA = "0xF2A561", Offset = "0xF2A561", VA = "0xF2A561")]
		internal Vector2 DKMFNCNJKAN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AAA")]
		[Address(RVA = "0xF2A575", Offset = "0xF2A575", VA = "0xF2A575")]
		internal Vector2 KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AAB")]
		[Address(RVA = "0xF2A589", Offset = "0xF2A589", VA = "0xF2A589")]
		internal Vector2 OECKIMGKNJD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AAC")]
		[Address(RVA = "0xF2A59D", Offset = "0xF2A59D", VA = "0xF2A59D")]
		internal Vector2 CPEINLFOEIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AAD")]
		[Address(RVA = "0xF2A5B1", Offset = "0xF2A5B1", VA = "0xF2A5B1")]
		internal Vector2 PNACIIMFEMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000112")]
	[CompilerGenerated]
	private sealed class JDOBDAIHBDI
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC7")]
		internal Vector2 OFAEELCGGAL;

		[Token(Token = "0x6002AAE")]
		[Address(RVA = "0xF28A05", Offset = "0xF28A05", VA = "0xF28A05")]
		internal Vector2 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AAF")]
		[Address(RVA = "0xF28A19", Offset = "0xF28A19", VA = "0xF28A19")]
		internal Vector2 MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB0")]
		[Address(RVA = "0xF28A2D", Offset = "0xF28A2D", VA = "0xF28A2D")]
		internal Vector2 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB1")]
		[Address(RVA = "0xF28A41", Offset = "0xF28A41", VA = "0xF28A41")]
		internal Vector2 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB2")]
		[Address(RVA = "0xF28A55", Offset = "0xF28A55", VA = "0xF28A55")]
		internal Vector2 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB3")]
		[Address(RVA = "0xF28A69", Offset = "0xF28A69", VA = "0xF28A69")]
		internal Vector2 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB4")]
		[Address(RVA = "0xF28A7D", Offset = "0xF28A7D", VA = "0xF28A7D")]
		internal Vector2 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB5")]
		[Address(RVA = "0xF28A91", Offset = "0xF28A91", VA = "0xF28A91")]
		internal Vector2 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB6")]
		[Address(RVA = "0xF28AA5", Offset = "0xF28AA5", VA = "0xF28AA5")]
		internal Vector2 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB7")]
		[Address(RVA = "0xF28AB9", Offset = "0xF28AB9", VA = "0xF28AB9")]
		internal Vector2 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB8")]
		[Address(RVA = "0xF28ACD", Offset = "0xF28ACD", VA = "0xF28ACD")]
		internal Vector2 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AB9")]
		[Address(RVA = "0xF28AE1", Offset = "0xF28AE1", VA = "0xF28AE1")]
		internal Vector2 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ABA")]
		[Address(RVA = "0xF28AF5", Offset = "0xF28AF5", VA = "0xF28AF5")]
		internal Vector2 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ABB")]
		[Address(RVA = "0xF28B09", Offset = "0xF28B09", VA = "0xF28B09")]
		internal Vector2 DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ABC")]
		[Address(RVA = "0xF28B1D", Offset = "0xF28B1D", VA = "0xF28B1D")]
		internal Vector2 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ABD")]
		[Address(RVA = "0xF28B31", Offset = "0xF28B31", VA = "0xF28B31")]
		internal Vector2 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ABE")]
		[Address(RVA = "0xF28B45", Offset = "0xF28B45", VA = "0xF28B45")]
		internal Vector2 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ABF")]
		[Address(RVA = "0xF28B59", Offset = "0xF28B59", VA = "0xF28B59")]
		internal Vector2 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC0")]
		[Address(RVA = "0xF28B6D", Offset = "0xF28B6D", VA = "0xF28B6D")]
		internal Vector2 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC1")]
		[Address(RVA = "0xF28B81", Offset = "0xF28B81", VA = "0xF28B81")]
		internal Vector2 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC2")]
		[Address(RVA = "0xF28B95", Offset = "0xF28B95", VA = "0xF28B95")]
		internal Vector2 EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC3")]
		[Address(RVA = "0xF28BA9", Offset = "0xF28BA9", VA = "0xF28BA9")]
		internal Vector2 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC4")]
		[Address(RVA = "0xF28BBD", Offset = "0xF28BBD", VA = "0xF28BBD")]
		internal Vector2 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC5")]
		[Address(RVA = "0xF19F07", Offset = "0xF19F07", VA = "0xF19F07")]
		public JDOBDAIHBDI()
		{
		}

		[Token(Token = "0x6002AC6")]
		[Address(RVA = "0xF28BD1", Offset = "0xF28BD1", VA = "0xF28BD1")]
		internal Vector2 ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC7")]
		[Address(RVA = "0xF28BE5", Offset = "0xF28BE5", VA = "0xF28BE5")]
		internal Vector2 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC8")]
		[Address(RVA = "0xF28BF9", Offset = "0xF28BF9", VA = "0xF28BF9")]
		internal Vector2 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AC9")]
		[Address(RVA = "0xF28C0D", Offset = "0xF28C0D", VA = "0xF28C0D")]
		internal Vector2 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ACA")]
		[Address(RVA = "0xF28C21", Offset = "0xF28C21", VA = "0xF28C21")]
		internal Vector2 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ACB")]
		[Address(RVA = "0xF28C35", Offset = "0xF28C35", VA = "0xF28C35")]
		internal Vector2 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ACC")]
		[Address(RVA = "0xF28C49", Offset = "0xF28C49", VA = "0xF28C49")]
		internal Vector2 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000113")]
	[CompilerGenerated]
	private sealed class IFOCMGJLCEN
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC8")]
		internal Vector2 JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AC9")]
		internal Vector2 OFAEELCGGAL;

		[Token(Token = "0x6002ACD")]
		[Address(RVA = "0xF27731", Offset = "0xF27731", VA = "0xF27731")]
		internal Vector2 OINAGPBMNIM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ACE")]
		[Address(RVA = "0xF27745", Offset = "0xF27745", VA = "0xF27745")]
		internal Vector2 ABKNBCHFNIG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ACF")]
		[Address(RVA = "0xF27759", Offset = "0xF27759", VA = "0xF27759")]
		internal Vector2 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD0")]
		[Address(RVA = "0xF2776D", Offset = "0xF2776D", VA = "0xF2776D")]
		internal Vector2 OPKLJOEFMEH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD1")]
		[Address(RVA = "0xF27781", Offset = "0xF27781", VA = "0xF27781")]
		internal Vector2 NPOOAICIJBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD2")]
		[Address(RVA = "0xF27795", Offset = "0xF27795", VA = "0xF27795")]
		internal Vector2 KBKKJHOIECF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD3")]
		[Address(RVA = "0xF277A9", Offset = "0xF277A9", VA = "0xF277A9")]
		internal Vector2 NKGHGLEMCIM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD4")]
		[Address(RVA = "0xF277BD", Offset = "0xF277BD", VA = "0xF277BD")]
		internal Vector2 BEHDIMMDABN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD5")]
		[Address(RVA = "0xF277D1", Offset = "0xF277D1", VA = "0xF277D1")]
		internal Vector2 MHEENKPEICI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD6")]
		[Address(RVA = "0xF277E5", Offset = "0xF277E5", VA = "0xF277E5")]
		internal Vector2 HMFNCNPIOBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD7")]
		[Address(RVA = "0xF277F9", Offset = "0xF277F9", VA = "0xF277F9")]
		internal Vector2 AEAHDLJIOOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD8")]
		[Address(RVA = "0xF2780D", Offset = "0xF2780D", VA = "0xF2780D")]
		internal Vector2 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AD9")]
		[Address(RVA = "0xF27821", Offset = "0xF27821", VA = "0xF27821")]
		internal Vector2 DMNDLGGHKAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ADA")]
		[Address(RVA = "0xF27835", Offset = "0xF27835", VA = "0xF27835")]
		internal Vector2 INBEOFBBDEI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ADB")]
		[Address(RVA = "0xF27849", Offset = "0xF27849", VA = "0xF27849")]
		internal Vector2 FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ADC")]
		[Address(RVA = "0xF2785D", Offset = "0xF2785D", VA = "0xF2785D")]
		internal Vector2 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ADD")]
		[Address(RVA = "0xF27871", Offset = "0xF27871", VA = "0xF27871")]
		internal Vector2 NIKJADPDEHG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ADE")]
		[Address(RVA = "0xF27885", Offset = "0xF27885", VA = "0xF27885")]
		internal Vector2 GLKKMCKODOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002ADF")]
		[Address(RVA = "0xF27899", Offset = "0xF27899", VA = "0xF27899")]
		internal Vector2 JJKIOIOMBLD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE0")]
		[Address(RVA = "0xF278AD", Offset = "0xF278AD", VA = "0xF278AD")]
		internal Vector2 OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE1")]
		[Address(RVA = "0xF22A3B", Offset = "0xF22A3B", VA = "0xF22A3B")]
		public IFOCMGJLCEN()
		{
		}

		[Token(Token = "0x6002AE2")]
		[Address(RVA = "0xF278C1", Offset = "0xF278C1", VA = "0xF278C1")]
		internal Vector2 HOMINNMGGCP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE3")]
		[Address(RVA = "0xF278D5", Offset = "0xF278D5", VA = "0xF278D5")]
		internal Vector2 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE4")]
		[Address(RVA = "0xF278E9", Offset = "0xF278E9", VA = "0xF278E9")]
		internal Vector2 KECBFKFNNOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE5")]
		[Address(RVA = "0xF278FD", Offset = "0xF278FD", VA = "0xF278FD")]
		internal Vector2 DOMGJOAIICL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE6")]
		[Address(RVA = "0xF27911", Offset = "0xF27911", VA = "0xF27911")]
		internal Vector2 EICHLCIPHDH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE7")]
		[Address(RVA = "0xF27925", Offset = "0xF27925", VA = "0xF27925")]
		internal Vector2 ENCNGCNODCI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE8")]
		[Address(RVA = "0xF27939", Offset = "0xF27939", VA = "0xF27939")]
		internal Vector2 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AE9")]
		[Address(RVA = "0xF2794D", Offset = "0xF2794D", VA = "0xF2794D")]
		internal Vector2 BLOJAPPNBLL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AEA")]
		[Address(RVA = "0xF27961", Offset = "0xF27961", VA = "0xF27961")]
		internal Vector2 PPDHEEHPFCC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AEB")]
		[Address(RVA = "0xF27975", Offset = "0xF27975", VA = "0xF27975")]
		internal Vector2 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AEC")]
		[Address(RVA = "0xF27989", Offset = "0xF27989", VA = "0xF27989")]
		internal Vector2 DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AED")]
		[Address(RVA = "0xF2799D", Offset = "0xF2799D", VA = "0xF2799D")]
		internal Vector2 IJDBGPLAJNN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AEE")]
		[Address(RVA = "0xF279B1", Offset = "0xF279B1", VA = "0xF279B1")]
		internal Vector2 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AEF")]
		[Address(RVA = "0xF279C5", Offset = "0xF279C5", VA = "0xF279C5")]
		internal Vector2 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF0")]
		[Address(RVA = "0xF279D9", Offset = "0xF279D9", VA = "0xF279D9")]
		internal Vector2 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF1")]
		[Address(RVA = "0xF279ED", Offset = "0xF279ED", VA = "0xF279ED")]
		internal Vector2 MPIDOMPBOCA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF2")]
		[Address(RVA = "0xF27A01", Offset = "0xF27A01", VA = "0xF27A01")]
		internal Vector2 DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF3")]
		[Address(RVA = "0xF27A15", Offset = "0xF27A15", VA = "0xF27A15")]
		internal Vector2 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF4")]
		[Address(RVA = "0xF27A29", Offset = "0xF27A29", VA = "0xF27A29")]
		internal Vector2 ALOOPBIOMHL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF5")]
		[Address(RVA = "0xF27A3D", Offset = "0xF27A3D", VA = "0xF27A3D")]
		internal Vector2 BCGHABOJFIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF6")]
		[Address(RVA = "0xF27A51", Offset = "0xF27A51", VA = "0xF27A51")]
		internal Vector2 HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF7")]
		[Address(RVA = "0xF27A65", Offset = "0xF27A65", VA = "0xF27A65")]
		internal Vector2 CCMHBAKDJNJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF8")]
		[Address(RVA = "0xF27A79", Offset = "0xF27A79", VA = "0xF27A79")]
		internal Vector2 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AF9")]
		[Address(RVA = "0xF27A8D", Offset = "0xF27A8D", VA = "0xF27A8D")]
		internal Vector2 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AFA")]
		[Address(RVA = "0xF27AA1", Offset = "0xF27AA1", VA = "0xF27AA1")]
		internal Vector2 FFINNHILIHD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AFB")]
		[Address(RVA = "0xF27AB5", Offset = "0xF27AB5", VA = "0xF27AB5")]
		internal Vector2 GMMPLHOHAIL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AFC")]
		[Address(RVA = "0xF27AC9", Offset = "0xF27AC9", VA = "0xF27AC9")]
		internal Vector2 NPNKPKAALBE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AFD")]
		[Address(RVA = "0xF27ADD", Offset = "0xF27ADD", VA = "0xF27ADD")]
		internal Vector2 DBHFJKBCGOH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AFE")]
		[Address(RVA = "0xF27AF1", Offset = "0xF27AF1", VA = "0xF27AF1")]
		internal Vector2 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002AFF")]
		[Address(RVA = "0xF27B05", Offset = "0xF27B05", VA = "0xF27B05")]
		internal Vector2 BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B00")]
		[Address(RVA = "0xF27B19", Offset = "0xF27B19", VA = "0xF27B19")]
		internal Vector2 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B01")]
		[Address(RVA = "0xF27B2D", Offset = "0xF27B2D", VA = "0xF27B2D")]
		internal Vector2 DEICIIFEBFE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B02")]
		[Address(RVA = "0xF27B41", Offset = "0xF27B41", VA = "0xF27B41")]
		internal Vector2 PNACIIMFEMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B03")]
		[Address(RVA = "0xF27B55", Offset = "0xF27B55", VA = "0xF27B55")]
		internal Vector2 OEDDCHDBNGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B04")]
		[Address(RVA = "0xF27B69", Offset = "0xF27B69", VA = "0xF27B69")]
		internal Vector2 HKMIDFKICDA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B05")]
		[Address(RVA = "0xF27B7D", Offset = "0xF27B7D", VA = "0xF27B7D")]
		internal Vector2 CPEINLFOEIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B06")]
		[Address(RVA = "0xF27B91", Offset = "0xF27B91", VA = "0xF27B91")]
		internal Vector2 CJGDIEJDKBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B07")]
		[Address(RVA = "0xF27BA5", Offset = "0xF27BA5", VA = "0xF27BA5")]
		internal Vector2 MFJCHBHDJGK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B08")]
		[Address(RVA = "0xF27BB9", Offset = "0xF27BB9", VA = "0xF27BB9")]
		internal Vector2 NFMJPCCPEIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B09")]
		[Address(RVA = "0xF27BCD", Offset = "0xF27BCD", VA = "0xF27BCD")]
		internal Vector2 HINLHBIIAAO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B0A")]
		[Address(RVA = "0xF27BE1", Offset = "0xF27BE1", VA = "0xF27BE1")]
		internal Vector2 FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B0B")]
		[Address(RVA = "0xF27BF5", Offset = "0xF27BF5", VA = "0xF27BF5")]
		internal Vector2 OAIFKAMJLPG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B0C")]
		[Address(RVA = "0xF27C09", Offset = "0xF27C09", VA = "0xF27C09")]
		internal Vector2 BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B0D")]
		[Address(RVA = "0xF27C1D", Offset = "0xF27C1D", VA = "0xF27C1D")]
		internal Vector2 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B0E")]
		[Address(RVA = "0xF27C31", Offset = "0xF27C31", VA = "0xF27C31")]
		internal Vector2 HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B0F")]
		[Address(RVA = "0xF27C45", Offset = "0xF27C45", VA = "0xF27C45")]
		internal Vector2 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B10")]
		[Address(RVA = "0xF27C59", Offset = "0xF27C59", VA = "0xF27C59")]
		internal Vector2 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B11")]
		[Address(RVA = "0xF27C6D", Offset = "0xF27C6D", VA = "0xF27C6D")]
		internal Vector2 MNMBIMCCDHH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B12")]
		[Address(RVA = "0xF27C81", Offset = "0xF27C81", VA = "0xF27C81")]
		internal Vector2 MBHMODNLPJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B13")]
		[Address(RVA = "0xF27C95", Offset = "0xF27C95", VA = "0xF27C95")]
		internal Vector2 FIIFJKDFBAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B14")]
		[Address(RVA = "0xF27CA9", Offset = "0xF27CA9", VA = "0xF27CA9")]
		internal Vector2 MJLHLPOKMII()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B15")]
		[Address(RVA = "0xF27CBD", Offset = "0xF27CBD", VA = "0xF27CBD")]
		internal Vector2 FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B16")]
		[Address(RVA = "0xF27CD1", Offset = "0xF27CD1", VA = "0xF27CD1")]
		internal Vector2 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B17")]
		[Address(RVA = "0xF27CE5", Offset = "0xF27CE5", VA = "0xF27CE5")]
		internal Vector2 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B18")]
		[Address(RVA = "0xF27CF9", Offset = "0xF27CF9", VA = "0xF27CF9")]
		internal Vector2 KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B19")]
		[Address(RVA = "0xF27D0D", Offset = "0xF27D0D", VA = "0xF27D0D")]
		internal Vector2 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B1A")]
		[Address(RVA = "0xF27D21", Offset = "0xF27D21", VA = "0xF27D21")]
		internal Vector2 MPLAMLINEHG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B1B")]
		[Address(RVA = "0xF27D35", Offset = "0xF27D35", VA = "0xF27D35")]
		internal Vector2 GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B1C")]
		[Address(RVA = "0xF27D49", Offset = "0xF27D49", VA = "0xF27D49")]
		internal Vector2 HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B1D")]
		[Address(RVA = "0xF27D5D", Offset = "0xF27D5D", VA = "0xF27D5D")]
		internal Vector2 AFEDNNMNLIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000114")]
	[CompilerGenerated]
	private sealed class GBMFIDDDOAG
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ACA")]
		internal Vector2 OFAEELCGGAL;

		[Token(Token = "0x6002B1E")]
		[Address(RVA = "0xF26825", Offset = "0xF26825", VA = "0xF26825")]
		internal Vector2 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B1F")]
		[Address(RVA = "0xF26839", Offset = "0xF26839", VA = "0xF26839")]
		internal Vector2 GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B20")]
		[Address(RVA = "0xF2684D", Offset = "0xF2684D", VA = "0xF2684D")]
		internal Vector2 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B21")]
		[Address(RVA = "0xF26861", Offset = "0xF26861", VA = "0xF26861")]
		internal Vector2 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B22")]
		[Address(RVA = "0xF26875", Offset = "0xF26875", VA = "0xF26875")]
		internal Vector2 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B23")]
		[Address(RVA = "0xF26889", Offset = "0xF26889", VA = "0xF26889")]
		internal Vector2 ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B24")]
		[Address(RVA = "0xF2689D", Offset = "0xF2689D", VA = "0xF2689D")]
		internal Vector2 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B25")]
		[Address(RVA = "0xF268B1", Offset = "0xF268B1", VA = "0xF268B1")]
		internal Vector2 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B26")]
		[Address(RVA = "0xF268C5", Offset = "0xF268C5", VA = "0xF268C5")]
		internal Vector2 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B27")]
		[Address(RVA = "0xF268D9", Offset = "0xF268D9", VA = "0xF268D9")]
		internal Vector2 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B28")]
		[Address(RVA = "0xF268ED", Offset = "0xF268ED", VA = "0xF268ED")]
		internal Vector2 FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B29")]
		[Address(RVA = "0xF26901", Offset = "0xF26901", VA = "0xF26901")]
		internal Vector2 GIOAOOHBHEO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B2A")]
		[Address(RVA = "0xF26915", Offset = "0xF26915", VA = "0xF26915")]
		internal Vector2 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B2B")]
		[Address(RVA = "0xF26929", Offset = "0xF26929", VA = "0xF26929")]
		internal Vector2 BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B2C")]
		[Address(RVA = "0xF2693D", Offset = "0xF2693D", VA = "0xF2693D")]
		internal Vector2 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B2D")]
		[Address(RVA = "0xF26951", Offset = "0xF26951", VA = "0xF26951")]
		internal Vector2 DJIJOINGDPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B2E")]
		[Address(RVA = "0xF26965", Offset = "0xF26965", VA = "0xF26965")]
		internal Vector2 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B2F")]
		[Address(RVA = "0xF26979", Offset = "0xF26979", VA = "0xF26979")]
		internal Vector2 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B30")]
		[Address(RVA = "0xF2698D", Offset = "0xF2698D", VA = "0xF2698D")]
		internal Vector2 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B31")]
		[Address(RVA = "0xF269A1", Offset = "0xF269A1", VA = "0xF269A1")]
		internal Vector2 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B32")]
		[Address(RVA = "0xF269B5", Offset = "0xF269B5", VA = "0xF269B5")]
		internal Vector2 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B33")]
		[Address(RVA = "0xF269C9", Offset = "0xF269C9", VA = "0xF269C9")]
		internal Vector2 MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B34")]
		[Address(RVA = "0xF269DD", Offset = "0xF269DD", VA = "0xF269DD")]
		internal Vector2 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B35")]
		[Address(RVA = "0xF269F1", Offset = "0xF269F1", VA = "0xF269F1")]
		internal Vector2 OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B36")]
		[Address(RVA = "0xF26A05", Offset = "0xF26A05", VA = "0xF26A05")]
		internal Vector2 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B37")]
		[Address(RVA = "0xF26A19", Offset = "0xF26A19", VA = "0xF26A19")]
		internal Vector2 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B38")]
		[Address(RVA = "0xF26A2D", Offset = "0xF26A2D", VA = "0xF26A2D")]
		internal Vector2 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B39")]
		[Address(RVA = "0xF26A41", Offset = "0xF26A41", VA = "0xF26A41")]
		internal Vector2 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B3A")]
		[Address(RVA = "0xF26A55", Offset = "0xF26A55", VA = "0xF26A55")]
		internal Vector2 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B3B")]
		[Address(RVA = "0xF26A69", Offset = "0xF26A69", VA = "0xF26A69")]
		internal Vector2 ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B3C")]
		[Address(RVA = "0xF26A7D", Offset = "0xF26A7D", VA = "0xF26A7D")]
		internal Vector2 DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B3D")]
		[Address(RVA = "0xF26A91", Offset = "0xF26A91", VA = "0xF26A91")]
		internal Vector2 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B3E")]
		[Address(RVA = "0xF26AA5", Offset = "0xF26AA5", VA = "0xF26AA5")]
		internal Vector2 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B3F")]
		[Address(RVA = "0xF26AB9", Offset = "0xF26AB9", VA = "0xF26AB9")]
		internal Vector2 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B40")]
		[Address(RVA = "0xF26ACD", Offset = "0xF26ACD", VA = "0xF26ACD")]
		internal Vector2 EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B41")]
		[Address(RVA = "0xF26AE1", Offset = "0xF26AE1", VA = "0xF26AE1")]
		internal Vector2 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B42")]
		[Address(RVA = "0xF197E7", Offset = "0xF197E7", VA = "0xF197E7")]
		public GBMFIDDDOAG()
		{
		}

		[Token(Token = "0x6002B43")]
		[Address(RVA = "0xF26AF5", Offset = "0xF26AF5", VA = "0xF26AF5")]
		internal Vector2 PABHHKOHPHI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B44")]
		[Address(RVA = "0xF26B09", Offset = "0xF26B09", VA = "0xF26B09")]
		internal Vector2 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B45")]
		[Address(RVA = "0xF26B1D", Offset = "0xF26B1D", VA = "0xF26B1D")]
		internal Vector2 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B46")]
		[Address(RVA = "0xF26B31", Offset = "0xF26B31", VA = "0xF26B31")]
		internal Vector2 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B47")]
		[Address(RVA = "0xF26B45", Offset = "0xF26B45", VA = "0xF26B45")]
		internal Vector2 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B48")]
		[Address(RVA = "0xF26B59", Offset = "0xF26B59", VA = "0xF26B59")]
		internal Vector2 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B49")]
		[Address(RVA = "0xF26B6D", Offset = "0xF26B6D", VA = "0xF26B6D")]
		internal Vector2 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B4A")]
		[Address(RVA = "0xF26B81", Offset = "0xF26B81", VA = "0xF26B81")]
		internal Vector2 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B4B")]
		[Address(RVA = "0xF26B95", Offset = "0xF26B95", VA = "0xF26B95")]
		internal Vector2 MBHMODNLPJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B4C")]
		[Address(RVA = "0xF26BA9", Offset = "0xF26BA9", VA = "0xF26BA9")]
		internal Vector2 MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B4D")]
		[Address(RVA = "0xF26BBD", Offset = "0xF26BBD", VA = "0xF26BBD")]
		internal Vector2 KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B4E")]
		[Address(RVA = "0xF26BD1", Offset = "0xF26BD1", VA = "0xF26BD1")]
		internal Vector2 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B4F")]
		[Address(RVA = "0xF26BE5", Offset = "0xF26BE5", VA = "0xF26BE5")]
		internal Vector2 KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B50")]
		[Address(RVA = "0xF26BF9", Offset = "0xF26BF9", VA = "0xF26BF9")]
		internal Vector2 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B51")]
		[Address(RVA = "0xF26C0D", Offset = "0xF26C0D", VA = "0xF26C0D")]
		internal Vector2 DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B52")]
		[Address(RVA = "0xF26C21", Offset = "0xF26C21", VA = "0xF26C21")]
		internal Vector2 ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000115")]
	[CompilerGenerated]
	private sealed class MNGNMOFNDBN
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ACB")]
		internal Vector3 JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000ACC")]
		internal Vector3 OFAEELCGGAL;

		[Token(Token = "0x6002B53")]
		[Address(RVA = "0xF299DF", Offset = "0xF299DF", VA = "0xF299DF")]
		internal Vector3 KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B54")]
		[Address(RVA = "0xF299F9", Offset = "0xF299F9", VA = "0xF299F9")]
		internal Vector3 GNGCEJJGOCK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B55")]
		[Address(RVA = "0xF186D5", Offset = "0xF186D5", VA = "0xF186D5")]
		public MNGNMOFNDBN()
		{
		}

		[Token(Token = "0x6002B56")]
		[Address(RVA = "0xF29A13", Offset = "0xF29A13", VA = "0xF29A13")]
		internal Vector3 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B57")]
		[Address(RVA = "0xF29A2D", Offset = "0xF29A2D", VA = "0xF29A2D")]
		internal Vector3 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B58")]
		[Address(RVA = "0xF29A47", Offset = "0xF29A47", VA = "0xF29A47")]
		internal Vector3 PLKGMFFPFJJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B59")]
		[Address(RVA = "0xF29A61", Offset = "0xF29A61", VA = "0xF29A61")]
		internal Vector3 HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B5A")]
		[Address(RVA = "0xF29A7B", Offset = "0xF29A7B", VA = "0xF29A7B")]
		internal Vector3 FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B5B")]
		[Address(RVA = "0xF29A95", Offset = "0xF29A95", VA = "0xF29A95")]
		internal Vector3 HMFNCNPIOBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B5C")]
		[Address(RVA = "0xF29AAF", Offset = "0xF29AAF", VA = "0xF29AAF")]
		internal Vector3 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B5D")]
		[Address(RVA = "0xF29AC9", Offset = "0xF29AC9", VA = "0xF29AC9")]
		internal Vector3 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B5E")]
		[Address(RVA = "0xF29AE3", Offset = "0xF29AE3", VA = "0xF29AE3")]
		internal Vector3 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B5F")]
		[Address(RVA = "0xF29AFD", Offset = "0xF29AFD", VA = "0xF29AFD")]
		internal Vector3 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B60")]
		[Address(RVA = "0xF29B17", Offset = "0xF29B17", VA = "0xF29B17")]
		internal Vector3 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B61")]
		[Address(RVA = "0xF29B31", Offset = "0xF29B31", VA = "0xF29B31")]
		internal Vector3 OGEAHAAHACF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B62")]
		[Address(RVA = "0xF29B4B", Offset = "0xF29B4B", VA = "0xF29B4B")]
		internal Vector3 PNACIIMFEMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B63")]
		[Address(RVA = "0xF29B65", Offset = "0xF29B65", VA = "0xF29B65")]
		internal Vector3 EBNHDNFCNJL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B64")]
		[Address(RVA = "0xF29B7F", Offset = "0xF29B7F", VA = "0xF29B7F")]
		internal Vector3 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B65")]
		[Address(RVA = "0xF29B99", Offset = "0xF29B99", VA = "0xF29B99")]
		internal Vector3 HDDPNPNKMHH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B66")]
		[Address(RVA = "0xF29BB3", Offset = "0xF29BB3", VA = "0xF29BB3")]
		internal Vector3 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B67")]
		[Address(RVA = "0xF29BCD", Offset = "0xF29BCD", VA = "0xF29BCD")]
		internal Vector3 EGKOOBDEFAF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B68")]
		[Address(RVA = "0xF29BE7", Offset = "0xF29BE7", VA = "0xF29BE7")]
		internal Vector3 NBEGKMDDBJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B69")]
		[Address(RVA = "0xF29C01", Offset = "0xF29C01", VA = "0xF29C01")]
		internal Vector3 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B6A")]
		[Address(RVA = "0xF29C1B", Offset = "0xF29C1B", VA = "0xF29C1B")]
		internal Vector3 GIOAOOHBHEO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B6B")]
		[Address(RVA = "0xF29C35", Offset = "0xF29C35", VA = "0xF29C35")]
		internal Vector3 AOPCOBJJOHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B6C")]
		[Address(RVA = "0xF29C4F", Offset = "0xF29C4F", VA = "0xF29C4F")]
		internal Vector3 BEHDIMMDABN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B6D")]
		[Address(RVA = "0xF29C69", Offset = "0xF29C69", VA = "0xF29C69")]
		internal Vector3 EICHLCIPHDH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B6E")]
		[Address(RVA = "0xF29C83", Offset = "0xF29C83", VA = "0xF29C83")]
		internal Vector3 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B6F")]
		[Address(RVA = "0xF29C9D", Offset = "0xF29C9D", VA = "0xF29C9D")]
		internal Vector3 GEJFKDMKKFA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B70")]
		[Address(RVA = "0xF29CB7", Offset = "0xF29CB7", VA = "0xF29CB7")]
		internal Vector3 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B71")]
		[Address(RVA = "0xF29CD1", Offset = "0xF29CD1", VA = "0xF29CD1")]
		internal Vector3 FIIFJKDFBAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B72")]
		[Address(RVA = "0xF29CEB", Offset = "0xF29CEB", VA = "0xF29CEB")]
		internal Vector3 OEDDCHDBNGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B73")]
		[Address(RVA = "0xF29D05", Offset = "0xF29D05", VA = "0xF29D05")]
		internal Vector3 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B74")]
		[Address(RVA = "0xF29D1F", Offset = "0xF29D1F", VA = "0xF29D1F")]
		internal Vector3 OGEGPOHLHGG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B75")]
		[Address(RVA = "0xF29D39", Offset = "0xF29D39", VA = "0xF29D39")]
		internal Vector3 GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B76")]
		[Address(RVA = "0xF29D53", Offset = "0xF29D53", VA = "0xF29D53")]
		internal Vector3 LAAOMFHNPOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B77")]
		[Address(RVA = "0xF29D6D", Offset = "0xF29D6D", VA = "0xF29D6D")]
		internal Vector3 ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B78")]
		[Address(RVA = "0xF29D87", Offset = "0xF29D87", VA = "0xF29D87")]
		internal Vector3 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B79")]
		[Address(RVA = "0xF29DA1", Offset = "0xF29DA1", VA = "0xF29DA1")]
		internal Vector3 GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B7A")]
		[Address(RVA = "0xF29DBB", Offset = "0xF29DBB", VA = "0xF29DBB")]
		internal Vector3 MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B7B")]
		[Address(RVA = "0xF29DD5", Offset = "0xF29DD5", VA = "0xF29DD5")]
		internal Vector3 FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B7C")]
		[Address(RVA = "0xF29DEF", Offset = "0xF29DEF", VA = "0xF29DEF")]
		internal Vector3 BJENKCMMKGN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B7D")]
		[Address(RVA = "0xF29E09", Offset = "0xF29E09", VA = "0xF29E09")]
		internal Vector3 NPOOAICIJBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B7E")]
		[Address(RVA = "0xF29E23", Offset = "0xF29E23", VA = "0xF29E23")]
		internal Vector3 AFEDNNMNLIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B7F")]
		[Address(RVA = "0xF29E3D", Offset = "0xF29E3D", VA = "0xF29E3D")]
		internal Vector3 HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B80")]
		[Address(RVA = "0xF29E57", Offset = "0xF29E57", VA = "0xF29E57")]
		internal Vector3 ABKNBCHFNIG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B81")]
		[Address(RVA = "0xF29E71", Offset = "0xF29E71", VA = "0xF29E71")]
		internal Vector3 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B82")]
		[Address(RVA = "0xF29E8B", Offset = "0xF29E8B", VA = "0xF29E8B")]
		internal Vector3 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B83")]
		[Address(RVA = "0xF29EA5", Offset = "0xF29EA5", VA = "0xF29EA5")]
		internal Vector3 JBIGEHDPFKD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B84")]
		[Address(RVA = "0xF29EBF", Offset = "0xF29EBF", VA = "0xF29EBF")]
		internal Vector3 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B85")]
		[Address(RVA = "0xF29ED9", Offset = "0xF29ED9", VA = "0xF29ED9")]
		internal Vector3 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B86")]
		[Address(RVA = "0xF29EF3", Offset = "0xF29EF3", VA = "0xF29EF3")]
		internal Vector3 LDHDCJLGIGP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B87")]
		[Address(RVA = "0xF29F0D", Offset = "0xF29F0D", VA = "0xF29F0D")]
		internal Vector3 ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B88")]
		[Address(RVA = "0xF29F27", Offset = "0xF29F27", VA = "0xF29F27")]
		internal Vector3 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B89")]
		[Address(RVA = "0xF29F41", Offset = "0xF29F41", VA = "0xF29F41")]
		internal Vector3 CNEHOJHMAAB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B8A")]
		[Address(RVA = "0xF29F5B", Offset = "0xF29F5B", VA = "0xF29F5B")]
		internal Vector3 AAAPIMDEBNC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B8B")]
		[Address(RVA = "0xF29F75", Offset = "0xF29F75", VA = "0xF29F75")]
		internal Vector3 ALOOPBIOMHL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B8C")]
		[Address(RVA = "0xF29F8F", Offset = "0xF29F8F", VA = "0xF29F8F")]
		internal Vector3 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B8D")]
		[Address(RVA = "0xF29FA9", Offset = "0xF29FA9", VA = "0xF29FA9")]
		internal Vector3 HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B8E")]
		[Address(RVA = "0xF29FC3", Offset = "0xF29FC3", VA = "0xF29FC3")]
		internal Vector3 OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B8F")]
		[Address(RVA = "0xF29FDD", Offset = "0xF29FDD", VA = "0xF29FDD")]
		internal Vector3 OAHNPJIOIIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B90")]
		[Address(RVA = "0xF29FF7", Offset = "0xF29FF7", VA = "0xF29FF7")]
		internal Vector3 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000116")]
	[CompilerGenerated]
	private sealed class CJBDMJBBFFM
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ACD")]
		internal Vector3 OFAEELCGGAL;

		[Token(Token = "0x6002B91")]
		[Address(RVA = "0xF2560B", Offset = "0xF2560B", VA = "0xF2560B")]
		internal Vector3 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B92")]
		[Address(RVA = "0xF25625", Offset = "0xF25625", VA = "0xF25625")]
		internal Vector3 FEIOGKPADFG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B93")]
		[Address(RVA = "0xF2563F", Offset = "0xF2563F", VA = "0xF2563F")]
		internal Vector3 DJIJOINGDPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B94")]
		[Address(RVA = "0xF25659", Offset = "0xF25659", VA = "0xF25659")]
		internal Vector3 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B95")]
		[Address(RVA = "0xF25673", Offset = "0xF25673", VA = "0xF25673")]
		internal Vector3 ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B96")]
		[Address(RVA = "0xF2568D", Offset = "0xF2568D", VA = "0xF2568D")]
		internal Vector3 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B97")]
		[Address(RVA = "0xF256A7", Offset = "0xF256A7", VA = "0xF256A7")]
		internal Vector3 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B98")]
		[Address(RVA = "0xF256C1", Offset = "0xF256C1", VA = "0xF256C1")]
		internal Vector3 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B99")]
		[Address(RVA = "0xF256DB", Offset = "0xF256DB", VA = "0xF256DB")]
		internal Vector3 BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B9A")]
		[Address(RVA = "0xF256F5", Offset = "0xF256F5", VA = "0xF256F5")]
		internal Vector3 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B9B")]
		[Address(RVA = "0xF2570F", Offset = "0xF2570F", VA = "0xF2570F")]
		internal Vector3 OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B9C")]
		[Address(RVA = "0xF25729", Offset = "0xF25729", VA = "0xF25729")]
		internal Vector3 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B9D")]
		[Address(RVA = "0xF25743", Offset = "0xF25743", VA = "0xF25743")]
		internal Vector3 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B9E")]
		[Address(RVA = "0xF2575D", Offset = "0xF2575D", VA = "0xF2575D")]
		internal Vector3 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002B9F")]
		[Address(RVA = "0xF25777", Offset = "0xF25777", VA = "0xF25777")]
		internal Vector3 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA0")]
		[Address(RVA = "0xF25791", Offset = "0xF25791", VA = "0xF25791")]
		internal Vector3 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA1")]
		[Address(RVA = "0xF257AB", Offset = "0xF257AB", VA = "0xF257AB")]
		internal Vector3 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA2")]
		[Address(RVA = "0xF257C5", Offset = "0xF257C5", VA = "0xF257C5")]
		internal Vector3 KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA3")]
		[Address(RVA = "0xF257DF", Offset = "0xF257DF", VA = "0xF257DF")]
		internal Vector3 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA4")]
		[Address(RVA = "0xF257F9", Offset = "0xF257F9", VA = "0xF257F9")]
		internal Vector3 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA5")]
		[Address(RVA = "0xF25813", Offset = "0xF25813", VA = "0xF25813")]
		internal Vector3 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA6")]
		[Address(RVA = "0xF2582D", Offset = "0xF2582D", VA = "0xF2582D")]
		internal Vector3 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA7")]
		[Address(RVA = "0xF25847", Offset = "0xF25847", VA = "0xF25847")]
		internal Vector3 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA8")]
		[Address(RVA = "0xF25861", Offset = "0xF25861", VA = "0xF25861")]
		internal Vector3 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BA9")]
		[Address(RVA = "0xF2587B", Offset = "0xF2587B", VA = "0xF2587B")]
		internal Vector3 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BAA")]
		[Address(RVA = "0xF25895", Offset = "0xF25895", VA = "0xF25895")]
		internal Vector3 GIOAOOHBHEO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BAB")]
		[Address(RVA = "0xF258AF", Offset = "0xF258AF", VA = "0xF258AF")]
		internal Vector3 PABHHKOHPHI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BAC")]
		[Address(RVA = "0xF258C9", Offset = "0xF258C9", VA = "0xF258C9")]
		internal Vector3 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BAD")]
		[Address(RVA = "0xF258E3", Offset = "0xF258E3", VA = "0xF258E3")]
		internal Vector3 GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BAE")]
		[Address(RVA = "0xF258FD", Offset = "0xF258FD", VA = "0xF258FD")]
		internal Vector3 EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BAF")]
		[Address(RVA = "0xF25917", Offset = "0xF25917", VA = "0xF25917")]
		internal Vector3 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB0")]
		[Address(RVA = "0xF25931", Offset = "0xF25931", VA = "0xF25931")]
		internal Vector3 KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB1")]
		[Address(RVA = "0xF2594B", Offset = "0xF2594B", VA = "0xF2594B")]
		internal Vector3 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB2")]
		[Address(RVA = "0xF25965", Offset = "0xF25965", VA = "0xF25965")]
		internal Vector3 DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB3")]
		[Address(RVA = "0xF2597F", Offset = "0xF2597F", VA = "0xF2597F")]
		internal Vector3 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB4")]
		[Address(RVA = "0xF25999", Offset = "0xF25999", VA = "0xF25999")]
		internal Vector3 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB5")]
		[Address(RVA = "0xF259B3", Offset = "0xF259B3", VA = "0xF259B3")]
		internal Vector3 FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB6")]
		[Address(RVA = "0xF1CA73", Offset = "0xF1CA73", VA = "0xF1CA73")]
		public CJBDMJBBFFM()
		{
		}

		[Token(Token = "0x6002BB7")]
		[Address(RVA = "0xF259CD", Offset = "0xF259CD", VA = "0xF259CD")]
		internal Vector3 MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB8")]
		[Address(RVA = "0xF259E7", Offset = "0xF259E7", VA = "0xF259E7")]
		internal Vector3 MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BB9")]
		[Address(RVA = "0xF25A01", Offset = "0xF25A01", VA = "0xF25A01")]
		internal Vector3 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BBA")]
		[Address(RVA = "0xF25A1B", Offset = "0xF25A1B", VA = "0xF25A1B")]
		internal Vector3 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BBB")]
		[Address(RVA = "0xF25A35", Offset = "0xF25A35", VA = "0xF25A35")]
		internal Vector3 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BBC")]
		[Address(RVA = "0xF25A4F", Offset = "0xF25A4F", VA = "0xF25A4F")]
		internal Vector3 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BBD")]
		[Address(RVA = "0xF25A69", Offset = "0xF25A69", VA = "0xF25A69")]
		internal Vector3 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BBE")]
		[Address(RVA = "0xF25A83", Offset = "0xF25A83", VA = "0xF25A83")]
		internal Vector3 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BBF")]
		[Address(RVA = "0xF25A9D", Offset = "0xF25A9D", VA = "0xF25A9D")]
		internal Vector3 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC0")]
		[Address(RVA = "0xF25AB7", Offset = "0xF25AB7", VA = "0xF25AB7")]
		internal Vector3 MBHMODNLPJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC1")]
		[Address(RVA = "0xF25AD1", Offset = "0xF25AD1", VA = "0xF25AD1")]
		internal Vector3 DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC2")]
		[Address(RVA = "0xF25AEB", Offset = "0xF25AEB", VA = "0xF25AEB")]
		internal Vector3 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC3")]
		[Address(RVA = "0xF25B05", Offset = "0xF25B05", VA = "0xF25B05")]
		internal Vector3 ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC4")]
		[Address(RVA = "0xF25B1F", Offset = "0xF25B1F", VA = "0xF25B1F")]
		internal Vector3 ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC5")]
		[Address(RVA = "0xF25B39", Offset = "0xF25B39", VA = "0xF25B39")]
		internal Vector3 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC6")]
		[Address(RVA = "0xF25B53", Offset = "0xF25B53", VA = "0xF25B53")]
		internal Vector3 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000117")]
	[CompilerGenerated]
	private sealed class GEKJNJJADKC
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ACE")]
		internal Vector3 JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000ACF")]
		internal Vector3 OFAEELCGGAL;

		[Token(Token = "0x6002BC7")]
		[Address(RVA = "0xF2726B", Offset = "0xF2726B", VA = "0xF2726B")]
		internal Vector3 PNACIIMFEMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC8")]
		[Address(RVA = "0xF27285", Offset = "0xF27285", VA = "0xF27285")]
		internal Vector3 OAIFKAMJLPG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BC9")]
		[Address(RVA = "0xF2729F", Offset = "0xF2729F", VA = "0xF2729F")]
		internal Vector3 GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BCA")]
		[Address(RVA = "0xF272B9", Offset = "0xF272B9", VA = "0xF272B9")]
		internal Vector3 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BCB")]
		[Address(RVA = "0xF272D3", Offset = "0xF272D3", VA = "0xF272D3")]
		internal Vector3 HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BCC")]
		[Address(RVA = "0xF272ED", Offset = "0xF272ED", VA = "0xF272ED")]
		internal Vector3 HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BCD")]
		[Address(RVA = "0xF27307", Offset = "0xF27307", VA = "0xF27307")]
		internal Vector3 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BCE")]
		[Address(RVA = "0xF27321", Offset = "0xF27321", VA = "0xF27321")]
		internal Vector3 FFINNHILIHD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BCF")]
		[Address(RVA = "0xF2733B", Offset = "0xF2733B", VA = "0xF2733B")]
		internal Vector3 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD0")]
		[Address(RVA = "0xF27355", Offset = "0xF27355", VA = "0xF27355")]
		internal Vector3 LCLGMPNPGDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD1")]
		[Address(RVA = "0xF2736F", Offset = "0xF2736F", VA = "0xF2736F")]
		internal Vector3 AEAHDLJIOOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD2")]
		[Address(RVA = "0xF27389", Offset = "0xF27389", VA = "0xF27389")]
		internal Vector3 NPOOAICIJBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD3")]
		[Address(RVA = "0xF273A3", Offset = "0xF273A3", VA = "0xF273A3")]
		internal Vector3 OAHNPJIOIIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD4")]
		[Address(RVA = "0xF273BD", Offset = "0xF273BD", VA = "0xF273BD")]
		internal Vector3 HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD5")]
		[Address(RVA = "0xF273D7", Offset = "0xF273D7", VA = "0xF273D7")]
		internal Vector3 PPDHEEHPFCC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD6")]
		[Address(RVA = "0xF273F1", Offset = "0xF273F1", VA = "0xF273F1")]
		internal Vector3 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD7")]
		[Address(RVA = "0xF2740B", Offset = "0xF2740B", VA = "0xF2740B")]
		internal Vector3 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD8")]
		[Address(RVA = "0xF27425", Offset = "0xF27425", VA = "0xF27425")]
		internal Vector3 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BD9")]
		[Address(RVA = "0xF2743F", Offset = "0xF2743F", VA = "0xF2743F")]
		internal Vector3 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BDA")]
		[Address(RVA = "0xF27459", Offset = "0xF27459", VA = "0xF27459")]
		internal Vector3 FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BDB")]
		[Address(RVA = "0xF27473", Offset = "0xF27473", VA = "0xF27473")]
		internal Vector3 AOPCOBJJOHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BDC")]
		[Address(RVA = "0xF2748D", Offset = "0xF2748D", VA = "0xF2748D")]
		internal Vector3 OGEGPOHLHGG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BDD")]
		[Address(RVA = "0xF274A7", Offset = "0xF274A7", VA = "0xF274A7")]
		internal Vector3 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BDE")]
		[Address(RVA = "0xF274C1", Offset = "0xF274C1", VA = "0xF274C1")]
		internal Vector3 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BDF")]
		[Address(RVA = "0xF274DB", Offset = "0xF274DB", VA = "0xF274DB")]
		internal Vector3 EPFHCPLEANB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE0")]
		[Address(RVA = "0xF274F5", Offset = "0xF274F5", VA = "0xF274F5")]
		internal Vector3 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE1")]
		[Address(RVA = "0xF2750F", Offset = "0xF2750F", VA = "0xF2750F")]
		internal Vector3 NFMJPCCPEIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE2")]
		[Address(RVA = "0xF27529", Offset = "0xF27529", VA = "0xF27529")]
		internal Vector3 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE3")]
		[Address(RVA = "0xF27543", Offset = "0xF27543", VA = "0xF27543")]
		internal Vector3 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE4")]
		[Address(RVA = "0xF2755D", Offset = "0xF2755D", VA = "0xF2755D")]
		internal Vector3 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE5")]
		[Address(RVA = "0xF18F9E", Offset = "0xF18F9E", VA = "0xF18F9E")]
		public GEKJNJJADKC()
		{
		}

		[Token(Token = "0x6002BE6")]
		[Address(RVA = "0xF27577", Offset = "0xF27577", VA = "0xF27577")]
		internal Vector3 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE7")]
		[Address(RVA = "0xF27591", Offset = "0xF27591", VA = "0xF27591")]
		internal Vector3 MNAPIIDAJOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE8")]
		[Address(RVA = "0xF275AB", Offset = "0xF275AB", VA = "0xF275AB")]
		internal Vector3 NIDJOLJHGLI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BE9")]
		[Address(RVA = "0xF275C5", Offset = "0xF275C5", VA = "0xF275C5")]
		internal Vector3 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BEA")]
		[Address(RVA = "0xF275DF", Offset = "0xF275DF", VA = "0xF275DF")]
		internal Vector3 OGEAHAAHACF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BEB")]
		[Address(RVA = "0xF275F9", Offset = "0xF275F9", VA = "0xF275F9")]
		internal Vector3 BCGHABOJFIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BEC")]
		[Address(RVA = "0xF27613", Offset = "0xF27613", VA = "0xF27613")]
		internal Vector3 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BED")]
		[Address(RVA = "0xF2762D", Offset = "0xF2762D", VA = "0xF2762D")]
		internal Vector3 OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BEE")]
		[Address(RVA = "0xF27647", Offset = "0xF27647", VA = "0xF27647")]
		internal Vector3 GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BEF")]
		[Address(RVA = "0xF27661", Offset = "0xF27661", VA = "0xF27661")]
		internal Vector3 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF0")]
		[Address(RVA = "0xF2767B", Offset = "0xF2767B", VA = "0xF2767B")]
		internal Vector3 FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF1")]
		[Address(RVA = "0xF27695", Offset = "0xF27695", VA = "0xF27695")]
		internal Vector3 NBEGKMDDBJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF2")]
		[Address(RVA = "0xF276AF", Offset = "0xF276AF", VA = "0xF276AF")]
		internal Vector3 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF3")]
		[Address(RVA = "0xF276C9", Offset = "0xF276C9", VA = "0xF276C9")]
		internal Vector3 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF4")]
		[Address(RVA = "0xF276E3", Offset = "0xF276E3", VA = "0xF276E3")]
		internal Vector3 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF5")]
		[Address(RVA = "0xF276FD", Offset = "0xF276FD", VA = "0xF276FD")]
		internal Vector3 GEJFKDMKKFA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF6")]
		[Address(RVA = "0xF27717", Offset = "0xF27717", VA = "0xF27717")]
		internal Vector3 BLOJAPPNBLL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000118")]
	[CompilerGenerated]
	private sealed class LEIDIJGEMPB
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD0")]
		internal Vector3 OFAEELCGGAL;

		[Token(Token = "0x6002BF7")]
		[Address(RVA = "0xF28CF5", Offset = "0xF28CF5", VA = "0xF28CF5")]
		internal Vector3 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF8")]
		[Address(RVA = "0xF28D0F", Offset = "0xF28D0F", VA = "0xF28D0F")]
		internal Vector3 ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BF9")]
		[Address(RVA = "0xF28D29", Offset = "0xF28D29", VA = "0xF28D29")]
		internal Vector3 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BFA")]
		[Address(RVA = "0xF28D43", Offset = "0xF28D43", VA = "0xF28D43")]
		internal Vector3 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BFB")]
		[Address(RVA = "0xF28D5D", Offset = "0xF28D5D", VA = "0xF28D5D")]
		internal Vector3 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BFC")]
		[Address(RVA = "0xF28D77", Offset = "0xF28D77", VA = "0xF28D77")]
		internal Vector3 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BFD")]
		[Address(RVA = "0xF28D91", Offset = "0xF28D91", VA = "0xF28D91")]
		internal Vector3 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BFE")]
		[Address(RVA = "0xF28DAB", Offset = "0xF28DAB", VA = "0xF28DAB")]
		internal Vector3 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002BFF")]
		[Address(RVA = "0xF28DC5", Offset = "0xF28DC5", VA = "0xF28DC5")]
		internal Vector3 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C00")]
		[Address(RVA = "0xF28DDF", Offset = "0xF28DDF", VA = "0xF28DDF")]
		internal Vector3 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C01")]
		[Address(RVA = "0xF28DF9", Offset = "0xF28DF9", VA = "0xF28DF9")]
		internal Vector3 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C02")]
		[Address(RVA = "0xF28E13", Offset = "0xF28E13", VA = "0xF28E13")]
		internal Vector3 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C03")]
		[Address(RVA = "0xF28E2D", Offset = "0xF28E2D", VA = "0xF28E2D")]
		internal Vector3 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C04")]
		[Address(RVA = "0xF28E47", Offset = "0xF28E47", VA = "0xF28E47")]
		internal Vector3 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C05")]
		[Address(RVA = "0xF28E61", Offset = "0xF28E61", VA = "0xF28E61")]
		internal Vector3 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C06")]
		[Address(RVA = "0xF28E7B", Offset = "0xF28E7B", VA = "0xF28E7B")]
		internal Vector3 DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C07")]
		[Address(RVA = "0xF28E95", Offset = "0xF28E95", VA = "0xF28E95")]
		internal Vector3 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C08")]
		[Address(RVA = "0xF28EAF", Offset = "0xF28EAF", VA = "0xF28EAF")]
		internal Vector3 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C09")]
		[Address(RVA = "0xF19C58", Offset = "0xF19C58", VA = "0xF19C58")]
		public LEIDIJGEMPB()
		{
		}

		[Token(Token = "0x6002C0A")]
		[Address(RVA = "0xF28EC9", Offset = "0xF28EC9", VA = "0xF28EC9")]
		internal Vector3 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C0B")]
		[Address(RVA = "0xF28EE3", Offset = "0xF28EE3", VA = "0xF28EE3")]
		internal Vector3 KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C0C")]
		[Address(RVA = "0xF28EFD", Offset = "0xF28EFD", VA = "0xF28EFD")]
		internal Vector3 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C0D")]
		[Address(RVA = "0xF28F17", Offset = "0xF28F17", VA = "0xF28F17")]
		internal Vector3 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C0E")]
		[Address(RVA = "0xF28F31", Offset = "0xF28F31", VA = "0xF28F31")]
		internal Vector3 ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C0F")]
		[Address(RVA = "0xF28F4B", Offset = "0xF28F4B", VA = "0xF28F4B")]
		internal Vector3 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C10")]
		[Address(RVA = "0xF28F65", Offset = "0xF28F65", VA = "0xF28F65")]
		internal Vector3 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C11")]
		[Address(RVA = "0xF28F7F", Offset = "0xF28F7F", VA = "0xF28F7F")]
		internal Vector3 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C12")]
		[Address(RVA = "0xF28F99", Offset = "0xF28F99", VA = "0xF28F99")]
		internal Vector3 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C13")]
		[Address(RVA = "0xF28FB3", Offset = "0xF28FB3", VA = "0xF28FB3")]
		internal Vector3 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C14")]
		[Address(RVA = "0xF28FCD", Offset = "0xF28FCD", VA = "0xF28FCD")]
		internal Vector3 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C15")]
		[Address(RVA = "0xF28FE7", Offset = "0xF28FE7", VA = "0xF28FE7")]
		internal Vector3 EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C16")]
		[Address(RVA = "0xF29001", Offset = "0xF29001", VA = "0xF29001")]
		internal Vector3 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C17")]
		[Address(RVA = "0xF2901B", Offset = "0xF2901B", VA = "0xF2901B")]
		internal Vector3 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C18")]
		[Address(RVA = "0xF29035", Offset = "0xF29035", VA = "0xF29035")]
		internal Vector3 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C19")]
		[Address(RVA = "0xF2904F", Offset = "0xF2904F", VA = "0xF2904F")]
		internal Vector3 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C1A")]
		[Address(RVA = "0xF29069", Offset = "0xF29069", VA = "0xF29069")]
		internal Vector3 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C1B")]
		[Address(RVA = "0xF29083", Offset = "0xF29083", VA = "0xF29083")]
		internal Vector3 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C1C")]
		[Address(RVA = "0xF2909D", Offset = "0xF2909D", VA = "0xF2909D")]
		internal Vector3 MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C1D")]
		[Address(RVA = "0xF290B7", Offset = "0xF290B7", VA = "0xF290B7")]
		internal Vector3 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C1E")]
		[Address(RVA = "0xF290D1", Offset = "0xF290D1", VA = "0xF290D1")]
		internal Vector3 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000119")]
	[CompilerGenerated]
	private sealed class PBGJJDBCLJE
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD1")]
		internal Vector4 JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AD2")]
		internal Vector4 OFAEELCGGAL;

		[Token(Token = "0x6002C1F")]
		[Address(RVA = "0xDCB4B1", Offset = "0xDCB4B1", VA = "0xDCB4B1")]
		internal Vector4 EPFHCPLEANB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C20")]
		[Address(RVA = "0xDCB4CF", Offset = "0xDCB4CF", VA = "0xDCB4CF")]
		internal Vector4 OAHNPJIOIIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C21")]
		[Address(RVA = "0xDCB4ED", Offset = "0xDCB4ED", VA = "0xDCB4ED")]
		internal Vector4 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C22")]
		[Address(RVA = "0xDCB50B", Offset = "0xDCB50B", VA = "0xDCB50B")]
		internal Vector4 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C23")]
		[Address(RVA = "0xDCB529", Offset = "0xDCB529", VA = "0xDCB529")]
		internal Vector4 OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C24")]
		[Address(RVA = "0xDCB547", Offset = "0xDCB547", VA = "0xDCB547")]
		internal Vector4 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C25")]
		[Address(RVA = "0xDCB565", Offset = "0xDCB565", VA = "0xDCB565")]
		internal Vector4 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C26")]
		[Address(RVA = "0xDCB583", Offset = "0xDCB583", VA = "0xDCB583")]
		internal Vector4 GNGCEJJGOCK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C27")]
		[Address(RVA = "0xDCB5A1", Offset = "0xDCB5A1", VA = "0xDCB5A1")]
		internal Vector4 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C28")]
		[Address(RVA = "0xDCB5BF", Offset = "0xDCB5BF", VA = "0xDCB5BF")]
		internal Vector4 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C29")]
		[Address(RVA = "0xDCB5DD", Offset = "0xDCB5DD", VA = "0xDCB5DD")]
		internal Vector4 FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C2A")]
		[Address(RVA = "0xDCB5FB", Offset = "0xDCB5FB", VA = "0xDCB5FB")]
		internal Vector4 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C2B")]
		[Address(RVA = "0xDCB619", Offset = "0xDCB619", VA = "0xDCB619")]
		internal Vector4 GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C2C")]
		[Address(RVA = "0xDCB637", Offset = "0xDCB637", VA = "0xDCB637")]
		internal Vector4 NBEGKMDDBJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C2D")]
		[Address(RVA = "0xDCB655", Offset = "0xDCB655", VA = "0xDCB655")]
		internal Vector4 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C2E")]
		[Address(RVA = "0xDCB673", Offset = "0xDCB673", VA = "0xDCB673")]
		internal Vector4 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C2F")]
		[Address(RVA = "0xDCB691", Offset = "0xDCB691", VA = "0xDCB691")]
		internal Vector4 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C30")]
		[Address(RVA = "0xDCB6AF", Offset = "0xDCB6AF", VA = "0xDCB6AF")]
		internal Vector4 FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C31")]
		[Address(RVA = "0xDCB6CD", Offset = "0xDCB6CD", VA = "0xDCB6CD")]
		internal Vector4 AOPCOBJJOHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C32")]
		[Address(RVA = "0xDCB6EB", Offset = "0xDCB6EB", VA = "0xDCB6EB")]
		public PBGJJDBCLJE()
		{
		}
	}

	[Token(Token = "0x200011A")]
	[CompilerGenerated]
	private sealed class AEIFEIBGAGB
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD3")]
		internal Vector4 OFAEELCGGAL;

		[Token(Token = "0x6002C33")]
		[Address(RVA = "0xF24D9F", Offset = "0xF24D9F", VA = "0xF24D9F")]
		internal Vector4 MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C34")]
		[Address(RVA = "0xF24DBD", Offset = "0xF24DBD", VA = "0xF24DBD")]
		internal Vector4 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C35")]
		[Address(RVA = "0xF24DDB", Offset = "0xF24DDB", VA = "0xF24DDB")]
		internal Vector4 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C36")]
		[Address(RVA = "0xF24DF9", Offset = "0xF24DF9", VA = "0xF24DF9")]
		internal Vector4 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C37")]
		[Address(RVA = "0xF24E17", Offset = "0xF24E17", VA = "0xF24E17")]
		internal Vector4 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C38")]
		[Address(RVA = "0xF24E35", Offset = "0xF24E35", VA = "0xF24E35")]
		internal Vector4 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C39")]
		[Address(RVA = "0xF24E53", Offset = "0xF24E53", VA = "0xF24E53")]
		internal Vector4 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C3A")]
		[Address(RVA = "0xF24E71", Offset = "0xF24E71", VA = "0xF24E71")]
		internal Vector4 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C3B")]
		[Address(RVA = "0xF24E8F", Offset = "0xF24E8F", VA = "0xF24E8F")]
		internal Vector4 EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C3C")]
		[Address(RVA = "0xF24EAD", Offset = "0xF24EAD", VA = "0xF24EAD")]
		internal Vector4 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C3D")]
		[Address(RVA = "0xF24ECB", Offset = "0xF24ECB", VA = "0xF24ECB")]
		internal Vector4 KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C3E")]
		[Address(RVA = "0xF24EE9", Offset = "0xF24EE9", VA = "0xF24EE9")]
		internal Vector4 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C3F")]
		[Address(RVA = "0xF24F07", Offset = "0xF24F07", VA = "0xF24F07")]
		internal Vector4 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C40")]
		[Address(RVA = "0xF24F25", Offset = "0xF24F25", VA = "0xF24F25")]
		internal Vector4 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C41")]
		[Address(RVA = "0xF24F43", Offset = "0xF24F43", VA = "0xF24F43")]
		internal Vector4 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C42")]
		[Address(RVA = "0xF24F61", Offset = "0xF24F61", VA = "0xF24F61")]
		internal Vector4 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C43")]
		[Address(RVA = "0xF24F7F", Offset = "0xF24F7F", VA = "0xF24F7F")]
		internal Vector4 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C44")]
		[Address(RVA = "0xF24F9D", Offset = "0xF24F9D", VA = "0xF24F9D")]
		internal Vector4 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C45")]
		[Address(RVA = "0xF24FBB", Offset = "0xF24FBB", VA = "0xF24FBB")]
		internal Vector4 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C46")]
		[Address(RVA = "0xF24FD9", Offset = "0xF24FD9", VA = "0xF24FD9")]
		internal Vector4 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C47")]
		[Address(RVA = "0xF24FF7", Offset = "0xF24FF7", VA = "0xF24FF7")]
		internal Vector4 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C48")]
		[Address(RVA = "0xF25015", Offset = "0xF25015", VA = "0xF25015")]
		internal Vector4 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C49")]
		[Address(RVA = "0xF25033", Offset = "0xF25033", VA = "0xF25033")]
		internal Vector4 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C4A")]
		[Address(RVA = "0xF25051", Offset = "0xF25051", VA = "0xF25051")]
		internal Vector4 DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C4B")]
		[Address(RVA = "0xF2506F", Offset = "0xF2506F", VA = "0xF2506F")]
		internal Vector4 ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C4C")]
		[Address(RVA = "0xF2508D", Offset = "0xF2508D", VA = "0xF2508D")]
		internal Vector4 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C4D")]
		[Address(RVA = "0xF1A981", Offset = "0xF1A981", VA = "0xF1A981")]
		public AEIFEIBGAGB()
		{
		}

		[Token(Token = "0x6002C4E")]
		[Address(RVA = "0xF250AB", Offset = "0xF250AB", VA = "0xF250AB")]
		internal Vector4 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C4F")]
		[Address(RVA = "0xF250C9", Offset = "0xF250C9", VA = "0xF250C9")]
		internal Vector4 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C50")]
		[Address(RVA = "0xF250E7", Offset = "0xF250E7", VA = "0xF250E7")]
		internal Vector4 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C51")]
		[Address(RVA = "0xF25105", Offset = "0xF25105", VA = "0xF25105")]
		internal Vector4 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C52")]
		[Address(RVA = "0xF25123", Offset = "0xF25123", VA = "0xF25123")]
		internal Vector4 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C53")]
		[Address(RVA = "0xF25141", Offset = "0xF25141", VA = "0xF25141")]
		internal Vector4 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C54")]
		[Address(RVA = "0xF2515F", Offset = "0xF2515F", VA = "0xF2515F")]
		internal Vector4 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C55")]
		[Address(RVA = "0xF2517D", Offset = "0xF2517D", VA = "0xF2517D")]
		internal Vector4 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C56")]
		[Address(RVA = "0xF2519B", Offset = "0xF2519B", VA = "0xF2519B")]
		internal Vector4 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C57")]
		[Address(RVA = "0xF251B9", Offset = "0xF251B9", VA = "0xF251B9")]
		internal Vector4 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C58")]
		[Address(RVA = "0xF251D7", Offset = "0xF251D7", VA = "0xF251D7")]
		internal Vector4 ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C59")]
		[Address(RVA = "0xF251F5", Offset = "0xF251F5", VA = "0xF251F5")]
		internal Vector4 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C5A")]
		[Address(RVA = "0xF25213", Offset = "0xF25213", VA = "0xF25213")]
		internal Vector4 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C5B")]
		[Address(RVA = "0xF25231", Offset = "0xF25231", VA = "0xF25231")]
		internal Vector4 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200011B")]
	[CompilerGenerated]
	private sealed class LKKILJFBLDB
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD4")]
		internal Vector4 JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AD5")]
		internal Vector4 OFAEELCGGAL;

		[Token(Token = "0x6002C5C")]
		[Address(RVA = "0xF290EB", Offset = "0xF290EB", VA = "0xF290EB")]
		internal Vector4 EGKOOBDEFAF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C5D")]
		[Address(RVA = "0xF29109", Offset = "0xF29109", VA = "0xF29109")]
		internal Vector4 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C5E")]
		[Address(RVA = "0xF1AE10", Offset = "0xF1AE10", VA = "0xF1AE10")]
		public LKKILJFBLDB()
		{
		}

		[Token(Token = "0x6002C5F")]
		[Address(RVA = "0xF29127", Offset = "0xF29127", VA = "0xF29127")]
		internal Vector4 PIJGEDLFCIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C60")]
		[Address(RVA = "0xF29145", Offset = "0xF29145", VA = "0xF29145")]
		internal Vector4 HAFJODJEPHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C61")]
		[Address(RVA = "0xF29163", Offset = "0xF29163", VA = "0xF29163")]
		internal Vector4 GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C62")]
		[Address(RVA = "0xF29181", Offset = "0xF29181", VA = "0xF29181")]
		internal Vector4 FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C63")]
		[Address(RVA = "0xF2919F", Offset = "0xF2919F", VA = "0xF2919F")]
		internal Vector4 HKMIDFKICDA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C64")]
		[Address(RVA = "0xF291BD", Offset = "0xF291BD", VA = "0xF291BD")]
		internal Vector4 GLKKMCKODOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C65")]
		[Address(RVA = "0xF291DB", Offset = "0xF291DB", VA = "0xF291DB")]
		internal Vector4 BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C66")]
		[Address(RVA = "0xF291F9", Offset = "0xF291F9", VA = "0xF291F9")]
		internal Vector4 OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C67")]
		[Address(RVA = "0xF29217", Offset = "0xF29217", VA = "0xF29217")]
		internal Vector4 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C68")]
		[Address(RVA = "0xF29235", Offset = "0xF29235", VA = "0xF29235")]
		internal Vector4 BEHDIMMDABN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C69")]
		[Address(RVA = "0xF29253", Offset = "0xF29253", VA = "0xF29253")]
		internal Vector4 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C6A")]
		[Address(RVA = "0xF29271", Offset = "0xF29271", VA = "0xF29271")]
		internal Vector4 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C6B")]
		[Address(RVA = "0xF2928F", Offset = "0xF2928F", VA = "0xF2928F")]
		internal Vector4 BFOIBGOEMBA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C6C")]
		[Address(RVA = "0xF292AD", Offset = "0xF292AD", VA = "0xF292AD")]
		internal Vector4 OGEAHAAHACF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C6D")]
		[Address(RVA = "0xF292CB", Offset = "0xF292CB", VA = "0xF292CB")]
		internal Vector4 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C6E")]
		[Address(RVA = "0xF292E9", Offset = "0xF292E9", VA = "0xF292E9")]
		internal Vector4 HFEAOFBKHAM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C6F")]
		[Address(RVA = "0xF29307", Offset = "0xF29307", VA = "0xF29307")]
		internal Vector4 GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C70")]
		[Address(RVA = "0xF29325", Offset = "0xF29325", VA = "0xF29325")]
		internal Vector4 EBNHDNFCNJL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C71")]
		[Address(RVA = "0xF29343", Offset = "0xF29343", VA = "0xF29343")]
		internal Vector4 PLKGMFFPFJJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C72")]
		[Address(RVA = "0xF29361", Offset = "0xF29361", VA = "0xF29361")]
		internal Vector4 BJENKCMMKGN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C73")]
		[Address(RVA = "0xF2937F", Offset = "0xF2937F", VA = "0xF2937F")]
		internal Vector4 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C74")]
		[Address(RVA = "0xF2939D", Offset = "0xF2939D", VA = "0xF2939D")]
		internal Vector4 OAIFKAMJLPG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C75")]
		[Address(RVA = "0xF293BB", Offset = "0xF293BB", VA = "0xF293BB")]
		internal Vector4 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C76")]
		[Address(RVA = "0xF293D9", Offset = "0xF293D9", VA = "0xF293D9")]
		internal Vector4 EPFHCPLEANB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C77")]
		[Address(RVA = "0xF293F7", Offset = "0xF293F7", VA = "0xF293F7")]
		internal Vector4 OFNNOBGAAEB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C78")]
		[Address(RVA = "0xF29415", Offset = "0xF29415", VA = "0xF29415")]
		internal Vector4 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C79")]
		[Address(RVA = "0xF29433", Offset = "0xF29433", VA = "0xF29433")]
		internal Vector4 PNACIIMFEMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C7A")]
		[Address(RVA = "0xF29451", Offset = "0xF29451", VA = "0xF29451")]
		internal Vector4 LECAOOKFPNP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C7B")]
		[Address(RVA = "0xF2946F", Offset = "0xF2946F", VA = "0xF2946F")]
		internal Vector4 INBEOFBBDEI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C7C")]
		[Address(RVA = "0xF2948D", Offset = "0xF2948D", VA = "0xF2948D")]
		internal Vector4 OGEGPOHLHGG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C7D")]
		[Address(RVA = "0xF294AB", Offset = "0xF294AB", VA = "0xF294AB")]
		internal Vector4 FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C7E")]
		[Address(RVA = "0xF294C9", Offset = "0xF294C9", VA = "0xF294C9")]
		internal Vector4 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C7F")]
		[Address(RVA = "0xF294E7", Offset = "0xF294E7", VA = "0xF294E7")]
		internal Vector4 HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C80")]
		[Address(RVA = "0xF29505", Offset = "0xF29505", VA = "0xF29505")]
		internal Vector4 GIOAOOHBHEO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C81")]
		[Address(RVA = "0xF29523", Offset = "0xF29523", VA = "0xF29523")]
		internal Vector4 FEIOGKPADFG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C82")]
		[Address(RVA = "0xF29541", Offset = "0xF29541", VA = "0xF29541")]
		internal Vector4 KBKKJHOIECF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C83")]
		[Address(RVA = "0xF2955F", Offset = "0xF2955F", VA = "0xF2955F")]
		internal Vector4 NPOOAICIJBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C84")]
		[Address(RVA = "0xF2957D", Offset = "0xF2957D", VA = "0xF2957D")]
		internal Vector4 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C85")]
		[Address(RVA = "0xF2959B", Offset = "0xF2959B", VA = "0xF2959B")]
		internal Vector4 MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C86")]
		[Address(RVA = "0xF295B9", Offset = "0xF295B9", VA = "0xF295B9")]
		internal Vector4 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C87")]
		[Address(RVA = "0xF295D7", Offset = "0xF295D7", VA = "0xF295D7")]
		internal Vector4 NIDJOLJHGLI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C88")]
		[Address(RVA = "0xF295F5", Offset = "0xF295F5", VA = "0xF295F5")]
		internal Vector4 LDHDCJLGIGP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C89")]
		[Address(RVA = "0xF29613", Offset = "0xF29613", VA = "0xF29613")]
		internal Vector4 PPDHEEHPFCC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C8A")]
		[Address(RVA = "0xF29631", Offset = "0xF29631", VA = "0xF29631")]
		internal Vector4 AEAHDLJIOOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C8B")]
		[Address(RVA = "0xF2964F", Offset = "0xF2964F", VA = "0xF2964F")]
		internal Vector4 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C8C")]
		[Address(RVA = "0xF2966D", Offset = "0xF2966D", VA = "0xF2966D")]
		internal Vector4 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C8D")]
		[Address(RVA = "0xF2968B", Offset = "0xF2968B", VA = "0xF2968B")]
		internal Vector4 FOPMHJDDFMA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C8E")]
		[Address(RVA = "0xF296A9", Offset = "0xF296A9", VA = "0xF296A9")]
		internal Vector4 EICHLCIPHDH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C8F")]
		[Address(RVA = "0xF296C7", Offset = "0xF296C7", VA = "0xF296C7")]
		internal Vector4 GIHHOFKGAJA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C90")]
		[Address(RVA = "0xF296E5", Offset = "0xF296E5", VA = "0xF296E5")]
		internal Vector4 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C91")]
		[Address(RVA = "0xF29703", Offset = "0xF29703", VA = "0xF29703")]
		internal Vector4 MNDDFLBAKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C92")]
		[Address(RVA = "0xF29721", Offset = "0xF29721", VA = "0xF29721")]
		internal Vector4 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C93")]
		[Address(RVA = "0xF2973F", Offset = "0xF2973F", VA = "0xF2973F")]
		internal Vector4 OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C94")]
		[Address(RVA = "0xF2975D", Offset = "0xF2975D", VA = "0xF2975D")]
		internal Vector4 PABHHKOHPHI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C95")]
		[Address(RVA = "0xF2977B", Offset = "0xF2977B", VA = "0xF2977B")]
		internal Vector4 LAAOMFHNPOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C96")]
		[Address(RVA = "0xF29799", Offset = "0xF29799", VA = "0xF29799")]
		internal Vector4 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C97")]
		[Address(RVA = "0xF297B7", Offset = "0xF297B7", VA = "0xF297B7")]
		internal Vector4 POFOMFIIMHH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C98")]
		[Address(RVA = "0xF297D5", Offset = "0xF297D5", VA = "0xF297D5")]
		internal Vector4 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C99")]
		[Address(RVA = "0xF297F3", Offset = "0xF297F3", VA = "0xF297F3")]
		internal Vector4 PNNGAEIAMII()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C9A")]
		[Address(RVA = "0xF29811", Offset = "0xF29811", VA = "0xF29811")]
		internal Vector4 MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C9B")]
		[Address(RVA = "0xF2982F", Offset = "0xF2982F", VA = "0xF2982F")]
		internal Vector4 NIKJADPDEHG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C9C")]
		[Address(RVA = "0xF2984D", Offset = "0xF2984D", VA = "0xF2984D")]
		internal Vector4 MJLHLPOKMII()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C9D")]
		[Address(RVA = "0xF2986B", Offset = "0xF2986B", VA = "0xF2986B")]
		internal Vector4 LCLGMPNPGDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002C9E")]
		[Address(RVA = "0xF29889", Offset = "0xF29889", VA = "0xF29889")]
		internal Vector4 BLOJAPPNBLL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200011C")]
	[CompilerGenerated]
	private sealed class GDHCACCBIML
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD6")]
		internal Vector4 OFAEELCGGAL;

		[Token(Token = "0x6002C9F")]
		[Address(RVA = "0xF26C35", Offset = "0xF26C35", VA = "0xF26C35")]
		internal Vector4 ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA0")]
		[Address(RVA = "0xF26C53", Offset = "0xF26C53", VA = "0xF26C53")]
		internal Vector4 MBHMODNLPJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA1")]
		[Address(RVA = "0xF26C71", Offset = "0xF26C71", VA = "0xF26C71")]
		internal Vector4 KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA2")]
		[Address(RVA = "0xF26C8F", Offset = "0xF26C8F", VA = "0xF26C8F")]
		internal Vector4 HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA3")]
		[Address(RVA = "0xF26CAD", Offset = "0xF26CAD", VA = "0xF26CAD")]
		internal Vector4 CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA4")]
		[Address(RVA = "0xF26CCB", Offset = "0xF26CCB", VA = "0xF26CCB")]
		internal Vector4 KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA5")]
		[Address(RVA = "0xF26CE9", Offset = "0xF26CE9", VA = "0xF26CE9")]
		internal Vector4 ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA6")]
		[Address(RVA = "0xF26D07", Offset = "0xF26D07", VA = "0xF26D07")]
		internal Vector4 ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA7")]
		[Address(RVA = "0xF26D25", Offset = "0xF26D25", VA = "0xF26D25")]
		internal Vector4 ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA8")]
		[Address(RVA = "0xF26D43", Offset = "0xF26D43", VA = "0xF26D43")]
		internal Vector4 ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CA9")]
		[Address(RVA = "0xF26D61", Offset = "0xF26D61", VA = "0xF26D61")]
		internal Vector4 DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CAA")]
		[Address(RVA = "0xF26D7F", Offset = "0xF26D7F", VA = "0xF26D7F")]
		internal Vector4 CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CAB")]
		[Address(RVA = "0xF26D9D", Offset = "0xF26D9D", VA = "0xF26D9D")]
		internal Vector4 CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CAC")]
		[Address(RVA = "0xF26DBB", Offset = "0xF26DBB", VA = "0xF26DBB")]
		internal Vector4 GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CAD")]
		[Address(RVA = "0xF26DD9", Offset = "0xF26DD9", VA = "0xF26DD9")]
		internal Vector4 MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CAE")]
		[Address(RVA = "0xF26DF7", Offset = "0xF26DF7", VA = "0xF26DF7")]
		internal Vector4 DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CAF")]
		[Address(RVA = "0xF26E15", Offset = "0xF26E15", VA = "0xF26E15")]
		internal Vector4 OEOCODEOFMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB0")]
		[Address(RVA = "0xF26E33", Offset = "0xF26E33", VA = "0xF26E33")]
		internal Vector4 DDMKEEEALFI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB1")]
		[Address(RVA = "0xF26E51", Offset = "0xF26E51", VA = "0xF26E51")]
		internal Vector4 MAJAKAEIJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB2")]
		[Address(RVA = "0xF26E6F", Offset = "0xF26E6F", VA = "0xF26E6F")]
		internal Vector4 DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB3")]
		[Address(RVA = "0xF26E8D", Offset = "0xF26E8D", VA = "0xF26E8D")]
		internal Vector4 IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB4")]
		[Address(RVA = "0xF26EAB", Offset = "0xF26EAB", VA = "0xF26EAB")]
		internal Vector4 LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB5")]
		[Address(RVA = "0xF26EC9", Offset = "0xF26EC9", VA = "0xF26EC9")]
		internal Vector4 DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB6")]
		[Address(RVA = "0xF26EE7", Offset = "0xF26EE7", VA = "0xF26EE7")]
		internal Vector4 DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB7")]
		[Address(RVA = "0xF26F05", Offset = "0xF26F05", VA = "0xF26F05")]
		internal Vector4 FEIOGKPADFG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB8")]
		[Address(RVA = "0xF26F23", Offset = "0xF26F23", VA = "0xF26F23")]
		internal Vector4 PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CB9")]
		[Address(RVA = "0xF26F41", Offset = "0xF26F41", VA = "0xF26F41")]
		internal Vector4 PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CBA")]
		[Address(RVA = "0xF26F5F", Offset = "0xF26F5F", VA = "0xF26F5F")]
		internal Vector4 DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CBB")]
		[Address(RVA = "0xF26F7D", Offset = "0xF26F7D", VA = "0xF26F7D")]
		internal Vector4 PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CBC")]
		[Address(RVA = "0xF26F9B", Offset = "0xF26F9B", VA = "0xF26F9B")]
		internal Vector4 PABHHKOHPHI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CBD")]
		[Address(RVA = "0xF26FB9", Offset = "0xF26FB9", VA = "0xF26FB9")]
		internal Vector4 OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CBE")]
		[Address(RVA = "0xF26FD7", Offset = "0xF26FD7", VA = "0xF26FD7")]
		internal Vector4 DJIJOINGDPM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CBF")]
		[Address(RVA = "0xF26FF5", Offset = "0xF26FF5", VA = "0xF26FF5")]
		internal Vector4 EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC0")]
		[Address(RVA = "0xF27013", Offset = "0xF27013", VA = "0xF27013")]
		internal Vector4 GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC1")]
		[Address(RVA = "0xF27031", Offset = "0xF27031", VA = "0xF27031")]
		internal Vector4 LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC2")]
		[Address(RVA = "0xF2704F", Offset = "0xF2704F", VA = "0xF2704F")]
		internal Vector4 ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC3")]
		[Address(RVA = "0xF2706D", Offset = "0xF2706D", VA = "0xF2706D")]
		internal Vector4 CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC4")]
		[Address(RVA = "0xF2708B", Offset = "0xF2708B", VA = "0xF2708B")]
		internal Vector4 FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC5")]
		[Address(RVA = "0xF270A9", Offset = "0xF270A9", VA = "0xF270A9")]
		internal Vector4 ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC6")]
		[Address(RVA = "0xF270C7", Offset = "0xF270C7", VA = "0xF270C7")]
		internal Vector4 NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC7")]
		[Address(RVA = "0xF270E5", Offset = "0xF270E5", VA = "0xF270E5")]
		internal Vector4 NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC8")]
		[Address(RVA = "0xF27103", Offset = "0xF27103", VA = "0xF27103")]
		internal Vector4 MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CC9")]
		[Address(RVA = "0xF27121", Offset = "0xF27121", VA = "0xF27121")]
		internal Vector4 GIOAOOHBHEO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CCA")]
		[Address(RVA = "0xF2713F", Offset = "0xF2713F", VA = "0xF2713F")]
		internal Vector4 HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CCB")]
		[Address(RVA = "0xF2715D", Offset = "0xF2715D", VA = "0xF2715D")]
		internal Vector4 BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CCC")]
		[Address(RVA = "0xF2717B", Offset = "0xF2717B", VA = "0xF2717B")]
		internal Vector4 JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CCD")]
		[Address(RVA = "0xF27199", Offset = "0xF27199", VA = "0xF27199")]
		internal Vector4 OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CCE")]
		[Address(RVA = "0xF271B7", Offset = "0xF271B7", VA = "0xF271B7")]
		internal Vector4 FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CCF")]
		[Address(RVA = "0xF271D5", Offset = "0xF271D5", VA = "0xF271D5")]
		internal Vector4 OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD0")]
		[Address(RVA = "0xF271F3", Offset = "0xF271F3", VA = "0xF271F3")]
		internal Vector4 BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD1")]
		[Address(RVA = "0xF1927D", Offset = "0xF1927D", VA = "0xF1927D")]
		public GDHCACCBIML()
		{
		}

		[Token(Token = "0x6002CD2")]
		[Address(RVA = "0xF27211", Offset = "0xF27211", VA = "0xF27211")]
		internal Vector4 NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD3")]
		[Address(RVA = "0xF2722F", Offset = "0xF2722F", VA = "0xF2722F")]
		internal Vector4 BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD4")]
		[Address(RVA = "0xF2724D", Offset = "0xF2724D", VA = "0xF2724D")]
		internal Vector4 KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200011D")]
	[CompilerGenerated]
	private sealed class DFIJNILLLNP
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD7")]
		internal Color JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AD8")]
		internal Color OFAEELCGGAL;

		[Token(Token = "0x6002CD5")]
		[Address(RVA = "0xF25FA5", Offset = "0xF25FA5", VA = "0xF25FA5")]
		internal Color JJKIOIOMBLD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD6")]
		[Address(RVA = "0xF25FC3", Offset = "0xF25FC3", VA = "0xF25FC3")]
		internal Color PPDHEEHPFCC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD7")]
		[Address(RVA = "0xF25FE1", Offset = "0xF25FE1", VA = "0xF25FE1")]
		internal Color OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD8")]
		[Address(RVA = "0xF25FFF", Offset = "0xF25FFF", VA = "0xF25FFF")]
		internal Color KPHHFPOOELO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CD9")]
		[Address(RVA = "0xF2601D", Offset = "0xF2601D", VA = "0xF2601D")]
		internal Color NIKJADPDEHG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CDA")]
		[Address(RVA = "0xF22119", Offset = "0xF22119", VA = "0xF22119")]
		public DFIJNILLLNP()
		{
		}

		[Token(Token = "0x6002CDB")]
		[Address(RVA = "0xF2603B", Offset = "0xF2603B", VA = "0xF2603B")]
		internal Color IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CDC")]
		[Address(RVA = "0xF26059", Offset = "0xF26059", VA = "0xF26059")]
		internal Color FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CDD")]
		[Address(RVA = "0xF26077", Offset = "0xF26077", VA = "0xF26077")]
		internal Color OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CDE")]
		[Address(RVA = "0xF26095", Offset = "0xF26095", VA = "0xF26095")]
		internal Color EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CDF")]
		[Address(RVA = "0xF260B3", Offset = "0xF260B3", VA = "0xF260B3")]
		internal Color NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE0")]
		[Address(RVA = "0xF260D1", Offset = "0xF260D1", VA = "0xF260D1")]
		internal Color OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE1")]
		[Address(RVA = "0xF260EF", Offset = "0xF260EF", VA = "0xF260EF")]
		internal Color JBIGEHDPFKD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE2")]
		[Address(RVA = "0xF2610D", Offset = "0xF2610D", VA = "0xF2610D")]
		internal Color FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE3")]
		[Address(RVA = "0xF2612B", Offset = "0xF2612B", VA = "0xF2612B")]
		internal Color KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE4")]
		[Address(RVA = "0xF26149", Offset = "0xF26149", VA = "0xF26149")]
		internal Color PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE5")]
		[Address(RVA = "0xF26167", Offset = "0xF26167", VA = "0xF26167")]
		internal Color DFMGCOGLKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE6")]
		[Address(RVA = "0xF26185", Offset = "0xF26185", VA = "0xF26185")]
		internal Color DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE7")]
		[Address(RVA = "0xF261A3", Offset = "0xF261A3", VA = "0xF261A3")]
		internal Color HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE8")]
		[Address(RVA = "0xF261C1", Offset = "0xF261C1", VA = "0xF261C1")]
		internal Color EPFHCPLEANB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CE9")]
		[Address(RVA = "0xF261DF", Offset = "0xF261DF", VA = "0xF261DF")]
		internal Color MNDDFLBAKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CEA")]
		[Address(RVA = "0xF261FD", Offset = "0xF261FD", VA = "0xF261FD")]
		internal Color EGKOOBDEFAF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CEB")]
		[Address(RVA = "0xF2621B", Offset = "0xF2621B", VA = "0xF2621B")]
		internal Color OLBPGMBPCGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CEC")]
		[Address(RVA = "0xF26239", Offset = "0xF26239", VA = "0xF26239")]
		internal Color ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CED")]
		[Address(RVA = "0xF26257", Offset = "0xF26257", VA = "0xF26257")]
		internal Color CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CEE")]
		[Address(RVA = "0xF26275", Offset = "0xF26275", VA = "0xF26275")]
		internal Color NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CEF")]
		[Address(RVA = "0xF26293", Offset = "0xF26293", VA = "0xF26293")]
		internal Color PLKGMFFPFJJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF0")]
		[Address(RVA = "0xF262B1", Offset = "0xF262B1", VA = "0xF262B1")]
		internal Color DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF1")]
		[Address(RVA = "0xF262CF", Offset = "0xF262CF", VA = "0xF262CF")]
		internal Color PNALHKFGJIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF2")]
		[Address(RVA = "0xF262ED", Offset = "0xF262ED", VA = "0xF262ED")]
		internal Color EBNHDNFCNJL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF3")]
		[Address(RVA = "0xF2630B", Offset = "0xF2630B", VA = "0xF2630B")]
		internal Color FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF4")]
		[Address(RVA = "0xF26329", Offset = "0xF26329", VA = "0xF26329")]
		internal Color DEICIIFEBFE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF5")]
		[Address(RVA = "0xF26347", Offset = "0xF26347", VA = "0xF26347")]
		internal Color NFMJPCCPEIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF6")]
		[Address(RVA = "0xF26365", Offset = "0xF26365", VA = "0xF26365")]
		internal Color ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF7")]
		[Address(RVA = "0xF26383", Offset = "0xF26383", VA = "0xF26383")]
		internal Color AFEDNNMNLIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF8")]
		[Address(RVA = "0xF263A1", Offset = "0xF263A1", VA = "0xF263A1")]
		internal Color BCGHABOJFIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CF9")]
		[Address(RVA = "0xF263BF", Offset = "0xF263BF", VA = "0xF263BF")]
		internal Color FFINNHILIHD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CFA")]
		[Address(RVA = "0xF263DD", Offset = "0xF263DD", VA = "0xF263DD")]
		internal Color PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CFB")]
		[Address(RVA = "0xF263FB", Offset = "0xF263FB", VA = "0xF263FB")]
		internal Color CPEINLFOEIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CFC")]
		[Address(RVA = "0xF26419", Offset = "0xF26419", VA = "0xF26419")]
		internal Color HFEAOFBKHAM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CFD")]
		[Address(RVA = "0xF26437", Offset = "0xF26437", VA = "0xF26437")]
		internal Color BEHDIMMDABN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CFE")]
		[Address(RVA = "0xF26455", Offset = "0xF26455", VA = "0xF26455")]
		internal Color KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002CFF")]
		[Address(RVA = "0xF26473", Offset = "0xF26473", VA = "0xF26473")]
		internal Color GMBGHLOEDJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D00")]
		[Address(RVA = "0xF26491", Offset = "0xF26491", VA = "0xF26491")]
		internal Color PNACIIMFEMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D01")]
		[Address(RVA = "0xF264AF", Offset = "0xF264AF", VA = "0xF264AF")]
		internal Color FEIOGKPADFG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D02")]
		[Address(RVA = "0xF264CD", Offset = "0xF264CD", VA = "0xF264CD")]
		internal Color LAAOMFHNPOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D03")]
		[Address(RVA = "0xF264EB", Offset = "0xF264EB", VA = "0xF264EB")]
		internal Color BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D04")]
		[Address(RVA = "0xF26509", Offset = "0xF26509", VA = "0xF26509")]
		internal Color FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D05")]
		[Address(RVA = "0xF26527", Offset = "0xF26527", VA = "0xF26527")]
		internal Color ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D06")]
		[Address(RVA = "0xF26545", Offset = "0xF26545", VA = "0xF26545")]
		internal Color HDDPNPNKMHH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D07")]
		[Address(RVA = "0xF26563", Offset = "0xF26563", VA = "0xF26563")]
		internal Color OKOAONLFBHF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D08")]
		[Address(RVA = "0xF26581", Offset = "0xF26581", VA = "0xF26581")]
		internal Color JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D09")]
		[Address(RVA = "0xF2659F", Offset = "0xF2659F", VA = "0xF2659F")]
		internal Color BCHPLENHKDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D0A")]
		[Address(RVA = "0xF265BD", Offset = "0xF265BD", VA = "0xF265BD")]
		internal Color OAIFKAMJLPG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D0B")]
		[Address(RVA = "0xF265DB", Offset = "0xF265DB", VA = "0xF265DB")]
		internal Color EICHLCIPHDH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D0C")]
		[Address(RVA = "0xF265F9", Offset = "0xF265F9", VA = "0xF265F9")]
		internal Color FIIFJKDFBAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D0D")]
		[Address(RVA = "0xF26617", Offset = "0xF26617", VA = "0xF26617")]
		internal Color LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200011E")]
	[CompilerGenerated]
	private sealed class ANLDGJDEKCI
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD9")]
		internal Color OFAEELCGGAL;

		[Token(Token = "0x6002D0E")]
		[Address(RVA = "0xF253EF", Offset = "0xF253EF", VA = "0xF253EF")]
		internal Color OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D0F")]
		[Address(RVA = "0xF2540D", Offset = "0xF2540D", VA = "0xF2540D")]
		internal Color ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D10")]
		[Address(RVA = "0xF2542B", Offset = "0xF2542B", VA = "0xF2542B")]
		internal Color ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D11")]
		[Address(RVA = "0xF25449", Offset = "0xF25449", VA = "0xF25449")]
		internal Color DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D12")]
		[Address(RVA = "0xF25467", Offset = "0xF25467", VA = "0xF25467")]
		internal Color DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D13")]
		[Address(RVA = "0xF25485", Offset = "0xF25485", VA = "0xF25485")]
		internal Color PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D14")]
		[Address(RVA = "0xF254A3", Offset = "0xF254A3", VA = "0xF254A3")]
		internal Color ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D15")]
		[Address(RVA = "0xF254C1", Offset = "0xF254C1", VA = "0xF254C1")]
		internal Color CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D16")]
		[Address(RVA = "0xF254DF", Offset = "0xF254DF", VA = "0xF254DF")]
		internal Color DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D17")]
		[Address(RVA = "0xF254FD", Offset = "0xF254FD", VA = "0xF254FD")]
		internal Color BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D18")]
		[Address(RVA = "0xF2551B", Offset = "0xF2551B", VA = "0xF2551B")]
		internal Color BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D19")]
		[Address(RVA = "0xF25539", Offset = "0xF25539", VA = "0xF25539")]
		internal Color NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D1A")]
		[Address(RVA = "0xF25557", Offset = "0xF25557", VA = "0xF25557")]
		internal Color IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D1B")]
		[Address(RVA = "0xF25575", Offset = "0xF25575", VA = "0xF25575")]
		internal Color PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D1C")]
		[Address(RVA = "0xF25593", Offset = "0xF25593", VA = "0xF25593")]
		internal Color ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D1D")]
		[Address(RVA = "0xF255B1", Offset = "0xF255B1", VA = "0xF255B1")]
		internal Color DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D1E")]
		[Address(RVA = "0xF219E2", Offset = "0xF219E2", VA = "0xF219E2")]
		public ANLDGJDEKCI()
		{
		}

		[Token(Token = "0x6002D1F")]
		[Address(RVA = "0xF255CF", Offset = "0xF255CF", VA = "0xF255CF")]
		internal Color ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D20")]
		[Address(RVA = "0xF255ED", Offset = "0xF255ED", VA = "0xF255ED")]
		internal Color KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x200011F")]
	[CompilerGenerated]
	private sealed class IJDMPHMBIMM
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ADA")]
		internal Color JGCKIMJFEJC;

		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000ADB")]
		internal Color OFAEELCGGAL;

		[Token(Token = "0x6002D21")]
		[Address(RVA = "0xF27D71", Offset = "0xF27D71", VA = "0xF27D71")]
		internal Color POFOMFIIMHH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D22")]
		[Address(RVA = "0xF27D8F", Offset = "0xF27D8F", VA = "0xF27D8F")]
		internal Color NPNKPKAALBE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D23")]
		[Address(RVA = "0xF27DAD", Offset = "0xF27DAD", VA = "0xF27DAD")]
		internal Color MECFLAIMMGO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D24")]
		[Address(RVA = "0xF27DCB", Offset = "0xF27DCB", VA = "0xF27DCB")]
		internal Color BBDOMGEBPCE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D25")]
		[Address(RVA = "0xF27DE9", Offset = "0xF27DE9", VA = "0xF27DE9")]
		internal Color KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D26")]
		[Address(RVA = "0xF27E07", Offset = "0xF27E07", VA = "0xF27E07")]
		internal Color FDJBOCFIMLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D27")]
		[Address(RVA = "0xF27E25", Offset = "0xF27E25", VA = "0xF27E25")]
		internal Color GLIKGAPKOPE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D28")]
		[Address(RVA = "0xF27E43", Offset = "0xF27E43", VA = "0xF27E43")]
		internal Color OPKLJOEFMEH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D29")]
		[Address(RVA = "0xF27E61", Offset = "0xF27E61", VA = "0xF27E61")]
		internal Color CHKHAIDLDDJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D2A")]
		[Address(RVA = "0xF27E7F", Offset = "0xF27E7F", VA = "0xF27E7F")]
		internal Color CNEHOJHMAAB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D2B")]
		[Address(RVA = "0xF27E9D", Offset = "0xF27E9D", VA = "0xF27E9D")]
		internal Color MDHHJFPOFIA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D2C")]
		[Address(RVA = "0xF27EBB", Offset = "0xF27EBB", VA = "0xF27EBB")]
		internal Color PKOLPDFGLLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D2D")]
		[Address(RVA = "0xF27ED9", Offset = "0xF27ED9", VA = "0xF27ED9")]
		internal Color PIJGEDLFCIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D2E")]
		[Address(RVA = "0xF27EF7", Offset = "0xF27EF7", VA = "0xF27EF7")]
		internal Color FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D2F")]
		[Address(RVA = "0xF27F15", Offset = "0xF27F15", VA = "0xF27F15")]
		internal Color OKOAONLFBHF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D30")]
		[Address(RVA = "0xF27F33", Offset = "0xF27F33", VA = "0xF27F33")]
		internal Color PACJFOPBGHG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D31")]
		[Address(RVA = "0xF27F51", Offset = "0xF27F51", VA = "0xF27F51")]
		internal Color HOEKJDFLMIP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D32")]
		[Address(RVA = "0xF27F6F", Offset = "0xF27F6F", VA = "0xF27F6F")]
		internal Color HNDHFOFOIOK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D33")]
		[Address(RVA = "0xF27F8D", Offset = "0xF27F8D", VA = "0xF27F8D")]
		internal Color MHEENKPEICI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D34")]
		[Address(RVA = "0xF27FAB", Offset = "0xF27FAB", VA = "0xF27FAB")]
		internal Color DBHFJKBCGOH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D35")]
		[Address(RVA = "0xF27FC9", Offset = "0xF27FC9", VA = "0xF27FC9")]
		internal Color DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D36")]
		[Address(RVA = "0xF27FE7", Offset = "0xF27FE7", VA = "0xF27FE7")]
		internal Color ALOOPBIOMHL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D37")]
		[Address(RVA = "0xF28005", Offset = "0xF28005", VA = "0xF28005")]
		internal Color GANIGLNNMLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D38")]
		[Address(RVA = "0xF28023", Offset = "0xF28023", VA = "0xF28023")]
		internal Color BOKMJDEMBPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D39")]
		[Address(RVA = "0xF28041", Offset = "0xF28041", VA = "0xF28041")]
		internal Color CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D3A")]
		[Address(RVA = "0xF2805F", Offset = "0xF2805F", VA = "0xF2805F")]
		internal Color GIHHOFKGAJA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D3B")]
		[Address(RVA = "0xF2807D", Offset = "0xF2807D", VA = "0xF2807D")]
		internal Color HOGHOHLLBEK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D3C")]
		[Address(RVA = "0xF2809B", Offset = "0xF2809B", VA = "0xF2809B")]
		internal Color DLILKNJFHNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D3D")]
		[Address(RVA = "0xF280B9", Offset = "0xF280B9", VA = "0xF280B9")]
		internal Color ANIDBAHMPIK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D3E")]
		[Address(RVA = "0xF280D7", Offset = "0xF280D7", VA = "0xF280D7")]
		internal Color ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D3F")]
		[Address(RVA = "0xF280F5", Offset = "0xF280F5", VA = "0xF280F5")]
		internal Color FNEJABCHHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D40")]
		[Address(RVA = "0xF28113", Offset = "0xF28113", VA = "0xF28113")]
		internal Color DFMGCOGLKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D41")]
		[Address(RVA = "0xF28131", Offset = "0xF28131", VA = "0xF28131")]
		internal Color DMNDLGGHKAC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D42")]
		[Address(RVA = "0xF2814F", Offset = "0xF2814F", VA = "0xF2814F")]
		internal Color HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D43")]
		[Address(RVA = "0xF2816D", Offset = "0xF2816D", VA = "0xF2816D")]
		internal Color DOMGJOAIICL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D44")]
		[Address(RVA = "0xF2818B", Offset = "0xF2818B", VA = "0xF2818B")]
		internal Color GIOAOOHBHEO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D45")]
		[Address(RVA = "0xF281A9", Offset = "0xF281A9", VA = "0xF281A9")]
		internal Color FHELLKJBGHB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D46")]
		[Address(RVA = "0xF1DA67", Offset = "0xF1DA67", VA = "0xF1DA67")]
		public IJDMPHMBIMM()
		{
		}

		[Token(Token = "0x6002D47")]
		[Address(RVA = "0xF281C7", Offset = "0xF281C7", VA = "0xF281C7")]
		internal Color LECAOOKFPNP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D48")]
		[Address(RVA = "0xF281E5", Offset = "0xF281E5", VA = "0xF281E5")]
		internal Color IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D49")]
		[Address(RVA = "0xF28203", Offset = "0xF28203", VA = "0xF28203")]
		internal Color CCMHBAKDJNJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D4A")]
		[Address(RVA = "0xF28221", Offset = "0xF28221", VA = "0xF28221")]
		internal Color CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D4B")]
		[Address(RVA = "0xF2823F", Offset = "0xF2823F", VA = "0xF2823F")]
		internal Color COPPCHPHEBO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D4C")]
		[Address(RVA = "0xF2825D", Offset = "0xF2825D", VA = "0xF2825D")]
		internal Color DEKFOFOKLJD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D4D")]
		[Address(RVA = "0xF2827B", Offset = "0xF2827B", VA = "0xF2827B")]
		internal Color BFLKBEGHOGN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D4E")]
		[Address(RVA = "0xF28299", Offset = "0xF28299", VA = "0xF28299")]
		internal Color DKMFNCNJKAN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D4F")]
		[Address(RVA = "0xF282B7", Offset = "0xF282B7", VA = "0xF282B7")]
		internal Color LPMNJNIGNIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D50")]
		[Address(RVA = "0xF282D5", Offset = "0xF282D5", VA = "0xF282D5")]
		internal Color ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D51")]
		[Address(RVA = "0xF282F3", Offset = "0xF282F3", VA = "0xF282F3")]
		internal Color BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D52")]
		[Address(RVA = "0xF28311", Offset = "0xF28311", VA = "0xF28311")]
		internal Color PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D53")]
		[Address(RVA = "0xF2832F", Offset = "0xF2832F", VA = "0xF2832F")]
		internal Color FJLHJMCANMK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D54")]
		[Address(RVA = "0xF2834D", Offset = "0xF2834D", VA = "0xF2834D")]
		internal Color LJLCCKJODEI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D55")]
		[Address(RVA = "0xF2836B", Offset = "0xF2836B", VA = "0xF2836B")]
		internal Color LCLGMPNPGDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D56")]
		[Address(RVA = "0xF28389", Offset = "0xF28389", VA = "0xF28389")]
		internal Color AFEDNNMNLIO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D57")]
		[Address(RVA = "0xF283A7", Offset = "0xF283A7", VA = "0xF283A7")]
		internal Color HBLBCKENCKH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D58")]
		[Address(RVA = "0xF283C5", Offset = "0xF283C5", VA = "0xF283C5")]
		internal Color ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D59")]
		[Address(RVA = "0xF283E3", Offset = "0xF283E3", VA = "0xF283E3")]
		internal Color NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D5A")]
		[Address(RVA = "0xF28401", Offset = "0xF28401", VA = "0xF28401")]
		internal Color MBHMODNLPJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D5B")]
		[Address(RVA = "0xF2841F", Offset = "0xF2841F", VA = "0xF2841F")]
		internal Color MFJCHBHDJGK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D5C")]
		[Address(RVA = "0xF2843D", Offset = "0xF2843D", VA = "0xF2843D")]
		internal Color PNACIIMFEMB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D5D")]
		[Address(RVA = "0xF2845B", Offset = "0xF2845B", VA = "0xF2845B")]
		internal Color DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D5E")]
		[Address(RVA = "0xF28479", Offset = "0xF28479", VA = "0xF28479")]
		internal Color JBIGEHDPFKD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D5F")]
		[Address(RVA = "0xF28497", Offset = "0xF28497", VA = "0xF28497")]
		internal Color ENCNGCNODCI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D60")]
		[Address(RVA = "0xF284B5", Offset = "0xF284B5", VA = "0xF284B5")]
		internal Color AKCFAPAJEJC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D61")]
		[Address(RVA = "0xF284D3", Offset = "0xF284D3", VA = "0xF284D3")]
		internal Color MHDDPDBKNNB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D62")]
		[Address(RVA = "0xF284F1", Offset = "0xF284F1", VA = "0xF284F1")]
		internal Color BJENKCMMKGN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D63")]
		[Address(RVA = "0xF2850F", Offset = "0xF2850F", VA = "0xF2850F")]
		internal Color IJDBGPLAJNN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D64")]
		[Address(RVA = "0xF2852D", Offset = "0xF2852D", VA = "0xF2852D")]
		internal Color IDAHKNLHELP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D65")]
		[Address(RVA = "0xF2854B", Offset = "0xF2854B", VA = "0xF2854B")]
		internal Color PNNGAEIAMII()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D66")]
		[Address(RVA = "0xF28569", Offset = "0xF28569", VA = "0xF28569")]
		internal Color AEAHDLJIOOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D67")]
		[Address(RVA = "0xF28587", Offset = "0xF28587", VA = "0xF28587")]
		internal Color ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D68")]
		[Address(RVA = "0xF285A5", Offset = "0xF285A5", VA = "0xF285A5")]
		internal Color LDHDCJLGIGP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D69")]
		[Address(RVA = "0xF285C3", Offset = "0xF285C3", VA = "0xF285C3")]
		internal Color NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D6A")]
		[Address(RVA = "0xF285E1", Offset = "0xF285E1", VA = "0xF285E1")]
		internal Color OEDDCHDBNGH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D6B")]
		[Address(RVA = "0xF285FF", Offset = "0xF285FF", VA = "0xF285FF")]
		internal Color DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D6C")]
		[Address(RVA = "0xF2861D", Offset = "0xF2861D", VA = "0xF2861D")]
		internal Color HKMIDFKICDA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D6D")]
		[Address(RVA = "0xF2863B", Offset = "0xF2863B", VA = "0xF2863B")]
		internal Color DNBMLCBOPNO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D6E")]
		[Address(RVA = "0xF28659", Offset = "0xF28659", VA = "0xF28659")]
		internal Color CLANPEMJJDL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D6F")]
		[Address(RVA = "0xF28677", Offset = "0xF28677", VA = "0xF28677")]
		internal Color CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D70")]
		[Address(RVA = "0xF28695", Offset = "0xF28695", VA = "0xF28695")]
		internal Color BCGHABOJFIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D71")]
		[Address(RVA = "0xF286B3", Offset = "0xF286B3", VA = "0xF286B3")]
		internal Color BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D72")]
		[Address(RVA = "0xF286D1", Offset = "0xF286D1", VA = "0xF286D1")]
		internal Color HDDPNPNKMHH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D73")]
		[Address(RVA = "0xF286EF", Offset = "0xF286EF", VA = "0xF286EF")]
		internal Color OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D74")]
		[Address(RVA = "0xF2870D", Offset = "0xF2870D", VA = "0xF2870D")]
		internal Color DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D75")]
		[Address(RVA = "0xF2872B", Offset = "0xF2872B", VA = "0xF2872B")]
		internal Color CIOODGBJNDN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D76")]
		[Address(RVA = "0xF28749", Offset = "0xF28749", VA = "0xF28749")]
		internal Color BLOJAPPNBLL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D77")]
		[Address(RVA = "0xF28767", Offset = "0xF28767", VA = "0xF28767")]
		internal Color CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D78")]
		[Address(RVA = "0xF28785", Offset = "0xF28785", VA = "0xF28785")]
		internal Color NPJCGNKBIGK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D79")]
		[Address(RVA = "0xF287A3", Offset = "0xF287A3", VA = "0xF287A3")]
		internal Color NIKJADPDEHG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D7A")]
		[Address(RVA = "0xF287C1", Offset = "0xF287C1", VA = "0xF287C1")]
		internal Color EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D7B")]
		[Address(RVA = "0xF287DF", Offset = "0xF287DF", VA = "0xF287DF")]
		internal Color JPCCCAPOKEG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D7C")]
		[Address(RVA = "0xF287FD", Offset = "0xF287FD", VA = "0xF287FD")]
		internal Color FFINNHILIHD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D7D")]
		[Address(RVA = "0xF2881B", Offset = "0xF2881B", VA = "0xF2881B")]
		internal Color MPIDOMPBOCA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D7E")]
		[Address(RVA = "0xF28839", Offset = "0xF28839", VA = "0xF28839")]
		internal Color EIELBCILNDN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D7F")]
		[Address(RVA = "0xF28857", Offset = "0xF28857", VA = "0xF28857")]
		internal Color AMMEDFAAJPN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x2000120")]
	[CompilerGenerated]
	private sealed class DFFKNKIBBHN
	{
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ADC")]
		internal Color OFAEELCGGAL;

		[Token(Token = "0x6002D80")]
		[Address(RVA = "0xF25B6D", Offset = "0xF25B6D", VA = "0xF25B6D")]
		internal Color DBGJEGIJBKG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D81")]
		[Address(RVA = "0xF25B8B", Offset = "0xF25B8B", VA = "0xF25B8B")]
		internal Color NPGNMNNAOFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D82")]
		[Address(RVA = "0xF25BA9", Offset = "0xF25BA9", VA = "0xF25BA9")]
		internal Color IOMGPBECODI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D83")]
		[Address(RVA = "0xF25BC7", Offset = "0xF25BC7", VA = "0xF25BC7")]
		internal Color KGLEGAHENOE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D84")]
		[Address(RVA = "0xF25BE5", Offset = "0xF25BE5", VA = "0xF25BE5")]
		internal Color ECLJMLBMOPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D85")]
		[Address(RVA = "0xF25C03", Offset = "0xF25C03", VA = "0xF25C03")]
		internal Color NMCDNFEOFBK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D86")]
		[Address(RVA = "0xF25C21", Offset = "0xF25C21", VA = "0xF25C21")]
		internal Color HOHDEKDIFOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D87")]
		[Address(RVA = "0xF25C3F", Offset = "0xF25C3F", VA = "0xF25C3F")]
		internal Color DPMJOAOEBKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D88")]
		[Address(RVA = "0xF25C5D", Offset = "0xF25C5D", VA = "0xF25C5D")]
		internal Color FBBHBJMOPGI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D89")]
		[Address(RVA = "0xF25C7B", Offset = "0xF25C7B", VA = "0xF25C7B")]
		internal Color EKKPILCEPMF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D8A")]
		[Address(RVA = "0xF25C99", Offset = "0xF25C99", VA = "0xF25C99")]
		internal Color DMMPMCFILDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D8B")]
		[Address(RVA = "0xF25CB7", Offset = "0xF25CB7", VA = "0xF25CB7")]
		internal Color ICHLELCHMGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D8C")]
		[Address(RVA = "0xF25CD5", Offset = "0xF25CD5", VA = "0xF25CD5")]
		internal Color OIJJOLEDDFJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D8D")]
		[Address(RVA = "0xF25CF3", Offset = "0xF25CF3", VA = "0xF25CF3")]
		internal Color JHDCMKBNGDO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D8E")]
		[Address(RVA = "0xF25D11", Offset = "0xF25D11", VA = "0xF25D11")]
		internal Color OHAFEDFFFPD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D8F")]
		[Address(RVA = "0xF25D2F", Offset = "0xF25D2F", VA = "0xF25D2F")]
		internal Color ICMENEMFCFF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D90")]
		[Address(RVA = "0xF25D4D", Offset = "0xF25D4D", VA = "0xF25D4D")]
		internal Color HNOINEPKPCH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D91")]
		[Address(RVA = "0xF25D6B", Offset = "0xF25D6B", VA = "0xF25D6B")]
		internal Color CLABLKFIJDM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D92")]
		[Address(RVA = "0xF25D89", Offset = "0xF25D89", VA = "0xF25D89")]
		internal Color DHJDPFOMCFP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D93")]
		[Address(RVA = "0xF25DA7", Offset = "0xF25DA7", VA = "0xF25DA7")]
		internal Color BJKKADEDEOO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D94")]
		[Address(RVA = "0xF25DC5", Offset = "0xF25DC5", VA = "0xF25DC5")]
		internal Color PENJCGFEIGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D95")]
		[Address(RVA = "0xF25DE3", Offset = "0xF25DE3", VA = "0xF25DE3")]
		internal Color KDFFCLOGDFN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D96")]
		[Address(RVA = "0xF1A2EE", Offset = "0xF1A2EE", VA = "0xF1A2EE")]
		public DFFKNKIBBHN()
		{
		}

		[Token(Token = "0x6002D97")]
		[Address(RVA = "0xF25E01", Offset = "0xF25E01", VA = "0xF25E01")]
		internal Color ECFCAOGNKLG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D98")]
		[Address(RVA = "0xF25E1F", Offset = "0xF25E1F", VA = "0xF25E1F")]
		internal Color CGMCPMGBOLM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D99")]
		[Address(RVA = "0xF25E3D", Offset = "0xF25E3D", VA = "0xF25E3D")]
		internal Color ONMKMEGJIDD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D9A")]
		[Address(RVA = "0xF25E5B", Offset = "0xF25E5B", VA = "0xF25E5B")]
		internal Color BAMEONGECJM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D9B")]
		[Address(RVA = "0xF25E79", Offset = "0xF25E79", VA = "0xF25E79")]
		internal Color OPDMNLLABBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D9C")]
		[Address(RVA = "0xF25E97", Offset = "0xF25E97", VA = "0xF25E97")]
		internal Color NDOBCFNEFNL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D9D")]
		[Address(RVA = "0xF25EB5", Offset = "0xF25EB5", VA = "0xF25EB5")]
		internal Color MCDGADBPILM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D9E")]
		[Address(RVA = "0xF25ED3", Offset = "0xF25ED3", VA = "0xF25ED3")]
		internal Color LCPJPFDGBIC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002D9F")]
		[Address(RVA = "0xF25EF1", Offset = "0xF25EF1", VA = "0xF25EF1")]
		internal Color ACGDHNEEDBM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002DA0")]
		[Address(RVA = "0xF25F0F", Offset = "0xF25F0F", VA = "0xF25F0F")]
		internal Color CJBGOJACOAE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002DA1")]
		[Address(RVA = "0xF25F2D", Offset = "0xF25F2D", VA = "0xF25F2D")]
		internal Color MMKEDFLHAHA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002DA2")]
		[Address(RVA = "0xF25F4B", Offset = "0xF25F4B", VA = "0xF25F4B")]
		internal Color CEMBBGGALLB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002DA3")]
		[Address(RVA = "0xF25F69", Offset = "0xF25F69", VA = "0xF25F69")]
		internal Color DOJMAKINLDG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6002DA4")]
		[Address(RVA = "0xF25F87", Offset = "0xF25F87", VA = "0xF25F87")]
		internal Color PIOLIHOBHGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x4000AA7")]
	[SerializeField]
	private static TweenManager m_Instance;

	[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000AA8")]
	[SerializeField]
	private List<ALMIPGPFCJH> m_ActiveTweens;

	[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AA9")]
	private int JHKJGCFELCO;

	[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000AAA")]
	private bool NCBNCCPBLJG;

	[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AAB")]
	[SerializeField]
	private TweenQueue<EBBECGLCIMC> m_TweenFloatQueue;

	[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000AAC")]
	[SerializeField]
	private TweenQueue<LBKDEHEHPDL> m_TweenIntQueue;

	[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AAD")]
	[SerializeField]
	private TweenQueue<OCPEIENGKMF> m_TweenVector2Queue;

	[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000AAE")]
	[SerializeField]
	private TweenQueue<OFENMMPGLHB> m_TweenVector3Queue;

	[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AAF")]
	[SerializeField]
	private TweenQueue<HOCOMMNPHGM> m_TweenVector4Queue;

	[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000AB0")]
	[SerializeField]
	private TweenQueue<PNKKIMHLMIO> m_TweenColorQueue;

	[Token(Token = "0x4000AB1")]
	[CompilerGenerated]
	private static Action<float> JEOAJCDEDBK;

	[Token(Token = "0x170002F2")]
	private static TweenManager CKCJMDCMBGB
	{
		[Token(Token = "0x60028AE")]
		[Address(RVA = "0xF17F33", Offset = "0xF17F33", VA = "0xF17F33")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002F3")]
	public int EOABHOBLLOC
	{
		[Token(Token = "0x60028D7")]
		[Address(RVA = "0xF20FD4", Offset = "0xF20FD4", VA = "0xF20FD4")]
		get
		{
			int num = default;
			int num2 = default;
			return num + num2;
		}
	}

	[Token(Token = "0x170002F4")]
	public int COAMEFEOEPJ
	{
		[Token(Token = "0x60028A7")]
		[Address(RVA = "0xF1DA8D", Offset = "0xF1DA8D", VA = "0xF1DA8D")]
		get
		{
			int result = default;
			return result;
		}
	}

	[Token(Token = "0x170002F5")]
	public int CIMALBGHFAO
	{
		[Token(Token = "0x60028F4")]
		[Address(RVA = "0xF21005", Offset = "0xF21005", VA = "0xF21005")]
		get
		{
			Queue<> queue = default;
			if (queue == null)
			{
			}
			if (queue == null)
			{
			}
			Queue<> queue2 = default;
			if (queue2 == null)
			{
			}
			Queue<> queue3 = default;
			if (queue3 == null)
			{
			}
			if (queue3 == null)
			{
			}
			Queue<> queue4 = default;
			if (queue4 == null)
			{
			}
			Queue<> queue5 = default;
			if (queue5 == null)
			{
			}
			int num2 = default;
			int num = num + num2;
			int num3 = default;
			num2 = num3;
			if (queue5 == null)
			{
			}
			num += num2;
			Queue<> queue6 = default;
			if (queue6 == null)
			{
			}
			int num4 = default;
			return num4 + num;
		}
	}

	[Token(Token = "0x6002870")]
	[Address(RVA = "0xF17755", Offset = "0xF17755", VA = "0xF17755")]
	public static void EBKJOCOMHFF(ALMIPGPFCJH EPEFAPAFIII)
	{
		TweenManager tweenManager = AKIJIOLGDBC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_ActiveTweens == null)
		{
		}
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type == typeFromHandle)
		{
			TweenManager tweenManager2 = JAJMMLBMECC();
			if ((object)tweenManager2 == null)
			{
			}
			if (tweenManager2.m_TweenFloatQueue == null)
			{
			}
			Queue<> queue = default;
			if (queue == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6002871")]
	[Address(RVA = "0xF17BD1", Offset = "0xF17BD1", VA = "0xF17BD1")]
	public static void IHEKFNMBIJD(ALMIPGPFCJH EPEFAPAFIII)
	{
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_ActiveTweens == null)
		{
		}
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type == typeFromHandle)
		{
			TweenManager tweenManager2 = JAJMMLBMECC();
			if ((object)tweenManager2 == null)
			{
			}
			if (tweenManager2.m_TweenFloatQueue == null)
			{
			}
			Queue<> queue = default;
			if (queue == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6002872")]
	[Address(RVA = "0xF17DA5", Offset = "0xF17DA5", VA = "0xF17DA5")]
	public static int TweenVector3Custom(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Func<Vector3> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector3Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002873")]
	[Address(RVA = "0xF18087", Offset = "0xF18087", VA = "0xF18087")]
	public static int TweenVector4Custom(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002874")]
	[Address(RVA = "0xF18215", Offset = "0xF18215", VA = "0xF18215")]
	public static void LKNFKLHCMNP(ALMIPGPFCJH EPEFAPAFIII)
	{
		TweenManager tweenManager = JILEFBJNCMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_ActiveTweens == null)
		{
		}
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type == typeFromHandle)
		{
			TweenManager tweenManager2 = JILEFBJNCMM();
			if ((object)tweenManager2 == null)
			{
			}
			if (tweenManager2.m_TweenFloatQueue == null)
			{
			}
			Queue<> queue = default;
			if (queue == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6002875")]
	[Address(RVA = "0xF1853D", Offset = "0xF1853D", VA = "0xF1853D")]
	public static int TweenVector3(Action<Vector3> LHIFPEHOGPF, Vector3 JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002876")]
	[Address(RVA = "0xF18889", Offset = "0xF18889", VA = "0xF18889")]
	public static int BDMECCKKFBJ(Action<int> LHIFPEHOGPF, int JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002877")]
	[Address(RVA = "0xF18B81", Offset = "0xF18B81", VA = "0xF18B81")]
	public static void HOCGJBBEGLJ(int DBHDLFBECFB, bool AGMPJPEMLAO = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002878")]
	[Address(RVA = "0xF18E06", Offset = "0xF18E06", VA = "0xF18E06")]
	public static int TweenVector3Custom(Action<Vector3> LHIFPEHOGPF, Vector3 JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002879")]
	[Address(RVA = "0xF18FC4", Offset = "0xF18FC4", VA = "0xF18FC4")]
	public static int CACHICAIIDA(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JILEFBJNCMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = JAJMMLBMECC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JILEFBJNCMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x600287A")]
	[Address(RVA = "0x238365", Offset = "0x238365", VA = "0x238365")]
	public static int TweenTweenValueCustom<T>(Action<T> LHIFPEHOGPF, T JGCKIMJFEJC, T OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600287B")]
	[Address(RVA = "0xF19162", Offset = "0xF19162", VA = "0xF19162")]
	public static int PDIPCMKAOCD(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600287C")]
	[Address(RVA = "0xF19431", Offset = "0xF19431", VA = "0xF19431")]
	public static int GJKFAFKDCEK(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600287D")]
	[Address(RVA = "0xF196EC", Offset = "0xF196EC", VA = "0xF196EC")]
	public static int LKIJELIHKPB(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600287E")]
	[Address(RVA = "0x2384AC", Offset = "0x2384AC", VA = "0x2384AC")]
	public static int TweenValue<T>(Action<T> LHIFPEHOGPF, Func<T> JGCKIMJFEJC, Func<T> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		RuntimeTypeHandle handle2 = default;
		Type typeFromHandle2 = Type.GetTypeFromHandle(handle2);
		if (typeFromHandle != typeFromHandle2)
		{
			int num2 = 0;
			RuntimeTypeHandle handle3 = default;
			Type typeFromHandle3 = Type.GetTypeFromHandle(handle3);
			RuntimeTypeHandle handle4 = default;
			Type typeFromHandle4 = Type.GetTypeFromHandle(handle4);
			if (typeFromHandle3 != typeFromHandle4)
			{
				int num3 = 0;
				Type type = default;
				Type type2 = default;
				if (type == type2)
				{
					goto IL_005c;
				}
				int num4 = 0;
				Type type3 = default;
				Type type4 = default;
				if (type3 == type4)
				{
					goto IL_0060;
				}
				int num5 = 0;
				Type type5 = default;
				Type type6 = default;
				if (type5 == type6)
				{
					goto IL_0064;
				}
				int num6 = 0;
				Type type7 = default;
				Type type8 = default;
				if (type7 == type8)
				{
					goto IL_0068;
				}
				int num7 = 0;
			}
		}
		int num9 = default;
		int num8 = num9;
		goto IL_005c;
		IL_0068:
		int result = default;
		return result;
		IL_0064:
		int num10 = default;
		num8 = num10;
		goto IL_0068;
		IL_005c:
		int num11 = default;
		num8 = num11;
		goto IL_0060;
		IL_0060:
		int num12 = default;
		num8 = num12;
		goto IL_0064;
	}

	[Token(Token = "0x600287F")]
	[Address(RVA = "0xF1980D", Offset = "0xF1980D", VA = "0xF1980D")]
	public static int IGJAELPEMNB(Action<Vector4> LHIFPEHOGPF, Vector4 JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002880")]
	[Address(RVA = "0xF19B45", Offset = "0xF19B45", VA = "0xF19B45")]
	public static int PBOFCEMFPDF(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002881")]
	[Address(RVA = "0xF19E0C", Offset = "0xF19E0C", VA = "0xF19E0C")]
	public static int KPMPMFFFCBL(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002882")]
	[Address(RVA = "0xF1A0BA", Offset = "0xF1A0BA", VA = "0xF1A0BA")]
	public static int TweenInt(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002883")]
	[Address(RVA = "0xF1A1D3", Offset = "0xF1A1D3", VA = "0xF1A1D3")]
	public static int TweenColorCustom(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002884")]
	[Address(RVA = "0xF1A4A2", Offset = "0xF1A4A2", VA = "0xF1A4A2")]
	public static int DKAIHKGMOBG(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JILEFBJNCMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)EJGJCBEBAMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)JILEFBJNCMM() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002885")]
	[Address(RVA = "0x239E39", Offset = "0x239E39", VA = "0x239E39")]
	public static int TweenValueCustom<T>(Action<T> LHIFPEHOGPF, Func<T> JGCKIMJFEJC, T OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		if (CGIPCDNBBLH == null)
		{
		}
		IntPtr ptr = CGIPCDNBBLH.m_Ptr;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6002886")]
	[Address(RVA = "0xF1A783", Offset = "0xF1A783", VA = "0xF1A783")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002887")]
	[Address(RVA = "0xF1A866", Offset = "0xF1A866", VA = "0xF1A866")]
	public static int TweenVector4(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002888")]
	[Address(RVA = "0xF1AB35", Offset = "0xF1AB35", VA = "0xF1AB35")]
	public static void ODIENEJBPHH(int DBHDLFBECFB, bool AGMPJPEMLAO = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002889")]
	[Address(RVA = "0xF1AC65", Offset = "0xF1AC65", VA = "0xF1AC65")]
	public static int ALILIPPMLBH(Action<Vector4> LHIFPEHOGPF, Vector4 JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[SpecialName]
	[Token(Token = "0x600288A")]
	[Address(RVA = "0xF183E9", Offset = "0xF183E9", VA = "0xF183E9")]
	private static TweenManager JILEFBJNCMM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600288B")]
	[Address(RVA = "0xF1AE36", Offset = "0xF1AE36", VA = "0xF1AE36")]
	public static int GEEGNDGIGAL(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = OBBBGOBMBHA();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = EJGJCBEBAMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)AKIJIOLGDBC() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x600288C")]
	[Address(RVA = "0xF1AFC3", Offset = "0xF1AFC3", VA = "0xF1AFC3")]
	public static int MJDFCNFGJMJ(Action<int> LHIFPEHOGPF, int JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600288D")]
	[Address(RVA = "0xF1B295", Offset = "0xF1B295", VA = "0xF1B295")]
	public static int BMFBLLJNKMJ(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600288E")]
	[Address(RVA = "0xF1B423", Offset = "0xF1B423", VA = "0xF1B423")]
	public static int TweenVector2(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600288F")]
	[Address(RVA = "0xF1B719", Offset = "0xF1B719", VA = "0xF1B719")]
	private void APBAMMNLHAJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002890")]
	[Address(RVA = "0xF1B7FC", Offset = "0xF1B7FC", VA = "0xF1B7FC")]
	public static int GBGOIOJCOFO(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JILEFBJNCMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JILEFBJNCMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)JILEFBJNCMM() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002891")]
	[Address(RVA = "0xF1B98A", Offset = "0xF1B98A", VA = "0xF1B98A")]
	public static int TweenInt(Action<int> LHIFPEHOGPF, int JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002892")]
	[Address(RVA = "0xF1BACE", Offset = "0xF1BACE", VA = "0xF1BACE")]
	public static int JNNOJJBOKEF(Action<float> LHIFPEHOGPF, float JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002893")]
	[Address(RVA = "0xF1BDAF", Offset = "0xF1BDAF", VA = "0xF1BDAF")]
	public static int HFDLOIFIGPG(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002894")]
	[Address(RVA = "0xF1C03F", Offset = "0xF1C03F", VA = "0xF1C03F")]
	public static int TweenFloatCustom(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002895")]
	[Address(RVA = "0xF189F3", Offset = "0xF189F3", VA = "0xF189F3")]
	public static int TweenInt(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, Func<int> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenIntQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002896")]
	[Address(RVA = "0xF1C2C4", Offset = "0xF1C2C4", VA = "0xF1C2C4")]
	public static int NGFBFAJOJJC(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002897")]
	[Address(RVA = "0xF1C3BF", Offset = "0xF1C3BF", VA = "0xF1C3BF")]
	public static int TweenVector2Custom(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002898")]
	[Address(RVA = "0xF1C54D", Offset = "0xF1C54D", VA = "0xF1C54D")]
	[CompilerGenerated]
	private static void NBJAGKJKEBM(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x6002899")]
	[Address(RVA = "0xF1C54E", Offset = "0xF1C54E", VA = "0xF1C54E")]
	public static int KBDMPPJIFDG(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, Func<int> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = AKIJIOLGDBC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenIntQueue == null)
		{
		}
		TweenManager tweenManager2 = JAJMMLBMECC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x600289A")]
	[Address(RVA = "0xF1C6DC", Offset = "0xF1C6DC", VA = "0xF1C6DC")]
	public static int JNEIBBACENL(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600289B")]
	[Address(RVA = "0xF1C7D3", Offset = "0xF1C7D3", VA = "0xF1C7D3")]
	public static int DKEJLLPFFIG(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JILEFBJNCMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = EJGJCBEBAMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JILEFBJNCMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)EJGJCBEBAMM() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x600289C")]
	[Address(RVA = "0xF1C960", Offset = "0xF1C960", VA = "0xF1C960")]
	public static int DCELJACKDOK(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600289D")]
	[Address(RVA = "0xF1CC26", Offset = "0xF1CC26", VA = "0xF1CC26")]
	public static int CGCOKIKOMCN(Action<Vector4> LHIFPEHOGPF, Vector4 JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600289E")]
	[Address(RVA = "0x238CD3", Offset = "0x238CD3", VA = "0x238CD3")]
	public static int TweenValue<T>(Action<T> LHIFPEHOGPF, T JGCKIMJFEJC, T OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600289F")]
	[Address(RVA = "0xF1CDD1", Offset = "0xF1CDD1", VA = "0xF1CDD1")]
	public static int KIKIFGKHAGF(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = EJGJCBEBAMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = OBBBGOBMBHA();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)OBBBGOBMBHA() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)JILEFBJNCMM() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028A0")]
	[Address(RVA = "0xF1CF6F", Offset = "0xF1CF6F", VA = "0xF1CF6F")]
	public static int OJNFHMFGLLF(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028A1")]
	[Address(RVA = "0xF1D066", Offset = "0xF1D066", VA = "0xF1D066")]
	public static int CKPGGCEFMNG(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028A2")]
	[Address(RVA = "0xF1D311", Offset = "0xF1D311", VA = "0xF1D311")]
	public static int ACLABCMJFGM(Action<Vector3> LHIFPEHOGPF, Vector3 JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028A3")]
	[Address(RVA = "0x238BE5", Offset = "0x238BE5", VA = "0x238BE5")]
	public static int TweenValue<T>(Action<T> LHIFPEHOGPF, Func<T> JGCKIMJFEJC, T OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		while (true)
		{
			if (BOLOAFGBLKB == 0f)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60028A4")]
	[Address(RVA = "0xF1D4A9", Offset = "0xF1D4A9", VA = "0xF1D4A9")]
	public static int GJECDOLPODH(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028A5")]
	[Address(RVA = "0xF1D72E", Offset = "0xF1D72E", VA = "0xF1D72E")]
	public static int FAIJLHMAJNF(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JILEFBJNCMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = JAJMMLBMECC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)JILEFBJNCMM() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028A6")]
	[Address(RVA = "0xF1D8BC", Offset = "0xF1D8BC", VA = "0xF1D8BC")]
	public static int TweenColorCustom(Action<Color> LHIFPEHOGPF, Color JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028A8")]
	[Address(RVA = "0xF1DAF0", Offset = "0xF1DAF0", VA = "0xF1DAF0")]
	private void DIEHBIDBLPP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028A9")]
	[Address(RVA = "0xF1DBCE", Offset = "0xF1DBCE", VA = "0xF1DBCE")]
	public static int TweenFloat(Action<float> LHIFPEHOGPF, float JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028AA")]
	[Address(RVA = "0xF1DD22", Offset = "0xF1DD22", VA = "0xF1DD22")]
	public static int LNGBLBABCMD(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = OBBBGOBMBHA();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = JAJMMLBMECC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JAJMMLBMECC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028AB")]
	[Address(RVA = "0xF1DEAF", Offset = "0xF1DEAF", VA = "0xF1DEAF")]
	public static int ALICDKBKMPC(Action<float> LHIFPEHOGPF, float JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028AC")]
	[Address(RVA = "0xF1E191", Offset = "0xF1E191", VA = "0xF1E191")]
	public static int TimedCallback(float HIFDILDAMNE, Action PFJHNBDHDAN)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028AD")]
	[Address(RVA = "0xF1E272", Offset = "0xF1E272", VA = "0xF1E272")]
	public static int FHJDIIJJLNG(Action<int> LHIFPEHOGPF, int JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028AF")]
	[Address(RVA = "0xF1E3B6", Offset = "0xF1E3B6", VA = "0xF1E3B6")]
	public static bool TweenIsActive(int DBHDLFBECFB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028B0")]
	[Address(RVA = "0xF1A314", Offset = "0xF1A314", VA = "0xF1A314")]
	public static int TweenColorCustom(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028B1")]
	[Address(RVA = "0xF1BEA2", Offset = "0xF1BEA2", VA = "0xF1BEA2")]
	public static int ELHIKLJFDFI(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, Func<int> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = EJGJCBEBAMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenIntQueue == null)
		{
		}
		TweenManager tweenManager2 = EJGJCBEBAMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028B2")]
	[Address(RVA = "0xF1E4B0", Offset = "0xF1E4B0", VA = "0xF1E4B0")]
	public static int GBIEENNLDLH(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028B3")]
	[Address(RVA = "0xF1E7A6", Offset = "0xF1E7A6", VA = "0xF1E7A6")]
	public static int HDEEPCDGBNP(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = JAJMMLBMECC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)JAJMMLBMECC() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028B4")]
	[Address(RVA = "0xF1E933", Offset = "0xF1E933", VA = "0xF1E933")]
	public static int KEHLCHGFBFG(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028B5")]
	[Address(RVA = "0xF1EA26", Offset = "0xF1EA26", VA = "0xF1EA26")]
	public static int TweenVector4Custom(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028B6")]
	[Address(RVA = "0xF1EB41", Offset = "0xF1EB41", VA = "0xF1EB41")]
	public static int DCLKCGANKBF(float HIFDILDAMNE, Action PFJHNBDHDAN)
	{
		int result = default;
		return result;
	}

	[Token(Token = "0x60028B7")]
	[Address(RVA = "0xF1EC2B", Offset = "0xF1EC2B", VA = "0xF1EC2B")]
	public static void NFEIEGGCFCH(int DBHDLFBECFB, bool AGMPJPEMLAO = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028B8")]
	[Address(RVA = "0xF1ED5C", Offset = "0xF1ED5C", VA = "0xF1ED5C")]
	public static int CIJLMHLNFGI(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028B9")]
	[Address(RVA = "0xF1EE6F", Offset = "0xF1EE6F", VA = "0xF1EE6F")]
	public static int HBJNPDKOIAD(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028BA")]
	[Address(RVA = "0xF1EF6A", Offset = "0xF1EF6A", VA = "0xF1EF6A")]
	public static int PFCNOCPCKDJ(Action<Vector4> LHIFPEHOGPF, Vector4 JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028BB")]
	[Address(RVA = "0xF1E618", Offset = "0xF1E618", VA = "0xF1E618")]
	public static int LKPBCLMBECM(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = AKIJIOLGDBC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028BC")]
	[Address(RVA = "0xF1F2A3", Offset = "0xF1F2A3", VA = "0xF1F2A3")]
	public static int CDOBLHFIDJN(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028BD")]
	[Address(RVA = "0xF1F534", Offset = "0xF1F534", VA = "0xF1F534")]
	public static int TweenFloat(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028BE")]
	[Address(RVA = "0xF1F62B", Offset = "0xF1F62B", VA = "0xF1F62B")]
	public static int AGDMCPGONFJ(Action<Color> LHIFPEHOGPF, Color JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[SpecialName]
	[Token(Token = "0x60028BF")]
	[Address(RVA = "0xF17A7D", Offset = "0xF17A7D", VA = "0xF17A7D")]
	private static TweenManager JAJMMLBMECC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028C0")]
	[Address(RVA = "0xF1F7D6", Offset = "0xF1F7D6", VA = "0xF1F7D6")]
	public static int TweenIntCustom(Action<int> LHIFPEHOGPF, int JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028C1")]
	[Address(RVA = "0xF1FACE", Offset = "0xF1FACE", VA = "0xF1FACE")]
	public static int APBGNCKEOHC(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028C2")]
	[Address(RVA = "0xF1FC36", Offset = "0xF1FC36", VA = "0xF1FC36")]
	public static int TweenVector2(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028C3")]
	[Address(RVA = "0xF199B8", Offset = "0xF199B8", VA = "0xF199B8")]
	public static int EHDLLJKIGLL(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = OBBBGOBMBHA();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)JAJMMLBMECC() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028C4")]
	[Address(RVA = "0xF1FD31", Offset = "0xF1FD31", VA = "0xF1FD31")]
	public static int OKEENBPAIBN(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[SpecialName]
	[Token(Token = "0x60028C5")]
	[Address(RVA = "0xF18CB2", Offset = "0xF18CB2", VA = "0xF18CB2")]
	private static TweenManager OBBBGOBMBHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028C6")]
	[Address(RVA = "0xF1FFE1", Offset = "0xF1FFE1", VA = "0xF1FFE1")]
	public static int OINCDIEECND(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)OBBBGOBMBHA() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028C7")]
	[Address(RVA = "0xF2016F", Offset = "0xF2016F", VA = "0xF2016F")]
	public static int CMKGECPBMDI(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028C8")]
	[Address(RVA = "0xF1954E", Offset = "0xF1954E", VA = "0xF1954E")]
	public static int ADLDIEMENDB(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = AKIJIOLGDBC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JAJMMLBMECC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028C9")]
	[Address(RVA = "0x239700", Offset = "0x239700", VA = "0x239700")]
	public static int TweenValueCustom<T>(Action<T> LHIFPEHOGPF, Func<T> JGCKIMJFEJC, Func<T> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		RuntimeTypeHandle handle2 = default;
		Type typeFromHandle2 = Type.GetTypeFromHandle(handle2);
		if (typeFromHandle != typeFromHandle2)
		{
			int num2 = 0;
			RuntimeTypeHandle handle3 = default;
			Type typeFromHandle3 = Type.GetTypeFromHandle(handle3);
			RuntimeTypeHandle handle4 = default;
			Type typeFromHandle4 = Type.GetTypeFromHandle(handle4);
			if (typeFromHandle3 != typeFromHandle4)
			{
				int num3 = 0;
				Type type = default;
				Type type2 = default;
				if (type == type2)
				{
					goto IL_005c;
				}
				int num4 = 0;
				Type type3 = default;
				Type type4 = default;
				if (type3 == type4)
				{
					goto IL_0060;
				}
				int num5 = 0;
				Type type5 = default;
				Type type6 = default;
				if (type5 == type6)
				{
					goto IL_0064;
				}
				int num6 = 0;
				Type type7 = default;
				Type type8 = default;
				if (type7 == type8)
				{
					goto IL_0068;
				}
				int num7 = 0;
			}
		}
		int num9 = default;
		int num8 = num9;
		goto IL_005c;
		IL_0068:
		int result = default;
		return result;
		IL_0064:
		int num10 = default;
		num8 = num10;
		goto IL_0068;
		IL_005c:
		int num11 = default;
		num8 = num11;
		goto IL_0060;
		IL_0060:
		int num12 = default;
		num8 = num12;
		goto IL_0064;
	}

	[Token(Token = "0x60028CA")]
	[Address(RVA = "0xF2028A", Offset = "0xF2028A", VA = "0xF2028A")]
	public static int KEIIBHDOHJM(Action<Color> LHIFPEHOGPF, Color JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028CB")]
	[Address(RVA = "0xF20435", Offset = "0xF20435", VA = "0xF20435")]
	private static void GHMMIKCAJBL(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x60028CC")]
	[Address(RVA = "0xF20436", Offset = "0xF20436", VA = "0xF20436")]
	public static int BPBJFEFKDEC(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JAJMMLBMECC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028CD")]
	[Address(RVA = "0xF205D4", Offset = "0xF205D4", VA = "0xF205D4")]
	public static int TweenColor(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028CE")]
	[Address(RVA = "0xF20762", Offset = "0xF20762", VA = "0xF20762")]
	public static int BIFBBCLCIDK(float HIFDILDAMNE, Action PFJHNBDHDAN)
	{
		int result = default;
		return result;
	}

	[Token(Token = "0x60028CF")]
	[Address(RVA = "0xF2084C", Offset = "0xF2084C", VA = "0xF2084C")]
	public static int BINCDNODAHD(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028D0")]
	[Address(RVA = "0xF20ACD", Offset = "0xF20ACD", VA = "0xF20ACD")]
	public static int PAONGIFBEGC(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028D1")]
	[Address(RVA = "0xF20BE8", Offset = "0xF20BE8", VA = "0xF20BE8")]
	private static void LNOGLDBEFFJ(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x60028D2")]
	[Address(RVA = "0xF1C136", Offset = "0xF1C136", VA = "0xF1C136")]
	public static int TweenFloatCustom(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[SpecialName]
	[Token(Token = "0x60028D3")]
	[Address(RVA = "0xF17929", Offset = "0xF17929", VA = "0xF17929")]
	private static TweenManager AKIJIOLGDBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028D4")]
	[Address(RVA = "0xF20BE9", Offset = "0xF20BE9", VA = "0xF20BE9")]
	public static int PJGJBOJJJLK(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028D5")]
	[Address(RVA = "0xF20D51", Offset = "0xF20D51", VA = "0xF20D51")]
	public static int AHMGOGIOBHJ(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = OBBBGOBMBHA();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028D6")]
	[Address(RVA = "0xF20EDF", Offset = "0xF20EDF", VA = "0xF20EDF")]
	public static ALMIPGPFCJH ICHDEHHPIHH(int DBHDLFBECFB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028D8")]
	[Address(RVA = "0xF21233", Offset = "0xF21233", VA = "0xF21233")]
	public static int TweenVector3(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028D9")]
	[Address(RVA = "0xF1E003", Offset = "0xF1E003", VA = "0xF1E003")]
	public static int GCHKBNCDIAN(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = OBBBGOBMBHA();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JILEFBJNCMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)AKIJIOLGDBC() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028DA")]
	[Address(RVA = "0xF21346", Offset = "0xF21346", VA = "0xF21346")]
	public static int BJHHEOLHCGB(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = AKIJIOLGDBC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)EJGJCBEBAMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)JILEFBJNCMM() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028DB")]
	[Address(RVA = "0xF214E3", Offset = "0xF214E3", VA = "0xF214E3")]
	public static void Release(ALMIPGPFCJH EPEFAPAFIII)
	{
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_ActiveTweens == null)
		{
		}
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type == typeFromHandle)
		{
			TweenManager tweenManager2 = CKCJMDCMBGB;
			if ((object)tweenManager2 == null)
			{
			}
			if (tweenManager2.m_TweenFloatQueue == null)
			{
			}
			Queue<> queue = default;
			if (queue == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x60028DC")]
	[Address(RVA = "0xF216B7", Offset = "0xF216B7", VA = "0xF216B7")]
	public static ALMIPGPFCJH GetAutoTween(int DBHDLFBECFB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028DD")]
	[Address(RVA = "0xF217AC", Offset = "0xF217AC", VA = "0xF217AC")]
	public static int NOAGGKCCNNF(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028DE")]
	[Address(RVA = "0xF218C7", Offset = "0xF218C7", VA = "0xF218C7")]
	public static int TweenColor(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028DF")]
	[Address(RVA = "0xF21A08", Offset = "0xF21A08", VA = "0xF21A08")]
	public static int TweenVector4(Action<Vector4> LHIFPEHOGPF, Vector4 JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028E0")]
	[Address(RVA = "0xF21BB3", Offset = "0xF21BB3", VA = "0xF21BB3")]
	public static int TweenVector4Custom(Action<Vector4> LHIFPEHOGPF, Vector4 JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028E1")]
	[Address(RVA = "0xF21D5E", Offset = "0xF21D5E", VA = "0xF21D5E")]
	public static ALMIPGPFCJH EEDKEIBOPOL(int DBHDLFBECFB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028E2")]
	[Address(RVA = "0xF21E53", Offset = "0xF21E53", VA = "0xF21E53")]
	public static int MHBMNNBOOHK(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028E3")]
	[Address(RVA = "0xF21F6E", Offset = "0xF21F6E", VA = "0xF21F6E")]
	public static int TweenColor(Action<Color> LHIFPEHOGPF, Color JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028E4")]
	[Address(RVA = "0xF1F396", Offset = "0xF1F396", VA = "0xF1F396")]
	public static int EGPLKECINOL(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, Func<int> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenIntQueue == null)
		{
		}
		TweenManager tweenManager2 = OBBBGOBMBHA();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JAJMMLBMECC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)AKIJIOLGDBC() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028E5")]
	[Address(RVA = "0xF2213F", Offset = "0xF2213F", VA = "0xF2213F")]
	public static int CJHFOKIODEA(Action<Vector4> LHIFPEHOGPF, Vector4 JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028E6")]
	[Address(RVA = "0xF222EA", Offset = "0xF222EA", VA = "0xF222EA")]
	public static int EAGLKFDEFJP(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = OBBBGOBMBHA();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[SpecialName]
	[Token(Token = "0x60028E7")]
	[Address(RVA = "0xF1A62F", Offset = "0xF1A62F", VA = "0xF1A62F")]
	private static TweenManager EJGJCBEBAMM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028E8")]
	[Address(RVA = "0xF2093F", Offset = "0xF2093F", VA = "0xF2093F")]
	public static int OLKCMDCNIHC(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, Func<int> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenIntQueue == null)
		{
		}
		TweenManager tweenManager2 = EJGJCBEBAMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)EJGJCBEBAMM() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028E9")]
	[Address(RVA = "0xF22477", Offset = "0xF22477", VA = "0xF22477")]
	public static int NNJNGGMKEHI(Action<Color> LHIFPEHOGPF, Func<Color> JGCKIMJFEJC, Func<Color> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = EJGJCBEBAMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenColorQueue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028EA")]
	[Address(RVA = "0xF1B58B", Offset = "0xF1B58B", VA = "0xF1B58B")]
	public static int TweenVector2(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028EB")]
	[Address(RVA = "0xF22605", Offset = "0xF22605", VA = "0xF22605")]
	public static int TweenIntCustom(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028EC")]
	[Address(RVA = "0xF19C7E", Offset = "0xF19C7E", VA = "0xF19C7E")]
	public static int KHLCAJCLKNB(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Func<Vector3> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JILEFBJNCMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector3Queue == null)
		{
		}
		TweenManager tweenManager2 = JAJMMLBMECC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)OBBBGOBMBHA() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)EJGJCBEBAMM() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028ED")]
	[Address(RVA = "0xF226F8", Offset = "0xF226F8", VA = "0xF226F8")]
	public static int BAMGBPCFAIH(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028EE")]
	[Address(RVA = "0xF227EF", Offset = "0xF227EF", VA = "0xF227EF")]
	private void BBFMIMLAAEH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60028EF")]
	[Address(RVA = "0xF228D3", Offset = "0xF228D3", VA = "0xF228D3")]
	public static int CNKPNBFEBIP(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028F0")]
	[Address(RVA = "0xF22A61", Offset = "0xF22A61", VA = "0xF22A61")]
	public static int PNLBONLGLNN(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028F1")]
	[Address(RVA = "0xF1BC22", Offset = "0xF1BC22", VA = "0xF1BC22")]
	public static int JHEOPAIEEDD(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = EJGJCBEBAMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)EJGJCBEBAMM() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028F2")]
	[Address(RVA = "0xF22B58", Offset = "0xF22B58", VA = "0xF22B58")]
	public static int BNGJIGHOIPA(Action<float> LHIFPEHOGPF, float JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028F3")]
	[Address(RVA = "0xF19F2D", Offset = "0xF19F2D", VA = "0xF19F2D")]
	public static int BDAGEGCNKDB(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = OBBBGOBMBHA();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028F5")]
	[Address(RVA = "0xF22CAC", Offset = "0xF22CAC", VA = "0xF22CAC")]
	public static void KLKAFOKHDOD(ALMIPGPFCJH EPEFAPAFIII)
	{
		TweenManager tweenManager = OBBBGOBMBHA();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_ActiveTweens == null)
		{
		}
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type == typeFromHandle)
		{
			TweenManager tweenManager2 = EJGJCBEBAMM();
			if ((object)tweenManager2 == null)
			{
			}
			if (tweenManager2.m_TweenFloatQueue == null)
			{
			}
			Queue<> queue = default;
			if (queue == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x60028F6")]
	[Address(RVA = "0xF22E80", Offset = "0xF22E80", VA = "0xF22E80")]
	public static int BIGMKOBJLBJ(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Func<Vector3> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector3Queue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)OBBBGOBMBHA() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028F7")]
	[Address(RVA = "0xF192A3", Offset = "0xF192A3", VA = "0xF192A3")]
	public static int AHIDBGGNNIG(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = EJGJCBEBAMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028F8")]
	[Address(RVA = "0xF1F940", Offset = "0xF1F940", VA = "0xF1F940")]
	public static int TweenIntCustom(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, Func<int> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenIntQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028F9")]
	[Address(RVA = "0xF2300D", Offset = "0xF2300D", VA = "0xF2300D")]
	public static int KFLAIFLIJGI(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Func<Vector2> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector2Queue == null)
		{
		}
		TweenManager tweenManager2 = OBBBGOBMBHA();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JAJMMLBMECC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)AKIJIOLGDBC() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028FA")]
	[Address(RVA = "0xF2319A", Offset = "0xF2319A", VA = "0xF2319A")]
	public static int MPPJHLOEIAI(Action<int> LHIFPEHOGPF, int JGCKIMJFEJC, int OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028FB")]
	[Address(RVA = "0xF1D183", Offset = "0xF1D183", VA = "0xF1D183")]
	public static int CLHHMGBEINJ(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JILEFBJNCMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)JILEFBJNCMM() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028FC")]
	[Address(RVA = "0xF232DE", Offset = "0xF232DE", VA = "0xF232DE")]
	public static int NEPJMPOIOCO(float HIFDILDAMNE, Action PFJHNBDHDAN)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x60028FD")]
	[Address(RVA = "0xF233C2", Offset = "0xF233C2", VA = "0xF233C2")]
	public TweenManager()
	{
	}

	[Token(Token = "0x60028FE")]
	[Address(RVA = "0xF186FB", Offset = "0xF186FB", VA = "0xF186FB")]
	public static int TweenVector3(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Func<Vector3> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector3Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x60028FF")]
	[Address(RVA = "0xF2353A", Offset = "0xF2353A", VA = "0xF2353A")]
	public static int COKODGHOEMJ(Action<Vector3> LHIFPEHOGPF, Vector3 JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002900")]
	[Address(RVA = "0xF1CA99", Offset = "0xF1CA99", VA = "0xF1CA99")]
	public static int PPNKFJEJEEO(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Func<Vector3> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector3Queue == null)
		{
		}
		TweenManager tweenManager2 = EJGJCBEBAMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)OBBBGOBMBHA() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002901")]
	[Address(RVA = "0xF1A9A7", Offset = "0xF1A9A7", VA = "0xF1A9A7")]
	public static int TweenVector4(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002902")]
	[Address(RVA = "0xF236D2", Offset = "0xF236D2", VA = "0xF236D2")]
	public static int JJJKGMALMCG(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002903")]
	[Address(RVA = "0xF237E5", Offset = "0xF237E5", VA = "0xF237E5")]
	public static int IDDKGCKGDKL(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002904")]
	[Address(RVA = "0xF238DC", Offset = "0xF238DC", VA = "0xF238DC")]
	private void LCDGAKJLDPL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002905")]
	[Address(RVA = "0xF239BA", Offset = "0xF239BA", VA = "0xF239BA")]
	public static int TweenFloatCustom(Action<float> LHIFPEHOGPF, float JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002906")]
	[Address(RVA = "0xF23B0E", Offset = "0xF23B0E", VA = "0xF23B0E")]
	public static int AOKILBJFOAN(Action<Vector3> LHIFPEHOGPF, Vector3 JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002907")]
	[Address(RVA = "0xF23CA6", Offset = "0xF23CA6", VA = "0xF23CA6")]
	public static int BGHCAMJELBE(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002908")]
	[Address(RVA = "0xF23E0E", Offset = "0xF23E0E", VA = "0xF23E0E")]
	public static int FMJCBLILBNK(float HIFDILDAMNE, Action PFJHNBDHDAN)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002909")]
	[Address(RVA = "0xF23EF2", Offset = "0xF23EF2", VA = "0xF23EF2")]
	public static int DLNNIHIJCBA(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Vector4 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600290A")]
	[Address(RVA = "0xF2400D", Offset = "0xF2400D", VA = "0xF2400D")]
	private static void JJIKNDDJGLA(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x600290B")]
	[Address(RVA = "0xF2400E", Offset = "0xF2400E", VA = "0xF2400E")]
	public static int NKJNLFAOAGC(Action<Color> LHIFPEHOGPF, Color JGCKIMJFEJC, Color OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x600290C")]
	[Address(RVA = "0xF1B107", Offset = "0xF1B107", VA = "0xF1B107")]
	public static int ONODONKFBMD(Action<int> LHIFPEHOGPF, Func<int> JGCKIMJFEJC, Func<int> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenIntQueue == null)
		{
		}
		TweenManager tweenManager2 = AKIJIOLGDBC();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)AKIJIOLGDBC() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)JILEFBJNCMM() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x600290D")]
	[Address(RVA = "0xF1F115", Offset = "0xF1F115", VA = "0xF1F115")]
	public static int DCJGGINBOOO(Action<Vector4> LHIFPEHOGPF, Func<Vector4> JGCKIMJFEJC, Func<Vector4> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = OBBBGOBMBHA();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector4Queue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)JILEFBJNCMM() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)EJGJCBEBAMM() == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x600290E")]
	[Address(RVA = "0xF241B9", Offset = "0xF241B9", VA = "0xF241B9")]
	public static void JKPJBMFBGBN(ALMIPGPFCJH EPEFAPAFIII)
	{
		TweenManager tweenManager = JAJMMLBMECC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_ActiveTweens == null)
		{
		}
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type == typeFromHandle)
		{
			TweenManager tweenManager2 = JAJMMLBMECC();
			if ((object)tweenManager2 == null)
			{
			}
			if (tweenManager2.m_TweenFloatQueue == null)
			{
			}
			Queue<> queue = default;
			if (queue == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x600290F")]
	[Address(RVA = "0xF2438D", Offset = "0xF2438D", VA = "0xF2438D")]
	public static int TweenVector2Custom(Action<Vector2> LHIFPEHOGPF, Func<Vector2> JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002910")]
	[Address(RVA = "0xF1FE44", Offset = "0xF1FE44", VA = "0xF1FE44")]
	public static int FHMBNPINHCJ(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Func<Vector3> OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = AKIJIOLGDBC();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenVector3Queue == null)
		{
		}
		TweenManager tweenManager2 = JILEFBJNCMM();
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)OBBBGOBMBHA() != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		if ((object)EJGJCBEBAMM() == null)
		{
		}
		if (!CLINDMPKINE)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002911")]
	[Address(RVA = "0xF1D5A0", Offset = "0xF1D5A0", VA = "0xF1D5A0")]
	public static int TweenFloat(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, Func<float> OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		//IL_0038: Invalid comparison between VT and I4
		TweenManager tweenManager = CKCJMDCMBGB;
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_TweenFloatQueue == null)
		{
		}
		TweenManager tweenManager2 = CKCJMDCMBGB;
		if ((object)tweenManager2 == null)
		{
		}
		int jHKJGCFELCO = tweenManager2.JHKJGCFELCO;
		if ((object)CKCJMDCMBGB != null)
		{
		}
		int num = 0;
		int num2 = 0;
		_00210 val = default;
		if (val == (_00210)(object)0)
		{
		}
		int num3 = 0;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if (MBDHNIEPNPC == CGNCDIOFOAE.JFJCDFKGGKN.Custom)
		{
		}
		return jHKJGCFELCO;
	}

	[Token(Token = "0x6002912")]
	[Address(RVA = "0xF24488", Offset = "0xF24488", VA = "0xF24488")]
	public static int TweenVector3Custom(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002913")]
	[Address(RVA = "0xF2459B", Offset = "0xF2459B", VA = "0xF2459B")]
	public static int JEDBKMJAKMP(Action<float> LHIFPEHOGPF, Func<float> JGCKIMJFEJC, float OFAEELCGGAL, float HIFDILDAMNE, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false, CGNCDIOFOAE.JFJCDFKGGKN MBDHNIEPNPC = CGNCDIOFOAE.JFJCDFKGGKN.EaseOutQuint)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002914")]
	[Address(RVA = "0xF24692", Offset = "0xF24692", VA = "0xF24692")]
	public static int HLLNAMHKGFN(Action<Vector3> LHIFPEHOGPF, Func<Vector3> JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002915")]
	[Address(RVA = "0xF247A5", Offset = "0xF247A5", VA = "0xF247A5")]
	public static int TweenVector2Custom(Action<Vector2> LHIFPEHOGPF, Vector2 JGCKIMJFEJC, Vector2 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int result = default;
		return result;
	}

	[Token(Token = "0x6002916")]
	[Address(RVA = "0xF2490D", Offset = "0xF2490D", VA = "0xF2490D")]
	public static void EndTween(int DBHDLFBECFB, bool AGMPJPEMLAO = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002917")]
	[Address(RVA = "0xF24A32", Offset = "0xF24A32", VA = "0xF24A32")]
	public static void OJIBECBILJO(ALMIPGPFCJH EPEFAPAFIII)
	{
		TweenManager tweenManager = EJGJCBEBAMM();
		if ((object)tweenManager == null)
		{
		}
		if (tweenManager.m_ActiveTweens == null)
		{
		}
		int num = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type == typeFromHandle)
		{
			TweenManager tweenManager2 = OBBBGOBMBHA();
			if ((object)tweenManager2 == null)
			{
			}
			if (tweenManager2.m_TweenFloatQueue == null)
			{
			}
			Queue<> queue = default;
			if (queue == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6002918")]
	[Address(RVA = "0xF24C06", Offset = "0xF24C06", VA = "0xF24C06")]
	private static void DNNBFAIOPGD(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x6002919")]
	[Address(RVA = "0xF24C07", Offset = "0xF24C07", VA = "0xF24C07")]
	public static int MOPMDACOEGN(Action<Vector3> LHIFPEHOGPF, Vector3 JGCKIMJFEJC, Vector3 OFAEELCGGAL, float HIFDILDAMNE, AnimationCurve CGIPCDNBBLH, [Optional][DefaultParameterValue(0f)] float BOLOAFGBLKB, [Optional] Action PFJHNBDHDAN, bool CLINDMPKINE = false)
	{
		int num = 0;
		int result = default;
		return result;
	}
}
