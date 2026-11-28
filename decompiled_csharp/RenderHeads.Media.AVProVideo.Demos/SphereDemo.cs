using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.XR;

namespace RenderHeads.Media.AVProVideo.Demos;

[Token(Token = "0x2000011")]
public class SphereDemo : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000048")]
	public Material _mtrTest;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000049")]
	private float _spinX;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400004A")]
	private float _spinY;

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x9018E3", Offset = "0x9018E3", VA = "0x9018E3")]
	public SphereDemo()
	{
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x901909", Offset = "0x901909", VA = "0x901909")]
	private void Awake()
	{
		int num = 0;
		Resolution currentResolution = Screen.currentResolution;
		Resolution currentResolution2 = Screen.currentResolution;
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x9019C8", Offset = "0x9019C8", VA = "0x9019C8")]
	private void Start()
	{
		int num = 0;
		if (!XRDevice.isPresent && SystemInfo.supportsGyroscope)
		{
			int num2 = 0;
			if (Input.gyro == null)
			{
			}
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			int num3 = 0;
			Transform transform2 = default;
			if ((object)transform2 != null)
			{
			}
		}
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x901B13", Offset = "0x901B13", VA = "0x901B13")]
	private void OnDestroy()
	{
		int num = 0;
		if (SystemInfo.supportsGyroscope)
		{
			int num2 = 0;
			if (Input.gyro != null)
			{
			}
		}
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x901BAE", Offset = "0x901BAE", VA = "0x901BAE")]
	private void Update()
	{
		int num = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
			bool flag = XRSettings.enabled;
			XRSettings.enabled = false;
			bool flag2 = XRSettings.enabled;
			int num2 = 0;
		}
		if (XRDevice.isPresent)
		{
			int num3 = 0;
			if (!Input.GetMouseButtonDown(0))
			{
				int num4 = 0;
				if (!Input.GetKeyDown(KeyCode.None))
				{
					goto IL_0048;
				}
			}
			int num5 = 0;
			InputTracking.Recenter();
			goto IL_0048;
		}
		goto IL_005a;
		IL_005a:
		int num6 = 0;
		if (SystemInfo.supportsGyroscope)
		{
			int num7 = 0;
			if (Input.gyro == null)
			{
			}
			if (Input.gyro == null)
			{
			}
			int num8 = 0;
			if (Input.gyro == null)
			{
			}
			if (Input.gyro == null)
			{
			}
			int num9 = 0;
			int num10 = 0;
			Transform transform = default;
			if ((object)transform != null)
			{
			}
		}
		int num11 = 0;
		bool flag3 = default;
		if (flag3)
		{
			int num12 = 0;
			float deltaTime = Time.deltaTime;
			float deltaTime2 = Time.deltaTime;
		}
		int num13 = 0;
		bool flag4 = default;
		if (flag4)
		{
			int num14 = 0;
			bool flag5 = default;
			if (flag5)
			{
				return;
			}
		}
		int num15 = 0;
		Vector3 up = Vector3.up;
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		Vector3 right = Vector3.right;
		Transform transform3 = default;
		if ((object)transform3 == null)
		{
		}
		int num16 = 0;
		float deltaTime3 = Time.deltaTime;
		float deltaTime4 = Time.deltaTime;
		return;
		IL_0048:
		int num17 = 0;
		bool flag6 = default;
		if (flag6)
		{
			bool flag7 = XRSettings.enabled;
			goto IL_005a;
		}
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x9023F7", Offset = "0x9023F7", VA = "0x9023F7")]
	private void OnRenderImage(RenderTexture _source, RenderTexture dest)
	{
		int num = 0;
	}
}
