using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Kirurobo;
using OPS.Obfuscator.Attribute;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000245 RID: 581
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnSetting : MonoBehaviour
{
	// Token: 0x06003065 RID: 12389 RVA: 0x0017CC02 File Offset: 0x0017AE02
	public void fmn(Vector3 a)
	{
		this.ljv = a;
		this.ljw = true;
		PlayerPrefs.SetString(a.wiy(), this.fba(a));
		PlayerPrefs.Save();
	}

	// Token: 0x06003066 RID: 12390 RVA: 0x0017CC28 File Offset: 0x0017AE28
	private void ezq()
	{
		if (QuickHideHotkeyManager.kgv == null)
		{
			QuickHideHotkeyManager quickHideHotkeyManager = new GameObject(a.wiz()).AddComponent<QuickHideHotkeyManager>();
			quickHideHotkeyManager.toggleQuickHide = this.toggleQuickHide;
			quickHideHotkeyManager.btnQuickHideCustomHotkeyEdit = this.btnQuickHideCustomHotkeyEdit;
			quickHideHotkeyManager.txtQuickHideCustomHotkey = this.txtQuickHideCustomHotkey;
			Debug.Log(a.wja());
			return;
		}
		Debug.LogWarning(a.wjb());
	}

	// Token: 0x06003067 RID: 12391 RVA: 0x0017CC8C File Offset: 0x0017AE8C
	public void ezr()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wjc(), null), a.s(), this.toggleFreePatrol.transform.position + new Vector3(200f, 5f, 0f));
	}

	// Token: 0x06003068 RID: 12392 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void fab()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003069 RID: 12393 RVA: 0x0017CCF2 File Offset: 0x0017AEF2
	public void lxu(bool a)
	{
		this.settingData.isMoonMsg = a;
	}

	// Token: 0x0600306A RID: 12394 RVA: 0x0017CD00 File Offset: 0x0017AF00
	public void ezu(bool a)
	{
		this.settingData.isAutoBless = a;
		if (UIController.oac.pnAltar.activeSelf)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
		}
	}

	// Token: 0x0600306B RID: 12395 RVA: 0x0017CD00 File Offset: 0x0017AF00
	public void eil(bool a)
	{
		this.settingData.isAutoBless = a;
		if (UIController.oac.pnAltar.activeSelf)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
		}
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x0017CD34 File Offset: 0x0017AF34
	public void mnj(bool a)
	{
		this.settingData.isAllPortrait = a;
		if (a)
		{
			for (int i = 0; i < TownMng.kli.buildings.Count; i++)
			{
				TownMng.kli.buildings[i].GetComponent<BuildingController>().isPortraitAlways = true;
				UIController.oac.fda(TownMng.kli.buildings[i].GetComponent<BuildingController>(), -5018f);
			}
			return;
		}
		for (int j = 0; j < TownMng.kli.buildings.Count; j++)
		{
			TownMng.kli.buildings[j].GetComponent<BuildingController>().isPortraitAlways = false;
			UIController.oac.fda(TownMng.kli.buildings[j].GetComponent<BuildingController>(), 6498f);
		}
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void ezx()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x0017CE03 File Offset: 0x0017B003
	public void gwb()
	{
		Application.OpenURL(a.wjd());
	}

	// Token: 0x0600306F RID: 12399 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void emx()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003070 RID: 12400 RVA: 0x0017CE10 File Offset: 0x0017B010
	public void faa()
	{
		if (!this.toggleAltarHint.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wje(), null), a.s(), this.toggleAltarHint.transform.position + new Vector3(200f, 5f, 0f));
		}
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void ezs()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003072 RID: 12402 RVA: 0x0017CE84 File Offset: 0x0017B084
	public void fac(bool a)
	{
		if (TownMng.kli.altar.GetComponent<AltarController>().isAlatarSkin == a)
		{
			return;
		}
		if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialActive && !TutorialManager.kvu.eaj())
		{
			return;
		}
		if (!MainController.kfg.dLC_Checker.DLC_DEV_SUPPORT)
		{
			this.settingData.devSupportAltarSkin = false;
			this.toggleDevSupportAltarSkin.isOn = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.transform.parent.gameObject.SetActive(false);
			return;
		}
		this.settingData.devSupportAltarSkin = a;
		TownMng.kli.altar.GetComponent<AltarController>().xp();
	}

	// Token: 0x06003073 RID: 12403 RVA: 0x0017CF42 File Offset: 0x0017B142
	public int opb()
	{
		return PlayerPrefs.GetInt(a.wjf(), 0);
	}

	// Token: 0x06003074 RID: 12404 RVA: 0x0017CF50 File Offset: 0x0017B150
	public void njv(bool a)
	{
		this.settingData.isMiniScreen = a;
		MainController.kfg.resolutionChange.fca(a);
		this.MiniScreenWidth.gameObject.SetActive(a);
		if (a)
		{
			UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = true;
			return;
		}
		UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = false;
	}

	// Token: 0x06003075 RID: 12405 RVA: 0x0017CFB8 File Offset: 0x0017B1B8
	public void fan()
	{
		base.gameObject.SetActive(true);
		if (TownMng.kli.altarController.altarUnit.level >= 8)
		{
			this.toggleAutoBless.interactable = true;
			return;
		}
		this.toggleAutoBless.interactable = false;
	}

	// Token: 0x06003076 RID: 12406 RVA: 0x0017CFF6 File Offset: 0x0017B1F6
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickSurvey()
	{
		Application.OpenURL(a.wjg());
	}

	// Token: 0x06003077 RID: 12407 RVA: 0x0017D004 File Offset: 0x0017B204
	public void hzz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wjh(), null), a.wji(), this.toggleFreePatrol.transform.position + new Vector3(-7978f, -9376f, -861f));
	}

	// Token: 0x06003078 RID: 12408 RVA: 0x0017D06A File Offset: 0x0017B26A
	public void fxp()
	{
		this.ThanksInfoPanel.SetActive(true);
	}

	// Token: 0x06003079 RID: 12409 RVA: 0x0017D078 File Offset: 0x0017B278
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void OnToggleTopmostValueChanged(bool value)
	{
		Debug.Log(a.wjj() + value.ToString());
		this.settingData.isTopmost = value;
		if (UniWindowController.oim != null)
		{
			UniWindowController.oim.oiq = value;
		}
	}

	// Token: 0x0600307A RID: 12410 RVA: 0x0017D0B4 File Offset: 0x0017B2B4
	public void luh()
	{
		if (!this.toggleAutoBless.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wjk(), null), a.wjl(), this.toggleAutoBless.transform.position + new Vector3(5124f, -6454f, -758f));
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wjm(), null), a.wjn(), this.toggleAutoBless.transform.position + new Vector3(7339f, 5894f, -5524f));
	}

	// Token: 0x0600307B RID: 12411 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void dav()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600307C RID: 12412 RVA: 0x0017D184 File Offset: 0x0017B384
	public void faj(bool a)
	{
		this.settingData.isAllPortrait = a;
		if (a)
		{
			for (int i = 0; i < TownMng.kli.buildings.Count; i++)
			{
				TownMng.kli.buildings[i].GetComponent<BuildingController>().isPortraitAlways = true;
				UIController.oac.fda(TownMng.kli.buildings[i].GetComponent<BuildingController>(), -1f);
			}
			return;
		}
		for (int j = 0; j < TownMng.kli.buildings.Count; j++)
		{
			TownMng.kli.buildings[j].GetComponent<BuildingController>().isPortraitAlways = false;
			UIController.oac.fda(TownMng.kli.buildings[j].GetComponent<BuildingController>(), 0.1f);
		}
	}

	// Token: 0x0600307D RID: 12413 RVA: 0x0017CCF2 File Offset: 0x0017AEF2
	public void fak(bool a)
	{
		this.settingData.isMoonMsg = a;
	}

	// Token: 0x0600307E RID: 12414 RVA: 0x0017D253 File Offset: 0x0017B453
	public void oij()
	{
		this.PnSaveData.SetActive(!this.PnSaveData.activeSelf);
	}

	// Token: 0x0600307F RID: 12415 RVA: 0x0017D270 File Offset: 0x0017B470
	public void far(int a)
	{
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(true);
			return;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(false);
	}

	// Token: 0x06003080 RID: 12416 RVA: 0x0017D2D6 File Offset: 0x0017B4D6
	public void fam()
	{
		this.RawImage.GetComponent<RectTransform>().anchoredPosition = this.faw();
	}

	// Token: 0x06003081 RID: 12417 RVA: 0x0017D2F4 File Offset: 0x0017B4F4
	public void ca()
	{
		if (!this.toggleAutoBless.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wjo(), null), a.wjp(), this.toggleAutoBless.transform.position + new Vector3(-8553f, -2632f, -2434f));
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wjq(), null), a.wjr(), this.toggleAutoBless.transform.position + new Vector3(-9555f, -9469f, 7590f));
	}

	// Token: 0x06003082 RID: 12418 RVA: 0x0017D3C1 File Offset: 0x0017B5C1
	public void jgm(bool a)
	{
		this.settingData.isMuteBackground = a;
	}

	// Token: 0x06003083 RID: 12419 RVA: 0x0017D3D0 File Offset: 0x0017B5D0
	public void ezv(bool a)
	{
		this.settingData.isSkyBackgroundOpen = a;
		SkyController skyController = MainController.kfg.skyController;
		if (skyController != null)
		{
			skyController.cbf(a);
			return;
		}
		Debug.LogWarning(a.wjs());
	}

	// Token: 0x06003084 RID: 12420 RVA: 0x0017D40F File Offset: 0x0017B60F
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickLoad()
	{
		MainController.kfg.saveManager.dks(0);
	}

	// Token: 0x06003085 RID: 12421 RVA: 0x0017D424 File Offset: 0x0017B624
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.settingData.isMuteMusic != this.toggleMusic.isOn)
		{
			this.settingData.isMuteMusic = this.toggleMusic.isOn;
			AudioManager.nou.ve(this.settingData.isMuteMusic);
		}
		if (this.settingData.isMuteSFX != this.toggleSFX.isOn)
		{
			this.settingData.isMuteSFX = this.toggleSFX.isOn;
			AudioManager.nou.vi(this.settingData.isMuteSFX);
		}
		if (this.settingData.musicVolume != this.sliderMusic.value)
		{
			this.settingData.musicVolume = this.sliderMusic.value;
			AudioManager.nou.vf(this.settingData.musicVolume);
		}
		if (this.settingData.sfxVolume != this.sliderSFX.value)
		{
			this.settingData.sfxVolume = this.sliderSFX.value;
			AudioManager.nou.vg(this.settingData.sfxVolume);
		}
		if (this.settingData.altarHint != this.toggleAltarHint.isOn)
		{
			this.settingData.altarHint = this.toggleAltarHint.isOn;
		}
		if (this.settingData.damageWords != this.toggleDamageWords.isOn)
		{
			this.settingData.damageWords = this.toggleDamageWords.isOn;
		}
		if (this.settingData.isTopmost != this.toggleTopmost.isOn)
		{
			this.settingData.isTopmost = this.toggleTopmost.isOn;
			this.OnToggleTopmostValueChanged(this.settingData.isTopmost);
		}
		if (this.settingData.isMuteBackground != this.toggleMuteBackground.isOn)
		{
			this.settingData.isMuteBackground = this.toggleMuteBackground.isOn;
			this.faf(this.settingData.isMuteBackground);
		}
		if (this.settingData.isSkyBackgroundOpen != this.toggleSkyBackground.isOn)
		{
			this.settingData.isSkyBackgroundOpen = this.toggleSkyBackground.isOn;
			this.ezv(this.settingData.isSkyBackgroundOpen);
		}
	}

	// Token: 0x06003086 RID: 12422 RVA: 0x0017D656 File Offset: 0x0017B856
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickQQGroup()
	{
		Application.OpenURL(a.wjt());
	}

	// Token: 0x06003087 RID: 12423 RVA: 0x0017D3C1 File Offset: 0x0017B5C1
	public void jer(bool a)
	{
		this.settingData.isMuteBackground = a;
	}

	// Token: 0x06003088 RID: 12424 RVA: 0x0017D253 File Offset: 0x0017B453
	public void ihu()
	{
		this.PnSaveData.SetActive(!this.PnSaveData.activeSelf);
	}

	// Token: 0x06003089 RID: 12425 RVA: 0x0017D662 File Offset: 0x0017B862
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickDelete()
	{
		MainController.kfg.saveManager.dkv(0);
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x0017CCF2 File Offset: 0x0017AEF2
	public void gge(bool a)
	{
		this.settingData.isMoonMsg = a;
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x0017D674 File Offset: 0x0017B874
	public void fap()
	{
		this.ThanksInfoPanel.SetActive(false);
	}

	// Token: 0x0600308C RID: 12428 RVA: 0x0017D684 File Offset: 0x0017B884
	private void ofs()
	{
		if (QuickHideHotkeyManager.kgv == null)
		{
			QuickHideHotkeyManager quickHideHotkeyManager = new GameObject(a.wju()).AddComponent<QuickHideHotkeyManager>();
			quickHideHotkeyManager.toggleQuickHide = this.toggleQuickHide;
			quickHideHotkeyManager.btnQuickHideCustomHotkeyEdit = this.btnQuickHideCustomHotkeyEdit;
			quickHideHotkeyManager.txtQuickHideCustomHotkey = this.txtQuickHideCustomHotkey;
			Debug.Log(a.wjv());
			return;
		}
		Debug.LogWarning(a.wjw());
	}

	// Token: 0x0600308D RID: 12429 RVA: 0x0017D662 File Offset: 0x0017B862
	public void mwj()
	{
		MainController.kfg.saveManager.dkv(0);
	}

	// Token: 0x0600308E RID: 12430 RVA: 0x0017D6E8 File Offset: 0x0017B8E8
	public void mwr(bool a)
	{
		if (TownMng.kli.altar.GetComponent<AltarController>().isAlatarSkin == a)
		{
			return;
		}
		if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialActive && !TutorialManager.kvu.eaj())
		{
			return;
		}
		if (!MainController.kfg.dLC_Checker.DLC_DEV_SUPPORT)
		{
			this.settingData.devSupportAltarSkin = false;
			this.toggleDevSupportAltarSkin.isOn = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.transform.parent.gameObject.SetActive(false);
			return;
		}
		this.settingData.devSupportAltarSkin = a;
		TownMng.kli.altar.GetComponent<AltarController>().xp();
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x0017CD00 File Offset: 0x0017AF00
	public void joo(bool a)
	{
		this.settingData.isAutoBless = a;
		if (UIController.oac.pnAltar.activeSelf)
		{
			UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
		}
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x0017D7A6 File Offset: 0x0017B9A6
	public float gf()
	{
		return PlayerPrefs.GetFloat(a.wjx(), 3022f);
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x0017D7B7 File Offset: 0x0017B9B7
	public void fav(int a)
	{
		PlayerPrefs.SetInt(a.wjy(), a);
		PlayerPrefs.Save();
	}

	// Token: 0x06003092 RID: 12434 RVA: 0x0017D7CC File Offset: 0x0017B9CC
	public Vector3 faw()
	{
		string @string = PlayerPrefs.GetString(a.wjz(), a.s());
		if (string.IsNullOrEmpty(@string))
		{
			return Vector3.zero;
		}
		return this.fbb(@string);
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x0017D7FE File Offset: 0x0017B9FE
	public void nyu(bool value)
	{
		Debug.Log(a.wka() + value.ToString());
		this.settingData.isTopmost = value;
		if (UniWindowController.oim != null)
		{
			UniWindowController.oim.oiq = value;
		}
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x0017D83C File Offset: 0x0017BA3C
	public Vector3 fay()
	{
		if (!this.ljw)
		{
			string @string = PlayerPrefs.GetString(a.wkb(), a.s());
			if (string.IsNullOrEmpty(@string))
			{
				this.ljv = Vector3.zero;
			}
			else
			{
				this.ljv = this.fbb(@string);
			}
			this.ljw = true;
		}
		return this.ljv;
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x0017D890 File Offset: 0x0017BA90
	public void faz(Vector3 a)
	{
		this.ljv = a;
		this.ljw = true;
		PlayerPrefs.SetString(a.wkb(), this.fba(a));
		PlayerPrefs.Save();
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x0017D8B6 File Offset: 0x0017BAB6
	public float fas()
	{
		return PlayerPrefs.GetFloat(a.wkc(), 1f);
	}

	// Token: 0x06003097 RID: 12439 RVA: 0x0017D8C8 File Offset: 0x0017BAC8
	public void kah(bool a)
	{
		this.settingData.isMiniScreen = a;
		MainController.kfg.resolutionChange.fca(a);
		this.MiniScreenWidth.gameObject.SetActive(a);
		if (a)
		{
			UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = true;
			return;
		}
		UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = false;
	}

	// Token: 0x06003098 RID: 12440 RVA: 0x0017D674 File Offset: 0x0017B874
	public void nmd()
	{
		this.ThanksInfoPanel.SetActive(false);
	}

	// Token: 0x06003099 RID: 12441 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600309A RID: 12442 RVA: 0x0017CFB8 File Offset: 0x0017B1B8
	public void jh()
	{
		base.gameObject.SetActive(true);
		if (TownMng.kli.altarController.altarUnit.level >= 8)
		{
			this.toggleAutoBless.interactable = true;
			return;
		}
		this.toggleAutoBless.interactable = false;
	}

	// Token: 0x0600309B RID: 12443 RVA: 0x0017D674 File Offset: 0x0017B874
	public void ddh()
	{
		this.ThanksInfoPanel.SetActive(false);
	}

	// Token: 0x0600309C RID: 12444 RVA: 0x0017D930 File Offset: 0x0017BB30
	public void ezw()
	{
		if (!this.toggleAutoBless.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wkd(), null), a.s(), this.toggleAutoBless.transform.position + new Vector3(200f, 5f, 0f));
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wke(), null), a.s(), this.toggleAutoBless.transform.position + new Vector3(200f, 5f, 0f));
	}

	// Token: 0x0600309D RID: 12445 RVA: 0x0017DA00 File Offset: 0x0017BC00
	private void nsf()
	{
		if (QuickHideHotkeyManager.kgv == null)
		{
			QuickHideHotkeyManager quickHideHotkeyManager = new GameObject(a.wkf()).AddComponent<QuickHideHotkeyManager>();
			quickHideHotkeyManager.toggleQuickHide = this.toggleQuickHide;
			quickHideHotkeyManager.btnQuickHideCustomHotkeyEdit = this.btnQuickHideCustomHotkeyEdit;
			quickHideHotkeyManager.txtQuickHideCustomHotkey = this.txtQuickHideCustomHotkey;
			Debug.Log(a.wkg());
			return;
		}
		Debug.LogWarning(a.wkh());
	}

	// Token: 0x0600309E RID: 12446 RVA: 0x0017D662 File Offset: 0x0017B862
	public void cka()
	{
		MainController.kfg.saveManager.dkv(0);
	}

	// Token: 0x0600309F RID: 12447 RVA: 0x0017D40F File Offset: 0x0017B60F
	public void ov()
	{
		MainController.kfg.saveManager.dks(0);
	}

	// Token: 0x060030A0 RID: 12448 RVA: 0x0017DA61 File Offset: 0x0017BC61
	private string nnt(Vector3 a)
	{
		return string.Format(a.wki(), a.x, a.y, a.z);
	}

	// Token: 0x060030A1 RID: 12449 RVA: 0x0017DA8E File Offset: 0x0017BC8E
	public int gqa()
	{
		return PlayerPrefs.GetInt(a.wkj(), 0);
	}

	// Token: 0x060030A2 RID: 12450 RVA: 0x0017DA9B File Offset: 0x0017BC9B
	public void moh(int a)
	{
		this.fav(a);
		Debug.Log(a.wkk());
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.fae());
			return;
		}
		Debug.Log(a.wkl());
		this.faq();
	}

	// Token: 0x060030A3 RID: 12451 RVA: 0x0017DAD9 File Offset: 0x0017BCD9
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickMail()
	{
		Application.OpenURL(a.wkm());
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x0017DAE8 File Offset: 0x0017BCE8
	public void fko(bool a)
	{
		this.settingData.isAllPortrait = a;
		if (a)
		{
			for (int i = 0; i < TownMng.kli.buildings.Count; i++)
			{
				TownMng.kli.buildings[i].GetComponent<BuildingController>().isPortraitAlways = true;
				UIController.oac.fda(TownMng.kli.buildings[i].GetComponent<BuildingController>(), 8529f);
			}
			return;
		}
		for (int j = 0; j < TownMng.kli.buildings.Count; j++)
		{
			TownMng.kli.buildings[j].GetComponent<BuildingController>().isPortraitAlways = false;
			UIController.oac.fda(TownMng.kli.buildings[j].GetComponent<BuildingController>(), -6546f);
		}
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x0017DBB7 File Offset: 0x0017BDB7
	public void drr()
	{
		Application.OpenURL(a.wkn());
	}

	// Token: 0x060030A6 RID: 12454 RVA: 0x0017DBC4 File Offset: 0x0017BDC4
	public void otf()
	{
		if (!this.toggleAutoBless.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wko(), null), a.wkp(), this.toggleAutoBless.transform.position + new Vector3(7251f, 9152f, -7026f));
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wkq(), null), a.wkr(), this.toggleAutoBless.transform.position + new Vector3(8501f, 85f, -7522f));
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x0017D253 File Offset: 0x0017B453
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickSave()
	{
		this.PnSaveData.SetActive(!this.PnSaveData.activeSelf);
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x0017D2D6 File Offset: 0x0017B4D6
	public void jqq()
	{
		this.RawImage.GetComponent<RectTransform>().anchoredPosition = this.faw();
	}

	// Token: 0x060030A9 RID: 12457 RVA: 0x0017DC94 File Offset: 0x0017BE94
	public void fxj()
	{
		if (!this.toggleDevSupportAltarSkin.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wks(), null), a.wkt(), this.toggleDevSupportAltarSkin.transform.position + new Vector3(3860f, -7302f, -3956f));
		}
	}

	// Token: 0x060030AA RID: 12458 RVA: 0x0017DD08 File Offset: 0x0017BF08
	public void bxi(bool a)
	{
		if (TownMng.kli.altar.GetComponent<AltarController>().isAlatarSkin == a)
		{
			return;
		}
		if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialActive && !TutorialManager.kvu.eaj())
		{
			return;
		}
		if (!MainController.kfg.dLC_Checker.DLC_DEV_SUPPORT)
		{
			this.settingData.devSupportAltarSkin = false;
			this.toggleDevSupportAltarSkin.isOn = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.transform.parent.gameObject.SetActive(false);
			return;
		}
		this.settingData.devSupportAltarSkin = a;
		TownMng.kli.altar.GetComponent<AltarController>().xp();
	}

	// Token: 0x060030AB RID: 12459 RVA: 0x0017DDC8 File Offset: 0x0017BFC8
	public void jee()
	{
		if (!this.toggleDevSupportAltarSkin.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wku(), null), a.wkv(), this.toggleDevSupportAltarSkin.transform.position + new Vector3(7690f, 1366f, -297f));
		}
	}

	// Token: 0x060030AC RID: 12460 RVA: 0x0017DE3B File Offset: 0x0017C03B
	private IEnumerator fwl()
	{
		yield return null;
		Debug.Log(a.wix());
		this.faq();
		yield break;
	}

	// Token: 0x060030AD RID: 12461 RVA: 0x0017DE4C File Offset: 0x0017C04C
	public void mlt()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wkw(), null), a.wkx(), this.toggleFreePatrol.transform.position + new Vector3(7648f, 4009f, -6506f));
	}

	// Token: 0x060030AE RID: 12462 RVA: 0x00117E98 File Offset: 0x00116098
	public void hvs()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void jwu()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060030B0 RID: 12464 RVA: 0x0017DEB4 File Offset: 0x0017C0B4
	public void fhz()
	{
		if (!this.toggleAltarHint.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wky(), null), a.wkz(), this.toggleAltarHint.transform.position + new Vector3(5449f, 8264f, -1509f));
		}
	}

	// Token: 0x060030B1 RID: 12465 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void msr()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x0017DF27 File Offset: 0x0017C127
	public void ezt(bool a)
	{
		this.settingData.isFreePatrol = a;
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void cxw()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060030B4 RID: 12468 RVA: 0x0017DF35 File Offset: 0x0017C135
	public void bmw(int a)
	{
		this.fav(a);
		Debug.Log(a.wla());
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.fae());
			return;
		}
		Debug.Log(a.wlb());
		this.faq();
	}

	// Token: 0x060030B5 RID: 12469 RVA: 0x0017DF74 File Offset: 0x0017C174
	public void fag(bool a)
	{
		this.settingData.isMiniScreen = a;
		MainController.kfg.resolutionChange.fca(a);
		this.MiniScreenWidth.gameObject.SetActive(a);
		if (a)
		{
			UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = true;
			return;
		}
		UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = false;
	}

	// Token: 0x060030B6 RID: 12470 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void nfk()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060030B7 RID: 12471 RVA: 0x0017DFDC File Offset: 0x0017C1DC
	public void krn()
	{
		if (!this.toggleDevSupportAltarSkin.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wlc(), null), a.wld(), this.toggleDevSupportAltarSkin.transform.position + new Vector3(6329f, -4664f, -7336f));
		}
	}

	// Token: 0x060030B9 RID: 12473 RVA: 0x0017E064 File Offset: 0x0017C264
	public void bze(int a)
	{
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(true);
			return;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(false);
	}

	// Token: 0x060030BA RID: 12474 RVA: 0x0017E0CA File Offset: 0x0017C2CA
	public void fax(Vector3 a)
	{
		PlayerPrefs.SetString(a.wjz(), this.fba(a));
		PlayerPrefs.Save();
	}

	// Token: 0x060030BB RID: 12475 RVA: 0x0017E0E4 File Offset: 0x0017C2E4
	public void itl()
	{
		if (!this.toggleAltarHint.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wle(), null), a.wlf(), this.toggleAltarHint.transform.position + new Vector3(-3900f, 940f, -737f));
		}
	}

	// Token: 0x060030BC RID: 12476 RVA: 0x0017E158 File Offset: 0x0017C358
	public void mon(bool a)
	{
		if (TownMng.kli.altar.GetComponent<AltarController>().isAlatarSkin == a)
		{
			return;
		}
		if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialActive && !TutorialManager.kvu.eaj())
		{
			return;
		}
		if (!MainController.kfg.dLC_Checker.DLC_DEV_SUPPORT)
		{
			this.settingData.devSupportAltarSkin = false;
			this.toggleDevSupportAltarSkin.isOn = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.transform.parent.gameObject.SetActive(false);
			return;
		}
		this.settingData.devSupportAltarSkin = a;
		TownMng.kli.altar.GetComponent<AltarController>().xp();
	}

	// Token: 0x060030BD RID: 12477 RVA: 0x0017E216 File Offset: 0x0017C416
	public void jba(bool value)
	{
		Debug.Log(a.wlg() + value.ToString());
		this.settingData.isTopmost = value;
		if (UniWindowController.oim != null)
		{
			UniWindowController.oim.oiq = value;
		}
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x0017E254 File Offset: 0x0017C454
	public Vector3 mox()
	{
		if (!this.ljw)
		{
			string @string = PlayerPrefs.GetString(a.wlh(), a.wli());
			if (string.IsNullOrEmpty(@string))
			{
				this.ljv = Vector3.zero;
			}
			else
			{
				this.ljv = this.fbb(@string);
			}
			this.ljw = true;
		}
		return this.ljv;
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x0017E2A8 File Offset: 0x0017C4A8
	public void ncx()
	{
		Application.OpenURL(a.wlj());
	}

	// Token: 0x060030C0 RID: 12480 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void ezz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060030C1 RID: 12481 RVA: 0x0017E2B4 File Offset: 0x0017C4B4
	public void gce()
	{
		if (!this.toggleDevSupportAltarSkin.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wlk(), null), a.wll(), this.toggleDevSupportAltarSkin.transform.position + new Vector3(-598f, 4333f, 7864f));
		}
	}

	// Token: 0x060030C2 RID: 12482 RVA: 0x0017E328 File Offset: 0x0017C528
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.versionText.GetComponent<TextMeshProUGUI>().text = a.wlm() + Application.version;
		if (SteamManager.nxc)
		{
			string text = SteamApps.GetAppBuildId().ToString();
			if (!string.IsNullOrEmpty(text))
			{
				TextMeshProUGUI component = this.versionText.GetComponent<TextMeshProUGUI>();
				component.text = component.text + a.jdl() + text;
				Debug.Log(a.wln() + text);
			}
		}
		else
		{
			Debug.Log(a.wlo());
		}
		this.fal();
		this.OriginalRawImagePosition = this.RawImage.GetComponent<RectTransform>().anchoredPosition;
		this.ThanksBtn.GetComponent<InfoMouseEvent>().OnEnterChanged += this.fao;
		this.ThanksBtn.GetComponent<InfoMouseEvent>().OnExitChanged += this.fap;
	}

	// Token: 0x060030C3 RID: 12483 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void gmh()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060030C4 RID: 12484 RVA: 0x0017E408 File Offset: 0x0017C608
	public void mcz()
	{
		int num = Display.displays.Length;
		int num2 = this.fau();
		if (num < num2)
		{
			this.fav(0);
			num2 = 0;
		}
		if (num2 != this.dropdownWindow.value)
		{
			this.dropdownWindow.value = num2;
		}
		MainController.kfg.resolutionChange.fbx(this.fas());
		this.fam();
		MainController.kfg.i18N_Controller.dhd((fk)this.settingData.language);
		AudioManager.nou.vf(this.settingData.musicVolume);
		this.sliderMusic.value = this.settingData.musicVolume;
		AudioManager.nou.vg(this.settingData.sfxVolume);
		this.sliderSFX.value = this.settingData.sfxVolume;
		AudioManager.nou.ve(this.settingData.isMuteMusic);
		this.toggleMusic.isOn = this.settingData.isMuteMusic;
		AudioManager.nou.vi(this.settingData.isMuteSFX);
		this.toggleSFX.isOn = this.settingData.isMuteSFX;
		this.toggleMuteBackground.isOn = this.settingData.isMuteBackground;
		this.toggleAltarHint.isOn = this.settingData.altarHint;
		this.toggleTopmost.isOn = this.settingData.isTopmost;
		this.OnToggleTopmostValueChanged(this.settingData.isTopmost);
		this.toggleHideIcon.isOn = this.settingData.isHideIcon;
		this.fai(this.settingData.isHideIcon);
		this.toggleMiniScreen.isOn = this.settingData.isMiniScreen;
		this.fag(this.settingData.isMiniScreen);
		this.toggleMiniScreenAnchor.isOn = this.settingData.isMiniScreenAnchor;
		this.fah(this.settingData.isMiniScreenAnchor);
		this.toggleAllPortrait.isOn = this.settingData.isAllPortrait;
		this.faj(this.settingData.isAllPortrait);
		this.toggleMoonMsg.isOn = this.settingData.isMoonMsg;
		this.toggleDamageWords.isOn = this.settingData.damageWords;
		this.toggleFreePatrol.isOn = this.settingData.isFreePatrol;
		this.toggleAutoBless.isOn = this.settingData.isAutoBless;
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.ezv(this.settingData.isSkyBackgroundOpen);
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.toggleDevSupportAltarSkin.onValueChanged.RemoveListener(new UnityAction<bool>(this.fac));
		this.toggleDevSupportAltarSkin.isOn = this.settingData.devSupportAltarSkin;
		this.toggleDevSupportAltarSkin.onValueChanged.AddListener(new UnityAction<bool>(this.fac));
		this.languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = this.settingData.language;
		this.languageDropdown.GetComponent<DropDown_I18N>().uu(this.settingData.language);
	}

	// Token: 0x060030C5 RID: 12485 RVA: 0x00117E98 File Offset: 0x00116098
	public void nzo()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060030C6 RID: 12486 RVA: 0x0017E738 File Offset: 0x0017C938
	public void ezy()
	{
		if (!this.toggleDevSupportAltarSkin.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wje(), null), a.s(), this.toggleDevSupportAltarSkin.transform.position + new Vector3(200f, 5f, 0f));
		}
	}

	// Token: 0x060030C7 RID: 12487 RVA: 0x0017E7AC File Offset: 0x0017C9AC
	public void mij(int value)
	{
		if (value > 0 && this.FixRawImageValue >= -90)
		{
			return;
		}
		if (value < 0 && this.FixRawImageValue <= -48)
		{
			return;
		}
		this.FixRawImageValue += value;
		Vector3 vector = this.OriginalRawImagePosition + new Vector3(-1146f, (float)this.FixRawImageValue, 6573f);
		this.fax(vector);
		this.fam();
	}

	// Token: 0x060030C8 RID: 12488 RVA: 0x0017E814 File Offset: 0x0017CA14
	public void hsf(bool a)
	{
		this.settingData.isMiniScreen = a;
		MainController.kfg.resolutionChange.fca(a);
		this.MiniScreenWidth.gameObject.SetActive(a);
		if (a)
		{
			UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = true;
			return;
		}
		UIController.oac.SceneUI.GetComponent<RectMask2D>().enabled = false;
	}

	// Token: 0x060030C9 RID: 12489 RVA: 0x0017E87C File Offset: 0x0017CA7C
	public void bhi(bool a)
	{
		if (TownMng.kli.altar.GetComponent<AltarController>().isAlatarSkin == a)
		{
			return;
		}
		if (TutorialManager.kvu != null && TutorialManager.kvu.isTutorialActive && !TutorialManager.kvu.eaj())
		{
			return;
		}
		if (!MainController.kfg.dLC_Checker.DLC_DEV_SUPPORT)
		{
			this.settingData.devSupportAltarSkin = false;
			this.toggleDevSupportAltarSkin.isOn = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.transform.parent.gameObject.SetActive(false);
			return;
		}
		this.settingData.devSupportAltarSkin = a;
		TownMng.kli.altar.GetComponent<AltarController>().xp();
	}

	// Token: 0x060030CA RID: 12490 RVA: 0x0017D674 File Offset: 0x0017B874
	public void kvc()
	{
		this.ThanksInfoPanel.SetActive(false);
	}

	// Token: 0x060030CB RID: 12491 RVA: 0x0017E93A File Offset: 0x0017CB3A
	public void chx(int a)
	{
		PlayerPrefs.SetInt(a.wlp(), a);
		PlayerPrefs.Save();
	}

	// Token: 0x060030CC RID: 12492 RVA: 0x0017DE3B File Offset: 0x0017C03B
	private IEnumerator nc()
	{
		yield return null;
		Debug.Log(a.wix());
		this.faq();
		yield break;
	}

	// Token: 0x060030CD RID: 12493 RVA: 0x0017E94C File Offset: 0x0017CB4C
	public void flc()
	{
		if (!this.toggleAutoBless.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wlq(), null), a.wlr(), this.toggleAutoBless.transform.position + new Vector3(4766f, 8179f, 664f));
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wls(), null), a.wlt(), this.toggleAutoBless.transform.position + new Vector3(8744f, -4275f, 6015f));
	}

	// Token: 0x060030CE RID: 12494 RVA: 0x0017DE3B File Offset: 0x0017C03B
	private IEnumerator kau()
	{
		yield return null;
		Debug.Log(a.wix());
		this.faq();
		yield break;
	}

	// Token: 0x060030CF RID: 12495 RVA: 0x0017EA19 File Offset: 0x0017CC19
	public void fai(bool a)
	{
		this.settingData.isHideIcon = a;
		if (a)
		{
			hf.HideIcon();
			return;
		}
		hf.ShowIcon();
	}

	// Token: 0x060030D0 RID: 12496 RVA: 0x0017EA38 File Offset: 0x0017CC38
	private Vector3 fbb(string a)
	{
		try
		{
			string[] array = a.Split(',', StringSplitOptions.None);
			if (array.Length == 3)
			{
				float num = float.Parse(array[0]);
				float num2 = float.Parse(array[1]);
				float num3 = float.Parse(array[2]);
				return new Vector3(num, num2, num3);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.wlu() + a + a.fsu() + ex.Message);
		}
		return Vector3.zero;
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x0017EAB4 File Offset: 0x0017CCB4
	public void fah(bool a)
	{
		this.settingData.isMiniScreenAnchor = a;
		MainController.kfg.resolutionChange.fcb(a);
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x0017EAD2 File Offset: 0x0017CCD2
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickX()
	{
		Application.OpenURL(a.wlv());
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x0017EADE File Offset: 0x0017CCDE
	public int fau()
	{
		return PlayerPrefs.GetInt(a.wjy(), 0);
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x0017EAEB File Offset: 0x0017CCEB
	public float frm()
	{
		return PlayerPrefs.GetFloat(a.wlw(), 9518f);
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x0017EAFC File Offset: 0x0017CCFC
	public void dft()
	{
		if (!this.toggleAltarHint.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wlx(), null), a.wly(), this.toggleAltarHint.transform.position + new Vector3(9852f, -6703f, -3227f));
		}
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x0017EB6F File Offset: 0x0017CD6F
	public void lqb(bool value)
	{
		Debug.Log(a.wlz() + value.ToString());
		this.settingData.isTopmost = value;
		if (UniWindowController.oim != null)
		{
			UniWindowController.oim.oiq = value;
		}
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x0017EBAC File Offset: 0x0017CDAC
	public void iac()
	{
		if (this.settingData == null)
		{
			this.settingData = new SettingData();
		}
		this.toggleMusic.isOn = this.settingData.isMuteMusic;
		this.toggleSFX.isOn = this.settingData.isMuteSFX;
		this.toggleMuteBackground.isOn = this.settingData.isMuteBackground;
		this.sliderMusic.value = this.settingData.musicVolume;
		this.sliderSFX.value = this.settingData.sfxVolume;
		this.toggleAltarHint.isOn = this.settingData.altarHint;
		this.toggleTopmost.isOn = this.settingData.isTopmost;
		this.toggleMiniScreen.isOn = this.settingData.isMiniScreen;
		this.toggleMiniScreenAnchor.isOn = this.settingData.isMiniScreenAnchor;
		this.toggleDamageWords.isOn = this.settingData.damageWords;
		this.toggleFreePatrol.isOn = this.settingData.isFreePatrol;
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.dropdownWindow.value = this.fau();
		AudioManager.nou.vf(this.settingData.musicVolume);
		AudioManager.nou.vg(this.settingData.sfxVolume);
		AudioManager.nou.ve(this.settingData.isMuteMusic);
		AudioManager.nou.vi(this.settingData.isMuteSFX);
		this.dropdownWindow.onValueChanged.AddListener(new UnityAction<int>(this.fad));
		this.toggleMiniScreen.onValueChanged.AddListener(new UnityAction<bool>(this.fag));
		this.toggleMiniScreenAnchor.onValueChanged.AddListener(new UnityAction<bool>(this.fah));
		this.toggleHideIcon.onValueChanged.AddListener(new UnityAction<bool>(this.fai));
		this.toggleAllPortrait.onValueChanged.AddListener(new UnityAction<bool>(this.faj));
		this.toggleMoonMsg.onValueChanged.AddListener(new UnityAction<bool>(this.fak));
		this.toggleDevSupportAltarSkin.onValueChanged.AddListener(new UnityAction<bool>(this.fac));
		this.toggleDevSupportAltarSkin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezy;
		this.toggleDevSupportAltarSkin.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezz;
		this.toggleAltarHint.GetComponent<InfoMouseEvent>().OnEnterChanged += this.faa;
		this.toggleAltarHint.GetComponent<InfoMouseEvent>().OnExitChanged += this.fab;
		this.toggleFreePatrol.onValueChanged.AddListener(new UnityAction<bool>(this.ezt));
		this.toggleFreePatrol.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezr;
		this.toggleFreePatrol.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezs;
		this.toggleAutoBless.onValueChanged.AddListener(new UnityAction<bool>(this.ezu));
		this.toggleAutoBless.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezw;
		this.toggleAutoBless.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezx;
		this.toggleSkyBackground.onValueChanged.AddListener(new UnityAction<bool>(this.ezv));
		this.PnSaveData.GetComponent<PnSaveData>().ezk();
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			this.QQGroupBtn.SetActive(true);
		}
		else
		{
			this.QQGroupBtn.SetActive(false);
		}
		this.ezq();
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x0017D253 File Offset: 0x0017B453
	public void rp()
	{
		this.PnSaveData.SetActive(!this.PnSaveData.activeSelf);
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x0017EF85 File Offset: 0x0017D185
	public void nms()
	{
		Application.OpenURL(a.wma());
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x0017EF94 File Offset: 0x0017D194
	private void lwa()
	{
		if (QuickHideHotkeyManager.kgv == null)
		{
			QuickHideHotkeyManager quickHideHotkeyManager = new GameObject(a.wmb()).AddComponent<QuickHideHotkeyManager>();
			quickHideHotkeyManager.toggleQuickHide = this.toggleQuickHide;
			quickHideHotkeyManager.btnQuickHideCustomHotkeyEdit = this.btnQuickHideCustomHotkeyEdit;
			quickHideHotkeyManager.txtQuickHideCustomHotkey = this.txtQuickHideCustomHotkey;
			Debug.Log(a.wmc());
			return;
		}
		Debug.LogWarning(a.wmd());
	}

	// Token: 0x060030DB RID: 12507 RVA: 0x0017D06A File Offset: 0x0017B26A
	public void fao()
	{
		this.ThanksInfoPanel.SetActive(true);
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x0017EFF5 File Offset: 0x0017D1F5
	public void fke(float a)
	{
		PlayerPrefs.SetFloat(a.wme(), a);
		PlayerPrefs.Save();
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x0017D662 File Offset: 0x0017B862
	public void hok()
	{
		MainController.kfg.saveManager.dkv(0);
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x0017F008 File Offset: 0x0017D208
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void FixRawImagePosition(int value)
	{
		if (value > 0 && this.FixRawImageValue >= 50)
		{
			return;
		}
		if (value < 0 && this.FixRawImageValue <= -50)
		{
			return;
		}
		this.FixRawImageValue += value;
		Vector3 vector = this.OriginalRawImagePosition + new Vector3(0f, (float)this.FixRawImageValue, 0f);
		this.fax(vector);
		this.fam();
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x0017D662 File Offset: 0x0017B862
	public void mpr()
	{
		MainController.kfg.saveManager.dkv(0);
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x0017F070 File Offset: 0x0017D270
	private string fba(Vector3 a)
	{
		return string.Format(a.wmf(), a.x, a.y, a.z);
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x0017F09D File Offset: 0x0017D29D
	public void kqj()
	{
		Application.OpenURL(a.wmg());
	}

	// Token: 0x060030E2 RID: 12514 RVA: 0x0017F0AC File Offset: 0x0017D2AC
	public void bwy()
	{
		if (this.settingData == null)
		{
			this.settingData = new SettingData();
		}
		this.toggleMusic.isOn = this.settingData.isMuteMusic;
		this.toggleSFX.isOn = this.settingData.isMuteSFX;
		this.toggleMuteBackground.isOn = this.settingData.isMuteBackground;
		this.sliderMusic.value = this.settingData.musicVolume;
		this.sliderSFX.value = this.settingData.sfxVolume;
		this.toggleAltarHint.isOn = this.settingData.altarHint;
		this.toggleTopmost.isOn = this.settingData.isTopmost;
		this.toggleMiniScreen.isOn = this.settingData.isMiniScreen;
		this.toggleMiniScreenAnchor.isOn = this.settingData.isMiniScreenAnchor;
		this.toggleDamageWords.isOn = this.settingData.damageWords;
		this.toggleFreePatrol.isOn = this.settingData.isFreePatrol;
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.dropdownWindow.value = this.fau();
		AudioManager.nou.vf(this.settingData.musicVolume);
		AudioManager.nou.vg(this.settingData.sfxVolume);
		AudioManager.nou.ve(this.settingData.isMuteMusic);
		AudioManager.nou.vi(this.settingData.isMuteSFX);
		this.dropdownWindow.onValueChanged.AddListener(new UnityAction<int>(this.fad));
		this.toggleMiniScreen.onValueChanged.AddListener(new UnityAction<bool>(this.fag));
		this.toggleMiniScreenAnchor.onValueChanged.AddListener(new UnityAction<bool>(this.fah));
		this.toggleHideIcon.onValueChanged.AddListener(new UnityAction<bool>(this.fai));
		this.toggleAllPortrait.onValueChanged.AddListener(new UnityAction<bool>(this.faj));
		this.toggleMoonMsg.onValueChanged.AddListener(new UnityAction<bool>(this.fak));
		this.toggleDevSupportAltarSkin.onValueChanged.AddListener(new UnityAction<bool>(this.fac));
		this.toggleDevSupportAltarSkin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezy;
		this.toggleDevSupportAltarSkin.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezz;
		this.toggleAltarHint.GetComponent<InfoMouseEvent>().OnEnterChanged += this.faa;
		this.toggleAltarHint.GetComponent<InfoMouseEvent>().OnExitChanged += this.fab;
		this.toggleFreePatrol.onValueChanged.AddListener(new UnityAction<bool>(this.ezt));
		this.toggleFreePatrol.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezr;
		this.toggleFreePatrol.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezs;
		this.toggleAutoBless.onValueChanged.AddListener(new UnityAction<bool>(this.ezu));
		this.toggleAutoBless.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezw;
		this.toggleAutoBless.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezx;
		this.toggleSkyBackground.onValueChanged.AddListener(new UnityAction<bool>(this.ezv));
		this.PnSaveData.GetComponent<PnSaveData>().ezk();
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			this.QQGroupBtn.SetActive(true);
		}
		else
		{
			this.QQGroupBtn.SetActive(false);
		}
		this.ezq();
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x0017F488 File Offset: 0x0017D688
	public void dsp(bool a)
	{
		this.settingData.isAllPortrait = a;
		if (a)
		{
			for (int i = 0; i < TownMng.kli.buildings.Count; i++)
			{
				TownMng.kli.buildings[i].GetComponent<BuildingController>().isPortraitAlways = true;
				UIController.oac.fda(TownMng.kli.buildings[i].GetComponent<BuildingController>(), -4058f);
			}
			return;
		}
		for (int j = 0; j < TownMng.kli.buildings.Count; j++)
		{
			TownMng.kli.buildings[j].GetComponent<BuildingController>().isPortraitAlways = false;
			UIController.oac.fda(TownMng.kli.buildings[j].GetComponent<BuildingController>(), 4918f);
		}
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x0017F557 File Offset: 0x0017D757
	public void kgg()
	{
		Application.OpenURL(a.wmh());
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x0017F564 File Offset: 0x0017D764
	public void hau(int a)
	{
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(true);
			return;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().QQGroupBtn.SetActive(false);
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x0017EAB4 File Offset: 0x0017CCB4
	public void bej(bool a)
	{
		this.settingData.isMiniScreenAnchor = a;
		MainController.kfg.resolutionChange.fcb(a);
	}

	// Token: 0x060030E7 RID: 12519 RVA: 0x0017F5CC File Offset: 0x0017D7CC
	public void nrb()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wmi(), null), a.wmj(), this.toggleFreePatrol.transform.position + new Vector3(6353f, -9065f, 9384f));
	}

	// Token: 0x060030E8 RID: 12520 RVA: 0x00117E98 File Offset: 0x00116098
	public void djl()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060030E9 RID: 12521 RVA: 0x0017D2D6 File Offset: 0x0017B4D6
	public void dmt()
	{
		this.RawImage.GetComponent<RectTransform>().anchoredPosition = this.faw();
	}

	// Token: 0x060030EA RID: 12522 RVA: 0x0017F632 File Offset: 0x0017D832
	public void fat(float a)
	{
		PlayerPrefs.SetFloat(a.wkc(), a);
		PlayerPrefs.Save();
	}

	// Token: 0x060030EB RID: 12523 RVA: 0x0017F644 File Offset: 0x0017D844
	public void dcy(int value)
	{
		if (value > 0 && this.FixRawImageValue >= -38)
		{
			return;
		}
		if (value < 0 && this.FixRawImageValue <= 65)
		{
			return;
		}
		this.FixRawImageValue += value;
		Vector3 vector = this.OriginalRawImagePosition + new Vector3(4977f, (float)this.FixRawImageValue, -3610f);
		this.fax(vector);
		this.fam();
	}

	// Token: 0x060030EC RID: 12524 RVA: 0x0017F6AC File Offset: 0x0017D8AC
	private void man()
	{
		this.versionText.GetComponent<TextMeshProUGUI>().text = a.wmk() + Application.version;
		if (SteamManager.nxc)
		{
			string text = SteamApps.GetAppBuildId().ToString();
			if (!string.IsNullOrEmpty(text))
			{
				TextMeshProUGUI component = this.versionText.GetComponent<TextMeshProUGUI>();
				component.text = component.text + a.wml() + text;
				Debug.Log(a.wmm() + text);
			}
		}
		else
		{
			Debug.Log(a.wmn());
		}
		this.fal();
		this.OriginalRawImagePosition = this.RawImage.GetComponent<RectTransform>().anchoredPosition;
		this.ThanksBtn.GetComponent<InfoMouseEvent>().OnEnterChanged += this.fao;
		this.ThanksBtn.GetComponent<InfoMouseEvent>().OnExitChanged += this.fap;
	}

	// Token: 0x060030ED RID: 12525 RVA: 0x0017F78B File Offset: 0x0017D98B
	public void eqp()
	{
		Application.OpenURL(a.wmo());
	}

	// Token: 0x060030EE RID: 12526 RVA: 0x0017F798 File Offset: 0x0017D998
	public void faq()
	{
		int num = Display.displays.Length;
		int num2 = this.fau();
		if (num < num2)
		{
			this.fav(0);
			num2 = 0;
		}
		if (num2 != this.dropdownWindow.value)
		{
			this.dropdownWindow.value = num2;
		}
		MainController.kfg.resolutionChange.fbx(this.fas());
		this.fam();
		MainController.kfg.i18N_Controller.dhd((fk)this.settingData.language);
		AudioManager.nou.vf(this.settingData.musicVolume);
		this.sliderMusic.value = this.settingData.musicVolume;
		AudioManager.nou.vg(this.settingData.sfxVolume);
		this.sliderSFX.value = this.settingData.sfxVolume;
		AudioManager.nou.ve(this.settingData.isMuteMusic);
		this.toggleMusic.isOn = this.settingData.isMuteMusic;
		AudioManager.nou.vi(this.settingData.isMuteSFX);
		this.toggleSFX.isOn = this.settingData.isMuteSFX;
		this.toggleMuteBackground.isOn = this.settingData.isMuteBackground;
		this.toggleAltarHint.isOn = this.settingData.altarHint;
		this.toggleTopmost.isOn = this.settingData.isTopmost;
		this.OnToggleTopmostValueChanged(this.settingData.isTopmost);
		this.toggleHideIcon.isOn = this.settingData.isHideIcon;
		this.fai(this.settingData.isHideIcon);
		this.toggleMiniScreen.isOn = this.settingData.isMiniScreen;
		this.fag(this.settingData.isMiniScreen);
		this.toggleMiniScreenAnchor.isOn = this.settingData.isMiniScreenAnchor;
		this.fah(this.settingData.isMiniScreenAnchor);
		this.toggleAllPortrait.isOn = this.settingData.isAllPortrait;
		this.faj(this.settingData.isAllPortrait);
		this.toggleMoonMsg.isOn = this.settingData.isMoonMsg;
		this.toggleDamageWords.isOn = this.settingData.damageWords;
		this.toggleFreePatrol.isOn = this.settingData.isFreePatrol;
		this.toggleAutoBless.isOn = this.settingData.isAutoBless;
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.ezv(this.settingData.isSkyBackgroundOpen);
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.toggleDevSupportAltarSkin.onValueChanged.RemoveListener(new UnityAction<bool>(this.fac));
		this.toggleDevSupportAltarSkin.isOn = this.settingData.devSupportAltarSkin;
		this.toggleDevSupportAltarSkin.onValueChanged.AddListener(new UnityAction<bool>(this.fac));
		this.languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = this.settingData.language;
		this.languageDropdown.GetComponent<DropDown_I18N>().uu(this.settingData.language);
	}

	// Token: 0x060030EF RID: 12527 RVA: 0x0017FAC8 File Offset: 0x0017DCC8
	public void fal()
	{
		this.resolutionText.GetComponent<TextMeshProUGUI>().text = Mathf.RoundToInt(MainController.kfg.resolutionChange.fix_user_resolution.x).ToString() + a.cvr() + Mathf.RoundToInt(MainController.kfg.resolutionChange.fix_user_resolution.y).ToString();
	}

	// Token: 0x060030F0 RID: 12528 RVA: 0x0017FB31 File Offset: 0x0017DD31
	public float krg()
	{
		return PlayerPrefs.GetFloat(a.wmp(), 9294f);
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x0017FB44 File Offset: 0x0017DD44
	public void jak()
	{
		int num = Display.displays.Length;
		int num2 = this.fau();
		if (num < num2)
		{
			this.fav(0);
			num2 = 0;
		}
		if (num2 != this.dropdownWindow.value)
		{
			this.dropdownWindow.value = num2;
		}
		MainController.kfg.resolutionChange.fbx(this.fas());
		this.fam();
		MainController.kfg.i18N_Controller.dhd((fk)this.settingData.language);
		AudioManager.nou.vf(this.settingData.musicVolume);
		this.sliderMusic.value = this.settingData.musicVolume;
		AudioManager.nou.vg(this.settingData.sfxVolume);
		this.sliderSFX.value = this.settingData.sfxVolume;
		AudioManager.nou.ve(this.settingData.isMuteMusic);
		this.toggleMusic.isOn = this.settingData.isMuteMusic;
		AudioManager.nou.vi(this.settingData.isMuteSFX);
		this.toggleSFX.isOn = this.settingData.isMuteSFX;
		this.toggleMuteBackground.isOn = this.settingData.isMuteBackground;
		this.toggleAltarHint.isOn = this.settingData.altarHint;
		this.toggleTopmost.isOn = this.settingData.isTopmost;
		this.OnToggleTopmostValueChanged(this.settingData.isTopmost);
		this.toggleHideIcon.isOn = this.settingData.isHideIcon;
		this.fai(this.settingData.isHideIcon);
		this.toggleMiniScreen.isOn = this.settingData.isMiniScreen;
		this.fag(this.settingData.isMiniScreen);
		this.toggleMiniScreenAnchor.isOn = this.settingData.isMiniScreenAnchor;
		this.fah(this.settingData.isMiniScreenAnchor);
		this.toggleAllPortrait.isOn = this.settingData.isAllPortrait;
		this.faj(this.settingData.isAllPortrait);
		this.toggleMoonMsg.isOn = this.settingData.isMoonMsg;
		this.toggleDamageWords.isOn = this.settingData.damageWords;
		this.toggleFreePatrol.isOn = this.settingData.isFreePatrol;
		this.toggleAutoBless.isOn = this.settingData.isAutoBless;
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.ezv(this.settingData.isSkyBackgroundOpen);
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.toggleDevSupportAltarSkin.onValueChanged.RemoveListener(new UnityAction<bool>(this.fac));
		this.toggleDevSupportAltarSkin.isOn = this.settingData.devSupportAltarSkin;
		this.toggleDevSupportAltarSkin.onValueChanged.AddListener(new UnityAction<bool>(this.fac));
		this.languageDropdown.GetComponent<DropDown_I18N>().dropdown.value = this.settingData.language;
		this.languageDropdown.GetComponent<DropDown_I18N>().uu(this.settingData.language);
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x0017FE73 File Offset: 0x0017E073
	public float leo()
	{
		return PlayerPrefs.GetFloat(a.wmq(), -4109f);
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x0017EA19 File Offset: 0x0017CC19
	public void ibe(bool a)
	{
		this.settingData.isHideIcon = a;
		if (a)
		{
			hf.HideIcon();
			return;
		}
		hf.ShowIcon();
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x0017DE3B File Offset: 0x0017C03B
	private IEnumerator fae()
	{
		yield return null;
		Debug.Log(a.wix());
		this.faq();
		yield break;
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x0017FE84 File Offset: 0x0017E084
	public void jrc(float a)
	{
		PlayerPrefs.SetFloat(a.wmr(), a);
		PlayerPrefs.Save();
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x0017FE96 File Offset: 0x0017E096
	public void jfy(float a)
	{
		PlayerPrefs.SetFloat(a.wms(), a);
		PlayerPrefs.Save();
	}

	// Token: 0x060030F7 RID: 12535 RVA: 0x0017FEA8 File Offset: 0x0017E0A8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		if (this.settingData == null)
		{
			this.settingData = new SettingData();
		}
		this.toggleMusic.isOn = this.settingData.isMuteMusic;
		this.toggleSFX.isOn = this.settingData.isMuteSFX;
		this.toggleMuteBackground.isOn = this.settingData.isMuteBackground;
		this.sliderMusic.value = this.settingData.musicVolume;
		this.sliderSFX.value = this.settingData.sfxVolume;
		this.toggleAltarHint.isOn = this.settingData.altarHint;
		this.toggleTopmost.isOn = this.settingData.isTopmost;
		this.toggleMiniScreen.isOn = this.settingData.isMiniScreen;
		this.toggleMiniScreenAnchor.isOn = this.settingData.isMiniScreenAnchor;
		this.toggleDamageWords.isOn = this.settingData.damageWords;
		this.toggleFreePatrol.isOn = this.settingData.isFreePatrol;
		this.toggleSkyBackground.isOn = this.settingData.isSkyBackgroundOpen;
		this.dropdownWindow.value = this.fau();
		AudioManager.nou.vf(this.settingData.musicVolume);
		AudioManager.nou.vg(this.settingData.sfxVolume);
		AudioManager.nou.ve(this.settingData.isMuteMusic);
		AudioManager.nou.vi(this.settingData.isMuteSFX);
		this.dropdownWindow.onValueChanged.AddListener(new UnityAction<int>(this.fad));
		this.toggleMiniScreen.onValueChanged.AddListener(new UnityAction<bool>(this.fag));
		this.toggleMiniScreenAnchor.onValueChanged.AddListener(new UnityAction<bool>(this.fah));
		this.toggleHideIcon.onValueChanged.AddListener(new UnityAction<bool>(this.fai));
		this.toggleAllPortrait.onValueChanged.AddListener(new UnityAction<bool>(this.faj));
		this.toggleMoonMsg.onValueChanged.AddListener(new UnityAction<bool>(this.fak));
		this.toggleDevSupportAltarSkin.onValueChanged.AddListener(new UnityAction<bool>(this.fac));
		this.toggleDevSupportAltarSkin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezy;
		this.toggleDevSupportAltarSkin.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezz;
		this.toggleAltarHint.GetComponent<InfoMouseEvent>().OnEnterChanged += this.faa;
		this.toggleAltarHint.GetComponent<InfoMouseEvent>().OnExitChanged += this.fab;
		this.toggleFreePatrol.onValueChanged.AddListener(new UnityAction<bool>(this.ezt));
		this.toggleFreePatrol.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezr;
		this.toggleFreePatrol.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezs;
		this.toggleAutoBless.onValueChanged.AddListener(new UnityAction<bool>(this.ezu));
		this.toggleAutoBless.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezw;
		this.toggleAutoBless.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezx;
		this.toggleSkyBackground.onValueChanged.AddListener(new UnityAction<bool>(this.ezv));
		this.PnSaveData.GetComponent<PnSaveData>().ezk();
		if (MainController.kfg.i18N_Controller.language == fk.Chinese_simplified || MainController.kfg.i18N_Controller.language == fk.Chinese_traditional)
		{
			this.QQGroupBtn.SetActive(true);
		}
		else
		{
			this.QQGroupBtn.SetActive(false);
		}
		this.ezq();
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x00117E98 File Offset: 0x00116098
	public void eti()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x00180281 File Offset: 0x0017E481
	public int kod()
	{
		return PlayerPrefs.GetInt(a.wmt(), 0);
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x0018028E File Offset: 0x0017E48E
	private string jzf(Vector3 a)
	{
		return string.Format(a.wmu(), a.x, a.y, a.z);
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x001802BC File Offset: 0x0017E4BC
	public void bbn()
	{
		this.resolutionText.GetComponent<TextMeshProUGUI>().text = Mathf.RoundToInt(MainController.kfg.resolutionChange.fix_user_resolution.x).ToString() + a.wmv() + Mathf.RoundToInt(MainController.kfg.resolutionChange.fix_user_resolution.y).ToString();
	}

	// Token: 0x060030FC RID: 12540 RVA: 0x00180325 File Offset: 0x0017E525
	public void fad(int a)
	{
		this.fav(a);
		Debug.Log(a.wmw());
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.fae());
			return;
		}
		Debug.Log(a.wmx());
		this.faq();
	}

	// Token: 0x060030FD RID: 12541 RVA: 0x00180363 File Offset: 0x0017E563
	public void mhh(Vector3 a)
	{
		PlayerPrefs.SetString(a.wmy(), this.fba(a));
		PlayerPrefs.Save();
	}

	// Token: 0x060030FE RID: 12542 RVA: 0x0018037B File Offset: 0x0017E57B
	public void czm()
	{
		Application.OpenURL(a.wmz());
	}

	// Token: 0x060030FF RID: 12543 RVA: 0x0017D3C1 File Offset: 0x0017B5C1
	public void faf(bool a)
	{
		this.settingData.isMuteBackground = a;
	}

	// Token: 0x06003100 RID: 12544 RVA: 0x00180388 File Offset: 0x0017E588
	private Vector3 kvg(string a)
	{
		try
		{
			string[] array = a.Split('!', StringSplitOptions.None);
			if (array.Length == 3)
			{
				float num = float.Parse(array[0]);
				float num2 = float.Parse(array[1]);
				float num3 = float.Parse(array[2]);
				return new Vector3(num, num2, num3);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.wna() + a + a.wnb() + ex.Message);
		}
		return Vector3.zero;
	}

	// Token: 0x04000DDD RID: 3549
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SettingData settingData;

	// Token: 0x04000DDE RID: 3550
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject versionText;

	// Token: 0x04000DDF RID: 3551
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject QQGroupBtn;

	// Token: 0x04000DE0 RID: 3552
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject MailBtn;

	// Token: 0x04000DE1 RID: 3553
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject SurveyBtn;

	// Token: 0x04000DE2 RID: 3554
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject resolutionText;

	// Token: 0x04000DE3 RID: 3555
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject RawImage;

	// Token: 0x04000DE4 RID: 3556
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject languageDropdown;

	// Token: 0x04000DE5 RID: 3557
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleTopmost;

	// Token: 0x04000DE6 RID: 3558
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int FixRawImageValue;

	// Token: 0x04000DE7 RID: 3559
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 OriginalRawImagePosition;

	// Token: 0x04000DE8 RID: 3560
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TMP_Dropdown dropdownWindow;

	// Token: 0x04000DE9 RID: 3561
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleMusic;

	// Token: 0x04000DEA RID: 3562
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleSFX;

	// Token: 0x04000DEB RID: 3563
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleMuteBackground;

	// Token: 0x04000DEC RID: 3564
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Slider sliderMusic;

	// Token: 0x04000DED RID: 3565
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Slider sliderSFX;

	// Token: 0x04000DEE RID: 3566
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleQuickHide;

	// Token: 0x04000DEF RID: 3567
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btnQuickHideCustomHotkeyEdit;

	// Token: 0x04000DF0 RID: 3568
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI txtQuickHideCustomHotkey;

	// Token: 0x04000DF1 RID: 3569
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleDevSupportAltarSkin;

	// Token: 0x04000DF2 RID: 3570
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleAltarHint;

	// Token: 0x04000DF3 RID: 3571
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleDamageWords;

	// Token: 0x04000DF4 RID: 3572
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleMiniScreen;

	// Token: 0x04000DF5 RID: 3573
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleMiniScreenAnchor;

	// Token: 0x04000DF6 RID: 3574
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleHideIcon;

	// Token: 0x04000DF7 RID: 3575
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleAllPortrait;

	// Token: 0x04000DF8 RID: 3576
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleMoonMsg;

	// Token: 0x04000DF9 RID: 3577
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleFreePatrol;

	// Token: 0x04000DFA RID: 3578
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleAutoBless;

	// Token: 0x04000DFB RID: 3579
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggleSkyBackground;

	// Token: 0x04000DFC RID: 3580
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject MiniScreenWidth;

	// Token: 0x04000DFD RID: 3581
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ThanksBtn;

	// Token: 0x04000DFE RID: 3582
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ThanksInfoPanel;

	// Token: 0x04000DFF RID: 3583
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject PnSaveData;

	// Token: 0x04000E00 RID: 3584
	private const string ljr = "ResolutionIndex";

	// Token: 0x04000E01 RID: 3585
	private const string ljs = "MonitorIndex";

	// Token: 0x04000E02 RID: 3586
	private const string ljt = "RawImagePosition";

	// Token: 0x04000E03 RID: 3587
	private const string lju = "MiniScreenPosition";

	// Token: 0x04000E04 RID: 3588
	private Vector3 ljv = Vector3.zero;

	// Token: 0x04000E05 RID: 3589
	private bool ljw;
}
