using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UMP;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20001DB")]
public class UniversalMediaPlayer : MonoBehaviour, IMediaListener, IPathPreparedListener, IPlayerPreparedListener, IPlayerTimeChangedListener, IPlayerPositionChangedListener, IPlayerSnapshotTakenListener, IPlayerOpeningListener, IPlayerBufferingListener, IPlayerImageReadyListener, IPlayerPlayingListener, IPlayerPausedListener, IPlayerStoppedListener, IPlayerEndReachedListener, IPlayerEncounteredErrorListener
{
	[Serializable]
	[Token(Token = "0x20001DC")]
	private class EventTextType : UnityEvent<string>
	{
		[Token(Token = "0x6005186")]
		[Address(RVA = "0x9904A3", Offset = "0x9904A3", VA = "0x9904A3")]
		public EventTextType()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001DD")]
	private class EventFloatType : UnityEvent<float>
	{
		[Token(Token = "0x6005187")]
		[Address(RVA = "0x9904F3", Offset = "0x9904F3", VA = "0x9904F3")]
		public EventFloatType()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001DE")]
	private class EventLongType : UnityEvent<long>
	{
		[Token(Token = "0x6005188")]
		[Address(RVA = "0x9905E3", Offset = "0x9905E3", VA = "0x9905E3")]
		public EventLongType()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001DF")]
	private class EventSizeType : UnityEvent<int, int>
	{
		[Token(Token = "0x6005189")]
		[Address(RVA = "0x990593", Offset = "0x990593", VA = "0x990593")]
		public EventSizeType()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001E0")]
	private class EventTextureType : UnityEvent<Texture2D>
	{
		[Token(Token = "0x600518A")]
		[Address(RVA = "0x990543", Offset = "0x990543", VA = "0x990543")]
		public EventTextureType()
		{
		}
	}

	[Token(Token = "0x40010BB")]
	private const float LJKLGBCNNCF = 0.05f;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40010BC")]
	[SerializeField]
	private GameObject[] _renderingObjects;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010BD")]
	[SerializeField]
	private string _path;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40010BE")]
	[SerializeField]
	private bool _autoPlay;

	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x40010BF")]
	[SerializeField]
	private bool _loop;

	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x40010C0")]
	[SerializeField]
	private bool _loopSmooth;

	[FieldOffset(Offset = "0x17")]
	[Token(Token = "0x40010C1")]
	[SerializeField]
	private bool _mute;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010C2")]
	[SerializeField]
	private bool _useAdvanced;

	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x40010C3")]
	[SerializeField]
	private bool _useFixedSize;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40010C4")]
	[SerializeField]
	private int _fixedVideoWidth;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010C5")]
	[SerializeField]
	private int _fixedVideoHeight;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40010C6")]
	[SerializeField]
	private int _chosenPlatform;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010C7")]
	[SerializeField]
	private int _volume;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40010C8")]
	[SerializeField]
	private float _playRate;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010C9")]
	[SerializeField]
	private float _position;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40010CA")]
	[SerializeField]
	private LogLevels _logDetail;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010CB")]
	[SerializeField]
	private string _lastEventMsg;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40010CC")]
	[SerializeField]
	private AudioOutput[] _desktopAudioOutputs;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40010CD")]
	[SerializeField]
	private PlayerOptions.States _desktopHardwareDecoding;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40010CE")]
	[SerializeField]
	private bool _desktopFlipVertically;

	[FieldOffset(Offset = "0x45")]
	[Token(Token = "0x40010CF")]
	[SerializeField]
	private bool _desktopVideoBufferSize;

	[FieldOffset(Offset = "0x46")]
	[Token(Token = "0x40010D0")]
	[SerializeField]
	private bool _desktopOutputToFile;

	[FieldOffset(Offset = "0x47")]
	[Token(Token = "0x40010D1")]
	[SerializeField]
	private bool _desktopDisplayOutput;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40010D2")]
	[SerializeField]
	private string _desktopOutputFilePath;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40010D3")]
	[SerializeField]
	private bool _desktopRtspOverTcp;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40010D4")]
	[SerializeField]
	private int _desktopFileCaching;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40010D5")]
	[SerializeField]
	private int _desktopLiveCaching;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40010D6")]
	[SerializeField]
	private int _desktopDiskCaching;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40010D7")]
	[SerializeField]
	private int _desktopNetworkCaching;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40010D8")]
	[SerializeField]
	private PlayerOptionsAndroid.PlayerTypes _androidPlayerType;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40010D9")]
	[SerializeField]
	private PlayerOptionsAndroid.DecodingStates _androidHardwareAcceleration;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40010DA")]
	[SerializeField]
	private PlayerOptions.States _androidOpenGLDecoding;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40010DB")]
	[SerializeField]
	private PlayerOptionsAndroid.ChromaTypes _androidVideoChroma;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40010DC")]
	[SerializeField]
	private bool _androidPlayInBackground;

	[FieldOffset(Offset = "0x71")]
	[Token(Token = "0x40010DD")]
	[SerializeField]
	private bool _androidRtspOverTcp;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40010DE")]
	[SerializeField]
	private int _androidNetworkCaching;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40010DF")]
	[SerializeField]
	private PlayerOptionsIPhone.PlayerTypes _iphonePlayerType;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40010E0")]
	[SerializeField]
	private bool _iphoneFlipVertically;

	[FieldOffset(Offset = "0x7D")]
	[Token(Token = "0x40010E1")]
	[SerializeField]
	private bool _iphoneVideoToolbox;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40010E2")]
	[SerializeField]
	private int _iphoneVideoToolboxMaxFrameWidth;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40010E3")]
	[SerializeField]
	private bool _iphoneVideoToolboxAsync;

	[FieldOffset(Offset = "0x85")]
	[Token(Token = "0x40010E4")]
	[SerializeField]
	private bool _iphoneVideoToolboxWaitAsync;

	[FieldOffset(Offset = "0x86")]
	[Token(Token = "0x40010E5")]
	[SerializeField]
	private bool _iphonePlayInBackground;

