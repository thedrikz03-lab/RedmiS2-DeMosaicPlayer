using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000007")]
public class SampleApp_Multiple : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000018")]
	public string m_videoPath;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000019")]
	private int m_NumVideosAdded;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400001A")]
	private List<DisplayUGUI> m_aAddedVideos;

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x8FCB23", Offset = "0x8FCB23", VA = "0x8FCB23")]
	public SampleApp_Multiple()
	{
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x8FCBA5", Offset = "0x8FCBA5", VA = "0x8FCBA5")]
	private void Update()
	{
		int num = 0;
		int num2 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
			Application.Quit();
		}
		int num3 = 0;
		bool flag = default;
		while (!flag)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		bool flag2 = default;
		while (flag2)
		{
		}
		int num4 = 0;
		bool flag3 = default;
		while (!flag3)
		{
		}
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		int num5 = 0;
		num5++;
		while (252 == 0)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		int num6 = 0;
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x8FCF4D", Offset = "0x8FCF4D", VA = "0x8FCF4D")]
	private void UpdateVideosLayout()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x8FD2F1", Offset = "0x8FD2F1", VA = "0x8FD2F1")]
	public void AddVideoClicked()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x8FD851", Offset = "0x8FD851", VA = "0x8FD851")]
	public void RemoveVideoClicked()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x8FDC15", Offset = "0x8FDC15", VA = "0x8FDC15")]
	private void OnDestroy()
	{
		int num = 0;
		int num2 = 0;
		bool flag = default;
		while (!flag)
		{
		}
		int num3 = 0;
		if (num3 != 0)
		{
			int num4 = 0;
		}
		if (num3 != 0)
		{
		}
	}
}
