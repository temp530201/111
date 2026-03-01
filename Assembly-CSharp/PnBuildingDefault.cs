using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200020D RID: 525
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnBuildingDefault : MonoBehaviour
{
	// Token: 0x06002B38 RID: 11064 RVA: 0x00155010 File Offset: 0x00153210
	public void cdu()
	{
		if (this.fx_patrol_range != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_patrol_range);
			this.fx_patrol_range = null;
		}
	}

	// Token: 0x06002B39 RID: 11065 RVA: 0x00155034 File Offset: 0x00153234
	public void dnr()
	{
		Debug.Log(a.uys());
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jb.fpc(this.building.GetComponent<BuildingController>().buildingUnit.id.ToString()).lpo), this.building.transform.position, Quaternion.identity);
		int level = this.building.GetComponent<BuildingController>().buildingUnit.level;
		gameObject.transform.Find((level - 1).ToString()).gameObject.SetActive(true);
		MainController.kfg.buildController.cen(this.building, gameObject, true);
	}

	// Token: 0x06002B3A RID: 11066 RVA: 0x001550DD File Offset: 0x001532DD
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		this.LevelUp_Button.SetActive(false);
		this.emg();
		this.isOpen = false;
	}

	// Token: 0x06002B3B RID: 11067 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void hxt()
	{
	}

	// Token: 0x06002B3C RID: 11068 RVA: 0x00155104 File Offset: 0x00153304
	public void emf()
	{
		if (this.fx_patrol_range == null)
		{
			this.fx_patrol_range = FXController.ntt.cha(FXController.ntt.fx_ui_patrol_range, this.building.transform, 15f);
			this.fx_patrol_range.transform.position += new Vector3(0f, -0.5f, 0f);
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B3D RID: 11069 RVA: 0x001551A0 File Offset: 0x001533A0
	public void ixf()
	{
		if (this.fx_patrol_range == null)
		{
			this.fx_patrol_range = FXController.ntt.cha(FXController.ntt.fx_ui_patrol_range, this.building.transform, -8437f);
			this.fx_patrol_range.transform.position += new Vector3(9791f, -1270f, -4417f);
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B3E RID: 11070 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
	}

	// Token: 0x06002B3F RID: 11071 RVA: 0x0015523C File Offset: 0x0015343C
	public void kzg(BuildingController a)
	{
		if (this.isOpen && this.building == a.gameObject)
		{
			return;
		}
		if (this.isOpen && this.building != a.gameObject)
		{
			this.emg();
		}
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.LevelUp_Button.GetComponent<BtnBuildingUpgrade>().building = a;
		this.Replace_Button.SetActive(true);
		this.Replace_Button.GetComponent<BtnBuildingReplace>().building = a;
		base.gameObject.SetActive(true);
		this.emh();
		this.isOpen = true;
		bool flag = true;
		if (UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag = component.settingData.isFreePatrol;
			}
		}
		if (flag)
		{
			if (this.fx_patrol_range != null)
			{
				this.emg();
			}
			return;
		}
		if (this.fx_patrol_range == null)
		{
			this.emf();
			return;
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B40 RID: 11072 RVA: 0x00155388 File Offset: 0x00153588
	public void emh()
	{
		if (this.building == null)
		{
			return;
		}
		this.emi();
		if (TownMng.kli.nvo < (long)this.building.GetComponent<BuildingController>().buildingUnit.npk || TownMng.kli.nvn < (long)this.building.GetComponent<BuildingController>().buildingUnit.npm || this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002B41 RID: 11073 RVA: 0x00155442 File Offset: 0x00153642
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		if (this.building != null)
		{
			this.emi();
		}
	}

	// Token: 0x06002B42 RID: 11074 RVA: 0x00155458 File Offset: 0x00153658
	public void kzi(BuildingController a)
	{
		if (this.isOpen && this.building == a.gameObject)
		{
			return;
		}
		if (this.isOpen && this.building != a.gameObject)
		{
			this.emg();
		}
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.LevelUp_Button.GetComponent<BtnBuildingUpgrade>().building = a;
		this.Replace_Button.SetActive(true);
		this.Replace_Button.GetComponent<BtnBuildingReplace>().building = a;
		base.gameObject.SetActive(true);
		this.emh();
		this.isOpen = true;
		bool flag = true;
		if (UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag = component.settingData.isFreePatrol;
			}
		}
		if (flag)
		{
			if (this.fx_patrol_range != null)
			{
				this.emg();
			}
			return;
		}
		if (this.fx_patrol_range == null)
		{
			this.emf();
			return;
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B43 RID: 11075 RVA: 0x001555A4 File Offset: 0x001537A4
	public void emi()
	{
		if (this.building == null)
		{
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002B44 RID: 11076 RVA: 0x0015560C File Offset: 0x0015380C
	public void hjp()
	{
		Debug.Log(a.uyt());
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jb.fpc(this.building.GetComponent<BuildingController>().buildingUnit.id.ToString()).lpo), this.building.transform.position, Quaternion.identity);
		int level = this.building.GetComponent<BuildingController>().buildingUnit.level;
		gameObject.transform.Find((level - 1).ToString()).gameObject.SetActive(true);
		MainController.kfg.buildController.cen(this.building, gameObject, true);
	}

	// Token: 0x06002B45 RID: 11077 RVA: 0x00155010 File Offset: 0x00153210
	public void emg()
	{
		if (this.fx_patrol_range != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_patrol_range);
			this.fx_patrol_range = null;
		}
	}

	// Token: 0x06002B46 RID: 11078 RVA: 0x001556B8 File Offset: 0x001538B8
	public void bcc()
	{
		if (this.fx_patrol_range == null)
		{
			this.fx_patrol_range = FXController.ntt.cha(FXController.ntt.fx_ui_patrol_range, this.building.transform, -4894f);
			this.fx_patrol_range.transform.position += new Vector3(-5059f, -6105f, -1549f);
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B47 RID: 11079 RVA: 0x00155754 File Offset: 0x00153954
	public void nfm(BuildingController a)
	{
		if (this.isOpen && this.building == a.gameObject)
		{
			return;
		}
		if (this.isOpen && this.building != a.gameObject)
		{
			this.emg();
		}
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.LevelUp_Button.GetComponent<BtnBuildingUpgrade>().building = a;
		this.Replace_Button.SetActive(true);
		this.Replace_Button.GetComponent<BtnBuildingReplace>().building = a;
		base.gameObject.SetActive(true);
		this.emh();
		this.isOpen = true;
		bool flag = true;
		if (UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag = component.settingData.isFreePatrol;
			}
		}
		if (flag)
		{
			if (this.fx_patrol_range != null)
			{
				this.emg();
			}
			return;
		}
		if (this.fx_patrol_range == null)
		{
			this.emf();
			return;
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B48 RID: 11080 RVA: 0x001558A0 File Offset: 0x00153AA0
	public void ba()
	{
		if (this.building == null)
		{
			return;
		}
		base.transform.position = ZZTool.dxm(base.transform, this.building.transform.Find(a.uyu()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002B49 RID: 11081 RVA: 0x00155908 File Offset: 0x00153B08
	public void bcz()
	{
		Debug.Log(a.uyv() + (this.building.GetComponent<BuildingController>().buildingUnit.npg.Count - 1).ToString());
		if (this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.uyw(), null), a.uyx(), null, 2438f);
			return;
		}
		this.building.GetComponent<BuildingController>().bba();
		this.emh();
		UIController.oac.fdj();
	}

	// Token: 0x06002B4A RID: 11082 RVA: 0x00155010 File Offset: 0x00153210
	public void izt()
	{
		if (this.fx_patrol_range != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_patrol_range);
			this.fx_patrol_range = null;
		}
	}

	// Token: 0x06002B4B RID: 11083 RVA: 0x001559C4 File Offset: 0x00153BC4
	public void dqq()
	{
		Debug.Log(a.uyy() + (this.building.GetComponent<BuildingController>().buildingUnit.npg.Count - 1).ToString());
		if (this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.uyz(), null), a.uza(), null, 9894f);
			return;
		}
		this.building.GetComponent<BuildingController>().bba();
		this.emh();
		UIController.oac.fdj();
	}

	// Token: 0x06002B4C RID: 11084 RVA: 0x001550DD File Offset: 0x001532DD
	public void iui()
	{
		base.gameObject.SetActive(false);
		this.LevelUp_Button.SetActive(false);
		this.emg();
		this.isOpen = false;
	}

	// Token: 0x06002B4D RID: 11085 RVA: 0x00155A80 File Offset: 0x00153C80
	public void gma()
	{
		if (this.building == null)
		{
			return;
		}
		this.emi();
		if (TownMng.kli.nvo < (long)this.building.GetComponent<BuildingController>().buildingUnit.npk || TownMng.kli.nvn < (long)this.building.GetComponent<BuildingController>().buildingUnit.npm || this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002B4E RID: 11086 RVA: 0x00155442 File Offset: 0x00153642
	public void iwg()
	{
		if (this.building != null)
		{
			this.emi();
		}
	}

	// Token: 0x06002B4F RID: 11087 RVA: 0x00155B3C File Offset: 0x00153D3C
	public void elr()
	{
		Debug.Log(a.uzb());
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jb.fpc(this.building.GetComponent<BuildingController>().buildingUnit.id.ToString()).lpo), this.building.transform.position, Quaternion.identity);
		int level = this.building.GetComponent<BuildingController>().buildingUnit.level;
		gameObject.transform.Find((level - 1).ToString()).gameObject.SetActive(true);
		MainController.kfg.buildController.cen(this.building, gameObject, true);
	}

	// Token: 0x06002B50 RID: 11088 RVA: 0x00155BE8 File Offset: 0x00153DE8
	public void ecv()
	{
		if (this.fx_patrol_range == null)
		{
			this.fx_patrol_range = FXController.ntt.cha(FXController.ntt.fx_ui_patrol_range, this.building.transform, 6769f);
			this.fx_patrol_range.transform.position += new Vector3(-8060f, -6926f, 6449f);
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B52 RID: 11090 RVA: 0x00155C84 File Offset: 0x00153E84
	public void eos()
	{
		Debug.Log(a.uzc() + (this.building.GetComponent<BuildingController>().buildingUnit.npg.Count - 1).ToString());
		if (this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.uzd(), null), a.uze(), null, -9413f);
			return;
		}
		this.building.GetComponent<BuildingController>().bba();
		this.emh();
		UIController.oac.fdj();
	}

	// Token: 0x06002B53 RID: 11091 RVA: 0x00155D40 File Offset: 0x00153F40
	public void jyp()
	{
		if (this.building == null)
		{
			return;
		}
		this.emi();
		if (TownMng.kli.nvo < (long)this.building.GetComponent<BuildingController>().buildingUnit.npk || TownMng.kli.nvn < (long)this.building.GetComponent<BuildingController>().buildingUnit.npm || this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002B54 RID: 11092 RVA: 0x00155DFC File Offset: 0x00153FFC
	public void pv(BuildingController a)
	{
		if (this.isOpen && this.building == a.gameObject)
		{
			return;
		}
		if (this.isOpen && this.building != a.gameObject)
		{
			this.emg();
		}
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.LevelUp_Button.GetComponent<BtnBuildingUpgrade>().building = a;
		this.Replace_Button.SetActive(true);
		this.Replace_Button.GetComponent<BtnBuildingReplace>().building = a;
		base.gameObject.SetActive(true);
		this.emh();
		this.isOpen = true;
		bool flag = true;
		if (UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag = component.settingData.isFreePatrol;
			}
		}
		if (flag)
		{
			if (this.fx_patrol_range != null)
			{
				this.emg();
			}
			return;
		}
		if (this.fx_patrol_range == null)
		{
			this.emf();
			return;
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B55 RID: 11093 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void hyl()
	{
	}

	// Token: 0x06002B56 RID: 11094 RVA: 0x00155F48 File Offset: 0x00154148
	public void emd()
	{
		Debug.Log(a.uzf());
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jb.fpc(this.building.GetComponent<BuildingController>().buildingUnit.id.ToString()).lpo), this.building.transform.position, Quaternion.identity);
		int level = this.building.GetComponent<BuildingController>().buildingUnit.level;
		gameObject.transform.Find((level - 1).ToString()).gameObject.SetActive(true);
		MainController.kfg.buildController.cen(this.building, gameObject, true);
	}

	// Token: 0x06002B57 RID: 11095 RVA: 0x00155FF4 File Offset: 0x001541F4
	public void emc()
	{
		Debug.Log(a.uzg() + (this.building.GetComponent<BuildingController>().buildingUnit.npg.Count - 1).ToString());
		if (this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tgp(), null), a.es(), null, 0f);
			return;
		}
		this.building.GetComponent<BuildingController>().bba();
		this.emh();
		UIController.oac.fdj();
	}

	// Token: 0x06002B58 RID: 11096 RVA: 0x001560B0 File Offset: 0x001542B0
	public void pm()
	{
		if (this.building == null)
		{
			return;
		}
		this.emi();
		if (TownMng.kli.nvo < (long)this.building.GetComponent<BuildingController>().buildingUnit.npk || TownMng.kli.nvn < (long)this.building.GetComponent<BuildingController>().buildingUnit.npm || this.building.GetComponent<BuildingController>().buildingUnit.level >= this.building.GetComponent<BuildingController>().buildingUnit.npg.Count)
		{
			this.LevelUp_Button.GetComponent<Button>().interactable = false;
			return;
		}
		this.LevelUp_Button.GetComponent<Button>().interactable = true;
	}

	// Token: 0x06002B59 RID: 11097 RVA: 0x00155010 File Offset: 0x00153210
	public void bdv()
	{
		if (this.fx_patrol_range != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_patrol_range);
			this.fx_patrol_range = null;
		}
	}

	// Token: 0x06002B5A RID: 11098 RVA: 0x0015616C File Offset: 0x0015436C
	public void eme(BuildingController a)
	{
		if (this.isOpen && this.building == a.gameObject)
		{
			return;
		}
		if (this.isOpen && this.building != a.gameObject)
		{
			this.emg();
		}
		this.building = a.gameObject;
		this.LevelUp_Button.SetActive(true);
		this.LevelUp_Button.GetComponent<BtnBuildingUpgrade>().building = a;
		this.Replace_Button.SetActive(true);
		this.Replace_Button.GetComponent<BtnBuildingReplace>().building = a;
		base.gameObject.SetActive(true);
		this.emh();
		this.isOpen = true;
		bool flag = true;
		if (UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag = component.settingData.isFreePatrol;
			}
		}
		if (flag)
		{
			if (this.fx_patrol_range != null)
			{
				this.emg();
			}
			return;
		}
		if (this.fx_patrol_range == null)
		{
			this.emf();
			return;
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B5B RID: 11099 RVA: 0x001562B8 File Offset: 0x001544B8
	public void nlg()
	{
		if (this.fx_patrol_range == null)
		{
			this.fx_patrol_range = FXController.ntt.cha(FXController.ntt.fx_ui_patrol_range, this.building.transform, -3234f);
			this.fx_patrol_range.transform.position += new Vector3(3514f, 7794f, 3487f);
		}
		this.fx_patrol_range.GetComponent<FXPatrolRange>().cax(this.building.GetComponent<BuildingController>().buildingUnit.npq);
	}

	// Token: 0x06002B5C RID: 11100 RVA: 0x00155442 File Offset: 0x00153642
	public void jad()
	{
		if (this.building != null)
		{
			this.emi();
		}
	}

	// Token: 0x04000C37 RID: 3127
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject LevelUp_Button;

	// Token: 0x04000C38 RID: 3128
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Replace_Button;

	// Token: 0x04000C39 RID: 3129
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject timer_prefab;

	// Token: 0x04000C3A RID: 3130
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject building;

	// Token: 0x04000C3B RID: 3131
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_patrol_range;

	// Token: 0x04000C3C RID: 3132
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isOpen;
}