	[FieldOffset(Offset = "0x87")]
	[Token(Token = "0x40010E6")]
	[SerializeField]
	private bool _iphoneRtspOverTcp;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40010E7")]
	[SerializeField]
	private bool _iphonePacketBuffering;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40010E8")]
	[SerializeField]
	private int _iphoneMaxBufferSize;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40010E9")]
	[SerializeField]
	private int _iphoneMinFrames;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40010EA")]
	[SerializeField]
	private bool _iphoneInfbuf;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40010EB")]
	[SerializeField]
	private int _iphoneFramedrop;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40010EC")]
	[SerializeField]
	private int _iphoneMaxFps;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40010ED")]
	[SerializeField]
	private EventTextType _pathPreparedEvent;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40010EE")]
	[SerializeField]
	private UnityEvent _openingEvent;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40010EF")]
	[SerializeField]
	private EventFloatType _bufferingEvent;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40010F0")]
	[SerializeField]
	private EventTextureType _imageReadyEvent;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40010F1")]
	[SerializeField]
	private EventSizeType _preparedEvent;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40010F2")]
	[SerializeField]
	private UnityEvent _playingEvent;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40010F3")]
	[SerializeField]
	private UnityEvent _pausedEvent;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40010F4")]
	[SerializeField]
	private UnityEvent _stoppedEvent;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40010F5")]
	[SerializeField]
	private UnityEvent _endReachedEvent;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40010F6")]
	[SerializeField]
	private UnityEvent _encounteredErrorEvent;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40010F7")]
	[SerializeField]
	private EventLongType _timeChangedEvent;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40010F8")]
	[SerializeField]
	private EventFloatType _positionChangedEvent;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40010F9")]
	[SerializeField]
	private EventTextType _snapshotTakenEvent;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40010FA")]
	private MediaPlayer HGAMAOBOPJL;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40010FB")]
	private MediaPlayer FCKNOBFGAJG;

	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x40010FC")]
	private VideoHostingParser NLHJOMBDGEH;

	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40010FD")]
	private string IFLPAALMGGF;

	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x40010FE")]
	private bool MMDEHKAODLJ;

	[Token(Token = "0x40010FF")]
	private static bool ACKONAKHJMG;

	[Token(Token = "0x4001100")]
	private static Dictionary<string, string> GFGOFIPJPNM;

	[Token(Token = "0x4001101")]
	private static IEnumerator BFJKBOGIGAN;

	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4001102")]
	private IEnumerator OMLOECFNEBN;

	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x4001103")]
	public float seekStartTime;

	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4001104")]
	public bool isLooped;

	[FieldOffset(Offset = "0xF1")]
	[Token(Token = "0x4001105")]
	private bool PJCKJLCFHNI;

