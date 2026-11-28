using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000016")]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
public class AudioOutput : MonoBehaviour
{
	[Token(Token = "0x2000017")]
	public enum AudioOutputMode
	{
		[Token(Token = "0x4000084")]
		Single,
		[Token(Token = "0x4000085")]
		Multiple
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400007F")]
	public AudioOutputMode _audioOutputMode;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000080")]
	[SerializeField]
	private MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000081")]
	private AudioSource _audioSource;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000082")]
	[HideInInspector]
	public int _channelMask;

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x8F3AF8", Offset = "0x8F3AF8", VA = "0x8F3AF8")]
	public AudioOutput()
	{
	}

	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x8F3B2D", Offset = "0x8F3B2D", VA = "0x8F3B2D")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x8F3B80", Offset = "0x8F3B80", VA = "0x8F3B80")]
	private void Start()
	{
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x8F3D74", Offset = "0x8F3D74", VA = "0x8F3D74")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x8F3D9A", Offset = "0x8F3D9A", VA = "0x8F3D9A")]
	private void Update()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			num2++;
		}
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x8F3BA8", Offset = "0x8F3BA8", VA = "0x8F3BA8")]
	public void ChangeMediaPlayer(MediaPlayer newPlayer)
	{
		//IL_000f: Expected Obj, but got I8
		int num = 0;
		bool flag = default;
		MediaPlayerEvent mediaPlayerEvent = default;
		if (flag)
		{
			((UnityEventBase)mediaPlayerEvent).m_TypeName = (string)0;
		}
		((UnityEventBase)mediaPlayerEvent).m_TypeName = (string)(object)mediaPlayerEvent;
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if (((UnityEventBase)mediaPlayerEvent).m_TypeName == null)
			{
			}
			MediaPlayerEvent mediaPlayerEvent2 = default;
			if (mediaPlayerEvent2 != null)
			{
			}
		}
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x8F4253", Offset = "0x8F4253", VA = "0x8F4253")]
	private void OnMediaPlayerEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x8F3EF6", Offset = "0x8F3EF6", VA = "0x8F3EF6")]
	private static void ApplyAudioSettings(MediaPlayer player, AudioSource audioSource)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			num2++;
			int num3 = 0;
			num3++;
			int num4 = 0;
			num4++;
			int num5 = 0;
			if (num4 == 0)
			{
			}
		}
	}
}
