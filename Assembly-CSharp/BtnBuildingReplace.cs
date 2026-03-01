using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001ED RID: 493
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnBuildingReplace : MonoBehaviour
{
	// Token: 0x06002804 RID: 10244 RVA: 0x0013F007 File Offset: 0x0013D207
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emd();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002805 RID: 10245 RVA: 0x0013F02C File Offset: 0x0013D22C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x06002806 RID: 10246 RVA: 0x0012E825 File Offset: 0x0012CA25
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002807 RID: 10247 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void cye()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002808 RID: 10248 RVA: 0x0013F007 File Offset: 0x0013D207
	public void px()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emd();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002809 RID: 10249 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void kgc()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600280A RID: 10250 RVA: 0x0013F083 File Offset: 0x0013D283
	public void how()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tyy(), null), a.tyz(), base.transform.position);
	}

	// Token: 0x0600280B RID: 10251 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void odz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600280C RID: 10252 RVA: 0x0013F0C0 File Offset: 0x0013D2C0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tky(), null), a.s(), base.transform.position);
	}

	// Token: 0x0600280E RID: 10254 RVA: 0x0013F007 File Offset: 0x0013D207
	public void oas()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emd();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x0600280F RID: 10255 RVA: 0x0013F007 File Offset: 0x0013D207
	public void ido()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emd();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x0013F007 File Offset: 0x0013D207
	public void oep()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emd();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002811 RID: 10257 RVA: 0x0013F100 File Offset: 0x0013D300
	private void lbd()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x06002812 RID: 10258 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void frm()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x04000B36 RID: 2870
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public BuildingController building;
}
