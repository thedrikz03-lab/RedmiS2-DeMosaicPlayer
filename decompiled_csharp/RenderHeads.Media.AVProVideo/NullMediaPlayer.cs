using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200004E")]
public sealed class NullMediaPlayer : BaseMediaPlayer
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40001E3")]
	private bool _isPlaying;

	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x40001E4")]
	private bool _isPaused;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001E5")]
	private float _currentTime;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001E6")]
	private float _volume;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001E7")]
	private float _playbackRate;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40001E8")]
	private bool _bLoop;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001E9")]
	private int _Width;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40001EA")]
	private int _height;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001EB")]
	private Texture2D _texture;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40001EC")]
	private Texture2D _texture_AVPro;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001ED")]
	private Texture2D _texture_AVPro1;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40001EE")]
	private float _fakeFlipTime;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001EF")]
	private int _frameCount;

	[Token(Token = "0x40001F0")]
	private const float FrameRate = 10f;

	[Token(Token = "0x60002C8")]
	[Address(RVA = "0x911BF6", Offset = "0x911BF6", VA = "0x911BF6")]
	public NullMediaPlayer()
	{
	}

	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x916A42", Offset = "0x916A42", VA = "0x916A42", Slot = "82")]
	public override string GetVersion()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x916A80", Offset = "0x916A80", VA = "0x916A80", Slot = "83")]
	public override bool OpenVideoFromFile(string path, long offset, string httpHeaderJson)
	{
		int num = 0;
		Object obj = default;
		if ((object)obj != null)
		{
			int num2 = 0;
		}
		Object obj2 = default;
		if ((object)obj2 != null)
		{
			int num3 = 0;
		}
		int num4 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num5 = 0;
		num5++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x916C63", Offset = "0x916C63", VA = "0x916C63", Slot = "85")]
	public override void CloseVideo()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		int num = 0;
		Resources.UnloadAsset((Object)num);
		Resources.UnloadAsset((Object)num);
	}

	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x916C9F", Offset = "0x916C9F", VA = "0x916C9F", Slot = "86")]
	public override void SetLooping(bool bLooping)
	{
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x916CAB", Offset = "0x916CAB", VA = "0x916CAB", Slot = "87")]
	public override bool IsLooping()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x916CB4", Offset = "0x916CB4", VA = "0x916CB4", Slot = "88")]
	public override bool HasMetaData()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x916CB8", Offset = "0x916CB8", VA = "0x916CB8", Slot = "89")]
	public override bool CanPlay()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x916CBC", Offset = "0x916CBC", VA = "0x916CBC", Slot = "104")]
	public override bool HasAudio()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x916CBF", Offset = "0x916CBF", VA = "0x916CBF", Slot = "105")]
	public override bool HasVideo()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x916CC2", Offset = "0x916CC2", VA = "0x916CC2", Slot = "90")]
	public override void Play()
	{
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x916CD6", Offset = "0x916CD6", VA = "0x916CD6", Slot = "91")]
	public override void Pause()
	{
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x916CE1", Offset = "0x916CE1", VA = "0x916CE1", Slot = "92")]
	public override void Stop()
	{
	}

	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x916CEC", Offset = "0x916CEC", VA = "0x916CEC", Slot = "106")]
	public override bool IsSeeking()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x916CEF", Offset = "0x916CEF", VA = "0x916CEF", Slot = "107")]
	public override bool IsPlaying()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x916CF8", Offset = "0x916CF8", VA = "0x916CF8", Slot = "108")]
	public override bool IsPaused()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x916D01", Offset = "0x916D01", VA = "0x916D01", Slot = "109")]
	public override bool IsFinished()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x916D57", Offset = "0x916D57", VA = "0x916D57", Slot = "110")]
	public override bool IsBuffering()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002DA")]
	[Address(RVA = "0x916D5A", Offset = "0x916D5A", VA = "0x916D5A", Slot = "99")]
	public override float GetDurationMs()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x916D6D", Offset = "0x916D6D", VA = "0x916D6D", Slot = "100")]
	public override int GetVideoWidth()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x916D75", Offset = "0x916D75", VA = "0x916D75", Slot = "101")]
	public override int GetVideoHeight()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x916D7D", Offset = "0x916D7D", VA = "0x916D7D", Slot = "103")]
	public override float GetVideoDisplayRate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x916D90", Offset = "0x916D90", VA = "0x916D90", Slot = "113")]
	public override Texture GetTexture(int index)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x916D98", Offset = "0x916D98", VA = "0x916D98", Slot = "114")]
	public override int GetTextureFrameCount()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x916DA0", Offset = "0x916DA0", VA = "0x916DA0", Slot = "116")]
	public override bool RequiresVerticalFlip()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x916DA3", Offset = "0x916DA3", VA = "0x916DA3", Slot = "93")]
	public override void Rewind()
	{
	}

	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x916DD3", Offset = "0x916DD3", VA = "0x916DD3", Slot = "94")]
	public override void Seek(float timeMs)
	{
	}

	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x916DE3", Offset = "0x916DE3", VA = "0x916DE3", Slot = "95")]
	public override void SeekFast(float timeMs)
	{
	}

	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x916DF3", Offset = "0x916DF3", VA = "0x916DF3", Slot = "96")]
	public override float GetCurrentTimeMs()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x916DFB", Offset = "0x916DFB", VA = "0x916DFB", Slot = "98")]
	public override void SetPlaybackRate(float rate)
	{
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x916E0B", Offset = "0x916E0B", VA = "0x916E0B", Slot = "97")]
	public override float GetPlaybackRate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x916E13", Offset = "0x916E13", VA = "0x916E13", Slot = "145")]
	public override float GetBufferingProgress()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x916E16", Offset = "0x916E16", VA = "0x916E16", Slot = "118")]
	public override void MuteAudio(bool bMuted)
	{
	}

	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x916E17", Offset = "0x916E17", VA = "0x916E17", Slot = "119")]
	public override bool IsMuted()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x916E1B", Offset = "0x916E1B", VA = "0x916E1B", Slot = "120")]
	public override void SetVolume(float volume)
	{
	}

	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x916E2B", Offset = "0x916E2B", VA = "0x916E2B", Slot = "122")]
	public override float GetVolume()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x916E33", Offset = "0x916E33", VA = "0x916E33", Slot = "124")]
	public override int GetAudioTrackCount()
	{
		return 0;
	}

	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x916E36", Offset = "0x916E36", VA = "0x916E36", Slot = "126")]
	public override int GetCurrentAudioTrack()
	{
		return 0;
	}

	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x916E39", Offset = "0x916E39", VA = "0x916E39", Slot = "127")]
	public override void SetAudioTrack(int index)
	{
	}

	[Token(Token = "0x60002EF")]
	[Address(RVA = "0x916E3A", Offset = "0x916E3A", VA = "0x916E3A", Slot = "138")]
	public override int GetVideoTrackCount()
	{
		return 0;
	}

	[Token(Token = "0x60002F0")]
	[Address(RVA = "0x916E3D", Offset = "0x916E3D", VA = "0x916E3D", Slot = "140")]
	public override int GetCurrentVideoTrack()
	{
		return 0;
	}

	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x916E40", Offset = "0x916E40", VA = "0x916E40", Slot = "128")]
	public override string GetCurrentAudioTrackId()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x916E9C", Offset = "0x916E9C", VA = "0x916E9C", Slot = "129")]
	public override int GetCurrentAudioTrackBitrate()
	{
		return 0;
	}

	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x916E9F", Offset = "0x916E9F", VA = "0x916E9F", Slot = "141")]
	public override void SetVideoTrack(int index)
	{
	}

	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x916EA0", Offset = "0x916EA0", VA = "0x916EA0", Slot = "142")]
	public override string GetCurrentVideoTrackId()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x916EFC", Offset = "0x916EFC", VA = "0x916EFC", Slot = "143")]
	public override int GetCurrentVideoTrackBitrate()
	{
		return 0;
	}

	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x916EFF", Offset = "0x916EFF", VA = "0x916EFF", Slot = "144")]
	public override float GetVideoFrameRate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002F7")]
	[Address(RVA = "0x916F02", Offset = "0x916F02", VA = "0x916F02", Slot = "146")]
	public override void Update()
	{
		int num = 0;
		float deltaTime = Time.deltaTime;
		float deltaTime2 = Time.deltaTime;
		int num2 = 0;
	}

	[Token(Token = "0x60002F8")]
	[Address(RVA = "0x91708E", Offset = "0x91708E", VA = "0x91708E", Slot = "147")]
	public override void Render()
	{
	}

	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x91708F", Offset = "0x91708F", VA = "0x91708F", Slot = "148")]
	public override void Dispose()
	{
	}
}
