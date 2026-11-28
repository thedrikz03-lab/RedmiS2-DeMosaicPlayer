using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x200000F")]
public class SimpleController : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000035")]
	public string _folder;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000036")]
	public string[] _filenames;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000037")]
	public string[] _streams;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000038")]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000039")]
	public DisplayIMGUI _display;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400003A")]
	public GUISkin _guiSkin;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400003B")]
	private int _width;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400003C")]
	private int _height;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400003D")]
	private float _durationSeconds;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400003E")]
	public bool _useFading;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400003F")]
	private Queue<string> _eventLog;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000040")]
	private float _eventTimer;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000041")]
	private MediaPlayer.FileLocation _nextVideoLocation;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000042")]
	private string _nextVideoPath;

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x8FDDC5", Offset = "0x8FDDC5", VA = "0x8FDDC5")]
	public SimpleController()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x8FDF8D", Offset = "0x8FDF8D", VA = "0x8FDF8D")]
	private void Start()
	{
		MediaPlayerEvent mediaPlayerEvent = default;
		if (mediaPlayerEvent != null)
		{
		}
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x8FE04C", Offset = "0x8FE04C", VA = "0x8FE04C")]
	public void OnMediaPlayerEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x8FE317", Offset = "0x8FE317", VA = "0x8FE317")]
	private void AddEvent(MediaPlayerEvent.EventType et)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x8FE08E", Offset = "0x8FE08E", VA = "0x8FE08E")]
	private void GatherProperties()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			num2++;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			int num3 = 0;
			num3++;
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			num4++;
		}
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x8FE516", Offset = "0x8FE516", VA = "0x8FE516")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x8FE79F", Offset = "0x8FE79F", VA = "0x8FE79F")]
	private void LoadVideo(string filePath, bool url = false)
	{
		bool flag = (byte)((flag ? 1u : 0u) + (flag ? 1u : 0u)) != 0;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag2 = default;
		if (!flag2)
		{
			int num4 = 0;
		}
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x8FE8A4", Offset = "0x8FE8A4", VA = "0x8FE8A4")]
	private static bool VideoIsReady(MediaPlayer mp)
	{
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		uint num2 = default;
		if (num2 != 0)
		{
			if (num2 == 0)
			{
			}
			int num3 = 0;
			num3++;
		}
		return 0 <= 0;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x8FE9E7", Offset = "0x8FE9E7", VA = "0x8FE9E7")]
	private static bool AudioIsReady(MediaPlayer mp)
	{
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		int num2 = 0;
		num2++;
		int num3 = 0;
		if (num3 + 1 != 0)
		{
			int num4 = 0;
			num4++;
		}
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x8FEC31", Offset = "0x8FEC31", VA = "0x8FEC31")]
	[DebuggerHidden]
	private IEnumerator LoadVideoWithFading()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x8FECCA", Offset = "0x8FECCA", VA = "0x8FECCA")]
	private void OnGUI()
	{
		//IL_0015: Expected I4, but got F4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		GUI.depth = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num3 = 0;
		}
		int num4 = 0;
		Vector3 zero = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		int width = Screen.width;
		int height = Screen.height;
		int num5 = 0;
		int num6 = 0;
		GUIStyle gUIStyle = default;
		if (gUIStyle == null)
		{
		}
		if (gUIStyle == null)
		{
		}
		GUIStyleState hover = gUIStyle.m_Hover;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		num12++;
		if (196 != 0 && 196 == 0)
		{
			int num13 = 0;
		}
		int num14 = 0;
		int num15 = 0;
		num15++;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		int num20 = 0;
		int num21 = 0;
		int num22 = 0;
		num22++;
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
		num27++;
		int num28 = 0;
		int num29 = 0;
		int num30 = 0;
		int num31 = 0;
		string text = default;
		if (text == null)
		{
		}
		if (text == null)
		{
		}
		if (text == null)
		{
		}
		int num32 = 0;
		if (text == null)
		{
		}
		if (text == null)
		{
		}
		if (text == null)
		{
		}
		if (text != null)
		{
			int num33 = 0;
			num33++;
		}
		int num34 = 0;
		GUILayout.EndHorizontal();
		if (text == null)
		{
		}
		if (text == null)
		{
		}
		if (num34 != 0)
		{
			int num35 = 0;
			num35++;
		}
		int num36 = 0;
		int num37 = 0;
		Rect lastRect = GUILayoutUtility.GetLastRect();
		int num38 = 0;
		if ((object)GUI.skin == null)
		{
		}
		GUIStyle gUIStyle2 = default;
		if (gUIStyle2 == null)
		{
		}
		int num39 = 0;
		Color green = Color.green;
		if (num34 != 0)
		{
			int num40 = 0;
			num40++;
		}
		int num41 = 0;
		Texture2D whiteTexture = Texture2D.whiteTexture;
		Color green2 = Color.green;
		if (num41 == 0)
		{
		}
		if (num41 == 0)
		{
		}
		int num42 = 0;
		num42++;
		int num43 = 0;
		int num44 = 0;
		int num45 = 0;
		num45++;
		int num46 = 0;
		int num47 = 0;
		int num48 = 0;
		int num49 = 0;
		int num50 = 0;
		int num51 = 0;
		int num52 = 0;
		Texture2D whiteTexture2 = Texture2D.whiteTexture;
		int num53 = 0;
		Color white = Color.white;
		if (num53 == 0)
		{
		}
		if (num53 == 0)
		{
		}
		int num54 = 0;
		num54++;
		if (num54 == 0)
		{
		}
		if (num54 == 0)
		{
		}
		int num55 = 0;
		num55++;
		int num56 = 0;
		bool flag3 = default;
		int num58 = default;
		if (flag3)
		{
			if (num55 == 0)
			{
			}
			if (num55 == 0)
			{
			}
			int num57 = 0;
			num57++;
			num58 = 0;
			bool flag4 = default;
			if (flag4)
			{
				if (num57 == 0)
				{
				}
				if (num57 == 0)
				{
				}
				int num59 = 0;
				num59++;
			}
		}
		int num60 = 0;
		if (num60 == 0)
		{
		}
		if (num60 == 0)
		{
		}
		int num61 = 0;
		num61++;
		if (num61 == 0)
		{
		}
		if (num61 == 0)
		{
		}
		int num62 = 0;
		num62++;
		int num63 = 0;
		int num64 = 0;
		Color green3 = Color.green;
		int num65 = 0;
		int num66 = 0;
		bool flag5 = default;
		if (flag5)
		{
			if (num58 != 0)
			{
				int num67 = 0;
				num67++;
			}
			int num68 = 0;
		}
		Color white2 = Color.white;
		int num69 = 0;
		GUILayout.EndHorizontal();
		int num70 = 0;
		int num71 = default;
		if (num71 == 0)
		{
		}
		int num72 = 0;
		int num73 = 0;
		int num74 = 0;
		if (num58 == 0)
		{
		}
		int num75 = 0;
		int num76 = num71;
		int num77 = 0;
		GUIStyle gUIStyle3 = default;
		if (gUIStyle3 == null)
		{
		}
		int num78 = 0;
		int num79 = 0;
		Color white3 = Color.white;
		if (num79 == 0)
		{
		}
		int num80 = 0;
		int num81 = 0;
		GUILayout.EndVertical();
		Color white4 = Color.white;
		GUILayout.EndVertical();
	}
}
