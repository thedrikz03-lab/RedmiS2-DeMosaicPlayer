using System;
using System.Collections;
using System.Diagnostics;
using Cpp2IlInjected;
using UMP;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20001D9")]
public class UMPUIExample : MonoBehaviour, IMediaListener, IPlayerTimeChangedListener, IPlayerPositionChangedListener, IPlayerOpeningListener, IPlayerBufferingListener, IPlayerImageReadyListener, IPlayerPreparedListener, IPlayerPlayingListener, IPlayerPausedListener, IPlayerStoppedListener, IPlayerEndReachedListener, IPlayerEncounteredErrorListener
{
	[Token(Token = "0x40010A9")]
	private const string NGDOAMKCLKO = "BUFFERING";

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40010AA")]
	[SerializeField]
	private RawImage _videoImage;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010AB")]
	[SerializeField]
	private InputField _videoPath;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40010AC")]
	[SerializeField]
	private Text _playButtonText;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010AD")]
	[SerializeField]
	private Slider _volume;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40010AE")]
	[SerializeField]
	private Slider _rate;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010AF")]
	[SerializeField]
	private Text _timeText;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40010B0")]
	[SerializeField]
	private Slider _rewind;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010B1")]
	[SerializeField]
	private Text _debug;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40010B2")]
	[SerializeField]
	private Button _snapshot;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010B3")]
	[HideInInspector]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40010B4")]
	private long HPLHPABEILI;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40010B5")]
	private long PBJIBFFMDHJ;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40010B6")]
	private IEnumerator GMOOLDHHKGK;

