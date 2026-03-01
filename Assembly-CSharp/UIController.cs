using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000252 RID: 594
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIController : MonoBehaviour
{
	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06003207 RID: 12807 RVA: 0x00187BA7 File Offset: 0x00185DA7
	// (set) Token: 0x06003202 RID: 12802 RVA: 0x001879E8 File Offset: 0x00185BE8
	public static UIController oac
	{
		get
		{
			if (UIController._instance == null)
			{
				UIController._instance = global::UnityEngine.Object.FindObjectOfType<UIController>();
			}
			return UIController._instance;
		}
		set
		{
			UIController._instance = value;
		}
	}

	// Token: 0x06003203 RID: 12803 RVA: 0x001879E8 File Offset: 0x00185BE8
	public static void cpp(UIController a)
	{
		UIController._instance = a;
	}

	// Token: 0x06003204 RID: 12804 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void fdh()
	{
		this.fdk();
	}

	// Token: 0x06003205 RID: 12805 RVA: 0x001879F8 File Offset: 0x00185BF8
	public void lnw()
	{
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
		this.pnBuilding.GetComponent<PnBuildingDefault>().ClosePanel();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		this.pnBuild.GetComponent<PnBuild>().ClosePanel(null);
		this.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		this.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		this.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
		this.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		this.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		this.pnAltar.GetComponent<PnAltarDefault>().ClosePanel();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
		this.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		this.UIMagic.GetComponent<UIMagic>().fdt();
		this.pnInventory.GetComponent<PnInventory>().ewt();
		this.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
	}

	// Token: 0x06003206 RID: 12806 RVA: 0x00187B48 File Offset: 0x00185D48
	public void fdc(PnBuildingPortrait a)
	{
		for (int i = 0; i < this.pnBuildingPortraitList.Count; i++)
		{
			if (this.pnBuildingPortraitList[i].GetComponent<PnBuildingPortrait>() == a)
			{
				this.pnBuildingPortraitList.Remove(this.pnBuildingPortraitList[i]);
				global::UnityEngine.Object.Destroy(a.gameObject);
			}
		}
	}

	// Token: 0x06003208 RID: 12808 RVA: 0x00187BC5 File Offset: 0x00185DC5
	public void fde(string a, string b, Transform c = null, float d = 0f)
	{
		global::UnityEngine.Object.Instantiate<GameObject>(this.uIMsgBox, this.SceneHandle.transform).GetComponent<UISceneMsg>().ffi(a, b, c, d);
	}

	// Token: 0x06003209 RID: 12809 RVA: 0x00187BEC File Offset: 0x00185DEC
	public PnBuildingPortrait fdb(BuildingController a)
	{
		if (a == null || a.gameObject == null)
		{
			Debug.LogError(a.wsb());
			return null;
		}
		PnBuildingPortrait pnBuildingPortrait = null;
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject == null)
			{
				Debug.LogError(a.wsc());
			}
			else
			{
				PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
				if (component != null && component.building == a.gameObject)
				{
					pnBuildingPortrait = component;
				}
			}
		}
		if (pnBuildingPortrait == null)
		{
			Debug.Log(a.wsd());
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
			if (!gameObject2.activeSelf)
			{
				gameObject2.SetActive(true);
			}
			this.pnBuildingPortraitList.Add(gameObject2);
			pnBuildingPortrait = gameObject2.GetComponent<PnBuildingPortrait>();
			pnBuildingPortrait.ems(a);
		}
		return pnBuildingPortrait;
	}

	// Token: 0x0600320A RID: 12810 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void iap()
	{
		this.fdk();
	}

	// Token: 0x0600320B RID: 12811 RVA: 0x00187CF0 File Offset: 0x00185EF0
	public void hx(BuildingController a, float b = 0f)
	{
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject.GetComponent<PnBuildingPortrait>().building == a.gameObject)
			{
				gameObject.GetComponent<PnBuildingPortrait>().emr(a, b);
				return;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
		if (!gameObject2.activeSelf)
		{
			gameObject2.SetActive(true);
		}
		this.pnBuildingPortraitList.Add(gameObject2);
		gameObject2.GetComponent<PnBuildingPortrait>().emr(a, b);
	}

	// Token: 0x0600320C RID: 12812 RVA: 0x001879E8 File Offset: 0x00185BE8
	public static void ben(UIController a)
	{
		UIController._instance = a;
	}

	// Token: 0x0600320D RID: 12813 RVA: 0x00187DA4 File Offset: 0x00185FA4
	public void epn(BuildingController a, float b = 0f)
	{
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject.GetComponent<PnBuildingPortrait>().building == a.gameObject)
			{
				gameObject.GetComponent<PnBuildingPortrait>().emr(a, b);
				return;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
		if (!gameObject2.activeSelf)
		{
			gameObject2.SetActive(true);
		}
		this.pnBuildingPortraitList.Add(gameObject2);
		gameObject2.GetComponent<PnBuildingPortrait>().emr(a, b);
	}

	// Token: 0x0600320E RID: 12814 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void omx()
	{
		this.fdk();
	}

	// Token: 0x0600320F RID: 12815 RVA: 0x00187E58 File Offset: 0x00186058
	public void si()
	{
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
		this.pnBuilding.GetComponent<PnBuildingDefault>().ClosePanel();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		this.pnBuild.GetComponent<PnBuild>().ClosePanel(null);
		this.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		this.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		this.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
		this.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		this.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		this.pnAltar.GetComponent<PnAltarDefault>().ClosePanel();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
		this.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		this.UIMagic.GetComponent<UIMagic>().fdt();
		this.pnInventory.GetComponent<PnInventory>().ewt();
		this.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
	}

	// Token: 0x06003210 RID: 12816 RVA: 0x00187FA8 File Offset: 0x001861A8
	public PnBuildingPortrait jjp(BuildingController a)
	{
		if (a == null || a.gameObject == null)
		{
			Debug.LogError(a.wse());
			return null;
		}
		PnBuildingPortrait pnBuildingPortrait = null;
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject == null)
			{
				Debug.LogError(a.wsf());
			}
			else
			{
				PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
				if (component != null && component.building == a.gameObject)
				{
					pnBuildingPortrait = component;
				}
			}
		}
		if (pnBuildingPortrait == null)
		{
			Debug.Log(a.wsg());
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
			if (!gameObject2.activeSelf)
			{
				gameObject2.SetActive(true);
			}
			this.pnBuildingPortraitList.Add(gameObject2);
			pnBuildingPortrait = gameObject2.GetComponent<PnBuildingPortrait>();
			pnBuildingPortrait.ems(a);
		}
		return pnBuildingPortrait;
	}

	// Token: 0x06003211 RID: 12817 RVA: 0x001879E8 File Offset: 0x00185BE8
	public static void o(UIController a)
	{
		UIController._instance = a;
	}

	// Token: 0x06003212 RID: 12818 RVA: 0x00187BA7 File Offset: 0x00185DA7
	public static UIController dyr()
	{
		if (UIController._instance == null)
		{
			UIController._instance = global::UnityEngine.Object.FindObjectOfType<UIController>();
		}
		return UIController._instance;
	}

	// Token: 0x06003213 RID: 12819 RVA: 0x00187BA7 File Offset: 0x00185DA7
	public static UIController mwn()
	{
		if (UIController._instance == null)
		{
			UIController._instance = global::UnityEngine.Object.FindObjectOfType<UIController>();
		}
		return UIController._instance;
	}

	// Token: 0x06003214 RID: 12820 RVA: 0x001880AC File Offset: 0x001862AC
	public void fdd()
	{
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject != null)
			{
				PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
				if (component != null)
				{
					component.ClosePanel();
				}
			}
		}
	}

	// Token: 0x06003215 RID: 12821 RVA: 0x00188118 File Offset: 0x00186318
	public void gf(BuildingController a, float b = 0f)
	{
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject.GetComponent<PnBuildingPortrait>().building == a.gameObject)
			{
				gameObject.GetComponent<PnBuildingPortrait>().emr(a, b);
				return;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
		if (!gameObject2.activeSelf)
		{
			gameObject2.SetActive(true);
		}
		this.pnBuildingPortraitList.Add(gameObject2);
		gameObject2.GetComponent<PnBuildingPortrait>().emr(a, b);
	}

	// Token: 0x06003216 RID: 12822 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void hij()
	{
		this.fdk();
	}

	// Token: 0x06003218 RID: 12824 RVA: 0x001881E0 File Offset: 0x001863E0
	public void fgy()
	{
		this.pnInventory.GetComponent<PnInventory>().ewv();
		this.uISceneTop.GetComponent<UISceneTop>().fgd();
		this.pnResource.GetComponent<PnResource>().ezj();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ets();
		this.pnBuilding.GetComponent<PnBuildingDefault>().emh();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().emk();
		this.pnAltar.GetComponent<PnAltarDefault>().ekf();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().eku();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().elt();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
		this.pnBuild.GetComponent<PnBuild>().ema();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ese();
	}

	// Token: 0x06003219 RID: 12825 RVA: 0x001879E8 File Offset: 0x00185BE8
	public static void mzi(UIController a)
	{
		UIController._instance = a;
	}

	// Token: 0x0600321A RID: 12826 RVA: 0x001882B0 File Offset: 0x001864B0
	public void fda(BuildingController a, float b = 0f)
	{
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject.GetComponent<PnBuildingPortrait>().building == a.gameObject)
			{
				gameObject.GetComponent<PnBuildingPortrait>().emr(a, b);
				return;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
		if (!gameObject2.activeSelf)
		{
			gameObject2.SetActive(true);
		}
		this.pnBuildingPortraitList.Add(gameObject2);
		gameObject2.GetComponent<PnBuildingPortrait>().emr(a, b);
	}

	// Token: 0x0600321B RID: 12827 RVA: 0x00188364 File Offset: 0x00186564
	public void fdl()
	{
		this.pnInventory.GetComponent<PnInventory>().ewv();
		this.uISceneTop.GetComponent<UISceneTop>().fgd();
		this.pnResource.GetComponent<PnResource>().ezj();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ets();
		this.pnBuilding.GetComponent<PnBuildingDefault>().emh();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().emk();
		this.pnAltar.GetComponent<PnAltarDefault>().ekf();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().eku();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().elt();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ekr();
		this.pnBuild.GetComponent<PnBuild>().ema();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ese();
	}

	// Token: 0x0600321C RID: 12828 RVA: 0x00188434 File Offset: 0x00186634
	public void fdj()
	{
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
		this.pnBuilding.GetComponent<PnBuildingDefault>().ClosePanel();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		this.pnBuild.GetComponent<PnBuild>().ClosePanel(null);
		this.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		this.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		this.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
		this.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		this.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		this.pnAltar.GetComponent<PnAltarDefault>().ClosePanel();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
		this.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		this.UIMagic.GetComponent<UIMagic>().fdt();
		this.pnInventory.GetComponent<PnInventory>().ewt();
		this.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
	}

	// Token: 0x0600321D RID: 12829 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void dcv()
	{
		this.fdk();
	}

	// Token: 0x0600321E RID: 12830 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void fvy()
	{
		this.fdk();
	}

	// Token: 0x0600321F RID: 12831 RVA: 0x00188584 File Offset: 0x00186784
	public void fdk()
	{
		this.uISceneTop.GetComponent<UISceneTop>().fgd();
		this.pnResource.GetComponent<PnResource>().ezj();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ets();
		this.pnBuilding.GetComponent<PnBuildingDefault>().emh();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().emk();
		this.pnAltar.GetComponent<PnAltarDefault>().ekf();
		this.pnBuild.GetComponent<PnBuild>().ema();
		this.pnCodex.GetComponent<PnCodex>().ene();
		this.pnStats.GetComponent<PnStats>().fbd();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ese();
	}

	// Token: 0x06003220 RID: 12832 RVA: 0x00188634 File Offset: 0x00186834
	public void fdi()
	{
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
		this.pnBuilding.GetComponent<PnBuildingDefault>().ClosePanel();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		this.pnBuild.GetComponent<PnBuild>().ClosePanel(null);
		this.pnCodex.GetComponent<PnCodex>().ClosePanel();
		this.pnInventory.GetComponent<PnInventory>().ClosePanel();
		this.uIMainMenu.GetComponent<UIMainMenu>().fdx();
		this.uIMainMenu.GetComponent<UIMainMenu>().fen();
		this.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		this.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		this.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
		this.pnSetting.GetComponent<PnSetting>().ClosePanel();
		this.pnGuild.GetComponent<PnGuild>().ClosePanel();
		this.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		this.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		this.pnAltar.GetComponent<PnAltarDefault>().ClosePanel();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
		this.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		this.pnStats.GetComponent<PnStats>().ClosePanel();
		this.pnDecorate.GetComponent<PnDecorate>().ClosePanel();
		this.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
		this.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
		this.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		this.pnItemInfo.GetComponent<PnItemInfo>().ClosePanel();
		this.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
		this.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
	}

	// Token: 0x06003221 RID: 12833 RVA: 0x00188834 File Offset: 0x00186A34
	public void bkl()
	{
		this.uISceneTop.GetComponent<UISceneTop>().init();
		this.pnResource.GetComponent<PnResource>().init();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().init();
		this.pnTombInfo.GetComponent<PnTombInfo>().init();
		this.pnBuilding.GetComponent<PnBuildingDefault>().init();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().init();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().init();
		this.pnBuild.GetComponent<PnBuild>().init();
		this.pnCodex.GetComponent<PnCodex>().init();
		this.pnInventory.GetComponent<PnInventory>().init();
		this.pnSetting.GetComponent<PnSetting>().init();
		this.pnStats.GetComponent<PnStats>().init();
		this.UIMagic.GetComponent<UIMagic>().init();
		this.pnDecorate.GetComponent<PnDecorate>().init();
		this.pnHeroManager.GetComponent<PnHeroManager>().init();
		TownMng.kli.OnHonorChanged += this.fdg;
		TownMng.kli.OnCoinChanged += this.fdh;
	}

	// Token: 0x06003222 RID: 12834 RVA: 0x00188960 File Offset: 0x00186B60
	public void gmp()
	{
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
		this.pnBuilding.GetComponent<PnBuildingDefault>().ClosePanel();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		this.pnBuild.GetComponent<PnBuild>().ClosePanel(null);
		this.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		this.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		this.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
		this.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		this.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		this.pnAltar.GetComponent<PnAltarDefault>().ClosePanel();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
		this.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		this.UIMagic.GetComponent<UIMagic>().fdt();
		this.pnInventory.GetComponent<PnInventory>().ewt();
		this.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x00188AB0 File Offset: 0x00186CB0
	public void nxp()
	{
		this.uISceneTop.GetComponent<UISceneTop>().fgd();
		this.pnResource.GetComponent<PnResource>().ezj();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ets();
		this.pnBuilding.GetComponent<PnBuildingDefault>().emh();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().emk();
		this.pnAltar.GetComponent<PnAltarDefault>().ekf();
		this.pnBuild.GetComponent<PnBuild>().ema();
		this.pnCodex.GetComponent<PnCodex>().ene();
		this.pnStats.GetComponent<PnStats>().fbd();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ese();
	}

	// Token: 0x06003224 RID: 12836 RVA: 0x00188B60 File Offset: 0x00186D60
	public void kzr(PnBuildingPortrait a)
	{
		for (int i = 0; i < this.pnBuildingPortraitList.Count; i++)
		{
			if (this.pnBuildingPortraitList[i].GetComponent<PnBuildingPortrait>() == a)
			{
				this.pnBuildingPortraitList.Remove(this.pnBuildingPortraitList[i]);
				global::UnityEngine.Object.Destroy(a.gameObject);
			}
		}
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x00188BC0 File Offset: 0x00186DC0
	public PnBuildingPortrait obx(BuildingController a)
	{
		if (a == null || a.gameObject == null)
		{
			Debug.LogError(a.wsh());
			return null;
		}
		PnBuildingPortrait pnBuildingPortrait = null;
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject == null)
			{
				Debug.LogError(a.wsi());
			}
			else
			{
				PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
				if (component != null && component.building == a.gameObject)
				{
					pnBuildingPortrait = component;
				}
			}
		}
		if (pnBuildingPortrait == null)
		{
			Debug.Log(a.wsj());
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
			if (!gameObject2.activeSelf)
			{
				gameObject2.SetActive(true);
			}
			this.pnBuildingPortraitList.Add(gameObject2);
			pnBuildingPortrait = gameObject2.GetComponent<PnBuildingPortrait>();
			pnBuildingPortrait.ems(a);
		}
		return pnBuildingPortrait;
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x00188CC4 File Offset: 0x00186EC4
	public void fdf()
	{
		this.uISceneTop.GetComponent<UISceneTop>().init();
		this.pnResource.GetComponent<PnResource>().init();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().init();
		this.pnTombInfo.GetComponent<PnTombInfo>().init();
		this.pnBuilding.GetComponent<PnBuildingDefault>().init();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().init();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().init();
		this.pnBuild.GetComponent<PnBuild>().init();
		this.pnCodex.GetComponent<PnCodex>().init();
		this.pnInventory.GetComponent<PnInventory>().init();
		this.pnSetting.GetComponent<PnSetting>().init();
		this.pnStats.GetComponent<PnStats>().init();
		this.UIMagic.GetComponent<UIMagic>().init();
		this.pnDecorate.GetComponent<PnDecorate>().init();
		this.pnHeroManager.GetComponent<PnHeroManager>().init();
		TownMng.kli.OnHonorChanged += this.fdg;
		TownMng.kli.OnCoinChanged += this.fdh;
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x00188DF0 File Offset: 0x00186FF0
	public void ezc()
	{
		this.uISceneTop.GetComponent<UISceneTop>().fgd();
		this.pnResource.GetComponent<PnResource>().ezj();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ets();
		this.pnBuilding.GetComponent<PnBuildingDefault>().emh();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().emk();
		this.pnAltar.GetComponent<PnAltarDefault>().ekf();
		this.pnBuild.GetComponent<PnBuild>().ema();
		this.pnCodex.GetComponent<PnCodex>().ene();
		this.pnStats.GetComponent<PnStats>().fbd();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ese();
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x00188EA0 File Offset: 0x001870A0
	public void ejt(PnBuildingPortrait a)
	{
		for (int i = 0; i < this.pnBuildingPortraitList.Count; i++)
		{
			if (this.pnBuildingPortraitList[i].GetComponent<PnBuildingPortrait>() == a)
			{
				this.pnBuildingPortraitList.Remove(this.pnBuildingPortraitList[i]);
				global::UnityEngine.Object.Destroy(a.gameObject);
			}
		}
	}

	// Token: 0x06003229 RID: 12841 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void fdg()
	{
		this.fdk();
	}

	// Token: 0x0600322A RID: 12842 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void khl()
	{
		this.fdk();
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x00187BA7 File Offset: 0x00185DA7
	public static UIController hza()
	{
		if (UIController._instance == null)
		{
			UIController._instance = global::UnityEngine.Object.FindObjectOfType<UIController>();
		}
		return UIController._instance;
	}

	// Token: 0x0600322C RID: 12844 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void kxt()
	{
		this.fdk();
	}

	// Token: 0x0600322D RID: 12845 RVA: 0x001879F0 File Offset: 0x00185BF0
	private void cyk()
	{
		this.fdk();
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x00187BA7 File Offset: 0x00185DA7
	public static UIController efv()
	{
		if (UIController._instance == null)
		{
			UIController._instance = global::UnityEngine.Object.FindObjectOfType<UIController>();
		}
		return UIController._instance;
	}

	// Token: 0x0600322F RID: 12847 RVA: 0x00188F00 File Offset: 0x00187100
	public void fht(PnBuildingPortrait a)
	{
		for (int i = 0; i < this.pnBuildingPortraitList.Count; i++)
		{
			if (this.pnBuildingPortraitList[i].GetComponent<PnBuildingPortrait>() == a)
			{
				this.pnBuildingPortraitList.Remove(this.pnBuildingPortraitList[i]);
				global::UnityEngine.Object.Destroy(a.gameObject);
			}
		}
	}

	// Token: 0x06003230 RID: 12848 RVA: 0x00188F60 File Offset: 0x00187160
	public void bek(BuildingController a, float b = 0f)
	{
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject.GetComponent<PnBuildingPortrait>().building == a.gameObject)
			{
				gameObject.GetComponent<PnBuildingPortrait>().emr(a, b);
				return;
			}
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
		if (!gameObject2.activeSelf)
		{
			gameObject2.SetActive(true);
		}
		this.pnBuildingPortraitList.Add(gameObject2);
		gameObject2.GetComponent<PnBuildingPortrait>().emr(a, b);
	}

	// Token: 0x06003231 RID: 12849 RVA: 0x00189014 File Offset: 0x00187214
	public void jtd()
	{
		this.uISceneTop.GetComponent<UISceneTop>().fgd();
		this.pnResource.GetComponent<PnResource>().ezj();
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ets();
		this.pnBuilding.GetComponent<PnBuildingDefault>().emh();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().emk();
		this.pnAltar.GetComponent<PnAltarDefault>().ekf();
		this.pnBuild.GetComponent<PnBuild>().ema();
		this.pnCodex.GetComponent<PnCodex>().ene();
		this.pnStats.GetComponent<PnStats>().fbd();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ese();
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x001890C4 File Offset: 0x001872C4
	public void csi()
	{
		this.pnHeroInfo.GetComponent<PnHeroInfo>().ClosePanel();
		this.pnBuilding.GetComponent<PnBuildingDefault>().ClosePanel();
		this.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.pnBuildingInfo.GetComponent<PnBuildingInfo>().ClosePanel();
		this.pnBuild.GetComponent<PnBuild>().ClosePanel(null);
		this.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		this.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		this.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
		this.pnEggInfo.GetComponent<PnEggInfo>().ClosePanel();
		this.pnEggHatchInfo.GetComponent<PnEggHatchInfo>().ClosePanel();
		this.pnAltar.GetComponent<PnAltarDefault>().ClosePanel();
		this.pnAltarLvupInfo.GetComponent<PnAltarLvupInfo>().ClosePanel();
		this.pnAltarVisitInfo.GetComponent<PnAltarVisitInfo>().ClosePanel();
		this.pnAltarJoinInfo.GetComponent<PnAltarJoinInfo>().ClosePanel();
		this.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		this.UIMagic.GetComponent<UIMagic>().fdt();
		this.pnInventory.GetComponent<PnInventory>().ewt();
		this.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
		this.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
	}

	// Token: 0x06003233 RID: 12851 RVA: 0x00189214 File Offset: 0x00187414
	public PnBuildingPortrait dej(BuildingController a)
	{
		if (a == null || a.gameObject == null)
		{
			Debug.LogError(a.wsk());
			return null;
		}
		PnBuildingPortrait pnBuildingPortrait = null;
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject == null)
			{
				Debug.LogError(a.wsl());
			}
			else
			{
				PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
				if (component != null && component.building == a.gameObject)
				{
					pnBuildingPortrait = component;
				}
			}
		}
		if (pnBuildingPortrait == null)
		{
			Debug.Log(a.wsm());
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
			if (!gameObject2.activeSelf)
			{
				gameObject2.SetActive(true);
			}
			this.pnBuildingPortraitList.Add(gameObject2);
			pnBuildingPortrait = gameObject2.GetComponent<PnBuildingPortrait>();
			pnBuildingPortrait.ems(a);
		}
		return pnBuildingPortrait;
	}

	// Token: 0x06003234 RID: 12852 RVA: 0x00189318 File Offset: 0x00187518
	public PnBuildingPortrait hvm(BuildingController a)
	{
		if (a == null || a.gameObject == null)
		{
			Debug.LogError(a.wsn());
			return null;
		}
		PnBuildingPortrait pnBuildingPortrait = null;
		foreach (GameObject gameObject in this.pnBuildingPortraitList)
		{
			if (gameObject == null)
			{
				Debug.LogError(a.wso());
			}
			else
			{
				PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
				if (component != null && component.building == a.gameObject)
				{
					pnBuildingPortrait = component;
				}
			}
		}
		if (pnBuildingPortrait == null)
		{
			Debug.Log(a.wsp());
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.pnBuildingPortrait, this.SceneUI.transform);
			if (!gameObject2.activeSelf)
			{
				gameObject2.SetActive(true);
			}
			this.pnBuildingPortraitList.Add(gameObject2);
			pnBuildingPortrait = gameObject2.GetComponent<PnBuildingPortrait>();
			pnBuildingPortrait.ems(a);
		}
		return pnBuildingPortrait;
	}

	// Token: 0x04000E66 RID: 3686
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static UIController _instance;

	// Token: 0x04000E67 RID: 3687
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject uIMainMenu;

	// Token: 0x04000E68 RID: 3688
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject SceneUI;

	// Token: 0x04000E69 RID: 3689
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject SceneHandle;

	// Token: 0x04000E6A RID: 3690
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject uIMsgBox;

	// Token: 0x04000E6B RID: 3691
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject uISceneTop;

	// Token: 0x04000E6C RID: 3692
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnMonster;

	// Token: 0x04000E6D RID: 3693
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnCodex;

	// Token: 0x04000E6E RID: 3694
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnInventory;

	// Token: 0x04000E6F RID: 3695
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnHeroManager;

	// Token: 0x04000E70 RID: 3696
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnHeroInfo;

	// Token: 0x04000E71 RID: 3697
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnBuilding;

	// Token: 0x04000E72 RID: 3698
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnDecorateDefault;

	// Token: 0x04000E73 RID: 3699
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnBuildingInfo;

	// Token: 0x04000E74 RID: 3700
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnBuild;

	// Token: 0x04000E75 RID: 3701
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnLockInfo;

	// Token: 0x04000E76 RID: 3702
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnCostInfo;

	// Token: 0x04000E77 RID: 3703
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnSetting;

	// Token: 0x04000E78 RID: 3704
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnStats;

	// Token: 0x04000E79 RID: 3705
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnDebug;

	// Token: 0x04000E7A RID: 3706
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnEggInfo;

	// Token: 0x04000E7B RID: 3707
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnEggHatchInfo;

	// Token: 0x04000E7C RID: 3708
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnAltar;

	// Token: 0x04000E7D RID: 3709
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnAltarLvupInfo;

	// Token: 0x04000E7E RID: 3710
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnAltarVisitInfo;

	// Token: 0x04000E7F RID: 3711
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnAltarJoinInfo;

	// Token: 0x04000E80 RID: 3712
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnCreateEggInfo;

	// Token: 0x04000E81 RID: 3713
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject BtnCreateEgg;

	// Token: 0x04000E82 RID: 3714
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnGuild;

	// Token: 0x04000E83 RID: 3715
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnAltarTalk;

	// Token: 0x04000E84 RID: 3716
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnAltarRite;

	// Token: 0x04000E85 RID: 3717
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject barBossHp;

	// Token: 0x04000E86 RID: 3718
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject barCrystalHp;

	// Token: 0x04000E87 RID: 3719
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnResource;

	// Token: 0x04000E88 RID: 3720
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnMonsterInfo;

	// Token: 0x04000E89 RID: 3721
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject UIMagic;

	// Token: 0x04000E8A RID: 3722
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnDecorate;

	// Token: 0x04000E8B RID: 3723
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnDropInfo;

	// Token: 0x04000E8C RID: 3724
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnDecorateInfo;

	// Token: 0x04000E8D RID: 3725
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnDecorateLvupInfo;

	// Token: 0x04000E8E RID: 3726
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnGeneralInfo;

	// Token: 0x04000E8F RID: 3727
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnPopupComfirm;

	// Token: 0x04000E90 RID: 3728
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnBuildingPortrait;

	// Token: 0x04000E91 RID: 3729
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnItemInfo;

	// Token: 0x04000E92 RID: 3730
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnTownBuffCard;

	// Token: 0x04000E93 RID: 3731
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ScreenGuidArrow;

	// Token: 0x04000E94 RID: 3732
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnTombInfo;

	// Token: 0x04000E95 RID: 3733
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pnCodexInfo;

	// Token: 0x04000E96 RID: 3734
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> pnBuildingPortraitList = new List<GameObject>();
}
