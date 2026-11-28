using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using MaterialUI;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;

[Token(Token = "0x200015E")]
public class Manager : MonoBehaviour
{
	[Token(Token = "0x4000C95")]
	public static bool isVideoResized;

	[Token(Token = "0x4000C96")]
	private static readonly Vector3 IEBHANJBPOD;

	[Token(Token = "0x4000C97")]
	private static readonly Color PDCIPHDJPIM;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000C98")]
	private IntPtr EHHBMIPNFKH;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C99")]
	public EventSystem eventSystem;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C9A")]
	public RawImage image;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C9B")]
	public Reporter reporter;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000C9C")]
	public AxisController axis;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C9D")]
	private int BLJNCMIPMEK;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000C9E")]
	private int KNCOMEFFGNA;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C9F")]
	private bool MDEABOHHHCF;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000CA0")]
	private float CKKNHBMFDOK;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CA1")]
	private float LIMJCFJBDEA;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000CA2")]
	private float LIBMLDNOBNJ;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000CA3")]
	private string LMMOJIJFAFD;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000CA4")]
	private string MFBLDHAGBOP;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000CA5")]
	private string KAMMGCHFLLE;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000CA6")]
	private string PNBHJJOMBKF;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000CA7")]
	private float ENNNPOLADGM;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000CA8")]
	private int JCILCFOGOEO;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000CA9")]
	private float JOBOLCIHJBO;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000CAA")]
	private int JFKODNBEGFM;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CAB")]
	private bool FIJADAEEAOH;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000CAC")]
	private int HLGBLCLHOGC;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000CAD")]
	private float NPPCECIDMJB;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000CAE")]
	private float DCINHKNKIEM;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000CAF")]
	private float DGHPLIANFCH;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000CB0")]
	private float OMHIENMEEMI;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000CB1")]
	private int OGPGCAIJHFH;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000CB2")]
	private EachData OOGAEEPPKDK;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000CB3")]
	private string LGPDEEALMOA;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000CB4")]
	private int HFCGCOIGKEK;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000CB5")]
	private Texture MBDAELLFJOG;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000CB6")]
	private int AIAIJBINMLA;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000CB7")]
	private int JMJBBKLECPC;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000CB8")]
	private int CBLNDNDCGGL;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000CB9")]
	private bool EAIPCAEEBCC;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000CBA")]
	private ulong BLIMFACAGJK;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000CBB")]
	private float JKIEBEALFKE;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000CBC")]
	private float AFNAHIBBCKJ;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000CBD")]
	private float MBGEJEOLECN;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000CBE")]
	private bool LKGDBFBLPAH;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000CBF")]
	private GameObject KAACOIBGCFO;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000CC0")]
	private float EHIIAMOCFEP;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000CC1")]
	private bool EFKHIJFBLPJ;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000CC2")]
	private float FHNAFDKDMNJ;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000CC3")]
	private bool CCJBLBMNMDG;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000CC4")]
	public SortedDictionary<float, GameObject> markers;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000CC5")]
	private ulong PBKNFOKCBFL;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x4000CC6")]
	private ulong MJCCCNNFMGI;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000CC7")]
	private float FDFJJHBDPGA;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000CC8")]
	private float GICMIGECKOJ;

	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x4000CC9")]
	private Vector3 MBCBPGOJHIA;

	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000CCA")]
	private float JMCMBKDIDHJ;

	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x4000CCB")]
	private Color NJJEGDNNCCM;

	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x4000CCC")]
	private bool HHPBIMOAELF;

	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000CCD")]
	private float GGJCGKPNOAP;

	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x4000CCE")]
	private float MDDKIJFHIBN;

	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000CCF")]
	private float CKHLOPNGFFA;

	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x4000CD0")]
	private Vector3 BMILJOIHOJO;

	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000CD1")]
	private bool LEMGEKHNELP;

	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x4000CD2")]
	private int GMLEKPAMFOE;

	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000CD3")]
	private int GEFEDHPPJLD;

	[FieldOffset(Offset = "0x124")]
	[Token(Token = "0x4000CD4")]
	private int PONDGKLCBBD;

	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000CD5")]
	private int AAJIFLPEMJN;

	[FieldOffset(Offset = "0x12C")]
	[Token(Token = "0x4000CD6")]
	private float DBEMCBOEPMN;

	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000CD7")]
	private float DBDJBLHBPKG;

	[FieldOffset(Offset = "0x134")]
	[Token(Token = "0x4000CD8")]
	private float AMAGGAKDDDJ;

	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000CD9")]
	private bool DAADMOHIBJG;

	[FieldOffset(Offset = "0x139")]
	[Token(Token = "0x4000CDA")]
	private bool BDFMIBHNCEI;

	[FieldOffset(Offset = "0x13A")]
	[Token(Token = "0x4000CDB")]
	private bool MKEIFBLEBLP;

	[FieldOffset(Offset = "0x13C")]
	[Token(Token = "0x4000CDC")]
	private int LIBAOKPCJBM;

	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000CDD")]
	private int GJPKALEPAMH;

	[FieldOffset(Offset = "0x144")]
	[Token(Token = "0x4000CDE")]
	private float COBJBONLFEG;

	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000CDF")]
	private float JDICOJNLNLA;

	[FieldOffset(Offset = "0x14C")]
	[Token(Token = "0x4000CE0")]
	private float IKHEJKCMKAD;

	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000CE1")]
	private float CMCHIIPJKLC;

	[FieldOffset(Offset = "0x154")]
	[Token(Token = "0x4000CE2")]
	private int OGDDCJCDEON;

	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x4000CE3")]
	private int LJJMIILDHEA;

	[FieldOffset(Offset = "0x15C")]
	[Token(Token = "0x4000CE4")]
	private float PKMJPBOALGA;

	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000CE5")]
	private int EIHECJPJLLN;

	[FieldOffset(Offset = "0x164")]
	[Token(Token = "0x4000CE6")]
	private float GBGHFNLKAHK;

	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000CE7")]
	private int AKHJLGPNACA;

	[FieldOffset(Offset = "0x16C")]
	[Token(Token = "0x4000CE8")]
	private float BLCFDJGGOJD;

	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x4000CE9")]
	private float PIPBNIJNNID;

	[FieldOffset(Offset = "0x174")]
	[Token(Token = "0x4000CEA")]
	private float HHOENGJBKFF;

	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x4000CEB")]
	private int FGIHDPGKAJG;

	[FieldOffset(Offset = "0x17C")]
	[Token(Token = "0x4000CEC")]
	private bool MEMGBDCIKAE;

	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000CED")]
	private int OOBBBEKJBHM;

	[FieldOffset(Offset = "0x184")]
	[Token(Token = "0x4000CEE")]
	private GameObject OFPKFMPEONK;

	[FieldOffset(Offset = "0x188")]
	[Token(Token = "0x4000CEF")]
	private string LHHEMGBPELB;

	[FieldOffset(Offset = "0x18C")]
	[Token(Token = "0x4000CF0")]
	private string PIBDIBEBFGI;

	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x4000CF1")]
	private int EBFJPHJPPFA;

	[FieldOffset(Offset = "0x194")]
	[Token(Token = "0x4000CF2")]
	private float AHKHPJMPMEH;

	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x4000CF3")]
	[SerializeField]
	private GameObject[] actObjs;

	[FieldOffset(Offset = "0x19C")]
	[Token(Token = "0x4000CF4")]
	[SerializeField]
	private GameObject[] deactObjs;

	[FieldOffset(Offset = "0x1A0")]
	[Token(Token = "0x4000CF5")]
	[SerializeField]
	private GameObject[] vrWidgets;

	[FieldOffset(Offset = "0x1A4")]
	[Token(Token = "0x4000CF6")]
	[SerializeField]
	private Slider[] sliders;

	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x4000CF7")]
	[SerializeField]
	private GameObject m_canvas;

	[FieldOffset(Offset = "0x1AC")]
	[Token(Token = "0x4000CF8")]
	[SerializeField]
	private GameObject m_canvasVR;

	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000CF9")]
	[SerializeField]
	private GameObject m_toolBar;

	[FieldOffset(Offset = "0x1B4")]
	[Token(Token = "0x4000CFA")]
	[SerializeField]
	private GameObject helpRoot;

	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x4000CFB")]
	[SerializeField]
	private GameObject helpCursor;

	[FieldOffset(Offset = "0x1BC")]
	[Token(Token = "0x4000CFC")]
	[SerializeField]
	private TextMeshProUGUI helpTxt;

	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x4000CFD")]
	[SerializeField]
	private GameObject manual;

	[FieldOffset(Offset = "0x1C4")]
	[Token(Token = "0x4000CFE")]
	[SerializeField]
	private GameObject infoRoot;

	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x4000CFF")]
	[SerializeField]
	private TextMeshProUGUI[] infoTxts;

	[FieldOffset(Offset = "0x1CC")]
	[Token(Token = "0x4000D00")]
	[SerializeField]
	private GameObject title;

	[FieldOffset(Offset = "0x1D0")]
	[Token(Token = "0x4000D01")]
	[SerializeField]
	private Toggle m_ToggleSS;

	[FieldOffset(Offset = "0x1D4")]
	[Token(Token = "0x4000D02")]
	[SerializeField]
	private Toggle m_ToggleSV;

	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x4000D03")]
	[SerializeField]
	private Toggle m_ToggleSB;

	[FieldOffset(Offset = "0x1DC")]
	[Token(Token = "0x4000D04")]
	[SerializeField]
	private Toggle m_ToggleF;

	[FieldOffset(Offset = "0x1E0")]
	[Token(Token = "0x4000D05")]
	[SerializeField]
	private Toggle m_ToggleE;

	[FieldOffset(Offset = "0x1E4")]
	[Token(Token = "0x4000D06")]
	[SerializeField]
	private Toggle m_ToggleT;

	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x4000D07")]
	[SerializeField]
	private Toggle m_ToggleI;

	[FieldOffset(Offset = "0x1EC")]
	[Token(Token = "0x4000D08")]
	[SerializeField]
	private Toggle m_ToggleH;

	[FieldOffset(Offset = "0x1F0")]
	[Token(Token = "0x4000D09")]
	[SerializeField]
	private Toggle m_ToggleC;

	[FieldOffset(Offset = "0x1F4")]
	[Token(Token = "0x4000D0A")]
	[SerializeField]
	private Toggle m_ToggleDetail;

	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x4000D0B")]
	[SerializeField]
	private Toggle m_ToggleHoriz;