	[Token(Token = "0x6004FA0")]
	[Address(RVA = "0xE4681F", Offset = "0xE4681F", VA = "0xE4681F")]
	private void FKNNFEDBCGJ()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
		}
	}

	[Token(Token = "0x6004FA1")]
	[Address(RVA = "0xE46CB1", Offset = "0xE46CB1", VA = "0xE46CB1")]
	public void OGAMFMGMLKP()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FA2")]
	[Address(RVA = "0xE46E3D", Offset = "0xE46E3D", VA = "0xE46E3D")]
	private void FEOFLFOPOIB(long DNMGIDCMPAK)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		string text2 = default;
		string text = (string)0 + text2;
		if (text2 != null)
		{
		}
	}

	[Token(Token = "0x6004FA3")]
	[Address(RVA = "0xE4707E", Offset = "0xE4707E", VA = "0xE4707E")]
	private void BCIIBLKDIDD()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
		}
	}

	[Token(Token = "0x6004FA4")]
	[Address(RVA = "0xE473A3", Offset = "0xE473A3", VA = "0xE473A3")]
	private void KOALFFOBDNK(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6004FA5")]
	[Address(RVA = "0xE473F6", Offset = "0xE473F6", VA = "0xE473F6")]
	private IEnumerator GGACIHDPGNK()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6004FA6")]
	[Address(RVA = "0xE4748F", Offset = "0xE4748F", VA = "0xE4748F")]
	private void ANNGKKBHMDD()
	{
	}

	[Token(Token = "0x6004FA7")]
	[Address(RVA = "0xE4764A", Offset = "0xE4764A", VA = "0xE4764A", Slot = "13")]
	public void CBHADBADIOA()
	{
		object obj = default;
		if (obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x6004FA8")]
	[Address(RVA = "0xE47917", Offset = "0xE47917", VA = "0xE47917")]
	public UMPUIExample()
	{
	}

	[Token(Token = "0x6004FA9")]
	[Address(RVA = "0xE47947", Offset = "0xE47947", VA = "0xE47947")]
	public void NPNHIAFOLND()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FAA")]
	[Address(RVA = "0xE47A80", Offset = "0xE47A80", VA = "0xE47A80")]
	public void KHFDLHNKJIO()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		int num2 = 0;
	}

	[Token(Token = "0x6004FAB")]
	[Address(RVA = "0xE4806F", Offset = "0xE4806F", VA = "0xE4806F", Slot = "14")]
	public void LMBDMGEKIOO()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FAC")]
	[Address(RVA = "0xE480DE", Offset = "0xE480DE", VA = "0xE480DE", Slot = "6")]
	public void OnPlayerImageReady(Texture2D JPMNLNNDPFE)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6004FAD")]
	[Address(RVA = "0xE483D2", Offset = "0xE483D2", VA = "0xE483D2")]
	private void MHHGLAINFOD()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6004FAE")]
	[Address(RVA = "0xE48541", Offset = "0xE48541", VA = "0xE48541", Slot = "15")]
	public void OnPlayerPositionChanged(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x6004FAF")]
	[Address(RVA = "0xE48596", Offset = "0xE48596", VA = "0xE48596", Slot = "16")]
	public void OJPALEKLDLL()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FB0")]
	[Address(RVA = "0xE488C8", Offset = "0xE488C8", VA = "0xE488C8", Slot = "17")]
	public void OMEPGJGAAJD()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x6004FB1")]
	[Address(RVA = "0xE4898A", Offset = "0xE4898A", VA = "0xE4898A")]
	private void CDBOFPACBIN(long DNMGIDCMPAK)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		string text2 = default;
		string text = (string)0 + text2;
		if (text2 != null)
		{
		}
	}

	[Token(Token = "0x6004FB2")]
	[Address(RVA = "0xE48BCB", Offset = "0xE48BCB", VA = "0xE48BCB")]
	public void FOKOCPADBHE()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		int num2 = 0;
		num2++;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		int num3 = 0;
	}

	[Token(Token = "0x6004FB3")]
	[Address(RVA = "0xE491C5", Offset = "0xE491C5", VA = "0xE491C5")]
	public void BEJGMDGPLCJ()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FB4")]
	[Address(RVA = "0xE49351", Offset = "0xE49351", VA = "0xE49351")]
	private void OFJAMKEHCAL(bool KACHNNPBLHG)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		if ((object)gameObject2 == null)
		{
		}
	}

	[Token(Token = "0x6004FB5")]
	[Address(RVA = "0xE49485", Offset = "0xE49485", VA = "0xE49485")]
	public void LICFLFAOPPL()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FB6")]
	[Address(RVA = "0xE4960F", Offset = "0xE4960F", VA = "0xE4960F", Slot = "18")]
	public void MGHMBCGDDGJ()
	{
		object obj = default;
		if (obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x6004FB7")]
	[Address(RVA = "0xE4977A", Offset = "0xE4977A", VA = "0xE4977A")]
	private void GPNKMHBHDAB()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6004FB8")]
	[Address(RVA = "0xE498E9", Offset = "0xE498E9", VA = "0xE498E9", Slot = "19")]
	public void CKBGFNOMKJD(Texture2D JPMNLNNDPFE)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6004FB9")]
	[Address(RVA = "0xE495BC", Offset = "0xE495BC", VA = "0xE495BC")]
	private void LMGLGKDDLOP(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6004FBA")]
	[Address(RVA = "0xE49D11", Offset = "0xE49D11", VA = "0xE49D11", Slot = "20")]
	public void CMGBKPEBKHL(long EJLBENMGNOG)
	{
	}

	[Token(Token = "0x6004FBB")]
	[Address(RVA = "0xE49D3D", Offset = "0xE49D3D", VA = "0xE49D3D")]
	public void OnPlayClick()
	{
		bool flag = default;
		bool flag2 = default;
		if (!flag || flag2)
		{
			int num = 0;
			bool flag3 = default;
			if (!flag3)
			{
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
				if (false)
				{
				}
			}
		}
		bool flag4 = default;
		if (!flag4)
		{
		}
	}

	[Token(Token = "0x6004FBC")]
	[Address(RVA = "0xE49F3D", Offset = "0xE49F3D", VA = "0xE49F3D", Slot = "10")]
	public void OnPlayerStopped()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FBD")]
	[Address(RVA = "0xE49FAC", Offset = "0xE49FAC", VA = "0xE49FAC", Slot = "21")]
	public void OLDJIKKLANM()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FBE")]
	[Address(RVA = "0xE4A01B", Offset = "0xE4A01B", VA = "0xE4A01B", Slot = "22")]
	public void DMNEEEJDKKP()
	{
		object obj = default;
		if (obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x6004FBF")]
	[Address(RVA = "0xE4A186", Offset = "0xE4A186", VA = "0xE4A186", Slot = "12")]
	public void OnPlayerEncounteredError()
	{
		object obj = default;
		if (obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x6004FC0")]
	[Address(RVA = "0xE4A2F1", Offset = "0xE4A2F1", VA = "0xE4A2F1")]
	private void DJJNDGJOGPN(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6004FC1")]
	[Address(RVA = "0xE4A478", Offset = "0xE4A478", VA = "0xE4A478")]
	public void NDIFPPEPLCO()
	{
		bool flag = default;
		bool flag2 = default;
		if (!flag || flag2)
		{
			int num = 0;
			bool flag3 = default;
			if (!flag3)
			{
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
				if (false)
				{
				}
			}
			bool flag4 = default;
			if (!flag4)
			{
				return;
			}
		}
		bool flag5 = default;
		if (!flag5)
		{
		}
	}

	[Token(Token = "0x6004FC2")]
	[Address(RVA = "0xE477B5", Offset = "0xE477B5", VA = "0xE477B5")]
	public void OnStopClick()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		int num2 = 0;
	}

	[Token(Token = "0x6004FC3")]
	[Address(RVA = "0xE4726F", Offset = "0xE4726F", VA = "0xE4726F")]
	private void FOMHCJJFLHA(bool KACHNNPBLHG)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		if ((object)gameObject2 == null)
		{
		}
	}

	[Token(Token = "0x6004FC4")]
	[Address(RVA = "0xE4A6A7", Offset = "0xE4A6A7", VA = "0xE4A6A7")]
	public void GANONHEHLLM()
	{
		bool flag = default;
		bool flag2 = default;
		if (!flag || flag2)
		{
			int num = 0;
			bool flag3 = default;
			if (!flag3)
			{
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
				if (false)
				{
				}
			}
			bool flag4 = default;
			if (!flag4)
			{
				return;
			}
		}
		bool flag5 = default;
		if (!flag5)
		{
		}
	}

	[Token(Token = "0x6004FC5")]
	[Address(RVA = "0xE4A8D6", Offset = "0xE4A8D6", VA = "0xE4A8D6", Slot = "5")]
	public void OnPlayerBuffering(float MEJDKGOMNPG)
	{
		//IL_0015: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		bool flag = default;
		if (!flag)
		{
			int num = 0;
			string text = string.Concat(num, flag, num);
		}
		Debug.Log(0);
	}

	[Token(Token = "0x6004FC6")]
	[Address(RVA = "0xE4AAF4", Offset = "0xE4AAF4", VA = "0xE4AAF4", Slot = "23")]
	public void OPEKELFENCJ(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6004FC7")]
	[Address(RVA = "0xE4ADA0", Offset = "0xE4ADA0", VA = "0xE4ADA0")]
	public void HNJMPPLPKDM()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x6004FC8")]
	[Address(RVA = "0xE4AFC5", Offset = "0xE4AFC5", VA = "0xE4AFC5", Slot = "24")]
	public void BJFPCFDGEPE()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FC9")]
	[Address(RVA = "0xE49BDD", Offset = "0xE49BDD", VA = "0xE49BDD")]
	private void OEJJOAMOJPF(bool KACHNNPBLHG)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		if ((object)gameObject2 == null)
		{
		}
	}

	[Token(Token = "0x6004FCA")]
	[Address(RVA = "0xE4B0A7", Offset = "0xE4B0A7", VA = "0xE4B0A7", Slot = "25")]
	public void CDLPNIJEMOI()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FCB")]
	[Address(RVA = "0xE4B116", Offset = "0xE4B116", VA = "0xE4B116")]
	public void FNOMDGEONEN()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x6004FCC")]
	[Address(RVA = "0xE4B33B", Offset = "0xE4B33B", VA = "0xE4B33B")]
	private void EPAJOIHHANE(long DNMGIDCMPAK)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		string text2 = default;
		string text = (string)0 + text2;
		if (text2 != null)
		{
		}
	}

	[Token(Token = "0x6004FCD")]
	[Address(RVA = "0xE4B57C", Offset = "0xE4B57C", VA = "0xE4B57C", Slot = "26")]
	public void KDFJGEHBJKD(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x6004FCE")]
	[Address(RVA = "0xE4B5D1", Offset = "0xE4B5D1", VA = "0xE4B5D1")]
	private void JMJEFAMDILL()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
		}
	}

	[Token(Token = "0x6004FCF")]
	[Address(RVA = "0xE4B92F", Offset = "0xE4B92F", VA = "0xE4B92F", Slot = "27")]
	public void JBOBOMPJOGB()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FD0")]
	[Address(RVA = "0xE4B99E", Offset = "0xE4B99E", VA = "0xE4B99E", Slot = "28")]
	public void EBAGNFCBNIK()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FD1")]
	[Address(RVA = "0xE4BA0D", Offset = "0xE4BA0D", VA = "0xE4BA0D")]
	private void EDKFEGNINND()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6004FD2")]
	[Address(RVA = "0xE4BB7C", Offset = "0xE4BB7C", VA = "0xE4BB7C")]
	private void CLHOFNJLBLN(long GEINKBMMOPF)
	{
		//IL_0025: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num5 = default;
		int num4 = num5;
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x6004FD3")]
	[Address(RVA = "0xE4BDCC", Offset = "0xE4BDCC", VA = "0xE4BDCC")]
	public void OnSnapshotClick()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x6004FD4")]
	[Address(RVA = "0xE4BF9E", Offset = "0xE4BF9E", VA = "0xE4BF9E")]
	private void CPEDKKOGDCF(long GEINKBMMOPF)
	{
		//IL_0025: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num5 = default;
		int num4 = num5;
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x6004FD5")]
	[Address(RVA = "0xE4C1EE", Offset = "0xE4C1EE", VA = "0xE4C1EE")]
	public void AHILIHBFPOF()
	{
		bool flag = default;
		bool flag2 = default;
		if (!flag || flag2)
		{
			int num = 0;
			bool flag3 = default;
			if (!flag3)
			{
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
				if (false)
				{
				}
			}
			bool flag4 = default;
			if (!flag4)
			{
				return;
			}
		}
		bool flag5 = default;
		if (!flag5)
		{
		}
	}

	[Token(Token = "0x6004FD6")]
	[Address(RVA = "0xE4C41D", Offset = "0xE4C41D", VA = "0xE4C41D")]
	public void BKAOBMFHLBA()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x6004FD7")]
	[Address(RVA = "0xE4B7C0", Offset = "0xE4B7C0", VA = "0xE4B7C0")]
	private void IABHCMBNOND()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6004FD8")]
	[Address(RVA = "0xE4C5EF", Offset = "0xE4C5EF", VA = "0xE4C5EF")]
	private void DJAFCOLAANN()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
		}
	}

	[Token(Token = "0x6004FD9")]
	[Address(RVA = "0xE4C7DE", Offset = "0xE4C7DE", VA = "0xE4C7DE")]
	public void OnVolumeChanged()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FDA")]
	[Address(RVA = "0xE4C917", Offset = "0xE4C917", VA = "0xE4C917", Slot = "29")]
	public void GBEJMMMJNEJ()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FDB")]
	[Address(RVA = "0xE4C986", Offset = "0xE4C986", VA = "0xE4C986", Slot = "30")]
	public void ILHNCKCEFAK(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6004FDC")]
	[Address(RVA = "0xE4CC32", Offset = "0xE4CC32", VA = "0xE4CC32")]
	private void BOPELIPPBEB(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6004FDD")]
	[Address(RVA = "0xE4CC85", Offset = "0xE4CC85", VA = "0xE4CC85", Slot = "31")]
	public void PEIFGBOLOLG(Texture2D JPMNLNNDPFE)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6004FDE")]
	[Address(RVA = "0xE4CF79", Offset = "0xE4CF79", VA = "0xE4CF79", Slot = "7")]
	public void OnPlayerPrepared(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6004FDF")]
	[Address(RVA = "0xE4D225", Offset = "0xE4D225", VA = "0xE4D225")]
	public void PLNDLILBPMJ()
	{
		bool flag = default;
		bool flag2 = default;
		if (!flag || flag2)
		{
			int num = 0;
			bool flag3 = default;
			if (!flag3)
			{
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
				if (false)
				{
				}
			}
			bool flag4 = default;
			if (!flag4)
			{
				return;
			}
		}
		bool flag5 = default;
		if (!flag5)
		{
		}
	}

	[Token(Token = "0x6004FE0")]
	[Address(RVA = "0xE4D454", Offset = "0xE4D454", VA = "0xE4D454")]
	public void FENJKFPDHFK()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FE1")]
	[Address(RVA = "0xE4D58D", Offset = "0xE4D58D", VA = "0xE4D58D", Slot = "32")]
	public void GBNFMHEJPEI()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FE2")]
	[Address(RVA = "0xE4D5FC", Offset = "0xE4D5FC", VA = "0xE4D5FC")]
	public void GCFHEJGLOKE()
	{
		bool flag = default;
		bool flag2 = default;
		if (!flag || flag2)
		{
			int num = 0;
			bool flag3 = default;
			if (!flag3)
			{
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
				if (false)
				{
				}
			}
			bool flag4 = default;
			if (!flag4)
			{
				return;
			}
		}
		bool flag5 = default;
		if (!flag5)
		{
		}
	}

	[Token(Token = "0x6004FE3")]
	[Address(RVA = "0xE4D82B", Offset = "0xE4D82B", VA = "0xE4D82B")]
	public void ABGCKEPAOKI()
	{
	}

	[Token(Token = "0x6004FE4")]
	[Address(RVA = "0xE4D8AF", Offset = "0xE4D8AF", VA = "0xE4D8AF", Slot = "33")]
	public void NJGDENDGLMP()
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6004FE5")]
	[Address(RVA = "0xE4D98C", Offset = "0xE4D98C", VA = "0xE4D98C")]
	private void LIDMNHGBHPD(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6004FE6")]
	[Address(RVA = "0xE4D9DF", Offset = "0xE4D9DF", VA = "0xE4D9DF", Slot = "34")]
	public void FOPFMCJJHKO(float MEJDKGOMNPG)
	{
		//IL_0015: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		bool flag = default;
		if (!flag)
		{
			int num = 0;
			string text = string.Concat(num, flag, num);
		}
		Debug.Log(0);
	}

	[Token(Token = "0x6004FE7")]
	[Address(RVA = "0xE4DBFD", Offset = "0xE4DBFD", VA = "0xE4DBFD")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6004FE8")]
	[Address(RVA = "0xE4DC49", Offset = "0xE4DC49", VA = "0xE4DC49")]
	public void OnPositionChanged()
	{
	}

	[Token(Token = "0x6004FE9")]
	[Address(RVA = "0xE4DCCD", Offset = "0xE4DCCD", VA = "0xE4DCCD")]
	public void OJEADNPMMHH()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x6004FEA")]
	[Address(RVA = "0xE474DB", Offset = "0xE474DB", VA = "0xE474DB")]
	private void EEMBCKGMGEA()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6004FEB")]
	[Address(RVA = "0xE4DE9F", Offset = "0xE4DE9F", VA = "0xE4DE9F")]
	public void GKJLNBKNPFD()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x6004FEC")]
	[Address(RVA = "0xE47BDC", Offset = "0xE47BDC", VA = "0xE47BDC")]
	private void AKABECHHOCF(long DNMGIDCMPAK)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		string text2 = default;
		string text = (string)0 + text2;
		if (text2 != null)
		{
		}
	}

	[Token(Token = "0x6004FED")]
	[Address(RVA = "0xE4E071", Offset = "0xE4E071", VA = "0xE4E071")]
	private void Awake()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
		}
	}

	[Token(Token = "0x6004FEE")]
	[Address(RVA = "0xE46A0E", Offset = "0xE46A0E", VA = "0xE46A0E")]
	private void BGFOEHIMPKM()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6004FEF")]
	[Address(RVA = "0xE4E260", Offset = "0xE4E260", VA = "0xE4E260")]
	public void ODGEKLEICBM()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FF0")]
	[Address(RVA = "0xE4E399", Offset = "0xE4E399", VA = "0xE4E399", Slot = "35")]
	public void HLLCAJFOFCL()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FF1")]
	[Address(RVA = "0xE4E416", Offset = "0xE4E416", VA = "0xE4E416", Slot = "36")]
	public void PMAMAOHOCMD(long EJLBENMGNOG)
	{
	}

	[Token(Token = "0x6004FF2")]
	[Address(RVA = "0xE4E442", Offset = "0xE4E442", VA = "0xE4E442")]
	private void JFBICIGKJMJ(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6004FF3")]
	[Address(RVA = "0xE4E495", Offset = "0xE4E495", VA = "0xE4E495")]
	private void NJMKMLDLHON()
	{
	}

	[Token(Token = "0x6004FF4")]
	[Address(RVA = "0xE4E4E1", Offset = "0xE4E4E1", VA = "0xE4E4E1", Slot = "37")]
	public void CLBGBLPENOH()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FF5")]
	[Address(RVA = "0xE4E550", Offset = "0xE4E550", VA = "0xE4E550", Slot = "38")]
	public void KONPCKICDAN()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FF6")]
	[Address(RVA = "0xE4E5CD", Offset = "0xE4E5CD", VA = "0xE4E5CD", Slot = "8")]
	public void OnPlayerPlaying()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FF7")]
	[Address(RVA = "0xE4E6AE", Offset = "0xE4E6AE", VA = "0xE4E6AE")]
	private void CCLJOCCIAFJ()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
		}
	}

	[Token(Token = "0x6004FF8")]
	[Address(RVA = "0xE4E89F", Offset = "0xE4E89F", VA = "0xE4E89F")]
	private void CJEBFJGFEOE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
		}
	}

	[Token(Token = "0x6004FF9")]
	[Address(RVA = "0xE4EA8E", Offset = "0xE4EA8E", VA = "0xE4EA8E", Slot = "39")]
	public void OCJDJKLFONA(Texture2D JPMNLNNDPFE)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6004FFA")]
	[Address(RVA = "0xE48F73", Offset = "0xE48F73", VA = "0xE48F73")]
	private void BJOMMLFAONA(long GEINKBMMOPF)
	{
		//IL_0026: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num4 = default;
		int num3 = num4;
		num3++;
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x6004FFB")]
	[Address(RVA = "0xE4ED82", Offset = "0xE4ED82", VA = "0xE4ED82")]
	public void PCNOCEJKBMA()
	{
	}

	[Token(Token = "0x6004FFC")]
	[Address(RVA = "0xE4EE06", Offset = "0xE4EE06", VA = "0xE4EE06", Slot = "40")]
	public void CBNCHFMKGNH()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FFD")]
	[Address(RVA = "0xE4EE83", Offset = "0xE4EE83", VA = "0xE4EE83", Slot = "41")]
	public void ECDKMCLEJMJ()
	{
		int num = 0;
	}

	[Token(Token = "0x6004FFE")]
	[Address(RVA = "0xE4EEF2", Offset = "0xE4EEF2", VA = "0xE4EEF2")]
	private void CFLDCEFAJAC(long DNMGIDCMPAK)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		string text2 = default;
		string text = (string)0 + text2;
		if (text2 != null)
		{
		}
	}

	[Token(Token = "0x6004FFF")]
	[Address(RVA = "0xE4F133", Offset = "0xE4F133", VA = "0xE4F133", Slot = "42")]
	public void KNLHPGNBOKH()
	{
		int num = 0;
	}

	[Token(Token = "0x6005000")]
	[Address(RVA = "0xE4F1A2", Offset = "0xE4F1A2", VA = "0xE4F1A2", Slot = "43")]
	public void NOMBCGJDACJ(long EJLBENMGNOG)
	{
	}

	[Token(Token = "0x6005001")]
	[Address(RVA = "0xE4F1CE", Offset = "0xE4F1CE", VA = "0xE4F1CE")]
	public void OnRateChanged()
	{
		int num = 0;
	}

	[Token(Token = "0x6005002")]
	[Address(RVA = "0xE4F305", Offset = "0xE4F305", VA = "0xE4F305")]
	public void PMCDDJELLNK()
	{
	}

	[Token(Token = "0x6005003")]
	[Address(RVA = "0xE4F389", Offset = "0xE4F389", VA = "0xE4F389", Slot = "44")]
	public void EJLFLFKMPDK(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x6005004")]
	[Address(RVA = "0xE4F3DE", Offset = "0xE4F3DE", VA = "0xE4F3DE")]
	public void EHJILAJFDMO()
	{
		int num = 0;
	}

	[Token(Token = "0x6005005")]
	[Address(RVA = "0xE4F515", Offset = "0xE4F515", VA = "0xE4F515", Slot = "45")]
	public void LPMBBHOJJEG(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x6005006")]
	[Address(RVA = "0xE4A344", Offset = "0xE4A344", VA = "0xE4A344")]
	private void OGJPDPDBAJH(bool KACHNNPBLHG)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		if ((object)gameObject2 == null)
		{
		}
	}

	[Token(Token = "0x6005007")]
	[Address(RVA = "0xE4F56A", Offset = "0xE4F56A", VA = "0xE4F56A")]
	public void NGPJMLOFCKK()
	{
		int num = 0;
	}

	[Token(Token = "0x6005008")]
	[Address(RVA = "0xE4F6A1", Offset = "0xE4F6A1", VA = "0xE4F6A1", Slot = "46")]
	public void PBMNNDLOIPN(Texture2D JPMNLNNDPFE)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6005009")]
	[Address(RVA = "0xE4F995", Offset = "0xE4F995", VA = "0xE4F995", Slot = "47")]
	public void OnPlayerTimeChanged(long EJLBENMGNOG)
	{
	}

	[Token(Token = "0x600500A")]
	[Address(RVA = "0xE4F9C1", Offset = "0xE4F9C1", VA = "0xE4F9C1", Slot = "48")]
	public void IJOFHJLNNGE()
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x600500B")]
	[Address(RVA = "0xE4FA9E", Offset = "0xE4FA9E", VA = "0xE4FA9E", Slot = "49")]
	public void KDNAAIAJDDI(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x600500C")]
	[Address(RVA = "0xE4FAF3", Offset = "0xE4FAF3", VA = "0xE4FAF3", Slot = "50")]
	public void HKEDELFONHD(float MEJDKGOMNPG)
	{
		//IL_0015: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		bool flag = default;
		if (!flag)
		{
			int num = 0;
			string text = string.Concat(num, flag, num);
		}
		Debug.Log(0);
	}

	[Token(Token = "0x600500D")]
	[Address(RVA = "0xE48677", Offset = "0xE48677", VA = "0xE48677")]
	private void DKENIGBMIFM(long GEINKBMMOPF)
	{
		//IL_0029: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num5 = default;
		int num4 = num5;
		num4++;
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x600500E")]
	[Address(RVA = "0xE4FD11", Offset = "0xE4FD11", VA = "0xE4FD11", Slot = "51")]
	public void EICJONNLHII(float MEJDKGOMNPG)
	{
		//IL_0015: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		bool flag = default;
		if (!flag)
		{
			int num = 0;
			string text = string.Concat(num, flag, num);
		}
		Debug.Log(0);
	}

	[Token(Token = "0x600500F")]
	[Address(RVA = "0xE4FF2F", Offset = "0xE4FF2F", VA = "0xE4FF2F", Slot = "52")]
	public void KGHOHPCOBNL()
	{
		int num = 0;
	}

	[Token(Token = "0x6005010")]
	[Address(RVA = "0xE50259", Offset = "0xE50259", VA = "0xE50259", Slot = "53")]
	public void OLHJDLHEPNB(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6005011")]
	[Address(RVA = "0xE50505", Offset = "0xE50505", VA = "0xE50505")]
	private void JAGEKJDKLOK()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6005012")]
	[Address(RVA = "0xE50674", Offset = "0xE50674", VA = "0xE50674")]
	private void CNNNMFPMAHJ(long GEINKBMMOPF)
	{
		//IL_0026: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num4 = default;
		int num3 = num4;
		num3++;
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x6005013")]
	[Address(RVA = "0xE4B2E8", Offset = "0xE4B2E8", VA = "0xE4B2E8")]
	private void CLFAIKDFPMF(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6005014")]
	[Address(RVA = "0xE509FA", Offset = "0xE509FA", VA = "0xE509FA", Slot = "54")]
	public void NJHCPFMCLIH()
	{
		int num = 0;
	}

	[Token(Token = "0x6005015")]
	[Address(RVA = "0xE50A69", Offset = "0xE50A69", VA = "0xE50A69")]
	public void NHKPALHFDPG()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x6005016")]
	[Address(RVA = "0xE50C3B", Offset = "0xE50C3B", VA = "0xE50C3B")]
	public void AFPGEJONNGC()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6005017")]
	[Address(RVA = "0xE50D9D", Offset = "0xE50D9D", VA = "0xE50D9D", Slot = "9")]
	public void OnPlayerPaused()
	{
		int num = 0;
	}

	[Token(Token = "0x6005018")]
	[Address(RVA = "0xE50E0C", Offset = "0xE50E0C", VA = "0xE50E0C", Slot = "55")]
	public void GCAMHKMLDHJ()
	{
		int num = 0;
	}

	[Token(Token = "0x6005019")]
	[Address(RVA = "0xE50E7B", Offset = "0xE50E7B", VA = "0xE50E7B", Slot = "56")]
	public void MANPPJJCJFE()
	{
		int num = 0;
	}

	[Token(Token = "0x600501A")]
	[Address(RVA = "0xE50EEA", Offset = "0xE50EEA", VA = "0xE50EEA")]
	private void DBNCBNBFCDC()
	{
	}

	[Token(Token = "0x600501B")]
	[Address(RVA = "0xE508C6", Offset = "0xE508C6", VA = "0xE508C6")]
	private void DJHOJAJNFEA(bool KACHNNPBLHG)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		if ((object)gameObject2 == null)
		{
		}
	}

	[Token(Token = "0x600501C")]
	[Address(RVA = "0xE46B7D", Offset = "0xE46B7D", VA = "0xE46B7D")]
	private void BPBGGNDFGDE(bool KACHNNPBLHG)
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		if ((object)gameObject2 == null)
		{
		}
	}

	[Token(Token = "0x600501D")]
	[Address(RVA = "0xE50F36", Offset = "0xE50F36", VA = "0xE50F36", Slot = "57")]
	public void CLECIFHLDMB(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x600501E")]
	[Address(RVA = "0xE50F8B", Offset = "0xE50F8B", VA = "0xE50F8B")]
	private void EGPOHLDGMKL(long DNMGIDCMPAK)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		string text2 = default;
		string text = (string)0 + text2;
		if (text2 != null)
		{
		}
	}

	[Token(Token = "0x600501F")]
	[Address(RVA = "0xE511CC", Offset = "0xE511CC", VA = "0xE511CC", Slot = "58")]
	public void FOKNEBHDPJP()
	{
		int num = 0;
	}

	[Token(Token = "0x6005020")]
	[Address(RVA = "0xE47E1D", Offset = "0xE47E1D", VA = "0xE47E1D")]
	private void NPPCIIBAJJI(long GEINKBMMOPF)
	{
		//IL_0026: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num4 = default;
		int num3 = num4;
		num3++;
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x6005021")]
	[Address(RVA = "0xE50008", Offset = "0xE50008", VA = "0xE50008")]
	private void GBHIDPHHLAF(long GEINKBMMOPF)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num4 = default;
		int num3 = num4;
		string text2 = default;
		string text = (string)0 + text2;
	}

	[Token(Token = "0x6005022")]
	[Address(RVA = "0xE5123B", Offset = "0xE5123B", VA = "0xE5123B", Slot = "59")]
	public void IJFNBOIDBPA(float MEJDKGOMNPG)
	{
		//IL_0015: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		//IL_000e: Expected Obj, but got I4
		bool flag = default;
		if (!flag)
		{
			int num = 0;
			string text = string.Concat(num, flag, num);
		}
		Debug.Log(0);
	}

	[Token(Token = "0x6005023")]
	[Address(RVA = "0xE51459", Offset = "0xE51459", VA = "0xE51459", Slot = "60")]
	public void IFBMMCIGKDD()
	{
		int num = 0;
	}

	[Token(Token = "0x6005024")]
	[Address(RVA = "0xE514D6", Offset = "0xE514D6", VA = "0xE514D6", Slot = "61")]
	public void HDKHOHAEMBF()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x6005025")]
	[Address(RVA = "0xE51598", Offset = "0xE51598", VA = "0xE51598", Slot = "62")]
	public void IHFAJHMDLGM()
	{
		int num = 0;
	}

	[Token(Token = "0x6005026")]
	[Address(RVA = "0xE51607", Offset = "0xE51607", VA = "0xE51607")]
	private void JHDOHFIOGCE()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6005027")]
	[Address(RVA = "0xE51776", Offset = "0xE51776", VA = "0xE51776", Slot = "63")]
	public void FKJMAHMJBKP(Texture2D JPMNLNNDPFE)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6005028")]
	[Address(RVA = "0xE51A6A", Offset = "0xE51A6A", VA = "0xE51A6A", Slot = "64")]
	public void HCJNFDNNGEH()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x6005029")]
	[Address(RVA = "0xE51B2C", Offset = "0xE51B2C", VA = "0xE51B2C", Slot = "65")]
	public void ONOOHKPDCEE()
	{
		int num = 0;
	}

	[Token(Token = "0x600502A")]
	[Address(RVA = "0xE51B9B", Offset = "0xE51B9B", VA = "0xE51B9B")]
	public void EAEFOIFOLKF()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x600502B")]
	[Address(RVA = "0xE51D6D", Offset = "0xE51D6D", VA = "0xE51D6D")]
	public void KNIHBAAHMOE()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x600502C")]
	[Address(RVA = "0xE51F3F", Offset = "0xE51F3F", VA = "0xE51F3F")]
	public void BCJMGMNDJLN()
	{
		bool flag = default;
		object obj = default;
		if (flag && obj != null)
		{
			int num = 0;
			string persistentDataPath = Application.persistentDataPath;
			int num2 = 0;
			int num3 = 0;
			string persistentDataPath2 = Application.persistentDataPath;
		}
	}

	[Token(Token = "0x600502D")]
	[Address(RVA = "0xE52111", Offset = "0xE52111", VA = "0xE52111", Slot = "66")]
	public void FGFNOHGOEMK()
	{
		int num = 0;
	}

	[Token(Token = "0x600502E")]
	[Address(RVA = "0xE52180", Offset = "0xE52180", VA = "0xE52180", Slot = "67")]
	public void CFLGJIEFOJD()
	{
		int num = 0;
	}

	[Token(Token = "0x600502F")]
	[Address(RVA = "0xE521EF", Offset = "0xE521EF", VA = "0xE521EF")]
	public void LGKOBJODIOG()
	{
		int num = 0;
	}

	[Token(Token = "0x6005030")]
	[Address(RVA = "0xE4AF72", Offset = "0xE4AF72", VA = "0xE4AF72")]
	private void HAMPJHJLOIH(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6005031")]
	[Address(RVA = "0xE52328", Offset = "0xE52328", VA = "0xE52328")]
	public void LADOONCIIOI()
	{
		int num = 0;
	}

	[Token(Token = "0x6005032")]
	[Address(RVA = "0xE5245F", Offset = "0xE5245F", VA = "0xE5245F", Slot = "68")]
	public void BDMBDENOLPI(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6005033")]
	[Address(RVA = "0xE5270B", Offset = "0xE5270B", VA = "0xE5270B", Slot = "4")]
	public void OnPlayerOpening()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x6005034")]
	[Address(RVA = "0xE527C7", Offset = "0xE527C7", VA = "0xE527C7")]
	private void OPHGLPBOEPF()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			if ((object)this == null)
			{
			}
			int num2 = 0;
			GameObject gameObject = default;
			if ((object)gameObject != null && (object)gameObject == null)
			{
				int num3 = 0;
			}
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
		}
	}

	[Token(Token = "0x6005035")]
	[Address(RVA = "0xE48D32", Offset = "0xE48D32", VA = "0xE48D32")]
	private void DJBFPADAFEH(long DNMGIDCMPAK)
	{
		//IL_0022: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		string text2 = default;
		string text = (string)0 + text2;
		if (text2 != null)
		{
		}
	}

	[Token(Token = "0x6005036")]
	[Address(RVA = "0xE529B6", Offset = "0xE529B6", VA = "0xE529B6", Slot = "69")]
	public void EHOBGKIABFK(int HMBFCKKGJKK, int DDAGIAODIAD)
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		Debug.Log(0);
	}

	[Token(Token = "0x6005037")]
	[Address(RVA = "0xE52C62", Offset = "0xE52C62", VA = "0xE52C62", Slot = "70")]
	public void IMPPCPNHLPD()
	{
		int num = 0;
	}

	[Token(Token = "0x6005038")]
	[Address(RVA = "0xE52CD1", Offset = "0xE52CD1", VA = "0xE52CD1")]
	private void AECNNMLFPDE(long GEINKBMMOPF)
	{
		//IL_0033: Expected Obj, but got I4
		int num = 0;
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(0.0);
		if (num == 0)
		{
		}
		int num2 = 0;
		int num4 = default;
		int num3 = num4;
		num3++;
		int num5 = 0;
		int num6 = 0;
		num6++;
		string text2 = default;
		string text = (string)num5 + text2;
	}

	[Token(Token = "0x6005039")]
	[Address(RVA = "0xE52F26", Offset = "0xE52F26", VA = "0xE52F26", Slot = "71")]
	public void EBBLKDAHBFH()
	{
		object obj = default;
		if (obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x600503A")]
	[Address(RVA = "0xE53091", Offset = "0xE53091", VA = "0xE53091", Slot = "72")]
	public void EHHNLFDHEND()
	{
		int num = 0;
	}

	[Token(Token = "0x600503B")]
	[Address(RVA = "0xE53100", Offset = "0xE53100", VA = "0xE53100", Slot = "73")]
	public void KBMAIGGGJGM(float CKJEADCIAHB)
	{
	}

	[Token(Token = "0x600503C")]
	[Address(RVA = "0xE53155", Offset = "0xE53155", VA = "0xE53155")]
	public void PAEJONKODKK()
	{
		int num = 0;
	}

	[Token(Token = "0x600503D")]
	[Address(RVA = "0xE4B034", Offset = "0xE4B034", VA = "0xE4B034")]
	[DebuggerHidden]
	private IEnumerator OAHDDEJIAAF()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600503E")]
	[Address(RVA = "0xE5328E", Offset = "0xE5328E", VA = "0xE5328E", Slot = "74")]
	public void OHJIIOHPCMB()
	{
		int num = 0;
	}

	[Token(Token = "0x600503F")]
	[Address(RVA = "0xE5330B", Offset = "0xE5330B", VA = "0xE5330B")]
	private void HEBILEJBBDE()
	{
		PlayerManagerEvents playerManagerEvents = default;
		if (playerManagerEvents == null)
		{
		}
		if (playerManagerEvents == null)
		{
		}
		PlayerManagerEvents playerManagerEvents2 = default;
		if (playerManagerEvents2 != null)
		{
		}
	}

	[Token(Token = "0x6005040")]
	[Address(RVA = "0xE5347A", Offset = "0xE5347A", VA = "0xE5347A", Slot = "75")]
	public void NFFHFCOHFPM(long EJLBENMGNOG)
	{
	}

	[Token(Token = "0x6005041")]
	[Address(RVA = "0xE534A6", Offset = "0xE534A6", VA = "0xE534A6", Slot = "11")]
	public void OnPlayerEndReached()
	{
		int num = 0;
	}

	[Token(Token = "0x6005042")]
	[Address(RVA = "0xE53523", Offset = "0xE53523", VA = "0xE53523")]
	public void HDCPLGDGJIG()
	{
		int num = 0;
	}

	[Token(Token = "0x6005043")]
	[Address(RVA = "0xE5365C", Offset = "0xE5365C", VA = "0xE5365C")]
	public void PFPLACEPMEO()
	{
		int num = 0;
	}

	[Token(Token = "0x6005044")]
	[Address(RVA = "0xE53793", Offset = "0xE53793", VA = "0xE53793", Slot = "76")]
	public void NGHBGCHAGND()
	{
		object obj = default;
		if (obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x6005045")]
	[Address(RVA = "0xE492FE", Offset = "0xE492FE", VA = "0xE492FE")]
	private void LDJGIEODCDB(string ELDBMMDGMEL)
	{
	}

	[Token(Token = "0x6005046")]
	[Address(RVA = "0xE538FE", Offset = "0xE538FE", VA = "0xE538FE", Slot = "77")]
	public void CIPCPJMBLON()
	{
		object obj = default;
		if (obj != null)
		{
			object obj2 = default;
			if (obj2 != null)
			{
			}
			int num = 0;
			int num2 = 0;
		}
	}

	[Token(Token = "0x6005047")]
	[Address(RVA = "0xE53A69", Offset = "0xE53A69", VA = "0xE53A69")]
	public void DCCCICCIBCD()
	{
	}

	[Token(Token = "0x6005048")]
	[Address(RVA = "0xE46DEA", Offset = "0xE46DEA", VA = "0xE46DEA")]
	private void IBIMHILPDNE(string ELDBMMDGMEL)
	{
	}
}
