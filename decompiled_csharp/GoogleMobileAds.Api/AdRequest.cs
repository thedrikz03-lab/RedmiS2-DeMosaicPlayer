using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Api.Mediation;

namespace GoogleMobileAds.Api;

[Token(Token = "0x2000059")]
public class AdRequest
{
	[Token(Token = "0x200005A")]
	public class Builder
	{
		[Token(Token = "0x17000056")]
		internal List<string> TestDevices
		{
			[Token(Token = "0x600034E")]
			[Address(RVA = "0x8AB001", Offset = "0x8AB001", VA = "0x8AB001")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x600034F")]
			[Address(RVA = "0x8AB1EA", Offset = "0x8AB1EA", VA = "0x8AB1EA")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000057")]
		internal HashSet<string> Keywords
		{
			[Token(Token = "0x6000350")]
			[Address(RVA = "0x8AB015", Offset = "0x8AB015", VA = "0x8AB015")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000351")]
			[Address(RVA = "0x8AB1F6", Offset = "0x8AB1F6", VA = "0x8AB1F6")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000058")]
		internal DateTime? Birthday
		{
			[Token(Token = "0x6000352")]
			[Address(RVA = "0x8AB029", Offset = "0x8AB029", VA = "0x8AB029")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000353")]
			[Address(RVA = "0x8AB202", Offset = "0x8AB202", VA = "0x8AB202")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000059")]
		internal Gender? Gender
		{
			[Token(Token = "0x6000354")]
			[Address(RVA = "0x8AB062", Offset = "0x8AB062", VA = "0x8AB062")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000355")]
			[Address(RVA = "0x8AB21D", Offset = "0x8AB21D", VA = "0x8AB21D")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005A")]
		internal bool? ChildDirectedTreatmentTag
		{
			[Token(Token = "0x6000356")]
			[Address(RVA = "0x8AB086", Offset = "0x8AB086", VA = "0x8AB086")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000357")]
			[Address(RVA = "0x8AB22D", Offset = "0x8AB22D", VA = "0x8AB22D")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005B")]
		internal Dictionary<string, string> Extras
		{
			[Token(Token = "0x6000358")]
			[Address(RVA = "0x8AB0A6", Offset = "0x8AB0A6", VA = "0x8AB0A6")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000359")]
			[Address(RVA = "0x8AB23B", Offset = "0x8AB23B", VA = "0x8AB23B")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700005C")]
		internal List<MediationExtras> MediationExtras
		{
			[Token(Token = "0x600035A")]
			[Address(RVA = "0x8AB0BA", Offset = "0x8AB0BA", VA = "0x8AB0BA")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x600035B")]
			[Address(RVA = "0x8AB247", Offset = "0x8AB247", VA = "0x8AB247")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x600034D")]
		[Address(RVA = "0x8AB0CE", Offset = "0x8AB0CE", VA = "0x8AB0CE")]
		public Builder()
		{
			int num = 0;
			int num2 = 0;
		}

		[Token(Token = "0x600035C")]
		[Address(RVA = "0x8AB253", Offset = "0x8AB253", VA = "0x8AB253")]
		public Builder AddKeyword(string keyword)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600035D")]
		[Address(RVA = "0x8AB2C4", Offset = "0x8AB2C4", VA = "0x8AB2C4")]
		public Builder AddTestDevice(string deviceId)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600035E")]
		[Address(RVA = "0x8AB335", Offset = "0x8AB335", VA = "0x8AB335")]
		public AdRequest Build()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600035F")]
		[Address(RVA = "0x8AB393", Offset = "0x8AB393", VA = "0x8AB393")]
		public Builder SetBirthday(DateTime birthday)
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}

		[Token(Token = "0x6000360")]
		[Address(RVA = "0x8AB41E", Offset = "0x8AB41E", VA = "0x8AB41E")]
		public Builder SetGender(Gender gender)
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}

		[Token(Token = "0x6000361")]
		[Address(RVA = "0x8AB493", Offset = "0x8AB493", VA = "0x8AB493")]
		public Builder AddMediationExtras(MediationExtras extras)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6000362")]
		[Address(RVA = "0x8AB504", Offset = "0x8AB504", VA = "0x8AB504")]
		public Builder TagForChildDirectedTreatment(bool tagForChildDirectedTreatment)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x6000363")]
		[Address(RVA = "0x8AB577", Offset = "0x8AB577", VA = "0x8AB577")]
		public Builder AddExtra(string key, string value)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x4000224")]
	public const string Version = "3.15.1";

	[Token(Token = "0x4000225")]
	public const string TestDeviceSimulator = "SIMULATOR";

	[Token(Token = "0x1700004F")]
	public List<string> TestDevices
	{
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x8AA0C0", Offset = "0x8AA0C0", VA = "0x8AA0C0")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x8AB009", Offset = "0x8AB009", VA = "0x8AB009")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000050")]
	public HashSet<string> Keywords
	{
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x8AA0B8", Offset = "0x8AA0B8", VA = "0x8AA0B8")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x8AB01D", Offset = "0x8AB01D", VA = "0x8AB01D")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000051")]
	public DateTime? Birthday
	{
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x8AA0C8", Offset = "0x8AA0C8", VA = "0x8AA0C8")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x8AB047", Offset = "0x8AB047", VA = "0x8AB047")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000052")]
	public Gender? Gender
	{
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x8AA0E6", Offset = "0x8AA0E6", VA = "0x8AA0E6")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x8AB076", Offset = "0x8AB076", VA = "0x8AB076")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000053")]
	public bool? TagForChildDirectedTreatment
	{
		[Token(Token = "0x6000347")]
		[Address(RVA = "0x8AA0FA", Offset = "0x8AA0FA", VA = "0x8AA0FA")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000348")]
		[Address(RVA = "0x8AB098", Offset = "0x8AB098", VA = "0x8AB098")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000054")]
	public Dictionary<string, string> Extras
	{
		[Token(Token = "0x6000349")]
		[Address(RVA = "0x8AA10C", Offset = "0x8AA10C", VA = "0x8AA10C")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x8AB0AE", Offset = "0x8AB0AE", VA = "0x8AB0AE")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000055")]
	public List<MediationExtras> MediationExtras
	{
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x8AA114", Offset = "0x8AA114", VA = "0x8AA114")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600034C")]
		[Address(RVA = "0x8AB0C2", Offset = "0x8AB0C2", VA = "0x8AB0C2")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x8AAEAB", Offset = "0x8AAEAB", VA = "0x8AAEAB")]
	private AdRequest(Builder builder)
	{
		int num = 0;
		Dictionary<string, string> dictionary = builder.Extras__BackingField;
		List<MediationExtras> list = builder.MediationExtras__BackingField;
	}
}
