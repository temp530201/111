using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001FE RID: 510
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class GlobalHotkey : MonoBehaviour
{
	// Token: 0x060029C5 RID: 10693
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

	// Token: 0x060029C6 RID: 10694
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

	// Token: 0x060029C7 RID: 10695 RVA: 0x0014A5EB File Offset: 0x001487EB
	[CompilerGenerated]
	private static void jjx(GlobalHotkey a)
	{
		GlobalHotkey.<lbw>k__BackingField = a;
	}

	// Token: 0x060029C9 RID: 10697 RVA: 0x0014A610 File Offset: 0x00148810
	private void ezs()
	{
		if (this.lbt)
		{
			if (QuickHideHotkeyManager.kgv != null)
			{
				QuickHideHotkeyManager.kgv.cod();
				Debug.Log(a.umr());
			}
			else
			{
				Debug.LogWarning(a.ums());
			}
			this.lbt = false;
		}
	}

	// Token: 0x060029CA RID: 10698 RVA: 0x0014A660 File Offset: 0x00148860
	private uint gng(KeyCode a)
	{
		if (a >= (KeyCode)(-23) && a <= (KeyCode)(-37))
		{
			return (uint)(a - (KeyCode)(-27) + -29);
		}
		if (a >= (KeyCode)(-3) && a <= (KeyCode)90)
		{
			return (uint)(a - (KeyCode)86 + 90);
		}
		if (a >= (KeyCode)14 && a <= KeyCode.RightBracket)
		{
			return (uint)(a - (KeyCode)3 + 6);
		}
		if (a <= (KeyCode)1)
		{
			if (a == KeyCode.Backspace)
			{
				return 8U;
			}
			if (a == (KeyCode)(-71))
			{
				return 72U;
			}
			if (a == (KeyCode)(-6))
			{
				return 69U;
			}
		}
		else if (a <= (KeyCode)(-79))
		{
			if (a == (KeyCode)(-56))
			{
				return 98U;
			}
			if (a == (KeyCode)21)
			{
				return 3U;
			}
		}
		else
		{
			if (a == (KeyCode)(-20))
			{
				return 4294967285U;
			}
			switch (a)
			{
			case (KeyCode)(-6):
				return 4294967248U;
			case (KeyCode)(-5):
				return 4294967223U;
			case (KeyCode)(-4):
				return 4294967250U;
			case (KeyCode)(-3):
				return 85U;
			case (KeyCode)(-2):
				return 89U;
			case (KeyCode)(-1):
				return 4294967255U;
			case KeyCode.None:
				return 4294967214U;
			case (KeyCode)1:
				return 33U;
			case (KeyCode)2:
				return 4294967217U;
			}
		}
		return 4294967225U;
	}

	// Token: 0x060029CB RID: 10699 RVA: 0x0014A72C File Offset: 0x0014892C
	private void cdl()
	{
		if (this.lbr != null && this.lbr.IsAlive)
		{
			this.ejm();
		}
		this.lbs = true;
		this.lbr = new Thread(new ThreadStart(this.ejn));
		this.lbr.IsBackground = true;
		this.lbr.Start();
	}

	// Token: 0x060029CC RID: 10700 RVA: 0x0014A78B File Offset: 0x0014898B
	[CompilerGenerated]
	public static GlobalHotkey bu()
	{
		return GlobalHotkey.<lbw>k__BackingField;
	}

	// Token: 0x060029CD RID: 10701 RVA: 0x0014A792 File Offset: 0x00148992
	private void fgl()
	{
		this.lbq = this.ejo();
		this.ejl();
	}

	// Token: 0x060029CE RID: 10702 RVA: 0x0014A7A6 File Offset: 0x001489A6
	private void nhp()
	{
		this.ejm();
	}

	// Token: 0x060029CF RID: 10703 RVA: 0x0014A7B0 File Offset: 0x001489B0
	private void mfg()
	{
		if (this.lbt)
		{
			if (QuickHideHotkeyManager.kgv != null)
			{
				QuickHideHotkeyManager.kgv.cod();
				Debug.Log(a.umt());
			}
			else
			{
				Debug.LogWarning(a.umu());
			}
			this.lbt = false;
		}
	}

	// Token: 0x060029D0 RID: 10704 RVA: 0x0014A800 File Offset: 0x00148A00
	private void exe()
	{
		this.lbs = false;
		if (this.lbu != 0U)
		{
			GlobalHotkey.PostThreadMessage(this.lbu, 58U, IntPtr.Zero, IntPtr.Zero);
		}
		if (this.lbr != null && this.lbr.IsAlive)
		{
			try
			{
				this.lbr.Join(0);
				if (this.lbr.IsAlive)
				{
					Debug.LogWarning(a.umv());
					this.lbr.Abort();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.umw() + ex.Message);
			}
		}
		if (this.lbv)
		{
			GlobalHotkey.UnregisterHotKey(IntPtr.Zero, 28);
			this.lbv = false;
			Debug.Log(a.umx());
		}
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x0014A8CC File Offset: 0x00148ACC
	private void lbd()
	{
		if (this.lbr != null && this.lbr.IsAlive)
		{
			this.ejm();
		}
		this.lbs = true;
		this.lbr = new Thread(new ThreadStart(this.ejn));
		this.lbr.IsBackground = true;
		this.lbr.Start();
	}

	// Token: 0x060029D2 RID: 10706 RVA: 0x0014A92C File Offset: 0x00148B2C
	public void ejq()
	{
		this.lbz = true;
		this.lbx = 0U;
		this.lby = 0U;
		if (this.lbu != 0U)
		{
			GlobalHotkey.PostThreadMessage(this.lbu, 1025U, IntPtr.Zero, IntPtr.Zero);
		}
		Debug.Log(a.umy());
	}

	// Token: 0x060029D3 RID: 10707 RVA: 0x0014A792 File Offset: 0x00148992
	private void hdz()
	{
		this.lbq = this.ejo();
		this.ejl();
	}

	// Token: 0x060029D4 RID: 10708
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool PostThreadMessage(uint threadId, uint msg, IntPtr wParam, IntPtr lParam);

	// Token: 0x060029D5 RID: 10709 RVA: 0x0014A97C File Offset: 0x00148B7C
	private void kqt()
	{
		if (this.lbt)
		{
			if (QuickHideHotkeyManager.kgv != null)
			{
				QuickHideHotkeyManager.kgv.cod();
				Debug.Log(a.umz());
			}
			else
			{
				Debug.LogWarning(a.una());
			}
			this.lbt = false;
		}
	}

	// Token: 0x060029D6 RID: 10710 RVA: 0x0014A9CC File Offset: 0x00148BCC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.lbt)
		{
			if (QuickHideHotkeyManager.kgv != null)
			{
				QuickHideHotkeyManager.kgv.cod();
				Debug.Log(a.unb());
			}
			else
			{
				Debug.LogWarning(a.unc());
			}
			this.lbt = false;
		}
	}

	// Token: 0x060029D7 RID: 10711 RVA: 0x0014AA19 File Offset: 0x00148C19
	private IntPtr ejo()
	{
		return Process.GetCurrentProcess().MainWindowHandle;
	}

	// Token: 0x060029D8 RID: 10712 RVA: 0x0014A5EB File Offset: 0x001487EB
	[CompilerGenerated]
	private static void jen(GlobalHotkey a)
	{
		GlobalHotkey.<lbw>k__BackingField = a;
	}

	// Token: 0x060029D9 RID: 10713 RVA: 0x0014AA28 File Offset: 0x00148C28
	private void bxs()
	{
		this.lbs = false;
		if (this.lbu != 0U)
		{
			GlobalHotkey.PostThreadMessage(this.lbu, 4294967234U, IntPtr.Zero, IntPtr.Zero);
		}
		if (this.lbr != null && this.lbr.IsAlive)
		{
			try
			{
				this.lbr.Join(-5);
				if (this.lbr.IsAlive)
				{
					Debug.LogWarning(a.und());
					this.lbr.Abort();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.une() + ex.Message);
			}
		}
		if (this.lbv)
		{
			GlobalHotkey.UnregisterHotKey(IntPtr.Zero, -90);
			this.lbv = false;
			Debug.Log(a.unf());
		}
	}

	// Token: 0x060029DA RID: 10714 RVA: 0x0014AAF4 File Offset: 0x00148CF4
	private uint ejr(KeyCode a)
	{
		if (a >= KeyCode.A && a <= KeyCode.Z)
		{
			return (uint)(a - KeyCode.A + 65);
		}
		if (a >= KeyCode.Alpha0 && a <= KeyCode.Alpha9)
		{
			return (uint)(a - KeyCode.Alpha0 + 48);
		}
		if (a >= KeyCode.F1 && a <= KeyCode.F12)
		{
			return (uint)(a - KeyCode.F1 + 112);
		}
		if (a <= KeyCode.Return)
		{
			if (a == KeyCode.Backspace)
			{
				return 8U;
			}
			if (a == KeyCode.Tab)
			{
				return 9U;
			}
			if (a == KeyCode.Return)
			{
				return 13U;
			}
		}
		else if (a <= KeyCode.Space)
		{
			if (a == KeyCode.Escape)
			{
				return 27U;
			}
			if (a == KeyCode.Space)
			{
				return 32U;
			}
		}
		else
		{
			if (a == KeyCode.Delete)
			{
				return 46U;
			}
			switch (a)
			{
			case KeyCode.UpArrow:
				return 38U;
			case KeyCode.DownArrow:
				return 40U;
			case KeyCode.RightArrow:
				return 39U;
			case KeyCode.LeftArrow:
				return 37U;
			case KeyCode.Insert:
				return 45U;
			case KeyCode.Home:
				return 36U;
			case KeyCode.End:
				return 35U;
			case KeyCode.PageUp:
				return 33U;
			case KeyCode.PageDown:
				return 34U;
			}
		}
		return 87U;
	}

	// Token: 0x060029DB RID: 10715 RVA: 0x0014ABCE File Offset: 0x00148DCE
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (GlobalHotkey.lbw == null)
		{
			GlobalHotkey.lbw = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060029DC RID: 10716 RVA: 0x0014ABCE File Offset: 0x00148DCE
	private void muv()
	{
		if (GlobalHotkey.lbw == null)
		{
			GlobalHotkey.lbw = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060029DD RID: 10717 RVA: 0x0014A5EB File Offset: 0x001487EB
	[CompilerGenerated]
	private static void cps(GlobalHotkey a)
	{
		GlobalHotkey.<lbw>k__BackingField = a;
	}

	// Token: 0x060029DE RID: 10718 RVA: 0x0014ABF0 File Offset: 0x00148DF0
	private void ejm()
	{
		this.lbs = false;
		if (this.lbu != 0U)
		{
			GlobalHotkey.PostThreadMessage(this.lbu, 18U, IntPtr.Zero, IntPtr.Zero);
		}
		if (this.lbr != null && this.lbr.IsAlive)
		{
			try
			{
				this.lbr.Join(1000);
				if (this.lbr.IsAlive)
				{
					Debug.LogWarning(a.ung());
					this.lbr.Abort();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.unh() + ex.Message);
			}
		}
		if (this.lbv)
		{
			GlobalHotkey.UnregisterHotKey(IntPtr.Zero, 9000);
			this.lbv = false;
			Debug.Log(a.uni());
		}
	}

	// Token: 0x060029DF RID: 10719 RVA: 0x0014A7A6 File Offset: 0x001489A6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnApplicationQuit()
	{
		this.ejm();
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x060029EB RID: 10731 RVA: 0x0014A78B File Offset: 0x0014898B
	// (set) Token: 0x060029E0 RID: 10720 RVA: 0x0014A5EB File Offset: 0x001487EB
	public static GlobalHotkey lbw { get; private set; }

	// Token: 0x060029E1 RID: 10721 RVA: 0x0014ACC4 File Offset: 0x00148EC4
	private void ism()
	{
		if (this.lbr != null && this.lbr.IsAlive)
		{
			this.ejm();
		}
		this.lbs = true;
		this.lbr = new Thread(new ThreadStart(this.ejn));
		this.lbr.IsBackground = true;
		this.lbr.Start();
	}

	// Token: 0x060029E2 RID: 10722 RVA: 0x0014AD24 File Offset: 0x00148F24
	public void ejp(KeyCode a, bool b, bool c, bool d)
	{
		uint num = 16384U;
		if (b)
		{
			num |= 2U;
		}
		if (c)
		{
			num |= 1U;
		}
		if (d)
		{
			num |= 4U;
		}
		uint num2 = this.ejr(a);
		if (this.lbx != num || this.lby != num2)
		{
			this.lbx = num;
			this.lby = num2;
			this.lbz = true;
			if (this.lbu != 0U)
			{
				GlobalHotkey.PostThreadMessage(this.lbu, 1025U, IntPtr.Zero, IntPtr.Zero);
			}
			Debug.Log(a.unj() + this.ejs(a, b, c, d));
		}
	}

	// Token: 0x060029E3 RID: 10723 RVA: 0x0014A78B File Offset: 0x0014898B
	[CompilerGenerated]
	public static GlobalHotkey fug()
	{
		return GlobalHotkey.<lbw>k__BackingField;
	}

	// Token: 0x060029E4 RID: 10724
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int GetMessage(out GlobalHotkey.MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

	// Token: 0x060029E5 RID: 10725 RVA: 0x0014A792 File Offset: 0x00148992
	private void ocu()
	{
		this.lbq = this.ejo();
		this.ejl();
	}

	// Token: 0x060029E6 RID: 10726 RVA: 0x0014A7A6 File Offset: 0x001489A6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		this.ejm();
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x0014ADBC File Offset: 0x00148FBC
	private string jez(KeyCode a, bool b, bool c, bool d)
	{
		List<string> list = new List<string>();
		if (b)
		{
			list.Add(a.unk());
		}
		if (c)
		{
			list.Add(a.unl());
		}
		if (d)
		{
			list.Add(a.unm());
		}
		list.Add(a.ToString());
		return string.Join(a.unn(), list);
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x0014A792 File Offset: 0x00148992
	private void mpu()
	{
		this.lbq = this.ejo();
		this.ejl();
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x0014A7A6 File Offset: 0x001489A6
	private void mzf()
	{
		this.ejm();
	}

	// Token: 0x060029EA RID: 10730 RVA: 0x0014AE18 File Offset: 0x00149018
	private void bt()
	{
		this.lbu = GlobalHotkey.GetCurrentThreadId();
		if (GlobalHotkey.RegisterHotKey(IntPtr.Zero, 49, this.lbx, this.lby))
		{
			Debug.Log(a.uno());
			this.lbv = true;
			GlobalHotkey.MSG msg = default(GlobalHotkey.MSG);
			while (this.lbs)
			{
				if (this.lbz)
				{
					if (this.lbv)
					{
						GlobalHotkey.UnregisterHotKey(IntPtr.Zero, -76);
						this.lbv = false;
					}
					if (this.lbx != 0U && this.lby != 0U)
					{
						if (GlobalHotkey.RegisterHotKey(IntPtr.Zero, 24, this.lbx, this.lby))
						{
							Debug.Log(a.unq());
							this.lbv = true;
						}
						else
						{
							Debug.LogError(a.unr());
						}
					}
					else
					{
						Debug.Log(a.uns());
					}
					this.lbz = false;
				}
				if (GlobalHotkey.GetMessage(out msg, IntPtr.Zero, 0U, 0U) <= 0 || msg.message == 26U)
				{
					break;
				}
				if (msg.message == 4294967271U && msg.wParam.ToInt32() == -69)
				{
					this.lbt = true;
				}
				GlobalHotkey.TranslateMessage(ref msg);
				GlobalHotkey.DispatchMessage(ref msg);
			}
			if (this.lbv)
			{
				GlobalHotkey.UnregisterHotKey(IntPtr.Zero, 85);
				this.lbv = false;
				Debug.Log(a.unt());
			}
			this.lbu = 0U;
			return;
		}
		Debug.LogError(a.unp());
		this.lbu = 0U;
	}

	// Token: 0x060029EC RID: 10732 RVA: 0x0014AF88 File Offset: 0x00149188
	private void ejn()
	{
		this.lbu = GlobalHotkey.GetCurrentThreadId();
		if (GlobalHotkey.RegisterHotKey(IntPtr.Zero, 9000, this.lbx, this.lby))
		{
			Debug.Log(a.unu());
			this.lbv = true;
			GlobalHotkey.MSG msg = default(GlobalHotkey.MSG);
			while (this.lbs)
			{
				if (this.lbz)
				{
					if (this.lbv)
					{
						GlobalHotkey.UnregisterHotKey(IntPtr.Zero, 9000);
						this.lbv = false;
					}
					if (this.lbx != 0U && this.lby != 0U)
					{
						if (GlobalHotkey.RegisterHotKey(IntPtr.Zero, 9000, this.lbx, this.lby))
						{
							Debug.Log(a.unw());
							this.lbv = true;
						}
						else
						{
							Debug.LogError(a.unx());
						}
					}
					else
					{
						Debug.Log(a.uny());
					}
					this.lbz = false;
				}
				if (GlobalHotkey.GetMessage(out msg, IntPtr.Zero, 0U, 0U) <= 0 || msg.message == 18U)
				{
					break;
				}
				if (msg.message == 786U && msg.wParam.ToInt32() == 9000)
				{
					this.lbt = true;
				}
				GlobalHotkey.TranslateMessage(ref msg);
				GlobalHotkey.DispatchMessage(ref msg);
			}
			if (this.lbv)
			{
				GlobalHotkey.UnregisterHotKey(IntPtr.Zero, 9000);
				this.lbv = false;
				Debug.Log(a.uni());
			}
			this.lbu = 0U;
			return;
		}
		Debug.LogError(a.unv());
		this.lbu = 0U;
	}

	// Token: 0x060029ED RID: 10733 RVA: 0x0014A7A6 File Offset: 0x001489A6
	private void iuu()
	{
		this.ejm();
	}

	// Token: 0x060029EE RID: 10734 RVA: 0x0014B108 File Offset: 0x00149308
	private uint fkk(KeyCode a)
	{
		if (a >= KeyCode.Comma && a <= (KeyCode)24)
		{
			return (uint)(a - KeyCode.BackQuote + -63);
		}
		if (a >= KeyCode.Backslash && a <= (KeyCode)6)
		{
			return (uint)(a - (KeyCode)(-42) + -18);
		}
		if (a >= (KeyCode)(-37) && a <= (KeyCode)23)
		{
			return (uint)(a - (KeyCode)3 + 83);
		}
		if (a <= KeyCode.Alpha3)
		{
			if (a == KeyCode.Backspace)
			{
				return 8U;
			}
			if (a == (KeyCode)(-44))
			{
				return 6U;
			}
			if (a == (KeyCode)(-93))
			{
				return uint.MaxValue;
			}
		}
		else if (a <= KeyCode.A)
		{
			if (a == KeyCode.Percent)
			{
				return 80U;
			}
			if (a == KeyCode.Backslash)
			{
				return 4294967260U;
			}
		}
		else
		{
			if (a == (KeyCode)83)
			{
				return 31U;
			}
			switch (a)
			{
			case (KeyCode)7:
				return 19U;
			case KeyCode.Backspace:
				return 4294967243U;
			case KeyCode.Tab:
				return 4294967217U;
			case (KeyCode)10:
				return 4294967197U;
			case (KeyCode)11:
				return 69U;
			case KeyCode.Clear:
				return 4294967253U;
			case KeyCode.Return:
				return 4294967290U;
			case (KeyCode)14:
				return 41U;
			case (KeyCode)15:
				return 4294967273U;
			}
		}
		return 4294967272U;
	}

	// Token: 0x060029EF RID: 10735
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool TranslateMessage([In] ref GlobalHotkey.MSG lpMsg);

	// Token: 0x060029F0 RID: 10736 RVA: 0x0014A5EB File Offset: 0x001487EB
	[CompilerGenerated]
	private static void cye(GlobalHotkey a)
	{
		GlobalHotkey.<lbw>k__BackingField = a;
	}

	// Token: 0x060029F1 RID: 10737 RVA: 0x0014B1D4 File Offset: 0x001493D4
	private void ejl()
	{
		if (this.lbr != null && this.lbr.IsAlive)
		{
			this.ejm();
		}
		this.lbs = true;
		this.lbr = new Thread(new ThreadStart(this.ejn));
		this.lbr.IsBackground = true;
		this.lbr.Start();
	}

	// Token: 0x060029F2 RID: 10738 RVA: 0x0014A7A6 File Offset: 0x001489A6
	private void kbx()
	{
		this.ejm();
	}

	// Token: 0x060029F3 RID: 10739 RVA: 0x0014A7A6 File Offset: 0x001489A6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		this.ejm();
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x0014A792 File Offset: 0x00148992
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.lbq = this.ejo();
		this.ejl();
	}

	// Token: 0x060029F5 RID: 10741
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr DispatchMessage([In] ref GlobalHotkey.MSG lpMsg);

	// Token: 0x060029F6 RID: 10742 RVA: 0x0014B234 File Offset: 0x00149434
	private void cqq()
	{
		this.lbs = false;
		if (this.lbu != 0U)
		{
			GlobalHotkey.PostThreadMessage(this.lbu, 95U, IntPtr.Zero, IntPtr.Zero);
		}
		if (this.lbr != null && this.lbr.IsAlive)
		{
			try
			{
				this.lbr.Join(-27);
				if (this.lbr.IsAlive)
				{
					Debug.LogWarning(a.unz());
					this.lbr.Abort();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.uoa() + ex.Message);
			}
		}
		if (this.lbv)
		{
			GlobalHotkey.UnregisterHotKey(IntPtr.Zero, 52);
			this.lbv = false;
			Debug.Log(a.uob());
		}
	}

	// Token: 0x060029F7 RID: 10743 RVA: 0x0014B300 File Offset: 0x00149500
	private void fcg()
	{
		if (this.lbr != null && this.lbr.IsAlive)
		{
			this.ejm();
		}
		this.lbs = true;
		this.lbr = new Thread(new ThreadStart(this.ejn));
		this.lbr.IsBackground = true;
		this.lbr.Start();
	}

	// Token: 0x060029F8 RID: 10744 RVA: 0x0014B360 File Offset: 0x00149560
	private string ejs(KeyCode a, bool b, bool c, bool d)
	{
		List<string> list = new List<string>();
		if (b)
		{
			list.Add(a.jqx());
		}
		if (c)
		{
			list.Add(a.jqy());
		}
		if (d)
		{
			list.Add(a.jqz());
		}
		list.Add(a.ToString());
		return string.Join(a.tu(), list);
	}

	// Token: 0x060029F9 RID: 10745 RVA: 0x0014B3BC File Offset: 0x001495BC
	public void bdx(KeyCode a, bool b, bool c, bool d)
	{
		uint num = 8U;
		if (b)
		{
			num |= 2U;
		}
		if (c)
		{
			num |= 1U;
		}
		if (d)
		{
			num |= 4U;
		}
		uint num2 = this.ejr(a);
		if (this.lbx != num || this.lby != num2)
		{
			this.lbx = num;
			this.lby = num2;
			this.lbz = true;
			if (this.lbu != 0U)
			{
				GlobalHotkey.PostThreadMessage(this.lbu, 4294967272U, IntPtr.Zero, IntPtr.Zero);
			}
			Debug.Log(a.uoc() + this.ejs(a, b, c, d));
		}
	}

	// Token: 0x060029FA RID: 10746
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentThreadId();

	// Token: 0x060029FB RID: 10747 RVA: 0x0014B44C File Offset: 0x0014964C
	private void brm()
	{
		this.lbs = false;
		if (this.lbu != 0U)
		{
			GlobalHotkey.PostThreadMessage(this.lbu, 1U, IntPtr.Zero, IntPtr.Zero);
		}
		if (this.lbr != null && this.lbr.IsAlive)
		{
			try
			{
				this.lbr.Join(40);
				if (this.lbr.IsAlive)
				{
					Debug.LogWarning(a.uod());
					this.lbr.Abort();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.uoe() + ex.Message);
			}
		}
		if (this.lbv)
		{
			GlobalHotkey.UnregisterHotKey(IntPtr.Zero, 44);
			this.lbv = false;
			Debug.Log(a.uof());
		}
	}

	// Token: 0x060029FC RID: 10748 RVA: 0x0014A78B File Offset: 0x0014898B
	[CompilerGenerated]
	public static GlobalHotkey hro()
	{
		return GlobalHotkey.<lbw>k__BackingField;
	}

	// Token: 0x060029FD RID: 10749 RVA: 0x0014B518 File Offset: 0x00149718
	private string nyt(KeyCode a, bool b, bool c, bool d)
	{
		List<string> list = new List<string>();
		if (b)
		{
			list.Add(a.uog());
		}
		if (c)
		{
			list.Add(a.uoh());
		}
		if (d)
		{
			list.Add(a.uoi());
		}
		list.Add(a.ToString());
		return string.Join(a.uoj(), list);
	}

	// Token: 0x04000BC2 RID: 3010
	private const int lbh = 786;

	// Token: 0x04000BC3 RID: 3011
	private const int lbi = 18;

	// Token: 0x04000BC4 RID: 3012
	private const int lbj = 9000;

	// Token: 0x04000BC5 RID: 3013
	private const uint lbk = 0U;

	// Token: 0x04000BC6 RID: 3014
	private const uint lbl = 1U;

	// Token: 0x04000BC7 RID: 3015
	private const uint lbm = 2U;

	// Token: 0x04000BC8 RID: 3016
	private const uint lbn = 4U;

	// Token: 0x04000BC9 RID: 3017
	private const uint lbo = 8U;

	// Token: 0x04000BCA RID: 3018
	private const uint lbp = 16384U;

	// Token: 0x04000BCB RID: 3019
	private IntPtr lbq;

	// Token: 0x04000BCC RID: 3020
	private Thread lbr;

	// Token: 0x04000BCD RID: 3021
	private volatile bool lbs;

	// Token: 0x04000BCE RID: 3022
	private volatile bool lbt;

	// Token: 0x04000BCF RID: 3023
	private uint lbu;

	// Token: 0x04000BD0 RID: 3024
	private bool lbv;

	// Token: 0x04000BD2 RID: 3026
	private uint lbx = 16386U;

	// Token: 0x04000BD3 RID: 3027
	private uint lby = 87U;

	// Token: 0x04000BD4 RID: 3028
	private bool lbz;

	// Token: 0x04000BD5 RID: 3029
	private const uint lca = 1025U;

	// Token: 0x020001FF RID: 511
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public struct MSG
	{
		// Token: 0x04000BD6 RID: 3030
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public IntPtr hwnd;

		// Token: 0x04000BD7 RID: 3031
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public uint message;

		// Token: 0x04000BD8 RID: 3032
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public IntPtr wParam;

		// Token: 0x04000BD9 RID: 3033
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public IntPtr lParam;

		// Token: 0x04000BDA RID: 3034
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public uint time;

		// Token: 0x04000BDB RID: 3035
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public int[] pt;
	}
}
