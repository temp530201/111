using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200010E RID: 270
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MainController : MonoBehaviour
{
	// Token: 0x06001435 RID: 5173 RVA: 0x000B39B0 File Offset: 0x000B1BB0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void PlayQuitPopupConfirm()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(this.i18N_Controller.dhi(a.jcy(), null), a.jcz(), new Action(MainController.<>c.<>9.cja), null, 510f);
	}

	// Token: 0x06001436 RID: 5174 RVA: 0x000B3A0C File Offset: 0x000B1C0C
	private IEnumerator iab()
	{
		if (this.DebugConsole != null && !this.DebugConsole.activeSelf)
		{
			this.DebugConsole.SetActive(true);
			yield return null;
			yield return null;
			if (!string.IsNullOrEmpty(this.kfk))
			{
				this.kfn = true;
				this.kfn = false;
				this.kfk = null;
				this.kfl = null;
			}
			this.kfn = true;
			string text = MainController.kfg.i18N_Controller.dhe(a.jcv(), null);
			Debug.Log(text);
			Debug.LogError(text);
			this.kfn = false;
		}
		yield break;
	}

	// Token: 0x06001437 RID: 5175 RVA: 0x000B3A1B File Offset: 0x000B1C1B
	[CompilerGenerated]
	public static MainController inh()
	{
		return MainController.<kfg>k__BackingField;
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x000B3A24 File Offset: 0x000B1C24
	public void iho(Vector3 a)
	{
		this.ObjectsCamera.transform.position = new Vector3(a.x, this.ObjectsCamera.transform.position.y, this.ObjectsCamera.transform.position.z);
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x000B3A78 File Offset: 0x000B1C78
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.cjh();
		this.saveManager = base.gameObject.GetComponent<SaveManager>() ?? base.gameObject.AddComponent<SaveManager>();
		this.kfh = base.gameObject.GetComponent<TownMng>() ?? base.gameObject.AddComponent<TownMng>();
		this.kfh.cyf();
		this.sceneCamera = this.sceneCameraGobj.GetComponent<SceneCamera>() ?? this.sceneCameraGobj.AddComponent<SceneCamera>();
		this.menuDataManager = base.gameObject.GetComponent<MenuDataManager>() ?? base.gameObject.AddComponent<MenuDataManager>();
		this.menuDataManager.cjv();
		this.uIController = base.gameObject.GetComponent<UIController>();
		this.uIController.fdf();
		this.hintController = base.gameObject.GetComponent<HintController>() ?? base.gameObject.AddComponent<HintController>();
		this.fxController = base.gameObject.GetComponent<FXController>() ?? base.gameObject.AddComponent<FXController>();
		this.fxController.cgz();
		if (this.weaponPoolGobj.GetComponent<WeaponPool>() == null)
		{
			this.weaponPoolGobj.AddComponent<WeaponPool>();
		}
		if (base.gameObject.GetComponent<SteamAch>() == null)
		{
			base.gameObject.AddComponent<SteamAch>();
		}
		this.playerInputHandler = base.gameObject.GetComponent<PlayerInputHandler>() ?? base.gameObject.AddComponent<PlayerInputHandler>();
		this.playerController = base.gameObject.GetComponent<PlayerController>() ?? base.gameObject.AddComponent<PlayerController>();
		this.buildMoveScene = base.gameObject.GetComponent<BuildMoveScene>() ?? base.gameObject.AddComponent<BuildMoveScene>();
		this.buildMoveScene.cev();
		this.buildController = base.gameObject.GetComponent<BuildController>() ?? base.gameObject.AddComponent<BuildController>();
		this.activityEventManager = this.activityEventGobj.GetComponent<ActivityEventManager>() ?? base.gameObject.AddComponent<ActivityEventManager>();
		this.activityEventManager.bzj();
		this.GameScene.SetActive(true);
		this.uIController.fdk();
		this.teamManager = base.gameObject.GetComponent<TeamManager>() ?? base.gameObject.AddComponent<TeamManager>();
		this.friendshipMng = base.gameObject.GetComponent<FriendshipMng>() ?? base.gameObject.AddComponent<FriendshipMng>();
		float num = this.uIController.pnSetting.GetComponent<PnSetting>().fas();
		this.resolutionChange.fbx(num);
		if (this.uIController.pnSetting.GetComponent<PnSetting>().faw() != Vector3.zero)
		{
			this.uIController.pnSetting.GetComponent<PnSetting>().fam();
		}
		else
		{
			this.resolutionChange.fcd();
		}
		this.i18N_Controller.dha();
		this.goldTracker = base.gameObject.GetComponent<GoldTracker>() ?? base.gameObject.AddComponent<GoldTracker>();
		this.heroPseudoRandomManager = base.gameObject.GetComponent<HeroPseudoRandomManager>() ?? base.gameObject.AddComponent<HeroPseudoRandomManager>();
		AudioManager.nou.vd(a.jda(), true);
		this.gameDataMng = base.gameObject.GetComponent<GameDataMng>() ?? base.gameObject.AddComponent<GameDataMng>();
		this.uIController.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
		this.wallAutoAdapter.dcv();
		this.btnSun.ehq();
		this.uIController.SceneUI.SetActive(true);
		this.uIController.SceneHandle.SetActive(true);
		this.tutorialGobj.SetActive(true);
		this.titleGobj.SetActive(true);
		this.uIController.uISceneTop.SetActive(true);
		this.saveManager.dld();
		base.StartCoroutine(this.uIController.uISceneTop.GetComponent<UISceneTop>().ffq());
		if (TutorialManager.kvu.isTutorialActive)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		}
	}

	// Token: 0x0600143A RID: 5178 RVA: 0x000B3E9C File Offset: 0x000B209C
	public void lwa()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(this.i18N_Controller.dhi(a.jdb(), null), a.jdc(), new Action(MainController.<>c.<>9.cja), null, -7428f);
	}

	// Token: 0x0600143B RID: 5179 RVA: 0x000B3EF8 File Offset: 0x000B20F8
	private void hjm()
	{
		if (MainController.kfg == null)
		{
			MainController.kfg = this;
		}
		else
		{
			Debug.Log(a.jdd());
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		Application.targetFrameRate = 57;
		QualitySettings.vSyncCount = 0;
		this.cfgManager = cs.nrp;
		this.cfgManager.buq();
		this.i18N_Controller = base.gameObject.GetComponent<I18N_Controller>() ?? base.gameObject.AddComponent<I18N_Controller>();
		if (base.gameObject.GetComponent<GlobalHotkey>() == null)
		{
			base.gameObject.AddComponent<GlobalHotkey>();
		}
		Application.logMessageReceived += this.cjk;
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x000B3FA2 File Offset: 0x000B21A2
	private void iti()
	{
		CultureInfo.CurrentCulture = new CultureInfo(a.jde());
		CultureInfo.CurrentCulture = new CultureInfo(a.jdf());
		CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator = a.jdg();
	}

	// Token: 0x0600143D RID: 5181 RVA: 0x000B3FD6 File Offset: 0x000B21D6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnApplicationFocus(bool hasFocus)
	{
		if (!hasFocus)
		{
			this.uIController.fdi();
			if (this.playerController != null)
			{
				this.playerController.cmv();
			}
		}
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x000B3FFF File Offset: 0x000B21FF
	private void jaj()
	{
		Application.logMessageReceived -= this.cjk;
	}

	// Token: 0x0600143F RID: 5183 RVA: 0x000B4012 File Offset: 0x000B2212
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.cji();
	}

	// Token: 0x06001440 RID: 5184 RVA: 0x000B401C File Offset: 0x000B221C
	private void npf()
	{
		if (MainController.kfg == null)
		{
			MainController.kfg = this;
		}
		else
		{
			Debug.Log(a.jdh());
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		Application.targetFrameRate = -57;
		QualitySettings.vSyncCount = 0;
		this.cfgManager = cs.nrp;
		this.cfgManager.buq();
		this.i18N_Controller = base.gameObject.GetComponent<I18N_Controller>() ?? base.gameObject.AddComponent<I18N_Controller>();
		if (base.gameObject.GetComponent<GlobalHotkey>() == null)
		{
			base.gameObject.AddComponent<GlobalHotkey>();
		}
		Application.logMessageReceived += this.cjk;
	}

	// Token: 0x06001441 RID: 5185 RVA: 0x000B40C6 File Offset: 0x000B22C6
	private void blo()
	{
		this.saveManager.dkq();
		this.saveManager.dlu();
		Debug.Log(a.jdi());
	}

	// Token: 0x06001442 RID: 5186 RVA: 0x000B40E8 File Offset: 0x000B22E8
	private void fqr()
	{
		this.cjh();
		this.saveManager = base.gameObject.GetComponent<SaveManager>() ?? base.gameObject.AddComponent<SaveManager>();
		this.kfh = base.gameObject.GetComponent<TownMng>() ?? base.gameObject.AddComponent<TownMng>();
		this.kfh.cyf();
		this.sceneCamera = this.sceneCameraGobj.GetComponent<SceneCamera>() ?? this.sceneCameraGobj.AddComponent<SceneCamera>();
		this.menuDataManager = base.gameObject.GetComponent<MenuDataManager>() ?? base.gameObject.AddComponent<MenuDataManager>();
		this.menuDataManager.cjv();
		this.uIController = base.gameObject.GetComponent<UIController>();
		this.uIController.fdf();
		this.hintController = base.gameObject.GetComponent<HintController>() ?? base.gameObject.AddComponent<HintController>();
		this.fxController = base.gameObject.GetComponent<FXController>() ?? base.gameObject.AddComponent<FXController>();
		this.fxController.cgz();
		if (this.weaponPoolGobj.GetComponent<WeaponPool>() == null)
		{
			this.weaponPoolGobj.AddComponent<WeaponPool>();
		}
		if (base.gameObject.GetComponent<SteamAch>() == null)
		{
			base.gameObject.AddComponent<SteamAch>();
		}
		this.playerInputHandler = base.gameObject.GetComponent<PlayerInputHandler>() ?? base.gameObject.AddComponent<PlayerInputHandler>();
		this.playerController = base.gameObject.GetComponent<PlayerController>() ?? base.gameObject.AddComponent<PlayerController>();
		this.buildMoveScene = base.gameObject.GetComponent<BuildMoveScene>() ?? base.gameObject.AddComponent<BuildMoveScene>();
		this.buildMoveScene.cev();
		this.buildController = base.gameObject.GetComponent<BuildController>() ?? base.gameObject.AddComponent<BuildController>();
		this.activityEventManager = this.activityEventGobj.GetComponent<ActivityEventManager>() ?? base.gameObject.AddComponent<ActivityEventManager>();
		this.activityEventManager.bzj();
		this.GameScene.SetActive(true);
		this.uIController.fdk();
		this.teamManager = base.gameObject.GetComponent<TeamManager>() ?? base.gameObject.AddComponent<TeamManager>();
		this.friendshipMng = base.gameObject.GetComponent<FriendshipMng>() ?? base.gameObject.AddComponent<FriendshipMng>();
		float num = this.uIController.pnSetting.GetComponent<PnSetting>().fas();
		this.resolutionChange.fbx(num);
		if (this.uIController.pnSetting.GetComponent<PnSetting>().faw() != Vector3.zero)
		{
			this.uIController.pnSetting.GetComponent<PnSetting>().fam();
		}
		else
		{
			this.resolutionChange.fcd();
		}
		this.i18N_Controller.dha();
		this.goldTracker = base.gameObject.GetComponent<GoldTracker>() ?? base.gameObject.AddComponent<GoldTracker>();
		this.heroPseudoRandomManager = base.gameObject.GetComponent<HeroPseudoRandomManager>() ?? base.gameObject.AddComponent<HeroPseudoRandomManager>();
		AudioManager.nou.vd(a.jdj(), true);
		this.gameDataMng = base.gameObject.GetComponent<GameDataMng>() ?? base.gameObject.AddComponent<GameDataMng>();
		this.uIController.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
		this.wallAutoAdapter.dcv();
		this.btnSun.ehq();
		this.uIController.SceneUI.SetActive(true);
		this.uIController.SceneHandle.SetActive(true);
		this.tutorialGobj.SetActive(true);
		this.titleGobj.SetActive(true);
		this.uIController.uISceneTop.SetActive(true);
		this.saveManager.dld();
		base.StartCoroutine(this.uIController.uISceneTop.GetComponent<UISceneTop>().ffq());
		if (TutorialManager.kvu.isTutorialActive)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		}
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x000B3FFF File Offset: 0x000B21FF
	private void kmb()
	{
		Application.logMessageReceived -= this.cjk;
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x000B4012 File Offset: 0x000B2212
	private void cto()
	{
		this.cji();
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x000B3FD6 File Offset: 0x000B21D6
	private void fbk(bool hasFocus)
	{
		if (!hasFocus)
		{
			this.uIController.fdi();
			if (this.playerController != null)
			{
				this.playerController.cmv();
			}
		}
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x000B450C File Offset: 0x000B270C
	private void cjk(string a, string b, LogType c)
	{
		if (this.kfn)
		{
			return;
		}
		if (c == LogType.Error || c == LogType.Exception || c == LogType.Assert)
		{
			if (this.DebugConsole != null && this.DebugConsole.activeSelf)
			{
				return;
			}
			float time = Time.time;
			if (time - this.kfi < 1f)
			{
				return;
			}
			this.kfi = time;
			this.kfk = a;
			this.kfl = b;
			this.kfm = c;
			base.StartCoroutine(this.cjl());
		}
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x000B4588 File Offset: 0x000B2788
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (MainController.kfg == null)
		{
			MainController.kfg = this;
		}
		else
		{
			Debug.Log(a.iiv());
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		Application.targetFrameRate = 60;
		QualitySettings.vSyncCount = 0;
		this.cfgManager = cs.nrp;
		this.cfgManager.buq();
		this.i18N_Controller = base.gameObject.GetComponent<I18N_Controller>() ?? base.gameObject.AddComponent<I18N_Controller>();
		if (base.gameObject.GetComponent<GlobalHotkey>() == null)
		{
			base.gameObject.AddComponent<GlobalHotkey>();
		}
		Application.logMessageReceived += this.cjk;
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x000B4632 File Offset: 0x000B2832
	private void cjh()
	{
		CultureInfo.CurrentCulture = new CultureInfo(a.jdk());
		CultureInfo.CurrentCulture = new CultureInfo(a.jdk());
		CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator = a.jdl();
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x000B4666 File Offset: 0x000B2866
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnApplicationQuit()
	{
		this.saveManager.dkq();
		this.saveManager.dlu();
		Debug.Log(a.jdm());
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x000B4012 File Offset: 0x000B2212
	private void cxk()
	{
		this.cji();
	}

	// Token: 0x0600144B RID: 5195 RVA: 0x000B4688 File Offset: 0x000B2888
	private void lqb()
	{
		CultureInfo.CurrentCulture = new CultureInfo(a.jdn());
		CultureInfo.CurrentCulture = new CultureInfo(a.jdo());
		CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator = a.jdp();
	}

	// Token: 0x0600144C RID: 5196 RVA: 0x000B3FD6 File Offset: 0x000B21D6
	private void jhw(bool hasFocus)
	{
		if (!hasFocus)
		{
			this.uIController.fdi();
			if (this.playerController != null)
			{
				this.playerController.cmv();
			}
		}
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x000B3FFF File Offset: 0x000B21FF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		Application.logMessageReceived -= this.cjk;
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x000B46BC File Offset: 0x000B28BC
	private void hvw()
	{
		this.cjh();
		this.saveManager = base.gameObject.GetComponent<SaveManager>() ?? base.gameObject.AddComponent<SaveManager>();
		this.kfh = base.gameObject.GetComponent<TownMng>() ?? base.gameObject.AddComponent<TownMng>();
		this.kfh.cyf();
		this.sceneCamera = this.sceneCameraGobj.GetComponent<SceneCamera>() ?? this.sceneCameraGobj.AddComponent<SceneCamera>();
		this.menuDataManager = base.gameObject.GetComponent<MenuDataManager>() ?? base.gameObject.AddComponent<MenuDataManager>();
		this.menuDataManager.cjv();
		this.uIController = base.gameObject.GetComponent<UIController>();
		this.uIController.fdf();
		this.hintController = base.gameObject.GetComponent<HintController>() ?? base.gameObject.AddComponent<HintController>();
		this.fxController = base.gameObject.GetComponent<FXController>() ?? base.gameObject.AddComponent<FXController>();
		this.fxController.cgz();
		if (this.weaponPoolGobj.GetComponent<WeaponPool>() == null)
		{
			this.weaponPoolGobj.AddComponent<WeaponPool>();
		}
		if (base.gameObject.GetComponent<SteamAch>() == null)
		{
			base.gameObject.AddComponent<SteamAch>();
		}
		this.playerInputHandler = base.gameObject.GetComponent<PlayerInputHandler>() ?? base.gameObject.AddComponent<PlayerInputHandler>();
		this.playerController = base.gameObject.GetComponent<PlayerController>() ?? base.gameObject.AddComponent<PlayerController>();
		this.buildMoveScene = base.gameObject.GetComponent<BuildMoveScene>() ?? base.gameObject.AddComponent<BuildMoveScene>();
		this.buildMoveScene.cev();
		this.buildController = base.gameObject.GetComponent<BuildController>() ?? base.gameObject.AddComponent<BuildController>();
		this.activityEventManager = this.activityEventGobj.GetComponent<ActivityEventManager>() ?? base.gameObject.AddComponent<ActivityEventManager>();
		this.activityEventManager.bzj();
		this.GameScene.SetActive(true);
		this.uIController.fdk();
		this.teamManager = base.gameObject.GetComponent<TeamManager>() ?? base.gameObject.AddComponent<TeamManager>();
		this.friendshipMng = base.gameObject.GetComponent<FriendshipMng>() ?? base.gameObject.AddComponent<FriendshipMng>();
		float num = this.uIController.pnSetting.GetComponent<PnSetting>().fas();
		this.resolutionChange.fbx(num);
		if (this.uIController.pnSetting.GetComponent<PnSetting>().faw() != Vector3.zero)
		{
			this.uIController.pnSetting.GetComponent<PnSetting>().fam();
		}
		else
		{
			this.resolutionChange.fcd();
		}
		this.i18N_Controller.dha();
		this.goldTracker = base.gameObject.GetComponent<GoldTracker>() ?? base.gameObject.AddComponent<GoldTracker>();
		this.heroPseudoRandomManager = base.gameObject.GetComponent<HeroPseudoRandomManager>() ?? base.gameObject.AddComponent<HeroPseudoRandomManager>();
		AudioManager.nou.vd(a.jdq(), true);
		this.gameDataMng = base.gameObject.GetComponent<GameDataMng>() ?? base.gameObject.AddComponent<GameDataMng>();
		this.uIController.pnSetting.GetComponent<PnSetting>().PnSaveData.GetComponent<PnSaveData>().ezk();
		this.wallAutoAdapter.dcv();
		this.btnSun.ehq();
		this.uIController.SceneUI.SetActive(true);
		this.uIController.SceneHandle.SetActive(true);
		this.tutorialGobj.SetActive(true);
		this.titleGobj.SetActive(true);
		this.uIController.uISceneTop.SetActive(true);
		this.saveManager.dld();
		base.StartCoroutine(this.uIController.uISceneTop.GetComponent<UISceneTop>().ffq());
		if (TutorialManager.kvu.isTutorialActive)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleDevSupportAltarSkin.interactable = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleAltarHint.interactable = false;
		}
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x000B4AE0 File Offset: 0x000B2CE0
	public void duo()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(this.i18N_Controller.dhi(a.jdr(), null), a.jds(), new Action(MainController.<>c.<>9.cja), null, 2774f);
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x000B4B3C File Offset: 0x000B2D3C
	private void clm()
	{
		this.saveManager.dkq();
		this.saveManager.dlu();
		Debug.Log(a.jdt());
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x000B3A1B File Offset: 0x000B1C1B
	[CompilerGenerated]
	public static MainController lwk()
	{
		return MainController.<kfg>k__BackingField;
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x000B4B5E File Offset: 0x000B2D5E
	private void cji()
	{
		if (Time.time - this.kfo >= 600f)
		{
			this.saveManager.dkq();
			this.kfo = Time.time;
		}
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x000B3A1B File Offset: 0x000B1C1B
	[CompilerGenerated]
	public static MainController iji()
	{
		return MainController.<kfg>k__BackingField;
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x000B4B8C File Offset: 0x000B2D8C
	public void cjj(Vector3 a)
	{
		this.ObjectsCamera.transform.position = new Vector3(a.x, this.ObjectsCamera.transform.position.y, this.ObjectsCamera.transform.position.z);
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x000B4BE0 File Offset: 0x000B2DE0
	public void ogj(Vector3 a)
	{
		this.ObjectsCamera.transform.position = new Vector3(a.x, this.ObjectsCamera.transform.position.y, this.ObjectsCamera.transform.position.z);
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x000B3A0C File Offset: 0x000B1C0C
	private IEnumerator cjl()
	{
		if (this.DebugConsole != null && !this.DebugConsole.activeSelf)
		{
			this.DebugConsole.SetActive(true);
			yield return null;
			yield return null;
			if (!string.IsNullOrEmpty(this.kfk))
			{
				this.kfn = true;
				this.kfn = false;
				this.kfk = null;
				this.kfl = null;
			}
			this.kfn = true;
			string text = MainController.kfg.i18N_Controller.dhe(a.jcv(), null);
			Debug.Log(text);
			Debug.LogError(text);
			this.kfn = false;
		}
		yield break;
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x000B4C32 File Offset: 0x000B2E32
	private void ldo()
	{
		this.saveManager.dkq();
		this.saveManager.dlu();
		Debug.Log(a.jdu());
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x000B4C54 File Offset: 0x000B2E54
	private void bbp()
	{
		CultureInfo.CurrentCulture = new CultureInfo(a.jdv());
		CultureInfo.CurrentCulture = new CultureInfo(a.jdw());
		CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator = a.jdx();
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x000B4012 File Offset: 0x000B2212
	private void jfq()
	{
		this.cji();
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x000B4C88 File Offset: 0x000B2E88
	private void gpp(string a, string b, LogType c)
	{
		if (this.kfn)
		{
			return;
		}
		if (c == LogType.Error || c == LogType.Exception || c == LogType.Assert)
		{
			if (this.DebugConsole != null && this.DebugConsole.activeSelf)
			{
				return;
			}
			float time = Time.time;
			if (time - this.kfi < 7488f)
			{
				return;
			}
			this.kfi = time;
			this.kfk = a;
			this.kfl = b;
			this.kfm = c;
			base.StartCoroutine(this.cjl());
		}
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x000B4D04 File Offset: 0x000B2F04
	private void lbj()
	{
		this.saveManager.dkq();
		this.saveManager.dlu();
		Debug.Log(a.jdy());
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x0600145D RID: 5213 RVA: 0x000B3A1B File Offset: 0x000B1C1B
	// (set) Token: 0x0600145E RID: 5214 RVA: 0x000B4D26 File Offset: 0x000B2F26
	public static MainController kfg { get; private set; }

	// Token: 0x04000633 RID: 1587
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isDebugMode;

	// Token: 0x04000634 RID: 1588
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isOpenDebugMode;

	// Token: 0x04000635 RID: 1589
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isDeepDebugMode;

	// Token: 0x04000636 RID: 1590
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isLogActive;

	// Token: 0x04000637 RID: 1591
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isDemo;

	// Token: 0x04000638 RID: 1592
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject DebugConsole;

	// Token: 0x04000639 RID: 1593
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public cs cfgManager;

	// Token: 0x0400063A RID: 1594
	private TownMng kfh;

	// Token: 0x0400063B RID: 1595
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject UICamera;

	// Token: 0x0400063C RID: 1596
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ObjectsCamera;

	// Token: 0x0400063D RID: 1597
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject RenderTexture;

	// Token: 0x0400063E RID: 1598
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public UIController uIController;

	// Token: 0x0400063F RID: 1599
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HintController hintController;

	// Token: 0x04000640 RID: 1600
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Canvas canvas;

	// Token: 0x04000641 RID: 1601
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public FXController fxController;

	// Token: 0x04000642 RID: 1602
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject GameScene;

	// Token: 0x04000643 RID: 1603
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public PlayerInputHandler playerInputHandler;

	// Token: 0x04000644 RID: 1604
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public PlayerController playerController;

	// Token: 0x04000645 RID: 1605
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public BuildMoveScene buildMoveScene;

	// Token: 0x04000646 RID: 1606
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public BuildController buildController;

	// Token: 0x04000647 RID: 1607
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameDataMng gameDataMng;

	// Token: 0x04000648 RID: 1608
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SaveManager saveManager;

	// Token: 0x04000649 RID: 1609
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TeamManager teamManager;

	// Token: 0x0400064A RID: 1610
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public FriendshipMng friendshipMng;

	// Token: 0x0400064B RID: 1611
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ResolutionChange resolutionChange;

	// Token: 0x0400064C RID: 1612
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public BtnSun btnSun;

	// Token: 0x0400064D RID: 1613
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public WallAutoAdapter wallAutoAdapter;

	// Token: 0x0400064E RID: 1614
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public I18N_Controller i18N_Controller;

	// Token: 0x0400064F RID: 1615
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MenuDataManager menuDataManager;

	// Token: 0x04000650 RID: 1616
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GoldTracker goldTracker;

	// Token: 0x04000651 RID: 1617
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SceneCamera sceneCamera;

	// Token: 0x04000652 RID: 1618
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroPseudoRandomManager heroPseudoRandomManager;

	// Token: 0x04000653 RID: 1619
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ActivityEventManager activityEventManager;

	// Token: 0x04000654 RID: 1620
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SkyController skyController;

	// Token: 0x04000655 RID: 1621
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject activityEventGobj;

	// Token: 0x04000656 RID: 1622
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject tutorialGobj;

	// Token: 0x04000657 RID: 1623
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject sceneCameraGobj;

	// Token: 0x04000658 RID: 1624
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioManager audioManager;

	// Token: 0x04000659 RID: 1625
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject patrolMark;

	// Token: 0x0400065A RID: 1626
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject titleGobj;

	// Token: 0x0400065B RID: 1627
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pn_event;

	// Token: 0x0400065C RID: 1628
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject weaponPoolGobj;

	// Token: 0x0400065D RID: 1629
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DLCChecker dLC_Checker;

	// Token: 0x0400065E RID: 1630
	private float kfi;

	// Token: 0x0400065F RID: 1631
	private const float kfj = 1f;

	// Token: 0x04000660 RID: 1632
	private string kfk;

	// Token: 0x04000661 RID: 1633
	private string kfl;

	// Token: 0x04000662 RID: 1634
	private LogType kfm;

	// Token: 0x04000663 RID: 1635
	private bool kfn;

	// Token: 0x04000664 RID: 1636
	private float kfo;
}
