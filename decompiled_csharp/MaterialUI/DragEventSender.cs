using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MaterialUI;

[Token(Token = "0x2000089")]
public class DragEventSender : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002FB")]
	[SerializeField]
	private GameObject m_HorizontalTargetObject;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002FC")]
	[SerializeField]
	private GameObject m_LeftTargetObject;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002FD")]
	[SerializeField]
	private GameObject m_RightTargetObject;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002FE")]
	[SerializeField]
	private GameObject m_VerticalTargetObject;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40002FF")]
	[SerializeField]
	private GameObject m_UpTargetObject;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000300")]
	[SerializeField]
	private GameObject m_DownTargetObject;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000301")]
	[SerializeField]
	private GameObject m_AnyDirectionTargetObject;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000302")]
	private bool NFGODMOFCCE;

	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000303")]
	private bool KBCMCMHLJEO;

	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000304")]
	private bool GHLFIPOEBGN;

	[FieldOffset(Offset = "0x2B")]
	[Token(Token = "0x4000305")]
	[SerializeField]
	private bool m_CombineLeftAndRight;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000306")]
	[SerializeField]
	private bool m_CombineUpAndDown;

	[Token(Token = "0x17000080")]
	public GameObject GLLENHKBEFL
	{
		[Token(Token = "0x6000892")]
		[Address(RVA = "0xEF9AB2", Offset = "0xEF9AB2", VA = "0xEF9AB2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60008A1")]
		[Address(RVA = "0xEFAF50", Offset = "0xEFAF50", VA = "0xEFAF50")]
		set
		{
		}
	}

	[Token(Token = "0x17000081")]
	public GameObject LJNIDBIDGBC
	{
		[Token(Token = "0x60008DA")]
		[Address(RVA = "0xEFBFA0", Offset = "0xEFBFA0", VA = "0xEFBFA0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000887")]
		[Address(RVA = "0xEF8B7D", Offset = "0xEF8B7D", VA = "0xEF8B7D")]
		set
		{
		}
	}

	[Token(Token = "0x17000082")]
	public GameObject MPJFINCGJKK
	{
		[Token(Token = "0x6000898")]
		[Address(RVA = "0xEFAA40", Offset = "0xEFAA40", VA = "0xEFAA40")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60008AB")]
		[Address(RVA = "0xEFB469", Offset = "0xEFB469", VA = "0xEFB469")]
		set
		{
		}
	}

	[Token(Token = "0x17000083")]
	public GameObject DMCEDBFBMJI
	{
		[Token(Token = "0x6000879")]
		[Address(RVA = "0xEF80E8", Offset = "0xEF80E8", VA = "0xEF80E8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600088E")]
		[Address(RVA = "0xEF9084", Offset = "0xEF9084", VA = "0xEF9084")]
		set
		{
		}
	}

	[Token(Token = "0x17000084")]
	public GameObject POONNLIDPPA
	{
		[Token(Token = "0x6000881")]
		[Address(RVA = "0xEF8686", Offset = "0xEF8686", VA = "0xEF8686")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000897")]
		[Address(RVA = "0xEFAA34", Offset = "0xEFAA34", VA = "0xEFAA34")]
		set
		{
		}
	}

	[Token(Token = "0x17000085")]
	public GameObject DNFGJJOCBGF
	{
		[Token(Token = "0x60008B0")]
		[Address(RVA = "0xEFB4A1", Offset = "0xEFB4A1", VA = "0xEFB4A1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60008D6")]
		[Address(RVA = "0xEFBF78", Offset = "0xEFBF78", VA = "0xEFBF78")]
		set
		{
		}
	}

	[Token(Token = "0x17000086")]
	public GameObject BOMBHDINHFM
	{
		[Token(Token = "0x60008D0")]
		[Address(RVA = "0xEFBA8C", Offset = "0xEFBA8C", VA = "0xEFBA8C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600089F")]
		[Address(RVA = "0xEFAF3C", Offset = "0xEFAF3C", VA = "0xEFAF3C")]
		set
		{
		}
	}

	[Token(Token = "0x17000087")]
	public bool HOOHGJGFABL
	{
		[Token(Token = "0x6000872")]
		[Address(RVA = "0xEF7B5B", Offset = "0xEF7B5B", VA = "0xEF7B5B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60008C5")]
		[Address(RVA = "0xEFBA1A", Offset = "0xEFBA1A", VA = "0xEFBA1A")]
		set
		{
		}
	}

	[Token(Token = "0x17000088")]
	public bool JBBDALMMOGF
	{
		[Token(Token = "0x600088D")]
		[Address(RVA = "0xEF907B", Offset = "0xEF907B", VA = "0xEF907B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600087D")]
		[Address(RVA = "0xEF8110", Offset = "0xEF8110", VA = "0xEF8110")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000870")]
	[Address(RVA = "0xEF7B26", Offset = "0xEF7B26", VA = "0xEF7B26")]
	public GameObject AKFMAAMBCME()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000871")]
	[Address(RVA = "0xEF7B2E", Offset = "0xEF7B2E", VA = "0xEF7B2E")]
	public DragEventSender()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000873")]
	[Address(RVA = "0xEF7B64", Offset = "0xEF7B64", VA = "0xEF7B64")]
	public void IGKJFMNHNOB(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000874")]
	[Address(RVA = "0xEF7B70", Offset = "0xEF7B70", VA = "0xEF7B70")]
	public void LABPKHMKOOD(GameObject PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000875")]
	[Address(RVA = "0xEF7B7C", Offset = "0xEF7B7C", VA = "0xEF7B7C", Slot = "5")]
	public void OnBeginDrag(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler2 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
				if (num4 == 0)
				{
				}
				if (num4 <= 0)
				{
					goto IL_005d;
				}
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler3 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
					if (num6 == 0)
					{
					}
					if (num6 <= 0)
					{
						goto IL_006f;
					}
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler4 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
						goto IL_005d;
					}
				}
			}
		}
		goto IL_0081;
		IL_0081:
		int num9 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num10 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler5 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		return;
		IL_006f:
		int num11 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num12 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler6 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		goto IL_0081;
		IL_005d:
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler7 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			goto IL_006f;
		}
		goto IL_0081;
	}

	[SpecialName]
	[Token(Token = "0x6000876")]
	[Address(RVA = "0xEF80CC", Offset = "0xEF80CC", VA = "0xEF80CC")]
	public void HLDJALKOOAH(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000877")]
	[Address(RVA = "0xEF80D8", Offset = "0xEF80D8", VA = "0xEF80D8")]
	public GameObject FBIOMNNEHJI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000878")]
	[Address(RVA = "0xEF80E0", Offset = "0xEF80E0", VA = "0xEF80E0")]
	public GameObject CKFPGMNLAAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600087A")]
	[Address(RVA = "0xEF80F0", Offset = "0xEF80F0", VA = "0xEF80F0")]
	public void LHGAKAHCAEN(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600087B")]
	[Address(RVA = "0xEF80FC", Offset = "0xEF80FC", VA = "0xEF80FC")]
	public GameObject IDAJBMAAOBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600087C")]
	[Address(RVA = "0xEF8104", Offset = "0xEF8104", VA = "0xEF8104")]
	public void HNKHPLLGNCP(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x600087E")]
	[Address(RVA = "0xEF811C", Offset = "0xEF811C", VA = "0xEF811C", Slot = "7")]
	public void APPLAGPFJCD(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler2 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
				if (num4 == 0)
				{
				}
				if (num4 <= 0)
				{
					goto IL_005d;
				}
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler3 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
					if (num6 == 0)
					{
					}
					if (num6 <= 0)
					{
						goto IL_006f;
					}
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler4 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
						goto IL_005d;
					}
				}
			}
		}
		goto IL_0081;
		IL_0081:
		int num9 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num10 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler5 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		return;
		IL_006f:
		int num11 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num12 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler6 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		goto IL_0081;
		IL_005d:
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler7 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			goto IL_006f;
		}
		goto IL_0081;
	}

	[SpecialName]
	[Token(Token = "0x600087F")]
	[Address(RVA = "0xEF8672", Offset = "0xEF8672", VA = "0xEF8672")]
	public GameObject FMFMJDKBACN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000880")]
	[Address(RVA = "0xEF867A", Offset = "0xEF867A", VA = "0xEF867A")]
	public void LCFOJPBGJGO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000882")]
	[Address(RVA = "0xEF868E", Offset = "0xEF868E", VA = "0xEF868E")]
	public void DLGAOCHOLCA(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000883")]
	[Address(RVA = "0xEF869A", Offset = "0xEF869A", VA = "0xEF869A")]
	public void KIOOFPDBJLC(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000884")]
	[Address(RVA = "0xEF86A6", Offset = "0xEF86A6", VA = "0xEF86A6", Slot = "8")]
	public void PANPKEHOBON(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler2 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler3 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler4 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler5 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler6 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler7 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000885")]
	[Address(RVA = "0xEF8B6C", Offset = "0xEF8B6C", VA = "0xEF8B6C")]
	public bool MBCNHDNPHAC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000886")]
	[Address(RVA = "0xEF8B75", Offset = "0xEF8B75", VA = "0xEF8B75")]
	public GameObject IBJIGIFAOHO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000888")]
	[Address(RVA = "0xEF8B89", Offset = "0xEF8B89", VA = "0xEF8B89")]
	public void PFLBAGCAADH(GameObject PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000889")]
	[Address(RVA = "0xEF8B95", Offset = "0xEF8B95", VA = "0xEF8B95", Slot = "9")]
	public void MFMIHMCDNCL(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IDragHandler> dragHandler2 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IDragHandler> dragHandler3 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IDragHandler> dragHandler4 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IDragHandler> dragHandler5 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IDragHandler> dragHandler6 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler7 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
		}
	}

	[SpecialName]
	[Token(Token = "0x600088A")]
	[Address(RVA = "0xEF905B", Offset = "0xEF905B", VA = "0xEF905B")]
	public void FJGAIJAIDOI(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600088B")]
	[Address(RVA = "0xEF9067", Offset = "0xEF9067", VA = "0xEF9067")]
	public void JAHPOBBBMKF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600088C")]
	[Address(RVA = "0xEF9073", Offset = "0xEF9073", VA = "0xEF9073")]
	public GameObject DIBNMMICICH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600088F")]
	[Address(RVA = "0xEF9090", Offset = "0xEF9090", VA = "0xEF9090")]
	public void MHDFBKDBBFE(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000890")]
	[Address(RVA = "0xEF909C", Offset = "0xEF909C", VA = "0xEF909C", Slot = "6")]
	public void OnEndDrag(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler2 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler3 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler4 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler5 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler6 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler7 = (ExecuteEvents.EventFunction<IEndDragHandler>)(object)ExecuteEvents.endDragHandler;
		}
	}

	[Token(Token = "0x6000891")]
	[Address(RVA = "0xEF955C", Offset = "0xEF955C", VA = "0xEF955C", Slot = "10")]
	public void GFKEAFEEAMM(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler2 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
				if (num4 == 0)
				{
				}
				if (num4 <= 0)
				{
					goto IL_005d;
				}
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler3 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
					if (num6 == 0)
					{
					}
					if (num6 <= 0)
					{
						goto IL_006f;
					}
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler4 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
						goto IL_005d;
					}
				}
			}
		}
		goto IL_0081;
		IL_0081:
		int num9 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num10 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler5 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		return;
		IL_006f:
		int num11 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num12 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler6 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		goto IL_0081;
		IL_005d:
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler7 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			goto IL_006f;
		}
		goto IL_0081;
	}

	[SpecialName]
	[Token(Token = "0x6000893")]
	[Address(RVA = "0xEF9ABA", Offset = "0xEF9ABA", VA = "0xEF9ABA")]
	public GameObject KEJCPCPJAML()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000894")]
	[Address(RVA = "0xEF9AC2", Offset = "0xEF9AC2", VA = "0xEF9AC2", Slot = "11")]
	public void POKENPAHGBB(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler2 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
				if (num4 == 0)
				{
				}
				if (num4 <= 0)
				{
					goto IL_005d;
				}
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler3 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
					if (num6 == 0)
					{
					}
					if (num6 <= 0)
					{
						goto IL_006f;
					}
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler4 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
						goto IL_005d;
					}
				}
			}
		}
		goto IL_0081;
		IL_0081:
		int num9 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num10 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler5 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		return;
		IL_006f:
		int num11 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num12 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler6 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		goto IL_0081;
		IL_005d:
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler7 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			goto IL_006f;
		}
		goto IL_0081;
	}

	[Token(Token = "0x6000895")]
	[Address(RVA = "0xEFA018", Offset = "0xEFA018", VA = "0xEFA018", Slot = "12")]
	public void LCKGJBOHJKN(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler2 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
				if (num4 == 0)
				{
				}
				if (num4 <= 0)
				{
					goto IL_005d;
				}
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler3 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
					if (num6 == 0)
					{
					}
					if (num6 <= 0)
					{
						goto IL_006f;
					}
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler4 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
						goto IL_005d;
					}
				}
			}
		}
		goto IL_0081;
		IL_0081:
		int num9 = 0;
		bool flag5 = default;
		if (flag5)
		{
			int num10 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler5 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		return;
		IL_006f:
		int num11 = 0;
		bool flag6 = default;
		if (flag6)
		{
			int num12 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler6 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
		}
		goto IL_0081;
		IL_005d:
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler7 = (ExecuteEvents.EventFunction<IBeginDragHandler>)(object)ExecuteEvents.beginDragHandler;
			goto IL_006f;
		}
		goto IL_0081;
	}

	[Token(Token = "0x6000896")]
	[Address(RVA = "0xEFA56E", Offset = "0xEFA56E", VA = "0xEFA56E", Slot = "13")]
	public void BFAOOOIMNBA(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IDragHandler> dragHandler2 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IDragHandler> dragHandler3 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IDragHandler> dragHandler4 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IDragHandler> dragHandler5 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IDragHandler> dragHandler6 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler7 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000899")]
	[Address(RVA = "0xEFAA48", Offset = "0xEFAA48", VA = "0xEFAA48")]
	public GameObject KIDCFILBDJL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600089A")]
	[Address(RVA = "0xEFAA50", Offset = "0xEFAA50", VA = "0xEFAA50", Slot = "14")]
	public void MOMPJPLOGHO(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IDragHandler> dragHandler2 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IDragHandler> dragHandler3 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IDragHandler> dragHandler4 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IDragHandler> dragHandler5 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IDragHandler> dragHandler6 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler7 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
		}
	}

	[SpecialName]
	[Token(Token = "0x600089B")]
	[Address(RVA = "0xEFAF16", Offset = "0xEFAF16", VA = "0xEFAF16")]
	public bool ANIMKOPIJCG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600089C")]
	[Address(RVA = "0xEFAF1F", Offset = "0xEFAF1F", VA = "0xEFAF1F")]
	public bool EAAKNLMBLFI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600089D")]
	[Address(RVA = "0xEFAF28", Offset = "0xEFAF28", VA = "0xEFAF28")]
	public GameObject JIIGCNAFFHG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600089E")]
	[Address(RVA = "0xEFAF30", Offset = "0xEFAF30", VA = "0xEFAF30")]
	public void LJHOLNLFKBH(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008A0")]
	[Address(RVA = "0xEFAF48", Offset = "0xEFAF48", VA = "0xEFAF48")]
	public GameObject PFPFHFJFEBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60008A2")]
	[Address(RVA = "0xEFAF5C", Offset = "0xEFAF5C", VA = "0xEFAF5C", Slot = "15")]
	public void DPHNLNIGCIC(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IDragHandler> dragHandler2 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IDragHandler> dragHandler3 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IDragHandler> dragHandler4 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IDragHandler> dragHandler5 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IDragHandler> dragHandler6 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler7 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
		}
	}

	[SpecialName]
	[Token(Token = "0x60008A3")]
	[Address(RVA = "0xEFB422", Offset = "0xEFB422", VA = "0xEFB422")]
	public bool ILCOKMHFBGC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008A4")]
	[Address(RVA = "0xEFB42B", Offset = "0xEFB42B", VA = "0xEFB42B")]
	public void FCCGLAIOGGP(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008A5")]
	[Address(RVA = "0xEFB437", Offset = "0xEFB437", VA = "0xEFB437")]
	public GameObject HCNOGAJFOKP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008A6")]
	[Address(RVA = "0xEFB43F", Offset = "0xEFB43F", VA = "0xEFB43F")]
	public bool JMDEOCCJMII()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008A7")]
	[Address(RVA = "0xEFB448", Offset = "0xEFB448", VA = "0xEFB448")]
	public GameObject NMNMKAELPNH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008A8")]
	[Address(RVA = "0xEFB450", Offset = "0xEFB450", VA = "0xEFB450")]
	public bool JDBCEPOLDEC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008A9")]
	[Address(RVA = "0xEFB459", Offset = "0xEFB459", VA = "0xEFB459")]
	public GameObject MODEAAMPLIH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008AA")]
	[Address(RVA = "0xEFB461", Offset = "0xEFB461", VA = "0xEFB461")]
	public GameObject CNCIALPJJPG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008AC")]
	[Address(RVA = "0xEFB475", Offset = "0xEFB475", VA = "0xEFB475")]
	public void MHOMFKHCEPC(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008AD")]
	[Address(RVA = "0xEFB481", Offset = "0xEFB481", VA = "0xEFB481")]
	public void FGNLKEBCFOJ(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008AE")]
	[Address(RVA = "0xEFB48D", Offset = "0xEFB48D", VA = "0xEFB48D")]
	public void EOLONJJIFEN(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008AF")]
	[Address(RVA = "0xEFB499", Offset = "0xEFB499", VA = "0xEFB499")]
	public GameObject DDBOEEJGLDF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008B1")]
	[Address(RVA = "0xEFB4A9", Offset = "0xEFB4A9", VA = "0xEFB4A9")]
	public bool ECFCDOFKELA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008B2")]
	[Address(RVA = "0xEFB4B2", Offset = "0xEFB4B2", VA = "0xEFB4B2")]
	public GameObject LMPMDFDJMCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008B3")]
	[Address(RVA = "0xEFB4BA", Offset = "0xEFB4BA", VA = "0xEFB4BA")]
	public GameObject MICLMCOCFEN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60008B4")]
	[Address(RVA = "0xEFB4C2", Offset = "0xEFB4C2", VA = "0xEFB4C2", Slot = "16")]
	public void PMJKADCPINO(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IDragHandler> dragHandler2 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IDragHandler> dragHandler3 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IDragHandler> dragHandler4 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IDragHandler> dragHandler5 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IDragHandler> dragHandler6 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler7 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
		}
	}

	[SpecialName]
	[Token(Token = "0x60008B5")]
	[Address(RVA = "0xEFB988", Offset = "0xEFB988", VA = "0xEFB988")]
	public bool GHMKNKBDHPM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008B6")]
	[Address(RVA = "0xEFB991", Offset = "0xEFB991", VA = "0xEFB991")]
	public GameObject JFPHKOPMFAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008B7")]
	[Address(RVA = "0xEFB999", Offset = "0xEFB999", VA = "0xEFB999")]
	public GameObject PHJDDHPMBLC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008B8")]
	[Address(RVA = "0xEFB9A1", Offset = "0xEFB9A1", VA = "0xEFB9A1")]
	public GameObject GFLMOBJPEFC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008B9")]
	[Address(RVA = "0xEFB9A9", Offset = "0xEFB9A9", VA = "0xEFB9A9")]
	public GameObject JODMOKLMBNC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008BA")]
	[Address(RVA = "0xEFB9B1", Offset = "0xEFB9B1", VA = "0xEFB9B1")]
	public bool LBDFDCHCMJF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008BB")]
	[Address(RVA = "0xEFB9BA", Offset = "0xEFB9BA", VA = "0xEFB9BA")]
	public void IOLEJEBMIFH(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008BC")]
	[Address(RVA = "0xEFB9C6", Offset = "0xEFB9C6", VA = "0xEFB9C6")]
	public GameObject OEDGODNBCKA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008BD")]
	[Address(RVA = "0xEFB9CE", Offset = "0xEFB9CE", VA = "0xEFB9CE")]
	public GameObject BIBCBKNGCDB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008BE")]
	[Address(RVA = "0xEFB9D6", Offset = "0xEFB9D6", VA = "0xEFB9D6")]
	public GameObject CDNJMPPPPMN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008BF")]
	[Address(RVA = "0xEFB9DE", Offset = "0xEFB9DE", VA = "0xEFB9DE")]
	public GameObject GPKCOAEGPKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008C0")]
	[Address(RVA = "0xEFB9E6", Offset = "0xEFB9E6", VA = "0xEFB9E6")]
	public void AALMOCBIDMK(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008C1")]
	[Address(RVA = "0xEFB9F2", Offset = "0xEFB9F2", VA = "0xEFB9F2")]
	public void MJFFGBOMGDP(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008C2")]
	[Address(RVA = "0xEFB9FE", Offset = "0xEFB9FE", VA = "0xEFB9FE")]
	public void PINNKJELKCI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008C3")]
	[Address(RVA = "0xEFBA0A", Offset = "0xEFBA0A", VA = "0xEFBA0A")]
	public GameObject ABAAFPOMKHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008C4")]
	[Address(RVA = "0xEFBA12", Offset = "0xEFBA12", VA = "0xEFBA12")]
	public GameObject CAGFADCGKAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008C6")]
	[Address(RVA = "0xEFBA26", Offset = "0xEFBA26", VA = "0xEFBA26")]
	public void KAIMCPKEOMJ(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008C7")]
	[Address(RVA = "0xEFBA32", Offset = "0xEFBA32", VA = "0xEFBA32")]
	public GameObject MMLMEEEFEGA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008C8")]
	[Address(RVA = "0xEFBA3A", Offset = "0xEFBA3A", VA = "0xEFBA3A")]
	public void GEHHBPLLIDL(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008C9")]
	[Address(RVA = "0xEFBA46", Offset = "0xEFBA46", VA = "0xEFBA46")]
	public GameObject CHGAOCPNLML()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008CA")]
	[Address(RVA = "0xEFBA4E", Offset = "0xEFBA4E", VA = "0xEFBA4E")]
	public GameObject APHPGLODBFB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008CB")]
	[Address(RVA = "0xEFBA56", Offset = "0xEFBA56", VA = "0xEFBA56")]
	public void CKIOIABFPLH(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008CC")]
	[Address(RVA = "0xEFBA62", Offset = "0xEFBA62", VA = "0xEFBA62")]
	public void DKMIHOODAGN(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008CD")]
	[Address(RVA = "0xEFBA6E", Offset = "0xEFBA6E", VA = "0xEFBA6E")]
	public bool BCFGPAGEEKI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008CE")]
	[Address(RVA = "0xEFBA77", Offset = "0xEFBA77", VA = "0xEFBA77")]
	public bool BNKHMBNCCNA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008CF")]
	[Address(RVA = "0xEFBA80", Offset = "0xEFBA80", VA = "0xEFBA80")]
	public void KKBALFGNPNN(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008D1")]
	[Address(RVA = "0xEFBA94", Offset = "0xEFBA94", VA = "0xEFBA94")]
	public void HCICCENIKCP(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60008D2")]
	[Address(RVA = "0xEFBAA0", Offset = "0xEFBAA0", VA = "0xEFBAA0", Slot = "4")]
	public void OnDrag(PointerEventData NAKODJHDHML)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num4 = 0;
				ExecuteEvents.EventFunction<IDragHandler> dragHandler2 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
				int num5 = 0;
				bool flag3 = default;
				if (flag3)
				{
					int num6 = 0;
					ExecuteEvents.EventFunction<IDragHandler> dragHandler3 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
					int num7 = 0;
					bool flag4 = default;
					if (flag4)
					{
						int num8 = 0;
						ExecuteEvents.EventFunction<IDragHandler> dragHandler4 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
						int num9 = 0;
						bool flag5 = default;
						if (flag5)
						{
							int num10 = 0;
							ExecuteEvents.EventFunction<IDragHandler> dragHandler5 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							int num11 = 0;
							bool flag6 = default;
							if (flag6)
							{
								int num12 = 0;
								ExecuteEvents.EventFunction<IDragHandler> dragHandler6 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
							}
						}
					}
				}
			}
		}
		int num13 = 0;
		bool flag7 = default;
		if (flag7)
		{
			int num14 = 0;
			ExecuteEvents.EventFunction<IDragHandler> dragHandler7 = (ExecuteEvents.EventFunction<IDragHandler>)(object)ExecuteEvents.dragHandler;
		}
	}

	[SpecialName]
	[Token(Token = "0x60008D3")]
	[Address(RVA = "0xEFBF60", Offset = "0xEFBF60", VA = "0xEFBF60")]
	public GameObject MJHHDJIPBGN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008D4")]
	[Address(RVA = "0xEFBF68", Offset = "0xEFBF68", VA = "0xEFBF68")]
	public GameObject AKIBBPECBKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008D5")]
	[Address(RVA = "0xEFBF70", Offset = "0xEFBF70", VA = "0xEFBF70")]
	public GameObject MHLCOMELICB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008D7")]
	[Address(RVA = "0xEFBF84", Offset = "0xEFBF84", VA = "0xEFBF84")]
	public void EBGFEPAGOGF(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008D8")]
	[Address(RVA = "0xEFBF90", Offset = "0xEFBF90", VA = "0xEFBF90")]
	public GameObject GEBEEHLPFOE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008D9")]
	[Address(RVA = "0xEFBF98", Offset = "0xEFBF98", VA = "0xEFBF98")]
	public GameObject FEENDGMCMIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
