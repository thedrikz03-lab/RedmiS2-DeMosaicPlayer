using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000038")]
public abstract class BaseMediaPlayer : IMediaPlayer, IMediaControl, IMediaInfo, IMediaProducer, IMediaSubtitles, IDisposable
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000182")]
	protected string _playerDescription;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000183")]
	protected ErrorCode _lastError;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000184")]
	protected FilterMode _defaultTextureFilterMode;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000185")]
	protected TextureWrapMode _defaultTextureWrapMode;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000186")]
	protected int _defaultTextureAnisoLevel;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000187")]
	protected List<Subtitle> _subtitles;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000188")]
	protected Subtitle _currentSubtitle;

	[Token(Token = "0x6000209")]
	[Address(RVA = "0x8EC56A", Offset = "0x8EC56A", VA = "0x8EC56A")]
	protected BaseMediaPlayer()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600020A")]
	[Address(Slot = "82")]
	public abstract string GetVersion();

	[Token(Token = "0x600020B")]
	[Address(Slot = "83")]
	public abstract bool OpenVideoFromFile(string path, long offset, string httpHeaderJson);

	[Token(Token = "0x600020C")]
	[Address(RVA = "0x8F4CEC", Offset = "0x8F4CEC", VA = "0x8F4CEC", Slot = "84")]
	public virtual bool OpenVideoFromBuffer(byte[] buffer)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600020D")]
	[Address(Slot = "85")]
	public abstract void CloseVideo();

	[Token(Token = "0x600020E")]
	[Address(Slot = "86")]
	public abstract void SetLooping(bool bLooping);

	[Token(Token = "0x600020F")]
	[Address(Slot = "87")]
	public abstract bool IsLooping();

	[Token(Token = "0x6000210")]
	[Address(Slot = "88")]
	public abstract bool HasMetaData();

	[Token(Token = "0x6000211")]
	[Address(Slot = "89")]
	public abstract bool CanPlay();

	[Token(Token = "0x6000212")]
	[Address(Slot = "90")]
	public abstract void Play();

	[Token(Token = "0x6000213")]
	[Address(Slot = "91")]
	public abstract void Pause();

	[Token(Token = "0x6000214")]
	[Address(Slot = "92")]
	public abstract void Stop();

	[Token(Token = "0x6000215")]
	[Address(Slot = "93")]
	public abstract void Rewind();

	[Token(Token = "0x6000216")]
	[Address(Slot = "94")]
	public abstract void Seek(float timeMs);

	[Token(Token = "0x6000217")]
	[Address(Slot = "95")]
	public abstract void SeekFast(float timeMs);

	[Token(Token = "0x6000218")]
	[Address(Slot = "96")]
	public abstract float GetCurrentTimeMs();

	[Token(Token = "0x6000219")]
	[Address(Slot = "97")]
	public abstract float GetPlaybackRate();

	[Token(Token = "0x600021A")]
	[Address(Slot = "98")]
	public abstract void SetPlaybackRate(float rate);

	[Token(Token = "0x600021B")]
	[Address(Slot = "99")]
	public abstract float GetDurationMs();

	[Token(Token = "0x600021C")]
	[Address(Slot = "100")]
	public abstract int GetVideoWidth();

	[Token(Token = "0x600021D")]
	[Address(Slot = "101")]
	public abstract int GetVideoHeight();

	[Token(Token = "0x600021E")]
	[Address(RVA = "0x8F4CEF", Offset = "0x8F4CEF", VA = "0x8F4CEF", Slot = "102")]
	public virtual Rect GetCropRect()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600021F")]
	[Address(Slot = "103")]
	public abstract float GetVideoDisplayRate();

	[Token(Token = "0x6000220")]
	[Address(Slot = "104")]
	public abstract bool HasAudio();

	[Token(Token = "0x6000221")]
	[Address(Slot = "105")]
	public abstract bool HasVideo();

	[Token(Token = "0x6000222")]
	[Address(Slot = "106")]
	public abstract bool IsSeeking();

	[Token(Token = "0x6000223")]
	[Address(Slot = "107")]
	public abstract bool IsPlaying();

	[Token(Token = "0x6000224")]
	[Address(Slot = "108")]
	public abstract bool IsPaused();

	[Token(Token = "0x6000225")]
	[Address(Slot = "109")]
	public abstract bool IsFinished();

	[Token(Token = "0x6000226")]
	[Address(Slot = "110")]
	public abstract bool IsBuffering();

	[Token(Token = "0x6000227")]
	[Address(RVA = "0x8F4D2A", Offset = "0x8F4D2A", VA = "0x8F4D2A", Slot = "111")]
	public virtual bool WaitForNextFrame(Camera dummyCamera, int previousFrameCount)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x8F4D2D", Offset = "0x8F4D2D", VA = "0x8F4D2D", Slot = "112")]
	public virtual int GetTextureCount()
	{
		int num = 0;
		return num + 1;
	}

	[Token(Token = "0x6000229")]
	[Address(Slot = "113")]
	public abstract Texture GetTexture(int index = 0);

	[Token(Token = "0x600022A")]
	[Address(Slot = "114")]
	public abstract int GetTextureFrameCount();

	[Token(Token = "0x600022B")]
	[Address(RVA = "0x8F4D31", Offset = "0x8F4D31", VA = "0x8F4D31", Slot = "115")]
	public virtual long GetTextureTimeStamp()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600022C")]
	[Address(Slot = "116")]
	public abstract bool RequiresVerticalFlip();

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x8F4D39", Offset = "0x8F4D39", VA = "0x8F4D39", Slot = "117")]
	public virtual float[] GetTextureTransform()
	{
		int num = 0;
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600022E")]
	[Address(Slot = "118")]
	public abstract void MuteAudio(bool bMuted);

	[Token(Token = "0x600022F")]
	[Address(Slot = "119")]
	public abstract bool IsMuted();

	[Token(Token = "0x6000230")]
	[Address(Slot = "120")]
	public abstract void SetVolume(float volume);

	[Token(Token = "0x6000231")]
	[Address(RVA = "0x8F4DE3", Offset = "0x8F4DE3", VA = "0x8F4DE3", Slot = "121")]
	public virtual void SetBalance(float balance)
	{
	}

	[Token(Token = "0x6000232")]
	[Address(Slot = "122")]
	public abstract float GetVolume();

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x8F4DE4", Offset = "0x8F4DE4", VA = "0x8F4DE4", Slot = "123")]
	public virtual float GetBalance()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000234")]
	[Address(Slot = "124")]
	public abstract int GetAudioTrackCount();

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x8F4DE7", Offset = "0x8F4DE7", VA = "0x8F4DE7", Slot = "125")]
	public virtual string GetAudioTrackId(int index)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000236")]
	[Address(Slot = "126")]
	public abstract int GetCurrentAudioTrack();

	[Token(Token = "0x6000237")]
	[Address(Slot = "127")]
	public abstract void SetAudioTrack(int index);

	[Token(Token = "0x6000238")]
	[Address(Slot = "128")]
	public abstract string GetCurrentAudioTrackId();

	[Token(Token = "0x6000239")]
	[Address(Slot = "129")]
	public abstract int GetCurrentAudioTrackBitrate();

	[Token(Token = "0x600023A")]
	[Address(RVA = "0x8F4E16", Offset = "0x8F4E16", VA = "0x8F4E16", Slot = "130")]
	public virtual int GetNumAudioChannels()
	{
		return 0;
	}

	[Token(Token = "0x600023B")]
	[Address(RVA = "0x8F4E1A", Offset = "0x8F4E1A", VA = "0x8F4E1A", Slot = "131")]
	public virtual void SetAudioHeadRotation(Quaternion q)
	{
	}

	[Token(Token = "0x600023C")]
	[Address(RVA = "0x8F4E1B", Offset = "0x8F4E1B", VA = "0x8F4E1B", Slot = "132")]
	public virtual void ResetAudioHeadRotation()
	{
	}

	[Token(Token = "0x600023D")]
	[Address(RVA = "0x8F4E1C", Offset = "0x8F4E1C", VA = "0x8F4E1C", Slot = "133")]
	public virtual void SetAudioChannelMode(Audio360ChannelMode channelMode)
	{
	}

	[Token(Token = "0x600023E")]
	[Address(RVA = "0x8F4E1D", Offset = "0x8F4E1D", VA = "0x8F4E1D", Slot = "134")]
	public virtual void SetAudioFocusEnabled(bool enabled)
	{
	}

	[Token(Token = "0x600023F")]
	[Address(RVA = "0x8F4E1E", Offset = "0x8F4E1E", VA = "0x8F4E1E", Slot = "135")]
	public virtual void SetAudioFocusProperties(float offFocusLevel, float widthDegrees)
	{
	}

	[Token(Token = "0x6000240")]
	[Address(RVA = "0x8F4E1F", Offset = "0x8F4E1F", VA = "0x8F4E1F", Slot = "136")]
	public virtual void SetAudioFocusRotation(Quaternion q)
	{
	}

	[Token(Token = "0x6000241")]
	[Address(RVA = "0x8F4E20", Offset = "0x8F4E20", VA = "0x8F4E20", Slot = "137")]
	public virtual void ResetAudioFocus()
	{
	}

	[Token(Token = "0x6000242")]
	[Address(Slot = "138")]
	public abstract int GetVideoTrackCount();

	[Token(Token = "0x6000243")]
	[Address(RVA = "0x8F4E21", Offset = "0x8F4E21", VA = "0x8F4E21", Slot = "139")]
	public virtual string GetVideoTrackId(int index)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000244")]
	[Address(Slot = "140")]
	public abstract int GetCurrentVideoTrack();

	[Token(Token = "0x6000245")]
	[Address(Slot = "141")]
	public abstract void SetVideoTrack(int index);

	[Token(Token = "0x6000246")]
	[Address(Slot = "142")]
	public abstract string GetCurrentVideoTrackId();

	[Token(Token = "0x6000247")]
	[Address(Slot = "143")]
	public abstract int GetCurrentVideoTrackBitrate();

	[Token(Token = "0x6000248")]
	[Address(Slot = "144")]
	public abstract float GetVideoFrameRate();

	[Token(Token = "0x6000249")]
	[Address(Slot = "145")]
	public abstract float GetBufferingProgress();

	[Token(Token = "0x600024A")]
	[Address(Slot = "146")]
	public abstract void Update();

	[Token(Token = "0x600024B")]
	[Address(Slot = "147")]
	public abstract void Render();

	[Token(Token = "0x600024C")]
	[Address(Slot = "148")]
	public abstract void Dispose();

	[Token(Token = "0x600024D")]
	[Address(RVA = "0x8F4E50", Offset = "0x8F4E50", VA = "0x8F4E50", Slot = "41")]
	public ErrorCode GetLastError()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x8F4E58", Offset = "0x8F4E58", VA = "0x8F4E58", Slot = "69")]
	public string GetPlayerDescription()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600024F")]
	[Address(RVA = "0x8F4E60", Offset = "0x8F4E60", VA = "0x8F4E60", Slot = "149")]
	public virtual bool PlayerSupportsLinearColorSpace()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000250")]
	[Address(RVA = "0x8F4E64", Offset = "0x8F4E64", VA = "0x8F4E64", Slot = "150")]
	public virtual int GetBufferedTimeRangeCount()
	{
		return 0;
	}

	[Token(Token = "0x6000251")]
	[Address(RVA = "0x8F4E67", Offset = "0x8F4E67", VA = "0x8F4E67", Slot = "151")]
	public virtual bool GetBufferedTimeRange(int index, ref float startTimeMs, ref float endTimeMs)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000252")]
	[Address(RVA = "0x8F4E6A", Offset = "0x8F4E6A", VA = "0x8F4E6A", Slot = "42")]
	public void SetTextureProperties(FilterMode filterMode = FilterMode.Bilinear, TextureWrapMode wrapMode = TextureWrapMode.Clamp, int anisoLevel = 0)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000253")]
	[Address(RVA = "0x8EFD38", Offset = "0x8EFD38", VA = "0x8EFD38", Slot = "152")]
	protected unsafe virtual void ApplyTextureProperties(Texture texture)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
			FilterMode filterMode = default;
			((FilterMode*)(int)filterMode)->value__ = (flag ? 1 : 0);
			TextureWrapMode textureWrapMode = default;
			((TextureWrapMode*)(int)textureWrapMode)->value__ = (flag ? 1 : 0);
		}
	}

	[Token(Token = "0x6000254")]
	[Address(RVA = "0x8F4EF7", Offset = "0x8F4EF7", VA = "0x8F4EF7", Slot = "153")]
	public virtual void GrabAudio(float[] buffer, int floatCount, int channelCount)
	{
	}

	[Token(Token = "0x6000255")]
	[Address(RVA = "0x8F4EF8", Offset = "0x8F4EF8", VA = "0x8F4EF8", Slot = "154")]
	public virtual bool IsPlaybackStalled()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x8F4EFB", Offset = "0x8F4EFB", VA = "0x8F4EFB", Slot = "78")]
	public bool LoadSubtitlesSRT(string data)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		List<Subtitle> list = default;
		return list != null;
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x8F5563", Offset = "0x8F5563", VA = "0x8F5563", Slot = "155")]
	public virtual void UpdateSubtitles()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x8F5735", Offset = "0x8F5735", VA = "0x8F5735", Slot = "156")]
	public virtual int GetSubtitleIndex()
	{
		return 0;
	}

	[Token(Token = "0x6000259")]
	[Address(RVA = "0x8F5748", Offset = "0x8F5748", VA = "0x8F5748", Slot = "157")]
	public virtual string GetSubtitleText()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x8EFF71", Offset = "0x8EFF71", VA = "0x8EFF71", Slot = "158")]
	public virtual void OnEnable()
	{
	}
}
