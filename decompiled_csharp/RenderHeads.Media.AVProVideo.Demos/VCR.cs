using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000013")]
public class VCR : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400004E")]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004F")]
	public MediaPlayer _mediaPlayerB;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000050")]
	public DisplayUGUI _mediaDisplay;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000051")]
	public Slider _videoSeekSlider;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000052")]
	private float _setVideoSeekSliderValue;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000053")]
	private bool _wasPlayingOnScrub;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000054")]
	public Slider _audioVolumeSlider;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000055")]
	private float _setAudioVolumeSliderValue;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000056")]
	public Toggle _AutoStartToggle;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000057")]
	public Toggle _MuteToggle;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000058")]
	public MediaPlayer.FileLocation _location;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000059")]
	public string _folder;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400005A")]
	public string[] _videoFiles;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400005B")]
	private int _VideoIndex;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400005C")]
	private MediaPlayer _loadingPlayer;

	[Token(Token = "0x17000003")]
	public MediaPlayer PlayingPlayer
	{
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x902C7B", Offset = "0x902C7B", VA = "0x902C7B")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000004")]
	public MediaPlayer LoadingPlayer
	{
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x902D0A", Offset = "0x902D0A", VA = "0x902D0A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x902B3D", Offset = "0x902B3D", VA = "0x902B3D")]
	public VCR()
	{
		uint num = default;
		if (num == 0)
		{
		}
		if (num != 0 && num == 0)
		{
			int num2 = 0;
		}
		int num3 = 0;
		if (num != 0 && num == 0)
		{
			int num4 = 0;
		}
		int num5 = 0;
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x902D12", Offset = "0x902D12", VA = "0x902D12")]
	private void SwapPlayers()
	{
		MediaPlayer mediaPlayer = default;
		if ((object)mediaPlayer == null)
		{
		}
		if (mediaPlayer.m_Control == null)
		{
		}
		int num = 0;
		num++;
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
		}
		if (num != 0)
		{
		}
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x902EF7", Offset = "0x902EF7", VA = "0x902EF7")]
	public void OnOpenVideoFile()
	{
		int num = 0;
		int num2 = 0;
		string text = default;
		if (text == null)
		{
		}
		int num3 = 0;
		bool flag = default;
		if (!flag || text == null)
		{
		}
		if (text != null)
		{
		}
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x9030B2", Offset = "0x9030B2", VA = "0x9030B2")]
	public void OnAutoStartChange()
	{
		MediaPlayer mediaPlayer = default;
		if (!mediaPlayer.m_AudioFocusEnabled)
		{
		}
		int num = 0;
		bool flag = default;
		MediaPlayer mediaPlayer2 = default;
		if (flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (flag2)
			{
				if ((object)mediaPlayer == null)
				{
				}
				bool flag3 = default;
				if (flag3)
				{
					if ((object)mediaPlayer2 == null)
					{
					}
					bool autoStart = mediaPlayer2.m_AutoStart;
					if ((object)mediaPlayer2 == null)
					{
					}
					bool flag4 = default;
					if (flag4)
					{
						if ((object)mediaPlayer2 == null)
						{
						}
						int num3 = 0;
						bool autoStart2 = default;
						mediaPlayer2.m_AutoStart = autoStart2;
					}
				}
			}
		}
		int num4 = 0;
		bool flag5 = default;
		if (!flag5)
		{
			return;
		}
		int num5 = 0;
		bool flag6 = default;
		if (!flag6)
		{
			return;
		}
		if ((object)mediaPlayer2 == null)
		{
		}
		bool flag7 = default;
		if (!flag7)
		{
			return;
		}
		if ((object)mediaPlayer2 == null)
		{
		}
		bool autoStart3 = mediaPlayer2.m_AutoStart;
		if ((object)mediaPlayer2 == null)
		{
		}
		bool flag8 = default;
		if (flag8)
		{
			int num6 = 0;
			if ((object)mediaPlayer2 == null)
			{
			}
			bool autoStart4 = default;
			mediaPlayer2.m_AutoStart = autoStart4;
		}
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x90336D", Offset = "0x90336D", VA = "0x90336D")]
	public void OnMuteChange()
	{
		MediaPlayer mediaPlayer = default;
		if (!mediaPlayer.m_AudioFocusEnabled)
		{
		}
		int num = 0;
		bool flag = default;
		int num3 = default;
		if (flag)
		{
			MediaPlayer mediaPlayer2 = default;
			if ((object)mediaPlayer2 == null)
			{
			}
			IMediaControl control = mediaPlayer2.m_Control;
			int num2 = 0;
			if (control == null)
			{
			}
			num3 = 0;
			num3++;
		}
		int num4 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num5 = 0;
			if (num3 == 0)
			{
			}
			int num6 = 0;
			num6++;
		}
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x9035B7", Offset = "0x9035B7", VA = "0x9035B7")]
	public void OnPlayButton()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			MediaPlayer mediaPlayer = default;
			if ((object)mediaPlayer == null)
			{
			}
			if (mediaPlayer.m_Control == null)
			{
			}
			int num2 = 0;
			num2++;
		}
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x9036D1", Offset = "0x9036D1", VA = "0x9036D1")]
	public void OnPauseButton()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			MediaPlayer mediaPlayer = default;
			if ((object)mediaPlayer == null)
			{
			}
			if (mediaPlayer.m_Control == null)
			{
			}
			int num2 = 0;
			num2++;
		}
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x9037EB", Offset = "0x9037EB", VA = "0x9037EB")]
	public void OnVideoSeekSlider()
	{
		MediaPlayer mediaPlayer = default;
		if (!mediaPlayer.m_AudioFocusEnabled)
		{
		}
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if ((object)mediaPlayer == null)
			{
			}
			if ((object)mediaPlayer == null)
			{
			}
			MediaPlayer mediaPlayer2 = default;
			if ((object)mediaPlayer2 == null)
			{
			}
			IMediaControl control = mediaPlayer2.m_Control;
			if ((object)mediaPlayer2 == null)
			{
			}
			MediaPlayer mediaPlayer3 = default;
			if ((object)mediaPlayer3 == null)
			{
			}
			if (mediaPlayer3.m_Info == null)
			{
			}
			int num3 = 0;
			if (num3 + 1 == 0)
			{
			}
			int num4 = 0;
			num4++;
		}
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x903A7E", Offset = "0x903A7E", VA = "0x903A7E")]
	public void OnVideoSliderDown()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			MediaPlayer mediaPlayer = default;
			if ((object)mediaPlayer == null)
			{
			}
			if (mediaPlayer.m_Control == null)
			{
			}
			int num2 = 0;
			num2++;
			MediaPlayer mediaPlayer2 = default;
			if ((object)mediaPlayer2 == null)
			{
			}
			if (mediaPlayer2.m_Control == null)
			{
			}
			int num3 = 0;
			num3++;
		}
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x903C52", Offset = "0x903C52", VA = "0x903C52")]
	public void OnVideoSliderUp()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			MediaPlayer mediaPlayer = default;
			if ((object)mediaPlayer == null)
			{
			}
			if (mediaPlayer.m_Control == null)
			{
			}
			int num2 = 0;
			num2++;
		}
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x903D82", Offset = "0x903D82", VA = "0x903D82")]
	public void OnAudioVolumeSlider()
	{
		MediaPlayer mediaPlayer = default;
		if (!mediaPlayer.m_AudioFocusEnabled)
		{
		}
		int num = 0;
		bool flag = default;
		int num3 = default;
		if (flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (flag2)
			{
				if ((object)mediaPlayer == null)
				{
				}
				if ((object)mediaPlayer == null)
				{
				}
				MediaPlayer mediaPlayer2 = default;
				if ((object)mediaPlayer2 == null)
				{
				}
				IMediaControl control = mediaPlayer2.m_Control;
				if ((object)mediaPlayer2 == null)
				{
				}
				num3 = 0;
				num3++;
			}
		}
		int num4 = 0;
		bool flag3 = default;
		if (!flag3)
		{
			return;
		}
		int num5 = 0;
		bool flag4 = default;
		if (flag4)
		{
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num6 = 0;
			num6++;
		}
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x9040F0", Offset = "0x9040F0", VA = "0x9040F0")]
	public void OnRewindButton()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			MediaPlayer mediaPlayer = default;
			if ((object)mediaPlayer == null)
			{
			}
			if (mediaPlayer.m_Control == null)
			{
			}
			int num2 = 0;
			num2++;
		}
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x90420A", Offset = "0x90420A", VA = "0x90420A")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x904215", Offset = "0x904215", VA = "0x904215")]
	private void Start()
	{
		MediaPlayer mediaPlayer = default;
		if (!mediaPlayer.m_AudioFocusEnabled)
		{
		}
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		MediaPlayer mediaPlayer2 = default;
		if ((object)mediaPlayer2 == null)
		{
		}
		MediaPlayerEvent mediaPlayerEvent = default;
		if (mediaPlayerEvent == null)
		{
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if (mediaPlayerEvent == null)
			{
			}
			MediaPlayerEvent mediaPlayerEvent2 = default;
			if (mediaPlayerEvent2 != null)
			{
			}
		}
		int num3 = 0;
		bool flag3 = default;
		int num4 = default;
		if (flag3)
		{
			MediaPlayer mediaPlayer3 = default;
			if ((object)mediaPlayer3 == null)
			{
			}
			if ((long)mediaPlayer3.m_Control != 0)
			{
				MediaPlayer mediaPlayer4 = default;
				if ((object)mediaPlayer4 == null)
				{
				}
				if (mediaPlayer4.m_Control == null)
				{
				}
				num4 = 0;
				num4++;
				if (num4 != 0)
				{
				}
			}
		}
		MediaPlayer mediaPlayer5 = default;
		if ((object)mediaPlayer5 == null)
		{
		}
		bool autoStart = mediaPlayer5.m_AutoStart;
		if (num4 == 0)
		{
		}
		MediaPlayer mediaPlayer6 = default;
		if ((object)mediaPlayer6 != null)
		{
		}
	}

	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x904598", Offset = "0x904598", VA = "0x904598")]
	private void Update()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		MediaPlayer mediaPlayer = default;
		if ((object)mediaPlayer == null)
		{
		}
		if ((long)mediaPlayer.m_Info != 0)
		{
			MediaPlayer mediaPlayer2 = default;
			if ((object)mediaPlayer2 == null)
			{
			}
			if (mediaPlayer2.m_Info == null)
			{
			}
			int num2 = 0;
			num2++;
			int num3 = 0;
			MediaPlayer mediaPlayer3 = default;
			if ((object)mediaPlayer3 == null)
			{
			}
			if (mediaPlayer3.m_Control == null)
			{
			}
			int num4 = 0;
			num4++;
			MediaPlayer mediaPlayer4 = default;
			if ((object)mediaPlayer4 == null)
			{
			}
			if (mediaPlayer4.m_Info == null)
			{
			}
			int num5 = 0;
			num5++;
			int num6 = 0;
			float num7 = Mathf.Clamp(0f, 0f, 0f);
			if (num5 != 0)
			{
			}
		}
	}

	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x9048EB", Offset = "0x9048EB", VA = "0x9048EB")]
	public void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
		int num = 0;
	}
}
