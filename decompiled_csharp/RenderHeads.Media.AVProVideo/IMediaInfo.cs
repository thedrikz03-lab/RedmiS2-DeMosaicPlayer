using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200003F")]
public interface IMediaInfo
{
	[Token(Token = "0x600029C")]
	[Address(Slot = "0")]
	float GetDurationMs();

	[Token(Token = "0x600029D")]
	[Address(Slot = "1")]
	int GetVideoWidth();

	[Token(Token = "0x600029E")]
	[Address(Slot = "2")]
	int GetVideoHeight();

	[Token(Token = "0x600029F")]
	[Address(Slot = "3")]
	Rect GetCropRect();

	[Token(Token = "0x60002A0")]
	[Address(Slot = "4")]
	float GetVideoFrameRate();

	[Token(Token = "0x60002A1")]
	[Address(Slot = "5")]
	float GetVideoDisplayRate();

	[Token(Token = "0x60002A2")]
	[Address(Slot = "6")]
	bool HasVideo();

	[Token(Token = "0x60002A3")]
	[Address(Slot = "7")]
	bool HasAudio();

	[Token(Token = "0x60002A4")]
	[Address(Slot = "8")]
	int GetAudioTrackCount();

	[Token(Token = "0x60002A5")]
	[Address(Slot = "9")]
	string GetAudioTrackId(int index);

	[Token(Token = "0x60002A6")]
	[Address(Slot = "10")]
	string GetCurrentAudioTrackId();

	[Token(Token = "0x60002A7")]
	[Address(Slot = "11")]
	int GetCurrentAudioTrackBitrate();

	[Token(Token = "0x60002A8")]
	[Address(Slot = "12")]
	int GetVideoTrackCount();

	[Token(Token = "0x60002A9")]
	[Address(Slot = "13")]
	string GetVideoTrackId(int index);

	[Token(Token = "0x60002AA")]
	[Address(Slot = "14")]
	string GetCurrentVideoTrackId();

	[Token(Token = "0x60002AB")]
	[Address(Slot = "15")]
	int GetCurrentVideoTrackBitrate();

	[Token(Token = "0x60002AC")]
	[Address(Slot = "16")]
	string GetPlayerDescription();

	[Token(Token = "0x60002AD")]
	[Address(Slot = "17")]
	bool PlayerSupportsLinearColorSpace();

	[Token(Token = "0x60002AE")]
	[Address(Slot = "18")]
	bool IsPlaybackStalled();

	[Token(Token = "0x60002AF")]
	[Address(Slot = "19")]
	float[] GetTextureTransform();
}
