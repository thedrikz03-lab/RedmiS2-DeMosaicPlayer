using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace SimpleFileBrowser;

[Token(Token = "0x2000186")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
public class RecycledListView : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000E29")]
	public RectTransform viewportTransform;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E2A")]
	public RectTransform contentTransform;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000E2B")]
	private float itemHeight;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E2C")]
	private float _1OverItemHeight;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000E2D")]
	private float viewportHeight;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E2E")]
	private Dictionary<int, ListItem> items;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000E2F")]
	private Stack<ListItem> pooledItems;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E30")]
	private IListViewAdapter adapter;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000E31")]
	private int currentTopIndex;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E32")]
	private int currentBottomIndex;

	[Token(Token = "0x6003D9E")]
	[Address(RVA = "0x9501F1", Offset = "0x9501F1", VA = "0x9501F1")]
	public RecycledListView()
	{
		int num = 0;
	}

	[Token(Token = "0x6003D9F")]
	[Address(RVA = "0x95029A", Offset = "0x95029A", VA = "0x95029A")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003DA0")]
	[Address(RVA = "0x9503C8", Offset = "0x9503C8", VA = "0x9503C8")]
	public void SetAdapter(IListViewAdapter adapter)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6003DA1")]
	[Address(RVA = "0x9504AA", Offset = "0x9504AA", VA = "0x9504AA")]
	public void UpdateList()
	{
		int num = 0;
		int num2 = 0;
		num2++;
		int num3 = 0;
		float num4 = Mathf.Max(0f, 0f);
		if (num2 == 0)
		{
		}
		if ((object)this == null)
		{
		}
		int num5 = 0;
	}

	[Token(Token = "0x6003DA2")]
	[Address(RVA = "0x94FA25", Offset = "0x94FA25", VA = "0x94FA25")]
	public void OnViewportDimensionsChanged()
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6003DA3")]
	[Address(RVA = "0x95068A", Offset = "0x95068A", VA = "0x95068A")]
	private void UpdateItemsInTheList(bool updateAllVisibleItems = false)
	{
		int num = 0;
		num++;
		if ((object)this == null)
		{
		}
		int num2 = 0;
		if (num2 == 0)
		{
		}
		int num3 = 0;
		num3++;
		if (num3 == -1)
		{
			return;
		}
		if (num3 > num3)
		{
			if (num3 == 0)
			{
			}
			if (num3 != 0)
			{
				int num4 = 0;
				num4++;
			}
		}
		num3++;
		while (num3 <= num2)
		{
		}
		if (-1 > num3)
		{
			num3++;
			while (num3 <= -1)
			{
			}
			while (-1 <= -1)
			{
			}
			while (-1 <= -1)
			{
			}
		}
		if (-1 == 0)
		{
		}
	}

	[Token(Token = "0x6003DA4")]
	[Address(RVA = "0x950AB4", Offset = "0x950AB4", VA = "0x950AB4")]
	private void CreateItemsBetweenIndices(int topIndex, int bottomIndex)
	{
	}

	[Token(Token = "0x6003DA5")]
	[Address(RVA = "0x950D49", Offset = "0x950D49", VA = "0x950D49")]
	private void CreateItemAtIndex(int index)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003DA6")]
	[Address(RVA = "0x950AF1", Offset = "0x950AF1", VA = "0x950AF1")]
	private void DestroyItemsBetweenIndices(int topIndex, int bottomIndex)
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6003DA7")]
	[Address(RVA = "0x950BFA", Offset = "0x950BFA", VA = "0x950BFA")]
	private void UpdateItemContentsBetweenIndices(int topIndex, int bottomIndex)
	{
		int num = 0;
		num++;
	}
}
