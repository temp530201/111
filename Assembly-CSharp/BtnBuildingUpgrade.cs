using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001EE RID: 494
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnBuildingUpgrade : MonoBehaviour
{
	// Token: 0x06002813 RID: 10259 RVA: 0x0013F158 File Offset: 0x0013D358
	public void jbb()
	{
		if (this.building.GetComponent<BuildingController>().buildingUnit.level < this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tza(), null), a.tzb(), base.transform.position);
			return;
		}
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
	}

	// Token: 0x06002814 RID: 10260 RVA: 0x0013F214 File Offset: 0x0013D414
	public void vh()
	{
		if (this.building.GetComponent<BuildingController>().buildingUnit.level < this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tzc(), null), a.tzd(), base.transform.position);
			return;
		}
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
	}

	// Token: 0x06002815 RID: 10261 RVA: 0x0013F2CF File Offset: 0x0013D4CF
	public void fmz()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002816 RID: 10262 RVA: 0x0013F2F4 File Offset: 0x0013D4F4
	private void gwi()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x06002817 RID: 10263 RVA: 0x0013F34C File Offset: 0x0013D54C
	public void oil()
	{
		if (this.building.GetComponent<BuildingController>().buildingUnit.level < this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tze(), null), a.tzf(), base.transform.position);
			return;
		}
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
	}

	// Token: 0x06002818 RID: 10264 RVA: 0x0013F408 File Offset: 0x0013D608
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		if (this.building.GetComponent<BuildingController>().buildingUnit.level < this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tzg(), null), a.s(), base.transform.position);
			return;
		}
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().emj(this.building);
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x0013F2CF File Offset: 0x0013D4CF
	public void dut()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x0600281A RID: 10266 RVA: 0x0013F4C4 File Offset: 0x0013D6C4
	private void okg()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x0600281B RID: 10267 RVA: 0x0013F51B File Offset: 0x0013D71B
	public void dmj()
	{
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600281C RID: 10268 RVA: 0x0013F51B File Offset: 0x0013D71B
	public void ekh()
	{
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600281E RID: 10270 RVA: 0x0013F51B File Offset: 0x0013D71B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600281F RID: 10271 RVA: 0x0013F51B File Offset: 0x0013D71B
	public void myd()
	{
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002820 RID: 10272 RVA: 0x0013F2CF File Offset: 0x0013D4CF
	public void lsg()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002821 RID: 10273 RVA: 0x0013F51B File Offset: 0x0013D71B
	public void brd()
	{
		UIController.oac.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002822 RID: 10274 RVA: 0x0013F2CF File Offset: 0x0013D4CF
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002823 RID: 10275 RVA: 0x0013F2CF File Offset: 0x0013D4CF
	public void egu()
	{
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().emc();
		base.GetComponent<InfoMouseEvent>().nym = false;
	}

	// Token: 0x06002824 RID: 10276 RVA: 0x0013F548 File Offset: 0x0013D748
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		base.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
	}

	// Token: 0x04000B37 RID: 2871
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public BuildingController building;
}
