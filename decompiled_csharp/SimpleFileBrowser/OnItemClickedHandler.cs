using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace SimpleFileBrowser;

[StructLayout((LayoutKind)3, Size = 4)]
[Token(Token = "0x2000183")]
public delegate void OnItemClickedHandler(ListItem item);
