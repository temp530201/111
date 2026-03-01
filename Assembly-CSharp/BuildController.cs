using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000EE RID: 238
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BuildController : MonoBehaviour
{
	// Token: 0x06001258 RID: 4696 RVA: 0x000A7B78 File Offset: 0x000A5D78
	public void kvn()
	{
		if (!this.canBuild)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.htm(), null), a.htn(), null, 4484f);
			return;
		}
		Vector3 position = this.currentBuildingBlueprint.transform.position;
		GameObject gameObject = this.currentBuilding;
		BuildingController buildingController = ((gameObject != null) ? gameObject.GetComponent<BuildingController>() : null);
		if (this.buildingType == dk.Building && buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.is_already_build)
		{
			cu component = this.currentBuilding.GetComponent<cu>();
			if (component != null)
			{
				component.xx(position);
			}
		}
		else
		{
			cu component2 = this.currentBuilding.GetComponent<cu>();
			if (component2 != null)
			{
				component2.PlaceBuilding(position);
			}
			MenuDataManager.kfu.ckk();
		}
		this.currentBuilding.SetActive(true);
		cu component3 = this.currentBuilding.GetComponent<cu>();
		if (component3 != null)
		{
			component3.xw(-1191f);
		}
		FXController.ntt.cha(FXController.ntt.fx_smoke, this.currentBuilding.transform.Find(a.hto()).transform, 5118f);
		global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		GameObject gameObject2 = this.currentBuilding;
		buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
		if (buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.residents != null)
		{
			foreach (string text in buildingController.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null)
				{
					heroManager.bma(SpecialAbility.cp.relate_buff);
				}
			}
		}
		TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildController.<>c.<>9.cem));
		foreach (GameObject gameObject3 in TownMng.kli.decorates)
		{
			if (gameObject3.GetComponent<DecorateRelateBuildingAbility>() != null)
			{
				gameObject3.GetComponent<DecorateRelateBuildingAbility>().bvf();
			}
		}
		this.ces();
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x000A7E04 File Offset: 0x000A6004
	public void kak(string a)
	{
		if (TownMng.kli.czp(a) == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.htp(), null), a.htq(), null, 7130f);
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a);
		gameObject.GetComponent<DecorateController>().data.cd_current = 1545f;
		gameObject.GetComponent<DecorateController>().data.is_build = false;
		gameObject.GetComponent<DecorateController>().data.monster_bind_guid = null;
		gameObject.GetComponent<DecorateController>().data.build_pos = Vector3.zero;
		gameObject.GetComponent<DecorateController>().RecycleBuilding();
		MenuDataManager.kfu.ckk();
		FXController.ntt.cha(FXController.ntt.fx_smoke, gameObject.transform.Find(a.htr()).transform, -6267f);
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		gameObject.GetComponent<DecorateController>().DestroySelf();
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x000A7F0C File Offset: 0x000A610C
	public void ceo()
	{
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		if (this.buildingType == dk.Decorate)
		{
			GameObject gameObject = this.currentBuilding;
			DecorateController decorateController = ((gameObject != null) ? gameObject.GetComponent<DecorateController>() : null);
			if (decorateController != null && !decorateController.data.is_build)
			{
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component = this.currentBuilding.GetComponent<cu>();
				if (component != null)
				{
					component.xw(1f);
				}
			}
		}
		else if (this.buildingType == dk.Building)
		{
			GameObject gameObject2 = this.currentBuilding;
			BuildingController buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
			if (buildingController != null && buildingController.buildingUnit != null && !buildingController.buildingUnit.is_already_build)
			{
				TownMng.kli.buildings.Remove(this.currentBuilding);
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component2 = this.currentBuilding.GetComponent<cu>();
				if (component2 != null)
				{
					component2.xw(1f);
				}
			}
		}
		this.currentBuilding = null;
		if (this.currentBuildingBlueprint != null)
		{
			global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		}
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.ces();
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x000A8078 File Offset: 0x000A6278
	public void dtp()
	{
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		if (this.buildingType == dk.Decorate)
		{
			GameObject gameObject = this.currentBuilding;
			DecorateController decorateController = ((gameObject != null) ? gameObject.GetComponent<DecorateController>() : null);
			if (decorateController != null && !decorateController.data.is_build)
			{
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component = this.currentBuilding.GetComponent<cu>();
				if (component != null)
				{
					component.xw(-9660f);
				}
			}
		}
		else if (this.buildingType == dk.Building)
		{
			GameObject gameObject2 = this.currentBuilding;
			BuildingController buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
			if (buildingController != null && buildingController.buildingUnit != null && !buildingController.buildingUnit.is_already_build)
			{
				TownMng.kli.buildings.Remove(this.currentBuilding);
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component2 = this.currentBuilding.GetComponent<cu>();
				if (component2 != null)
				{
					component2.xw(8351f);
				}
			}
		}
		this.currentBuilding = null;
		if (this.currentBuildingBlueprint != null)
		{
			global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		}
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.ces();
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x000A81E4 File Offset: 0x000A63E4
	private void jpf()
	{
		BuildController.Instance = this;
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x000A81EC File Offset: 0x000A63EC
	private void czz()
	{
		if (this.isBuildMode)
		{
			this.cet();
			this.ceu();
			this.cer();
		}
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x000A8208 File Offset: 0x000A6408
	public void eaz(DecorateData a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(a.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.hts()).transform);
		string[] array = new string[8];
		array[0] = a.htt();
		array[1] = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		array[2] = a.htu();
		int num = 3;
		Vector3 build_pos = a.build_pos;
		array[num] = build_pos.ToString();
		array[4] = a.htv();
		array[5] = a.is_build.ToString();
		array[6] = a.htw();
		array[7] = a.id.ToString();
		Debug.Log(string.Concat(array));
		gameObject.transform.position = a.build_pos;
		gameObject.GetComponent<DecorateController>().bux(a, false);
		TownMng.kli.decorates.Add(gameObject);
		TownMng.kli.daj(gameObject);
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x000A8308 File Offset: 0x000A6508
	public void csc(DecorateData a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(a.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.htx()).transform);
		string[] array = new string[8];
		array[0] = a.hty();
		array[1] = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		array[2] = a.htz();
		int num = 3;
		Vector3 build_pos = a.build_pos;
		array[num] = build_pos.ToString();
		array[4] = a.hua();
		array[5] = a.is_build.ToString();
		array[6] = a.hub();
		array[7] = a.id.ToString();
		Debug.Log(string.Concat(array));
		gameObject.transform.position = a.build_pos;
		gameObject.GetComponent<DecorateController>().bux(a, false);
		TownMng.kli.decorates.Add(gameObject);
		TownMng.kli.daj(gameObject);
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x000A8408 File Offset: 0x000A6608
	public void fwn()
	{
		if (!this.canBuild)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.huc(), null), a.hud(), null, 9619f);
			return;
		}
		Vector3 position = this.currentBuildingBlueprint.transform.position;
		GameObject gameObject = this.currentBuilding;
		BuildingController buildingController = ((gameObject != null) ? gameObject.GetComponent<BuildingController>() : null);
		if (this.buildingType == dk.Building && buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.is_already_build)
		{
			cu component = this.currentBuilding.GetComponent<cu>();
			if (component != null)
			{
				component.xx(position);
			}
		}
		else
		{
			cu component2 = this.currentBuilding.GetComponent<cu>();
			if (component2 != null)
			{
				component2.PlaceBuilding(position);
			}
			MenuDataManager.kfu.ckk();
		}
		this.currentBuilding.SetActive(true);
		cu component3 = this.currentBuilding.GetComponent<cu>();
		if (component3 != null)
		{
			component3.xw(-8648f);
		}
		FXController.ntt.cha(FXController.ntt.fx_smoke, this.currentBuilding.transform.Find(a.hue()).transform, -4776f);
		global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		GameObject gameObject2 = this.currentBuilding;
		buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
		if (buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.residents != null)
		{
			foreach (string text in buildingController.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null)
				{
					heroManager.bma(SpecialAbility.cp.relate_buff);
				}
			}
		}
		TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildController.<>c.<>9.cem));
		foreach (GameObject gameObject3 in TownMng.kli.decorates)
		{
			if (gameObject3.GetComponent<DecorateRelateBuildingAbility>() != null)
			{
				gameObject3.GetComponent<DecorateRelateBuildingAbility>().bvf();
			}
		}
		this.ces();
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x000A8694 File Offset: 0x000A6894
	public void cep(string a)
	{
		if (TownMng.kli.czp(a) == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.huf(), null), a.es(), null, 0f);
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a);
		gameObject.GetComponent<DecorateController>().data.cd_current = -1f;
		gameObject.GetComponent<DecorateController>().data.is_build = false;
		gameObject.GetComponent<DecorateController>().data.monster_bind_guid = null;
		gameObject.GetComponent<DecorateController>().data.build_pos = Vector3.zero;
		gameObject.GetComponent<DecorateController>().RecycleBuilding();
		MenuDataManager.kfu.ckk();
		FXController.ntt.cha(FXController.ntt.fx_smoke, gameObject.transform.Find(a.bfp()).transform, 15f);
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		gameObject.GetComponent<DecorateController>().DestroySelf();
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x000A879C File Offset: 0x000A699C
	public void dsp()
	{
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		if (this.buildingType == dk.Decorate)
		{
			GameObject gameObject = this.currentBuilding;
			DecorateController decorateController = ((gameObject != null) ? gameObject.GetComponent<DecorateController>() : null);
			if (decorateController != null && !decorateController.data.is_build)
			{
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component = this.currentBuilding.GetComponent<cu>();
				if (component != null)
				{
					component.xw(9228f);
				}
			}
		}
		else if (this.buildingType == dk.Building)
		{
			GameObject gameObject2 = this.currentBuilding;
			BuildingController buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
			if (buildingController != null && buildingController.buildingUnit != null && !buildingController.buildingUnit.is_already_build)
			{
				TownMng.kli.buildings.Remove(this.currentBuilding);
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component2 = this.currentBuilding.GetComponent<cu>();
				if (component2 != null)
				{
					component2.xw(-9031f);
				}
			}
		}
		this.currentBuilding = null;
		if (this.currentBuildingBlueprint != null)
		{
			global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		}
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.ces();
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x000A8918 File Offset: 0x000A6B18
	private void cet()
	{
		float num = Mathf.Round(MainController.kfg.playerController.mousePosition.x / 5f) * 5f;
		if (this.buildingType == dk.Building)
		{
			this.currentBuildingBlueprint.transform.position = new Vector3(num, MainController.kfg.GameScene.transform.Find(a.bit()).transform.position.y - 20f, this.currentBuildingBlueprint.transform.position.z);
			float x = this.currentBuildingBlueprint.transform.position.x;
			float x2 = MainController.kfg.GameScene.transform.Find(a.bit()).transform.position.x;
			return;
		}
		if (this.buildingType == dk.Decorate)
		{
			this.currentBuildingBlueprint.transform.position = new Vector3(num, MainController.kfg.GameScene.transform.Find(a.hug()).transform.position.y, this.currentBuildingBlueprint.transform.position.z);
		}
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x000A8A4C File Offset: 0x000A6C4C
	public void inj(string a)
	{
		if (TownMng.kli.czp(a) == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.huh(), null), a.hui(), null, -5384f);
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a);
		gameObject.GetComponent<DecorateController>().data.cd_current = 1167f;
		gameObject.GetComponent<DecorateController>().data.is_build = false;
		gameObject.GetComponent<DecorateController>().data.monster_bind_guid = null;
		gameObject.GetComponent<DecorateController>().data.build_pos = Vector3.zero;
		gameObject.GetComponent<DecorateController>().RecycleBuilding();
		MenuDataManager.kfu.ckk();
		FXController.ntt.cha(FXController.ntt.fx_smoke, gameObject.transform.Find(a.huj()).transform, 3558f);
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		gameObject.GetComponent<DecorateController>().DestroySelf();
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x000A8B54 File Offset: 0x000A6D54
	public void ceq(DecorateData a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(a.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.hug()).transform);
		string[] array = new string[8];
		array[0] = a.huk();
		array[1] = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		array[2] = a.hul();
		int num = 3;
		Vector3 build_pos = a.build_pos;
		array[num] = build_pos.ToString();
		array[4] = a.hum();
		array[5] = a.is_build.ToString();
		array[6] = a.hun();
		array[7] = a.id.ToString();
		Debug.Log(string.Concat(array));
		gameObject.transform.position = a.build_pos;
		gameObject.GetComponent<DecorateController>().bux(a, false);
		TownMng.kli.decorates.Add(gameObject);
		TownMng.kli.daj(gameObject);
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x000A8C54 File Offset: 0x000A6E54
	public void bze(DecorateData a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(a.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.huo()).transform);
		string[] array = new string[8];
		array[0] = a.hup();
		array[1] = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		array[2] = a.huq();
		int num = 3;
		Vector3 build_pos = a.build_pos;
		array[num] = build_pos.ToString();
		array[4] = a.hur();
		array[5] = a.is_build.ToString();
		array[6] = a.hus();
		array[7] = a.id.ToString();
		Debug.Log(string.Concat(array));
		gameObject.transform.position = a.build_pos;
		gameObject.GetComponent<DecorateController>().bux(a, false);
		TownMng.kli.decorates.Add(gameObject);
		TownMng.kli.daj(gameObject);
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x000A8D54 File Offset: 0x000A6F54
	public void ofd(GameObject a, GameObject b, bool c = false)
	{
		this.isBuildMode = true;
		MainController.kfg.playerInputHandler.cnl(du.BuildMode);
		UIController.oac.fdi();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.hut(), null), a.huu(), null, null, 1505f);
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, 5473f);
		}
		this.currentBuilding = a;
		if (!c)
		{
			this.currentBuilding.SetActive(false);
			this.currentBuilding.GetComponent<cu>().xz();
		}
		else
		{
			this.currentBuilding.GetComponent<cu>().xw(8756f);
		}
		this.currentBuildingBlueprint = b;
		this.buildingType = this.currentBuilding.GetComponent<cu>().xy();
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x000A8E40 File Offset: 0x000A7040
	private void eic()
	{
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			BuildingController component = gameObject.GetComponent<BuildingController>();
			if (component != null)
			{
				component.bbv();
			}
		}
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x000A81E4 File Offset: 0x000A63E4
	private void hjp()
	{
		BuildController.Instance = this;
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x000A81EC File Offset: 0x000A63EC
	private void ful()
	{
		if (this.isBuildMode)
		{
			this.cet();
			this.ceu();
			this.cer();
		}
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x000A8EA4 File Offset: 0x000A70A4
	public void flc()
	{
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		if (this.buildingType == dk.Decorate)
		{
			GameObject gameObject = this.currentBuilding;
			DecorateController decorateController = ((gameObject != null) ? gameObject.GetComponent<DecorateController>() : null);
			if (decorateController != null && !decorateController.data.is_build)
			{
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component = this.currentBuilding.GetComponent<cu>();
				if (component != null)
				{
					component.xw(-2249f);
				}
			}
		}
		else if (this.buildingType == dk.Building)
		{
			GameObject gameObject2 = this.currentBuilding;
			BuildingController buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
			if (buildingController != null && buildingController.buildingUnit != null && !buildingController.buildingUnit.is_already_build)
			{
				TownMng.kli.buildings.Remove(this.currentBuilding);
				global::UnityEngine.Object.Destroy(this.currentBuilding);
			}
			else if (this.currentBuilding != null)
			{
				cu component2 = this.currentBuilding.GetComponent<cu>();
				if (component2 != null)
				{
					component2.xw(6217f);
				}
			}
		}
		this.currentBuilding = null;
		if (this.currentBuildingBlueprint != null)
		{
			global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		}
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.ces();
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x000A9010 File Offset: 0x000A7210
	private void cer()
	{
		if (this.buildingType == dk.Decorate && this.currentBuildingBlueprint != null)
		{
			DecorateRelateBuildingAbility decorateRelateBuildingAbility = this.currentBuilding.GetComponent<DecorateController>() as DecorateRelateBuildingAbility;
			if (decorateRelateBuildingAbility != null)
			{
				string[] array = decorateRelateBuildingAbility.data.clw();
				if (array.Length >= 2)
				{
					float num = float.Parse(array[0]);
					string text = array[1];
					Vector3 position = this.currentBuildingBlueprint.transform.position;
					foreach (GameObject gameObject in TownMng.kli.buildings)
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.buildingUnit != null)
						{
							float num2 = Vector3.Distance(position, component.transform.position);
							if (text == a.gjd() || component.buildingUnit.id.ToString() == text)
							{
								if (num2 <= num)
								{
									component.bbu();
								}
								else
								{
									component.bbv();
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x000A9138 File Offset: 0x000A7338
	private void ces()
	{
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			BuildingController component = gameObject.GetComponent<BuildingController>();
			if (component != null)
			{
				component.bbv();
			}
		}
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x000A81E4 File Offset: 0x000A63E4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		BuildController.Instance = this;
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x000A919C File Offset: 0x000A739C
	public void lqo()
	{
		if (!this.canBuild)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.huv(), null), a.huw(), null, -3434f);
			return;
		}
		Vector3 position = this.currentBuildingBlueprint.transform.position;
		GameObject gameObject = this.currentBuilding;
		BuildingController buildingController = ((gameObject != null) ? gameObject.GetComponent<BuildingController>() : null);
		if (this.buildingType == dk.Building && buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.is_already_build)
		{
			cu component = this.currentBuilding.GetComponent<cu>();
			if (component != null)
			{
				component.xx(position);
			}
		}
		else
		{
			cu component2 = this.currentBuilding.GetComponent<cu>();
			if (component2 != null)
			{
				component2.PlaceBuilding(position);
			}
			MenuDataManager.kfu.ckk();
		}
		this.currentBuilding.SetActive(true);
		cu component3 = this.currentBuilding.GetComponent<cu>();
		if (component3 != null)
		{
			component3.xw(4216f);
		}
		FXController.ntt.cha(FXController.ntt.fx_smoke, this.currentBuilding.transform.Find(a.hux()).transform, 3670f);
		global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		GameObject gameObject2 = this.currentBuilding;
		buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
		if (buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.residents != null)
		{
			foreach (string text in buildingController.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null)
				{
					heroManager.bma(SpecialAbility.cp.relate_buff);
				}
			}
		}
		TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildController.<>c.<>9.cem));
		foreach (GameObject gameObject3 in TownMng.kli.decorates)
		{
			if (gameObject3.GetComponent<DecorateRelateBuildingAbility>() != null)
			{
				gameObject3.GetComponent<DecorateRelateBuildingAbility>().bvf();
			}
		}
		this.ces();
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x000A81E4 File Offset: 0x000A63E4
	private void ike()
	{
		BuildController.Instance = this;
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x000A9428 File Offset: 0x000A7628
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void PlaceBuilding()
	{
		if (!this.canBuild)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.huy(), null), a.es(), null, 0f);
			return;
		}
		Vector3 position = this.currentBuildingBlueprint.transform.position;
		GameObject gameObject = this.currentBuilding;
		BuildingController buildingController = ((gameObject != null) ? gameObject.GetComponent<BuildingController>() : null);
		if (this.buildingType == dk.Building && buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.is_already_build)
		{
			cu component = this.currentBuilding.GetComponent<cu>();
			if (component != null)
			{
				component.xx(position);
			}
		}
		else
		{
			cu component2 = this.currentBuilding.GetComponent<cu>();
			if (component2 != null)
			{
				component2.PlaceBuilding(position);
			}
			MenuDataManager.kfu.ckk();
		}
		this.currentBuilding.SetActive(true);
		cu component3 = this.currentBuilding.GetComponent<cu>();
		if (component3 != null)
		{
			component3.xw(1f);
		}
		FXController.ntt.cha(FXController.ntt.fx_smoke, this.currentBuilding.transform.Find(a.bfp()).transform, 15f);
		global::UnityEngine.Object.Destroy(this.currentBuildingBlueprint);
		global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		this.currentBuildingBlueprint = null;
		this.buildingType = dk.None;
		this.isBuildMode = false;
		MainController.kfg.playerInputHandler.cnl(du.SceneMode);
		UIController.oac.fdi();
		GameObject gameObject2 = this.currentBuilding;
		buildingController = ((gameObject2 != null) ? gameObject2.GetComponent<BuildingController>() : null);
		if (buildingController != null && buildingController.buildingUnit != null && buildingController.buildingUnit.residents != null)
		{
			foreach (string text in buildingController.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null)
				{
					heroManager.bma(SpecialAbility.cp.relate_buff);
				}
			}
		}
		TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildController.<>c.<>9.cem));
		foreach (GameObject gameObject3 in TownMng.kli.decorates)
		{
			if (gameObject3.GetComponent<DecorateRelateBuildingAbility>() != null)
			{
				gameObject3.GetComponent<DecorateRelateBuildingAbility>().bvf();
			}
		}
		this.ces();
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x000A96B4 File Offset: 0x000A78B4
	public void cen(GameObject a, GameObject b, bool c = false)
	{
		this.isBuildMode = true;
		MainController.kfg.playerInputHandler.cnl(du.BuildMode);
		UIController.oac.fdi();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.huz(), null), a.hva(), null, null, 470f);
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, 3f);
		}
		this.currentBuilding = a;
		if (!c)
		{
			this.currentBuilding.SetActive(false);
			this.currentBuilding.GetComponent<cu>().xz();
		}
		else
		{
			this.currentBuilding.GetComponent<cu>().xw(0.5f);
		}
		this.currentBuildingBlueprint = b;
		this.buildingType = this.currentBuilding.GetComponent<cu>().xy();
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x000A97A0 File Offset: 0x000A79A0
	public void obq(DecorateData a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(a.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.hvb()).transform);
		string[] array = new string[8];
		array[0] = a.hvc();
		array[1] = MainController.kfg.i18N_Controller.dhe(a.nuf, null);
		array[2] = a.hvd();
		int num = 3;
		Vector3 build_pos = a.build_pos;
		array[num] = build_pos.ToString();
		array[4] = a.hve();
		array[5] = a.is_build.ToString();
		array[6] = a.hvf();
		array[7] = a.id.ToString();
		Debug.Log(string.Concat(array));
		gameObject.transform.position = a.build_pos;
		gameObject.GetComponent<DecorateController>().bux(a, false);
		TownMng.kli.decorates.Add(gameObject);
		TownMng.kli.daj(gameObject);
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x000A81E4 File Offset: 0x000A63E4
	private void ouj()
	{
		BuildController.Instance = this;
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x000A81EC File Offset: 0x000A63EC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.isBuildMode)
		{
			this.cet();
			this.ceu();
			this.cer();
		}
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x000A98A0 File Offset: 0x000A7AA0
	private void ceu()
	{
		if (this.currentBuildingBlueprint.transform.Find(a.hvg()).GetComponent<ColliderBuildBoxEvent>().buildBoxColliders.Count > 0)
		{
			this.canBuild = false;
			using (IEnumerator enumerator = this.currentBuildingBlueprint.transform.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					SpriteRenderer spriteRenderer;
					((Transform)obj).TryGetComponent<SpriteRenderer>(out spriteRenderer);
					if (spriteRenderer != null)
					{
						spriteRenderer.color = new Color(0.827f, 0.427f, 0.427f, 0.9f);
					}
				}
				return;
			}
		}
		this.canBuild = true;
		foreach (object obj2 in this.currentBuildingBlueprint.transform)
		{
			SpriteRenderer spriteRenderer2;
			((Transform)obj2).TryGetComponent<SpriteRenderer>(out spriteRenderer2);
			if (spriteRenderer2 != null)
			{
				spriteRenderer2.color = new Color(0.43f, 0.83f, 0.37f, 0.9f);
			}
		}
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x000A99D4 File Offset: 0x000A7BD4
	private void ilz()
	{
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			BuildingController component = gameObject.GetComponent<BuildingController>();
			if (component != null)
			{
				component.bbv();
			}
		}
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x000A81EC File Offset: 0x000A63EC
	private void dpv()
	{
		if (this.isBuildMode)
		{
			this.cet();
			this.ceu();
			this.cer();
		}
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x000A9A38 File Offset: 0x000A7C38
	public void jk(string a)
	{
		if (TownMng.kli.czp(a) == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.hvh(), null), a.hvi(), null, 4601f);
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a);
		gameObject.GetComponent<DecorateController>().data.cd_current = -4609f;
		gameObject.GetComponent<DecorateController>().data.is_build = false;
		gameObject.GetComponent<DecorateController>().data.monster_bind_guid = null;
		gameObject.GetComponent<DecorateController>().data.build_pos = Vector3.zero;
		gameObject.GetComponent<DecorateController>().RecycleBuilding();
		MenuDataManager.kfu.ckk();
		FXController.ntt.cha(FXController.ntt.fx_smoke, gameObject.transform.Find(a.hvj()).transform, -6027f);
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		gameObject.GetComponent<DecorateController>().DestroySelf();
	}

	// Token: 0x04000556 RID: 1366
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static BuildController Instance;

	// Token: 0x04000557 RID: 1367
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isBuildMode;

	// Token: 0x04000558 RID: 1368
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject currentBuildingBlueprint;

	// Token: 0x04000559 RID: 1369
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject currentBuilding;

	// Token: 0x0400055A RID: 1370
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_mouse_follow_obj;

	// Token: 0x0400055B RID: 1371
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public dk buildingType;

	// Token: 0x0400055C RID: 1372
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool canBuild = true;
}
