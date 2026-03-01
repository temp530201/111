using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using Steamworks;
using UnityEngine;

// Token: 0x02000199 RID: 409
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DLCChecker : MonoBehaviour
{
	// Token: 0x06002011 RID: 8209 RVA: 0x00109C61 File Offset: 0x00107E61
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.DLC_DEV_SUPPORT = SteamApps.BIsDlcInstalled(new AppId_t(4136380U));
		Debug.Log(a.osj() + this.DLC_DEV_SUPPORT.ToString());
	}

	// Token: 0x06002012 RID: 8210 RVA: 0x00109C92 File Offset: 0x00107E92
	private void mrn()
	{
		if (Input.GetKeyDown(KeyCode.Plus))
		{
			Debug.Log(a.osk() + this.DLC_DEV_SUPPORT.ToString());
		}
	}

	// Token: 0x06002013 RID: 8211 RVA: 0x00109CB7 File Offset: 0x00107EB7
	private void nxi()
	{
		if (Input.GetKeyDown((KeyCode)(-10)))
		{
			Debug.Log(a.osl() + this.DLC_DEV_SUPPORT.ToString());
		}
	}

	// Token: 0x06002014 RID: 8212 RVA: 0x00109CDC File Offset: 0x00107EDC
	private void ghj()
	{
		if (Input.GetKeyDown((KeyCode)(-57)))
		{
			Debug.Log(a.osm() + this.DLC_DEV_SUPPORT.ToString());
		}
	}

	// Token: 0x06002015 RID: 8213 RVA: 0x00109D01 File Offset: 0x00107F01
	private void hnp()
	{
		this.DLC_DEV_SUPPORT = SteamApps.BIsDlcInstalled(new AppId_t(82U));
		Debug.Log(a.osn() + this.DLC_DEV_SUPPORT.ToString());
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x00109D2F File Offset: 0x00107F2F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F1))
		{
			Debug.Log(a.osj() + this.DLC_DEV_SUPPORT.ToString());
		}
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x00109D57 File Offset: 0x00107F57
	private void hdi()
	{
		if (Input.GetKeyDown((KeyCode)(-59)))
		{
			Debug.Log(a.oso() + this.DLC_DEV_SUPPORT.ToString());
		}
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x00109D7C File Offset: 0x00107F7C
	public void dmb()
	{
		if (UIController.oac == null || UIController.oac.pnSetting == null)
		{
			return;
		}
		Debug.Log(a.osj() + this.DLC_DEV_SUPPORT.ToString());
		PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
		if (this.DLC_DEV_SUPPORT)
		{
			component.toggleDevSupportAltarSkin.transform.parent.gameObject.SetActive(true);
			bool devSupportAltarSkin = component.settingData.devSupportAltarSkin;
			component.toggleDevSupportAltarSkin.isOn = devSupportAltarSkin;
			if (devSupportAltarSkin)
			{
				component.fac(devSupportAltarSkin);
				return;
			}
		}
		else
		{
			component.settingData.devSupportAltarSkin = false;
			component.toggleDevSupportAltarSkin.isOn = false;
			component.toggleDevSupportAltarSkin.transform.parent.gameObject.SetActive(false);
		}
	}

	// Token: 0x04000981 RID: 2433
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool DLC_DEV_SUPPORT;
}
