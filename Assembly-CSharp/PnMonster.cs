using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x0200023F RID: 575
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnMonster : MonoBehaviour
{
	// Token: 0x06002FCF RID: 12239 RVA: 0x00178798 File Offset: 0x00176998
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnEnterChanged += this.exy;
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnExitChanged += this.exz;
		this.toggle_auto.onValueChanged.AddListener(new UnityAction<bool>(this.eyt));
		this.btnLevelUp.onClick.AddListener(new UnityAction(this.eym));
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyb;
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyc;
		this.btn_clear.onClick.AddListener(new UnityAction(this.eyo));
		this.btn_dif_up.onClick.AddListener(new UnityAction(this.eyi));
		this.btn_dif_down.onClick.AddListener(new UnityAction(this.eyj));
		this.bg_dif.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyd;
		this.bg_dif.GetComponent<InfoMouseEvent>().OnExitChanged += this.eye;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyf;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyg;
		this.debug_gen_add_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eyh));
		this.exx();
	}

	// Token: 0x06002FD0 RID: 12240 RVA: 0x00178938 File Offset: 0x00176B38
	public void cii()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wco(), null), a.wcp(), null, -178f);
			return;
		}
		TownMng.kli.czt(TownMng.kli.monsters);
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x0017899E File Offset: 0x00176B9E
	public void gko()
	{
		UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002FD2 RID: 12242 RVA: 0x001789C8 File Offset: 0x00176BC8
	public void exy()
	{
		if (!this.toggle_auto.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wcq(), null), a.s(), this.toggle_auto.transform.Find(a.wcr()).position);
			return;
		}
		if (this.toggle_auto.isOn)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wcs(), null), a.s(), this.toggle_auto.transform.Find(a.wcr()).position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wct(), null), a.s(), this.toggle_auto.transform.Find(a.wcr()).position);
	}

	// Token: 0x06002FD3 RID: 12243 RVA: 0x00178AD0 File Offset: 0x00176CD0
	private void exx()
	{
		if (this.ljj)
		{
			return;
		}
		foreach (object obj in this.Content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarMonsterPurchase>() != null)
			{
				transform.GetComponent<BarMonsterPurchase>().efz();
			}
		}
		this.ljj = true;
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x00178B4C File Offset: 0x00176D4C
	public void eyd()
	{
		UIController.oac.pnMonsterInfo.GetComponent<PnMonsterInfo>().eyu();
	}

	// Token: 0x06002FD5 RID: 12245 RVA: 0x00178B64 File Offset: 0x00176D64
	public void eyb()
	{
		this.eyn();
		if (this.btnLevelUp.interactable)
		{
			UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().enm();
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tzg(), null), a.s(), this.btnLevelUp.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgp(), null), a.s(), this.btnLevelUp.transform.position);
	}

	// Token: 0x06002FD6 RID: 12246 RVA: 0x00178C28 File Offset: 0x00176E28
	public void eya()
	{
		foreach (object obj in this.Content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarMonsterPurchase>() != null)
			{
				transform.GetComponent<BarMonsterPurchase>().egb();
			}
		}
		if (MenuDataManager.kfu.genMonsterData.level >= kc.gbl().Count)
		{
			this.btnLevelUp.interactable = false;
			return;
		}
		this.btnLevelUp.interactable = true;
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x00178CC8 File Offset: 0x00176EC8
	private void crt()
	{
		this.eyl();
		this.eyr();
	}

	// Token: 0x06002FD8 RID: 12248 RVA: 0x00178CD8 File Offset: 0x00176ED8
	public void hey()
	{
		for (int i = 0; i < this.GenSlots.Length; i++)
		{
			if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] != a.wcu())
			{
				this.GenSlots[i].transform.Find(a.wcv()).Find(a.wcw()).gameObject.SetActive(true);
				Sprite sprite = Resources.Load<Sprite>(a.wcx() + MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i]);
				this.GenSlots[i].transform.Find(a.wcy()).Find(a.wcz()).GetComponent<Image>()
					.sprite = sprite;
				this.GenSlots[i].transform.Find(a.wda()).Find(a.wdb()).GetComponent<Image>()
					.SetNativeSize();
				this.GenSlots[i].transform.Find(a.wdc()).Find(a.wdd()).GetComponent<RectTransform>()
					.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
				this.GenSlots[i].transform.Find(a.wde()).gameObject.SetActive(true);
			}
			else
			{
				this.GenSlots[i].transform.Find(a.wdf()).Find(a.wdg()).gameObject.SetActive(false);
				this.GenSlots[i].transform.Find(a.wdh()).gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06002FD9 RID: 12249 RVA: 0x00178EA0 File Offset: 0x001770A0
	public void eyo()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wdi(), null), a.es(), null, 0f);
			return;
		}
		TownMng.kli.czt(TownMng.kli.monsters);
	}

	// Token: 0x06002FDA RID: 12250 RVA: 0x00178F08 File Offset: 0x00177108
	private void cml()
	{
		if (this.ljj)
		{
			return;
		}
		foreach (object obj in this.Content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarMonsterPurchase>() != null)
			{
				transform.GetComponent<BarMonsterPurchase>().efz();
			}
		}
		this.ljj = true;
	}

	// Token: 0x06002FDB RID: 12251 RVA: 0x00178F84 File Offset: 0x00177184
	public void gjf()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.toggle_auto.isOn = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			return;
		}
		this.toggle_auto.isOn = false;
		this.btnLevelUp.gameObject.SetActive(true);
		this.slots.SetActive(false);
		this.gen_manual.SetActive(true);
	}

	// Token: 0x06002FDC RID: 12252 RVA: 0x00179014 File Offset: 0x00177214
	public void map()
	{
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			TownMng.kli.dbe(a.wdj(), int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo), a.wdk());
			MenuDataManager.kfu.genMonsterData.cku();
			this.eyl();
			this.eyc();
			this.eyb();
			this.btnLevelUp.GetComponent<InfoMouseEvent>().nym = true;
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wdl(), null), a.wdm(), null, 4172f);
	}

	// Token: 0x06002FDD RID: 12253 RVA: 0x001790E6 File Offset: 0x001772E6
	[CompilerGenerated]
	private void eyt(bool a)
	{
		this.exy();
	}

	// Token: 0x06002FDE RID: 12254 RVA: 0x001790F0 File Offset: 0x001772F0
	public void eyk()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.language != 0)
		{
			this.txt_dif_level.text = MainController.kfg.i18N_Controller.dhi(a.wdn(), null) + a.bl() + ZZTool.dxo(MenuDataManager.kfu.autoGenMonsterData.dif_level.ToString());
			return;
		}
		this.txt_dif_level.text = ZZTool.dxp(MenuDataManager.kfu.autoGenMonsterData.dif_level);
	}

	// Token: 0x06002FDF RID: 12255 RVA: 0x0017917C File Offset: 0x0017737C
	private void evl()
	{
		if (MenuDataManager.kfu.genMonsterData.nua >= int.Parse(kc.gbl()[kc.gbl().Count - 1].lvn))
		{
			this.btnLevelUp.interactable = false;
			return;
		}
		this.btnLevelUp.interactable = true;
	}

	// Token: 0x06002FE0 RID: 12256 RVA: 0x001791D4 File Offset: 0x001773D4
	private void cmu()
	{
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnEnterChanged += this.exy;
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnExitChanged += this.exz;
		this.toggle_auto.onValueChanged.AddListener(new UnityAction<bool>(this.eyt));
		this.btnLevelUp.onClick.AddListener(new UnityAction(this.eym));
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyb;
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyc;
		this.btn_clear.onClick.AddListener(new UnityAction(this.eyo));
		this.btn_dif_up.onClick.AddListener(new UnityAction(this.eyi));
		this.btn_dif_down.onClick.AddListener(new UnityAction(this.eyj));
		this.bg_dif.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyd;
		this.bg_dif.GetComponent<InfoMouseEvent>().OnExitChanged += this.eye;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyf;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyg;
		this.debug_gen_add_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eyh));
		this.exx();
	}

	// Token: 0x06002FE1 RID: 12257 RVA: 0x00179374 File Offset: 0x00177574
	private void eyn()
	{
		if (MenuDataManager.kfu.genMonsterData.nua >= int.Parse(kc.gbl()[kc.gbl().Count - 1].lvn))
		{
			this.btnLevelUp.interactable = false;
			return;
		}
		this.btnLevelUp.interactable = true;
	}

	// Token: 0x06002FE2 RID: 12258 RVA: 0x001793CB File Offset: 0x001775CB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnEnable()
	{
		this.eya();
	}

	// Token: 0x06002FE3 RID: 12259 RVA: 0x001793D3 File Offset: 0x001775D3
	public void orh()
	{
		MenuDataManager.kfu.genMonsterData.gen_count_remain++;
		this.eyl();
	}

	// Token: 0x06002FE4 RID: 12260 RVA: 0x001793F4 File Offset: 0x001775F4
	private void eyl()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.debug_gen_add_btn.SetActive(true);
		}
		else
		{
			this.debug_gen_add_btn.SetActive(false);
		}
		if (MenuDataManager.kfu.genMonsterData.total_time == 0f)
		{
			MenuDataManager.kfu.genMonsterData.cks();
		}
		this.GenProgress.value = MenuDataManager.kfu.genMonsterData.current_progress_time / MenuDataManager.kfu.genMonsterData.total_time;
		this.GenCountTotal.GetComponent<TextMeshProUGUI>().text = MenuDataManager.kfu.genMonsterData.nua.ToString();
		this.GenCountRemain.GetComponent<TextMeshProUGUI>().text = MenuDataManager.kfu.genMonsterData.gen_count_remain.ToString();
		this.eyn();
	}

	// Token: 0x06002FE5 RID: 12261 RVA: 0x001794D4 File Offset: 0x001776D4
	public void gty()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.toggle_auto.isOn = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			return;
		}
		this.toggle_auto.isOn = false;
		this.btnLevelUp.gameObject.SetActive(true);
		this.slots.SetActive(false);
		this.gen_manual.SetActive(true);
	}

	// Token: 0x06002FE6 RID: 12262 RVA: 0x00179564 File Offset: 0x00177764
	public void bhl()
	{
		for (int i = 0; i < this.GenSlots.Length; i++)
		{
			if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] != a.wdo())
			{
				this.GenSlots[i].transform.Find(a.wdp()).Find(a.wdq()).gameObject.SetActive(true);
				Sprite sprite = Resources.Load<Sprite>(a.wdr() + MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i]);
				this.GenSlots[i].transform.Find(a.wds()).Find(a.wdt()).GetComponent<Image>()
					.sprite = sprite;
				this.GenSlots[i].transform.Find(a.wdu()).Find(a.wdv()).GetComponent<Image>()
					.SetNativeSize();
				this.GenSlots[i].transform.Find(a.wdw()).Find(a.wdx()).GetComponent<RectTransform>()
					.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
				this.GenSlots[i].transform.Find(a.wdy()).gameObject.SetActive(true);
			}
			else
			{
				this.GenSlots[i].transform.Find(a.wdz()).Find(a.wea()).gameObject.SetActive(false);
				this.GenSlots[i].transform.Find(a.web()).gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06002FE7 RID: 12263 RVA: 0x0017972C File Offset: 0x0017792C
	private void kpv()
	{
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnEnterChanged += this.exy;
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnExitChanged += this.exz;
		this.toggle_auto.onValueChanged.AddListener(new UnityAction<bool>(this.eyt));
		this.btnLevelUp.onClick.AddListener(new UnityAction(this.eym));
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyb;
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyc;
		this.btn_clear.onClick.AddListener(new UnityAction(this.eyo));
		this.btn_dif_up.onClick.AddListener(new UnityAction(this.eyi));
		this.btn_dif_down.onClick.AddListener(new UnityAction(this.eyj));
		this.bg_dif.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyd;
		this.bg_dif.GetComponent<InfoMouseEvent>().OnExitChanged += this.eye;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyf;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyg;
		this.debug_gen_add_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eyh));
		this.exx();
	}

	// Token: 0x06002FE8 RID: 12264 RVA: 0x001798CC File Offset: 0x00177ACC
	public void bn()
	{
		if (this.toggle_auto.isOn)
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			this.eyk();
		}
		else
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = false;
			this.btnLevelUp.gameObject.SetActive(true);
			this.slots.SetActive(false);
			this.gen_manual.SetActive(true);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npd >= 1)
		{
			this.toggle_auto.interactable = true;
			return;
		}
		this.toggle_auto.interactable = false;
	}

	// Token: 0x06002FE9 RID: 12265 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void gp()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x0017999C File Offset: 0x00177B9C
	public void eyj()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.dif_level > 1)
		{
			MenuDataManager.kfu.autoGenMonsterData.dif_level--;
			this.eyk();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wec(), null), a.es(), null, 0f);
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x00179A04 File Offset: 0x00177C04
	public void fsh()
	{
		if (!this.toggle_auto.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wed(), null), a.wee(), this.toggle_auto.transform.Find(a.wef()).position);
			return;
		}
		if (this.toggle_auto.isOn)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.weg(), null), a.weh(), this.toggle_auto.transform.Find(a.wei()).position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wej(), null), a.wek(), this.toggle_auto.transform.Find(a.wel()).position);
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void brp()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002FED RID: 12269 RVA: 0x00179B0C File Offset: 0x00177D0C
	private void kmd()
	{
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnEnterChanged += this.exy;
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnExitChanged += this.exz;
		this.toggle_auto.onValueChanged.AddListener(new UnityAction<bool>(this.eyt));
		this.btnLevelUp.onClick.AddListener(new UnityAction(this.eym));
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyb;
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyc;
		this.btn_clear.onClick.AddListener(new UnityAction(this.eyo));
		this.btn_dif_up.onClick.AddListener(new UnityAction(this.eyi));
		this.btn_dif_down.onClick.AddListener(new UnityAction(this.eyj));
		this.bg_dif.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyd;
		this.bg_dif.GetComponent<InfoMouseEvent>().OnExitChanged += this.eye;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyf;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyg;
		this.debug_gen_add_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eyh));
		this.exx();
	}

	// Token: 0x06002FEE RID: 12270 RVA: 0x00179CAC File Offset: 0x00177EAC
	public void qc()
	{
		if (this.toggle_auto.isOn)
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			this.eyk();
		}
		else
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = false;
			this.btnLevelUp.gameObject.SetActive(true);
			this.slots.SetActive(false);
			this.gen_manual.SetActive(true);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npd >= 1)
		{
			this.toggle_auto.interactable = true;
			return;
		}
		this.toggle_auto.interactable = false;
	}

	// Token: 0x06002FEF RID: 12271 RVA: 0x00178CC8 File Offset: 0x00176EC8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.eyl();
		this.eyr();
	}

	// Token: 0x06002FF0 RID: 12272 RVA: 0x00179D7C File Offset: 0x00177F7C
	private void exl()
	{
		if (this.ljj)
		{
			return;
		}
		foreach (object obj in this.Content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarMonsterPurchase>() != null)
			{
				transform.GetComponent<BarMonsterPurchase>().efz();
			}
		}
		this.ljj = true;
	}

	// Token: 0x06002FF1 RID: 12273 RVA: 0x00179DF8 File Offset: 0x00177FF8
	public void ezx()
	{
		if (!this.toggle_auto.interactable)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wem(), null), a.wen(), this.toggle_auto.transform.Find(a.weo()).position);
			return;
		}
		if (this.toggle_auto.isOn)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wep(), null), a.weq(), this.toggle_auto.transform.Find(a.wer()).position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wes(), null), a.wet(), this.toggle_auto.transform.Find(a.weu()).position);
	}

	// Token: 0x06002FF2 RID: 12274 RVA: 0x0017899E File Offset: 0x00176B9E
	public void cdv()
	{
		UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002FF3 RID: 12275 RVA: 0x00179F00 File Offset: 0x00178100
	public void eyr()
	{
		if (this.toggle_auto.isOn)
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			this.eyk();
		}
		else
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = false;
			this.btnLevelUp.gameObject.SetActive(true);
			this.slots.SetActive(false);
			this.gen_manual.SetActive(true);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npd >= 1)
		{
			this.toggle_auto.interactable = true;
			return;
		}
		this.toggle_auto.interactable = false;
	}

	// Token: 0x06002FF4 RID: 12276 RVA: 0x00179FD0 File Offset: 0x001781D0
	public void eys()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.toggle_auto.isOn = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			return;
		}
		this.toggle_auto.isOn = false;
		this.btnLevelUp.gameObject.SetActive(true);
		this.slots.SetActive(false);
		this.gen_manual.SetActive(true);
	}

	// Token: 0x06002FF5 RID: 12277 RVA: 0x0017A060 File Offset: 0x00178260
	public void lmh()
	{
		foreach (object obj in this.Content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarMonsterPurchase>() != null)
			{
				transform.GetComponent<BarMonsterPurchase>().egb();
			}
		}
		if (MenuDataManager.kfu.genMonsterData.level >= kc.gbl().Count)
		{
			this.btnLevelUp.interactable = false;
			return;
		}
		this.btnLevelUp.interactable = true;
	}

	// Token: 0x06002FF6 RID: 12278 RVA: 0x0017A100 File Offset: 0x00178300
	public void ec()
	{
		this.eyn();
		if (this.btnLevelUp.interactable)
		{
			UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().enm();
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wev(), null), a.wew(), this.btnLevelUp.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wex(), null), a.wey(), this.btnLevelUp.transform.position);
	}

	// Token: 0x06002FF7 RID: 12279 RVA: 0x0017A1C4 File Offset: 0x001783C4
	public void eyi()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.dif_level < MenuDataManager.kfu.autoGenMonsterData.clc())
		{
			MenuDataManager.kfu.autoGenMonsterData.dif_level++;
			this.eyk();
			return;
		}
		if (MenuDataManager.kfu.autoGenMonsterData.dif_level < MenuDataManager.kfu.autoGenMonsterData.cld())
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wez(), null), a.es(), null, 0f);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wfa(), null), a.es(), null, 0f);
	}

	// Token: 0x06002FF8 RID: 12280 RVA: 0x0017A284 File Offset: 0x00178484
	public void cte()
	{
		this.eyn();
		if (this.btnLevelUp.interactable)
		{
			UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().enm();
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wfb(), null), a.wfc(), this.btnLevelUp.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wfd(), null), a.wfe(), this.btnLevelUp.transform.position);
	}

	// Token: 0x06002FF9 RID: 12281 RVA: 0x00178B4C File Offset: 0x00176D4C
	public void dxw()
	{
		UIController.oac.pnMonsterInfo.GetComponent<PnMonsterInfo>().eyu();
	}

	// Token: 0x06002FFA RID: 12282 RVA: 0x0017A348 File Offset: 0x00178548
	public void hxq()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.dif_level < MenuDataManager.kfu.autoGenMonsterData.clc())
		{
			MenuDataManager.kfu.autoGenMonsterData.dif_level++;
			this.eyk();
			return;
		}
		if (MenuDataManager.kfu.autoGenMonsterData.dif_level < MenuDataManager.kfu.autoGenMonsterData.cld())
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wff(), null), a.wfg(), null, 2993f);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wfh(), null), a.wfi(), null, -4817f);
	}

	// Token: 0x06002FFB RID: 12283 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void kih()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002FFC RID: 12284 RVA: 0x0017A408 File Offset: 0x00178608
	public void igc(string a)
	{
		if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.ContainsValue(a))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wfj(), null), a.wfk(), null, 7143f);
			return;
		}
		if (!MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.ContainsValue(a.wfl()))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wfm(), null), a.wfn(), null, -4293f);
		}
		for (int i = 0; i < MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.Count; i++)
		{
			if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] == a.wfo())
			{
				MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] = a;
				this.eyq();
				return;
			}
		}
	}

	// Token: 0x06002FFD RID: 12285 RVA: 0x0017A4FC File Offset: 0x001786FC
	public void eyf()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wfp(), null), a.s(), this.gen_manual.transform.position);
	}

	// Token: 0x06002FFE RID: 12286 RVA: 0x0017A54C File Offset: 0x0017874C
	public void dal()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.toggle_auto.isOn = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			return;
		}
		this.toggle_auto.isOn = false;
		this.btnLevelUp.gameObject.SetActive(true);
		this.slots.SetActive(false);
		this.gen_manual.SetActive(true);
	}

	// Token: 0x06002FFF RID: 12287 RVA: 0x0017A5DB File Offset: 0x001787DB
	public void msr()
	{
		UIController.oac.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
	}

	// Token: 0x06003000 RID: 12288 RVA: 0x0017A5F4 File Offset: 0x001787F4
	private void clz()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.debug_gen_add_btn.SetActive(true);
		}
		else
		{
			this.debug_gen_add_btn.SetActive(false);
		}
		if (MenuDataManager.kfu.genMonsterData.total_time == 5370f)
		{
			MenuDataManager.kfu.genMonsterData.cks();
		}
		this.GenProgress.value = MenuDataManager.kfu.genMonsterData.current_progress_time / MenuDataManager.kfu.genMonsterData.total_time;
		this.GenCountTotal.GetComponent<TextMeshProUGUI>().text = MenuDataManager.kfu.genMonsterData.nua.ToString();
		this.GenCountRemain.GetComponent<TextMeshProUGUI>().text = MenuDataManager.kfu.genMonsterData.gen_count_remain.ToString();
		this.eyn();
	}

	// Token: 0x06003001 RID: 12289 RVA: 0x0017A6D4 File Offset: 0x001788D4
	public void nmk()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wfq(), null), a.wfr(), this.gen_manual.transform.position);
	}

	// Token: 0x06003002 RID: 12290 RVA: 0x0017A724 File Offset: 0x00178924
	public void cjn()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wfs(), null), a.wft(), null, -8677f);
			return;
		}
		TownMng.kli.czt(TownMng.kli.monsters);
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void exz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x001793D3 File Offset: 0x001775D3
	public void eyh()
	{
		MenuDataManager.kfu.genMonsterData.gen_count_remain++;
		this.eyl();
	}

	// Token: 0x06003005 RID: 12293 RVA: 0x0017A78C File Offset: 0x0017898C
	public void cbr()
	{
		if (this.toggle_auto.isOn)
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			this.eyk();
		}
		else
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = false;
			this.btnLevelUp.gameObject.SetActive(true);
			this.slots.SetActive(false);
			this.gen_manual.SetActive(true);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npd >= 1)
		{
			this.toggle_auto.interactable = true;
			return;
		}
		this.toggle_auto.interactable = false;
	}

	// Token: 0x06003006 RID: 12294 RVA: 0x0017A85C File Offset: 0x00178A5C
	private void ikz()
	{
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnEnterChanged += this.exy;
		this.toggle_auto.GetComponent<InfoMouseEvent>().OnExitChanged += this.exz;
		this.toggle_auto.onValueChanged.AddListener(new UnityAction<bool>(this.eyt));
		this.btnLevelUp.onClick.AddListener(new UnityAction(this.eym));
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyb;
		this.btnLevelUp.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyc;
		this.btn_clear.onClick.AddListener(new UnityAction(this.eyo));
		this.btn_dif_up.onClick.AddListener(new UnityAction(this.eyi));
		this.btn_dif_down.onClick.AddListener(new UnityAction(this.eyj));
		this.bg_dif.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyd;
		this.bg_dif.GetComponent<InfoMouseEvent>().OnExitChanged += this.eye;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eyf;
		this.gen_manual.GetComponent<InfoMouseEvent>().OnExitChanged += this.eyg;
		this.debug_gen_add_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eyh));
		this.exx();
	}

	// Token: 0x06003007 RID: 12295 RVA: 0x0017A9FC File Offset: 0x00178BFC
	private void ntl()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.debug_gen_add_btn.SetActive(true);
		}
		else
		{
			this.debug_gen_add_btn.SetActive(false);
		}
		if (MenuDataManager.kfu.genMonsterData.total_time == 6823f)
		{
			MenuDataManager.kfu.genMonsterData.cks();
		}
		this.GenProgress.value = MenuDataManager.kfu.genMonsterData.current_progress_time / MenuDataManager.kfu.genMonsterData.total_time;
		this.GenCountTotal.GetComponent<TextMeshProUGUI>().text = MenuDataManager.kfu.genMonsterData.nua.ToString();
		this.GenCountRemain.GetComponent<TextMeshProUGUI>().text = MenuDataManager.kfu.genMonsterData.gen_count_remain.ToString();
		this.eyn();
	}

	// Token: 0x06003008 RID: 12296 RVA: 0x0017AADB File Offset: 0x00178CDB
	public void eei(int index)
	{
		MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[index] = a.wfu();
		this.eyq();
	}

	// Token: 0x06003009 RID: 12297 RVA: 0x0017AB00 File Offset: 0x00178D00
	public void cvb()
	{
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			TownMng.kli.dbe(a.wfv(), int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo), a.wfw());
			MenuDataManager.kfu.genMonsterData.cku();
			this.eyl();
			this.eyc();
			this.eyb();
			this.btnLevelUp.GetComponent<InfoMouseEvent>().nym = true;
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wfx(), null), a.wfy(), null, 2654f);
	}

	// Token: 0x0600300A RID: 12298 RVA: 0x0017ABD4 File Offset: 0x00178DD4
	public void bpu()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wfz(), null), a.wga(), null, -60f);
			return;
		}
		TownMng.kli.czt(TownMng.kli.monsters);
	}

	// Token: 0x0600300B RID: 12299 RVA: 0x0017AC3C File Offset: 0x00178E3C
	public void bpj()
	{
		this.eyn();
		if (this.btnLevelUp.interactable)
		{
			UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().enm();
			return;
		}
		if (MainController.kfg.isDemo)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wgb(), null), a.wgc(), this.btnLevelUp.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.wgd(), null), a.wge(), this.btnLevelUp.transform.position);
	}

	// Token: 0x0600300C RID: 12300 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void eyg()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600300D RID: 12301 RVA: 0x0017AD00 File Offset: 0x00178F00
	public void dhh()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wgf(), null), a.wgg(), this.gen_manual.transform.position);
	}

	// Token: 0x0600300E RID: 12302 RVA: 0x0017AD50 File Offset: 0x00178F50
	public void eqt()
	{
		for (int i = 0; i < this.GenSlots.Length; i++)
		{
			if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] != a.wgh())
			{
				this.GenSlots[i].transform.Find(a.wgi()).Find(a.wgj()).gameObject.SetActive(true);
				Sprite sprite = Resources.Load<Sprite>(a.wgk() + MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i]);
				this.GenSlots[i].transform.Find(a.wgl()).Find(a.wgm()).GetComponent<Image>()
					.sprite = sprite;
				this.GenSlots[i].transform.Find(a.wgn()).Find(a.wgo()).GetComponent<Image>()
					.SetNativeSize();
				this.GenSlots[i].transform.Find(a.wgp()).Find(a.wgq()).GetComponent<RectTransform>()
					.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
				this.GenSlots[i].transform.Find(a.wgr()).gameObject.SetActive(true);
			}
			else
			{
				this.GenSlots[i].transform.Find(a.wgs()).Find(a.wgt()).gameObject.SetActive(false);
				this.GenSlots[i].transform.Find(a.wgu()).gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600300F RID: 12303 RVA: 0x0017AF18 File Offset: 0x00179118
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void RemoveMonsterFromSlot(int index)
	{
		MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[index] = a.s();
		this.eyq();
	}

	// Token: 0x06003010 RID: 12304 RVA: 0x0017899E File Offset: 0x00176B9E
	public void bch()
	{
		UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003011 RID: 12305 RVA: 0x00178B4C File Offset: 0x00176D4C
	public void msg()
	{
		UIController.oac.pnMonsterInfo.GetComponent<PnMonsterInfo>().eyu();
	}

	// Token: 0x06003012 RID: 12306 RVA: 0x0017AF3A File Offset: 0x0017913A
	public void evk(int index)
	{
		MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[index] = a.wgv();
		this.eyq();
	}

	// Token: 0x06003013 RID: 12307 RVA: 0x0017AF5C File Offset: 0x0017915C
	public void mpy()
	{
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.toggle_auto.isOn = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			return;
		}
		this.toggle_auto.isOn = false;
		this.btnLevelUp.gameObject.SetActive(true);
		this.slots.SetActive(false);
		this.gen_manual.SetActive(true);
	}

	// Token: 0x06003014 RID: 12308 RVA: 0x0017AFEC File Offset: 0x001791EC
	public void eym()
	{
		if ((long)int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo) <= TownMng.kli.nvo)
		{
			TownMng.kli.dbe(a.px(), int.Parse(kc.gbl()[MenuDataManager.kfu.genMonsterData.level].lvo), a.s());
			MenuDataManager.kfu.genMonsterData.cku();
			this.eyl();
			this.eyc();
			this.eyb();
			this.btnLevelUp.GetComponent<InfoMouseEvent>().nym = true;
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.es(), null, 0f);
	}

	// Token: 0x06003015 RID: 12309 RVA: 0x0017B0C0 File Offset: 0x001792C0
	public void hjs()
	{
		if (this.toggle_auto.isOn)
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = true;
			this.btnLevelUp.gameObject.SetActive(false);
			this.slots.SetActive(true);
			this.gen_manual.SetActive(false);
			this.eyq();
			this.eyk();
		}
		else
		{
			MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode = false;
			this.btnLevelUp.gameObject.SetActive(true);
			this.slots.SetActive(false);
			this.gen_manual.SetActive(true);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npd >= 1)
		{
			this.toggle_auto.interactable = true;
			return;
		}
		this.toggle_auto.interactable = false;
	}

	// Token: 0x06003016 RID: 12310 RVA: 0x0017B190 File Offset: 0x00179390
	public void eyq()
	{
		for (int i = 0; i < this.GenSlots.Length; i++)
		{
			if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] != a.s())
			{
				this.GenSlots[i].transform.Find(a.wgw()).Find(a.gy()).gameObject.SetActive(true);
				Sprite sprite = Resources.Load<Sprite>(a.wgx() + MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i]);
				this.GenSlots[i].transform.Find(a.wgw()).Find(a.gy()).GetComponent<Image>()
					.sprite = sprite;
				this.GenSlots[i].transform.Find(a.wgw()).Find(a.gy()).GetComponent<Image>()
					.SetNativeSize();
				this.GenSlots[i].transform.Find(a.wgw()).Find(a.gy()).GetComponent<RectTransform>()
					.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
				this.GenSlots[i].transform.Find(a.wgy()).gameObject.SetActive(true);
			}
			else
			{
				this.GenSlots[i].transform.Find(a.wgw()).Find(a.gy()).gameObject.SetActive(false);
				this.GenSlots[i].transform.Find(a.wgy()).gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06003017 RID: 12311 RVA: 0x0017B358 File Offset: 0x00179558
	public void cru(int index)
	{
		MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[index] = a.wgz();
		this.eyq();
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x0017B37C File Offset: 0x0017957C
	public void fqh()
	{
		foreach (object obj in this.Content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarMonsterPurchase>() != null)
			{
				transform.GetComponent<BarMonsterPurchase>().egb();
			}
		}
		if (MenuDataManager.kfu.genMonsterData.level >= kc.gbl().Count)
		{
			this.btnLevelUp.interactable = false;
			return;
		}
		this.btnLevelUp.interactable = true;
	}

	// Token: 0x06003019 RID: 12313 RVA: 0x0017899E File Offset: 0x00176B9E
	public void eyc()
	{
		UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600301B RID: 12315 RVA: 0x0017B41C File Offset: 0x0017961C
	public void eyp(string a)
	{
		if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.ContainsValue(a))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wha(), null), a.es(), null, 0f);
			return;
		}
		if (!MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.ContainsValue(a.s()))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.whb(), null), a.es(), null, 0f);
		}
		for (int i = 0; i < MenuDataManager.kfu.autoGenMonsterData.slot_monster_id.Count; i++)
		{
			if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] == a.s())
			{
				MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] = a;
				this.eyq();
				return;
			}
		}
	}

	// Token: 0x0600301C RID: 12316 RVA: 0x0017A5DB File Offset: 0x001787DB
	public void eye()
	{
		UIController.oac.pnMonsterInfo.GetComponent<PnMonsterInfo>().ClosePanel();
	}

	// Token: 0x0600301D RID: 12317 RVA: 0x0017B510 File Offset: 0x00179710
	public void lcm()
	{
		for (int i = 0; i < this.GenSlots.Length; i++)
		{
			if (MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i] != a.whc())
			{
				this.GenSlots[i].transform.Find(a.whd()).Find(a.whe()).gameObject.SetActive(true);
				Sprite sprite = Resources.Load<Sprite>(a.whf() + MenuDataManager.kfu.autoGenMonsterData.slot_monster_id[i]);
				this.GenSlots[i].transform.Find(a.whg()).Find(a.whh()).GetComponent<Image>()
					.sprite = sprite;
				this.GenSlots[i].transform.Find(a.whi()).Find(a.whj()).GetComponent<Image>()
					.SetNativeSize();
				this.GenSlots[i].transform.Find(a.whk()).Find(a.whl()).GetComponent<RectTransform>()
					.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
				this.GenSlots[i].transform.Find(a.whm()).gameObject.SetActive(true);
			}
			else
			{
				this.GenSlots[i].transform.Find(a.whn()).Find(a.who()).gameObject.SetActive(false);
				this.GenSlots[i].transform.Find(a.whp()).gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x0017899E File Offset: 0x00176B9E
	public void kuo()
	{
		UIController.oac.pnCostInfo.GetComponent<PnCostInfo>().ClosePanel();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600301F RID: 12319 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void dhy()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x04000DB4 RID: 3508
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isHold;

	// Token: 0x04000DB5 RID: 3509
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform Content;

	// Token: 0x04000DB6 RID: 3510
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Slider GenProgress;

	// Token: 0x04000DB7 RID: 3511
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject GenCountTotal;

	// Token: 0x04000DB8 RID: 3512
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject GenCountRemain;

	// Token: 0x04000DB9 RID: 3513
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btnLevelUp;

	// Token: 0x04000DBA RID: 3514
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggle_auto;

	// Token: 0x04000DBB RID: 3515
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject slots;

	// Token: 0x04000DBC RID: 3516
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gen_manual;

	// Token: 0x04000DBD RID: 3517
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_clear;

	// Token: 0x04000DBE RID: 3518
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_dif_up;

	// Token: 0x04000DBF RID: 3519
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_dif_down;

	// Token: 0x04000DC0 RID: 3520
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI txt_dif_level;

	// Token: 0x04000DC1 RID: 3521
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg_dif;

	// Token: 0x04000DC2 RID: 3522
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject[] GenSlots;

	// Token: 0x04000DC3 RID: 3523
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject debug_gen_add_btn;

	// Token: 0x04000DC4 RID: 3524
	private bool ljj;
}
