using Cpp2IlInjected;

namespace SimpleFileBrowser;

[Token(Token = "0x2000184")]
public interface IListViewAdapter
{
	[Token(Token = "0x17000453")]
	OnItemClickedHandler OnItemClicked
	{
		[Token(Token = "0x6003D91")]
		[Address(Slot = "0")]
		get;
		[Token(Token = "0x6003D92")]
		[Address(Slot = "1")]
		set;
	}

	[Token(Token = "0x17000454")]
	int Count
	{
		[Token(Token = "0x6003D93")]
		[Address(Slot = "2")]
		get;
	}

	[Token(Token = "0x17000455")]
	float ItemHeight
	{
		[Token(Token = "0x6003D94")]
		[Address(Slot = "3")]
		get;
	}

	[Token(Token = "0x6003D95")]
	[Address(Slot = "4")]
	ListItem CreateItem();

	[Token(Token = "0x6003D96")]
	[Address(Slot = "5")]
	void SetItemContent(ListItem item);
}
