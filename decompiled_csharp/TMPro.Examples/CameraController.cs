using Cpp2IlInjected;
using UnityEngine;

namespace TMPro.Examples;

[Token(Token = "0x200018E")]
public class CameraController : MonoBehaviour
{
	[Token(Token = "0x200018F")]
	public enum CLPAGFIHLFO
	{
		[Token(Token = "0x4000E76")]
		Follow,
		[Token(Token = "0x4000E77")]
		Isometric,
		[Token(Token = "0x4000E78")]
		Free
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000E5C")]
	private Transform BLGAFPGCOEC;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E5D")]
	private Transform HMNDMFAPDGD;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000E5E")]
	public Transform CameraTarget;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E5F")]
	public float FollowDistance;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000E60")]
	public float MaxFollowDistance;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E61")]
	public float MinFollowDistance;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000E62")]
	public float ElevationAngle;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E63")]
	public float MaxElevationAngle;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000E64")]
	public float MinElevationAngle;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E65")]
	public float OrbitalAngle;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000E66")]
	public CLPAGFIHLFO CameraMode;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E67")]
	public bool MovementSmoothing;

	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000E68")]
	public bool RotationSmoothing;

	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000E69")]
	private bool JOEHOOBOGOO;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000E6A")]
	public float MovementSmoothingValue;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E6B")]
	public float RotationSmoothingValue;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000E6C")]
	public float MoveSensitivity;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E6D")]
	private Vector3 MGJFJNJNKMK;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000E6E")]
	private Vector3 JEKCFCODGDL;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000E6F")]
	private float MJHFNALPEMO;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000E70")]
	private float HCAEKAEPLNP;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000E71")]
	private Vector3 GKHGBFNAAND;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000E72")]
	private float NJCMLMDGBHM;

	[Token(Token = "0x4000E73")]
	private const string JLBGOHLIKJC = "Slider - Smoothing Value";

	[Token(Token = "0x4000E74")]
	private const string GAHHHDPPACC = "Slider - Camera Zoom";

	[Token(Token = "0x6003F23")]
	[Address(RVA = "0xA45129", Offset = "0xA45129", VA = "0xA45129")]
	private void OBHEMMENIOL()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00c6;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			if (flag6)
			{
			}
			int num18 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num19 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num20 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num21 = 0;
			if ((object)this == null)
			{
			}
			int num22 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00c6;
		IL_00c6:
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
	}

	[Token(Token = "0x6003F24")]
	[Address(RVA = "0xA46157", Offset = "0xA46157", VA = "0xA46157")]
	private void INOGMDPPKLD()
	{
		int targetFrameRate = 0;
		int vSyncCount = QualitySettings.vSyncCount;
		Application.targetFrameRate = targetFrameRate;
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == (RuntimePlatform)(-79))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F25")]
	[Address(RVA = "0xA46233", Offset = "0xA46233", VA = "0xA46233")]
	private void KMGKBPDPOKN()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F26")]
	[Address(RVA = "0xA47A52", Offset = "0xA47A52", VA = "0xA47A52")]
	private void ONHLKFMHFCF()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F27")]
	[Address(RVA = "0xA4914A", Offset = "0xA4914A", VA = "0xA4914A")]
	private void NBMBGKIHIGB()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F28")]
	[Address(RVA = "0xA49214", Offset = "0xA49214", VA = "0xA49214")]
	private void FFHGCAFJNNO()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F29")]
	[Address(RVA = "0xA46A15", Offset = "0xA46A15", VA = "0xA46A15")]
	private void OJEOGLODKAE()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00ce;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num8 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num9 = 0;
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		bool flag3 = default;
		if (flag3)
		{
			Camera main = Camera.main;
			int num15 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag4 = default;
			if (flag4)
			{
				int num16 = 0;
				bool flag5 = default;
				if (!flag5)
				{
				}
			}
		}
		int num17 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num18 = 0;
			bool flag7 = default;
			if (flag7)
			{
			}
			int num19 = 0;
			bool flag8 = default;
			if (flag8)
			{
				if (num18 == 0)
				{
				}
				int num20 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num18 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num22 = 0;
			if ((object)this == null)
			{
			}
			int num23 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00ce;
		IL_00ce:
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
	}