	[FieldOffset(Offset = "0x1FC")]
	[Token(Token = "0x4000D0C")]
	[SerializeField]
	private Toggle m_ToggleEqui;

	[FieldOffset(Offset = "0x200")]
	[Token(Token = "0x4000D0D")]
	[SerializeField]
	private Transform m_spuitTF;

	[FieldOffset(Offset = "0x204")]
	[Token(Token = "0x4000D0E")]
	[SerializeField]
	private Slider m_SliderWarpT;

	[FieldOffset(Offset = "0x208")]
	[Token(Token = "0x4000D0F")]
	[SerializeField]
	private Slider m_SliderWarpB;

	[FieldOffset(Offset = "0x20C")]
	[Token(Token = "0x4000D10")]
	[SerializeField]
	private Slider m_SliderWarp;

	[FieldOffset(Offset = "0x210")]
	[Token(Token = "0x4000D11")]
	[SerializeField]
	private Slider m_SliderFoV;

	[FieldOffset(Offset = "0x214")]
	[Token(Token = "0x4000D12")]
	[SerializeField]
	private Image m_ImageNoVr;

	[FieldOffset(Offset = "0x218")]
	[Token(Token = "0x4000D13")]
	[SerializeField]
	private Image m_ImageTbVr;

	[FieldOffset(Offset = "0x21C")]
	[Token(Token = "0x4000D14")]
	[SerializeField]
	private Image m_ImageLrVr;

	[FieldOffset(Offset = "0x220")]
	[Token(Token = "0x4000D15")]
	[SerializeField]
	private Image m_ImageLrVr2;

	[FieldOffset(Offset = "0x224")]
	[Token(Token = "0x4000D16")]
	[SerializeField]
	private Toggle m_ToggleFlip;

	[FieldOffset(Offset = "0x228")]
	[Token(Token = "0x4000D17")]
	[SerializeField]
	private Slider m_SliderGamma;

	[FieldOffset(Offset = "0x22C")]
	[Token(Token = "0x4000D18")]
	[SerializeField]
	private Slider m_SliderContrast;

	[FieldOffset(Offset = "0x230")]
	[Token(Token = "0x4000D19")]
	[SerializeField]
	private Slider m_SliderSaturate;

	[FieldOffset(Offset = "0x234")]
	[Token(Token = "0x4000D1A")]
	[SerializeField]
	private Slider m_SliderSharpen;

	[FieldOffset(Offset = "0x238")]
	[Token(Token = "0x4000D1B")]
	[SerializeField]
	private Slider m_SliderRed;

	[FieldOffset(Offset = "0x23C")]
	[Token(Token = "0x4000D1C")]
	[SerializeField]
	private Slider m_SliderGreen;

	[FieldOffset(Offset = "0x240")]
	[Token(Token = "0x4000D1D")]
	[SerializeField]
	private Slider m_SliderBlue;

	[FieldOffset(Offset = "0x244")]
	[Token(Token = "0x4000D1E")]
	[SerializeField]
	private Slider m_SliderE;

	[FieldOffset(Offset = "0x248")]
	[Token(Token = "0x4000D1F")]
	[SerializeField]
	private Slider m_SliderG;

	[FieldOffset(Offset = "0x24C")]
	[Token(Token = "0x4000D20")]
	[SerializeField]
	private Slider m_SliderF;

	[FieldOffset(Offset = "0x250")]
	[Token(Token = "0x4000D21")]
	[SerializeField]
	private Slider m_SliderP;

	[FieldOffset(Offset = "0x254")]
	[Token(Token = "0x4000D22")]
	[SerializeField]
	private Slider m_SliderB;

	[FieldOffset(Offset = "0x258")]
	[Token(Token = "0x4000D23")]
	[SerializeField]
	private Slider m_SliderS;

	[FieldOffset(Offset = "0x25C")]
	[Token(Token = "0x4000D24")]
	[SerializeField]
	private MaterialDropdown m_PulldownA;

	[FieldOffset(Offset = "0x260")]
	[Token(Token = "0x4000D25")]
	[SerializeField]
	private MaterialButton m_ButtonM;

	[FieldOffset(Offset = "0x264")]
	[Token(Token = "0x4000D26")]
	[SerializeField]
	private MaterialButton m_ButtonP;

	[FieldOffset(Offset = "0x268")]
	[Token(Token = "0x4000D27")]
	[SerializeField]
	private Effect effect;

	[FieldOffset(Offset = "0x26C")]
	[Token(Token = "0x4000D28")]
	[SerializeField]
	private GameObject m_RootUpper;

	[FieldOffset(Offset = "0x270")]
	[Token(Token = "0x4000D29")]
	[SerializeField]
	private GameObject m_RootOption;

	[FieldOffset(Offset = "0x274")]
	[Token(Token = "0x4000D2A")]
	[SerializeField]
	private GameObject m_RootControl;

	[FieldOffset(Offset = "0x278")]
	[Token(Token = "0x4000D2B")]
	[SerializeField]
	private Toggle m_ToggleP;

	[FieldOffset(Offset = "0x27C")]
	[Token(Token = "0x4000D2C")]
	[SerializeField]
	private GameObject popObj;

	[FieldOffset(Offset = "0x280")]
	[Token(Token = "0x4000D2D")]
	[SerializeField]
	private Slider m_SliderT;

	[FieldOffset(Offset = "0x284")]
	[Token(Token = "0x4000D2E")]
	[SerializeField]
	private Slider m_SliderV;

	[FieldOffset(Offset = "0x288")]
	[Token(Token = "0x4000D2F")]
	[SerializeField]
	private GameObject m_PanelO;

	[FieldOffset(Offset = "0x28C")]
	[Token(Token = "0x4000D30")]
	[SerializeField]
	private GameObject m_Control;

	[FieldOffset(Offset = "0x290")]
	[Token(Token = "0x4000D31")]
	[SerializeField]
	private TextMeshProUGUI notice;

	[FieldOffset(Offset = "0x294")]
	[Token(Token = "0x4000D32")]
	[SerializeField]
	private GameObject cover;

	[FieldOffset(Offset = "0x298")]
	[Token(Token = "0x4000D33")]
	[SerializeField]
	private RectTransform loopHead;

	[FieldOffset(Offset = "0x29C")]
	[Token(Token = "0x4000D34")]
	[SerializeField]
	private RectTransform loopTail;

	[FieldOffset(Offset = "0x2A0")]
	[Token(Token = "0x4000D35")]
	[SerializeField]
	private RectTransform seekHandle;

	[FieldOffset(Offset = "0x2A4")]
	[Token(Token = "0x4000D36")]
	[SerializeField]
	private TMP_InputField[] inputFields;

	[FieldOffset(Offset = "0x2A8")]
	[Token(Token = "0x4000D37")]
	[SerializeField]
	private GameObject m_AssignPanel;

	[FieldOffset(Offset = "0x2AC")]
	[Token(Token = "0x4000D38")]
	[SerializeField]
	private GameObject m_KeyPanel;

	[FieldOffset(Offset = "0x2B0")]
	[Token(Token = "0x4000D39")]
	[SerializeField]
	private GameObject m_OrgMarker;

	[FieldOffset(Offset = "0x2B4")]
	[Token(Token = "0x4000D3A")]
	[SerializeField]
	private MaterialButton m_ButtonE;

	[FieldOffset(Offset = "0x2B8")]
	[Token(Token = "0x4000D3B")]
	[SerializeField]
	private MaterialButton m_ButtonE1;

	[FieldOffset(Offset = "0x2BC")]
	[Token(Token = "0x4000D3C")]
	[SerializeField]
	private MaterialButton m_ButtonE2;

	[FieldOffset(Offset = "0x2C0")]
	[Token(Token = "0x4000D3D")]
	[SerializeField]
	private MaterialButton m_ButtonF;

	[FieldOffset(Offset = "0x2C4")]
	[Token(Token = "0x4000D3E")]
	[SerializeField]
	private MaterialButton m_ButtonS;

	[FieldOffset(Offset = "0x2C8")]
	[Token(Token = "0x4000D3F")]
	[SerializeField]
	private MaterialButton m_ButtonH;

	[FieldOffset(Offset = "0x2CC")]
	[Token(Token = "0x4000D40")]
	[SerializeField]
	private MaterialButton m_ButtonR;

	[FieldOffset(Offset = "0x2D0")]
	[Token(Token = "0x4000D41")]
	[SerializeField]
	private MaterialButton m_ButtonAd;

	[FieldOffset(Offset = "0x2D4")]
	[Token(Token = "0x4000D42")]
	[SerializeField]
	private TextMeshProUGUI m_PointTxt;

	[FieldOffset(Offset = "0x2D8")]
	[Token(Token = "0x4000D43")]
	[SerializeField]
	private GameObject m_cancel;

	[FieldOffset(Offset = "0x2DC")]
	[Token(Token = "0x4000D44")]
	[SerializeField]
	private GameObject m_navigation;

	[FieldOffset(Offset = "0x2E0")]
	[Token(Token = "0x4000D45")]
	[SerializeField]
	private RectTransform m_toolRTF;

	[FieldOffset(Offset = "0x2E4")]
	[Token(Token = "0x4000D46")]
	[SerializeField]
	private RectTransform m_seekRTF;

	[FieldOffset(Offset = "0x2E8")]
	[Token(Token = "0x4000D47")]
	[SerializeField]
	private TextMeshProUGUI m_swipeTxt;

	[FieldOffset(Offset = "0x2EC")]
	[Token(Token = "0x4000D48")]
	public AvproVideoPlayer avp;

	[FieldOffset(Offset = "0x2F0")]
	[Token(Token = "0x4000D49")]
	public UniversalPlayer ump;

	[FieldOffset(Offset = "0x2F4")]
	[Token(Token = "0x4000D4A")]
	private Player MFJJIEIOIJH;

	[FieldOffset(Offset = "0x2F8")]
	[Token(Token = "0x4000D4B")]
	private int LFFOBGEGIEK;

