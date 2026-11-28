using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200003E")]
public interface IMediaControl
{
	[Token(Token = "0x600026E")]
	[Address(Slot = "0")]
	bool OpenVideoFromFile(string path, long offset, string httpHeaderJson);

	[Token(Token = "0x600026F")]
	[Address(Slot = "1")]
	bool OpenVideoFromBuffer(byte[] buffer);

	[Token(Token = "0x6000270")]
	[Address(Slot = "2")]
	void CloseVideo();

	[Token(Token = "0x6000271")]
	[Address(Slot = "3")]
	void SetLooping(bool bLooping);

	[Token(Token = "0x6000272")]
	[Address(Slot = "4")]
	bool IsLooping();

	[Token(Token = "0x6000273")]
	[Address(Slot = "5")]
	bool HasMetaData();

	[Token(Token = "0x6000274")]
	[Address(Slot = "6")]
	bool CanPlay();

	[Token(Token = "0x6000275")]
	[Address(Slot = "7")]
	bool IsPlaying();

	[Token(Token = "0x6000276")]
	[Address(Slot = "8")]
	bool IsSeeking();

	[Token(Token = "0x6000277")]
	[Address(Slot = "9")]
	bool IsPaused();

	[Token(Token = "0x6000278")]
	[Address(Slot = "10")]
	bool IsFinished();

	[Token(Token = "0x6000279")]
	[Address(Slot = "11")]
	bool IsBuffering();

	[Token(Token = "0x600027A")]
	[Address(Slot = "12")]
	void Play();

	[Token(Token = "0x600027B")]
	[Address(Slot = "13")]
	void Pause();

	[Token(Token = "0x600027C")]
	[Address(Slot = "14")]
	void Stop();

	[Token(Token = "0x600027D")]
	[Address(Slot = "15")]
	void Rewind();

	[Token(Token = "0x600027E")]
	[Address(Slot = "16")]
	void Seek(float timeMs);

	[Token(Token = "0x600027F")]
	[Address(Slot = "17")]
	void SeekFast(float timeMs);

	[Token(Token = "0x6000280")]
	[Address(Slot = "18")]
	float GetCurrentTimeMs();

	[Token(Token = "0x6000281")]
	[Address(Slot = "19")]
	float GetPlaybackRate();

	[Token(Token = "0x6000282")]
	[Address(Slot = "20")]
	void SetPlaybackRate(float rate);

	[Token(Token = "0x6000283")]
	[Address(Slot = "21")]
	void MuteAudio(bool bMute);

	[Token(Token = "0x6000284")]
	[Address(Slot = "22")]
	bool IsMuted();

	[Token(Token = "0x6000285")]
	[Address(Slot = "23")]
	void SetVolume(float volume);

	[Token(Token = "0x6000286")]
	[Address(Slot = "24")]
	void SetBalance(float balance);

	[Token(Token = "0x6000287")]
	[Address(Slot = "25")]
	float GetVolume();

	[Token(Token = "0x6000288")]
	[Address(Slot = "26")]
	float GetBalance();

	[Token(Token = "0x6000289")]
	[Address(Slot = "27")]
	int GetCurrentAudioTrack();

	[Token(Token = "0x600028A")]
	[Address(Slot = "28")]
	void SetAudioTrack(int index);

	[Token(Token = "0x600028B")]
	[Address(Slot = "29")]
	int GetCurrentVideoTrack();

	[Token(Token = "0x600028C")]
	[Address(Slot = "30")]
	void SetVideoTrack(int index);

	[Token(Token = "0x600028D")]
	[Address(Slot = "31")]
	float GetBufferingProgress();

	[Token(Token = "0x600028E")]
	[Address(Slot = "32")]
	int GetBufferedTimeRangeCount();

	[Token(Token = "0x600028F")]
	[Address(Slot = "33")]
	bool GetBufferedTimeRange(int index, ref float startTimeMs, ref float endTimeMs);

	[Token(Token = "0x6000290")]
	[Address(Slot = "34")]
	ErrorCode GetLastError();

	[Token(Token = "0x6000291")]
	[Address(Slot = "35")]
	void SetTextureProperties(FilterMode filterMode = FilterMode.Bilinear, TextureWrapMode wrapMode = TextureWrapMode.Clamp, int anisoLevel = 1);

	[Token(Token = "0x6000292")]
	[Address(Slot = "36")]
	void GrabAudio(float[] buffer, int floatCount, int channelCount);

	[Token(Token = "0x6000293")]
	[Address(Slot = "37")]
	int GetNumAudioChannels();

	[Token(Token = "0x6000294")]
	[Address(Slot = "38")]
	void SetAudioHeadRotation(Quaternion q);

	[Token(Token = "0x6000295")]
	[Address(Slot = "39")]
	void ResetAudioHeadRotation();

	[Token(Token = "0x6000296")]
	[Address(Slot = "40")]
	void SetAudioChannelMode(Audio360ChannelMode channelMode);

	[Token(Token = "0x6000297")]
	[Address(Slot = "41")]
	void SetAudioFocusEnabled(bool enabled);

	[Token(Token = "0x6000298")]
	[Address(Slot = "42")]
	void SetAudioFocusProperties(float offFocusLevel, float widthDegrees);

	[Token(Token = "0x6000299")]
	[Address(Slot = "43")]
	void SetAudioFocusRotation(Quaternion q);

	[Token(Token = "0x600029A")]
	[Address(Slot = "44")]
	void ResetAudioFocus();

	[Token(Token = "0x600029B")]
	[Address(Slot = "45")]
	bool WaitForNextFrame(Camera dummyCamera, int previousFrameCount);
}
