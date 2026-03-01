using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001F0 RID: 496
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnDecorateScene : MonoBehaviour
{
	// Token: 0x06002833 RID: 10291 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void kmi()
	{
	}

	// Token: 0x06002834 RID: 10292 RVA: 0x00140078 File Offset: 0x0013E278
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		if (this.is_cost && this.building.data.lv >= int.Parse(this.building.data.clt()))
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgp(), null), a.s(), base.transform.position);
			return;
		}
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().eqq(this.building.data, null);
	}

	// Token: 0x06002835 RID: 10293 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	// Token: 0x06002836 RID: 10294 RVA: 0x0012FD86 File Offset: 0x0012DF86
	public void gho()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
	}

	// Token: 0x06002837 RID: 10295 RVA: 0x00140110 File Offset: 0x0013E310
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		base.GetComponent<InfoMouseEvent>().nym = false;
		UIController.oac.fdj();
	}

	// Token: 0x06002838 RID: 10296 RVA: 0x0012FD86 File Offset: 0x0012DF86
	public void dmt()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
	}

	// Token: 0x06002839 RID: 10297 RVA: 0x0012FD86 File Offset: 0x0012DF86
	public void ikt()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
	}

	// Token: 0x0600283B RID: 10299 RVA: 0x0012FD86 File Offset: 0x0012DF86
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
	}

	// Token: 0x04000B3A RID: 2874
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateController building;

	// Token: 0x04000B3B RID: 2875
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string text;

	// Token: 0x04000B3C RID: 2876
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_cost;
}