	[Token(Token = "0x6003F2A")]
	[Address(RVA = "0xA492DE", Offset = "0xA492DE", VA = "0xA492DE")]
	private void BABCIPDPNBB()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F2B")]
	[Address(RVA = "0xA493A8", Offset = "0xA493A8", VA = "0xA493A8")]
	private void LateUpdate()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F2C")]
	[Address(RVA = "0xA4AB98", Offset = "0xA4AB98", VA = "0xA4AB98")]
	private void IDPFIAENFKO()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F2D")]
	[Address(RVA = "0xA4AC62", Offset = "0xA4AC62", VA = "0xA4AC62")]
	private void KILLAKPAFNN()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00e0;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num8 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num9 = 0;
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		num12++;
		int num13 = 0;
		num13++;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		bool flag3 = default;
		if (flag3)
		{
			Camera main = Camera.main;
			int num17 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag4 = default;
			if (flag4)
			{
				int num18 = 0;
				bool flag5 = default;
				if (!flag5)
				{
				}
			}
		}
		int num19 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
			}
			int num21 = 0;
			bool flag8 = default;
			if (flag8)
			{
				if (num20 == 0)
				{
				}
				int num22 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num20 == 0)
				{
				}
				int num23 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num24 = 0;
			if ((object)this == null)
			{
			}
			int num25 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00e0;
		IL_00e0:
		int num26 = 0;
		int num27 = 0;
		num27++;
		int num28 = 0;
		num28++;
		int num29 = 0;
		int num30 = 0;
	}

	[Token(Token = "0x6003F2E")]
	[Address(RVA = "0xA4BC9E", Offset = "0xA4BC9E", VA = "0xA4BC9E")]
	private void OENMLOIIALA()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00f2;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		num11++;
		int num12 = 0;
		num12++;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num16 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num17 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num18 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num19 = 0;
			bool flag6 = default;
			Transform transform = default;
			if (flag6)
			{
				if (num19 == 0)
				{
				}
				int num20 = 0;
				if ((object)transform == null)
				{
				}
				if (num19 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num22 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num19 == 0)
				{
				}
				int num23 = 0;
				if ((object)transform == null)
				{
				}
				if (num19 == 0)
				{
				}
				int num24 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num25 = 0;
			if ((object)this == null)
			{
			}
			int num26 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00f2;
		IL_00f2:
		int num27 = 0;
		int num28 = 0;
		int num29 = 0;
	}

	[Token(Token = "0x6003F2F")]
	[Address(RVA = "0xA4CDBE", Offset = "0xA4CDBE", VA = "0xA4CDBE")]
	private void GLGKGCJAFOH()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F30")]
	[Address(RVA = "0xA4E6C5", Offset = "0xA4E6C5", VA = "0xA4E6C5")]
	private void CEPJBAKMPBL()
	{
		int targetFrameRate = 0;
		if (QualitySettings.vSyncCount > 0)
		{
			Application.targetFrameRate = targetFrameRate;
		}
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == (RuntimePlatform)6 || Application.platform == (RuntimePlatform)(-120))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F31")]
	[Address(RVA = "0xA4E7A1", Offset = "0xA4E7A1", VA = "0xA4E7A1")]
	private void BELJFDCDJCJ()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F32")]
	[Address(RVA = "0xA4FDA6", Offset = "0xA4FDA6", VA = "0xA4FDA6")]
	private void HPPFPMHKJBL()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F33")]
	[Address(RVA = "0xA516A4", Offset = "0xA516A4", VA = "0xA516A4")]
	private void HMPFGLPFMFA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F34")]
	[Address(RVA = "0xA52D89", Offset = "0xA52D89", VA = "0xA52D89")]
	private void EAKOGJKMPPD()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F35")]
	[Address(RVA = "0xA52E53", Offset = "0xA52E53", VA = "0xA52E53")]
	private void FHJBKJNJPPP()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F36")]
	[Address(RVA = "0xA54669", Offset = "0xA54669", VA = "0xA54669")]
	private void GGIJIGPAHGL()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F37")]
	[Address(RVA = "0xA54733", Offset = "0xA54733", VA = "0xA54733")]
	private void PGEINKFDJMP()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F38")]
	[Address(RVA = "0xA54F15", Offset = "0xA54F15", VA = "0xA54F15")]
	private void Start()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F39")]
	[Address(RVA = "0xA54FDF", Offset = "0xA54FDF", VA = "0xA54FDF")]
	private void LAOCJBLBPMI()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F3A")]
	[Address(RVA = "0xA4D5A0", Offset = "0xA4D5A0", VA = "0xA4D5A0")]
	private void JIOLECFHFAI()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00e8;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num8 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num9 = 0;
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		bool flag3 = default;
		if (flag3)
		{
			Camera main = Camera.main;
			int num15 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag4 = default;
			if (flag4)
			{
				int num16 = 0;
				bool flag5 = default;
				if (!flag5)
				{
				}
			}
		}
		int num17 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num18 = 0;
			bool flag7 = default;
			Transform transform = default;
			if (flag7)
			{
				if (num18 == 0)
				{
				}
				int num19 = 0;
				if ((object)transform == null)
				{
				}
				if (num18 == 0)
				{
				}
				int num20 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num21 = 0;
			bool flag8 = default;
			if (flag8)
			{
				if (num18 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform == null)
				{
				}
				if (num18 == 0)
				{
				}
				int num23 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num24 = 0;
			if ((object)this == null)
			{
			}
			int num25 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00e8;
		IL_00e8:
		int num26 = 0;
		int num27 = 0;
		int num28 = 0;
	}

	[Token(Token = "0x6003F3B")]
	[Address(RVA = "0xA550A9", Offset = "0xA550A9", VA = "0xA550A9")]
	private void CMFKAJIFLKK()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F3C")]
	[Address(RVA = "0xA55173", Offset = "0xA55173", VA = "0xA55173")]
	private void PECGFHPDPNI()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00ce;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num8 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num9 = 0;
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		bool flag3 = default;
		if (flag3)
		{
			Camera main = Camera.main;
			int num15 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag4 = default;
			if (flag4)
			{
				int num16 = 0;
				bool flag5 = default;
				if (!flag5)
				{
				}
			}
		}
		int num17 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num18 = 0;
			bool flag7 = default;
			if (flag7)
			{
			}
			int num19 = 0;
			bool flag8 = default;
			if (flag8)
			{
				if (num18 == 0)
				{
				}
				int num20 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num18 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num22 = 0;
			if ((object)this == null)
			{
			}
			int num23 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00ce;
		IL_00ce:
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
	}

	[Token(Token = "0x6003F3D")]
	[Address(RVA = "0xA561AF", Offset = "0xA561AF", VA = "0xA561AF")]
	private void GLOOMNEDFNO()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00e0;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			Transform transform = default;
			if (flag6)
			{
				if (num17 == 0)
				{
				}
				int num18 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num19 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num23 = 0;
			if ((object)this == null)
			{
			}
			int num24 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00e0;
		IL_00e0:
		int num25 = 0;
		int num26 = 0;
		num26++;
		int num27 = 0;
		num27++;
		int num28 = 0;
		int num29 = 0;
	}

	[Token(Token = "0x6003F3E")]
	[Address(RVA = "0xA572D0", Offset = "0xA572D0", VA = "0xA572D0")]
	private void PNPIPBKMMJJ()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F3F")]
	[Address(RVA = "0xA5739A", Offset = "0xA5739A", VA = "0xA5739A")]
	private void ELGGLJDKIKI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F40")]
	[Address(RVA = "0xA5796C", Offset = "0xA5796C", VA = "0xA5796C")]
	private void MIEAAEPMNMD()
	{
		int targetFrameRate = 0;
		int vSyncCount = QualitySettings.vSyncCount;
		Application.targetFrameRate = targetFrameRate;
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == (RuntimePlatform)(-19))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F41")]
	[Address(RVA = "0xA57A49", Offset = "0xA57A49", VA = "0xA57A49")]
	private void DJOPNCPNBGB()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F42")]
	[Address(RVA = "0xA57B13", Offset = "0xA57B13", VA = "0xA57B13")]
	private void PGNJKFGNJAO()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F43")]
	[Address(RVA = "0xA580E5", Offset = "0xA580E5", VA = "0xA580E5")]
	private void CKDFBLPJDDB()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F44")]
	[Address(RVA = "0xA581AF", Offset = "0xA581AF", VA = "0xA581AF")]
	private void IDOJIKNANPP()
	{
		int targetFrameRate = 0;
		int vSyncCount = QualitySettings.vSyncCount;
		Application.targetFrameRate = targetFrameRate;
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == (RuntimePlatform)(-99))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F45")]
	[Address(RVA = "0xA5828B", Offset = "0xA5828B", VA = "0xA5828B")]
	private void NDJHJCLGGPI()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F46")]
	[Address(RVA = "0xA59A9D", Offset = "0xA59A9D", VA = "0xA59A9D")]
	private void JCKDJOAKBAH()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F47")]
	[Address(RVA = "0xA5B0A1", Offset = "0xA5B0A1", VA = "0xA5B0A1")]
	private void HJDCMAFOLCO()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F48")]
	[Address(RVA = "0xA5B16B", Offset = "0xA5B16B", VA = "0xA5B16B")]
	private void HOOGNDIBKFN()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F49")]
	[Address(RVA = "0xA5B235", Offset = "0xA5B235", VA = "0xA5B235")]
	private void JPAJPCEEDAM()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F4A")]
	[Address(RVA = "0xA5B807", Offset = "0xA5B807", VA = "0xA5B807")]
	private void EBHGIGBHMDC()
	{
		int targetFrameRate = 0;
		if (QualitySettings.vSyncCount > 0)
		{
			Application.targetFrameRate = targetFrameRate;
		}
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == (RuntimePlatform)(-121))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F4B")]
	[Address(RVA = "0xA5B8E2", Offset = "0xA5B8E2", VA = "0xA5B8E2")]
	private void CAJPLCJDFGE()
	{
		int targetFrameRate = 0;
		int vSyncCount = QualitySettings.vSyncCount;
		Application.targetFrameRate = targetFrameRate;
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == (RuntimePlatform)(-55))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F4C")]
	[Address(RVA = "0xA5B9BF", Offset = "0xA5B9BF", VA = "0xA5B9BF")]
	private void JENJHGNHNFK()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F4D")]
	[Address(RVA = "0xA5BA89", Offset = "0xA5BA89", VA = "0xA5BA89")]
	private void FPIPAOJKBFE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F4E")]
	[Address(RVA = "0xA5D177", Offset = "0xA5D177", VA = "0xA5D177")]
	private void OHOFLKEIGOL()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F4F")]
	[Address(RVA = "0xA5D749", Offset = "0xA5D749", VA = "0xA5D749")]
	private void DMMACHEKKOI()
	{
		int targetFrameRate = 0;
		int vSyncCount = QualitySettings.vSyncCount;
		Application.targetFrameRate = targetFrameRate;
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == (RuntimePlatform)49)
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F50")]
	[Address(RVA = "0xA5D826", Offset = "0xA5D826", VA = "0xA5D826")]
	private void BLMMHBCFINE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F51")]
	[Address(RVA = "0xA5DDF8", Offset = "0xA5DDF8", VA = "0xA5DDF8")]
	private void HJLLNGFFEOC()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F52")]
	[Address(RVA = "0xA5E3CA", Offset = "0xA5E3CA", VA = "0xA5E3CA")]
	private void BCIIBLKDIDD()
	{
		int targetFrameRate = 0;
		int vSyncCount = QualitySettings.vSyncCount;
		Application.targetFrameRate = targetFrameRate;
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == (RuntimePlatform)6 || Application.platform == (RuntimePlatform)36)
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F53")]
	[Address(RVA = "0xA5E4A6", Offset = "0xA5E4A6", VA = "0xA5E4A6")]
	private void JLJCGMHOJPN()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F54")]
	[Address(RVA = "0xA5EA78", Offset = "0xA5EA78", VA = "0xA5EA78")]
	private void HAOKMLOIBKA()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F55")]
	[Address(RVA = "0xA5F25A", Offset = "0xA5F25A", VA = "0xA5F25A")]
	private void CPLJKLHEAMM()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F56")]
	[Address(RVA = "0xA5F82C", Offset = "0xA5F82C", VA = "0xA5F82C")]
	private void OFDEMIINHOJ()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F57")]
	[Address(RVA = "0xA58A6D", Offset = "0xA58A6D", VA = "0xA58A6D")]
	private void AMOKPILENJK()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00d8;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		num11++;
		int num12 = 0;
		num12++;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num16 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num17 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num18 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num19 = 0;
			bool flag6 = default;
			if (flag6)
			{
			}
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num19 == 0)
				{
				}
				int num21 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num19 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num23 = 0;
			if ((object)this == null)
			{
			}
			int num24 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00d8;
		IL_00d8:
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
	}

	[Token(Token = "0x6003F58")]
	[Address(RVA = "0xA5F8F6", Offset = "0xA5F8F6", VA = "0xA5F8F6")]
	private void Awake()
	{
		int targetFrameRate = 0;
		if (QualitySettings.vSyncCount > 0)
		{
			Application.targetFrameRate = targetFrameRate;
		}
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F59")]
	[Address(RVA = "0xA5F9D1", Offset = "0xA5F9D1", VA = "0xA5F9D1")]
	private void MEFMHABMBHD()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F5A")]
	[Address(RVA = "0xA601B3", Offset = "0xA601B3", VA = "0xA601B3")]
	private void JBNGFCEFAME()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F5B")]
	[Address(RVA = "0xA60785", Offset = "0xA60785", VA = "0xA60785")]
	private void ELAJIPGPDBH()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F5C")]
	[Address(RVA = "0xA6084F", Offset = "0xA6084F", VA = "0xA6084F")]
	private void EBMPODBBPKM()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F5D")]
	[Address(RVA = "0xA48024", Offset = "0xA48024", VA = "0xA48024")]
	private void HCJMBKOELGN()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00e0;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			Transform transform = default;
			if (flag6)
			{
				if (num17 == 0)
				{
				}
				int num18 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num19 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num23 = 0;
			if ((object)this == null)
			{
			}
			int num24 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00e0;
		IL_00e0:
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
	}

	[Token(Token = "0x6003F5E")]
	[Address(RVA = "0xA4ED73", Offset = "0xA4ED73", VA = "0xA4ED73")]
	private void GPLOMHKIAEH()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00c6;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			if (flag6)
			{
			}
			int num18 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num19 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num20 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num21 = 0;
			if ((object)this == null)
			{
			}
			int num22 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00c6;
		IL_00c6:
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
	}

	[Token(Token = "0x6003F5F")]
	[Address(RVA = "0xA49B72", Offset = "0xA49B72", VA = "0xA49B72")]
	private void GFMOCINGCKP()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00d3;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num8 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
		}
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		bool flag3 = default;
		if (flag3)
		{
			Camera main = Camera.main;
			int num17 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag4 = default;
			if (flag4)
			{
				int num18 = 0;
				bool flag5 = default;
				if (!flag5)
				{
				}
			}
		}
		int num19 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
			}
			int num21 = 0;
			bool flag8 = default;
			if (flag8)
			{
				if (num20 == 0)
				{
				}
				int num22 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num20 == 0)
				{
				}
				int num23 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num24 = 0;
			if ((object)this == null)
			{
			}
			int num25 = 0;
			if ((object)this != null)
			{
			}
		}
		goto IL_00d3;
		IL_00d3:
		int num26 = 0;
		int num27 = 0;
		int num28 = 0;
	}

	[Token(Token = "0x6003F60")]
	[Address(RVA = "0xA60919", Offset = "0xA60919", VA = "0xA60919")]
	private void IGINCFMEFFA()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F61")]
	[Address(RVA = "0xA610FB", Offset = "0xA610FB", VA = "0xA610FB")]
	private void KELDHBDJOCP()
	{
		int targetFrameRate = 0;
		if (QualitySettings.vSyncCount > 0)
		{
			Application.targetFrameRate = targetFrameRate;
		}
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == (RuntimePlatform)(-57))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F62")]
	[Address(RVA = "0xA611D6", Offset = "0xA611D6", VA = "0xA611D6")]
	private void KAKPFLNFHBN()
	{
		int targetFrameRate = 0;
		if (QualitySettings.vSyncCount > 0)
		{
			Application.targetFrameRate = targetFrameRate;
		}
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == (RuntimePlatform)6 || Application.platform == RuntimePlatform.WiiU)
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F63")]
	[Address(RVA = "0xA612B1", Offset = "0xA612B1", VA = "0xA612B1")]
	private void NGFKNJPIJCO()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F64")]
	[Address(RVA = "0xA6137B", Offset = "0xA6137B", VA = "0xA6137B")]
	private void AMNBMJAODLA()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00d8;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		num11++;
		int num12 = 0;
		num12++;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num16 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num17 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num18 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num19 = 0;
			bool flag6 = default;
			if (flag6)
			{
			}
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num19 == 0)
				{
				}
				int num21 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num19 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num23 = 0;
			if ((object)this == null)
			{
			}
			int num24 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00d8;
		IL_00d8:
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
	}

	[Token(Token = "0x6003F65")]
	[Address(RVA = "0xA623B4", Offset = "0xA623B4", VA = "0xA623B4")]
	private void NEGBMGNBAGE()
	{
		int targetFrameRate = 0;
		if (QualitySettings.vSyncCount > 0)
		{
			Application.targetFrameRate = targetFrameRate;
		}
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == (RuntimePlatform)6 || Application.platform == (RuntimePlatform)(-33))
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F66")]
	[Address(RVA = "0xA6248F", Offset = "0xA6248F", VA = "0xA6248F")]
	private void CHPCLACFAII()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F67")]
	[Address(RVA = "0xA5A06F", Offset = "0xA5A06F", VA = "0xA5A06F")]
	private void OFABGBKFBDC()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00c6;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			if (flag6)
			{
			}
			int num18 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num19 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num20 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num21 = 0;
			if ((object)this == null)
			{
			}
			int num22 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00c6;
		IL_00c6:
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
	}

	[Token(Token = "0x6003F68")]
	[Address(RVA = "0xA62C71", Offset = "0xA62C71", VA = "0xA62C71")]
	private void MPAAIOBOEBD()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0035;
			}
			num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		goto IL_0035;
		IL_0035:
		if ((object)this == null)
		{
		}
		int num5 = 0;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		if (72 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		float deltaTime = Time.deltaTime;
		if ((object)this == null)
		{
		}
		if ((object)this != null)
		{
		}
	}

	[Token(Token = "0x6003F69")]
	[Address(RVA = "0xA63453", Offset = "0xA63453", VA = "0xA63453")]
	private void NDMDHPPIEKF()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F6A")]
	[Address(RVA = "0xA6351D", Offset = "0xA6351D", VA = "0xA6351D")]
	public CameraController()
	{
		int num = 0;
		Vector3 zero = Vector3.zero;
	}

	[Token(Token = "0x6003F6B")]
	[Address(RVA = "0xA635DC", Offset = "0xA635DC", VA = "0xA635DC")]
	private void KKDIOCABCBL()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00e0;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			Transform transform = default;
			if (flag6)
			{
				if (num17 == 0)
				{
				}
				int num18 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num19 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num23 = 0;
			if ((object)this == null)
			{
			}
			int num24 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00e0;
		IL_00e0:
		int num25 = 0;
		int num26 = 0;
		num26++;
		int num27 = 0;
		num27++;
		int num28 = 0;
		int num29 = 0;
	}

	[Token(Token = "0x6003F6C")]
	[Address(RVA = "0xA64700", Offset = "0xA64700", VA = "0xA64700")]
	private void AENNPJDMOJG()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}

	[Token(Token = "0x6003F6D")]
	[Address(RVA = "0xA647CA", Offset = "0xA647CA", VA = "0xA647CA")]
	private void ADNEDPDKHGH()
	{
		int targetFrameRate = 0;
		if (QualitySettings.vSyncCount > 0)
		{
			Application.targetFrameRate = targetFrameRate;
		}
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.OSXWebPlayer || Application.platform == (RuntimePlatform)41)
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F6E")]
	[Address(RVA = "0xA50588", Offset = "0xA50588", VA = "0xA50588")]
	private void AHOKMDIFGMN()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00f2;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		num11++;
		int num12 = 0;
		num12++;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num16 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num17 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num18 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num19 = 0;
			bool flag6 = default;
			Transform transform = default;
			if (flag6)
			{
				if (num19 == 0)
				{
				}
				int num20 = 0;
				if ((object)transform == null)
				{
				}
				if (num19 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num22 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num19 == 0)
				{
				}
				int num23 = 0;
				if ((object)transform == null)
				{
				}
				if (num19 == 0)
				{
				}
				int num24 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num25 = 0;
			if ((object)this == null)
			{
			}
			int num26 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00f2;
		IL_00f2:
		int num27 = 0;
		int num28 = 0;
		int num29 = 0;
	}

	[Token(Token = "0x6003F6F")]
	[Address(RVA = "0xA53635", Offset = "0xA53635", VA = "0xA53635")]
	private void BEOCPPEHHBJ()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00ce;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num8 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num9 = 0;
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		bool flag3 = default;
		if (flag3)
		{
			Camera main = Camera.main;
			int num15 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag4 = default;
			if (flag4)
			{
				int num16 = 0;
				bool flag5 = default;
				if (!flag5)
				{
				}
			}
		}
		int num17 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num18 = 0;
			bool flag7 = default;
			if (flag7)
			{
			}
			int num19 = 0;
			bool flag8 = default;
			if (flag8)
			{
				if (num18 == 0)
				{
				}
				int num20 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num18 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num22 = 0;
			if ((object)this == null)
			{
			}
			int num23 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00ce;
		IL_00ce:
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
	}

	[Token(Token = "0x6003F70")]
	[Address(RVA = "0xA648A6", Offset = "0xA648A6", VA = "0xA648A6")]
	private void HMBPPBMEENK()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00ce;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num8 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num9 = 0;
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		bool flag3 = default;
		if (flag3)
		{
			Camera main = Camera.main;
			int num15 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag4 = default;
			if (flag4)
			{
				int num16 = 0;
				bool flag5 = default;
				if (!flag5)
				{
				}
			}
		}
		int num17 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num18 = 0;
			bool flag7 = default;
			if (flag7)
			{
			}
			int num19 = 0;
			bool flag8 = default;
			if (flag8)
			{
				if (num18 == 0)
				{
				}
				int num20 = 0;
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				if (num18 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num22 = 0;
			if ((object)this == null)
			{
			}
			int num23 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00ce;
		IL_00ce:
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
	}

	[Token(Token = "0x6003F71")]
	[Address(RVA = "0xA658D7", Offset = "0xA658D7", VA = "0xA658D7")]
	private void OHNIKFINOOM()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num4 = 0;
			float deltaTime = Time.deltaTime;
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6003F72")]
	[Address(RVA = "0xA65EA9", Offset = "0xA65EA9", VA = "0xA65EA9")]
	private void HIDDOKIKNEE()
	{
		int targetFrameRate = 0;
		int vSyncCount = QualitySettings.vSyncCount;
		Application.targetFrameRate = targetFrameRate;
		Application.targetFrameRate = targetFrameRate;
		int num = 0;
		if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.PS4)
		{
			Input.simulateMouseWithTouches = false;
		}
	}

	[Token(Token = "0x6003F73")]
	[Address(RVA = "0xA51C76", Offset = "0xA51C76", VA = "0xA51C76")]
	private void NMOLBMGEHHO()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00e0;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			Transform transform = default;
			if (flag6)
			{
				if (num17 == 0)
				{
				}
				int num18 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num19 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num23 = 0;
			if ((object)this == null)
			{
			}
			int num24 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00e0;
		IL_00e0:
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
	}

	[Token(Token = "0x6003F74")]
	[Address(RVA = "0xA5C05B", Offset = "0xA5C05B", VA = "0xA5C05B")]
	private void MMNJCDHLAJI()
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		int touchCount = Input.touchCount;
		if (!Input.GetKey(KeyCode.None))
		{
			int num4 = 0;
			if (!Input.GetKey(KeyCode.None))
			{
				goto IL_00e0;
			}
		}
		int num5 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num6 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			int num8 = 0;
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Camera main = Camera.main;
			int num14 = 0;
			Vector3 mousePosition = Input.mousePosition;
			if ((object)main == null)
			{
			}
			bool flag3 = default;
			if (flag3)
			{
				int num15 = 0;
				bool flag4 = default;
				if (!flag4)
				{
				}
			}
		}
		int num16 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num17 = 0;
			bool flag6 = default;
			Transform transform = default;
			if (flag6)
			{
				if (num17 == 0)
				{
				}
				int num18 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num19 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num20 = 0;
			bool flag7 = default;
			if (flag7)
			{
				if (num17 == 0)
				{
				}
				int num21 = 0;
				if ((object)transform == null)
				{
				}
				if (num17 == 0)
				{
				}
				int num22 = 0;
				if ((object)transform != null)
				{
				}
			}
			int num23 = 0;
			if ((object)this == null)
			{
			}
			int num24 = 0;
			if (104 != 0)
			{
			}
		}
		goto IL_00e0;
		IL_00e0:
		int num25 = 0;
		int num26 = 0;
		num26++;
		int num27 = 0;
		num27++;
		int num28 = 0;
		int num29 = 0;
	}

	[Token(Token = "0x6003F75")]
	[Address(RVA = "0xA65F85", Offset = "0xA65F85", VA = "0xA65F85")]
	private void ADHENJCHILP()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
		}
	}
}
