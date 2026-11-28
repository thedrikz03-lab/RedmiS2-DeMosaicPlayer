using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Video;

[Token(Token = "0x200016F")]
public class UnityVideoPlayer : Player
{
	[Token(Token = "0x2000170")]
	public enum IFIGOHDAHDL
	{
		[Token(Token = "0x4000DAC")]
		Stoped,
		[Token(Token = "0x4000DAD")]
		Loading,
		[Token(Token = "0x4000DAE")]
		Loaded,
		[Token(Token = "0x4000DAF")]
		Playing,
		[Token(Token = "0x4000DB0")]
		Paused
	}

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000DA3")]
	public RenderTexture rt;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DA4")]
	private IFIGOHDAHDL NHCFKBGBPEA;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000DA5")]
	private VideoPlayer NKPCBDEBEEP;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DA6")]
	private AudioSource EHOLJICECHD;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000DA7")]
	private float FPGEABBLJFD;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DA8")]
	public Action OnPrepareCompleted;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000DA9")]
	public Action OnStarted;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DAA")]
	public Action OnEnd;

	[Token(Token = "0x6003BD2")]
	[Address(RVA = "0x989DDE", Offset = "0x989DDE", VA = "0x989DDE", Slot = "175")]
	public virtual int ECHLCNNFONP()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 != null)
			{
			}
		}
		return 0;
	}

	[Token(Token = "0x6003BD3")]
	[Address(RVA = "0x989EC4", Offset = "0x989EC4", VA = "0x989EC4")]
	public void HCJNMKEHOKD()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x6003BD4")]
	[Address(RVA = "0x989FBB", Offset = "0x989FBB", VA = "0x989FBB", Slot = "79")]
	public override void setVolume(float OJCEADPFKFL)
	{
	}

	[Token(Token = "0x6003BD5")]
	[Address(RVA = "0x98A01E", Offset = "0x98A01E", VA = "0x98A01E", Slot = "176")]
	public virtual int MKEENCJHCOA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 != null)
			{
			}
		}
		return 0;
	}

	[Token(Token = "0x6003BD6")]
	[Address(RVA = "0x98A104", Offset = "0x98A104", VA = "0x98A104")]
	private void PGBNGHPGDNN(VideoPlayer MFJJIEIOIJH)
	{
		int num = 0;
		int num2 = 0;
		if (num == 0)
		{
		}
		Texture texture = default;
		if ((object)texture == null)
		{
		}
		if ((object)texture == null)
		{
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003BD7")]
	[Address(RVA = "0x98A29C", Offset = "0x98A29C", VA = "0x98A29C", Slot = "177")]
	public virtual bool HEJINJDFOHE(float EJLBENMGNOG)
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003BD8")]
	[Address(RVA = "0x98A2F3", Offset = "0x98A2F3", VA = "0x98A2F3")]
	public void OPFLOKOHAFO()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x6003BD9")]
	[Address(RVA = "0x98A3EA", Offset = "0x98A3EA", VA = "0x98A3EA")]
	private void BBIFICLDIEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003BDA")]
	[Address(RVA = "0x98A69D", Offset = "0x98A69D", VA = "0x98A69D")]
	public UnityVideoPlayer()
	{
	}

	[Token(Token = "0x6003BDB")]
	[Address(RVA = "0x98A6C3", Offset = "0x98A6C3", VA = "0x98A6C3", Slot = "60")]
	public override float getVideoCurrentTime()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003BDC")]
	[Address(RVA = "0x98A715", Offset = "0x98A715", VA = "0x98A715", Slot = "178")]
	public virtual void OMMKJJOKPDO()
	{
	}

	[Token(Token = "0x6003BDD")]
	[Address(RVA = "0x98A762", Offset = "0x98A762", VA = "0x98A762", Slot = "42")]
	public override bool setSeekTime(float EJLBENMGNOG)
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003BDE")]
	[Address(RVA = "0x98A7B9", Offset = "0x98A7B9", VA = "0x98A7B9", Slot = "75")]
	public override void setResume()
	{
	}

	[Token(Token = "0x6003BDF")]
	[Address(RVA = "0x98A806", Offset = "0x98A806", VA = "0x98A806", Slot = "160")]
	public override float getVideoTotalTime()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003BE0")]
	[Address(RVA = "0x98A80E", Offset = "0x98A80E", VA = "0x98A80E", Slot = "158")]
	public override bool isPlaying()
	{
		bool result = default;
		return result;
	}

	[Token(Token = "0x6003BE1")]
	[Address(RVA = "0x98A81D", Offset = "0x98A81D", VA = "0x98A81D", Slot = "179")]
	public virtual void NCMLOCIKJLA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003BE2")]
	[Address(RVA = "0x98A8E1", Offset = "0x98A8E1", VA = "0x98A8E1")]
	private void KJHBNCLEODC(VideoPlayer MFJJIEIOIJH)
	{
	}

	[Token(Token = "0x6003BE3")]
	[Address(RVA = "0x98A8ED", Offset = "0x98A8ED", VA = "0x98A8ED")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003BE4")]
	[Address(RVA = "0x98AB96", Offset = "0x98AB96", VA = "0x98AB96", Slot = "180")]
	public virtual bool FGKNEEFLKAE()
	{
		bool result = default;
		return result;
	}

	[Token(Token = "0x6003BE5")]
	[Address(RVA = "0x98ABA5", Offset = "0x98ABA5", VA = "0x98ABA5", Slot = "181")]
	public virtual int JHKBEMAGIDO()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 != null)
			{
			}
		}
		return 0;
	}

	[Token(Token = "0x6003BE6")]
	[Address(RVA = "0x98AC8B", Offset = "0x98AC8B", VA = "0x98AC8B", Slot = "35")]
	public override void CDFJFKIBDIP()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003BE7")]
	[Address(RVA = "0x98AD4F", Offset = "0x98AD4F", VA = "0x98AD4F", Slot = "53")]
	public override int getVideoHeight()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 != null)
			{
			}
		}
		int num2 = 0;
		return num2 + 1;
	}

	[Token(Token = "0x6003BE8")]
	[Address(RVA = "0x98AE36", Offset = "0x98AE36", VA = "0x98AE36", Slot = "182")]
	public virtual int DJOCGOLGIIN()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 != null)
			{
			}
		}
		return 0;
	}

	[Token(Token = "0x6003BE9")]
	[Address(RVA = "0x98AF1C", Offset = "0x98AF1C", VA = "0x98AF1C", Slot = "183")]
	public virtual bool NPCCLPLNOHL(float EJLBENMGNOG)
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003BEA")]
	[Address(RVA = "0x98AF73", Offset = "0x98AF73", VA = "0x98AF73", Slot = "15")]
	public override void setPause()
	{
	}

	[Token(Token = "0x6003BEB")]
	[Address(RVA = "0x98AFC0", Offset = "0x98AFC0", VA = "0x98AFC0")]
	private void EHIPFMDDKGD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003BEC")]
	[Address(RVA = "0x98B277", Offset = "0x98B277", VA = "0x98B277", Slot = "184")]
	public virtual void HCGGBFCNHCB(float OJCEADPFKFL)
	{
	}

	[Token(Token = "0x6003BED")]
	[Address(RVA = "0x98B2DA", Offset = "0x98B2DA", VA = "0x98B2DA")]
	private void INOHAAHOAHI(VideoPlayer MFJJIEIOIJH)
	{
		int num = 0;
		int num2 = 0;
		if (num == 0)
		{
		}
		Texture texture = default;
		if ((object)texture == null)
		{
		}
		if ((object)texture == null)
		{
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003BEE")]
	[Address(RVA = "0x98B472", Offset = "0x98B472", VA = "0x98B472", Slot = "119")]
	public override void play(string JMOLNPLKKEP)
	{
		int num = 0;
	}

	[Token(Token = "0x6003BEF")]
	[Address(RVA = "0x98B50B", Offset = "0x98B50B", VA = "0x98B50B", Slot = "185")]
	public virtual int GBLHDIOCABN()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 != null)
			{
			}
		}
		int num2 = 0;
		return num2 + 1;
	}

	[Token(Token = "0x6003BF0")]
	[Address(RVA = "0x98B5F2", Offset = "0x98B5F2", VA = "0x98B5F2", Slot = "186")]
	public virtual void EPCHFIEKCBI(string JMOLNPLKKEP)
	{
	}

	[Token(Token = "0x6003BF1")]
	[Address(RVA = "0x98B691", Offset = "0x98B691", VA = "0x98B691", Slot = "104")]
	public override bool isVideoEOF()
	{
		bool result = default;
		return result;
	}

	[Token(Token = "0x6003BF2")]
	[Address(RVA = "0x98B6A0", Offset = "0x98B6A0", VA = "0x98B6A0")]
	public void Dispose()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x6003BF3")]
	[Address(RVA = "0x98B797", Offset = "0x98B797", VA = "0x98B797")]
	private void CMEOHKNHEGF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003BF4")]
	[Address(RVA = "0x98BA3C", Offset = "0x98BA3C", VA = "0x98BA3C", Slot = "187")]
	public virtual void FFMGPBGEMMH(float OJCEADPFKFL)
	{
	}

	[Token(Token = "0x6003BF5")]
	[Address(RVA = "0x98BA9F", Offset = "0x98BA9F", VA = "0x98BA9F", Slot = "23")]
	public override int getVideoWidth()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 != null)
			{
			}
		}
		int num2 = 0;
		return num2 + 1;
	}

	[Token(Token = "0x6003BF6")]
	[Address(RVA = "0x98BB86", Offset = "0x98BB86", VA = "0x98BB86", Slot = "132")]
	public override void stop()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}
}
