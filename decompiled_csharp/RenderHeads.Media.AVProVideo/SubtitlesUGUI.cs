using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000032")]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class SubtitlesUGUI : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400015F")]
	[SerializeField]
	private MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000160")]
	[SerializeField]
	private Text _text;

	[Token(Token = "0x60001AF")]
	[Address(RVA = "0x919BC8", Offset = "0x919BC8", VA = "0x919BC8")]
	public SubtitlesUGUI()
	{
	}

	[Token(Token = "0x60001B0")]
	[Address(RVA = "0x919BEE", Offset = "0x919BEE", VA = "0x919BEE")]
	private void Start()
	{
	}

	[Token(Token = "0x60001B1")]
	[Address(RVA = "0x919DE6", Offset = "0x919DE6", VA = "0x919DE6")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60001B2")]
	[Address(RVA = "0x919C16", Offset = "0x919C16", VA = "0x919C16")]
	public void ChangeMediaPlayer(MediaPlayer newPlayer)
	{
		//IL_000f: Expected Obj, but got I8
		int num = 0;
		bool flag = default;
		MediaPlayerEvent mediaPlayerEvent = default;
		if (flag)
		{
			((UnityEventBase)mediaPlayerEvent).m_PersistentCalls = (UnityEngine.Events.PersistentCallGroup)0;
		}
		((UnityEventBase)mediaPlayerEvent).m_PersistentCalls = (UnityEngine.Events.PersistentCallGroup)(object)mediaPlayerEvent;
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if (((UnityEventBase)mediaPlayerEvent).m_PersistentCalls == null)
			{
			}
			MediaPlayerEvent mediaPlayerEvent2 = default;
			if (mediaPlayerEvent2 != null)
			{
			}
		}
	}

	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x919E0C", Offset = "0x919E0C", VA = "0x919E0C")]
	private void OnMediaPlayerEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
		int num = 0;
		if (num + 1 == 0)
		{
		}
		string text = default;
		if (text == null)
		{
		}
		string text2 = default;
		if (text2 == null)
		{
		}
		string text3 = default;
		if (text3 != null)
		{
		}
	}
}
