using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200004F")]
public class Resampler
{
	[Token(Token = "0x2000050")]
	private class TimestampedRenderTexture
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000207")]
		public RenderTexture texture;

		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000208")]
		public long timestamp;

		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000209")]
		public bool used;

		[Token(Token = "0x6000315")]
		[Address(RVA = "0x917E6C", Offset = "0x917E6C", VA = "0x917E6C")]
		public TimestampedRenderTexture()
		{
		}
	}

	[Token(Token = "0x2000051")]
	public enum ResampleMode
	{
		[Token(Token = "0x400020B")]
		POINT,
		[Token(Token = "0x400020C")]
		LINEAR
	}

	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001F1")]
	private List<TimestampedRenderTexture[]> _buffer;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40001F2")]
	private MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F3")]
	private RenderTexture[] _outputTexture;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001F4")]
	private int _start;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001F5")]
	private int _end;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40001F6")]
	private int _bufferSize;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001F7")]
	private long _baseTimestamp;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001F8")]
	private float _elapsedTimeSinceBase;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001F9")]
	private Material _blendMat;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001FA")]
	private ResampleMode _resampleMode;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40001FB")]
	private string _name;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001FC")]
	private long _lastTimeStamp;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001FD")]
	private int _droppedFrames;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40001FE")]
	private long _lastDisplayedTimestamp;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40001FF")]
	private int _frameDisplayedTimer;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000200")]
	private long _currentDisplayedTimestamp;

	[Token(Token = "0x4000203")]
	private const string ShaderPropT = "_t";

	[Token(Token = "0x4000204")]
	private const string ShaderPropAftertex = "_AfterTex";

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000205")]
	private int _propAfterTex;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000206")]
	private int _propT;

	[Token(Token = "0x1700003B")]
	public int DroppedFrames
	{
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x914EEB", Offset = "0x914EEB", VA = "0x914EEB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700003C")]
	public int FrameDisplayedTimer
	{
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x914EF3", Offset = "0x914EF3", VA = "0x914EF3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700003D")]
	public long BaseTimestamp
	{
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0x917090", Offset = "0x917090", VA = "0x917090")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x91709B", Offset = "0x91709B", VA = "0x91709B")]
		set
		{
		}
	}

	[Token(Token = "0x1700003E")]
	public float ElapsedTimeSinceBase
	{
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0x9170AE", Offset = "0x9170AE", VA = "0x9170AE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x9170B6", Offset = "0x9170B6", VA = "0x9170B6")]
		set
		{
		}
	}

	[Token(Token = "0x1700003F")]
	public float LastT
	{
		[Token(Token = "0x6000301")]
		[Address(RVA = "0x9170C6", Offset = "0x9170C6", VA = "0x9170C6")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000302")]
		[Address(RVA = "0x9170CE", Offset = "0x9170CE", VA = "0x9170CE")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000040")]
	public long TextureTimeStamp
	{
		[Token(Token = "0x6000303")]
		[Address(RVA = "0x914EE0", Offset = "0x914EE0", VA = "0x914EE0")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x9170DE", Offset = "0x9170DE", VA = "0x9170DE")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000041")]
	public Texture[] OutputTexture
	{
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x8F09DE", Offset = "0x8F09DE", VA = "0x8F09DE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x60002FA")]
	[Address(RVA = "0x90F789", Offset = "0x90F789", VA = "0x90F789")]
	public Resampler(MediaPlayer player, string name, int bufferSize = 2, ResampleMode resampleMode = ResampleMode.LINEAR)
	{
		int num = 0;
		int num2 = Mathf.Max(0, 0);
		int num3 = 0;
		if (num3 + 1 == 0)
		{
		}
		MediaPlayerEvent mediaPlayerEvent = default;
		if (mediaPlayerEvent == null)
		{
		}
		int num4 = 0;
		bool flag = default;
		if (flag)
		{
			int num5 = 0;
		}
		int num6 = 0;
		int num7 = 0;
	}

	[Token(Token = "0x6000305")]
	[Address(RVA = "0x9170F1", Offset = "0x9170F1", VA = "0x9170F1")]
	public void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
		int num = 0;
		num++;
		int num2 = 0;
	}

	[Token(Token = "0x6000307")]
	[Address(RVA = "0x90E7D7", Offset = "0x90E7D7", VA = "0x90E7D7")]
	public void Reset()
	{
	}

	[Token(Token = "0x6000308")]
	[Address(RVA = "0x9113A1", Offset = "0x9113A1", VA = "0x9113A1")]
	public void Release()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
	}

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x917433", Offset = "0x917433", VA = "0x917433")]
	private void ReleaseRenderTextures()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x91777E", Offset = "0x91777E", VA = "0x91777E")]
	private void ConstructRenderTextures()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x917E92", Offset = "0x917E92", VA = "0x917E92")]
	private bool CheckRenderTexturesValid()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0x9184B6", Offset = "0x9184B6", VA = "0x9184B6")]
	private int FindBeforeFrameIndex(int frameIdx)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x91874B", Offset = "0x91874B", VA = "0x91874B")]
	private int findClosestFrame(int frameIdx)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x9189C7", Offset = "0x9189C7", VA = "0x9189C7")]
	private void PointUpdate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x918C1A", Offset = "0x918C1A", VA = "0x918C1A")]
	private void SampleFrame(int frameIdx, int bufferIdx)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0x918EAF", Offset = "0x918EAF", VA = "0x918EAF")]
	private void SampleFrames(int bufferIdx, int frameIdx1, int frameIdx2, float t)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000311")]
	[Address(RVA = "0x919340", Offset = "0x919340", VA = "0x919340")]
	private void LinearUpdate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0x91721B", Offset = "0x91721B", VA = "0x91721B")]
	private void InvalidateBuffer()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000313")]
	[Address(RVA = "0x90FB2D", Offset = "0x90FB2D", VA = "0x90FB2D")]
	public void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000314")]
	[Address(RVA = "0x9110A2", Offset = "0x9110A2", VA = "0x9110A2")]
	public void UpdateTimestamp()
	{
		int num = 0;
		num++;
	}
}
