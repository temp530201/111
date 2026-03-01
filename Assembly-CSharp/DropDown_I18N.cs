using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200000C RID: 12
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DropDown_I18N : MonoBehaviour
{
	// Token: 0x06000047 RID: 71 RVA: 0x00004D14 File Offset: 0x00002F14
	private void bbs()
	{
		if (this.dropdown == null)
		{
			this.dropdown = base.GetComponent<TMP_Dropdown>();
			if (this.dropdown == null)
			{
				Debug.LogError(a.ew() + base.gameObject.name);
				return;
			}
		}
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.ex());
			return;
		}
		this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.uu));
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00004DAC File Offset: 0x00002FAC
	private void fsv()
	{
		if (this.dropdown == null)
		{
			this.dropdown = base.GetComponent<TMP_Dropdown>();
			if (this.dropdown == null)
			{
				Debug.LogError(a.ey() + base.gameObject.name);
				return;
			}
		}
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.ez());
			return;
		}
		this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.uu));
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00004E44 File Offset: 0x00003044
	private void jzr()
	{
		if (this.dropdown == null)
		{
			this.dropdown = base.GetComponent<TMP_Dropdown>();
			if (this.dropdown == null)
			{
				Debug.LogError(a.fa() + base.gameObject.name);
				return;
			}
		}
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.fb());
			return;
		}
		this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.uu));
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00004EDC File Offset: 0x000030DC
	public void uu(int a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.fc());
			return;
		}
		Debug.Log(a.fd() + a.ToString());
		if (a == 0)
		{
			MainController.kfg.i18N_Controller.dhd(fk.English);
		}
		else if (a == 1)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Chinese_simplified);
		}
		else if (a == 2)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Chinese_traditional);
		}
		else if (a == 3)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Japanese);
		}
		else if (a == 4)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Russian);
		}
		else if (a == 5)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Spanish);
		}
		else if (a == 6)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Portuguese);
		}
		else if (a == 7)
		{
			MainController.kfg.i18N_Controller.dhd(fk.German);
		}
		else if (a == 8)
		{
			MainController.kfg.i18N_Controller.dhd(fk.French);
		}
		else if (a == 9)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Polish);
		}
		else if (a == 10)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Korean);
		}
		else if (a == 11)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Italian);
		}
		Debug.Log(a.fe() + this.dropdown.options[a].text);
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(true);
			return;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(false);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000050C8 File Offset: 0x000032C8
	private void jou()
	{
		if (this.dropdown == null)
		{
			this.dropdown = base.GetComponent<TMP_Dropdown>();
			if (this.dropdown == null)
			{
				Debug.LogError(a.ff() + base.gameObject.name);
				return;
			}
		}
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.fg());
			return;
		}
		this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.uu));
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00005160 File Offset: 0x00003360
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.dropdown == null)
		{
			this.dropdown = base.GetComponent<TMP_Dropdown>();
			if (this.dropdown == null)
			{
				Debug.LogError(a.fh() + base.gameObject.name);
				return;
			}
		}
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.fc());
			return;
		}
		this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.uu));
	}

	// Token: 0x0600004E RID: 78 RVA: 0x000051F8 File Offset: 0x000033F8
	public void byq(int a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.fi());
			return;
		}
		Debug.Log(a.fj() + a.ToString());
		if (a == 0)
		{
			MainController.kfg.i18N_Controller.dhd(fk.English);
		}
		else if (a == 1)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Chinese_simplified);
		}
		else if (a == 2)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Chinese_traditional);
		}
		else if (a == 3)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Japanese);
		}
		else if (a == 4)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Russian);
		}
		else if (a == 5)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Spanish);
		}
		else if (a == 6)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Portuguese);
		}
		else if (a == 7)
		{
			MainController.kfg.i18N_Controller.dhd(fk.German);
		}
		else if (a == 8)
		{
			MainController.kfg.i18N_Controller.dhd(fk.French);
		}
		else if (a == -90)
		{
			MainController.kfg.i18N_Controller.dhd(fk.German);
		}
		else if (a == -63)
		{
			MainController.kfg.i18N_Controller.dhd((fk)64);
		}
		else if (a == 2)
		{
			MainController.kfg.i18N_Controller.dhd((fk)12);
		}
		Debug.Log(a.fk() + this.dropdown.options[a].text);
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(true);
			return;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(false);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000053E4 File Offset: 0x000035E4
	public void dlx(int a)
	{
		if (MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			Debug.LogError(a.fl());
			return;
		}
		Debug.Log(a.fm() + a.ToString());
		if (a == 0)
		{
			MainController.kfg.i18N_Controller.dhd(fk.English);
		}
		else if (a == 1)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Chinese_simplified);
		}
		else if (a == 2)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Chinese_traditional);
		}
		else if (a == 3)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Japanese);
		}
		else if (a == 4)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Russian);
		}
		else if (a == 5)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Spanish);
		}
		else if (a == 6)
		{
			MainController.kfg.i18N_Controller.dhd(fk.Portuguese);
		}
		else if (a == 7)
		{
			MainController.kfg.i18N_Controller.dhd(fk.German);
		}
		else if (a == 8)
		{
			MainController.kfg.i18N_Controller.dhd(fk.French);
		}
		else if (a == -96)
		{
			MainController.kfg.i18N_Controller.dhd((fk)(-94));
		}
		else if (a == -56)
		{
			MainController.kfg.i18N_Controller.dhd(fk.French);
		}
		else if (a == -68)
		{
			MainController.kfg.i18N_Controller.dhd((fk)(-53));
		}
		Debug.Log(a.fn() + this.dropdown.options[a].text);
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(true);
			return;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(false);
	}

	// Token: 0x0400002F RID: 47
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TMP_Dropdown dropdown;
}
