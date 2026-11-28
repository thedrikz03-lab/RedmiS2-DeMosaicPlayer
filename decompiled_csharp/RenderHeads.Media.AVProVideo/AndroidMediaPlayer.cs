using System;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000034")]
public class AndroidMediaPlayer : BaseMediaPlayer
{
	[Token(Token = "0x2000035")]
	private struct Native
	{
		[Token(Token = "0x2000036")]
		public enum AVPPluginEvent
		{
			[Token(Token = "0x400017A")]
			Nop,
			[Token(Token = "0x400017B")]
			PlayerSetup,
			[Token(Token = "0x400017C")]
			PlayerUpdate,
			[Token(Token = "0x400017D")]
			PlayerDestroy,
			[Token(Token = "0x400017E")]
			ExtractFrame
		}

		[Token(Token = "0x60001FB")]
		[Address(RVA = "0x8ECB41", Offset = "0x8ECB41", VA = "0x8ECB41")]
		public static extern IntPtr GetRenderEventFunc();

		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x8EFB59", Offset = "0x8EFB59", VA = "0x8EFB59")]
		public static extern int _GetWidth(int iPlayerIndex);

		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x8EFBE9", Offset = "0x8EFBE9", VA = "0x8EFBE9")]
		public static extern int _GetHeight(int iPlayerIndex);

		[Token(Token = "0x60001FE")]
		[Address(RVA = "0x8EFC79", Offset = "0x8EFC79", VA = "0x8EFC79")]
		public static extern int _GetTextureHandle(int iPlayerIndex);

		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x8F00DB", Offset = "0x8F00DB", VA = "0x8F00DB")]
		public static extern long _GetDuration(int iPlayerIndex);

		[Token(Token = "0x6000200")]
		[Address(RVA = "0x8F004B", Offset = "0x8F004B", VA = "0x8F004B")]
		public static extern int _GetLastErrorCode(int iPlayerIndex);

		[Token(Token = "0x6000201")]
		[Address(RVA = "0x8EEA5E", Offset = "0x8EEA5E", VA = "0x8EEA5E")]
		public static extern int _GetFrameCount(int iPlayerIndex);

		[Token(Token = "0x6000202")]
		[Address(RVA = "0x8EE70E", Offset = "0x8EE70E", VA = "0x8EE70E")]
		public static extern float _GetVideoDisplayRate(int iPlayerIndex);

		[Token(Token = "0x6000203")]
		[Address(RVA = "0x8ED1C7", Offset = "0x8ED1C7", VA = "0x8ED1C7")]
		public static extern bool _CanPlay(int iPlayerIndex);
	}

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000167")]
	private int prevVideoInitFrame;

	[Token(Token = "0x4000168")]
	protected static AndroidJavaObject s_ActivityContext;

	[Token(Token = "0x4000169")]
	protected static AndroidJavaObject s_Interface;

	[Token(Token = "0x400016A")]
	protected static bool s_bInitialised;

	[Token(Token = "0x400016B")]
	private static string s_Version;

	[Token(Token = "0x400016C")]
	private static IntPtr _nativeFunction_RenderEvent;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400016D")]
	protected AndroidJavaObject m_Video;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400016E")]
	private Texture2D m_Texture;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400016F")]
	private int m_TextureHandle;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000170")]
	private bool m_UseFastOesPath;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000171")]
	private float m_DurationMs;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000172")]
	private int m_Width;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000173")]
	private int m_Height;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000174")]
	protected int m_iPlayerIndex;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000175")]
	private Android.VideoApi m_API;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000176")]
	private bool m_HeadRotationEnabled;

	[FieldOffset(Offset = "0x4D")]
	[Token(Token = "0x4000177")]
	private bool m_FocusEnabled;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000178")]
	private int _textureQuality;

	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x8EC284", Offset = "0x8EC284", VA = "0x8EC284")]
	public AndroidMediaPlayer(bool useFastOesPath, bool showPosterFrame, Android.VideoApi api, bool enable360Audio, Audio360ChannelMode channelMode)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x8EC800", Offset = "0x8EC800", VA = "0x8EC800")]
	public static bool InitialisePlatform()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x8EC764", Offset = "0x8EC764", VA = "0x8EC764")]
	private static void IssuePluginEvent(Native.AVPPluginEvent type, int param)
	{
		int num = 0;
		GL.IssuePluginEvent((IntPtr)num, num);
	}

