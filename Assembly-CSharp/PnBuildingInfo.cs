using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x0200020E RID: 526
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnBuildingInfo : MonoBehaviour
{
	// Token: 0x06002B5D RID: 11101 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002B5E RID: 11102 RVA: 0x00117E98 File Offset: 0x00116098
	public void ord()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002B5F RID: 11103 RVA: 0x00156354 File Offset: 0x00154554
	public void jsh()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
		BuildingUnit buildingUnit = this.building.GetComponent<BuildingController>().buildingUnit;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(jb.fpc(buildingUnit.id.ToString()).lpq, null);
		bool flag = buildingUnit.level >= buildingUnit.npg.Count;
		this.c_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.nph.ToString();
		this.c_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npi.ToString();
		this.c_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npo.ToString(), a.uzh());
		if (flag)
		{
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = a.uzi();
			this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = a.uzj();
			this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = a.uzk();
			this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.maxobj.SetActive(true);
			this.coinobj.SetActive(false);
			this.honorobj.SetActive(false);
		}
		else
		{
			this.maxobj.SetActive(false);
			this.coinobj.SetActive(true);
			this.honorobj.SetActive(true);
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.npg[buildingUnit.level].ToString();
			if (this.n_max_level.GetComponent<TextMeshProUGUI>().text == this.c_max_level.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npr[buildingUnit.level].ToString();
			if (this.n_room_count.GetComponent<TextMeshProUGUI>().text == this.c_room_count.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npn[buildingUnit.level].ToString(), a.uzl());
			if (this.n_max_tax.GetComponent<TextMeshProUGUI>().text == this.c_max_tax.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.c_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npk.ToString(), a.uzm());
			this.h_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npm.ToString(), a.uzn());
			this.c_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npk > TownMng.kli.nvo) ? gm.kuc : Color.white);
			this.h_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npm > TownMng.kli.nvn) ? gm.kuc : Color.white);
		}
		this.honor_content.SetActive(!flag && buildingUnit.npm != 0);
	}

	// Token: 0x06002B60 RID: 11104 RVA: 0x0015674E File Offset: 0x0015494E
	public void c()
	{
		base.gameObject.SetActive(false);
		this.building = null;
	}

	// Token: 0x06002B61 RID: 11105 RVA: 0x00156764 File Offset: 0x00154964
	public void eml()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002B62 RID: 11106 RVA: 0x001567BA File Offset: 0x001549BA
	public void fur()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x001567D4 File Offset: 0x001549D4
	public void lys()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
		BuildingUnit buildingUnit = this.building.GetComponent<BuildingController>().buildingUnit;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(jb.fpc(buildingUnit.id.ToString()).lpq, null);
		bool flag = buildingUnit.level >= buildingUnit.npg.Count;
		this.c_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.nph.ToString();
		this.c_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npi.ToString();
		this.c_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npo.ToString(), a.uzo());
		if (flag)
		{
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = a.uzp();
			this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = a.uzq();
			this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = a.uzr();
			this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.maxobj.SetActive(true);
			this.coinobj.SetActive(false);
			this.honorobj.SetActive(false);
		}
		else
		{
			this.maxobj.SetActive(false);
			this.coinobj.SetActive(true);
			this.honorobj.SetActive(true);
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.npg[buildingUnit.level].ToString();
			if (this.n_max_level.GetComponent<TextMeshProUGUI>().text == this.c_max_level.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npr[buildingUnit.level].ToString();
			if (this.n_room_count.GetComponent<TextMeshProUGUI>().text == this.c_room_count.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npn[buildingUnit.level].ToString(), a.uzs());
			if (this.n_max_tax.GetComponent<TextMeshProUGUI>().text == this.c_max_tax.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.c_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npk.ToString(), a.uzt());
			this.h_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npm.ToString(), a.uzu());
			this.c_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npk > TownMng.kli.nvo) ? gm.kuc : Color.white);
			this.h_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npm > TownMng.kli.nvn) ? gm.kuc : Color.white);
		}
		this.honor_content.SetActive(!flag && buildingUnit.npm != 0);
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x0015674E File Offset: 0x0015494E
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		this.building = null;
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x00156BCE File Offset: 0x00154DCE
	public void cjg(BuildingController a)
	{
		this.building = a.gameObject;
		base.gameObject.SetActive(true);
		this.emk();
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x00156BF0 File Offset: 0x00154DF0
	public void mlr()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
		BuildingUnit buildingUnit = this.building.GetComponent<BuildingController>().buildingUnit;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(jb.fpc(buildingUnit.id.ToString()).lpq, null);
		bool flag = buildingUnit.level >= buildingUnit.npg.Count;
		this.c_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.nph.ToString();
		this.c_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npi.ToString();
		this.c_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npo.ToString(), a.uzv());
		if (flag)
		{
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = a.uzw();
			this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = a.uzx();
			this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = a.uzy();
			this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.maxobj.SetActive(true);
			this.coinobj.SetActive(false);
			this.honorobj.SetActive(false);
		}
		else
		{
			this.maxobj.SetActive(false);
			this.coinobj.SetActive(true);
			this.honorobj.SetActive(true);
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.npg[buildingUnit.level].ToString();
			if (this.n_max_level.GetComponent<TextMeshProUGUI>().text == this.c_max_level.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npr[buildingUnit.level].ToString();
			if (this.n_room_count.GetComponent<TextMeshProUGUI>().text == this.c_room_count.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npn[buildingUnit.level].ToString(), a.uzz());
			if (this.n_max_tax.GetComponent<TextMeshProUGUI>().text == this.c_max_tax.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.c_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npk.ToString(), a.vaa());
			this.h_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npm.ToString(), a.vab());
			this.c_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npk > TownMng.kli.nvo) ? gm.kuc : Color.white);
			this.h_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npm > TownMng.kli.nvn) ? gm.kuc : Color.white);
		}
		this.honor_content.SetActive(!flag && buildingUnit.npm != 0);
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x0015674E File Offset: 0x0015494E
	public void fqp()
	{
		base.gameObject.SetActive(false);
		this.building = null;
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x0015674E File Offset: 0x0015494E
	public void fme()
	{
		base.gameObject.SetActive(false);
		this.building = null;
	}

	// Token: 0x06002B6A RID: 11114 RVA: 0x001567BA File Offset: 0x001549BA
	public void lls()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
	}

	// Token: 0x06002B6B RID: 11115 RVA: 0x00156BCE File Offset: 0x00154DCE
	public void emj(BuildingController a)
	{
		this.building = a.gameObject;
		base.gameObject.SetActive(true);
		this.emk();
	}

	// Token: 0x06002B6C RID: 11116 RVA: 0x00156FEC File Offset: 0x001551EC
	public void qf()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
		BuildingUnit buildingUnit = this.building.GetComponent<BuildingController>().buildingUnit;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(jb.fpc(buildingUnit.id.ToString()).lpq, null);
		bool flag = buildingUnit.level >= buildingUnit.npg.Count;
		this.c_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.nph.ToString();
		this.c_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npi.ToString();
		this.c_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npo.ToString(), a.vac());
		if (flag)
		{
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = a.vad();
			this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = a.vae();
			this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = a.vaf();
			this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.maxobj.SetActive(true);
			this.coinobj.SetActive(false);
			this.honorobj.SetActive(false);
		}
		else
		{
			this.maxobj.SetActive(false);
			this.coinobj.SetActive(true);
			this.honorobj.SetActive(true);
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.npg[buildingUnit.level].ToString();
			if (this.n_max_level.GetComponent<TextMeshProUGUI>().text == this.c_max_level.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npr[buildingUnit.level].ToString();
			if (this.n_room_count.GetComponent<TextMeshProUGUI>().text == this.c_room_count.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npn[buildingUnit.level].ToString(), a.vag());
			if (this.n_max_tax.GetComponent<TextMeshProUGUI>().text == this.c_max_tax.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.c_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npk.ToString(), a.vah());
			this.h_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npm.ToString(), a.vai());
			this.c_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npk > TownMng.kli.nvo) ? gm.kuc : Color.white);
			this.h_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npm > TownMng.kli.nvn) ? gm.kuc : Color.white);
		}
		this.honor_content.SetActive(!flag && buildingUnit.npm != 0);
	}

	// Token: 0x06002B6D RID: 11117 RVA: 0x00117E98 File Offset: 0x00116098
	public void kp()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002B6E RID: 11118 RVA: 0x001573E8 File Offset: 0x001555E8
	public void emk()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
		BuildingUnit buildingUnit = this.building.GetComponent<BuildingController>().buildingUnit;
		this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(jb.fpc(buildingUnit.id.ToString()).lpq, null);
		bool flag = buildingUnit.level >= buildingUnit.npg.Count;
		this.c_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.nph.ToString();
		this.c_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npi.ToString();
		this.c_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npo.ToString(), a.sld());
		if (flag)
		{
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = a.usk();
			this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = a.usk();
			this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = a.usk();
			this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			this.maxobj.SetActive(true);
			this.coinobj.SetActive(false);
			this.honorobj.SetActive(false);
		}
		else
		{
			this.maxobj.SetActive(false);
			this.coinobj.SetActive(true);
			this.honorobj.SetActive(true);
			this.n_max_level.GetComponent<TextMeshProUGUI>().text = buildingUnit.npg[buildingUnit.level].ToString();
			if (this.n_max_level.GetComponent<TextMeshProUGUI>().text == this.c_max_level.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_room_count.GetComponent<TextMeshProUGUI>().text = buildingUnit.npr[buildingUnit.level].ToString();
			if (this.n_room_count.GetComponent<TextMeshProUGUI>().text == this.c_room_count.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_room_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.n_max_tax.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npn[buildingUnit.level].ToString(), a.sld());
			if (this.n_max_tax.GetComponent<TextMeshProUGUI>().text == this.c_max_tax.GetComponent<TextMeshProUGUI>().text)
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.n_max_tax.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
			this.c_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npk.ToString(), a.sld());
			this.h_cost_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(buildingUnit.npm.ToString(), a.sld());
			this.c_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npk > TownMng.kli.nvo) ? gm.kuc : Color.white);
			this.h_cost_text.GetComponent<TextMeshProUGUI>().color = (((long)buildingUnit.npm > TownMng.kli.nvn) ? gm.kuc : Color.white);
		}
		this.honor_content.SetActive(!flag && buildingUnit.npm != 0);
	}

	// Token: 0x06002B6F RID: 11119 RVA: 0x001567BA File Offset: 0x001549BA
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (this.building == null)
		{
			return;
		}
		this.eml();
	}

	// Token: 0x06002B70 RID: 11120 RVA: 0x0015674E File Offset: 0x0015494E
	public void ckr()
	{
		base.gameObject.SetActive(false);
		this.building = null;
	}

	// Token: 0x04000C3D RID: 3133
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject building;

	// Token: 0x04000C3E RID: 3134
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject coinobj;

	// Token: 0x04000C3F RID: 3135
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject honorobj;

	// Token: 0x04000C40 RID: 3136
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject maxobj;

	// Token: 0x04000C41 RID: 3137
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject c_max_level;

	// Token: 0x04000C42 RID: 3138
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject c_room_count;

	// Token: 0x04000C43 RID: 3139
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject c_max_tax;

	// Token: 0x04000C44 RID: 3140
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject n_max_level;

	// Token: 0x04000C45 RID: 3141
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject n_room_count;

	// Token: 0x04000C46 RID: 3142
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject n_max_tax;

	// Token: 0x04000C47 RID: 3143
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject c_cost_text;

	// Token: 0x04000C48 RID: 3144
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject h_cost_text;

	// Token: 0x04000C49 RID: 3145
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject honor_content;

	// Token: 0x04000C4A RID: 3146
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_name;

	// Token: 0x04000C4B RID: 3147
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_max;
}