	[Token(Token = "0x6003691")]
	[Address(RVA = "0x804DEA", Offset = "0x804DEA", VA = "0x804DEA")]
	public void OnWinRatioChanged(float JBCGNMHDCPI)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.NGHMEKKILCK((string)0, 0);
	}

	[Token(Token = "0x6003692")]
	[Address(RVA = "0x804E75", Offset = "0x804E75", VA = "0x804E75")]
	public string GetAndroidExternalStoragePath()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003693")]
	[Address(RVA = "0x805077", Offset = "0x805077", VA = "0x805077")]
	public void OnNavigationPushed()
	{
		//IL_0015: Expected Obj, but got I4
		int num = 0;
		bool fullScreen = Screen.fullScreen;
		Screen.fullScreen = (byte)num != 0;
		BHOHBCCAIAD.FEAKFCCJNPG((string)num, fullScreen);
	}

	[Token(Token = "0x6003694")]
	[Address(RVA = "0x7FAC47", Offset = "0x7FAC47", VA = "0x7FAC47")]
	public void OnInterstitialClosed()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num2 = Mathf.RoundToInt(0f);
	}

	[Token(Token = "0x6003695")]
	[Address(RVA = "0x805107", Offset = "0x805107", VA = "0x805107")]
	public void OnCompactPushed(bool MGBCCJNJGNL)
	{
		//IL_000b: Expected I4, but got F4
		//IL_000b: Expected Obj, but got I4
		BHOHBCCAIAD.FEAKFCCJNPG((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x6003696")]
	[Address(RVA = "0x8058F4", Offset = "0x8058F4", VA = "0x8058F4")]
	private void AFENIGFIIOB(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x6003697")]
	[Address(RVA = "0x8058F5", Offset = "0x8058F5", VA = "0x8058F5")]
	private bool NHMGEIEIBDG(GameObject CMEJJCLDNDF)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			int num2 = 0;
		}
		bool result = default;
		return result;
	}

	[Token(Token = "0x6003698")]
	[Address(RVA = "0x805A8F", Offset = "0x805A8F", VA = "0x805A8F")]
	public void JDEIAPAFKDF(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x6003699")]
	[Address(RVA = "0x805B1D", Offset = "0x805B1D", VA = "0x805B1D")]
	public void OnDecoderPushed(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.FEAKFCCJNPG((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x600369A")]
	[Address(RVA = "0x805BA3", Offset = "0x805BA3", VA = "0x805BA3")]
	private void JONJLHODNEA(float GOENDDDEOII, bool KNHPKIPOAGA = true)
	{
		int num = 0;
		int num2 = 0;
		num2++;
		bool flag = default;
		bool isEditor = default;
		if (flag && !flag)
		{
			int num3 = 0;
			isEditor = Application.isEditor;
		}
		int num4 = 0;
		int num5 = Mathf.RoundToInt(0f);
		int num6 = 0;
		if (isEditor)
		{
			if (num5 == 0)
			{
			}
			if (num5 == 0)
			{
			}
			if (num5 == 0)
			{
			}
			if (num5 != 0)
			{
			}
		}
		int num7 = 0;
		int num8 = 0;
		int num9 = Mathf.RoundToInt(0f);
		int num10 = 0;
		if (!isEditor)
		{
		}
		Color white = Color.white;
	}

	[Token(Token = "0x600369B")]
	[Address(RVA = "0x80607E", Offset = "0x80607E", VA = "0x80607E")]
	public void OnAdPushed()
	{
		if (JHCOOMBHEGL.IGODBBAENJJ == null)
		{
		}
		bool flag = default;
		if (!flag)
		{
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (JHCOOMBHEGL.IGODBBAENJJ != null)
			{
			}
		}
	}

	[Token(Token = "0x600369C")]
	[Address(RVA = "0x8061D3", Offset = "0x8061D3", VA = "0x8061D3")]
	public void OnAviPushed(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.FEAKFCCJNPG((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x600369D")]
	[Address(RVA = "0x7FA238", Offset = "0x7FA238", VA = "0x7FA238")]
	public void OnBannerFailed()
	{
	}

	[Token(Token = "0x600369E")]
	[Address(RVA = "0x806259", Offset = "0x806259", VA = "0x806259")]
	public void OnFastPushed(bool MGBCCJNJGNL)
	{
		//IL_0015: Expected I4, but got I8
		//IL_0015: Expected Obj, but got I4
		int num = 0;
		num++;
		int num2 = (QualitySettings.vSyncCount = 0);
		ulong num4 = default;
		BHOHBCCAIAD.FEAKFCCJNPG((string)num2, (byte)num4 != 0);
	}

	[Token(Token = "0x600369F")]
	[Address(RVA = "0x7FA503", Offset = "0x7FA503", VA = "0x7FA503")]
	public void HBFBOOOOFAL()
	{
	}

	[Token(Token = "0x60036A0")]
	[Address(RVA = "0x8062F3", Offset = "0x8062F3", VA = "0x8062F3")]
	public void OnHelpPushed(bool MGBCCJNJGNL)
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x60036A1")]
	[Address(RVA = "0x8063C9", Offset = "0x8063C9", VA = "0x8063C9")]
	private void OnApplicationPause(bool MGBCCJNJGNL)
	{
		int num = 0;
		if (!Application.isEditor)
		{
			int num2 = 0;
			num2++;
		}
	}

	[Token(Token = "0x60036A2")]
	[Address(RVA = "0x80664D", Offset = "0x80664D", VA = "0x80664D")]
	private void HJJGCEFLBED(Slider LPGKJCFHAOM, float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x60036A3")]
	[Address(RVA = "0x806405", Offset = "0x806405", VA = "0x806405")]
	private void KLEJMICOLEI(bool APIHINIJDBI, bool CLNJKDKECFG = false)
	{
		int num = 0;
		string text = default;
		if (text == null)
		{
		}
		if (text == null)
		{
		}
		if (num == 0)
		{
		}
		int num2 = 0;
		if (num2 != 0 || num2 != 0)
		{
			int num3 = 0;
			BHOHBCCAIAD.KDONCMFBEBN();
		}
	}

	[Token(Token = "0x60036A4")]
	[Address(RVA = "0x80669F", Offset = "0x80669F", VA = "0x80669F")]
	public void OnSaturateChanged(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x60036A5")]
	[Address(RVA = "0x806710", Offset = "0x806710", VA = "0x806710")]
	public void OnSwipeBrightPushed(bool MGBCCJNJGNL)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x60036A6")]
	[Address(RVA = "0x80682E", Offset = "0x80682E", VA = "0x80682E")]
	public void OnFlipPushed(bool MGBCCJNJGNL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036A7")]
	[Address(RVA = "0x806961", Offset = "0x806961", VA = "0x806961")]
	public void AdjustResolution(bool GFNABOPLPNK, float HBFALAECHCL = 0.01f, int KOBMOIOKFFB = 1)
	{
		if (KOBMOIOKFFB == 0)
		{
		}
		Texture texture = default;
		if ((object)texture == null)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		Texture texture2 = default;
		if ((object)texture2 == null)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		bool flag = default;
		if (!flag || !GFNABOPLPNK)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		int num = 0;
		int num2 = num2 + 3;
		if (num <= 9)
		{
			int num3 = 0;
			int width = Screen.width;
			int height = Screen.height;
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (GFNABOPLPNK)
			{
			}
		}
	}

	[Token(Token = "0x60036A8")]
	[Address(RVA = "0x806C50", Offset = "0x806C50", VA = "0x806C50")]
	public void OnUpPushed()
	{
		int num = 0;
		float num2 = Mathf.Min(0f, 0f);
	}

	[Token(Token = "0x60036A9")]
	[Address(RVA = "0x807195", Offset = "0x807195", VA = "0x807195")]
	private void GCEIHGHPFLI()
	{
	}

	[Token(Token = "0x60036AA")]
	[Address(RVA = "0x8071EB", Offset = "0x8071EB", VA = "0x8071EB")]
	public void OnWarpBChanged(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x60036AB")]
	[Address(RVA = "0x80725C", Offset = "0x80725C", VA = "0x80725C")]
	[DebuggerHidden]
	private IEnumerator NLKBKCBJAJJ(Vector3 GEDBALCEOAC, Vector3 BNIKICAKCNE)
	{
		int num = 0;
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036AC")]
	[Address(RVA = "0x80734F", Offset = "0x80734F", VA = "0x80734F")]
	public void MIEDLELCDIP()
	{
	}

	[Token(Token = "0x60036AD")]
	[Address(RVA = "0x8079C8", Offset = "0x8079C8", VA = "0x8079C8")]
	public void OnMkvPushed(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.FEAKFCCJNPG((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x60036AE")]
	[Address(RVA = "0x807A4E", Offset = "0x807A4E", VA = "0x807A4E")]
	public void OnDetailPushed(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x60036AF")]
	[Address(RVA = "0x807ADC", Offset = "0x807ADC", VA = "0x807ADC")]
	public void OnMp4Pushed(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.FEAKFCCJNPG((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x60036B0")]
	[Address(RVA = "0x807B62", Offset = "0x807B62", VA = "0x807B62")]
	private void BLFNKFCIKBH(float ELGFCOMFINC)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036B1")]
	[Address(RVA = "0x80844B", Offset = "0x80844B", VA = "0x80844B")]
	public void BNACDILHAAG()
	{
	}

	[Token(Token = "0x60036B2")]
	[Address(RVA = "0x80845A", Offset = "0x80845A", VA = "0x80845A")]
	public void FPCMLGJEIBI(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.MNHMPKOBKJM((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x60036B3")]
	[Address(RVA = "0x7FA379", Offset = "0x7FA379", VA = "0x7FA379")]
	public void OnRewardClosed()
	{
	}

	[Token(Token = "0x60036B4")]
	[Address(RVA = "0x8084E0", Offset = "0x8084E0", VA = "0x8084E0")]
	private void KMOOJLLFPOD()
	{
		int num = 0;
		SortedDictionary<, >.ValueCollection valueCollection = default;
		if (valueCollection == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		if (num3 != 0)
		{
			int num4 = 0;
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 != 0)
		{
		}
	}

	[Token(Token = "0x60036B5")]
	[Address(RVA = "0x808722", Offset = "0x808722", VA = "0x808722")]
	public void OnFiltChanged()
	{
	}

	[Token(Token = "0x60036B6")]
	[Address(RVA = "0x8087CE", Offset = "0x8087CE", VA = "0x8087CE")]
	public void OnHorizPushed(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x60036B7")]
	[Address(RVA = "0x80885C", Offset = "0x80885C", VA = "0x80885C")]
	public void OnAddPushed()
	{
		int num = 0;
		int num2 = 0;
		Color white = Color.white;
		int num3 = 0;
		Color red = Color.red;
		if (num2 != 0)
		{
		}
	}

	[Token(Token = "0x60036B8")]
	[Address(RVA = "0x808D3A", Offset = "0x808D3A", VA = "0x808D3A")]
	public void OLKBGNFGFHF(bool MGBCCJNJGNL)
	{
		//IL_0015: Expected Obj, but got I4
		int num = 0;
		num++;
		int num2 = (QualitySettings.vSyncCount = 0);
		BHOHBCCAIAD.HKHDKKAKMAL((string)num2, (byte)num != 0);
	}

	[Token(Token = "0x60036B9")]
	[Address(RVA = "0x808BB0", Offset = "0x808BB0", VA = "0x808BB0")]
	private int PKMDHOCLFPK(float EJLBENMGNOG)
	{
		int num = 0;
		SortedDictionary<, >.KeyCollection keyCollection = default;
		if (keyCollection == null)
		{
		}
		int num2 = 0;
		num2++;
		num2++;
		int num3 = 0;
		return 0;
	}

	[Token(Token = "0x60036BA")]
	[Address(RVA = "0x809230", Offset = "0x809230", VA = "0x809230")]
	public void UnfocusWidget(GameObject GBOMIIOACLH)
	{
		int num = 0;
	}

	[Token(Token = "0x60036BB")]
	[Address(RVA = "0x809309", Offset = "0x809309", VA = "0x809309")]
	[DebuggerHidden]
	private IEnumerator MBBMEJLFBMC(float EJLBENMGNOG)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036BC")]
	[Address(RVA = "0x80939D", Offset = "0x80939D", VA = "0x80939D")]
	public void OnPrevPushed()
	{
		int num = 0;
		SortedDictionary<, >.KeyCollection keyCollection = default;
		if (keyCollection == null)
		{
		}
		int num2 = 0;
		num2++;
		if (false)
		{
			int num3 = 0;
		}
		if (num2 == 11)
		{
			int num4 = 0;
			if (keyCollection == null)
			{
			}
			Color white = Color.white;
		}
	}

	[Token(Token = "0x60036BD")]
	[Address(RVA = "0x80963E", Offset = "0x80963E", VA = "0x80963E")]
	private void PEBIDMBLPAP()
	{
		bool flag = default;
		if (flag && !flag)
		{
		}
	}

	[Token(Token = "0x60036BE")]
	[Address(RVA = "0x807FE9", Offset = "0x807FE9", VA = "0x807FE9")]
	private void MIGFPONMFND(ulong AMGHAEKEONJ)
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
	}

	[Token(Token = "0x60036BF")]
	[Address(RVA = "0x809B49", Offset = "0x809B49", VA = "0x809B49")]
	public void OnSpuitPushed()
	{
		//IL_003d: Expected Obj, but got I4
		//IL_006f: Expected Obj, but got I4
		int num = 0;
		if (num == 0)
		{
		}
		if (num != 0 && num == 0)
		{
			int num2 = 0;
		}
		int num3 = 0;
		int num4 = 0;
		Resolution currentResolution = Screen.currentResolution;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		Resolution currentResolution2 = Screen.currentResolution;
		int num10 = 0;
		int num11 = 0;
		Debug.Log(0);
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int width = Screen.width;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		int height = Screen.height;
		int num20 = 0;
		int num21 = 0;
		Debug.Log(0);
		Color white = Color.white;
	}

	[Token(Token = "0x60036C0")]
	[Address(RVA = "0x80A120", Offset = "0x80A120", VA = "0x80A120")]
	public void OnGammaChanged(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x60036C1")]
	[Address(RVA = "0x80A191", Offset = "0x80A191", VA = "0x80A191")]
	public void LIMFFIJKCOH()
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x60036C2")]
	[Address(RVA = "0x80A26A", Offset = "0x80A26A", VA = "0x80A26A")]
	private IEnumerator BLPKCPNALKN()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036C3")]
	[Address(RVA = "0x80A2DD", Offset = "0x80A2DD", VA = "0x80A2DD")]
	static Manager()
	{
		int num = 0;
	}

	[Token(Token = "0x60036C4")]
	[Address(RVA = "0x80A39E", Offset = "0x80A39E", VA = "0x80A39E")]
	private void KMHLMPMOADM(GameObject CMEJJCLDNDF, bool MGBCCJNJGNL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036C5")]
	[Address(RVA = "0x80A63F", Offset = "0x80A63F", VA = "0x80A63F")]
	public void IJINAMCJIIN()
	{
	}

	[Token(Token = "0x60036C6")]
	[Address(RVA = "0x80B408", Offset = "0x80B408", VA = "0x80B408")]
	public void GJOKEGBDFII()
	{
		int num = 0;
		float num2 = Mathf.Min(0f, 0f);
	}

	[Token(Token = "0x60036C7")]
	[Address(RVA = "0x80B4DE", Offset = "0x80B4DE", VA = "0x80B4DE")]
	public void NCPJGNLCLLB(bool MGBCCJNJGNL)
	{
		int num = 0;
		if ((object)D.P != null)
		{
		}
	}

	[Token(Token = "0x60036C8")]
	[Address(RVA = "0x80B5CA", Offset = "0x80B5CA", VA = "0x80B5CA")]
	[DebuggerHidden]
	private IEnumerator IJGIIKPPIBA()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036C9")]
	[Address(RVA = "0x80B63D", Offset = "0x80B63D", VA = "0x80B63D")]
	private void FEBCHBADJDK(float MAIDBEMGIAB, bool CLNJKDKECFG = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036CA")]
	[Address(RVA = "0x80C0D0", Offset = "0x80C0D0", VA = "0x80C0D0")]
	public void PPLLNKNDPPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036CB")]
	[Address(RVA = "0x80C331", Offset = "0x80C331", VA = "0x80C331")]
	[RuntimeInitializeOnLoadMethod]
	private static void OnRuntimeMethodLoad()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		int num = ((XRSettings.enabled = false) ? 1 : 0);
		XRSettings.LoadDeviceByName((string)num);
		QualitySettings.vSyncCount = num;
		Application.targetFrameRate = num;
		bool flag2 = BHOHBCCAIAD.OEPEJKOCMJM((string)num, MBHMACKAAKP: true);
		Screen.fullScreen = (byte)num != 0;
	}

	[Token(Token = "0x60036CC")]
	[Address(RVA = "0x80C3F5", Offset = "0x80C3F5", VA = "0x80C3F5")]
	private void MFPHIEOCKGA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			int num2 = 0;
			Vector3 one = Vector3.one;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Transform transform2 = default;
			if ((object)transform2 != null)
			{
			}
		}
	}

	[Token(Token = "0x60036CD")]
	[Address(RVA = "0x806D22", Offset = "0x806D22", VA = "0x806D22")]
	private void IOHJLKPDOLO(float GOENDDDEOII, bool KNHPKIPOAGA = true)
	{
		int num = 0;
		bool flag = default;
		bool isEditor = default;
		if (flag && !flag)
		{
			int num2 = 0;
			isEditor = Application.isEditor;
		}
		int num3 = 0;
		int num4 = Mathf.RoundToInt(0f);
		int num5 = 0;
		if (isEditor)
		{
			if (num4 == 0)
			{
			}
			if (num4 == 0)
			{
			}
			if (num4 == 0)
			{
			}
			if (num4 != 0)
			{
			}
		}
		int num6 = 0;
		int num7 = 0;
		int num8 = Mathf.RoundToInt(0f);
		int num9 = 0;
		if (!isEditor)
		{
		}
		Color white = Color.white;
	}

	[Token(Token = "0x60036CE")]
	[Address(RVA = "0x80C5D6", Offset = "0x80C5D6", VA = "0x80C5D6")]
	public void OnDefaultPushed()
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x60036CF")]
	[Address(RVA = "0x80CED4", Offset = "0x80CED4", VA = "0x80CED4")]
	[DebuggerHidden]
	private IEnumerator PCIJNFEJICN(string JMOLNPLKKEP, int BOLOAFGBLKB)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036D0")]
	[Address(RVA = "0x80CF74", Offset = "0x80CF74", VA = "0x80CF74")]
	public void OnBlueChanged(float JBCGNMHDCPI)
	{
		if (JFJEDABAIAA.BKONHCAPJKI())
		{
			int num = 0;
		}
	}

	[Token(Token = "0x60036D1")]
	[Address(RVA = "0x80D141", Offset = "0x80D141", VA = "0x80D141")]
	public void LMGNFIEPHEI(int AJIFONMJHBK)
	{
		int num = 0;
		bool fullScreen = Screen.fullScreen;
	}

	[Token(Token = "0x60036D2")]
	[Address(RVA = "0x80D1C9", Offset = "0x80D1C9", VA = "0x80D1C9")]
	private IEnumerator PLGFKPFOMID(bool LBKFOJPPNOO)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036D3")]
	[Address(RVA = "0x808DD8", Offset = "0x808DD8", VA = "0x808DD8")]
	private void ADFAIOIGIOI(float EJLBENMGNOG)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036D4")]
	[Address(RVA = "0x80D254", Offset = "0x80D254", VA = "0x80D254")]
	public void OnGridChanged()
	{
	}

	[Token(Token = "0x60036D5")]
	[Address(RVA = "0x80D323", Offset = "0x80D323", VA = "0x80D323")]
	private IEnumerator OLPHNNMGLMJ()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036D6")]
	[Address(RVA = "0x80D396", Offset = "0x80D396", VA = "0x80D396")]
	private string HCAGEFOKIFM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036D7")]
	[Address(RVA = "0x80D53E", Offset = "0x80D53E", VA = "0x80D53E")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036D8")]
	[Address(RVA = "0x80D975", Offset = "0x80D975", VA = "0x80D975")]
	public void OnPastePushed()
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x60036D9")]
	[Address(RVA = "0x80DA4E", Offset = "0x80DA4E", VA = "0x80DA4E")]
	public void OnSmoothPushed(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x60036DA")]
	[Address(RVA = "0x80DABA", Offset = "0x80DABA", VA = "0x80DABA")]
	private void PJOJODDDJIF(bool MGBCCJNJGNL)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 != null)
		{
		}
	}

	[Token(Token = "0x60036DB")]
	[Address(RVA = "0x80E3A8", Offset = "0x80E3A8", VA = "0x80E3A8")]
	private IEnumerator BDHLHBOKCNF(string GKMDBLOEOCE)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036DC")]
	[Address(RVA = "0x7FA497", Offset = "0x7FA497", VA = "0x7FA497")]
	public void LHNOKKIAPKM()
	{
	}

	[Token(Token = "0x60036DD")]
	[Address(RVA = "0x80E430", Offset = "0x80E430", VA = "0x80E430")]
	private void JHIFLFNABCL(GameObject CMEJJCLDNDF, int JADBLBPKNMI = 0)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036DE")]
	[Address(RVA = "0x80E79C", Offset = "0x80E79C", VA = "0x80E79C")]
	public void GKAPPPPKJKJ()
	{
		int num = 0;
		int num2 = 0;
		Color white = Color.white;
		int num3 = 0;
		Color red = Color.red;
		if (num2 != 0)
		{
		}
	}

	[Token(Token = "0x60036DF")]
	[Address(RVA = "0x80EA99", Offset = "0x80EA99", VA = "0x80EA99")]
	public void OnFilePushed()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (num == 0)
		{
			return;
		}
		if (num > 1)
		{
		}
		bool flag = default;
		if (flag)
		{
			JHCOOMBHEGL jHCOOMBHEGL = JHCOOMBHEGL.IGODBBAENJJ;
			if (jHCOOMBHEGL == null)
			{
			}
			bool flag2 = default;
			if (jHCOOMBHEGL.IOBFJCHAHMD != null && flag2)
			{
				int num2 = 0;
				float realtimeSinceStartup2 = Time.realtimeSinceStartup;
				if (JHCOOMBHEGL.IGODBBAENJJ != null)
				{
				}
			}
			int num3 = 0;
			NetworkReachability internetReachability = Application.internetReachability;
			if (internetReachability != NetworkReachability.NotReachable)
			{
				float realtimeSinceStartup3 = Time.realtimeSinceStartup;
				if (internetReachability > NetworkReachability.NotReachable)
				{
					if (internetReachability > NetworkReachability.NotReachable)
					{
					}
					int num4 = 0;
					Color white = Color.white;
				}
			}
		}
		int num5 = 0;
		Color white2 = Color.white;
	}

	[Token(Token = "0x60036E0")]
	[Address(RVA = "0x80EE44", Offset = "0x80EE44", VA = "0x80EE44")]
	public void OnCopyPushed()
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x60036E1")]
	[Address(RVA = "0x80EF49", Offset = "0x80EF49", VA = "0x80EF49")]
	private void GKDJGFCAKFI(string JMOLNPLKKEP, List<string> GNMFPALINOB)
	{
		//IL_0084: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		num3++;
		string[] array = default;
		if (array == null)
		{
		}
		int length = array.Length;
		if (num3 < length)
		{
			if (length <= num3)
			{
				int num4 = 0;
			}
			string text = array[num3];
			int num5 = 0;
			int num6 = 0;
			string[] array2 = default;
			if (array2 == null)
			{
			}
			if (num6 < (nint)GNMFPALINOB)
			{
				if ((nint)GNMFPALINOB <= num6)
				{
					int num7 = 0;
				}
				if (GNMFPALINOB == null)
				{
				}
				string text2 = default;
				if (text2 == null)
				{
				}
				bool flag = default;
				if (!flag)
				{
					if (text2 == null)
					{
					}
					bool flag2 = default;
					if (!flag2)
					{
						if (text2 == null)
						{
						}
						bool flag3 = default;
						if (!flag3)
						{
							if (text2 == null)
							{
							}
							num6++;
							bool flag4 = default;
							while (!flag4)
							{
							}
						}
					}
				}
			}
			if (num6 == 0)
			{
			}
			int num8 = 0;
		}
		List<>.Enumerator enumerator = default;
		if (enumerator != (List<>.Enumerator)(object)0)
		{
		}
		if (false)
		{
			int num9 = 0;
		}
	}

	[Token(Token = "0x60036E2")]
	[Address(RVA = "0x80F37A", Offset = "0x80F37A", VA = "0x80F37A")]
	public void OnGreenChanged(float JBCGNMHDCPI)
	{
		if (JFJEDABAIAA.BKONHCAPJKI())
		{
			int num = 0;
		}
	}

	[Token(Token = "0x60036E3")]
	[Address(RVA = "0x80F547", Offset = "0x80F547", VA = "0x80F547")]
	private void IGCIDOIPDDG(string ELDBMMDGMEL, float HIFDILDAMNE, int MIABDMNONLB, Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x60036E4")]
	[Address(RVA = "0x80C69B", Offset = "0x80C69B", VA = "0x80C69B")]
	private void OBPABDDBBAK()
	{
		bool flag = default;
		if (flag)
		{
		}
		Texture texture = default;
		if ((object)texture == null)
		{
		}
		if ((object)texture == null)
		{
		}
		if ((object)texture == null)
		{
		}
		if ((object)texture == null)
		{
		}
		int num = default;
		bool flag2 = num > 0;
		if (num == 0)
		{
		}
		if (!flag2)
		{
		}
		bool flag3 = default;
		flag2 = flag3;
		if (num == 0)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		bool flag4 = num <= 0;
		int num2 = 0;
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		int num3 = 0;
		if (!flag2)
		{
		}
		Color green = Color.green;
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		if (!flag2)
		{
		}
		int num4 = 0;
		if (num3 == 0)
		{
		}
		int num5 = default;
		if (num5 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		int num6 = 0;
		int num7 = default;
		num5 = num7;
		if (num3 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		int num8 = 0;
		int num9 = default;
		num5 = num9;
		if (num3 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		int num10 = 0;
		int num11 = default;
		num5 = num11;
		if (num3 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		if (num5 == 0)
		{
		}
		int num12 = 0;
		int num13 = default;
		num5 = num13;
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		int num14 = 0;
		if (num5 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		int num15 = 0;
		if (num5 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		if (num3 == 0)
		{
		}
		int num16 = 0;
		if (num5 != 0)
		{
		}
	}

	[Token(Token = "0x60036E5")]
	[Address(RVA = "0x80F683", Offset = "0x80F683", VA = "0x80F683")]
	public void LNDBHJMPCLA(GameObject EAFIKGABNBM)
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x60036E6")]
	[Address(RVA = "0x80F6EA", Offset = "0x80F6EA", VA = "0x80F6EA")]
	public void MPAAGFDIMGD(GameObject GBOMIIOACLH)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		if (num2 == 0)
		{
		}
		int num4 = 0;
		bool flag2 = default;
		if (flag2)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		int num5 = 0;
		bool flag3 = default;
		if (flag3)
		{
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		}
		int num6 = 0;
		bool flag4 = default;
		if (!flag4)
		{
			return;
		}
		string text = default;
		if (text == null)
		{
		}
		if ((nint)text <= 0)
		{
			return;
		}
		int num7 = 0;
		if (XRSettings.enabled)
		{
			return;
		}
		int num8 = 0;
		float realtimeSinceStartup3 = Time.realtimeSinceStartup;
		int num9 = 0;
		if (!Application.isEditor)
		{
			if (text == null)
			{
			}
			int num10 = 0;
			Color white = Color.white;
			string text2 = default;
			if (text2 == null)
			{
			}
			if (text2 == null)
			{
			}
			int num11 = 0;
		}
		int num12 = 0;
		float realtimeSinceStartup4 = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x60036E7")]
	[Address(RVA = "0x80FB2D", Offset = "0x80FB2D", VA = "0x80FB2D")]
	private void OnApplicationFocus(bool MGBCCJNJGNL)
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num2 = 0;
		if (!Application.isEditor)
		{
			int num3 = 0;
			bool flag = default;
			if (!flag)
			{
				int num4 = 0;
				bool flag2 = default;
				if (flag2)
				{
					int num5 = 0;
					int num6 = 0;
					if (XRSettings.enabled)
					{
					}
					int num7 = 0;
					FileBrowser.HideDialog();
					if (num5 == 0)
					{
					}
					bool flag3 = default;
					if (!flag3 || num5 == 0)
					{
					}
					int num8 = 0;
				}
			}
		}
		Coroutine coroutine = default;
		if ((nint)coroutine > 0)
		{
		}
		int num9 = 0;
		bool flag4 = default;
		if (flag4)
		{
		}
	}

	[Token(Token = "0x60036E8")]
	[Address(RVA = "0x810070", Offset = "0x810070", VA = "0x810070")]
	public void OnStereoPushed()
	{
		int num = 0;
	}

	[Token(Token = "0x60036E9")]
	[Address(RVA = "0x8100D0", Offset = "0x8100D0", VA = "0x8100D0")]
	private void FGALBHHBNHG(bool MGBCCJNJGNL)
	{
		int num = 0;
		if (Application.isEditor)
		{
		}
	}

	[Token(Token = "0x60036EA")]
	[Address(RVA = "0x81010B", Offset = "0x81010B", VA = "0x81010B")]
	public void LDCJCIKLGEN()
	{
	}

	[Token(Token = "0x60036EB")]
	[Address(RVA = "0x8101B7", Offset = "0x8101B7", VA = "0x8101B7")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036EC")]
	[Address(RVA = "0x80ED48", Offset = "0x80ED48", VA = "0x80ED48")]
	[DebuggerHidden]
	private IEnumerator DPDJJHMAPCM(bool NKOJKPAOBJD = false)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036ED")]
	[Address(RVA = "0x80DC27", Offset = "0x80DC27", VA = "0x80DC27")]
	private void CFGOCIGMOLO(GameObject BKCDPDLNEIC, bool IDPIJFCCHLM)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036EE")]
	[Address(RVA = "0x7FBD1A", Offset = "0x7FBD1A", VA = "0x7FBD1A")]
	public void BFGHLBLAJBJ()
	{
	}

	[Token(Token = "0x60036EF")]
	[Address(RVA = "0x8195EB", Offset = "0x8195EB", VA = "0x8195EB")]
	public void JJJCGDNOPNP(bool MGBCCJNJGNL)
	{
		int num = 0;
	}

	[Token(Token = "0x60036F0")]
	[Address(RVA = "0x8196CE", Offset = "0x8196CE", VA = "0x8196CE")]
	private IEnumerator HBBPNLODDKN(bool NKOJKPAOBJD = false)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036F1")]
	[Address(RVA = "0x819757", Offset = "0x819757", VA = "0x819757")]
	public void OnReportPushed()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x60036F2")]
	[Address(RVA = "0x8197F0", Offset = "0x8197F0", VA = "0x8197F0")]
	public void OnAspectSelected(int AJIFONMJHBK)
	{
		int num = 0;
		bool fullScreen = Screen.fullScreen;
	}

	[Token(Token = "0x60036F3")]
	[Address(RVA = "0x819878", Offset = "0x819878", VA = "0x819878")]
	public void KOKDMJIMNDM(bool MGBCCJNJGNL)
	{
		int num = 0;
	}

	[Token(Token = "0x60036F4")]
	[Address(RVA = "0x819948", Offset = "0x819948", VA = "0x819948")]
	public void PJJJEDJFPFO(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.MAEFCEODGPH((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x60036F5")]
	[Address(RVA = "0x80FEF8", Offset = "0x80FEF8", VA = "0x80FEF8")]
	private void KNLEOOOFPEB(int NNJMILDKGJA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x60036F6")]
	[Address(RVA = "0x8199CE", Offset = "0x8199CE", VA = "0x8199CE")]
	public void OnBlurChanged()
	{
	}

	[Token(Token = "0x60036F7")]
	[Address(RVA = "0x819A7A", Offset = "0x819A7A", VA = "0x819A7A")]
	public void GECPICOKGBN()
	{
		//IL_0015: Expected Obj, but got I4
		int num = 0;
		bool fullScreen = Screen.fullScreen;
		Screen.fullScreen = (byte)num != 0;
		BHOHBCCAIAD.FEAKFCCJNPG((string)num, fullScreen);
	}

	[Token(Token = "0x60036F8")]
	[Address(RVA = "0x819B0A", Offset = "0x819B0A", VA = "0x819B0A")]
	public byte[] ReadImageFile(string JMOLNPLKKEP)
	{
		int num;
		do
		{
			num = 0;
			int num2 = 0;
			num2++;
		}
		while (num == 0);
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60036F9")]
	[Address(RVA = "0x819CF2", Offset = "0x819CF2", VA = "0x819CF2")]
	public void OnWholePushed()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036FA")]
	[Address(RVA = "0x819E05", Offset = "0x819E05", VA = "0x819E05")]
	public void OnRemovePushed()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036FB")]
	[Address(RVA = "0x819FC7", Offset = "0x819FC7", VA = "0x819FC7")]
	public void MJBCLLCIFJN()
	{
	}

	[Token(Token = "0x60036FC")]
	[Address(RVA = "0x819FD6", Offset = "0x819FD6", VA = "0x819FD6")]
	private void BKOOPHKNFEG(float MAIDBEMGIAB, bool CLNJKDKECFG = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036FD")]
	[Address(RVA = "0x81A78F", Offset = "0x81A78F", VA = "0x81A78F")]
	public void HCJCAAEAAJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036FE")]
	[Address(RVA = "0x809738", Offset = "0x809738", VA = "0x809738")]
	private void EODCOGFLBLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60036FF")]
	[Address(RVA = "0x81A8A8", Offset = "0x81A8A8", VA = "0x81A8A8")]
	public void OnEndEditing()
	{
	}

	[Token(Token = "0x6003700")]
	[Address(RVA = "0x81A8B7", Offset = "0x81A8B7", VA = "0x81A8B7")]
	public void OnKeyPanelOpen(GameObject EAFIKGABNBM)
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6003701")]
	[Address(RVA = "0x81A91E", Offset = "0x81A91E", VA = "0x81A91E")]
	public void GGGJKLEPBJB()
	{
		//IL_0015: Expected Obj, but got I4
		int num = 0;
		bool fullScreen = Screen.fullScreen;
		Screen.fullScreen = (byte)num != 0;
		BHOHBCCAIAD.NEIHIIHDHMO((string)num, fullScreen);
	}

	[Token(Token = "0x6003702")]
	[Address(RVA = "0x81A9AE", Offset = "0x81A9AE", VA = "0x81A9AE")]
	public void OnSizeChanged(Text AEEJPAIPKNK)
	{
	}

	[Token(Token = "0x6003703")]
	[Address(RVA = "0x8194B8", Offset = "0x8194B8", VA = "0x8194B8")]
	private void LJPPDKODNEI(float HIFDILDAMNE)
	{
		int num = 0;
		Vector3 mousePosition = Input.mousePosition;
		int height = Screen.height;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		int height2 = Screen.height;
		height2 += height2;
	}

	[Token(Token = "0x6003704")]
	[Address(RVA = "0x81AA7D", Offset = "0x81AA7D", VA = "0x81AA7D")]
	public void OnRedChanged(float JBCGNMHDCPI)
	{
		if (JFJEDABAIAA.BKONHCAPJKI())
		{
			int num = 0;
		}
	}

	[Token(Token = "0x6003705")]
	[Address(RVA = "0x81AC4A", Offset = "0x81AC4A", VA = "0x81AC4A")]
	public void MAKMAOCBDHM(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x6003706")]
	[Address(RVA = "0x81ACD8", Offset = "0x81ACD8", VA = "0x81ACD8")]
	public void FFKEEFJOOOD(bool MGBCCJNJGNL)
	{
		int num = 0;
	}

	[Token(Token = "0x6003707")]
	[Address(RVA = "0x81ADA8", Offset = "0x81ADA8", VA = "0x81ADA8")]
	public void OnNextPushed()
	{
		//IL_000d: Invalid comparison between I4 and VT
		int num = 0;
		SortedDictionary<, >.KeyCollection keyCollection = default;
		if (keyCollection == null)
		{
		}
		int num2 = 0;
		SortedDictionary<, >.KeyCollection.Enumerator enumerator = default;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) < System.Runtime.CompilerServices.Unsafe.As<SortedDictionary<, >.KeyCollection.Enumerator, UIntPtr>(ref enumerator);
		num2 += (flag ? 1 : 0);
		int num3 = 0;
		if (num3 == 0)
		{
		}
		if (num3 != 0)
		{
			int num4 = 0;
		}
		int num5 = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x6003708")]
	[Address(RVA = "0x818711", Offset = "0x818711", VA = "0x818711")]
	private void INJNHIABFAJ()
	{
		//IL_005b: Expected I8, but got I4
		//IL_0089: Expected I8, but got I4
		bool flag = default;
		if (!flag)
		{
			int num = 0;
			if (!XRSettings.enabled)
			{
				goto IL_0030;
			}
		}
		int num2 = 0;
		float timeScale = Time.timeScale;
		float deltaTime = Time.deltaTime;
		bool flag2 = XRSettings.enabled;
		if (flag2 && (flag2 ? 1 : 0) > (false ? 1 : 0))
		{
			goto IL_0030;
		}
		goto IL_0037;
		IL_0030:
		int vSyncCount = QualitySettings.vSyncCount;
		goto IL_0037;
		IL_0037:
		int num3 = 0;
		if (XRSettings.enabled)
		{
			return;
		}
		int num4 = 0;
		long num5 = Mathf.RoundToInt(0f) * 1000;
		if (num2 != num5)
		{
			int vSyncCount2 = QualitySettings.vSyncCount;
			if (num2 == 0)
			{
			}
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			long num9 = Mathf.RoundToInt(0f) * 1000;
			num9 += num7;
		}
		string text = default;
		if (text == null)
		{
		}
		int num10 = 0;
		if (text == null)
		{
		}
		num10 += num10;
		int num12 = default;
		string text2 = default;
		if ((nint)text != num10)
		{
			int num11 = 0;
			if (text == null)
			{
			}
			num12 = 0;
			int num13 = 0;
			int num14 = 0;
			if (num12 == 0)
			{
			}
			if (text2 != null)
			{
			}
		}
		if (text2 == null)
		{
		}
		if (text2 == null)
		{
		}
		if (text2 == null)
		{
		}
		int num15 = default;
		if (num15 != 0)
		{
			if (text2 == null)
			{
			}
			int num16 = 0;
			if (text2 != null)
			{
			}
		}
		if (num12 == 0)
		{
		}
		if (text2 == null)
		{
		}
		int num17 = 0;
		if (text2 == null)
		{
		}
		int num18 = 0;
		if (num12 == 0)
		{
		}
		string text3 = default;
		if (text3 != null)
		{
		}
	}

	[Token(Token = "0x6003709")]
	[Address(RVA = "0x8185D3", Offset = "0x8185D3", VA = "0x8185D3")]
	private void HDHPKMNICHP(string ELDBMMDGMEL, float HIFDILDAMNE, int MIABDMNONLB, Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x600370A")]
	[Address(RVA = "0x81B057", Offset = "0x81B057", VA = "0x81B057")]
	public void GKAJOGLOPMJ(int AJIFONMJHBK)
	{
		int num = 0;
		bool fullScreen = Screen.fullScreen;
	}

	[Token(Token = "0x600370B")]
	[Address(RVA = "0x7FADA0", Offset = "0x7FADA0", VA = "0x7FADA0")]
	public void OnBannerOpened()
	{
		JHCOOMBHEGL jHCOOMBHEGL = JHCOOMBHEGL.IGODBBAENJJ;
		if (jHCOOMBHEGL == null)
		{
		}
		if (jHCOOMBHEGL.HFPHDFKKGOF != null)
		{
		}
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x600370C")]
	[Address(RVA = "0x81B0DF", Offset = "0x81B0DF", VA = "0x81B0DF")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600370D")]
	[Address(RVA = "0x81C5DA", Offset = "0x81C5DA", VA = "0x81C5DA")]
	public void IEJILHCALGD()
	{
		int num = 0;
		int num2 = 0;
		Color white = Color.white;
		int num3 = 0;
		Color red = Color.red;
		string text = default;
		if (text != null)
		{
		}
	}

	[Token(Token = "0x600370E")]
	[Address(RVA = "0x81C8D1", Offset = "0x81C8D1", VA = "0x81C8D1")]
	public void BBNFNMDLDNK(float JBCGNMHDCPI)
	{
		if (JFJEDABAIAA.BKONHCAPJKI())
		{
			int num = 0;
		}
	}

	[Token(Token = "0x600370F")]
	[Address(RVA = "0x80A669", Offset = "0x80A669", VA = "0x80A669")]
	public void Play(string JMOLNPLKKEP, bool HPGEJOHJODA = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003710")]
	[Address(RVA = "0x81CBDB", Offset = "0x81CBDB", VA = "0x81CBDB")]
	private static void HKBPBCACNAJ()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		int num = ((XRSettings.enabled = false) ? 1 : 0);
		XRSettings.LoadDeviceByName((string)num);
		QualitySettings.vSyncCount = num;
		Application.targetFrameRate = num;
		bool flag2 = BHOHBCCAIAD.GEKBBFGPHBO((string)num, (byte)num != 0);
		Screen.fullScreen = (byte)num != 0;
	}

	[Token(Token = "0x6003711")]
	[Address(RVA = "0x8060F9", Offset = "0x8060F9", VA = "0x8060F9")]
	private void NGGCKFDJEPO()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
		}
	}

	[Token(Token = "0x6003712")]
	[Address(RVA = "0x81CC9E", Offset = "0x81CC9E", VA = "0x81CC9E")]
	public void OnPaintChanged()
	{
	}

	[Token(Token = "0x6003713")]
	[Address(RVA = "0x81CC9F", Offset = "0x81CC9F", VA = "0x81CC9F")]
	public void KLOGHELJFPO(float JBCGNMHDCPI)
	{
		if (JFJEDABAIAA.BKONHCAPJKI())
		{
			int num = 0;
		}
	}

	[Token(Token = "0x6003714")]
	[Address(RVA = "0x7FB06F", Offset = "0x7FB06F", VA = "0x7FB06F")]
	public void JLLJNKDDMBL()
	{
		JHCOOMBHEGL jHCOOMBHEGL = JHCOOMBHEGL.IGODBBAENJJ;
		if (jHCOOMBHEGL == null)
		{
		}
		if (jHCOOMBHEGL.HFPHDFKKGOF != null)
		{
		}
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6003715")]
	[Address(RVA = "0x81CE6C", Offset = "0x81CE6C", VA = "0x81CE6C")]
	public void OnWmvPushed(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.FEAKFCCJNPG((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x6003716")]
	[Address(RVA = "0x81CEF2", Offset = "0x81CEF2", VA = "0x81CEF2")]
	public void OnEquiPushed(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x6003717")]
	[Address(RVA = "0x81CF80", Offset = "0x81CF80", VA = "0x81CF80")]
	public void LCGNIMPIMPN(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x6003718")]
	[Address(RVA = "0x81CFF1", Offset = "0x81CFF1", VA = "0x81CFF1")]
	private IEnumerator PBBOJHBGKJN(Vector3 GEDBALCEOAC, Vector3 BNIKICAKCNE)
	{
		int num = 0;
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003719")]
	[Address(RVA = "0x81D0E4", Offset = "0x81D0E4", VA = "0x81D0E4")]
	public void OnShotPushed()
	{
		int num = 0;
	}

	[Token(Token = "0x600371A")]
	[Address(RVA = "0x81D1A3", Offset = "0x81D1A3", VA = "0x81D1A3")]
	public void OnEdgeChanged()
	{
	}

	[Token(Token = "0x600371B")]
	[Address(RVA = "0x8073BA", Offset = "0x8073BA", VA = "0x8073BA")]
	private void ILDEJGHGLCN(bool MGBCCJNJGNL, bool OECCECPPGLD = true)
	{
		//IL_0057: Expected F4, but got I4
		//IL_0066: Expected Obj, but got I4
		bool flag = default;
		Transform transform = default;
		Transform transform2 = default;
		GameObject gameObject = default;
		int num4 = default;
		bool flag3 = default;
		int num8 = default;
		do
		{
			if (!flag)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			int num2 = 0;
			if ((object)transform == null)
			{
			}
			if ((object)transform2 == null)
			{
			}
			int num3 = 0;
			if ((object)gameObject == null)
			{
			}
			bool flag2 = (nint)gameObject > 0;
			XRSettings.enabled = false;
			if (flag2)
			{
				num4 = 0;
				InputTracking.Recenter();
				float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			}
			if (num4 == 0)
			{
			}
			if (flag3)
			{
				int num5 = 0;
				int num6 = Mathf.RoundToInt(OECCECPPGLD ? 1 : 0);
				int num7 = 0;
				num8 = 0;
				string text = string.Concat(MGBCCJNJGNL, this);
				Color white = Color.white;
				if (num8 != 0)
				{
				}
			}
			if (num8 == 0)
			{
			}
			if (num8 != 0)
			{
			}
		}
		while (num8 == 0);
		if (num8 == 0)
		{
		}
		if (num8 == 0)
		{
		}
		int num9 = 0;
		bool flag4 = XRSettings.enabled;
		if ((object)gameObject == null)
		{
		}
		int num10 = 0;
		int num11 = 0;
	}

	[Token(Token = "0x600371C")]
	[Address(RVA = "0x7FBA12", Offset = "0x7FBA12", VA = "0x7FBA12")]
	public void OnInterstitialFailed()
	{
	}

	[Token(Token = "0x600371D")]
	[Address(RVA = "0x81D394", Offset = "0x81D394", VA = "0x81D394")]
	public void CAGFDEBNOPB()
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x600371E")]
	[Address(RVA = "0x81D49A", Offset = "0x81D49A", VA = "0x81D49A")]
	public void FLCAEJPAIIC()
	{
		JHCOOMBHEGL jHCOOMBHEGL = JHCOOMBHEGL.HEOFKAOOBGE();
		if (jHCOOMBHEGL == null)
		{
		}
		if (jHCOOMBHEGL.HFPHDFKKGOF != null)
		{
		}
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x600371F")]
	[Address(RVA = "0x8096E6", Offset = "0x8096E6", VA = "0x8096E6")]
	private void IHEHANKEBCC(Slider LPGKJCFHAOM, float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x6003720")]
	[Address(RVA = "0x81D4F9", Offset = "0x81D4F9", VA = "0x81D4F9")]
	public void GOMFCCIGIJM(float JBCGNMHDCPI)
	{
		int num = 0;
		XRDevice.fovZoomFactor = 0f;
	}

	[Token(Token = "0x6003721")]
	[Address(RVA = "0x81D61B", Offset = "0x81D61B", VA = "0x81D61B")]
	public void OnWarpTChanged(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x6003722")]
	[Address(RVA = "0x80A0AD", Offset = "0x80A0AD", VA = "0x80A0AD")]
	[DebuggerHidden]
	private IEnumerator AECIMDHAOMB()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003723")]
	[Address(RVA = "0x81CA9E", Offset = "0x81CA9E", VA = "0x81CA9E")]
	public void OnVolumeChanged()
	{
		int num = 0;
	}

	[Token(Token = "0x6003724")]
	[Address(RVA = "0x818191", Offset = "0x818191", VA = "0x818191")]
	public void OnHelpPushed()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003725")]
	[Address(RVA = "0x81D68C", Offset = "0x81D68C", VA = "0x81D68C")]
	private string NCPLGOFJONF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003726")]
	[Address(RVA = "0x81D835", Offset = "0x81D835", VA = "0x81D835")]
	public void OnBgPushed(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x6003727")]
	[Address(RVA = "0x81D8C3", Offset = "0x81D8C3", VA = "0x81D8C3")]
	public void OnContrastChanged(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x6003728")]
	[Address(RVA = "0x81D934", Offset = "0x81D934", VA = "0x81D934")]
	public void OGKKBBKKMGK(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.MAEFCEODGPH((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x6003729")]
	[Address(RVA = "0x7FC7FB", Offset = "0x7FC7FB", VA = "0x7FC7FB")]
	public void IDFMPFILFNO()
	{
		int num = Math.Min(0, 0);
	}

	[Token(Token = "0x600372A")]
	[Address(RVA = "0x80D82E", Offset = "0x80D82E", VA = "0x80D82E")]
	public void OnSeekChanged()
	{
		int num = 0;
		float num2 = Mathf.Min(0f, 0f);
	}

	[Token(Token = "0x600372B")]
	[Address(RVA = "0x81D9BA", Offset = "0x81D9BA", VA = "0x81D9BA")]
	public void DOPLPPNJAAJ()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600372C")]
	[Address(RVA = "0x81DA1C", Offset = "0x81DA1C", VA = "0x81DA1C")]
	private void LFGEKLKGIKN()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			int num2 = 0;
			Vector3 one = Vector3.one;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Transform transform2 = default;
			if ((object)transform2 != null)
			{
			}
		}
	}

	[Token(Token = "0x600372D")]
	[Address(RVA = "0x81DBFD", Offset = "0x81DBFD", VA = "0x81DBFD")]
	public void OnWarpChanged(float JBCGNMHDCPI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600372E")]
	[Address(RVA = "0x80FE70", Offset = "0x80FE70", VA = "0x80FE70")]
	[DebuggerHidden]
	private IEnumerator PHCJIDHCDDD(string GKMDBLOEOCE)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600372F")]
	[Address(RVA = "0x81C46D", Offset = "0x81C46D", VA = "0x81C46D")]
	private void KKAAKKFKJAG(bool MGBCCJNJGNL)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 != null)
		{
		}
	}

	[Token(Token = "0x6003730")]
	[Address(RVA = "0x81DE1E", Offset = "0x81DE1E", VA = "0x81DE1E")]
	public void OnPausePushed(bool MGBCCJNJGNL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003731")]
	[Address(RVA = "0x819445", Offset = "0x819445", VA = "0x819445")]
	[DebuggerHidden]
	private IEnumerator CEGNGDIOPGO()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003732")]
	[Address(RVA = "0x81E17D", Offset = "0x81E17D", VA = "0x81E17D")]
	public void FocusWidget(GameObject GBOMIIOACLH)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		if (num2 == 0)
		{
		}
		int num4 = 0;
		bool flag2 = default;
		if (flag2)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
		int num5 = 0;
		bool flag3 = default;
		if (flag3)
		{
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		}
		int num6 = 0;
		bool flag4 = default;
		if (!flag4)
		{
			return;
		}
		string text = default;
		if (text == null)
		{
		}
		if ((nint)text <= 0)
		{
			return;
		}
		int num7 = 0;
		if (XRSettings.enabled)
		{
			return;
		}
		int num8 = 0;
		float realtimeSinceStartup3 = Time.realtimeSinceStartup;
		int num9 = 0;
		if (!Application.isEditor)
		{
			if (text == null)
			{
			}
			int num10 = 0;
			Color white = Color.white;
			string text2 = default;
			if (text2 == null)
			{
			}
			if (text2 != null)
			{
			}
		}
		int num11 = 0;
		float realtimeSinceStartup4 = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6003733")]
	[Address(RVA = "0x7FA89F", Offset = "0x7FA89F", VA = "0x7FA89F")]
	public void OnRewardFinished(int NNJMILDKGJA = 60)
	{
		int num = 0;
	}

	[Token(Token = "0x6003734")]
	[Address(RVA = "0x818F12", Offset = "0x818F12", VA = "0x818F12")]
	public void OnDivPushed(int DBHDLFBECFB)
	{
		int num = 0;
		Color gray = Color.gray;
		Color white = Color.white;
		int num2 = 0;
		if (num == 1)
		{
			Color white2 = Color.white;
		}
		Color gray2 = Color.gray;
		int num3 = 0;
		if (num == 2)
		{
			Color white3 = Color.white;
		}
		Color gray3 = Color.gray;
		int num4 = 0;
		if (num == 3)
		{
			Color white4 = Color.white;
		}
		Color gray4 = Color.gray;
		if (num == 0)
		{
		}
		int num5 = 0;
		if (num == 0)
		{
		}
		int num6 = 0;
		int num7 = 0;
		num7++;
		if (num == 0)
		{
		}
		bool flag = default;
		if (num7 < (flag ? 1 : 0))
		{
			while ((flag ? 1 : 0) > num7)
			{
			}
			int num8 = 0;
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		int num9 = 0;
		if (num == 0)
		{
		}
		if (num != 0)
		{
		}
	}

	[Token(Token = "0x6003735")]
	[Address(RVA = "0x80EDD1", Offset = "0x80EDD1", VA = "0x80EDD1")]
	[DebuggerHidden]
	private IEnumerator BJOGKNLOHMN()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003736")]
	[Address(RVA = "0x7FBC52", Offset = "0x7FBC52", VA = "0x7FBC52")]
	public void OnRewardFailed()
	{
		int num = Math.Min(0, 0);
	}

	[Token(Token = "0x6003737")]
	[Address(RVA = "0x81E5CA", Offset = "0x81E5CA", VA = "0x81E5CA")]
	public void OnPanelOpenClose(GameObject BKCDPDLNEIC)
	{
		int num = 0;
		string text = default;
		if (text == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003738")]
	[Address(RVA = "0x81E74A", Offset = "0x81E74A", VA = "0x81E74A")]
	public void OnEnglishPushed(bool MGBCCJNJGNL)
	{
		//IL_0007: Expected Obj, but got I4
		BHOHBCCAIAD.FEAKFCCJNPG((string)0, MGBCCJNJGNL: false);
	}

	[Token(Token = "0x6003739")]
	[Address(RVA = "0x81E7DD", Offset = "0x81E7DD", VA = "0x81E7DD")]
	public void OnToolPushed(bool MGBCCJNJGNL)
	{
		int num = 0;
	}

	[Token(Token = "0x600373A")]
	[Address(RVA = "0x81E8A9", Offset = "0x81E8A9", VA = "0x81E8A9")]
	public void FMBIDLDCABJ(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x600373B")]
	[Address(RVA = "0x81E91A", Offset = "0x81E91A", VA = "0x81E91A")]
	private int EJGPHNJOGHP(float EJLBENMGNOG)
	{
		int num = 0;
		SortedDictionary<, >.KeyCollection keyCollection = default;
		if (keyCollection == null)
		{
		}
		int num2 = 0;
		num2++;
		num2++;
		int num3 = 0;
		num3++;
		int num4 = 0;
		int num5 = 0;
		return num5 + 1;
	}

	[Token(Token = "0x600373C")]
	[Address(RVA = "0x805199", Offset = "0x805199", VA = "0x805199")]
	private void KNHIKKMOFEJ(float MAIDBEMGIAB, bool CLNJKDKECFG = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600373D")]
	[Address(RVA = "0x81EAA6", Offset = "0x81EAA6", VA = "0x81EAA6")]
	public Manager()
	{
		int num = 0;
		Color gray = Color.gray;
	}

	[Token(Token = "0x600373E")]
	[Address(RVA = "0x81D272", Offset = "0x81D272", VA = "0x81D272")]
	public void OnFovChanged(float JBCGNMHDCPI)
	{
		int num = 0;
		XRDevice.fovZoomFactor = 0f;
	}

	[Token(Token = "0x600373F")]
	[Address(RVA = "0x80BDE4", Offset = "0x80BDE4", VA = "0x80BDE4")]
	public void JDMLECEGAAO(bool GFNABOPLPNK, float HBFALAECHCL = 0.01f, int KOBMOIOKFFB = 1)
	{
		if (KOBMOIOKFFB == 0)
		{
		}
		Texture texture = default;
		if ((object)texture == null)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		Texture texture2 = default;
		if ((object)texture2 == null)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		bool flag = default;
		if (!flag || !GFNABOPLPNK)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		if (!GFNABOPLPNK)
		{
		}
		if (0 <= 9)
		{
			int num = 0;
			int width = Screen.width;
			int height = Screen.height;
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (!GFNABOPLPNK)
			{
			}
			if (GFNABOPLPNK)
			{
			}
		}
	}

	[Token(Token = "0x6003740")]
	[Address(RVA = "0x81EBF7", Offset = "0x81EBF7", VA = "0x81EBF7")]
	public string ANHJBJJNCOL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003741")]
	[Address(RVA = "0x81EDF9", Offset = "0x81EDF9", VA = "0x81EDF9")]
	public void OnSwipeVolumePushed(bool MGBCCJNJGNL)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6003742")]
	[Address(RVA = "0x81936F", Offset = "0x81936F", VA = "0x81936F")]
	public void OnDownPushed()
	{
		int num = 0;
		float num2 = Mathf.Max(0f, 0f);
	}

	[Token(Token = "0x6003743")]
	[Address(RVA = "0x81EF17", Offset = "0x81EF17", VA = "0x81EF17")]
	public void OnSwipeSeekPushed(bool MGBCCJNJGNL)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6003744")]
	[Address(RVA = "0x81EFF8", Offset = "0x81EFF8", VA = "0x81EFF8")]
	public void OnHeadPushed()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003745")]
	[Address(RVA = "0x81814B", Offset = "0x81814B", VA = "0x81814B")]
	private void HPKINPCPIEG()
	{
		int num = 0;
		num++;
		Application.runInBackground = false;
		Application.Quit();
	}

	[Token(Token = "0x6003746")]
	[Address(RVA = "0x81F25B", Offset = "0x81F25B", VA = "0x81F25B")]
	public void FKDAIHCKHJM()
	{
	}

	[Token(Token = "0x6003747")]
	[Address(RVA = "0x81F25C", Offset = "0x81F25C", VA = "0x81F25C")]
	public void OnInfoPushed(bool MGBCCJNJGNL)
	{
		int num = 0;
		if ((object)D.P != null)
		{
		}
	}

	[Token(Token = "0x6003748")]
	[Address(RVA = "0x81F348", Offset = "0x81F348", VA = "0x81F348")]
	public void OnResetPushed(GameObject BKCDPDLNEIC)
	{
	}

	[Token(Token = "0x6003749")]
	[Address(RVA = "0x81F4CA", Offset = "0x81F4CA", VA = "0x81F4CA")]
	public void PlayOther()
	{
	}

	[Token(Token = "0x600374A")]
	[Address(RVA = "0x81F4F4", Offset = "0x81F4F4", VA = "0x81F4F4")]
	public void OnStartEditing()
	{
	}

	[Token(Token = "0x600374B")]
	[Address(RVA = "0x81F503", Offset = "0x81F503", VA = "0x81F503")]
	public void OnTailPushed()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600374C")]
	[Address(RVA = "0x81F76A", Offset = "0x81F76A", VA = "0x81F76A")]
	private IEnumerator JLEMKPFHBFK()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600374D")]
	[Address(RVA = "0x81F7DD", Offset = "0x81F7DD", VA = "0x81F7DD")]
	public void BMNDJKMBOKC(bool MGBCCJNJGNL)
	{
	}

	[Token(Token = "0x600374E")]
	[Address(RVA = "0x808B5B", Offset = "0x808B5B", VA = "0x808B5B")]
	private void HDHPKMNICHP(string ELDBMMDGMEL, float HIFDILDAMNE, Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x600374F")]
	[Address(RVA = "0x81F86B", Offset = "0x81F86B", VA = "0x81F86B")]
	public void EKDJHDGHEEP(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x6003750")]
	[Address(RVA = "0x81F8DC", Offset = "0x81F8DC", VA = "0x81F8DC")]
	public void OnSharpenChanged(float JBCGNMHDCPI)
	{
	}

	[Token(Token = "0x6003751")]
	[Address(RVA = "0x80600A", Offset = "0x80600A", VA = "0x80600A")]
	private void HDHPKMNICHP(string ELDBMMDGMEL, float HIFDILDAMNE, int MIABDMNONLB = 2)
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x6003752")]
	[Address(RVA = "0x81F94D", Offset = "0x81F94D", VA = "0x81F94D")]
	private void OnApplicationQuit()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		num++;
		UnityEngine.Object.DestroyImmediate((UnityEngine.Object)0);
	}

	[Token(Token = "0x6003753")]
	[Address(RVA = "0x81F9D4", Offset = "0x81F9D4", VA = "0x81F9D4")]
	private void GJMAOODGFIO(float MAIDBEMGIAB, bool CLNJKDKECFG = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003754")]
	[Address(RVA = "0x820187", Offset = "0x820187", VA = "0x820187")]
	public void CJKEJIBLMLC()
	{
		int num = 0;
	}

	[Token(Token = "0x6003755")]
	[Address(RVA = "0x8202C4", Offset = "0x8202C4", VA = "0x8202C4")]
	private void MDGHLNOIHLL()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			int num2 = 0;
			Vector3 one = Vector3.one;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Transform transform2 = default;
			if ((object)transform2 != null)
			{
			}
		}
	}

	[Token(Token = "0x6003756")]
	[Address(RVA = "0x8204A5", Offset = "0x8204A5", VA = "0x8204A5")]
	public void ILPOMHINMIH()
	{
	}

	[Token(Token = "0x6003757")]
	[Address(RVA = "0x81D118", Offset = "0x81D118", VA = "0x81D118")]
	[DebuggerHidden]
	private IEnumerator AGEMKDMJPEN(bool LBKFOJPPNOO)
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003758")]
	[Address(RVA = "0x820551", Offset = "0x820551", VA = "0x820551")]
	private void AAAFIAMEOOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