	[Token(Token = "0x17000485")]
	public GameObject[] FFEEMMIEMLO
	{
		[Token(Token = "0x6005106")]
		[Address(RVA = "0x98EEA7", Offset = "0x98EEA7", VA = "0x98EEA7")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
		[Token(Token = "0x60050FC")]
		[Address(RVA = "0x98E6F7", Offset = "0x98E6F7", VA = "0x98E6F7")]
		set
		{
		}
	}

	[Token(Token = "0x17000486")]
	public AudioOutput[] OFFKCGLAADB
	{
		[Token(Token = "0x60050DE")]
		[Address(RVA = "0x98D8FE", Offset = "0x98D8FE", VA = "0x98D8FE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000487")]
	public object LJKEOBDODDC
	{
		[Token(Token = "0x6005175")]
		[Address(RVA = "0x992CA7", Offset = "0x992CA7", VA = "0x992CA7")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000488")]
	public string FLHGCGIKFDP
	{
		[Token(Token = "0x600516D")]
		[Address(RVA = "0x992AC1", Offset = "0x992AC1", VA = "0x992AC1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6005126")]
		[Address(RVA = "0x98FD91", Offset = "0x98FD91", VA = "0x98FD91")]
		set
		{
		}
	}

	[Token(Token = "0x17000489")]
	public bool ECBIGMFODIC
	{
		[Token(Token = "0x6005169")]
		[Address(RVA = "0x992798", Offset = "0x992798", VA = "0x992798")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60050E2")]
		[Address(RVA = "0x98DBE4", Offset = "0x98DBE4", VA = "0x98DBE4")]
		set
		{
		}
	}

	[Token(Token = "0x1700048A")]
	public bool BKAEDBDOCME
	{
		[Token(Token = "0x600515E")]
		[Address(RVA = "0x992321", Offset = "0x992321", VA = "0x992321")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60050DC")]
		[Address(RVA = "0x98D893", Offset = "0x98D893", VA = "0x98D893")]
		set
		{
		}
	}

	[Token(Token = "0x1700048B")]
	public bool GOFJGEJICMG
	{
		[Token(Token = "0x600517A")]
		[Address(RVA = "0x992E38", Offset = "0x992E38", VA = "0x992E38")]
		get
		{
			bool result = default;
			return result;
		}
		[Token(Token = "0x60050C4")]
		[Address(RVA = "0x98BDBF", Offset = "0x98BDBF", VA = "0x98BDBF")]
		set
		{
		}
	}

	[Token(Token = "0x1700048C")]
	public float HIBILCMOAJC
	{
		[Token(Token = "0x6005119")]
		[Address(RVA = "0x98F7A1", Offset = "0x98F7A1", VA = "0x98F7A1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6005134")]
		[Address(RVA = "0x9900E0", Offset = "0x9900E0", VA = "0x9900E0")]
		set
		{
		}
	}

	[Token(Token = "0x1700048D")]
	public float LKCMDCJAKMP
	{
		[Token(Token = "0x60050E8")]
		[Address(RVA = "0x98DD99", Offset = "0x98DD99", VA = "0x98DD99")]
		get
		{
			float result = default;
			return result;
		}
		[Token(Token = "0x6005174")]
		[Address(RVA = "0x992C54", Offset = "0x992C54", VA = "0x992C54")]
		set
		{
		}
	}

	[Token(Token = "0x1700048E")]
	public long ADBCKPAKFJG
	{
		[Token(Token = "0x6005163")]
		[Address(RVA = "0x992417", Offset = "0x992417", VA = "0x992417")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
		[Token(Token = "0x600512C")]
		[Address(RVA = "0x98FE5C", Offset = "0x98FE5C", VA = "0x98FE5C")]
		set
		{
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x1700048F")]
	public float KGHNIHBLAEB
	{
		[Token(Token = "0x60050D8")]
		[Address(RVA = "0x98D4B5", Offset = "0x98D4B5", VA = "0x98D4B5")]
		get
		{
			float result = default;
			return result;
		}
		[Token(Token = "0x6005149")]
		[Address(RVA = "0x9917FE", Offset = "0x9917FE", VA = "0x9917FE")]
		set
		{
		}
	}

	[Token(Token = "0x17000490")]
	public bool AGCDDNBBOIC
	{
		[Token(Token = "0x60050FE")]
		[Address(RVA = "0x98E78D", Offset = "0x98E78D", VA = "0x98E78D")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000491")]
	public bool DPIDLEBCOJD
	{
		[Token(Token = "0x6005121")]
		[Address(RVA = "0x98D798", Offset = "0x98D798", VA = "0x98D798")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000492")]
	public bool JLLIEEHHGAP
	{
		[Token(Token = "0x6005162")]
		[Address(RVA = "0x9923DF", Offset = "0x9923DF", VA = "0x9923DF")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000493")]
	public bool DOFNKLFDJJD
	{
		[Token(Token = "0x6005159")]
		[Address(RVA = "0x991F91", Offset = "0x991F91", VA = "0x991F91")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000494")]
	public float JFKAJEPHEFN
	{
		[Token(Token = "0x600511D")]
		[Address(RVA = "0x98F8A1", Offset = "0x98F8A1", VA = "0x98F8A1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000495")]
	public long IHIANMHLGJH
	{
		[Token(Token = "0x6005140")]
		[Address(RVA = "0x991563", Offset = "0x991563", VA = "0x991563")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000496")]
	public byte[] JLMHLEDGPLD
	{
		[Token(Token = "0x600517B")]
		[Address(RVA = "0x992E7C", Offset = "0x992E7C", VA = "0x992E7C")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000497")]
	public long GCPBBCOJFOD
	{
		[Token(Token = "0x6005113")]
		[Address(RVA = "0x98F6A3", Offset = "0x98F6A3", VA = "0x98F6A3")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000498")]
	public int MKGEKONDDAK
	{
		[Token(Token = "0x6005172")]
		[Address(RVA = "0x992C1F", Offset = "0x992C1F", VA = "0x992C1F")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000499")]
	public int EJGDDFMCLJB
	{
		[Token(Token = "0x600515F")]
		[Address(RVA = "0x99232A", Offset = "0x99232A", VA = "0x99232A")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x1700049A")]
	public Vector2 LEJJICEIJGH
	{
		[Token(Token = "0x60050FF")]
		[Address(RVA = "0x98E7C5", Offset = "0x98E7C5", VA = "0x98E7C5")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x1700049B")]
	public MediaTrackInfo AJIIMNPLAAF
	{
		[Token(Token = "0x6005184")]
		[Address(RVA = "0x993073", Offset = "0x993073", VA = "0x993073")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
		[Token(Token = "0x60050E3")]
		[Address(RVA = "0x98DBF0", Offset = "0x98DBF0", VA = "0x98DBF0")]
		set
		{
		}
	}

	[Token(Token = "0x1700049C")]
	public MediaTrackInfo[] NLCFLMONJGO
	{
		[Token(Token = "0x6005144")]
		[Address(RVA = "0x99164E", Offset = "0x99164E", VA = "0x99164E")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x1700049D")]
	public MediaTrackInfo AJPDHLGLFPN
	{
		[Token(Token = "0x6005180")]
		[Address(RVA = "0x992F6E", Offset = "0x992F6E", VA = "0x992F6E")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
		[Token(Token = "0x6005143")]
		[Address(RVA = "0x991619", Offset = "0x991619", VA = "0x991619")]
		set
		{
		}
	}

	[Token(Token = "0x1700049E")]
	public MediaTrackInfo[] KBECNABCIBK
	{
		[Token(Token = "0x6005128")]
		[Address(RVA = "0x98FDDE", Offset = "0x98FDDE", VA = "0x98FDDE")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x1700049F")]
	public PlayerManagerEvents ECLIFIGOMCH
	{
		[Token(Token = "0x600516C")]
		[Address(RVA = "0x992A8C", Offset = "0x992A8C", VA = "0x992A8C")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x60050C0")]
	[Address(RVA = "0x98BC4A", Offset = "0x98BC4A", VA = "0x98BC4A")]
	public void RemovePathPreparedEvent(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050C1")]
	[Address(RVA = "0x98BCBA", Offset = "0x98BCBA", VA = "0x98BCBA")]
	public void RemoveTimeChangedEvent(UnityAction<long> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050C2")]
	[Address(RVA = "0x98BD2A", Offset = "0x98BD2A", VA = "0x98BD2A", Slot = "14")]
	public void HCFPELEDDPM(long EJLBENMGNOG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60050C3")]
	[Address(RVA = "0x98BD8A", Offset = "0x98BD8A", VA = "0x98BD8A")]
	public void EJPALJOBFKK(MediaTrackInfo PIABGLFGICC)
	{
	}

	[Token(Token = "0x60050C5")]
	[Address(RVA = "0x98BE18", Offset = "0x98BE18", VA = "0x98BE18")]
	public void RemoveEncounteredErrorEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050C6")]
	[Address(RVA = "0x98BE59", Offset = "0x98BE59", VA = "0x98BE59")]
	public void AddImageReadyEvent(UnityAction<Texture2D> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050C7")]
	[Address(RVA = "0x98BEC9", Offset = "0x98BEC9", VA = "0x98BEC9")]
	public void GOGHDJLKJGO(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050C8")]
	[Address(RVA = "0x98BF0A", Offset = "0x98BF0A", VA = "0x98BF0A")]
	private IEnumerator BJGPEOHGBKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60050C9")]
	[Address(RVA = "0x98BF8C", Offset = "0x98BF8C", VA = "0x98BF8C")]
	public void AddPausedEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050CA")]
	[Address(RVA = "0x98BFCD", Offset = "0x98BFCD", VA = "0x98BFCD")]
	public void AddSnapshotTakenEvent(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050CB")]
	[Address(RVA = "0x98C03D", Offset = "0x98C03D", VA = "0x98C03D", Slot = "10")]
	public void OnPlayerStopped()
	{
	}

	[Token(Token = "0x60050CC")]
	[Address(RVA = "0x98C03E", Offset = "0x98C03E", VA = "0x98C03E", Slot = "4")]
	public void OnPlayerOpening()
	{
	}

	[Token(Token = "0x60050CD")]
	[Address(RVA = "0x98C06F", Offset = "0x98C06F", VA = "0x98C06F", Slot = "7")]
	public void OnPlayerPrepared(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
	}

	[Token(Token = "0x60050CE")]
	[Address(RVA = "0x98C17F", Offset = "0x98C17F", VA = "0x98C17F", Slot = "5")]
	public void OnPlayerBuffering(float MEJDKGOMNPG)
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (num == 0)
		{
		}
	}

	[Token(Token = "0x60050CF")]
	[Address(RVA = "0x98C212", Offset = "0x98C212", VA = "0x98C212")]
	public void KFGMBBFIHCM(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050D0")]
	[Address(RVA = "0x98C253", Offset = "0x98C253", VA = "0x98C253")]
	public void RemovePlayingEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050D1")]
	[Address(RVA = "0x98C294", Offset = "0x98C294", VA = "0x98C294")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60050D2")]
	[Address(RVA = "0x98D24D", Offset = "0x98D24D", VA = "0x98D24D", Slot = "9")]
	public void OnPlayerPaused()
	{
	}

	[Token(Token = "0x60050D3")]
	[Address(RVA = "0x98D27E", Offset = "0x98D27E", VA = "0x98D27E")]
	[DebuggerHidden]
	private IEnumerator JJCPCNHCCCD(string JMOLNPLKKEP, bool FOGLKBEOFGD, IPathPreparedListener HGHOIOKEDOJ)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x60050D4")]
	[Address(RVA = "0x98D35C", Offset = "0x98D35C", VA = "0x98D35C")]
	public int KDNKDPFDINM()
	{
		int num = 0;
		return num + 1;
	}

	[Token(Token = "0x60050D5")]
	[Address(RVA = "0x98D392", Offset = "0x98D392", VA = "0x98D392")]
	public void CKPOFJDDADD(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x60050D6")]
	[Address(RVA = "0x98D402", Offset = "0x98D402", VA = "0x98D402")]
	public void NOCPCDPKJLD(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x60050D7")]
	[Address(RVA = "0x98D455", Offset = "0x98D455", VA = "0x98D455", Slot = "15")]
	public void OnPlayerTimeChanged(long EJLBENMGNOG)
	{
	}

	[Token(Token = "0x60050D9")]
	[Address(RVA = "0x98D4F6", Offset = "0x98D4F6", VA = "0x98D4F6", Slot = "13")]
	public void OnPathPrepared(string JMOLNPLKKEP, bool FOGLKBEOFGD)
	{
		bool flag = default;
		while (flag)
		{
		}
		bool flag2 = default;
		if (!flag || flag2)
		{
		}
		if (false)
		{
		}
		bool flag3 = default;
		bool flag4 = default;
		Uri uri = default;
		if (flag3 && !flag4)
		{
			int num = 0;
			if ((object)uri != null)
			{
			}
		}
		if ((object)uri == null)
		{
		}
	}

	[Token(Token = "0x60050DA")]
	[Address(RVA = "0x98D7F6", Offset = "0x98D7F6", VA = "0x98D7F6", Slot = "16")]
	public void DABPCEHNFJI()
	{
	}

	[Token(Token = "0x60050DD")]
	[Address(RVA = "0x98D89F", Offset = "0x98D89F", VA = "0x98D89F", Slot = "6")]
	public void OnPlayerImageReady(Texture2D JPMNLNNDPFE)
	{
	}

	[Token(Token = "0x60050DF")]
	[Address(RVA = "0x98D906", Offset = "0x98D906", VA = "0x98D906")]
	private void GGFAGEKACJO()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents != null)
		{
			PlayerManagerEvents playerManagerEvents2 = default;
			if (playerManagerEvents2 == null)
			{
			}
			if (playerManagerEvents2 == null)
			{
			}
			PlayerManagerEvents playerManagerEvents3 = default;
			if (playerManagerEvents3 == null)
			{
			}
			if (playerManagerEvents3 == null)
			{
			}
			PlayerManagerEvents playerManagerEvents4 = default;
			if (playerManagerEvents4 != null)
			{
			}
		}
	}

	[Token(Token = "0x60050E0")]
	[Address(RVA = "0x98DB2C", Offset = "0x98DB2C", VA = "0x98DB2C")]
	public void KBJILEPIEAA()
	{
	}

	[Token(Token = "0x60050E1")]
	[Address(RVA = "0x98DB85", Offset = "0x98DB85", VA = "0x98DB85", Slot = "17")]
	public void JIPNMJDNKCO(Texture2D JPMNLNNDPFE)
	{
	}

	[Token(Token = "0x60050E4")]
	[Address(RVA = "0x98DC25", Offset = "0x98DC25", VA = "0x98DC25")]
	public void AddTimeChangedEvent(UnityAction<long> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x60050E5")]
	[Address(RVA = "0x98DC95", Offset = "0x98DC95", VA = "0x98DC95")]
	public MediaTrackInfo[] CIBJBABHOLJ()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60050E6")]
	[Address(RVA = "0x98DCCA", Offset = "0x98DCCA", VA = "0x98DCCA")]
	public void JIBBJJKBLDE()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x60050E7")]
	[Address(RVA = "0x98DD29", Offset = "0x98DD29", VA = "0x98DD29")]
	public void FBDBPIDHIFO(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x60050E9")]
	[Address(RVA = "0x98DDDA", Offset = "0x98DDDA", VA = "0x98DDDA")]
	public void GNKJHJHFFIO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60050EA")]
	[Address(RVA = "0x98DE33", Offset = "0x98DE33", VA = "0x98DE33")]
	public void OJOJGBNFMGB(MediaTrackInfo PIABGLFGICC)
	{
	}

	[Token(Token = "0x60050EB")]
	[Address(RVA = "0x98DE68", Offset = "0x98DE68", VA = "0x98DE68", Slot = "18")]
	public void AJEGDLHAPEK(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x60050EC")]
	[Address(RVA = "0x98DEF9", Offset = "0x98DEF9", VA = "0x98DEF9")]
	private void ELDHKEICPPH()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents != null)
		{
			PlayerManagerEvents playerManagerEvents2 = default;
			if (playerManagerEvents2 == null)
			{
			}
			if (playerManagerEvents2 == null)
			{
			}
			PlayerManagerEvents playerManagerEvents3 = default;
			if (playerManagerEvents3 == null)
			{
			}
			if (playerManagerEvents3 == null)
			{
			}
			PlayerManagerEvents playerManagerEvents4 = default;
			if (playerManagerEvents4 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60050ED")]
	[Address(RVA = "0x98E11F", Offset = "0x98E11F", VA = "0x98E11F")]
	public byte[] CJBOAOCBCPM()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60050EE")]
	[Address(RVA = "0x98E154", Offset = "0x98E154", VA = "0x98E154")]
	public void MDOBKHDGMDJ(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050EF")]
	[Address(RVA = "0x98E195", Offset = "0x98E195", VA = "0x98E195")]
	public void JOPLJAHCIKP(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050F0")]
	[Address(RVA = "0x98E1D6", Offset = "0x98E1D6", VA = "0x98E1D6")]
	private void BOEMOLEOLJM(PlayerManagerLogs.PlayerLog EDHIMMMJNCM)
	{
		int num = 0;
	}

	[Token(Token = "0x60050F1")]
	[Address(RVA = "0x98E362", Offset = "0x98E362", VA = "0x98E362")]
	public void DODDCPKJPPH(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050F2")]
	[Address(RVA = "0x98E3D2", Offset = "0x98E3D2", VA = "0x98E3D2")]
	private IEnumerator BMPLFGNMOFP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60050F3")]
	[Address(RVA = "0x98D7D0", Offset = "0x98D7D0", VA = "0x98D7D0")]
	public void Stop()
	{
	}

	[Token(Token = "0x60050F4")]
	[Address(RVA = "0x98E4A7", Offset = "0x98E4A7", VA = "0x98E4A7", Slot = "19")]
	public void HENMODLJKKB()
	{
	}

	[Token(Token = "0x60050F5")]
	[Address(RVA = "0x98E50C", Offset = "0x98E50C", VA = "0x98E50C")]
	public void AddEndReachedEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050F6")]
	[Address(RVA = "0x98E54D", Offset = "0x98E54D", VA = "0x98E54D", Slot = "20")]
	public void COEFEHDDELH(float MEJDKGOMNPG)
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (num == 0)
		{
		}
	}

	[Token(Token = "0x60050F7")]
	[Address(RVA = "0x98E5E0", Offset = "0x98E5E0", VA = "0x98E5E0")]
	public void DMFPELMFEFP(UnityAction<long> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050F8")]
	[Address(RVA = "0x98E650", Offset = "0x98E650", VA = "0x98E650")]
	public void ONDEDHCNOJG(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x60050F9")]
	[Address(RVA = "0x98CFCB", Offset = "0x98CFCB", VA = "0x98CFCB")]
	[DebuggerHidden]
	private IEnumerator PNHICJOKOFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60050FA")]
	[Address(RVA = "0x98E691", Offset = "0x98E691", VA = "0x98E691", Slot = "21")]
	public void OEMAIPDMGPK()
	{
	}

	[SpecialName]
	[Token(Token = "0x60050FB")]
	[Address(RVA = "0x98E6C2", Offset = "0x98E6C2", VA = "0x98E6C2")]
	public MediaTrackInfo AENOGMJNLMK()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60050FD")]
	[Address(RVA = "0x98E72E", Offset = "0x98E72E", VA = "0x98E72E", Slot = "22")]
	public void EEJFJKJKBGE(Texture2D JPMNLNNDPFE)
	{
	}

	[Token(Token = "0x6005100")]
	[Address(RVA = "0x98E814", Offset = "0x98E814", VA = "0x98E814")]
	public void AddPathPreparedEvent(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005101")]
	[Address(RVA = "0x98E884", Offset = "0x98E884", VA = "0x98E884", Slot = "23")]
	public void KDBKGKAPPCL(string JMOLNPLKKEP, bool FOGLKBEOFGD)
	{
		bool flag = default;
		while (flag)
		{
		}
		bool flag2 = default;
		if (!flag || flag2)
		{
		}
		if (false)
		{
		}
		bool flag3 = default;
		bool flag4 = default;
		Uri uri = default;
		if (flag3 && !flag4)
		{
			int num = 0;
			if ((object)uri != null)
			{
			}
		}
		if ((object)uri == null)
		{
		}
	}

	[Token(Token = "0x6005102")]
	[Address(RVA = "0x98EB26", Offset = "0x98EB26", VA = "0x98EB26", Slot = "24")]
	public void JGBCICGIPLF()
	{
	}

	[Token(Token = "0x6005103")]
	[Address(RVA = "0x98EB65", Offset = "0x98EB65", VA = "0x98EB65", Slot = "25")]
	public void JHMMHONPPIO(string JMOLNPLKKEP, bool FOGLKBEOFGD)
	{
		bool flag = default;
		while (flag)
		{
		}
		bool flag2 = default;
		if (!flag || flag2)
		{
		}
		if (false)
		{
		}
		bool flag3 = default;
		bool flag4 = default;
		Uri uri = default;
		if (flag3 && !flag4)
		{
			int num = 0;
			if ((object)uri != null)
			{
			}
		}
		if ((object)uri == null)
		{
		}
	}

	[Token(Token = "0x6005104")]
	[Address(RVA = "0x98EE07", Offset = "0x98EE07", VA = "0x98EE07", Slot = "26")]
	public void OnPlayerSnapshotTaken(string JMOLNPLKKEP)
	{
	}

	[Token(Token = "0x6005105")]
	[Address(RVA = "0x98EE66", Offset = "0x98EE66", VA = "0x98EE66")]
	public void AddEncounteredErrorEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005107")]
	[Address(RVA = "0x98EEDC", Offset = "0x98EEDC", VA = "0x98EEDC")]
	public int BFJJBBCMOCE()
	{
		int num = 0;
		return num + 1;
	}

	[SpecialName]
	[Token(Token = "0x6005108")]
	[Address(RVA = "0x98EF12", Offset = "0x98EF12", VA = "0x98EF12")]
	public bool HNGNJBOHDFF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6005109")]
	[Address(RVA = "0x98EF1B", Offset = "0x98EF1B", VA = "0x98EF1B", Slot = "8")]
	public void OnPlayerPlaying()
	{
	}

	[Token(Token = "0x600510A")]
	[Address(RVA = "0x98EF4C", Offset = "0x98EF4C", VA = "0x98EF4C")]
	public void OPKPBJPEIIC(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600510B")]
	[Address(RVA = "0x98EF8D", Offset = "0x98EF8D", VA = "0x98EF8D")]
	public void RemoveBufferingEvent(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600510C")]
	[Address(RVA = "0x98E4E6", Offset = "0x98E4E6", VA = "0x98E4E6")]
	public void NOGFEFPICFA()
	{
	}

	[Token(Token = "0x600510D")]
	[Address(RVA = "0x98F076", Offset = "0x98F076", VA = "0x98F076")]
	public void Release()
	{
		int num = 0;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num != 0)
		{
		}
	}

	[Token(Token = "0x600510E")]
	[Address(RVA = "0x98F4C1", Offset = "0x98F4C1", VA = "0x98F4C1", Slot = "27")]
	public void CEBOCKKOJCE()
	{
	}

	[Token(Token = "0x600510F")]
	[Address(RVA = "0x98F4F2", Offset = "0x98F4F2", VA = "0x98F4F2")]
	public string GetFormattedLength(bool DCHPMHACDDD)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6005110")]
	[Address(RVA = "0x98F579", Offset = "0x98F579", VA = "0x98F579")]
	public void CLNLJBAOOCD(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005111")]
	[Address(RVA = "0x98F5BA", Offset = "0x98F5BA", VA = "0x98F5BA")]
	public void DKOOIAAEAHO(bool AIHECHNCLOB)
	{
	}

	[Token(Token = "0x6005112")]
	[Address(RVA = "0x98F633", Offset = "0x98F633", VA = "0x98F633")]
	public void JAOENMLBAOB(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005114")]
	[Address(RVA = "0x98E42E", Offset = "0x98E42E", VA = "0x98E42E")]
	public void Stop(bool AIHECHNCLOB)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005115")]
	[Address(RVA = "0x98F6DA", Offset = "0x98F6DA", VA = "0x98F6DA")]
	public bool LBDAACIINJP()
	{
		bool result = default;
		return result;
	}

	[Token(Token = "0x6005116")]
	[Address(RVA = "0x98F71E", Offset = "0x98F71E", VA = "0x98F71E")]
	public void AddStoppedEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005117")]
	[Address(RVA = "0x98F75F", Offset = "0x98F75F", VA = "0x98F75F", Slot = "28")]
	public void CGLFBKHFFFF()
	{
	}

	[Token(Token = "0x6005118")]
	[Address(RVA = "0x98F760", Offset = "0x98F760", VA = "0x98F760")]
	public void AddPlayingEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600511A")]
	[Address(RVA = "0x98F2C9", Offset = "0x98F2C9", VA = "0x98F2C9")]
	private void EDKFEGNINND()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 == null)
		{
		}
		if (playerManagerEvents2 == null)
		{
		}
		PlayerManagerEvents playerManagerEvents3 = default;
		if (playerManagerEvents3 != null)
		{
		}
	}

	[Token(Token = "0x600511B")]
	[Address(RVA = "0x98F7F0", Offset = "0x98F7F0", VA = "0x98F7F0")]
	public void MCKFMPBOLDC(UnityAction<Texture2D> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600511C")]
	[Address(RVA = "0x98F860", Offset = "0x98F860", VA = "0x98F860")]
	public void RemoveStoppedEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600511E")]
	[Address(RVA = "0x98F8D6", Offset = "0x98F8D6", VA = "0x98F8D6")]
	public void JNCGMDEFLGK()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x600511F")]
	[Address(RVA = "0x98F935", Offset = "0x98F935", VA = "0x98F935")]
	public void Pause()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6005120")]
	[Address(RVA = "0x98F994", Offset = "0x98F994", VA = "0x98F994")]
	public void JFPOGKEDLFG(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005122")]
	[Address(RVA = "0x98F9D5", Offset = "0x98F9D5", VA = "0x98F9D5")]
	private void ANNGKKBHMDD()
	{
	}

	[Token(Token = "0x6005123")]
	[Address(RVA = "0x98FC52", Offset = "0x98FC52", VA = "0x98FC52")]
	private void JEOHHBCPGKD()
	{
	}

	[Token(Token = "0x6005124")]
	[Address(RVA = "0x98FCD2", Offset = "0x98FCD2", VA = "0x98FCD2", Slot = "29")]
	public void BBHPGLLIFCA(Texture2D JPMNLNNDPFE)
	{
	}

	[Token(Token = "0x6005125")]
	[Address(RVA = "0x98FD31", Offset = "0x98FD31", VA = "0x98FD31", Slot = "30")]
	public void LAOEBEEMGHB(long EJLBENMGNOG)
	{
	}

	[Token(Token = "0x6005127")]
	[Address(RVA = "0x98FD9D", Offset = "0x98FD9D", VA = "0x98FD9D")]
	public void CANDKLEKOKH(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005129")]
	[Address(RVA = "0x98FE13", Offset = "0x98FE13", VA = "0x98FE13", Slot = "31")]
	public void IMPJMFDACFF()
	{
	}

	[Token(Token = "0x600512A")]
	[Address(RVA = "0x98FE52", Offset = "0x98FE52", VA = "0x98FE52", Slot = "32")]
	public void OBKPIDNCCNH()
	{
	}

	[SpecialName]
	[Token(Token = "0x600512B")]
	[Address(RVA = "0x98FE53", Offset = "0x98FE53", VA = "0x98FE53")]
	public bool NDCCFHPHOBJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600512D")]
	[Address(RVA = "0x98FC79", Offset = "0x98FC79", VA = "0x98FC79")]
	public void Play()
	{
	}

	[Token(Token = "0x600512E")]
	[Address(RVA = "0x98FEA7", Offset = "0x98FEA7", VA = "0x98FEA7")]
	public void RemoveEndReachedEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x600512F")]
	[Address(RVA = "0x98FEE8", Offset = "0x98FEE8", VA = "0x98FEE8")]
	public bool LHPNFPLJEDB()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6005130")]
	[Address(RVA = "0x98FF20", Offset = "0x98FF20", VA = "0x98FF20")]
	public void IJLEHAPLLBH(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005131")]
	[Address(RVA = "0x98FF90", Offset = "0x98FF90", VA = "0x98FF90")]
	public void JDCKBAEBGHC(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005132")]
	[Address(RVA = "0x990000", Offset = "0x990000", VA = "0x990000")]
	public void IBADBOGDEAN(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005133")]
	[Address(RVA = "0x990070", Offset = "0x990070", VA = "0x990070")]
	public void AddPreparedEvent(UnityAction<int, int> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005135")]
	[Address(RVA = "0x99013C", Offset = "0x99013C", VA = "0x99013C", Slot = "33")]
	public void MANPPJJCJFE()
	{
	}

	[Token(Token = "0x6005136")]
	[Address(RVA = "0x99016D", Offset = "0x99016D", VA = "0x99016D")]
	public void RemovePreparedEvent(UnityAction<int, int> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005137")]
	[Address(RVA = "0x9901DD", Offset = "0x9901DD", VA = "0x9901DD")]
	public UniversalMediaPlayer()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
	}

	[Token(Token = "0x6005138")]
	[Address(RVA = "0x990633", Offset = "0x990633", VA = "0x990633")]
	public void RemoveImageReadyEvent(UnityAction<Texture2D> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005139")]
	[Address(RVA = "0x9906A3", Offset = "0x9906A3", VA = "0x9906A3")]
	public string ANHANKDJNIJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600513A")]
	[Address(RVA = "0x98F9FF", Offset = "0x98F9FF", VA = "0x98F9FF")]
	public void ABIDHKIBCMA()
	{
		int num = 0;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num != 0)
		{
		}
	}

	[Token(Token = "0x600513B")]
	[Address(RVA = "0x9906AB", Offset = "0x9906AB", VA = "0x9906AB")]
	public void DMNGOOJAEAN(UnityAction<Texture2D> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x600513C")]
	[Address(RVA = "0x99071B", Offset = "0x99071B", VA = "0x99071B")]
	public void OKMNIICBPDO(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x600513D")]
	[Address(RVA = "0x99077B", Offset = "0x99077B", VA = "0x99077B")]
	public void RemovePositionChangedEvent(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600513E")]
	[Address(RVA = "0x9907EB", Offset = "0x9907EB", VA = "0x9907EB")]
	public void PHJBAEOKJLE(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600513F")]
	[Address(RVA = "0x99082C", Offset = "0x99082C", VA = "0x99082C")]
	private void IDOJIKNANPP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6005141")]
	[Address(RVA = "0x9915A0", Offset = "0x9915A0", VA = "0x9915A0")]
	public void PBNGKFMDHGA(UnityAction<int, int> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005142")]
	[Address(RVA = "0x991610", Offset = "0x991610", VA = "0x991610")]
	public bool NEIGAKHNGIM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6005145")]
	[Address(RVA = "0x991683", Offset = "0x991683", VA = "0x991683")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6005146")]
	[Address(RVA = "0x9916AD", Offset = "0x9916AD", VA = "0x9916AD", Slot = "34")]
	public void COHAKMOJOKD(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005147")]
	[Address(RVA = "0x9917BD", Offset = "0x9917BD", VA = "0x9917BD")]
	public long MLLKBEGEFLI()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6005148")]
	[Address(RVA = "0x9917F5", Offset = "0x9917F5", VA = "0x9917F5")]
	public bool BLPMKHBAGGD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600514A")]
	[Address(RVA = "0x99185E", Offset = "0x99185E", VA = "0x99185E")]
	public void AIOCNKFALFH(UnityAction<Texture2D> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x600514B")]
	[Address(RVA = "0x9918CE", Offset = "0x9918CE", VA = "0x9918CE")]
	public float NBBAKPLFBIM()
	{
		float result = default;
		return result;
	}

	[Token(Token = "0x600514C")]
	[Address(RVA = "0x99190F", Offset = "0x99190F", VA = "0x99190F", Slot = "35")]
	public void OnPlayerPositionChanged(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x600514D")]
	[Address(RVA = "0x9919A0", Offset = "0x9919A0", VA = "0x9919A0", Slot = "11")]
	public void OnPlayerEndReached()
	{
		if (false)
		{
			int num = 0;
			PlayerManagerEvents playerManagerEvents;
			if (playerManagerEvents == null)
			{
			}
			if (playerManagerEvents == null)
			{
			}
			int num2 = 0;
			PlayerManagerEvents playerManagerEvents2;
			if (playerManagerEvents2 == null)
			{
			}
			GameObject[] array;
			if (array == null)
			{
			}
			int num3 = 0;
			if (array == null)
			{
			}
			PlayerManagerEvents playerManagerEvents3;
			if (playerManagerEvents3 != null)
			{
			}
		}
		int num4 = 0;
		bool flag = default;
		if (!flag)
		{
		}
		if (!flag)
		{
		}
	}

	[Token(Token = "0x600514E")]
	[Address(RVA = "0x991BD2", Offset = "0x991BD2", VA = "0x991BD2")]
	public void Snapshot(string JMOLNPLKKEP)
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
		}
	}

	[Token(Token = "0x600514F")]
	[Address(RVA = "0x991D41", Offset = "0x991D41", VA = "0x991D41")]
	public void AddBufferingEvent(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005150")]
	[Address(RVA = "0x991DB1", Offset = "0x991DB1", VA = "0x991DB1")]
	public void NPANKOKOCPO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005151")]
	[Address(RVA = "0x991DBD", Offset = "0x991DBD", VA = "0x991DBD")]
	public void MMFHJJOBOFO(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6005152")]
	[Address(RVA = "0x991DC9", Offset = "0x991DC9", VA = "0x991DC9")]
	public void CKLBPAOOEIF(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005153")]
	[Address(RVA = "0x991E0A", Offset = "0x991E0A", VA = "0x991E0A")]
	public void AddPositionChangedEvent(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005154")]
	[Address(RVA = "0x991E7A", Offset = "0x991E7A", VA = "0x991E7A", Slot = "36")]
	public void ABDKIMIFKGB()
	{
	}

	[Token(Token = "0x6005155")]
	[Address(RVA = "0x991E7B", Offset = "0x991E7B", VA = "0x991E7B")]
	private void OnDisable()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6005156")]
	[Address(RVA = "0x991EC4", Offset = "0x991EC4", VA = "0x991EC4")]
	public long EDBFCJJIDKK()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6005157")]
	[Address(RVA = "0x991F01", Offset = "0x991F01", VA = "0x991F01")]
	public void FDPEAIEODML()
	{
	}

	[SpecialName]
	[Token(Token = "0x6005158")]
	[Address(RVA = "0x991F5A", Offset = "0x991F5A", VA = "0x991F5A")]
	public void GCLLEMGFBCL(GameObject[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x600515A")]
	[Address(RVA = "0x991F9D", Offset = "0x991F9D", VA = "0x991F9D")]
	public void PKELBDMFDDF(UnityAction<long> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600515B")]
	[Address(RVA = "0x99200D", Offset = "0x99200D", VA = "0x99200D")]
	private void PKILJGCIKPO()
	{
	}

	[Token(Token = "0x600515C")]
	[Address(RVA = "0x99228A", Offset = "0x99228A", VA = "0x99228A")]
	private void Start()
	{
	}

	[Token(Token = "0x600515D")]
	[Address(RVA = "0x9922B1", Offset = "0x9922B1", VA = "0x9922B1")]
	public void PDOKIANOPCH(UnityAction<long> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005160")]
	[Address(RVA = "0x99235F", Offset = "0x99235F", VA = "0x99235F", Slot = "37")]
	public void HIEMOCHBNFO()
	{
	}

	[Token(Token = "0x6005161")]
	[Address(RVA = "0x99239E", Offset = "0x99239E", VA = "0x99239E")]
	public void AddOpeningEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005164")]
	[Address(RVA = "0x99244F", Offset = "0x99244F", VA = "0x99244F")]
	public Vector2 EFDGHLPKLGD()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6005165")]
	[Address(RVA = "0x9924A6", Offset = "0x9924A6", VA = "0x9924A6")]
	private void ICCONDGJKGI()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 == null)
		{
		}
		if (playerManagerEvents2 == null)
		{
		}
		PlayerManagerEvents playerManagerEvents3 = default;
		if (playerManagerEvents3 != null)
		{
		}
	}

	[Token(Token = "0x6005166")]
	[Address(RVA = "0x99269E", Offset = "0x99269E", VA = "0x99269E", Slot = "12")]
	public void OnPlayerEncounteredError()
	{
	}

	[Token(Token = "0x6005167")]
	[Address(RVA = "0x9926DD", Offset = "0x9926DD", VA = "0x9926DD")]
	public void RemoveSnapshotTakenEvent(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005168")]
	[Address(RVA = "0x99274D", Offset = "0x99274D", VA = "0x99274D")]
	public void DKNBOEGDJLN(long PIABGLFGICC)
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x600516A")]
	[Address(RVA = "0x9927A1", Offset = "0x9927A1", VA = "0x9927A1")]
	private void FKJFOMDPANC()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x600516B")]
	[Address(RVA = "0x9927EA", Offset = "0x9927EA", VA = "0x9927EA", Slot = "38")]
	public void MBPKPCIGDIG(string JMOLNPLKKEP, bool FOGLKBEOFGD)
	{
		bool flag = default;
		while (flag)
		{
		}
		bool flag2 = default;
		if (!flag || flag2)
		{
		}
		if (false)
		{
		}
		bool flag3 = default;
		bool flag4 = default;
		Uri uri = default;
		if (flag3 && !flag4)
		{
			int num = 0;
			if ((object)uri != null)
			{
			}
		}
		if ((object)uri == null)
		{
		}
	}

	[Token(Token = "0x600516E")]
	[Address(RVA = "0x992AC9", Offset = "0x992AC9", VA = "0x992AC9")]
	public void RemovePausedEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x600516F")]
	[Address(RVA = "0x992B0A", Offset = "0x992B0A", VA = "0x992B0A")]
	public void GKFONFBPHEF(UnityAction<string> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005170")]
	[Address(RVA = "0x992B7A", Offset = "0x992B7A", VA = "0x992B7A")]
	public object PJCAPAGBKOG()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6005171")]
	[Address(RVA = "0x992BAF", Offset = "0x992BAF", VA = "0x992BAF")]
	public void JBBHIJJEEDH(UnityAction<float> IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005173")]
	[Address(RVA = "0x992037", Offset = "0x992037", VA = "0x992037")]
	public void FICIDOKIBHG()
	{
		int num = 0;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num != 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6005176")]
	[Address(RVA = "0x992CDC", Offset = "0x992CDC", VA = "0x992CDC")]
	public void FKPGELCEPOF(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6005177")]
	[Address(RVA = "0x992D2F", Offset = "0x992D2F", VA = "0x992D2F")]
	public float NCDLIHMMLGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6005178")]
	[Address(RVA = "0x992D68", Offset = "0x992D68", VA = "0x992D68")]
	public void EJEMKEBEHHI(bool AIHECHNCLOB)
	{
	}

	[Token(Token = "0x6005179")]
	[Address(RVA = "0x992DE1", Offset = "0x992DE1", VA = "0x992DE1")]
	public void Prepare()
	{
		int num = 0;
	}

	[Token(Token = "0x600517C")]
	[Address(RVA = "0x98EFFD", Offset = "0x98EFFD", VA = "0x98EFFD")]
	public void ONJENBJOFGL(bool AIHECHNCLOB)
	{
	}

	[Token(Token = "0x600517D")]
	[Address(RVA = "0x992EB1", Offset = "0x992EB1", VA = "0x992EB1")]
	public void PKKAMFOAAEL(UnityAction<int, int> IEGOAEBDHDI)
	{
	}

	[SpecialName]
	[Token(Token = "0x600517E")]
	[Address(RVA = "0x992F21", Offset = "0x992F21", VA = "0x992F21")]
	public bool DJHJPCPGJPP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600517F")]
	[Address(RVA = "0x992F2D", Offset = "0x992F2D", VA = "0x992F2D")]
	public void RemoveOpeningEvent(UnityAction IEGOAEBDHDI)
	{
	}

	[Token(Token = "0x6005181")]
	[Address(RVA = "0x992FA3", Offset = "0x992FA3", VA = "0x992FA3")]
	public void ABGJGHDKLOO()
	{
		int num = 0;
	}

	[Token(Token = "0x6005182")]
	[Address(RVA = "0x98D027", Offset = "0x98D027", VA = "0x98D027")]
	private void BGFOEHIMPKM()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents != null)
		{
			PlayerManagerEvents playerManagerEvents2 = default;
			if (playerManagerEvents2 == null)
			{
			}
			if (playerManagerEvents2 == null)
			{
			}
			PlayerManagerEvents playerManagerEvents3 = default;
			if (playerManagerEvents3 == null)
			{
			}
			if (playerManagerEvents3 == null)
			{
			}
			PlayerManagerEvents playerManagerEvents4 = default;
			if (playerManagerEvents4 != null)
			{
			}
		}
	}

	[Token(Token = "0x6005183")]
	[Address(RVA = "0x992FFA", Offset = "0x992FFA", VA = "0x992FFA")]
	public void GGEIJBMHNKC(bool AIHECHNCLOB)
	{
	}

	[Token(Token = "0x6005185")]
	[Address(RVA = "0x9930A8", Offset = "0x9930A8", VA = "0x9930A8")]
	private void NDGIOEHIMCO()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}
}
