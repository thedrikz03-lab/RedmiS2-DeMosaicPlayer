using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200004D")]
public static class Helper
{
	[Token(Token = "0x40001E2")]
	public const string ScriptVersion = "1.7.4";

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x90B3C3", Offset = "0x90B3C3", VA = "0x90B3C3")]
	public static string GetName(Platform platform)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x90B460", Offset = "0x90B460", VA = "0x90B460")]
	public static string GetErrorMessage(ErrorCode code)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x90B556", Offset = "0x90B556", VA = "0x90B556")]
	public static string[] GetPlatformNames()
	{
		int num = 0;
		string name = GetName(Platform.Windows);
		if (name != null && name == null)
		{
			int num2 = 0;
		}
		int num3 = 0;
		string name2 = GetName(Platform.Windows);
		if (name2 != null && name2 == null)
		{
			int num4 = 0;
		}
		int num5 = 0;
		string name3 = GetName(Platform.Windows);
		if (name3 != null && name3 == null)
		{
			int num6 = 0;
		}
		int num7 = 0;
		string text = default;
		if (text != null && text == null)
		{
			int num8 = 0;
		}
		int num9 = 0;
		string text2 = default;
		if (text2 != null && text2 == null)
		{
			int num10 = 0;
		}
		int num11 = 0;
		string text3 = default;
		if (text3 != null && text3 == null)
		{
			int num12 = 0;
		}
		int num13 = 0;
		string text4 = default;
		if (text4 != null && text4 == null)
		{
			int num14 = 0;
		}
		int num15 = 0;
		string text5 = default;
		if (text5 != null && text5 == null)
		{
			int num16 = 0;
		}
		int num17 = 0;
		string text6 = default;
		if (text6 != null && text6 == null)
		{
			int num18 = 0;
		}
		int num19 = 0;
		return (string[])(object)text6;
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x90B911", Offset = "0x90B911", VA = "0x90B911")]
	[Attribute(Name = "ConditionalAttribute", RVA = "0x0", Offset = "0x0")]
	public static void LogInfo(string message, [Optional] Object context)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Debug.Log(0);
		}
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x90BA60", Offset = "0x90BA60", VA = "0x90BA60")]
	public static string GetTimeString(float totalSeconds, bool showMilliseconds = false)
	{
		int num = 0;
		int num2 = Mathf.FloorToInt(0f);
		int num3 = Mathf.FloorToInt(0f);
		int num4 = 0;
		int num5 = Mathf.FloorToInt(0f);
		if (num2 > 0)
		{
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			int num14 = 0;
		}
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		string result = default;
		return result;
	}

	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x90C002", Offset = "0x90C002", VA = "0x90C002")]
	public static Orientation GetOrientation(float[] t)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x90C315", Offset = "0x90C315", VA = "0x90C315")]
	public static Matrix4x4 GetMatrixForOrientation(Orientation ori)
	{
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			Vector3 one = Vector3.one;
			Vector3 one2 = Vector3.one;
			Quaternion identity = Quaternion.identity;
			Matrix4x4 identity2 = Matrix4x4.identity;
			if (-9L <= 3L)
			{
			}
			if (num3 != 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x8F15AA", Offset = "0x8F15AA", VA = "0x8F15AA")]
	public static void SetupStereoMaterial(Material material, StereoPacking packing, bool displayDebugTinting)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		switch (num3)
		{
		}
		if (num3 == 0)
		{
		}
	}

	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x8F1794", Offset = "0x8F1794", VA = "0x8F1794")]
	public static void SetupAlphaPackedMaterial(Material material, AlphaPacking packing)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x8F18D8", Offset = "0x8F18D8", VA = "0x8F18D8")]
	public static void SetupGammaMaterial(Material material, bool playerSupportsLinear)
	{
		int num = 0;
		ColorSpace activeColorSpace = QualitySettings.activeColorSpace;
		if (activeColorSpace == ColorSpace.Linear && activeColorSpace != ColorSpace.Gamma)
		{
		}
	}

	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x90C816", Offset = "0x90C816", VA = "0x90C816")]
	public static int ConvertTimeSecondsToFrame(float seconds, float frameRate)
	{
		int num = 0;
		return Mathf.FloorToInt(0f);
	}

	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x90C89B", Offset = "0x90C89B", VA = "0x90C89B")]
	public static float ConvertFrameToTimeSeconds(int frame, float frameRate)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x906670", Offset = "0x906670", VA = "0x906670")]
	public static void DrawTexture(Rect screenRect, Texture texture, ScaleMode scaleMode, AlphaPacking alphaPacking, Material material)
	{
		int num = 0;
		if (Event.current == null)
		{
		}
		EventType eventType = default;
		if (eventType != EventType.Repaint)
		{
			return;
		}
		int num2 = 0;
		int num3 = 0;
		uint num4 = default;
		if (num4 != 2)
		{
			if (num4 != 1)
			{
				goto IL_0035;
			}
			int num5 = 0;
			if ((int)num4 <= 1)
			{
				goto IL_0032;
			}
		}
		if ((int)num4 > 1)
		{
			int num6 = 0;
		}
		goto IL_0032;
		IL_0035:
		int num7 = 0;
		Color color = GUI.color;
		return;
		IL_0032:
		int num8 = 0;
		goto IL_0035;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x90C8D6", Offset = "0x90C8D6", VA = "0x90C8D6")]
	public static Texture2D GetReadableTexture(Texture inputTexture, bool requiresVerticalFlip, Orientation ori, Texture2D targetTexture)
	{
		//IL_004a: Expected Obj, but got I4
		//IL_004a: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		//IL_0058: Expected Obj, but got I4
		//IL_0070: Expected Obj, but got I4
		//IL_0077: Expected Obj, but got I4
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		RenderTexture renderTexture = default;
		int num6 = default;
		if ((object)renderTexture != null)
		{
			int num3 = 0;
			GL.PushMatrix();
			RenderTexture.active = (RenderTexture)num3;
			if ((object)renderTexture == null)
			{
			}
			int num4 = 0;
			if ((object)renderTexture == null)
			{
			}
			uint num5 = default;
			if (num5 != 0)
			{
			}
			num6 = 0;
			GL.PopMatrix();
			GL.InvalidateState();
		}
		int num7 = 0;
		int num8 = 0;
		bool flag = (Object)num8 == (Object)num6;
		if (flag)
		{
		}
		RenderTexture.active = (RenderTexture)num8;
		int num9 = 0;
		if (flag)
		{
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		RenderTexture.ReleaseTemporary((RenderTexture)num12);
		RenderTexture.active = (RenderTexture)num12;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x90CD56", Offset = "0x90CD56", VA = "0x90CD56")]
	private static int ParseTimeToMs(string text)
	{
		//IL_0019: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0042: Expected Obj, but got I4
		//IL_0054: Expected Obj, but got I4
		//IL_005d: Expected I4, but got I8
		//IL_0068: Expected I8, but got I4
		string[] array = default;
		do
		{
			int num = 0;
			int num2 = 0;
			if (array == null)
			{
			}
		}
		while (array.Length != 4);
		int num3 = 0;
		int num4 = int.Parse((string)num3);
		if (array.Length <= 1)
		{
		}
		int num5 = int.Parse((string)num3);
		if (array.Length <= 2)
		{
			int num6 = 0;
		}
		int num7 = 0;
		int num8 = int.Parse((string)num7);
		if (array.Length <= 3)
		{
		}
		int num9 = int.Parse((string)num7);
		long num10 = default;
		num8 = (int)(num8 + num10);
		long num11 = num8 * 1000;
		num11 += num9;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60002C7")]
	[Address(RVA = "0x8F4F93", Offset = "0x8F4F93", VA = "0x8F4F93")]
	public static List<Subtitle> LoadSubtitlesSRT(string data)
	{
		//IL_0109: Expected I4, but got Obj
		bool flag = default;
		string[] array = default;
		string[] array2 = default;
		int num10 = default;
		bool flag2 = default;
		string text6 = default;
		int num16 = default;
		int num18 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				continue;
			}
			int num2 = 0;
			if (array == null)
			{
			}
			if (array.Length < 3)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
			num4++;
			if (array == null)
			{
			}
			int length = array.Length;
			if (num4 < length)
			{
				if (num5 == 1)
				{
					continue;
				}
				if (num5 == 0)
				{
					if (0 <= num4)
					{
						int num6 = 0;
					}
					string text = array[num4];
					int num7 = 0;
					int num8 = 0;
					if (array2 == null)
					{
					}
					if (array2.Length != 2)
					{
						goto IL_0109;
					}
					string text2 = array2[0];
					if (array2.Length <= 1)
					{
						int num9 = 0;
					}
					string text3 = array2[1];
				}
				if (num10 <= num4)
				{
					int num11 = 0;
				}
				string text4 = array2[num4];
				int num12 = 0;
				if (!flag2 && flag2)
				{
					if (array2 == null)
					{
					}
					if (array2.Length <= num4)
					{
						int num13 = 0;
					}
					string text5 = array2[num4];
					if (flag2)
					{
					}
				}
				if (array2 == null)
				{
				}
				int length2 = array2.Length;
				if (array2 == null)
				{
				}
				if (array2.Length <= num4)
				{
					int num14 = 0;
				}
				int num15 = 0;
				if (array2 == null)
				{
				}
				((string)(object)array2).start_char = (char)(int)text6;
				goto IL_0109;
			}
			goto IL_0132;
			IL_0109:
			if (text6 == null)
			{
			}
			if (text6.start_char <= num4)
			{
				num16 = 0;
			}
			int num17 = 0;
			if (num16 == 2)
			{
				if (num16 == 0)
				{
				}
				num18 = 0;
			}
			num18++;
			goto IL_0132;
			IL_0132:
			if (text6 != null && num4 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}
}
