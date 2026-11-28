using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SimpleFileBrowser;

[Token(Token = "0x2000181")]
public class FileBrowserMovement : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000E1C")]
	[SerializeField]
	private Canvas canvas;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E1D")]
	private RectTransform canvasTR;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000E1E")]
	private Camera canvasCam;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E1F")]
	[SerializeField]
	private RectTransform window;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000E20")]
	[SerializeField]
	private FileBrowser fileBrowser;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E21")]
	[SerializeField]
	private RecycledListView listView;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000E22")]
	private Vector2 initialTouchPos;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000E23")]
	private Vector2 initialAnchoredPos;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000E24")]
	private Vector2 initialSizeDelta;

	[Token(Token = "0x6003D83")]
	[Address(RVA = "0x94ED68", Offset = "0x94ED68", VA = "0x94ED68")]
	public FileBrowserMovement()
	{
		int num = 0;
		Vector2 zero = Vector2.zero;
	}

	[Token(Token = "0x6003D84")]
	[Address(RVA = "0x94EDF5", Offset = "0x94EDF5", VA = "0x94EDF5")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003D85")]
	[Address(RVA = "0x94EE5D", Offset = "0x94EE5D", VA = "0x94EE5D")]
	public void OnDragStarted(BaseEventData data)
	{
		int num = 0;
		int num2 = 0;
		Camera camera = default;
		if ((object)camera != null)
		{
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003D86")]
	[Address(RVA = "0x94EFDD", Offset = "0x94EFDD", VA = "0x94EFDD")]
	public void OnDrag(BaseEventData data)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		Vector2 vector2 = default;
		Vector2 vector3 = default;
		Vector2 vector = vector2 - vector3;
		if (num4 != 0)
		{
		}
	}

	[Token(Token = "0x6003D87")]
	[Address(RVA = "0x94F29E", Offset = "0x94F29E", VA = "0x94F29E")]
	public void OnResizeStarted(BaseEventData data)
	{
		//IL_0007: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		Vector2 vector = default;
		if (vector != (Vector2)(object)0)
		{
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003D88")]
	[Address(RVA = "0x94F490", Offset = "0x94F490", VA = "0x94F490")]
	public void OnResize(BaseEventData data)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector2 vector2 = default;
		Vector2 vector3 = default;
		Vector2 vector = vector2 - vector3;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		if (num6 == 0)
		{
		}
		if (num6 == 0)
		{
		}
		if (num6 != 0)
		{
		}
	}
}
