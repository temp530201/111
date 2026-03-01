using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000205 RID: 517
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnAltarJoinInfo : MonoBehaviour
{
	// Token: 0x06002A94 RID: 10900 RVA: 0x0014CF26 File Offset: 0x0014B126
	public void ekq()
	{
		base.gameObject.SetActive(true);
		this.ekr();
	}

	// Token: 0x06002A95 RID: 10901 RVA: 0x00117E98 File Offset: 0x00116098
	public void din()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A96 RID: 10902 RVA: 0x0014CF3C File Offset: 0x0014B13C
	public void gxd()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002A98 RID: 10904 RVA: 0x0014CF26 File Offset: 0x0014B126
	public void bfr()
	{
		base.gameObject.SetActive(true);
		this.ekr();
	}

	// Token: 0x06002A99 RID: 10905 RVA: 0x0014CF26 File Offset: 0x0014B126
	public void mfj()
	{
		base.gameObject.SetActive(true);
		this.ekr();
	}

	// Token: 0x06002A9A RID: 10906 RVA: 0x00117E98 File Offset: 0x00116098
	public void hyt()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A9B RID: 10907 RVA: 0x0014CF98 File Offset: 0x0014B198
	public void jaa()
	{
		this.eks();
		GameObject gameObject = TownMng.kli.czp(a.uos());
		int num;
		if (gameObject != null)
		{
			num = int.Parse(gameObject.GetComponent<DecorateBar>().nrr);
		}
		else
		{
			num = 0;
		}
		if (TownMng.kli.heros.Count > kk.gfs().Count + num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.uot(), null), a.uou(), null, -2763f);
			this.t_cost.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.uov(), this.t_cost);
			this.t_cost.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhi(a.uow(), this.t_desc),
				a.uox(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.uoy(),
				(TownMng.kli.czj() + num).ToString(),
				a.uoz()
			});
			return;
		}
		int num2 = TownMng.kli.cyn();
		this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(num2.ToString(), a.upa());
		this.t_cost.GetComponent<TextMeshProUGUI>().color = ((TownMng.kli.nvo < (long)num2) ? gm.kuc : gm.kup);
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless && TownMng.kli.altar.GetComponent<AltarController>().xu())
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhe(a.upb(), this.t_desc),
				a.upc(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.upd(),
				(TownMng.kli.czj() + num).ToString(),
				a.upe()
			});
		}
		else
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhi(a.upf(), this.t_desc),
				a.upg(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.uph(),
				(TownMng.kli.czj() + num).ToString(),
				a.upi()
			});
		}
		if (TownMng.kli.heros.Count + TownMng.kli.eggs.Count >= TownMng.kli.czj() + num)
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002A9C RID: 10908 RVA: 0x0014CF26 File Offset: 0x0014B126
	public void kyr()
	{
		base.gameObject.SetActive(true);
		this.ekr();
	}

	// Token: 0x06002A9D RID: 10909 RVA: 0x0014D304 File Offset: 0x0014B504
	public void ekr()
	{
		this.eks();
		GameObject gameObject = TownMng.kli.czp(a.fdl());
		int num;
		if (gameObject != null)
		{
			num = int.Parse(gameObject.GetComponent<DecorateBar>().nrr);
		}
		else
		{
			num = 0;
		}
		if (TownMng.kli.heros.Count > kk.gfs().Count + num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.upj(), null), a.es(), null, 0f);
			this.t_cost.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.upk(), this.t_cost);
			this.t_cost.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhi(a.upl(), this.t_desc),
				a.upm(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.ge(),
				(TownMng.kli.czj() + num).ToString(),
				a.dii()
			});
			return;
		}
		int num2 = TownMng.kli.cyn();
		this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(num2.ToString(), a.sld());
		this.t_cost.GetComponent<TextMeshProUGUI>().color = ((TownMng.kli.nvo < (long)num2) ? gm.kuc : gm.kup);
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless && TownMng.kli.altar.GetComponent<AltarController>().xu())
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhe(a.upn(), this.t_desc),
				a.upm(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.ge(),
				(TownMng.kli.czj() + num).ToString(),
				a.dii()
			});
		}
		else
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhi(a.upl(), this.t_desc),
				a.upm(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.ge(),
				(TownMng.kli.czj() + num).ToString(),
				a.dii()
			});
		}
		if (TownMng.kli.heros.Count + TownMng.kli.eggs.Count >= TownMng.kli.czj() + num)
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002A9E RID: 10910 RVA: 0x00117E98 File Offset: 0x00116098
	public void nhp()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002A9F RID: 10911 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AA0 RID: 10912 RVA: 0x00117E98 File Offset: 0x00116098
	public void etn()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AA1 RID: 10913 RVA: 0x0014D670 File Offset: 0x0014B870
	public void czr()
	{
		this.eks();
		GameObject gameObject = TownMng.kli.czp(a.upo());
		int num;
		if (gameObject != null)
		{
			num = int.Parse(gameObject.GetComponent<DecorateBar>().nrr);
		}
		else
		{
			num = 0;
		}
		if (TownMng.kli.heros.Count > kk.gfs().Count + num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.upp(), null), a.upq(), null, 4680f);
			this.t_cost.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.upr(), this.t_cost);
			this.t_cost.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhi(a.ups(), this.t_desc),
				a.upt(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.upu(),
				(TownMng.kli.czj() + num).ToString(),
				a.upv()
			});
			return;
		}
		int num2 = TownMng.kli.cyn();
		this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(num2.ToString(), a.upw());
		this.t_cost.GetComponent<TextMeshProUGUI>().color = ((TownMng.kli.nvo < (long)num2) ? gm.kuc : gm.kup);
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless && TownMng.kli.altar.GetComponent<AltarController>().xu())
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhe(a.upx(), this.t_desc),
				a.upy(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.upz(),
				(TownMng.kli.czj() + num).ToString(),
				a.uqa()
			});
		}
		else
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().text = string.Concat(new string[]
			{
				MainController.kfg.i18N_Controller.dhi(a.uqb(), this.t_desc),
				a.uqc(),
				(TownMng.kli.heros.Count + TownMng.kli.eggs.Count).ToString(),
				a.uqd(),
				(TownMng.kli.czj() + num).ToString(),
				a.uqe()
			});
		}
		if (TownMng.kli.heros.Count + TownMng.kli.eggs.Count >= TownMng.kli.czj() + num)
		{
			this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kuc;
			return;
		}
		this.t_desc.GetComponent<TextMeshProUGUI>().color = gm.kud;
	}

	// Token: 0x06002AA2 RID: 10914 RVA: 0x0014CF26 File Offset: 0x0014B126
	public void fpr()
	{
		base.gameObject.SetActive(true);
		this.ekr();
	}

	// Token: 0x06002AA3 RID: 10915 RVA: 0x0014D9DC File Offset: 0x0014BBDC
	public void eks()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x04000BF9 RID: 3065
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc;

	// Token: 0x04000BFA RID: 3066
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_cost;
}
