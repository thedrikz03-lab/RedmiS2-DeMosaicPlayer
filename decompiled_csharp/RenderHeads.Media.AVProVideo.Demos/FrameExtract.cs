using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000005")]
public class FrameExtract : MonoBehaviour
{
	[Token(Token = "0x4000009")]
	private const int NumFrames = 8;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400000A")]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000B")]
	public bool _accurateSeek;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400000C")]
	public int _timeoutMs;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000D")]
	public GUISkin _skin;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400000E")]
	public bool _asyncExtract;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000F")]
	private float _timeStepSeconds;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000010")]
	private int _frameIndex;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000011")]
	private Texture2D _texture;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000012")]
	private RenderTexture _displaySheet;

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x8FA1FE", Offset = "0x8FA1FE", VA = "0x8FA1FE")]
	public FrameExtract()
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x8FA233", Offset = "0x8FA233", VA = "0x8FA233")]
	private void Start()
	{
		MediaPlayerEvent mediaPlayerEvent = default;
		if (mediaPlayerEvent == null)
		{
		}
		int num = 0;
		int width = Screen.width;
		int height = Screen.height;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		if ((object)temporary == null)
		{
		}
		if ((object)temporary == null)
		{
		}
		int num2 = 0;
		if ((object)temporary == null)
		{
		}
		if (num == 0)
		{
		}
		int num3 = 0;
		Color black = Color.black;
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x8FA42C", Offset = "0x8FA42C", VA = "0x8FA42C")]
	public void OnMediaPlayerEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
		int num = 0;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x8FA721", Offset = "0x8FA721", VA = "0x8FA721")]
	private void OnNewMediaReady()
	{
		int num = 0;
		bool flag = default;
		int num2 = default;
		if (flag)
		{
			num2 = 0;
		}
		if (num2 != 0)
		{
			int num3 = 0;
			num3++;
		}
		if (num2 == 0)
		{
		}
		if (num2 != 0)
		{
			int num4 = 0;
			num4++;
		}
		int num5 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num6 = 0;
		num6++;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x8FA9D5", Offset = "0x8FA9D5", VA = "0x8FA9D5")]
	private void OnDestroy()
	{
		//IL_000c: Expected Obj, but got I4
		//IL_0018: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Object.Destroy((Object)0);
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			RenderTexture.ReleaseTemporary((RenderTexture)num2);
		}
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x8FAACE", Offset = "0x8FAACE", VA = "0x8FAACE")]
	private void Update()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x8FACA1", Offset = "0x8FACA1", VA = "0x8FACA1")]
	private void ProcessExtractedFrame(Texture2D texture)
	{
		int num = 0;
		int num2 = 0;
		GL.PushMatrix();
		if (num2 == 0)
		{
		}
		int num3 = 0;
		GL.LoadPixelMatrix(0f, 0f, 0f, 0f);
		if (num3 == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		GL.PopMatrix();
		GL.InvalidateState();
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x8FAB59", Offset = "0x8FAB59", VA = "0x8FAB59")]
	private void ExtractNextFrame()
	{
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x8FB24A", Offset = "0x8FB24A", VA = "0x8FB24A")]
	private void OnGUI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int width = Screen.width;
			int height = Screen.height;
			int num3 = 0;
			int num4 = 0;
		}
		int num5 = 0;
		int height2 = Screen.height;
		int num6 = 0;
		Vector3 zero = Vector3.zero;
		int num7 = 0;
		Quaternion identity = Quaternion.identity;
		int num8 = 0;
		GUILayoutOption gUILayoutOption = default;
		if (gUILayoutOption != null && gUILayoutOption == null)
		{
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int width2 = Screen.width;
		GUILayoutOption gUILayoutOption2 = default;
		if (gUILayoutOption2 != null && gUILayoutOption2 == null)
		{
			int num12 = 0;
		}
		int num13 = 0;
		int num14 = 0;
		GUILayout.FlexibleSpace();
		bool flag2 = default;
		if (flag2)
		{
			Color black = Color.black;
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
	}
}
