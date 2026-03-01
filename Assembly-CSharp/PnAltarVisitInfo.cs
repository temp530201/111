using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x0200020A RID: 522
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnAltarVisitInfo : MonoBehaviour
{
	// Token: 0x06002B0C RID: 11020 RVA: 0x001542CC File Offset: 0x001524CC
	public void iwc()
	{
		this.elu();
		this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(kk.gfq(TownMng.kli.buildings.Count.ToString()).lxm.ToString(), a.uyk());
		this.t_cost.GetComponent<TextMeshProUGUI>().color = ((TownMng.kli.nvn < (long)int.Parse(kk.gfq(TownMng.kli.buildings.Count.ToString()).lxm)) ? gm.kuc : Color.white);
		this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
		{
			MainController.kfg.i18N_Controller.dhi(a.uyl(), this.t_desc),
			a.uym(),
			TownMng.kli.buildings.Count.ToString(),
			a.uyn(),
			TownMng.kli.altar.GetComponent<AltarController>().altarUnit.nox.ToString(),
			a.uyo()
		});
		if (TownMng.kli.buildings.Count >= TownMng.kli.altar.GetComponent<AltarController>().altarUnit.nox)
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002B0D RID: 11021 RVA: 0x00154454 File Offset: 0x00152654
	public void mau()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002B0E RID: 11022 RVA: 0x001544B0 File Offset: 0x001526B0
	public void elt()
	{
		this.elu();
		this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(kk.gfq(TownMng.kli.buildings.Count.ToString()).lxm.ToString(), a.sld());
		this.t_cost.GetComponent<TextMeshProUGUI>().color = ((TownMng.kli.nvn < (long)int.Parse(kk.gfq(TownMng.kli.buildings.Count.ToString()).lxm)) ? gm.kuc : Color.white);
		this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
		{
			MainController.kfg.i18N_Controller.dhi(a.uyp(), this.t_desc),
			a.upm(),
			TownMng.kli.buildings.Count.ToString(),
			a.ge(),
			TownMng.kli.altar.GetComponent<AltarController>().altarUnit.nox.ToString(),
			a.dii()
		});
		if (TownMng.kli.buildings.Count >= TownMng.kli.altar.GetComponent<AltarController>().altarUnit.nox)
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002B0F RID: 11023 RVA: 0x00154638 File Offset: 0x00152838
	public void hmk()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002B11 RID: 11025 RVA: 0x00154692 File Offset: 0x00152892
	public void els()
	{
		base.gameObject.SetActive(true);
		this.elt();
	}

	// Token: 0x06002B12 RID: 11026 RVA: 0x00154692 File Offset: 0x00152892
	public void ivn()
	{
		base.gameObject.SetActive(true);
		this.elt();
	}

	// Token: 0x06002B13 RID: 11027 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002B14 RID: 11028 RVA: 0x001546A8 File Offset: 0x001528A8
	public void nbj()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002B15 RID: 11029 RVA: 0x00154704 File Offset: 0x00152904
	public void bla()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002B16 RID: 11030 RVA: 0x00154760 File Offset: 0x00152960
	public void elu()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x04000C2B RID: 3115
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc;

	// Token: 0x04000C2C RID: 3116
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_cost;
}
