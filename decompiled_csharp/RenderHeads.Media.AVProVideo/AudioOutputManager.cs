using System.Collections.Generic;
using Cpp2IlInjected;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000037")]
public class AudioOutputManager
{
	[Token(Token = "0x400017F")]
	private static AudioOutputManager _instance;

	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000180")]
	private Dictionary<MediaPlayer, HashSet<AudioOutput>> _accessTrackers;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000181")]
	private Dictionary<MediaPlayer, float[]> _pcmData;

	[Token(Token = "0x17000036")]
	public static AudioOutputManager Instance
	{
		[Token(Token = "0x6000205")]
		[Address(RVA = "0x8F4377", Offset = "0x8F4377", VA = "0x8F4377")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x8F42D7", Offset = "0x8F42D7", VA = "0x8F42D7")]
	private AudioOutputManager()
	{
	}

	[Token(Token = "0x6000206")]
	[Address(RVA = "0x8F442C", Offset = "0x8F442C", VA = "0x8F442C")]
	public void RequestAudio(AudioOutput _outputComponent, MediaPlayer mediaPlayer, float[] data, int channelMask, int totalChannels, AudioOutput.AudioOutputMode audioOutputMode)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000207")]
	[Address(RVA = "0x8F4BF1", Offset = "0x8F4BF1", VA = "0x8F4BF1")]
	private void GrabAudio(MediaPlayer player, float[] data, int channels)
	{
		int num = 0;
		num++;
	}
}
