using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200001D")]
[AttributeAttribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MediaPlayer : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200001E")]
	public class Setup
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000109")]
		public bool displayDebugGUI;

		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x400010A")]
		public bool persistent;

		[Token(Token = "0x600017C")]
		[Address(RVA = "0x916A1C", Offset = "0x916A1C", VA = "0x916A1C")]
		public Setup()
		{
		}
	}

	[Token(Token = "0x200001F")]
	public enum FileLocation
	{
		[Token(Token = "0x400010C")]
		AbsolutePathOrURL,
		[Token(Token = "0x400010D")]
		RelativeToProjectFolder,
		[Token(Token = "0x400010E")]
		RelativeToStreamingAssetsFolder,
		[Token(Token = "0x400010F")]
		RelativeToDataFolder,
		[Token(Token = "0x4000110")]
		RelativeToPeristentDataFolder
	}

	[Serializable]
	[Token(Token = "0x2000020")]
	public class PlatformOptions
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000111")]
		public bool overridePath;

		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000112")]
		public FileLocation pathLocation;

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000113")]
		public string path;

		[Token(Token = "0x600017D")]
		[Address(RVA = "0x9165BE", Offset = "0x9165BE", VA = "0x9165BE")]
		public PlatformOptions()
		{
		}

		[Token(Token = "0x600017E")]
		[Address(RVA = "0x91669E", Offset = "0x91669E", VA = "0x91669E", Slot = "4")]
		public virtual bool IsModified()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Serializable]
	[Token(Token = "0x2000021")]
	public class OptionsWindows : PlatformOptions
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000114")]
		public Windows.VideoApi videoApi;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000115")]
		public bool useHardwareDecoding;

		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000116")]
		public bool useUnityAudio;

		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000117")]
		public bool forceAudioResample;

		[FieldOffset(Offset = "0x1B")]
		[Token(Token = "0x4000118")]
		public bool useTextureMips;

		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000119")]
		public bool hintAlphaChannel;

		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x400011A")]
		public bool useLowLatency;

		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400011B")]
		public string forceAudioOutputDeviceName;

		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400011C")]
		public List<string> preferredFilters;

		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400011D")]
		public bool enableAudio360;

		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400011E")]
		public Audio360ChannelMode audio360ChannelMode;

		[Token(Token = "0x600017F")]
		[Address(RVA = "0x90D139", Offset = "0x90D139", VA = "0x90D139")]
		public OptionsWindows()
		{
		}

		[Token(Token = "0x6000180")]
		[Address(RVA = "0x916838", Offset = "0x916838", VA = "0x916838", Slot = "4")]
		public override bool IsModified()
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Serializable]
	[Token(Token = "0x2000022")]
	public class OptionsMacOSX : PlatformOptions
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400011F")]
		[Multiline]
		public string httpHeaderJson;

		[Token(Token = "0x6000181")]
		[Address(RVA = "0x90D1E7", Offset = "0x90D1E7", VA = "0x90D1E7")]
		public OptionsMacOSX()
		{
		}

		[Token(Token = "0x6000182")]
		[Address(RVA = "0x916731", Offset = "0x916731", VA = "0x916731", Slot = "4")]
		public override bool IsModified()
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	[Token(Token = "0x2000023")]
	public class OptionsIOS : PlatformOptions
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000120")]
		public bool useYpCbCr420Textures;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000121")]
		[Multiline]
		public string httpHeaderJson;

		[Token(Token = "0x6000183")]
		[Address(RVA = "0x90D215", Offset = "0x90D215", VA = "0x90D215")]
		public OptionsIOS()
		{
		}

		[Token(Token = "0x6000184")]
		[Address(RVA = "0x9166A7", Offset = "0x9166A7", VA = "0x9166A7", Slot = "4")]
		public override bool IsModified()
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Serializable]
	[Token(Token = "0x2000024")]
	public class OptionsTVOS : PlatformOptions
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000122")]
		public bool useYpCbCr420Textures;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000123")]
		[Multiline]
		public string httpHeaderJson;

		[Token(Token = "0x6000185")]
		[Address(RVA = "0x90D247", Offset = "0x90D247", VA = "0x90D247")]
		public OptionsTVOS()
		{
		}

		[Token(Token = "0x6000186")]
		[Address(RVA = "0x9167AE", Offset = "0x9167AE", VA = "0x9167AE", Slot = "4")]
		public override bool IsModified()
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Serializable]
	[Token(Token = "0x2000025")]
	public class OptionsAndroid : PlatformOptions
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000124")]
		public Android.VideoApi videoApi;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000125")]
		public bool useFastOesPath;

		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000126")]
		public bool showPosterFrame;

		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000127")]
		public bool enableAudio360;

		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000128")]
		public Audio360ChannelMode audio360ChannelMode;

		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000129")]
		[Multiline]
		public string httpHeaderJson;

		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400012A")]
		[SerializeField]
		[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x0", Offset = "0x0")]
		public int fileOffset;

		[Token(Token = "0x6000187")]
		[Address(RVA = "0x90D279", Offset = "0x90D279", VA = "0x90D279")]
		public OptionsAndroid()
		{
		}

		[Token(Token = "0x6000188")]
		[Address(RVA = "0x9165EC", Offset = "0x9165EC", VA = "0x9165EC", Slot = "4")]
		public override bool IsModified()
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Serializable]
	[Token(Token = "0x2000026")]
	public class OptionsWindowsPhone : PlatformOptions
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400012B")]
		public bool useHardwareDecoding;

		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x400012C")]
		public bool useUnityAudio;

		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x400012D")]
		public bool forceAudioResample;

		[FieldOffset(Offset = "0x17")]
		[Token(Token = "0x400012E")]
		public bool useTextureMips;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400012F")]
		public bool useLowLatency;

		[Token(Token = "0x6000189")]
		[Address(RVA = "0x90D2AE", Offset = "0x90D2AE", VA = "0x90D2AE")]
		public OptionsWindowsPhone()
		{
		}

		[Token(Token = "0x600018A")]
		[Address(RVA = "0x91693F", Offset = "0x91693F", VA = "0x91693F", Slot = "4")]
		public override bool IsModified()
		{
			return true;
		}
	}

	[Serializable]
	[Token(Token = "0x2000027")]
	public class OptionsWindowsUWP : PlatformOptions
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000130")]
		public bool useHardwareDecoding;

		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x4000131")]
		public bool useUnityAudio;

		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x4000132")]
		public bool forceAudioResample;

		[FieldOffset(Offset = "0x17")]
		[Token(Token = "0x4000133")]
		public bool useTextureMips;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000134")]
		public bool useLowLatency;

		[Token(Token = "0x600018B")]
		[Address(RVA = "0x90D2E4", Offset = "0x90D2E4", VA = "0x90D2E4")]
		public OptionsWindowsUWP()
		{
		}

		[Token(Token = "0x600018C")]
		[Address(RVA = "0x916977", Offset = "0x916977", VA = "0x916977", Slot = "4")]
		public override bool IsModified()
		{
			return true;
		}
	}

	[Serializable]
	[Token(Token = "0x2000028")]
	public class OptionsWebGL : PlatformOptions
	{
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x90D31A", Offset = "0x90D31A", VA = "0x90D31A")]
		public OptionsWebGL()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000029")]
	public class OptionsPS4 : PlatformOptions
	{
		[Token(Token = "0x600018E")]
		[Address(RVA = "0x90D348", Offset = "0x90D348", VA = "0x90D348")]
		public OptionsPS4()
		{
		}
	}

	[Token(Token = "0x200002A")]
	public delegate void ProcessExtractedFrame(Texture2D extractedFrame);

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40000C5")]
	public FileLocation m_VideoLocation;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C6")]
	public string m_VideoPath;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000C7")]
	public bool m_AutoOpen;

	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x40000C8")]
	public bool m_AutoStart;

	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x40000C9")]
	public bool m_Loop;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000CA")]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	public float m_Volume;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000CB")]
	[SerializeField]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	private float m_Balance;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000CC")]
	public bool m_Muted;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000CD")]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	[SerializeField]
	public float m_PlaybackRate;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000CE")]
	public bool m_Resample;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40000CF")]
	public Resampler.ResampleMode m_ResampleMode;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000D0")]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	public int m_ResampleBufferSize;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000D1")]
	private Resampler m_Resampler;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000D2")]
	[SerializeField]
	private bool m_DebugGui;

	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x40000D3")]
	[SerializeField]
	private bool m_DebugGuiControls;

	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x40000D4")]
	[SerializeField]
	private bool m_Persistent;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000D5")]
	public StereoPacking m_StereoPacking;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000D6")]
	public AlphaPacking m_AlphaPacking;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40000D7")]
	public bool m_DisplayDebugStereoColorTint;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000D8")]
	public FilterMode m_FilterMode;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40000D9")]
	public TextureWrapMode m_WrapMode;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000DA")]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	public int m_AnisoLevel;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40000DB")]
	[SerializeField]
	private bool m_LoadSubtitles;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000DC")]
	[SerializeField]
	private FileLocation m_SubtitleLocation;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40000DD")]
	private FileLocation m_queueSubtitleLocation;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000DE")]
	[SerializeField]
	private string m_SubtitlePath;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40000DF")]
	private string m_queueSubtitlePath;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000E0")]
	private Coroutine m_loadSubtitlesRoutine;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40000E1")]
	[SerializeField]
	private Transform m_AudioHeadTransform;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000E2")]
	[SerializeField]
	private bool m_AudioFocusEnabled;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40000E3")]
	[SerializeField]
	private Transform m_AudioFocusTransform;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000E4")]
	[SerializeField]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	private float m_AudioFocusWidthDegrees;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40000E5")]
	[SerializeField]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	private float m_AudioFocusOffLevelDB;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000E6")]
	[SerializeField]
	private MediaPlayerEvent m_events;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40000E7")]
	private IMediaControl m_Control;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000E8")]
	private IMediaProducer m_Texture;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40000E9")]
	private IMediaInfo m_Info;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000EA")]
	private IMediaPlayer m_Player;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40000EB")]
	private IMediaSubtitles m_Subtitles;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000EC")]
	private IDisposable m_Dispose;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40000ED")]
	private bool m_VideoOpened;

	[FieldOffset(Offset = "0x9D")]
	[Token(Token = "0x40000EE")]
	private bool m_AutoStartTriggered;

	[FieldOffset(Offset = "0x9E")]
	[Token(Token = "0x40000EF")]
	private bool m_WasPlayingOnPause;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000F0")]
	private Coroutine _renderingCoroutine;

	[Token(Token = "0x40000F1")]
	private const int s_GuiDepth = -1000;

	[Token(Token = "0x40000F2")]
	private const float s_GuiScale = 1.5f;

	[Token(Token = "0x40000F3")]
	private const int s_GuiStartWidth = 10;

	[Token(Token = "0x40000F4")]
	private const int s_GuiWidth = 180;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40000F5")]
	private int m_GuiPositionX;

	[Token(Token = "0x40000F6")]
	private static bool s_GlobalStartup;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000F7")]
	private bool m_EventFired_ReadyToPlay;

	[FieldOffset(Offset = "0xA9")]
	[Token(Token = "0x40000F8")]
	private bool m_EventFired_Started;

	[FieldOffset(Offset = "0xAA")]
	[Token(Token = "0x40000F9")]
	private bool m_EventFired_FirstFrameReady;

	[FieldOffset(Offset = "0xAB")]
	[Token(Token = "0x40000FA")]
	private bool m_EventFired_FinishedPlaying;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40000FB")]
	private bool m_EventFired_MetaDataReady;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40000FC")]
	private int m_previousSubtitleIndex;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40000FD")]
	private bool m_isPlaybackStalled;

	[Token(Token = "0x40000FE")]
	private static Camera m_DummyCamera;

	[FieldOffset(Offset = "0xB5")]
	[Token(Token = "0x40000FF")]
	private bool m_FinishedFrameOpenCheck;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000100")]
	[SerializeField]
	private OptionsWindows _optionsWindows;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000101")]
	[SerializeField]
	private OptionsMacOSX _optionsMacOSX;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000102")]
	[SerializeField]
	private OptionsIOS _optionsIOS;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000103")]
	[SerializeField]
	private OptionsTVOS _optionsTVOS;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000104")]
	[SerializeField]
	private OptionsAndroid _optionsAndroid;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x4000105")]
	[SerializeField]
	private OptionsWindowsPhone _optionsWindowsPhone;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000106")]
	[SerializeField]
	private OptionsWindowsUWP _optionsWindowsUWP;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000107")]
	[SerializeField]
	private OptionsWebGL _optionsWebGL;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000108")]
	[SerializeField]
	private OptionsPS4 _optionsPS4;

	[Token(Token = "0x1700000F")]
	public Resampler FrameResampler
	{
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x8F09D6", Offset = "0x8F09D6", VA = "0x8F09D6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000010")]
	public bool DisplayDebugGUI
	{
		[Token(Token = "0x6000125")]
		[Address(RVA = "0x90D376", Offset = "0x90D376", VA = "0x90D376")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x90D37F", Offset = "0x90D37F", VA = "0x90D37F")]
		set
		{
		}
	}

	[Token(Token = "0x17000011")]
	public bool DisplayDebugGUIControls
	{
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x90D38B", Offset = "0x90D38B", VA = "0x90D38B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x90D394", Offset = "0x90D394", VA = "0x90D394")]
		set
		{
		}
	}

	[Token(Token = "0x17000012")]
	public bool Persistent
	{
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x90D3A0", Offset = "0x90D3A0", VA = "0x90D3A0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x90D3A9", Offset = "0x90D3A9", VA = "0x90D3A9")]
		set
		{
		}
	}

	[Token(Token = "0x17000013")]
	public IMediaInfo Info
	{
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x8F18CD", Offset = "0x8F18CD", VA = "0x8F18CD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000014")]
	public IMediaControl Control
	{
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x8F3EEB", Offset = "0x8F3EEB", VA = "0x8F3EEB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000015")]
	public IMediaPlayer Player
	{
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x90D3B5", Offset = "0x90D3B5", VA = "0x90D3B5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000016")]
	public virtual IMediaProducer TextureProducer
	{
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x90D3C0", Offset = "0x90D3C0", VA = "0x90D3C0", Slot = "4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000017")]
	public virtual IMediaSubtitles Subtitles
	{
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x90D3CB", Offset = "0x90D3CB", VA = "0x90D3CB", Slot = "5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000018")]
	public MediaPlayerEvent Events
	{
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x8F41E9", Offset = "0x8F41E9", VA = "0x8F41E9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000019")]
	public bool VideoOpened
	{
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x90D426", Offset = "0x90D426", VA = "0x90D426")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700001A")]
	public Transform AudioHeadTransform
	{
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x90D43E", Offset = "0x90D43E", VA = "0x90D43E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x90D432", Offset = "0x90D432", VA = "0x90D432")]
		set
		{
		}
	}

	[Token(Token = "0x1700001B")]
	public bool AudioFocusEnabled
	{
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x90D446", Offset = "0x90D446", VA = "0x90D446")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x90D44F", Offset = "0x90D44F", VA = "0x90D44F")]
		set
		{
		}
	}

	[Token(Token = "0x1700001C")]
	public float AudioFocusOffLevelDB
	{
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x90D45B", Offset = "0x90D45B", VA = "0x90D45B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x90D463", Offset = "0x90D463", VA = "0x90D463")]
		set
		{
		}
	}

	[Token(Token = "0x1700001D")]
	public float AudioFocusWidthDegrees
	{
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x90D473", Offset = "0x90D473", VA = "0x90D473")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x90D47B", Offset = "0x90D47B", VA = "0x90D47B")]
		set
		{
		}
	}

	[Token(Token = "0x1700001E")]
	public Transform AudioFocusTransform
	{
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x90D48B", Offset = "0x90D48B", VA = "0x90D48B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x90D493", Offset = "0x90D493", VA = "0x90D493")]
		set
		{
		}
	}

	[Token(Token = "0x1700001F")]
	public OptionsWindows PlatformOptionsWindows
	{
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x90D49F", Offset = "0x90D49F", VA = "0x90D49F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000020")]
	public OptionsMacOSX PlatformOptionsMacOSX
	{
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x90D4AA", Offset = "0x90D4AA", VA = "0x90D4AA")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000021")]
	public OptionsIOS PlatformOptionsIOS
	{
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x90D4B5", Offset = "0x90D4B5", VA = "0x90D4B5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000022")]
	public OptionsTVOS PlatformOptionsTVOS
	{
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x90D4C0", Offset = "0x90D4C0", VA = "0x90D4C0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000023")]
	public OptionsAndroid PlatformOptionsAndroid
	{
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x90D4CB", Offset = "0x90D4CB", VA = "0x90D4CB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000024")]
	public OptionsWindowsPhone PlatformOptionsWindowsPhone
	{
		[Token(Token = "0x6000141")]
		[Address(RVA = "0x90D4D6", Offset = "0x90D4D6", VA = "0x90D4D6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000025")]
	public OptionsWindowsUWP PlatformOptionsWindowsUWP
	{
		[Token(Token = "0x6000142")]
		[Address(RVA = "0x90D4E1", Offset = "0x90D4E1", VA = "0x90D4E1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000026")]
	public OptionsWebGL PlatformOptionsWebGL
	{
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x90D4EC", Offset = "0x90D4EC", VA = "0x90D4EC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000027")]
	public OptionsPS4 PlatformOptionsPS4
	{
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x90D4F7", Offset = "0x90D4F7", VA = "0x90D4F7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000028")]
	public bool SubtitlesEnabled
	{
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x90E036", Offset = "0x90E036", VA = "0x90E036")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000029")]
	public string SubtitlePath
	{
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x90E03F", Offset = "0x90E03F", VA = "0x90E03F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700002A")]
	public FileLocation SubtitleLocation
	{
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x90E047", Offset = "0x90E047", VA = "0x90E047")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x90CEFA", Offset = "0x90CEFA", VA = "0x90CEFA")]
	public MediaPlayer()
	{
		int num = 0;
		num++;
		int num2 = 0;
		int num3 = 0;
		num3++;
	}

	[Token(Token = "0x6000145")]
	[Address(RVA = "0x90D502", Offset = "0x90D502", VA = "0x90D502")]
	private void Awake()
	{
		int num = 0;
	}

	[Token(Token = "0x6000146")]
	[Address(RVA = "0x90D587", Offset = "0x90D587", VA = "0x90D587")]
	protected void Initialise()
	{
	}

	[Token(Token = "0x6000147")]
	[Address(RVA = "0x90D641", Offset = "0x90D641", VA = "0x90D641")]
	private void Start()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
	}

	[Token(Token = "0x6000148")]
	[Address(RVA = "0x8FA0CD", Offset = "0x8FA0CD", VA = "0x8FA0CD")]
	public bool OpenVideoFromFile(FileLocation location, string path, bool autoPlay = true)
	{
		bool result = default;
		return result;
	}

	[Token(Token = "0x6000149")]
	[Address(RVA = "0x8FB897", Offset = "0x8FB897", VA = "0x8FB897")]
	public bool OpenVideoFromBuffer(byte[] buffer, bool autoPlay = true)
	{
		int num = 0;
		bool result = default;
		return result;
	}

	[Token(Token = "0x600014D")]
	[Address(RVA = "0x90D9E2", Offset = "0x90D9E2", VA = "0x90D9E2")]
	public bool EnableSubtitles(FileLocation fileLocation, string filePath)
	{
		//IL_0006: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_004b: Expected Obj, but got I4
		//IL_004b: Expected Obj, but got I4
		if (string.IsNullOrEmpty((string)0))
		{
			int num = 0;
		}
		string text = default;
		if (text != null)
		{
		}
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
			if (flag)
			{
			}
			int num3 = 0;
		}
		if (File.ReadAllText((string)0) == null)
		{
		}
		int num4 = 0;
		num4++;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		string text2 = (string)0 + (string)num4;
		Debug.LogException((Exception)0, (UnityEngine.Object)num7);
		int num8 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600014E")]
	[Address(RVA = "0x90E10D", Offset = "0x90E10D", VA = "0x90E10D")]
	[DebuggerHidden]
	private IEnumerator LoadSubtitlesCoroutine(string url, FileLocation fileLocation, string filePath)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600014F")]
	[Address(RVA = "0x90E1EB", Offset = "0x90E1EB", VA = "0x90E1EB")]
	public void DisableSubtitles()
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6000150")]
	[Address(RVA = "0x90DE6D", Offset = "0x90DE6D", VA = "0x90DE6D")]
	private bool OpenVideoFromBufferInternal(byte[] buffer)
	{
		int num = 0;
		num++;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000151")]
	[Address(RVA = "0x90D70C", Offset = "0x90D70C", VA = "0x90D70C")]
	private bool OpenVideoFromFile()
	{
		//IL_0006: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		if (string.IsNullOrEmpty((string)0))
		{
			int num = 0;
		}
		bool flag = default;
		if (flag)
		{
		}
		string text = default;
		int num2 = default;
		if (text != null)
		{
			num2 = 0;
			num2++;
		}
		string text2 = (string)0 + (string)num2;
		int num3 = 0;
		int num4 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000152")]
	[Address(RVA = "0x90E335", Offset = "0x90E335", VA = "0x90E335")]
	private void SetPlaybackOptions()
	{
		int num = 0;
		num++;
		int num2 = 0;
		num2++;
		int num3 = 0;
		num3++;
		int num4 = 0;
		num4++;
		int num5 = 0;
		num5++;
		int num6 = 0;
		num6++;
	}

	[Token(Token = "0x6000153")]
	[Address(RVA = "0x8FDA8F", Offset = "0x8FDA8F", VA = "0x8FDA8F")]
	public void CloseVideo()
	{
		int num = 0;
		if (num == 0)
		{
		}
		if (num != 0)
		{
			int num2 = 0;
			num2++;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6000154")]
	[Address(RVA = "0x8FA494", Offset = "0x8FA494", VA = "0x8FA494")]
	public void Play()
	{
		int num = 0;
		num++;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6000155")]
	[Address(RVA = "0x8FA5E8", Offset = "0x8FA5E8", VA = "0x8FA5E8")]
	public void Pause()
	{
		int num = 0;
		num++;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6000156")]
	[Address(RVA = "0x90E840", Offset = "0x90E840", VA = "0x90E840")]
	public void Stop()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000157")]
	[Address(RVA = "0x904D8E", Offset = "0x904D8E", VA = "0x904D8E")]
	public void Rewind(bool pause)
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6000158")]
	[Address(RVA = "0x90E8EF", Offset = "0x90E8EF", VA = "0x90E8EF")]
	private void Update()
	{
		int num = 0;
		num++;
		int num2 = 0;
		num2++;
		int num3 = 0;
		bool flag = default;
		if (!flag)
		{
		}
		int num4 = 0;
		num4++;
	}

	[Token(Token = "0x6000159")]
	[Address(RVA = "0x90F676", Offset = "0x90F676", VA = "0x90F676")]
	private void LateUpdate()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		num++;
	}

	[Token(Token = "0x600015A")]
	[Address(RVA = "0x9110DD", Offset = "0x9110DD", VA = "0x9110DD")]
	private void OnEnable()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600015B")]
	[Address(RVA = "0x9111BE", Offset = "0x9111BE", VA = "0x9111BE")]
	private void OnDisable()
	{
		int num = 0;
		num++;
		int num2 = 0;
	}

	[Token(Token = "0x600015C")]
	[Address(RVA = "0x9112AA", Offset = "0x9112AA", VA = "0x9112AA")]
	private void OnDestroy()
	{
		int num = 0;
		num++;
		if (0 == 0)
		{
		}
	}

	[Token(Token = "0x600015D")]
	[Address(RVA = "0x911453", Offset = "0x911453", VA = "0x911453")]
	private void OnApplicationQuit()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600015E")]
	[Address(RVA = "0x90DE27", Offset = "0x90DE27", VA = "0x90DE27")]
	private void StartRenderCoroutine()
	{
	}

	[Token(Token = "0x600015F")]
	[Address(RVA = "0x90E809", Offset = "0x90E809", VA = "0x90E809")]
	private void StopRenderCoroutine()
	{
		int num = 0;
	}

	[Token(Token = "0x6000160")]
	[Address(RVA = "0x911551", Offset = "0x911551", VA = "0x911551")]
	[DebuggerHidden]
	private IEnumerator FinalRenderCapture()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000161")]
	[Address(RVA = "0x90E04F", Offset = "0x90E04F", VA = "0x90E04F")]
	public static Platform GetPlatform()
	{
		return Platform.Android;
	}

	[Token(Token = "0x6000162")]
	[Address(RVA = "0x90E32A", Offset = "0x90E32A", VA = "0x90E32A")]
	public PlatformOptions GetCurrentPlatformOptions()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000163")]
	[Address(RVA = "0x9115EA", Offset = "0x9115EA", VA = "0x9115EA")]
	public static string GetPath(FileLocation location)
	{
		//IL_001a: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		int num = 0;
		num += -6;
		if (num <= 3)
		{
			int num2 = 0;
			string dataPath = Application.dataPath;
			string text = Path.Combine((string)num2, dataPath);
			if (Path.GetFullPath((string)num2) != null)
			{
			}
		}
		int num3 = 0;
		string streamingAssetsPath = Application.streamingAssetsPath;
		int num4 = 0;
		string dataPath2 = Application.dataPath;
		int num5 = 0;
		return Application.persistentDataPath;
	}

	[Token(Token = "0x6000164")]
	[Address(RVA = "0x911726", Offset = "0x911726", VA = "0x911726")]
	public static string GetFilePath(string path, FileLocation location)
	{
		int num = 0;
		bool flag = default;
		if (flag || flag)
		{
		}
		string path2 = GetPath(FileLocation.AbsolutePathOrURL);
		int num2 = 0;
		string result = default;
		return result;
	}

	[Token(Token = "0x6000165")]
	[Address(RVA = "0x90E6F2", Offset = "0x90E6F2", VA = "0x90E6F2")]
	private long GetPlatformFileOffset()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000166")]
	[Address(RVA = "0x90E729", Offset = "0x90E729", VA = "0x90E729")]
	private string GetPlatformHttpHeaderJson()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		string result = default;
		return result;
	}

	[Token(Token = "0x6000167")]
	[Address(RVA = "0x90E055", Offset = "0x90E055", VA = "0x90E055")]
	private string GetPlatformFilePath(Platform platform, ref string filePath, ref FileLocation fileLocation)
	{
		string result = default;
		return result;
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0x911821", Offset = "0x911821", VA = "0x911821", Slot = "6")]
	public virtual BaseMediaPlayer CreatePlatformMediaPlayer()
	{
		//IL_0060: Expected Obj, but got I4
		bool flag = AndroidMediaPlayer.InitialisePlatform();
		int num13 = default;
		if (!flag || !flag)
		{
			int num = 0;
			RuntimePlatform platform = Application.platform;
			if (!flag)
			{
			}
			if (platform != RuntimePlatform.OSXEditor)
			{
				int num2 = 0;
			}
			int num3 = 0;
			int num4 = 0;
			if (SystemInfo.deviceModel != null)
			{
				int num5 = 0;
			}
			int num6 = 0;
			int num7 = 0;
			if (SystemInfo.processorType != null)
			{
				int num8 = 0;
			}
			int num9 = 0;
			int num10 = 0;
			if (SystemInfo.operatingSystem != null)
			{
				int num11 = 0;
			}
			int num12 = 0;
			num13 = 0;
			Debug.LogError(num13);
		}
		while (num13 != 0)
		{
		}
		while (true)
		{
			if (num13 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6000169")]
	[Address(RVA = "0x911C29", Offset = "0x911C29", VA = "0x911C29")]
	private bool ForceWaitForNewFrame(int lastFrameCount, float timeoutMs)
	{
		int num = 0;
		DateTime now = DateTime.Now;
		int num2 = 0;
		DateTime now2 = DateTime.Now;
		if (num2 == 0)
		{
		}
		int num3 = 0;
		num3++;
		int num4 = 0;
		num4++;
		int num5 = 0;
		if (num4 != 0)
		{
			int num6 = 0;
			num6++;
		}
		return true;
	}

	[Token(Token = "0x600016A")]
	[Address(RVA = "0x90ED6E", Offset = "0x90ED6E", VA = "0x90ED6E")]
	private void UpdateAudioFocus()
	{
		int num = 0;
		int num2 = 0;
		if (num2 + 1 == 0)
		{
		}
		int num3 = 0;
		num3++;
		int num4 = 0;
		bool flag = default;
		if (flag)
		{
			int num5 = 0;
			Quaternion identity = Quaternion.identity;
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 != 0)
		{
			int num6 = 0;
			num6++;
		}
	}

	[Token(Token = "0x600016B")]
	[Address(RVA = "0x90EBA1", Offset = "0x90EBA1", VA = "0x90EBA1")]
	private void UpdateAudioHeadTransform()
	{
		int num = 0;
		bool flag = default;
		int num3 = default;
		if (flag)
		{
			int num2 = 0;
			num3 = 0;
			num3++;
		}
		if (num3 == 0)
		{
		}
		int num4 = 0;
		num4++;
	}

	[Token(Token = "0x600016C")]
	[Address(RVA = "0x90F072", Offset = "0x90F072", VA = "0x90F072")]
	private void UpdateErrors()
	{
		int num = 0;
		if (num + 1 != 0)
		{
			string errorMessage = Helper.GetErrorMessage(ErrorCode.None);
			int num2 = 0;
		}
	}

	[Token(Token = "0x600016D")]
	[Address(RVA = "0x90F1EA", Offset = "0x90F1EA", VA = "0x90F1EA")]
	private unsafe void UpdateEvents()
	{
		bool flag = default;
		if (flag)
		{
		}
		int num = 0;
		num++;
		if (num == 0)
		{
		}
		if (num != 0)
		{
			int num2 = 0;
			num2++;
		}
		int num4 = default;
		if (num != 0)
		{
			int num3 = 0;
			num3++;
			if (num3 == 0)
			{
			}
			if (num3 != 0)
			{
				num4 = 0;
				num4++;
			}
		}
		int num5 = 0;
		bool flag2 = default;
		int num6 = default;
		if (flag2)
		{
			if (num4 == 0)
			{
			}
			if (num4 != 0)
			{
				num6 = 0;
				num6++;
			}
		}
		if (num6 == 0)
		{
		}
		if (num6 != 0)
		{
			int num7 = 0;
			num7++;
		}
		bool flag3 = default;
		if (flag3)
		{
			MediaPlayerEvent.EventType eventType = default;
			bool value__ = default;
			((MediaPlayerEvent.EventType*)(int)eventType)->value__ = (value__ ? 1 : 0);
		}
	}

	[Token(Token = "0x600016E")]
	[Address(RVA = "0x911F71", Offset = "0x911F71", VA = "0x911F71")]
	private bool FireEventIfPossible(MediaPlayerEvent.EventType eventType, bool hasFired)
	{
		bool flag = default;
		if (flag)
		{
		}
		return flag;
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x912017", Offset = "0x912017", VA = "0x912017")]
	private bool CanFireEvent(MediaPlayerEvent.EventType et, bool hasFired)
	{
		int num = 0;
		num += -4;
		if (num <= 7)
		{
			int num2 = 0;
			num2++;
			int num3 = 0;
			if (num3 + 1 != 0)
			{
				int num4 = 0;
				num4++;
			}
			int num5 = 0;
			num5++;
			int num6 = 0;
			num6++;
			int num7 = default;
			if (num6 != 0)
			{
				num7 = 0;
				num7++;
			}
			if (num6 == 0)
			{
			}
			int num8 = default;
			if (num7 != 0)
			{
				num8 = 0;
				num8++;
			}
			if (num8 == 0)
			{
			}
			int num9 = default;
			if (num7 != 0)
			{
				num9 = 0;
				num9++;
			}
			if (num9 == 0)
			{
			}
			int num10 = default;
			if (num9 != 0)
			{
				num10 = 0;
				num10++;
			}
			if (num10 == 0)
			{
			}
			int num11 = default;
			if (num9 != 0)
			{
				num11 = 0;
				num11++;
			}
			bool flag = default;
			if (flag)
			{
				if (num11 == 0)
				{
				}
				int num12 = default;
				if (num11 != 0)
				{
					num12 = 0;
					num12++;
				}
				if (num12 == 0)
				{
				}
				if (num11 != 0)
				{
					int num13 = 0;
					num13++;
				}
			}
		}
		int num14 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0x9126E1", Offset = "0x9126E1", VA = "0x9126E1")]
	private void OnApplicationFocus(bool focusStatus)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0x9127B0", Offset = "0x9127B0", VA = "0x9127B0")]
	private void OnApplicationPause(bool pauseStatus)
	{
		int num = 0;
		num++;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6000172")]
	[Address(RVA = "0x91290F", Offset = "0x91290F", VA = "0x91290F")]
	private static Camera GetDummyCamera()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000173")]
	[Address(RVA = "0x912C32", Offset = "0x912C32", VA = "0x912C32")]
	[DebuggerHidden]
	private IEnumerator ExtractFrameCoroutine(Texture2D target, ProcessExtractedFrame callback, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0x8FB1EE", Offset = "0x8FB1EE", VA = "0x8FB1EE")]
	public void ExtractFrameAsync(Texture2D target, ProcessExtractedFrame callback, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
	{
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x912D31", Offset = "0x912D31", VA = "0x912D31")]
	public void ExtractFrameEz(float timeSeconds)
	{
		//IL_000d: Expected Obj, but got I4
		//IL_000d: Expected Obj, but got I4
		int num = 0;
		num++;
		if (!((UnityEngine.Object)0 == (UnityEngine.Object)num))
		{
			if (num == 0)
			{
			}
			int num2 = 0;
			num2++;
		}
		int num3 = 0;
		num3++;
		if (num3 == 0)
		{
		}
		if (num3 != 0)
		{
			int num4 = 0;
			num4++;
		}
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x8FAFD6", Offset = "0x8FAFD6", VA = "0x8FAFD6")]
	public Texture2D ExtractFrame(Texture2D target, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if (!flag)
			{
			}
			if (flag)
			{
				int num2 = 0;
				num2++;
			}
		}
		Texture texture = default;
		if ((object)texture == null)
		{
		}
		if ((object)texture != null)
		{
			int num3 = 0;
			num3++;
		}
		Texture2D result = default;
		return result;
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x913030", Offset = "0x913030", VA = "0x913030")]
	private Texture ExtractFrame(float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
	{
		bool flag = default;
		int num5 = default;
		int num6 = default;
		int num8 = default;
		do
		{
			IL_0000:
			int num = 0;
			num++;
			if (0 == 0)
			{
			}
			int num2 = 0;
			num2++;
			int num3 = 0;
			if (flag)
			{
				int num4 = 0;
				if (num4 + 1 == 0)
				{
					goto IL_0000;
				}
				num5 = 0;
				num5++;
			}
			if (num5 != 0)
			{
				num6 = 0;
				num6++;
			}
			if (num6 == 0)
			{
			}
			if (num6 != 0)
			{
				int num7 = 0;
				num7++;
			}
			if (num6 != 0)
			{
				num8 = 0;
				num8++;
			}
			int num9 = 0;
		}
		while (num8 == 0);
		int num10 = 0;
		num10++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x8FD7B0", Offset = "0x8FD7B0", VA = "0x8FD7B0")]
	public void SetGuiPositionFromVideoIndex(int index)
	{
		int num = 0;
		int num2 = Mathf.FloorToInt(0f);
	}

	[Token(Token = "0x6000179")]
	[Address(RVA = "0x8FD845", Offset = "0x8FD845", VA = "0x8FD845")]
	public void SetDebugGuiEnabled(bool bEnabled)
	{
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x913538", Offset = "0x913538", VA = "0x913538")]
	private void OnGUI()
	{
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected F4, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_0153: Expected Obj, but got I4
		//IL_0182: Expected F4, but got I4
		int num9 = default;
		int num14 = default;
		string text = default;
		int num26 = default;
		int num32 = default;
		string text2 = default;
		string text3 = default;
		string text4 = default;
		bool flag = default;
		do
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			Quaternion identity = Quaternion.identity;
			int num4 = 0;
			GUIStyle gUIStyle = (string)num4;
			GUILayoutOption gUILayoutOption = GUILayout.MaxWidth(num4);
			if (gUIStyle == null)
			{
			}
			if (gUILayoutOption != null)
			{
				int num5 = 0;
			}
			if ((long)gUIStyle.m_Normal == 0)
			{
				int num6 = 0;
			}
			gUIStyle.m_Hover = (GUIStyleState)(object)gUILayoutOption;
			string fileName = Path.GetFileName((string)0);
			if (fileName == null)
			{
			}
			int num7 = 0;
			int num8 = 0;
			if (fileName == null)
			{
			}
			if (fileName != null)
			{
				num9 = 0;
				num9++;
			}
			if (num9 == 0)
			{
			}
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			if (fileName == null)
			{
			}
			if (fileName != null)
			{
				num14 = 0;
				num14++;
			}
			if (num14 == 0)
			{
			}
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			if (fileName == null)
			{
			}
			if (fileName != null)
			{
				int num19 = 0;
				num19++;
			}
			int num20 = 0;
			if (fileName == null)
			{
			}
			if (num20 != 0)
			{
				int num21 = 0;
			}
			int num22 = 0;
			int num23 = 0;
			if (text == null)
			{
			}
			int num24 = 0;
			int num25 = 0;
			if (text == null)
			{
			}
			if (text != null)
			{
				num26 = 0;
				num26++;
			}
			int num27 = 0;
			if (num26 == 0)
			{
			}
			if (num27 != 0)
			{
				int num28 = 0;
			}
			int num29 = 0;
			int num30 = 0;
			int num31 = 0;
			if (text == null)
			{
			}
			if (text != null)
			{
				num32 = 0;
				num32++;
			}
			int num33 = 0;
			if (text == null)
			{
			}
			if (num33 != 0)
			{
				int num34 = 0;
			}
			int num35 = 0;
			int num36 = 0;
			int num37 = 0;
			int num38 = 0;
			if (text2 == null)
			{
			}
			if (num32 != 0)
			{
				int num39 = 0;
				num39++;
			}
			int num40 = 0;
			if (0 == 0)
			{
			}
			if (0 + text3 == null)
			{
			}
			if (text4 == null)
			{
			}
			int num41 = 0;
			GUILayout.EndVertical();
			if (num32 != 0)
			{
				int num42 = 0;
				num42++;
			}
			int num43 = 0;
		}
		while (!flag);
		GUILayout.Space(0f);
		int num44 = 0;
		Matrix4x4 matrix = GUI.matrix;
		if (num32 != 0)
		{
			int num45 = 0;
			num45++;
		}
		int num46 = 0;
		if (num32 != 0)
		{
			int num47 = 0;
			num47++;
		}
		int num48 = 0;
		/*Error: End of method reached without returning.*/;
	}
}
