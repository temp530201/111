using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000125 RID: 293
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class QuickHideHotkeyManager : MonoBehaviour
{
	// Token: 0x06001680 RID: 5760 RVA: 0x000C1AA4 File Offset: 0x000BFCA4
	public void ilw()
	{
		if (this.txtQuickHideCustomHotkey != null)
		{
			if (this.isCustomizing)
			{
				this.txtQuickHideCustomHotkey.text = this.cof();
				this.txtQuickHideCustomHotkey.color = this.customizingTextColor;
				return;
			}
			this.txtQuickHideCustomHotkey.text = this.cog();
			this.txtQuickHideCustomHotkey.color = this.normalTextColor;
		}
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x000C1B0C File Offset: 0x000BFD0C
	public void cnw(bool a)
	{
		this.isQuickHideEnabled = a;
		if (a)
		{
			this.coc();
		}
		else if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejq();
		}
		this.coi();
		Debug.Log(a.jpr() + (a ? a.jpt() : a.jps()));
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x000C1B68 File Offset: 0x000BFD68
	private void cob()
	{
		if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
		{
			this.kgx = KeyCode.LeftControl;
			Debug.Log(a.jpu());
			this.coe();
		}
		else if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
		{
			this.kgx = KeyCode.LeftAlt;
			Debug.Log(a.jpv());
			this.coe();
		}
		else if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
		{
			this.kgx = KeyCode.LeftShift;
			Debug.Log(a.jpw());
			this.coe();
		}
		if (this.kgw == KeyCode.None)
		{
			foreach (object obj in Enum.GetValues(typeof(KeyCode)))
			{
				KeyCode keyCode = (KeyCode)obj;
				if (Input.GetKeyDown(keyCode) && !this.kgy.Contains(keyCode) && !this.kgz.Contains(keyCode))
				{
					this.kgw = keyCode;
					Debug.Log(string.Format(a.jpx(), keyCode));
					this.coe();
					break;
				}
			}
		}
		if (this.kgw != KeyCode.None && Input.GetKeyUp(this.kgw))
		{
			Debug.Log(string.Format(a.jpy(), this.kgw));
			this.coa();
			return;
		}
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x000C1CEC File Offset: 0x000BFEEC
	public void gsd()
	{
		if (this.txtQuickHideCustomHotkey != null)
		{
			if (this.isCustomizing)
			{
				this.txtQuickHideCustomHotkey.text = this.cof();
				this.txtQuickHideCustomHotkey.color = this.customizingTextColor;
				return;
			}
			this.txtQuickHideCustomHotkey.text = this.cog();
			this.txtQuickHideCustomHotkey.color = this.normalTextColor;
		}
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x000C1D54 File Offset: 0x000BFF54
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.cnt();
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x000C1D5C File Offset: 0x000BFF5C
	private void eie()
	{
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jpz();
			}
		}
		Debug.Log(a.jqa());
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x000C1DB0 File Offset: 0x000BFFB0
	private void cnv()
	{
		if (this.toggleQuickHide != null)
		{
			this.toggleQuickHide.isOn = this.isQuickHideEnabled;
			this.toggleQuickHide.onValueChanged.AddListener(new UnityAction<bool>(this.cnw));
		}
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			this.btnQuickHideCustomHotkeyEdit.onClick.AddListener(new UnityAction(this.cnx));
		}
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x000C1E22 File Offset: 0x000C0022
	[CompilerGenerated]
	public static QuickHideHotkeyManager eca()
	{
		return QuickHideHotkeyManager.<kgv>k__BackingField;
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x000C1E2C File Offset: 0x000C002C
	public void cod()
	{
		if (!this.isQuickHideEnabled)
		{
			Debug.Log(a.jqb());
			return;
		}
		MainController mainController = MainController.kfg;
		if (((mainController != null) ? mainController.btnSun : null) != null)
		{
			MainController.kfg.btnSun.ehw();
			Debug.Log(a.jqc());
		}
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x000C1D54 File Offset: 0x000BFF54
	private void hsl()
	{
		this.cnt();
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x000C1E80 File Offset: 0x000C0080
	private void coi()
	{
		PlayerPrefs.SetInt(a.jqd(), this.isQuickHideEnabled ? 1 : 0);
		PlayerPrefs.SetInt(a.jqe(), (int)this.primaryKey);
		PlayerPrefs.SetInt(a.jqf(), this.requireCtrl ? 1 : 0);
		PlayerPrefs.SetInt(a.jqg(), this.requireAlt ? 1 : 0);
		PlayerPrefs.SetInt(a.jqh(), this.requireShift ? 1 : 0);
		PlayerPrefs.Save();
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x000C1EFA File Offset: 0x000C00FA
	private void coc()
	{
		if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejp(this.primaryKey, this.requireCtrl, this.requireAlt, this.requireShift);
			return;
		}
		Debug.LogWarning(a.jqi());
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x000C1F38 File Offset: 0x000C0138
	private void coa()
	{
		if (this.kgw != KeyCode.None)
		{
			this.primaryKey = this.kgw;
			this.requireCtrl = this.kgx == KeyCode.LeftControl || this.kgx == KeyCode.RightControl;
			this.requireAlt = this.kgx == KeyCode.LeftAlt || this.kgx == KeyCode.RightAlt;
			this.requireShift = this.kgx == KeyCode.LeftShift || this.kgx == KeyCode.RightShift;
			this.coc();
			this.coi();
			Debug.Log(a.jqj() + this.cog());
		}
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jqk();
			}
		}
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x000C2024 File Offset: 0x000C0224
	private void gon()
	{
		if (this.kgw != KeyCode.None)
		{
			this.primaryKey = this.kgw;
			this.requireCtrl = this.kgx == (KeyCode)(-65) || this.kgx == (KeyCode)(-38);
			this.requireAlt = this.kgx == (KeyCode)31 || this.kgx == (KeyCode)87;
			this.requireShift = this.kgx == (KeyCode)1 || this.kgx == (KeyCode)(-69);
			this.coc();
			this.coi();
			Debug.Log(a.jql() + this.cog());
		}
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jqm();
			}
		}
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x000C20FC File Offset: 0x000C02FC
	private void cnz()
	{
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jqk();
			}
		}
		Debug.Log(a.jqn());
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x000C2150 File Offset: 0x000C0350
	public void dnl(bool a)
	{
		this.isQuickHideEnabled = a;
		if (a)
		{
			this.coc();
		}
		else if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejq();
		}
		this.coi();
		Debug.Log(a.jqo() + (a ? a.jqq() : a.jqp()));
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x000C21AA File Offset: 0x000C03AA
	private void dx()
	{
		if (this.isCustomizing)
		{
			this.cob();
		}
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x000C21BC File Offset: 0x000C03BC
	private void mzq()
	{
		this.isQuickHideEnabled = PlayerPrefs.GetInt(a.jqr(), 1) == 1;
		this.primaryKey = (KeyCode)PlayerPrefs.GetInt(a.jqs(), -59);
		this.requireCtrl = PlayerPrefs.GetInt(a.jqt(), 1) == 1;
		this.requireAlt = PlayerPrefs.GetInt(a.jqu(), 0) == 1;
		this.requireShift = PlayerPrefs.GetInt(a.jqv(), 0) == 1;
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x000C222C File Offset: 0x000C042C
	public void cto()
	{
		this.coj();
		this.cnv();
		this.coe();
		if (this.isQuickHideEnabled)
		{
			this.coc();
		}
		else if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejq();
		}
		Debug.Log(string.Format(a.jqw(), this.isQuickHideEnabled, this.cog()));
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x000C21AA File Offset: 0x000C03AA
	private void elv()
	{
		if (this.isCustomizing)
		{
			this.cob();
		}
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x000C2292 File Offset: 0x000C0492
	public void cnx()
	{
		if (this.isCustomizing)
		{
			this.cnz();
			return;
		}
		this.cny();
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x000C22AC File Offset: 0x000C04AC
	private string coh(KeyCode a)
	{
		if (a <= KeyCode.Escape)
		{
			if (a <= KeyCode.Tab)
			{
				if (a == KeyCode.Backspace)
				{
					return a.jre();
				}
				if (a == KeyCode.Tab)
				{
					return a.jrd();
				}
			}
			else
			{
				if (a == KeyCode.Return)
				{
					return a.jrb();
				}
				if (a == KeyCode.Escape)
				{
					return a.jrc();
				}
			}
		}
		else if (a <= KeyCode.Delete)
		{
			if (a == KeyCode.Space)
			{
				return a.jra();
			}
			if (a == KeyCode.Delete)
			{
				return a.jrf();
			}
		}
		else
		{
			switch (a)
			{
			case KeyCode.UpArrow:
				return a.jrl();
			case KeyCode.DownArrow:
				return a.jrm();
			case KeyCode.RightArrow:
				return a.jro();
			case KeyCode.LeftArrow:
				return a.jrn();
			case KeyCode.Insert:
				return a.jrg();
			case KeyCode.Home:
				return a.jrh();
			case KeyCode.End:
				return a.jri();
			case KeyCode.PageUp:
				return a.jrj();
			case KeyCode.PageDown:
				return a.jrk();
			default:
				switch (a)
				{
				case KeyCode.RightShift:
				case KeyCode.LeftShift:
					return a.jqz();
				case KeyCode.RightControl:
				case KeyCode.LeftControl:
					return a.jqx();
				case KeyCode.RightAlt:
				case KeyCode.LeftAlt:
					return a.jqy();
				}
				break;
			}
		}
		string text = a.ToString();
		if (text.StartsWith(a.jrp()))
		{
			return text.Substring(5);
		}
		return text;
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x000C23EC File Offset: 0x000C05EC
	public void tm()
	{
		this.coj();
		this.cnv();
		this.coe();
		if (this.isQuickHideEnabled)
		{
			this.coc();
		}
		else if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejq();
		}
		Debug.Log(string.Format(a.jrq(), this.isQuickHideEnabled, this.cog()));
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x000C256C File Offset: 0x000C076C
	private void hdt()
	{
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jrr();
			}
		}
		Debug.Log(a.jrs());
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x000C25C0 File Offset: 0x000C07C0
	public void coe()
	{
		if (this.txtQuickHideCustomHotkey != null)
		{
			if (this.isCustomizing)
			{
				this.txtQuickHideCustomHotkey.text = this.cof();
				this.txtQuickHideCustomHotkey.color = this.customizingTextColor;
				return;
			}
			this.txtQuickHideCustomHotkey.text = this.cog();
			this.txtQuickHideCustomHotkey.color = this.normalTextColor;
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x060016A1 RID: 5793 RVA: 0x000C1E22 File Offset: 0x000C0022
	// (set) Token: 0x0600169A RID: 5786 RVA: 0x000C2628 File Offset: 0x000C0828
	public static QuickHideHotkeyManager kgv { get; private set; }

	// Token: 0x0600169B RID: 5787 RVA: 0x000C1D54 File Offset: 0x000BFF54
	private void gac()
	{
		this.cnt();
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x000C2630 File Offset: 0x000C0830
	private void gaf()
	{
		if (this.kgw != KeyCode.None)
		{
			this.primaryKey = this.kgw;
			this.requireCtrl = this.kgx == KeyCode.Hash || this.kgx == (KeyCode)67;
			this.requireAlt = this.kgx == (KeyCode)30 || this.kgx == (KeyCode)85;
			this.requireShift = this.kgx == (KeyCode)30 || this.kgx == (KeyCode)81;
			this.coc();
			this.coi();
			Debug.Log(a.jrt() + this.cog());
		}
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jru();
			}
		}
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x000C2708 File Offset: 0x000C0908
	public void bih()
	{
		this.primaryKey = KeyCode.Greater;
		this.requireCtrl = true;
		this.requireAlt = false;
		this.requireShift = false;
		this.isQuickHideEnabled = true;
		if (this.toggleQuickHide != null)
		{
			this.toggleQuickHide.isOn = this.isQuickHideEnabled;
		}
		this.coi();
		this.coe();
		Debug.Log(a.jrv());
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x000C2770 File Offset: 0x000C0970
	public void cok()
	{
		this.primaryKey = KeyCode.W;
		this.requireCtrl = true;
		this.requireAlt = false;
		this.requireShift = false;
		this.isQuickHideEnabled = true;
		if (this.toggleQuickHide != null)
		{
			this.toggleQuickHide.isOn = this.isQuickHideEnabled;
		}
		this.coi();
		this.coe();
		Debug.Log(a.jrw());
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x000C27D8 File Offset: 0x000C09D8
	public string fvr()
	{
		return string.Format(a.jrx(), new object[]
		{
			this.isQuickHideEnabled,
			this.cog(),
			this.toggleQuickHide != null,
			this.btnQuickHideCustomHotkeyEdit != null,
			this.txtQuickHideCustomHotkey != null,
			GlobalHotkey.lbw != null
		});
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x000C285C File Offset: 0x000C0A5C
	private void dzu()
	{
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jry();
			}
		}
		Debug.Log(a.jrz());
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x000C28B0 File Offset: 0x000C0AB0
	private void ieh()
	{
		this.isQuickHideEnabled = PlayerPrefs.GetInt(a.jsa(), 1) == 1;
		this.primaryKey = (KeyCode)PlayerPrefs.GetInt(a.jsb(), -60);
		this.requireCtrl = PlayerPrefs.GetInt(a.jsc(), 1) == 1;
		this.requireAlt = PlayerPrefs.GetInt(a.jsd(), 0) == 1;
		this.requireShift = PlayerPrefs.GetInt(a.jse(), 0) == 1;
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x000C2628 File Offset: 0x000C0828
	[CompilerGenerated]
	private static void kbg(QuickHideHotkeyManager a)
	{
		QuickHideHotkeyManager.<kgv>k__BackingField = a;
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x000C2920 File Offset: 0x000C0B20
	private void cny()
	{
		this.isCustomizing = true;
		this.kgw = KeyCode.None;
		this.kgx = KeyCode.LeftControl;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jsf();
			}
		}
		Debug.Log(a.jsg());
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x000C2984 File Offset: 0x000C0B84
	private void xv()
	{
		this.isQuickHideEnabled = PlayerPrefs.GetInt(a.jsh(), 1) == 1;
		this.primaryKey = (KeyCode)PlayerPrefs.GetInt(a.jsi(), -98);
		this.requireCtrl = PlayerPrefs.GetInt(a.jsj(), 1) == 1;
		this.requireAlt = PlayerPrefs.GetInt(a.jsk(), 0) == 1;
		this.requireShift = PlayerPrefs.GetInt(a.jsl(), 0) == 1;
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x000C29F4 File Offset: 0x000C0BF4
	public string fmz()
	{
		List<string> list = new List<string>();
		if (this.requireCtrl)
		{
			list.Add(a.jsm());
		}
		if (this.requireAlt)
		{
			list.Add(a.jsn());
		}
		if (this.requireShift)
		{
			list.Add(a.jso());
		}
		list.Add(this.coh(this.primaryKey));
		return string.Join(a.jsp(), list);
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x000C2A60 File Offset: 0x000C0C60
	public void hox()
	{
		if (this.txtQuickHideCustomHotkey != null)
		{
			if (this.isCustomizing)
			{
				this.txtQuickHideCustomHotkey.text = this.cof();
				this.txtQuickHideCustomHotkey.color = this.customizingTextColor;
				return;
			}
			this.txtQuickHideCustomHotkey.text = this.cog();
			this.txtQuickHideCustomHotkey.color = this.normalTextColor;
		}
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x000C1D54 File Offset: 0x000BFF54
	private void msz()
	{
		this.cnt();
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x000C2AC8 File Offset: 0x000C0CC8
	private string cof()
	{
		List<string> list = new List<string>();
		string text = this.coh(this.kgx);
		list.Add(text);
		if (this.kgw == KeyCode.None)
		{
			list.Add(a.jsq());
			return string.Join(a.tu(), list);
		}
		list.Add(this.coh(this.kgw));
		return string.Join(a.tu(), list);
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x000C2B2C File Offset: 0x000C0D2C
	public void vo(bool a)
	{
		this.isQuickHideEnabled = a;
		if (a)
		{
			this.coc();
		}
		else if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejq();
		}
		this.coi();
		Debug.Log(a.jsr() + (a ? a.jst() : a.jss()));
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x000C2B86 File Offset: 0x000C0D86
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (QuickHideHotkeyManager.kgv == null)
		{
			QuickHideHotkeyManager.kgv = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x000C21AA File Offset: 0x000C03AA
	private void jfm()
	{
		if (this.isCustomizing)
		{
			this.cob();
		}
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x000C2BA8 File Offset: 0x000C0DA8
	private void coj()
	{
		this.isQuickHideEnabled = PlayerPrefs.GetInt(a.jqd(), 1) == 1;
		this.primaryKey = (KeyCode)PlayerPrefs.GetInt(a.jqe(), 119);
		this.requireCtrl = PlayerPrefs.GetInt(a.jqf(), 1) == 1;
		this.requireAlt = PlayerPrefs.GetInt(a.jqg(), 0) == 1;
		this.requireShift = PlayerPrefs.GetInt(a.jqh(), 0) == 1;
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x000C2C18 File Offset: 0x000C0E18
	private void kqi()
	{
		this.isCustomizing = false;
		this.coe();
		if (this.btnQuickHideCustomHotkeyEdit != null)
		{
			TextMeshProUGUI componentInChildren = this.btnQuickHideCustomHotkeyEdit.GetComponentInChildren<TextMeshProUGUI>();
			if (componentInChildren != null)
			{
				componentInChildren.text = a.jsu();
			}
		}
		Debug.Log(a.jsv());
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x000C2C6C File Offset: 0x000C0E6C
	private void gbk()
	{
		if (Input.GetKeyDown((KeyCode)89) || Input.GetKeyDown(KeyCode.Alpha5))
		{
			this.kgx = (KeyCode)26;
			Debug.Log(a.jsw());
			this.coe();
		}
		else if (Input.GetKeyDown(KeyCode.Hash) || Input.GetKeyDown((KeyCode)23))
		{
			this.kgx = KeyCode.Dollar;
			Debug.Log(a.jsx());
			this.coe();
		}
		else if (Input.GetKeyDown((KeyCode)85) || Input.GetKeyDown((KeyCode)(-28)))
		{
			this.kgx = (KeyCode)14;
			Debug.Log(a.jsy());
			this.coe();
		}
		if (this.kgw == KeyCode.None)
		{
			foreach (object obj in Enum.GetValues(typeof(KeyCode)))
			{
				KeyCode keyCode = (KeyCode)obj;
				if (Input.GetKeyDown(keyCode) && !this.kgy.Contains(keyCode) && !this.kgz.Contains(keyCode))
				{
					this.kgw = keyCode;
					Debug.Log(string.Format(a.jsz(), keyCode));
					this.coe();
					break;
				}
			}
		}
		if (this.kgw != KeyCode.None && Input.GetKeyUp(this.kgw))
		{
			Debug.Log(string.Format(a.jta(), this.kgw));
			this.coa();
			return;
		}
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x000C2DD4 File Offset: 0x000C0FD4
	public void ers(bool a)
	{
		this.isQuickHideEnabled = a;
		if (a)
		{
			this.coc();
		}
		else if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejq();
		}
		this.coi();
		Debug.Log(a.jtb() + (a ? a.jtd() : a.jtc()));
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x000C2E30 File Offset: 0x000C1030
	public string ejq()
	{
		List<string> list = new List<string>();
		if (this.requireCtrl)
		{
			list.Add(a.jte());
		}
		if (this.requireAlt)
		{
			list.Add(a.jtf());
		}
		if (this.requireShift)
		{
			list.Add(a.jtg());
		}
		list.Add(this.coh(this.primaryKey));
		return string.Join(a.jth(), list);
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x000C2E9C File Offset: 0x000C109C
	public string dah()
	{
		List<string> list = new List<string>();
		if (this.requireCtrl)
		{
			list.Add(a.jti());
		}
		if (this.requireAlt)
		{
			list.Add(a.jtj());
		}
		if (this.requireShift)
		{
			list.Add(a.jtk());
		}
		list.Add(this.coh(this.primaryKey));
		return string.Join(a.jtl(), list);
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x000C2F08 File Offset: 0x000C1108
	public void cnt()
	{
		this.coj();
		this.cnv();
		this.coe();
		if (this.isQuickHideEnabled)
		{
			this.coc();
		}
		else if (GlobalHotkey.lbw != null)
		{
			GlobalHotkey.lbw.ejq();
		}
		Debug.Log(string.Format(a.jtm(), this.isQuickHideEnabled, this.cog()));
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x000C2F70 File Offset: 0x000C1170
	public string cnu()
	{
		return string.Format(a.jtn(), new object[]
		{
			this.isQuickHideEnabled,
			this.cog(),
			this.toggleQuickHide != null,
			this.btnQuickHideCustomHotkeyEdit != null,
			this.txtQuickHideCustomHotkey != null,
			GlobalHotkey.lbw != null
		});
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x000C2FF4 File Offset: 0x000C11F4
	public string cog()
	{
		List<string> list = new List<string>();
		if (this.requireCtrl)
		{
			list.Add(a.jqx());
		}
		if (this.requireAlt)
		{
			list.Add(a.jqy());
		}
		if (this.requireShift)
		{
			list.Add(a.jqz());
		}
		list.Add(this.coh(this.primaryKey));
		return string.Join(a.tu(), list);
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x000C21AA File Offset: 0x000C03AA
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.isCustomizing)
		{
			this.cob();
		}
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x000C3060 File Offset: 0x000C1260
	private void ry()
	{
		this.isQuickHideEnabled = PlayerPrefs.GetInt(a.jto(), 1) == 1;
		this.primaryKey = (KeyCode)PlayerPrefs.GetInt(a.jtp(), -35);
		this.requireCtrl = PlayerPrefs.GetInt(a.jtq(), 1) == 1;
		this.requireAlt = PlayerPrefs.GetInt(a.jtr(), 0) == 1;
		this.requireShift = PlayerPrefs.GetInt(a.jts(), 0) == 1;
	}

	// Token: 0x040006E3 RID: 1763
	[Header("UI组件引用")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleQuickHide;

	// Token: 0x040006E4 RID: 1764
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btnQuickHideCustomHotkeyEdit;

	// Token: 0x040006E5 RID: 1765
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI txtQuickHideCustomHotkey;

	// Token: 0x040006E6 RID: 1766
	[Header("快捷键设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isQuickHideEnabled = true;

	// Token: 0x040006E7 RID: 1767
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public KeyCode primaryKey = KeyCode.W;

	// Token: 0x040006E8 RID: 1768
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool requireCtrl = true;

	// Token: 0x040006E9 RID: 1769
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool requireAlt;

	// Token: 0x040006EA RID: 1770
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool requireShift;

	// Token: 0x040006EB RID: 1771
	[Header("自定义状态")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isCustomizing;

	// Token: 0x040006EC RID: 1772
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color normalTextColor = new Color(0.3773f, 0.2669f, 0.2669f, 1f);

	// Token: 0x040006ED RID: 1773
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color customizingTextColor = Color.green;

	// Token: 0x040006EE RID: 1774
	private KeyCode kgw;

	// Token: 0x040006EF RID: 1775
	private KeyCode kgx = KeyCode.LeftControl;

	// Token: 0x040006F0 RID: 1776
	private readonly HashSet<KeyCode> kgy = new HashSet<KeyCode>
	{
		KeyCode.LeftControl,
		KeyCode.RightControl,
		KeyCode.LeftAlt,
		KeyCode.RightAlt,
		KeyCode.LeftShift,
		KeyCode.RightShift
	};

	// Token: 0x040006F1 RID: 1777
	private readonly HashSet<KeyCode> kgz = new HashSet<KeyCode>
	{
		KeyCode.Mouse0,
		KeyCode.Mouse1,
		KeyCode.Mouse2,
		KeyCode.Mouse3,
		KeyCode.Mouse4,
		KeyCode.Mouse5,
		KeyCode.Mouse6,
		KeyCode.None
	};
}
