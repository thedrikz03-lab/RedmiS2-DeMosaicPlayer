using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MaterialUI;

[Token(Token = "0x2000083")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class EasyTween : MonoBehaviour, IEventSystemHandler
{
	[Serializable]
	[Token(Token = "0x2000084")]
	public class EasyTweenObject
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002CC")]
		[SerializeField]
		private string m_Tag;

		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002CD")]
		[SerializeField]
		private GameObject m_TargetGameObject;

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002CE")]
		[SerializeField]
		private CGNCDIOFOAE.JFJCDFKGGKN m_TweenType;

		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002CF")]
		[SerializeField]
		private AnimationCurve m_CustomCurve;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002D0")]
		[SerializeField]
		private float m_Duration;

		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002D1")]
		[SerializeField]
		private float m_Delay;

		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002D2")]
		[SerializeField]
		private bool m_TweenOnStart;

		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x40002D3")]
		[SerializeField]
		private bool m_HasCallback;

		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002D4")]
		[SerializeField]
		private GameObject m_CallbackGameObject;

		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002D5")]
		[SerializeField]
		private Component m_CallbackComponent;

		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002D6")]
		[SerializeField]
		private string m_CallbackComponentName;

		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002D7")]
		[SerializeField]
		private MethodInfo m_CallbackMethodInfo;

		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002D8")]
		[SerializeField]
		private string m_CallbackName;

		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002D9")]
		[SerializeField]
		private bool m_OptionsVisible;

		[FieldOffset(Offset = "0x39")]
		[Token(Token = "0x40002DA")]
		[SerializeField]
		private bool m_SubOptionsVisible;

		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002DB")]
		[SerializeField]
		private List<EasyTweenSubObject> m_SubTweens;

		[Token(Token = "0x1700006E")]
		public string tag
		{
			[Token(Token = "0x60007AF")]
			[Address(RVA = "0xEFD6C3", Offset = "0xEFD6C3", VA = "0xEFD6C3")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x600077D")]
			[Address(RVA = "0xEFE27E", Offset = "0xEFE27E", VA = "0xEFE27E")]
			set
			{
			}
		}

		[Token(Token = "0x1700006F")]
		public GameObject targetGameObject
		{
			[Token(Token = "0x60007B4")]
			[Address(RVA = "0xEFE785", Offset = "0xEFE785", VA = "0xEFE785")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007AA")]
			[Address(RVA = "0xEFE729", Offset = "0xEFE729", VA = "0xEFE729")]
			set
			{
			}
		}

		[Token(Token = "0x17000070")]
		public CGNCDIOFOAE.JFJCDFKGGKN tweenType
		{
			[Token(Token = "0x600077C")]
			[Address(RVA = "0xEFE276", Offset = "0xEFE276", VA = "0xEFE276")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007A2")]
			[Address(RVA = "0xEFE3E3", Offset = "0xEFE3E3", VA = "0xEFE3E3")]
			set
			{
			}
		}

		[Token(Token = "0x17000071")]
		public AnimationCurve customCurve
		{
			[Token(Token = "0x600079D")]
			[Address(RVA = "0xEFE3AF", Offset = "0xEFE3AF", VA = "0xEFE3AF")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000796")]
			[Address(RVA = "0xEFE35F", Offset = "0xEFE35F", VA = "0xEFE35F")]
			set
			{
			}
		}

		[Token(Token = "0x17000072")]
		public float duration
		{
			[Token(Token = "0x6000786")]
			[Address(RVA = "0xEFE2C3", Offset = "0xEFE2C3", VA = "0xEFE2C3")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007A8")]
			[Address(RVA = "0xEFE626", Offset = "0xEFE626", VA = "0xEFE626")]
			set
			{
			}
		}

		[Token(Token = "0x17000073")]
		public float delay
		{
			[Token(Token = "0x60007B0")]
			[Address(RVA = "0xEFE755", Offset = "0xEFE755", VA = "0xEFE755")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007B1")]
			[Address(RVA = "0xEFE75D", Offset = "0xEFE75D", VA = "0xEFE75D")]
			set
			{
			}
		}

		[Token(Token = "0x17000074")]
		public bool tweenOnStart
		{
			[Token(Token = "0x6000785")]
			[Address(RVA = "0xEFDB44", Offset = "0xEFDB44", VA = "0xEFDB44")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000787")]
			[Address(RVA = "0xEFE2CB", Offset = "0xEFE2CB", VA = "0xEFE2CB")]
			set
			{
			}
		}

		[Token(Token = "0x17000075")]
		public bool hasCallback
		{
			[Token(Token = "0x600077F")]
			[Address(RVA = "0xEFDA6E", Offset = "0xEFDA6E", VA = "0xEFDA6E")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000784")]
			[Address(RVA = "0xEFE2B7", Offset = "0xEFE2B7", VA = "0xEFE2B7")]
			set
			{
			}
		}

		[Token(Token = "0x17000076")]
		public GameObject callbackGameObject
		{
			[Token(Token = "0x60007B9")]
			[Address(RVA = "0xEFE7AD", Offset = "0xEFE7AD", VA = "0xEFE7AD")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007B3")]
			[Address(RVA = "0xEFE779", Offset = "0xEFE779", VA = "0xEFE779")]
			set
			{
			}
		}

		[Token(Token = "0x17000077")]
		public Component callbackComponent
		{
			[Token(Token = "0x60007AC")]
			[Address(RVA = "0xEFE741", Offset = "0xEFE741", VA = "0xEFE741")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007A9")]
			[Address(RVA = "0xEFE71D", Offset = "0xEFE71D", VA = "0xEFE71D")]
			set
			{
			}
		}

		[Token(Token = "0x17000078")]
		public string callbackComponentName
		{
			[Token(Token = "0x60007B6")]
			[Address(RVA = "0xEFE78D", Offset = "0xEFE78D", VA = "0xEFE78D")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000795")]
			[Address(RVA = "0xEFE353", Offset = "0xEFE353", VA = "0xEFE353")]
			set
			{
			}
		}

		[Token(Token = "0x17000079")]
		public MethodInfo callbackMethodInfo
		{
			[Token(Token = "0x6000793")]
			[Address(RVA = "0xEFE33F", Offset = "0xEFE33F", VA = "0xEFE33F")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000790")]
			[Address(RVA = "0xEFE31F", Offset = "0xEFE31F", VA = "0xEFE31F")]
			set
			{
			}
		}

		[Token(Token = "0x1700007A")]
		public string callbackName
		{
			[Token(Token = "0x60007A7")]
			[Address(RVA = "0xEFDA66", Offset = "0xEFDA66", VA = "0xEFDA66")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007B5")]
			[Address(RVA = "0xEFE636", Offset = "0xEFE636", VA = "0xEFE636")]
			set
			{
			}
		}

		[Token(Token = "0x1700007B")]
		public bool optionsVisible
		{
			[Token(Token = "0x6000780")]
			[Address(RVA = "0xEFE28A", Offset = "0xEFE28A", VA = "0xEFE28A")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000783")]
			[Address(RVA = "0xEFE2AB", Offset = "0xEFE2AB", VA = "0xEFE2AB")]
			set
			{
			}
		}

		[Token(Token = "0x1700007C")]
		public bool subOptionsVisible
		{
			[Token(Token = "0x60007A3")]
			[Address(RVA = "0xEFE3EF", Offset = "0xEFE3EF", VA = "0xEFE3EF")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000791")]
			[Address(RVA = "0xEFE32B", Offset = "0xEFE32B", VA = "0xEFE32B")]
			set
			{
			}
		}

		[Token(Token = "0x1700007D")]
		public List<EasyTweenSubObject> subTweens
		{
			[Token(Token = "0x60007AD")]
			[Address(RVA = "0xEFDA5E", Offset = "0xEFDA5E", VA = "0xEFDA5E")]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x60007BA")]
			[Address(RVA = "0xEFE709", Offset = "0xEFE709", VA = "0xEFE709")]
			set
			{
			}
		}

		[SpecialName]
		[Token(Token = "0x6000777")]
		[Address(RVA = "0xEFE249", Offset = "0xEFE249", VA = "0xEFE249")]
		public void INDIOKMLDBI(float PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x6000778")]
		[Address(RVA = "0xEFE259", Offset = "0xEFE259", VA = "0xEFE259")]
		public bool FFKNEDIHOPL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x6000779")]
		[Address(RVA = "0xEFE163", Offset = "0xEFE163", VA = "0xEFE163")]
		public bool EIKACCIMOBA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x600077A")]
		[Address(RVA = "0xEFE262", Offset = "0xEFE262", VA = "0xEFE262")]
		public MethodInfo MOBGPEMLPIF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x600077B")]
		[Address(RVA = "0xEFE26A", Offset = "0xEFE26A", VA = "0xEFE26A")]
		public void FGBNEIFGAPE(AnimationCurve PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600077E")]
		[Address(RVA = "0xEFD1E7", Offset = "0xEFD1E7", VA = "0xEFD1E7")]
		public string LMDBJOCMHID()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x6000781")]
		[Address(RVA = "0xEFE293", Offset = "0xEFE293", VA = "0xEFE293")]
		public void GFOOABECBLM(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x6000782")]
		[Address(RVA = "0xEFE29F", Offset = "0xEFE29F", VA = "0xEFE29F")]
		public void CGGHIFFOPBL(AnimationCurve PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x6000788")]
		[Address(RVA = "0xEFE2D7", Offset = "0xEFE2D7", VA = "0xEFE2D7")]
		public CGNCDIOFOAE.JFJCDFKGGKN HLOOMIIKNAK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x6000789")]
		[Address(RVA = "0xEFE058", Offset = "0xEFE058", VA = "0xEFE058")]
		public string JPEOFCHCBCB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x600078A")]
		[Address(RVA = "0xEFE2DF", Offset = "0xEFE2DF", VA = "0xEFE2DF")]
		public void AGNNIJOJGMB(AnimationCurve PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600078B")]
		[Address(RVA = "0xEFE2EB", Offset = "0xEFE2EB", VA = "0xEFE2EB")]
		public void FDPKKAMEOAP(string PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600078C")]
		[Address(RVA = "0xEFE2F7", Offset = "0xEFE2F7", VA = "0xEFE2F7")]
		public void DMKAPNGAHOE(string PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600078D")]
		[Address(RVA = "0xEFE303", Offset = "0xEFE303", VA = "0xEFE303")]
		public void OJFMFHGBOCO(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600078E")]
		[Address(RVA = "0xEFE30F", Offset = "0xEFE30F", VA = "0xEFE30F")]
		public string LIJECGNJMDN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x600078F")]
		[Address(RVA = "0xEFE317", Offset = "0xEFE317", VA = "0xEFE317")]
		public AnimationCurve GJEOJADKFNB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x6000792")]
		[Address(RVA = "0xEFE337", Offset = "0xEFE337", VA = "0xEFE337")]
		public string JPKJFNODPIJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x6000794")]
		[Address(RVA = "0xEFE347", Offset = "0xEFE347", VA = "0xEFE347")]
		public void ADOKJIALDNA(GameObject PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x6000797")]
		[Address(RVA = "0xEFE36B", Offset = "0xEFE36B", VA = "0xEFE36B")]
		public void JHDNAEEHDAJ(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x6000798")]
		[Address(RVA = "0xEFE377", Offset = "0xEFE377", VA = "0xEFE377")]
		public void ECOHKMEKMBG(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x6000799")]
		[Address(RVA = "0xEFE383", Offset = "0xEFE383", VA = "0xEFE383")]
		public void BJICECJOIAG(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600079A")]
		[Address(RVA = "0xEFE38F", Offset = "0xEFE38F", VA = "0xEFE38F")]
		public void HPEPBDKGOKA(AnimationCurve PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600079B")]
		[Address(RVA = "0xEFE39B", Offset = "0xEFE39B", VA = "0xEFE39B")]
		public void ONGMJJHFFFN(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600079C")]
		[Address(RVA = "0xEFE3A7", Offset = "0xEFE3A7", VA = "0xEFE3A7")]
		public GameObject ELAAKEODJII()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x600079E")]
		[Address(RVA = "0xEFE3B7", Offset = "0xEFE3B7", VA = "0xEFE3B7")]
		public void MLJMPPIGGLD(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x600079F")]
		[Address(RVA = "0xEFE3C3", Offset = "0xEFE3C3", VA = "0xEFE3C3")]
		public GameObject OBBNAAPCFIF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60007A0")]
		[Address(RVA = "0xEFE3CB", Offset = "0xEFE3CB", VA = "0xEFE3CB")]
		public void NJIBKCENHMG(Component PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60007A1")]
		[Address(RVA = "0xEFE3D7", Offset = "0xEFE3D7", VA = "0xEFE3D7")]
		public void LHFEGKNAECL(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60007A4")]
		[Address(RVA = "0xEFE3F8", Offset = "0xEFE3F8", VA = "0xEFE3F8")]
		public GameObject NNEBHNDMKFA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x60007A5")]
		[Address(RVA = "0xEFE400", Offset = "0xEFE400", VA = "0xEFE400")]
		public EasyTweenObject()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
		}

		[SpecialName]
		[Token(Token = "0x60007A6")]
		[Address(RVA = "0xEFE715", Offset = "0xEFE715", VA = "0xEFE715")]
		public GameObject BDIADIEMGJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[SpecialName]
		[Token(Token = "0x60007AB")]
		[Address(RVA = "0xEFE735", Offset = "0xEFE735", VA = "0xEFE735")]
		public void OMEPIPMEEFP(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60007AE")]
		[Address(RVA = "0xEFE749", Offset = "0xEFE749", VA = "0xEFE749")]
		public void KBKHMAOOGGN(MethodInfo PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0xEFE76D", Offset = "0xEFE76D", VA = "0xEFE76D")]
		public void BODKHLGNKHG(string PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0xEFE795", Offset = "0xEFE795", VA = "0xEFE795")]
		public void BKLNDIEIJLC(bool PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60007B8")]
		[Address(RVA = "0xEFE7A1", Offset = "0xEFE7A1", VA = "0xEFE7A1")]
		public void OKEPCIMPIHI(string PIABGLFGICC)
		{
		}

		[SpecialName]
		[Token(Token = "0x60007BB")]
		[Address(RVA = "0xEFE7B5", Offset = "0xEFE7B5", VA = "0xEFE7B5")]
		public float IMOAKPBOJOD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Serializable]
	[Token(Token = "0x2000085")]
	public class EasyTweenSubObject
	{
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002DC")]
		public Component targetComponent;

		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002DD")]
		public string targetComponentName;

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002DE")]
		public string targetVariableName;

		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002DF")]
		public FieldInfo targetFieldInfo;

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002E0")]
		public PropertyInfo targetPropertyInfo;

		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002E1")]
		public bool isProperty;

		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002E2")]
		public string variableType;

		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002E3")]
		public Vector4 targetValue;

		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002E4")]
		public int targetValueLength;

		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002E5")]
		public bool[] modifyParameters;

		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002E6")]
		public Material currentMaterial;

		[Token(Token = "0x60007BC")]
		[Address(RVA = "0xEFE642", Offset = "0xEFE642", VA = "0xEFE642")]
		public EasyTweenSubObject()
		{
			//IL_0007: Expected Obj, but got I4
			RuntimeFieldHandle fldHandle = default;
			RuntimeHelpers.InitializeArray((Array)0, fldHandle);
			int num = 0;
		}
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002CA")]
	[SerializeField]
	private List<EasyTweenObject> m_Tweens;

	[Token(Token = "0x40002CB")]
	[CompilerGenerated]
	private static Dictionary<string, int> NFLGHPNINHJ;

	[Token(Token = "0x1700006D")]
	public List<EasyTweenObject> LDPMGJLPADF
	{
		[Token(Token = "0x6000773")]
		[Address(RVA = "0xEFD1DF", Offset = "0xEFD1DF", VA = "0xEFD1DF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000770")]
		[Address(RVA = "0xEFE086", Offset = "0xEFE086", VA = "0xEFE086")]
		set
		{
		}
	}

	[Token(Token = "0x6000761")]
	[Address(RVA = "0xEFD0A6", Offset = "0xEFD0A6", VA = "0xEFD0A6")]
	public void HNJNGFGHOKL(string JHJCGDAFEML)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000762")]
	[Address(RVA = "0xEFD583", Offset = "0xEFD583", VA = "0xEFD583")]
	public void PONABBFOHEB(string JHJCGDAFEML)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000763")]
	[Address(RVA = "0xEFD1F7", Offset = "0xEFD1F7", VA = "0xEFD1F7")]
	private void DOLJKKPCLPO(EasyTweenObject NJEGGNBPALA)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000764")]
	[Address(RVA = "0xEFDA77", Offset = "0xEFDA77", VA = "0xEFDA77")]
	public List<EasyTweenObject> PKCEILAIOFA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000765")]
	[Address(RVA = "0xEFDA7F", Offset = "0xEFDA7F", VA = "0xEFDA7F")]
	private void GALEJFPCGCO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000766")]
	[Address(RVA = "0xEFDBC3", Offset = "0xEFDBC3", VA = "0xEFDBC3")]
	public void IADIBIFDOBP(List<EasyTweenObject> PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000767")]
	[Address(RVA = "0xEFDBCF", Offset = "0xEFDBCF", VA = "0xEFDBCF")]
	public void HJLPMMIJIOE(string JHJCGDAFEML)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000768")]
	[Address(RVA = "0xEFDD12", Offset = "0xEFDD12", VA = "0xEFDD12")]
	public void Tween(string JHJCGDAFEML)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000769")]
	[Address(RVA = "0xEFDE52", Offset = "0xEFDE52", VA = "0xEFDE52")]
	public void TweenAll()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600076A")]
	[Address(RVA = "0xEFDF05", Offset = "0xEFDF05", VA = "0xEFDF05")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600076B")]
	[Address(RVA = "0xEFE04C", Offset = "0xEFE04C", VA = "0xEFE04C")]
	public void PLEEKPINKCA(List<EasyTweenObject> PIABGLFGICC)
	{
	}

	[Token(Token = "0x600076C")]
	[Address(RVA = "0xEFDFD6", Offset = "0xEFDFD6", VA = "0xEFDFD6")]
	public void Tween(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600076D")]
	[Address(RVA = "0xEFD6CB", Offset = "0xEFD6CB", VA = "0xEFD6CB")]
	private void PGNLKFBLMGD(EasyTweenObject NJEGGNBPALA)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600076E")]
	[Address(RVA = "0xEFE060", Offset = "0xEFE060", VA = "0xEFE060")]
	public EasyTween()
	{
	}

	[Token(Token = "0x600076F")]
	[Address(RVA = "0xEFDB4D", Offset = "0xEFDB4D", VA = "0xEFDB4D")]
	public void DCKIOFKNGAE(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000771")]
	[Address(RVA = "0xEFD1EF", Offset = "0xEFD1EF", VA = "0xEFD1EF")]
	public List<EasyTweenObject> MOMPCGDMDKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000772")]
	[Address(RVA = "0xEFE092", Offset = "0xEFE092", VA = "0xEFE092")]
	private void FIABIBFNOAM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000774")]
	[Address(RVA = "0xEFE16C", Offset = "0xEFE16C", VA = "0xEFE16C")]
	private void JEJGDPEGBKE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000775")]
	[Address(RVA = "0xEFE231", Offset = "0xEFE231", VA = "0xEFE231")]
	public void MKDKPIMINLA(List<EasyTweenObject> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000776")]
	[Address(RVA = "0xEFE23D", Offset = "0xEFE23D", VA = "0xEFE23D")]
	public void CPOENMAKNHD(List<EasyTweenObject> PIABGLFGICC)
	{
	}
}
