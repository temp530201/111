using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000213 RID: 531
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnCostInfo : MonoBehaviour
{
	// Token: 0x06002BDD RID: 11229 RVA: 0x00159DAD File Offset: 0x00157FAD
	public void dvu()
	{
		this.enl();
	}

	// Token: 0x06002BDE RID: 11230 RVA: 0x00159DB8 File Offset: 0x00157FB8
	public void eb()
	{
		this.t_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(kc.gbj(MenuDataManager.kfu.genMonsterData.level.ToString()).lvo, a.vbk());
		if (MenuDataManager.kfu.genMonsterData.nua >= int.Parse(kc.gbl()[kc.gbl().Count - 1].lvn))
		{
			if (MainController.kfg.isDemo)
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbl(), this.t_coin);
			}
			else
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbm(), this.t_coin);
			}
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kup;
			return;
		}
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kud;
			return;
		}
		this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kuc;
	}

	// Token: 0x06002BDF RID: 11231 RVA: 0x00159F01 File Offset: 0x00158101
	public void mlx()
	{
		base.gameObject.SetActive(true);
		this.enl();
	}

	// Token: 0x06002BE0 RID: 11232 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BE1 RID: 11233 RVA: 0x00159F18 File Offset: 0x00158118
	public void enk()
	{
		this.t_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(kc.gbj(MenuDataManager.kfu.genMonsterData.level.ToString()).lvo, a.sld());
		if (MenuDataManager.kfu.genMonsterData.nua >= int.Parse(kc.gbl()[kc.gbl().Count - 1].lvn))
		{
			if (MainController.kfg.isDemo)
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.tzg(), this.t_coin);
			}
			else
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.tgp(), this.t_coin);
			}
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kup;
			return;
		}
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kud;
			return;
		}
		this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kuc;
	}

	// Token: 0x06002BE2 RID: 11234 RVA: 0x00159DAD File Offset: 0x00157FAD
	public void nrp()
	{
		this.enl();
	}

	// Token: 0x06002BE3 RID: 11235 RVA: 0x0015A064 File Offset: 0x00158264
	public void wu()
	{
		this.t_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(kc.gbj(MenuDataManager.kfu.genMonsterData.level.ToString()).lvo, a.vbn());
		if (MenuDataManager.kfu.genMonsterData.nua >= int.Parse(kc.gbl()[kc.gbl().Count - 1].lvn))
		{
			if (MainController.kfg.isDemo)
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbo(), this.t_coin);
			}
			else
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbp(), this.t_coin);
			}
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kup;
			return;
		}
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kud;
			return;
		}
		this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kuc;
	}

	// Token: 0x06002BE4 RID: 11236 RVA: 0x0015A1B0 File Offset: 0x001583B0
	public void ksd()
	{
		this.t_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(kc.gbj(MenuDataManager.kfu.genMonsterData.level.ToString()).lvo, a.vbq());
		if (MenuDataManager.kfu.genMonsterData.nua >= int.Parse(kc.gbl()[kc.gbl().Count - 1].lvn))
		{
			if (MainController.kfg.isDemo)
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbr(), this.t_coin);
			}
			else
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbs(), this.t_coin);
			}
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kup;
			return;
		}
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kud;
			return;
		}
		this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kuc;
	}

	// Token: 0x06002BE5 RID: 11237 RVA: 0x0015A2FC File Offset: 0x001584FC
	public void mdn()
	{
		this.t_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(kc.gbj(MenuDataManager.kfu.genMonsterData.level.ToString()).lvo, a.vbt());
		if (MenuDataManager.kfu.genMonsterData.nua >= int.Parse(kc.gbl()[kc.gbl().Count - 1].lvn))
		{
			if (MainController.kfg.isDemo)
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbu(), this.t_coin);
			}
			else
			{
				this.t_coin.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.vbv(), this.t_coin);
			}
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kup;
			return;
		}
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kud;
			return;
		}
		this.t_coin.GetComponent<TextMeshProUGUI>().color = gm.kuc;
	}

	// Token: 0x06002BE6 RID: 11238 RVA: 0x00159DAD File Offset: 0x00157FAD
	public void jsw()
	{
		this.enl();
	}

	// Token: 0x06002BE7 RID: 11239 RVA: 0x0015A445 File Offset: 0x00158645
	public void job()
	{
		this.enk();
	}

	// Token: 0x06002BE8 RID: 11240 RVA: 0x00159F01 File Offset: 0x00158101
	public void enm()
	{
		base.gameObject.SetActive(true);
		this.enl();
	}

	// Token: 0x06002BE9 RID: 11241 RVA: 0x0015A445 File Offset: 0x00158645
	public void gxp()
	{
		this.enk();
	}

	// Token: 0x06002BEB RID: 11243 RVA: 0x00159F01 File Offset: 0x00158101
	public void dhc()
	{
		base.gameObject.SetActive(true);
		this.enl();
	}

	// Token: 0x06002BEC RID: 11244 RVA: 0x00159F01 File Offset: 0x00158101
	public void cln()
	{
		base.gameObject.SetActive(true);
		this.enl();
	}

	// Token: 0x06002BED RID: 11245 RVA: 0x0015A445 File Offset: 0x00158645
	public void enl()
	{
		this.enk();
	}

	// Token: 0x06002BEE RID: 11246 RVA: 0x00117E98 File Offset: 0x00116098
	public void isn()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BEF RID: 11247 RVA: 0x00159DAD File Offset: 0x00157FAD
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		this.enl();
	}

	// Token: 0x04000C6C RID: 3180
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_coin;
}