	[Token(Token = "0x60001BB")]
	[Address(RVA = "0x8EC5ED", Offset = "0x8EC5ED", VA = "0x8EC5ED")]
	public void SetOptions(bool useFastOesPath, bool showPosterFrame)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x8ECBCA", Offset = "0x8ECBCA", VA = "0x8ECBCA", Slot = "82")]
	public override string GetVersion()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x8ECC27", Offset = "0x8ECC27", VA = "0x8ECC27", Slot = "83")]
	public override bool OpenVideoFromFile(string path, long offset, string httpHeaderJson)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x8ECDDF", Offset = "0x8ECDDF", VA = "0x8ECDDF", Slot = "85")]
	public override void CloseVideo()
	{
		//IL_000e: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		int num2 = default;
		if (flag)
		{
			num2 = 0;
			UnityEngine.Object.Destroy((UnityEngine.Object)num2);
		}
		if (num2 != 0)
		{
		}
	}

	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x8ECEE4", Offset = "0x8ECEE4", VA = "0x8ECEE4", Slot = "86")]
	public override void SetLooping(bool bLooping)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001C0")]
	[Address(RVA = "0x8ECFDC", Offset = "0x8ECFDC", VA = "0x8ECFDC", Slot = "87")]
	public override bool IsLooping()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x8ED056", Offset = "0x8ED056", VA = "0x8ED056", Slot = "105")]
	public override bool HasVideo()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x8ED0D0", Offset = "0x8ED0D0", VA = "0x8ED0D0", Slot = "104")]
	public override bool HasAudio()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x8ED14A", Offset = "0x8ED14A", VA = "0x8ED14A", Slot = "88")]
	public override bool HasMetaData()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x8ED19F", Offset = "0x8ED19F", VA = "0x8ED19F", Slot = "89")]
	public override bool CanPlay()
	{
		return Native._CanPlay(0);
	}

	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x8ED25F", Offset = "0x8ED25F", VA = "0x8ED25F", Slot = "90")]
	public override void Play()
	{
		int num = 0;
	}

	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x8ED2CA", Offset = "0x8ED2CA", VA = "0x8ED2CA", Slot = "91")]
	public override void Pause()
	{
		int num = 0;
	}

	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x8ED335", Offset = "0x8ED335", VA = "0x8ED335", Slot = "92")]
	public override void Stop()
	{
		int num = 0;
	}

	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x8ED3A0", Offset = "0x8ED3A0", VA = "0x8ED3A0", Slot = "93")]
	public override void Rewind()
	{
	}

	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x8ED3D0", Offset = "0x8ED3D0", VA = "0x8ED3D0", Slot = "94")]
	public override void Seek(float timeMs)
	{
		int num = 0;
		int num2 = Mathf.FloorToInt(-1.0842022E-19f);
		if (num2 != 0 && num2 == 0)
		{
			int num3 = 0;
		}
		int num4 = 0;
	}

	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x8ED507", Offset = "0x8ED507", VA = "0x8ED507", Slot = "95")]
	public override void SeekFast(float timeMs)
	{
		int num = 0;
		int num2 = Mathf.FloorToInt(-1.0842022E-19f);
		if (num2 != 0 && num2 == 0)
		{
			int num3 = 0;
		}
		int num4 = 0;
	}

	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x8ED63E", Offset = "0x8ED63E", VA = "0x8ED63E", Slot = "96")]
	public override float GetCurrentTimeMs()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x8ED6D4", Offset = "0x8ED6D4", VA = "0x8ED6D4", Slot = "98")]
	public override void SetPlaybackRate(float rate)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001CD")]
	[Address(RVA = "0x8ED7D0", Offset = "0x8ED7D0", VA = "0x8ED7D0", Slot = "97")]
	public override float GetPlaybackRate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001CE")]
	[Address(RVA = "0x8ED847", Offset = "0x8ED847", VA = "0x8ED847", Slot = "131")]
	public override void SetAudioHeadRotation(Quaternion q)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
	}

	[Token(Token = "0x60001CF")]
	[Address(RVA = "0x8EDB71", Offset = "0x8EDB71", VA = "0x8EDB71", Slot = "132")]
	public override void ResetAudioHeadRotation()
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001D0")]
	[Address(RVA = "0x8EDC87", Offset = "0x8EDC87", VA = "0x8EDC87", Slot = "134")]
	public override void SetAudioFocusEnabled(bool enabled)
	{
		bool flag = default;
		if (flag)
		{
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x60001D1")]
	[Address(RVA = "0x8EDDB0", Offset = "0x8EDDB0", VA = "0x8EDDB0", Slot = "135")]
	public override void SetAudioFocusProperties(float offFocusLevel, float widthDegrees)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x60001D2")]
	[Address(RVA = "0x8EDF2F", Offset = "0x8EDF2F", VA = "0x8EDF2F", Slot = "136")]
	public override void SetAudioFocusRotation(Quaternion q)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
	}

	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x8EE17F", Offset = "0x8EE17F", VA = "0x8EE17F", Slot = "137")]
	public override void ResetAudioFocus()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
	}

	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x8EE5C6", Offset = "0x8EE5C6", VA = "0x8EE5C6", Slot = "99")]
	public override float GetDurationMs()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x8EE5CE", Offset = "0x8EE5CE", VA = "0x8EE5CE", Slot = "100")]
	public override int GetVideoWidth()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x8EE5D6", Offset = "0x8EE5D6", VA = "0x8EE5D6", Slot = "101")]
	public override int GetVideoHeight()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x8EE5DE", Offset = "0x8EE5DE", VA = "0x8EE5DE", Slot = "144")]
	public override float GetVideoFrameRate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x8EE655", Offset = "0x8EE655", VA = "0x8EE655", Slot = "145")]
	public override float GetBufferingProgress()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x8EE6E9", Offset = "0x8EE6E9", VA = "0x8EE6E9", Slot = "103")]
	public override float GetVideoDisplayRate()
	{
		return Native._GetVideoDisplayRate(0);
	}

	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x8EE79E", Offset = "0x8EE79E", VA = "0x8EE79E", Slot = "106")]
	public override bool IsSeeking()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x8EE818", Offset = "0x8EE818", VA = "0x8EE818", Slot = "107")]
	public override bool IsPlaying()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x8EE892", Offset = "0x8EE892", VA = "0x8EE892", Slot = "108")]
	public override bool IsPaused()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x8EE90C", Offset = "0x8EE90C", VA = "0x8EE90C", Slot = "109")]
	public override bool IsFinished()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x8EE986", Offset = "0x8EE986", VA = "0x8EE986", Slot = "110")]
	public override bool IsBuffering()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x8EEA00", Offset = "0x8EEA00", VA = "0x8EEA00", Slot = "113")]
	public override Texture GetTexture(int index)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x8EEA39", Offset = "0x8EEA39", VA = "0x8EEA39", Slot = "114")]
	public override int GetTextureFrameCount()
	{
		return Native._GetFrameCount(0);
	}

	[Token(Token = "0x60001E1")]
	[Address(RVA = "0x8EEAEE", Offset = "0x8EEAEE", VA = "0x8EEAEE", Slot = "116")]
	public override bool RequiresVerticalFlip()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x8EEAF1", Offset = "0x8EEAF1", VA = "0x8EEAF1", Slot = "118")]
	public override void MuteAudio(bool bMuted)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x8EEBE9", Offset = "0x8EEBE9", VA = "0x8EEBE9", Slot = "119")]
	public override bool IsMuted()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x8EEC63", Offset = "0x8EEC63", VA = "0x8EEC63", Slot = "120")]
	public override void SetVolume(float volume)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x8EED5F", Offset = "0x8EED5F", VA = "0x8EED5F", Slot = "122")]
	public override float GetVolume()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x8EEDD6", Offset = "0x8EEDD6", VA = "0x8EEDD6", Slot = "121")]
	public override void SetBalance(float balance)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x8EEED2", Offset = "0x8EEED2", VA = "0x8EEED2", Slot = "123")]
	public override float GetBalance()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x8EEF49", Offset = "0x8EEF49", VA = "0x8EEF49", Slot = "124")]
	public override int GetAudioTrackCount()
	{
		return 0;
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x8EEFC0", Offset = "0x8EEFC0", VA = "0x8EEFC0", Slot = "126")]
	public override int GetCurrentAudioTrack()
	{
		return 0;
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x8EF037", Offset = "0x8EF037", VA = "0x8EF037", Slot = "127")]
	public override void SetAudioTrack(int index)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x8EF12F", Offset = "0x8EF12F", VA = "0x8EF12F", Slot = "128")]
	public override string GetCurrentAudioTrackId()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x8EF1CC", Offset = "0x8EF1CC", VA = "0x8EF1CC", Slot = "129")]
	public override int GetCurrentAudioTrackBitrate()
	{
		return 0;
	}

	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x8EF243", Offset = "0x8EF243", VA = "0x8EF243", Slot = "138")]
	public override int GetVideoTrackCount()
	{
		return 0;
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x8EF2BA", Offset = "0x8EF2BA", VA = "0x8EF2BA", Slot = "140")]
	public override int GetCurrentVideoTrack()
	{
		return 0;
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x8EF331", Offset = "0x8EF331", VA = "0x8EF331", Slot = "141")]
	public override void SetVideoTrack(int index)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x8EF429", Offset = "0x8EF429", VA = "0x8EF429", Slot = "142")]
	public override string GetCurrentVideoTrackId()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x8EF4C6", Offset = "0x8EF4C6", VA = "0x8EF4C6", Slot = "143")]
	public override int GetCurrentVideoTrackBitrate()
	{
		return 0;
	}

	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x8EF53D", Offset = "0x8EF53D", VA = "0x8EF53D", Slot = "111")]
	public override bool WaitForNextFrame(Camera dummyCamera, int previousFrameCount)
	{
		int num = 0;
		IssuePluginEvent(Native.AVPPluginEvent.Nop, 0);
		int num2 = 0;
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x8EF6A1", Offset = "0x8EF6A1", VA = "0x8EF6A1", Slot = "115")]
	public override long GetTextureTimeStamp()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x8EF71D", Offset = "0x8EF71D", VA = "0x8EF71D", Slot = "147")]
	public override void Render()
	{
		//IL_00a7: Expected Obj, but got I4
		//IL_00a7: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_008c: Expected Obj, but got I4
		int num = 0;
		GL.InvalidateState();
		IssuePluginEvent(Native.AVPPluginEvent.Nop, 0);
		int num2 = 0;
		GL.InvalidateState();
		int iPlayerIndex = 0;
		bool flag = default;
		if (flag)
		{
			int num3 = Native._GetWidth(iPlayerIndex);
			int num4 = Native._GetHeight(0);
			int num5 = 0;
		}
		int num6 = 0;
		int num7 = default;
		Texture2D texture2D = default;
		if (Native._GetTextureHandle(iPlayerIndex) != 0)
		{
			int b = default;
			if (num6 == -1 || num6 == -1)
			{
				b = Native._GetWidth(iPlayerIndex);
			}
			num7 = 0;
			b = Mathf.Max(num7, b);
			int maxTextureSize = SystemInfo.maxTextureSize;
			if (b > maxTextureSize)
			{
				Debug.LogError(0);
			}
			int num8 = default;
			if (num8 > 0)
			{
				int num9 = 0;
				int frameCount = Time.frameCount;
				int frameCount2 = Time.frameCount;
				if (!((UnityEngine.Object)0 != texture2D))
				{
				}
			}
		}
		int num10 = 0;
		int masterTextureLimit = QualitySettings.masterTextureLimit;
		if ((nint)texture2D != masterTextureLimit)
		{
			bool flag2 = (UnityEngine.Object)0 != (UnityEngine.Object)num7;
			if (num7 == 0)
			{
			}
			IntPtr intPtr = default;
			if (!((IntPtr)0 == intPtr) || num7 == 0)
			{
			}
			int masterTextureLimit2 = QualitySettings.masterTextureLimit;
		}
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x8EFD09", Offset = "0x8EFD09", VA = "0x8EFD09", Slot = "152")]
	protected override void ApplyTextureProperties(Texture texture)
	{
	}

	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x8EFE51", Offset = "0x8EFE51", VA = "0x8EFE51", Slot = "158")]
	public override void OnEnable()
	{
		int num = Native._GetTextureHandle(0);
		int num2 = 0;
		int num3 = 0;
		IntPtr intPtr = default;
		if (!((IntPtr)num3 == intPtr) || num3 == 0)
		{
		}
		int masterTextureLimit = QualitySettings.masterTextureLimit;
	}

	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x8EFF72", Offset = "0x8EFF72", VA = "0x8EFF72", Slot = "146")]
	public override void Update()
	{
		//IL_000a: Expected I4, but got F4
		int num = Native._GetLastErrorCode(0);
		int num2 = 0;
		if (!Mathf.Approximately(0f, 0f))
		{
		}
	}

	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x8F016B", Offset = "0x8F016B", VA = "0x8F016B", Slot = "149")]
	public override bool PlayerSupportsLinearColorSpace()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x8F016E", Offset = "0x8F016E", VA = "0x8F016E", Slot = "148")]
	public override void Dispose()
	{
		IssuePluginEvent(Native.AVPPluginEvent.Nop, 0);
		int num = 0;
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
			int num3 = 0;
		}
	}
}
