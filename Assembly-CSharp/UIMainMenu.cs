using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using DG.Tweening;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000257 RID: 599
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIMainMenu : MonoBehaviour
{
	// Token: 0x06003265 RID: 12901 RVA: 0x0018A830 File Offset: 0x00188A30
	public void feu(PointerEventData a)
	{
		if (this.lko > 0.15f)
		{
			float y = base.transform.parent.GetComponent<RectTransform>().anchoredPosition.y;
			PlayerPrefs.SetFloat(a.wtk(), y);
			PlayerPrefs.Save();
			this.lko = 0f;
		}
	}

	// Token: 0x06003266 RID: 12902 RVA: 0x0018A880 File Offset: 0x00188A80
	public void fef()
	{
		if (this.lko > 0.15f)
		{
			this.lko = 0f;
			return;
		}
		if (this.lkq)
		{
			gi.dto(base.gameObject, a.wtl());
			this.lkq = false;
			return;
		}
		if (this.isOpenPanel)
		{
			this.fen();
			return;
		}
		gi.dtp(base.gameObject, a.wtl());
		this.lkq = true;
		this.isOpenPanel = false;
		this.fdx();
	}

	// Token: 0x06003267 RID: 12903 RVA: 0x0018A8F9 File Offset: 0x00188AF9
	public void mtq()
	{
		if (this.isOpenPanel)
		{
			gi.dto(base.gameObject, a.wtm());
			this.isOpenPanel = false;
			this.fdx();
		}
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x0018A920 File Offset: 0x00188B20
	public void fea()
	{
		if (this.isOpenPanel)
		{
			this.feg();
			return;
		}
		gi.dtp(base.gameObject, a.el());
		this.isOpenPanel = true;
		this.feg();
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x0018A950 File Offset: 0x00188B50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.lkl = base.GetComponent<DOTweenAnimation>();
		this.monsterTab.onClick.AddListener(new UnityAction(this.fdz));
		this.CodexTab.onClick.AddListener(new UnityAction(this.feb));
		this.backBtn.onClick.AddListener(new UnityAction(this.fen));
		this.settingTab.onClick.AddListener(new UnityAction(this.fdy));
		this.guildTab.onClick.AddListener(new UnityAction(this.fea));
		this.decorateTab.onClick.AddListener(new UnityAction(this.fec));
		this.statsTab.onClick.AddListener(new UnityAction(this.fed));
		this.btn_mainMenuHide.onClick.AddListener(new UnityAction(this.fef));
		this.btn_wishlist.onClick.AddListener(new UnityAction(this.fes));
		this.inventoryTab.onClick.AddListener(new UnityAction(this.fee));
		this.lkm = base.GetComponent<RectTransform>();
		this.lkn = MainController.kfg.canvas;
		EventTrigger eventTrigger = this.btn_mainMenuHide.gameObject.GetComponent<EventTrigger>();
		if (eventTrigger == null)
		{
			eventTrigger = this.btn_mainMenuHide.gameObject.AddComponent<EventTrigger>();
		}
		EventTrigger.Entry entry = new EventTrigger.Entry();
		entry.eventID = EventTriggerType.PointerDown;
		entry.callback.AddListener(new UnityAction<BaseEventData>(this.fev));
		eventTrigger.triggers.Add(entry);
		EventTrigger.Entry entry2 = new EventTrigger.Entry();
		entry2.eventID = EventTriggerType.Drag;
		entry2.callback.AddListener(new UnityAction<BaseEventData>(this.few));
		eventTrigger.triggers.Add(entry2);
		EventTrigger.Entry entry3 = new EventTrigger.Entry();
		entry3.eventID = EventTriggerType.PointerUp;
		entry3.callback.AddListener(new UnityAction<BaseEventData>(this.fex));
		eventTrigger.triggers.Add(entry3);
		this.feq();
	}

	// Token: 0x0600326A RID: 12906 RVA: 0x0018AB60 File Offset: 0x00188D60
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.lko += Time.deltaTime;
		if (TownMng.kli.altarController.altarUnit.level >= 3)
		{
			this.heroManagerTab.gameObject.SetActive(true);
			return;
		}
		this.heroManagerTab.gameObject.SetActive(false);
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x0018ABB9 File Offset: 0x00188DB9
	public void fec()
	{
		if (this.isOpenPanel)
		{
			this.fem();
			return;
		}
		gi.dtp(base.gameObject, a.el());
		this.isOpenPanel = true;
		this.fem();
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x0018ABE8 File Offset: 0x00188DE8
	public void bql()
	{
		if (this.lkp == UIMainMenu.ik.Monster)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnMonster.SetActive(true);
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wtn(), this.t_title);
		this.lkp = UIMainMenu.ik.Monster;
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x0018AC48 File Offset: 0x00188E48
	private void feq()
	{
		if (PlayerPrefs.HasKey(a.wtk()))
		{
			float @float = PlayerPrefs.GetFloat(a.wtk());
			Vector2 anchoredPosition = base.transform.parent.GetComponent<RectTransform>().anchoredPosition;
			anchoredPosition.y = @float;
			if (anchoredPosition.y < 150f)
			{
				anchoredPosition.y = 150f;
			}
			if (this.lkn != null && anchoredPosition.y > this.lkn.GetComponent<RectTransform>().rect.height)
			{
				anchoredPosition.y = this.lkn.GetComponent<RectTransform>().rect.height;
			}
			base.transform.parent.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x0600326E RID: 12910 RVA: 0x0018AD0C File Offset: 0x00188F0C
	public void dqu()
	{
		if (UIController.oac.pnDecorate.GetComponent<PnDecorate>() != null)
		{
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().ClosePanel();
		}
		else
		{
			UIController.oac.pnDecorate.SetActive(false);
		}
		UIController.oac.pnMonster.SetActive(false);
		UIController.oac.pnCodex.SetActive(false);
		UIController.oac.pnSetting.SetActive(false);
		UIController.oac.pnGuild.SetActive(false);
		UIController.oac.pnStats.SetActive(false);
		UIController.oac.pnInventory.SetActive(false);
		this.lkp = UIMainMenu.ik.None;
	}

	// Token: 0x0600326F RID: 12911 RVA: 0x0018ADC0 File Offset: 0x00188FC0
	public void feh()
	{
		if (this.lkp == UIMainMenu.ik.Setting)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnSetting.GetComponent<PnSetting>().fan();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wto(), this.t_title);
		this.lkp = UIMainMenu.ik.Setting;
	}

	// Token: 0x06003270 RID: 12912 RVA: 0x0018AE24 File Offset: 0x00189024
	public void fet(PointerEventData a)
	{
		Vector2 vector;
		if (this.lko > 0.15f && RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lkn.transform as RectTransform, a.position, a.pressEventCamera, out vector))
		{
			Vector2 anchoredPosition = base.transform.parent.GetComponent<RectTransform>().anchoredPosition;
			anchoredPosition.y = vector.y + this.lkn.GetComponent<RectTransform>().rect.height / 2f + 130f;
			if (anchoredPosition.y < 150f)
			{
				anchoredPosition.y = 150f;
			}
			if (anchoredPosition.y > this.lkn.GetComponent<RectTransform>().rect.height)
			{
				anchoredPosition.y = this.lkn.GetComponent<RectTransform>().rect.height;
			}
			base.transform.parent.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06003271 RID: 12913 RVA: 0x0018AF20 File Offset: 0x00189120
	public void fek()
	{
		if (this.lkp == UIMainMenu.ik.Codex)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnCodex.GetComponent<PnCodex>().ena();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wtp(), this.t_title);
		this.lkp = UIMainMenu.ik.Codex;
	}

	// Token: 0x06003272 RID: 12914 RVA: 0x0018AF82 File Offset: 0x00189182
	[CompilerGenerated]
	private void kqt(BaseEventData a)
	{
		this.fet((PointerEventData)a);
	}

	// Token: 0x06003273 RID: 12915 RVA: 0x0018AF90 File Offset: 0x00189190
	public void hxt()
	{
		if (this.lkp == UIMainMenu.ik.Monster)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnMonster.SetActive(true);
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wtq(), this.t_title);
		this.lkp = UIMainMenu.ik.Monster;
	}

	// Token: 0x06003274 RID: 12916 RVA: 0x0018AFF0 File Offset: 0x001891F0
	private void hxb()
	{
		this.lko += Time.deltaTime;
		if (TownMng.kli.altarController.altarUnit.level >= 3)
		{
			this.heroManagerTab.gameObject.SetActive(true);
			return;
		}
		this.heroManagerTab.gameObject.SetActive(false);
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x0018B04C File Offset: 0x0018924C
	public void cnj()
	{
		if (this.lkp == UIMainMenu.ik.Decorate)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eoe();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wtr(), this.t_title);
		this.lkp = UIMainMenu.ik.Decorate;
	}

	// Token: 0x06003276 RID: 12918 RVA: 0x0018B0B0 File Offset: 0x001892B0
	public void fmk()
	{
		if (this.lkp == UIMainMenu.ik.Decorate)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eoe();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wts(), this.t_title);
		this.lkp = UIMainMenu.ik.Decorate;
	}

	// Token: 0x06003277 RID: 12919 RVA: 0x0018B114 File Offset: 0x00189314
	public void fdz()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cph(a.gy());
		}
		if (this.isOpenPanel)
		{
			this.fej();
			return;
		}
		gi.dtp(base.gameObject, a.el());
		this.isOpenPanel = true;
		this.fej();
	}

	// Token: 0x06003278 RID: 12920 RVA: 0x0018B16C File Offset: 0x0018936C
	public void fdx()
	{
		if (UIController.oac.pnDecorate.GetComponent<PnDecorate>() != null)
		{
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().ClosePanel();
		}
		else
		{
			UIController.oac.pnDecorate.SetActive(false);
		}
		UIController.oac.pnMonster.SetActive(false);
		UIController.oac.pnCodex.SetActive(false);
		UIController.oac.pnSetting.SetActive(false);
		UIController.oac.pnGuild.SetActive(false);
		UIController.oac.pnStats.SetActive(false);
		UIController.oac.pnInventory.SetActive(false);
		this.lkp = UIMainMenu.ik.None;
	}

	// Token: 0x06003279 RID: 12921 RVA: 0x0018B220 File Offset: 0x00189420
	public void fej()
	{
		if (this.lkp == UIMainMenu.ik.Monster)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnMonster.SetActive(true);
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wtt(), this.t_title);
		this.lkp = UIMainMenu.ik.Monster;
	}

	// Token: 0x0600327A RID: 12922 RVA: 0x0018B27E File Offset: 0x0018947E
	public void col()
	{
		global::UnityEngine.Object.Destroy(this.summon_num.GetComponent<SummomNum>().fx_mouse_follow_obj);
		this.summon_num.SetActive(false);
	}

	// Token: 0x0600327B RID: 12923 RVA: 0x0018B2A1 File Offset: 0x001894A1
	public void fee()
	{
		if (this.isOpenPanel)
		{
			this.fei();
			return;
		}
		gi.dtp(base.gameObject, a.el());
		this.isOpenPanel = true;
		this.fei();
	}

	// Token: 0x0600327C RID: 12924 RVA: 0x0018B2D0 File Offset: 0x001894D0
	public void es()
	{
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cph(a.wtu());
		}
		if (this.isOpenPanel)
		{
			this.fej();
			return;
		}
		gi.dtp(base.gameObject, a.wtv());
		this.isOpenPanel = true;
		this.fej();
	}

	// Token: 0x0600327D RID: 12925 RVA: 0x0018B325 File Offset: 0x00189525
	[CompilerGenerated]
	private void fex(BaseEventData a)
	{
		this.feu((PointerEventData)a);
	}

	// Token: 0x0600327E RID: 12926 RVA: 0x0018B333 File Offset: 0x00189533
	public void fed()
	{
		if (this.isOpenPanel)
		{
			this.fel();
			return;
		}
		gi.dtp(base.gameObject, a.el());
		this.isOpenPanel = true;
		this.fel();
	}

	// Token: 0x0600327F RID: 12927 RVA: 0x0018B361 File Offset: 0x00189561
	public void cec()
	{
		if (this.isOpenPanel)
		{
			this.feg();
			return;
		}
		gi.dtp(base.gameObject, a.wtw());
		this.isOpenPanel = true;
		this.feg();
	}

	// Token: 0x06003280 RID: 12928 RVA: 0x0018B38F File Offset: 0x0018958F
	[CompilerGenerated]
	private void fev(BaseEventData a)
	{
		this.fer((PointerEventData)a);
	}

	// Token: 0x06003281 RID: 12929 RVA: 0x0018B39D File Offset: 0x0018959D
	public void jyq()
	{
		if (this.isOpenPanel)
		{
			this.fei();
			return;
		}
		gi.dtp(base.gameObject, a.wtx());
		this.isOpenPanel = true;
		this.fei();
	}

	// Token: 0x06003282 RID: 12930 RVA: 0x0018B3CC File Offset: 0x001895CC
	public void ejk()
	{
		if (UIController.oac.pnDecorate.GetComponent<PnDecorate>() != null)
		{
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().ClosePanel();
		}
		else
		{
			UIController.oac.pnDecorate.SetActive(false);
		}
		UIController.oac.pnMonster.SetActive(false);
		UIController.oac.pnCodex.SetActive(false);
		UIController.oac.pnSetting.SetActive(false);
		UIController.oac.pnGuild.SetActive(false);
		UIController.oac.pnStats.SetActive(false);
		UIController.oac.pnInventory.SetActive(false);
		this.lkp = UIMainMenu.ik.None;
	}

	// Token: 0x06003284 RID: 12932 RVA: 0x0018B47D File Offset: 0x0018967D
	public void feb()
	{
		if (this.isOpenPanel)
		{
			this.fek();
			return;
		}
		gi.dtp(base.gameObject, a.el());
		this.isOpenPanel = true;
		this.fek();
	}

	// Token: 0x06003285 RID: 12933 RVA: 0x0018B4AB File Offset: 0x001896AB
	public void neb()
	{
		this.summon_num.SetActive(true);
		this.summon_num.GetComponent<SummomNum>().va(MenuDataManager.kfu.genMonsterData.gen_count_remain);
	}

	// Token: 0x06003286 RID: 12934 RVA: 0x0018B4D8 File Offset: 0x001896D8
	public void cox(PointerEventData a)
	{
		if (this.lko > 4117f)
		{
			float y = base.transform.parent.GetComponent<RectTransform>().anchoredPosition.y;
			PlayerPrefs.SetFloat(a.wty(), y);
			PlayerPrefs.Save();
			this.lko = 2390f;
		}
	}

	// Token: 0x06003287 RID: 12935 RVA: 0x0018B528 File Offset: 0x00189728
	public void gs()
	{
		if (this.isOpenPanel)
		{
			this.feh();
			return;
		}
		gi.dtp(base.gameObject, a.wtz());
		this.isOpenPanel = true;
		this.feh();
	}

	// Token: 0x06003288 RID: 12936 RVA: 0x0018B27E File Offset: 0x0018947E
	public void fep()
	{
		global::UnityEngine.Object.Destroy(this.summon_num.GetComponent<SummomNum>().fx_mouse_follow_obj);
		this.summon_num.SetActive(false);
	}

	// Token: 0x06003289 RID: 12937 RVA: 0x0018B27E File Offset: 0x0018947E
	public void icf()
	{
		global::UnityEngine.Object.Destroy(this.summon_num.GetComponent<SummomNum>().fx_mouse_follow_obj);
		this.summon_num.SetActive(false);
	}

	// Token: 0x0600328A RID: 12938 RVA: 0x0018B556 File Offset: 0x00189756
	public void fdy()
	{
		if (this.isOpenPanel)
		{
			this.feh();
			return;
		}
		gi.dtp(base.gameObject, a.el());
		this.isOpenPanel = true;
		this.feh();
	}

	// Token: 0x0600328B RID: 12939 RVA: 0x0018B584 File Offset: 0x00189784
	public void hct()
	{
		if (this.isOpenPanel)
		{
			this.fem();
			return;
		}
		gi.dtp(base.gameObject, a.wua());
		this.isOpenPanel = true;
		this.fem();
	}

	// Token: 0x0600328C RID: 12940 RVA: 0x0018AF82 File Offset: 0x00189182
	[CompilerGenerated]
	private void kwn(BaseEventData a)
	{
		this.fet((PointerEventData)a);
	}

	// Token: 0x0600328D RID: 12941 RVA: 0x0018B325 File Offset: 0x00189525
	[CompilerGenerated]
	private void him(BaseEventData a)
	{
		this.feu((PointerEventData)a);
	}

	// Token: 0x0600328E RID: 12942 RVA: 0x0018B5B4 File Offset: 0x001897B4
	public void hi()
	{
		if (UIController.oac.pnDecorate.GetComponent<PnDecorate>() != null)
		{
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().ClosePanel();
		}
		else
		{
			UIController.oac.pnDecorate.SetActive(false);
		}
		UIController.oac.pnMonster.SetActive(false);
		UIController.oac.pnCodex.SetActive(false);
		UIController.oac.pnSetting.SetActive(false);
		UIController.oac.pnGuild.SetActive(false);
		UIController.oac.pnStats.SetActive(false);
		UIController.oac.pnInventory.SetActive(false);
		this.lkp = UIMainMenu.ik.None;
	}

	// Token: 0x0600328F RID: 12943 RVA: 0x0018AF82 File Offset: 0x00189182
	[CompilerGenerated]
	private void few(BaseEventData a)
	{
		this.fet((PointerEventData)a);
	}

	// Token: 0x06003290 RID: 12944 RVA: 0x0018B665 File Offset: 0x00189865
	public void mym(PointerEventData a)
	{
		this.lko = 5341f;
	}

	// Token: 0x06003291 RID: 12945 RVA: 0x0018B674 File Offset: 0x00189874
	public void feg()
	{
		if (this.lkp == UIMainMenu.ik.Guild)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnGuild.GetComponent<PnGuild>().esj();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wub(), this.t_title);
		this.lkp = UIMainMenu.ik.Guild;
	}

	// Token: 0x06003292 RID: 12946 RVA: 0x0018B6D6 File Offset: 0x001898D6
	public void lio()
	{
		if (this.isOpenPanel)
		{
			this.feh();
			return;
		}
		gi.dtp(base.gameObject, a.wuc());
		this.isOpenPanel = true;
		this.feh();
	}

	// Token: 0x06003293 RID: 12947 RVA: 0x0018B4AB File Offset: 0x001896AB
	public void kfv()
	{
		this.summon_num.SetActive(true);
		this.summon_num.GetComponent<SummomNum>().va(MenuDataManager.kfu.genMonsterData.gen_count_remain);
	}

	// Token: 0x06003294 RID: 12948 RVA: 0x0018B704 File Offset: 0x00189904
	public void fde()
	{
		if (this.isOpenPanel)
		{
			this.fei();
			return;
		}
		gi.dtp(base.gameObject, a.wud());
		this.isOpenPanel = true;
		this.fei();
	}

	// Token: 0x06003295 RID: 12949 RVA: 0x0018B732 File Offset: 0x00189932
	public void fer(PointerEventData a)
	{
		this.lko = 0f;
	}

	// Token: 0x06003296 RID: 12950 RVA: 0x0018B740 File Offset: 0x00189940
	public void nzn()
	{
		if (UIController.oac.pnDecorate.GetComponent<PnDecorate>() != null)
		{
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().ClosePanel();
		}
		else
		{
			UIController.oac.pnDecorate.SetActive(false);
		}
		UIController.oac.pnMonster.SetActive(false);
		UIController.oac.pnCodex.SetActive(false);
		UIController.oac.pnSetting.SetActive(false);
		UIController.oac.pnGuild.SetActive(false);
		UIController.oac.pnStats.SetActive(false);
		UIController.oac.pnInventory.SetActive(false);
		this.lkp = UIMainMenu.ik.None;
	}

	// Token: 0x06003297 RID: 12951 RVA: 0x0018AF82 File Offset: 0x00189182
	[CompilerGenerated]
	private void onr(BaseEventData a)
	{
		this.fet((PointerEventData)a);
	}

	// Token: 0x06003298 RID: 12952 RVA: 0x0018B7F1 File Offset: 0x001899F1
	public void fdu()
	{
		if (this.isOpenPanel)
		{
			this.fem();
			return;
		}
		gi.dtp(base.gameObject, a.wue());
		this.isOpenPanel = true;
		this.fem();
	}

	// Token: 0x06003299 RID: 12953 RVA: 0x0018B820 File Offset: 0x00189A20
	public void mgv()
	{
		if (this.lkp == UIMainMenu.ik.Inventory)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnInventory.GetComponent<PnInventory>().ewu();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wuf(), this.t_title);
		this.lkp = UIMainMenu.ik.Inventory;
	}

	// Token: 0x0600329A RID: 12954 RVA: 0x0018B882 File Offset: 0x00189A82
	public void che()
	{
		if (this.isOpenPanel)
		{
			this.fei();
			return;
		}
		gi.dtp(base.gameObject, a.wug());
		this.isOpenPanel = true;
		this.fei();
	}

	// Token: 0x0600329B RID: 12955 RVA: 0x0018B8B0 File Offset: 0x00189AB0
	public void hih()
	{
		if (this.lkp == UIMainMenu.ik.Monster)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnMonster.SetActive(true);
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wuh(), this.t_title);
		this.lkp = UIMainMenu.ik.Monster;
	}

	// Token: 0x0600329C RID: 12956 RVA: 0x0018B90E File Offset: 0x00189B0E
	public void mpv()
	{
		if (this.isOpenPanel)
		{
			this.feh();
			return;
		}
		gi.dtp(base.gameObject, a.wui());
		this.isOpenPanel = true;
		this.feh();
	}

	// Token: 0x0600329D RID: 12957 RVA: 0x0018B93C File Offset: 0x00189B3C
	public void fei()
	{
		if (this.lkp == UIMainMenu.ik.Inventory)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnInventory.GetComponent<PnInventory>().ewu();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wuj(), this.t_title);
		this.lkp = UIMainMenu.ik.Inventory;
	}

	// Token: 0x0600329E RID: 12958 RVA: 0x0018B99E File Offset: 0x00189B9E
	public void ekx()
	{
		if (this.isOpenPanel)
		{
			this.fek();
			return;
		}
		gi.dtp(base.gameObject, a.wuk());
		this.isOpenPanel = true;
		this.fek();
	}

	// Token: 0x0600329F RID: 12959 RVA: 0x0018B9CC File Offset: 0x00189BCC
	public void fes()
	{
		Application.OpenURL(a.wul());
	}

	// Token: 0x060032A0 RID: 12960 RVA: 0x0018B9D8 File Offset: 0x00189BD8
	public void bli()
	{
		if (this.lkp == UIMainMenu.ik.Stats)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnStats.GetComponent<PnStats>().fbc();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wum(), this.t_title);
		this.lkp = UIMainMenu.ik.Stats;
	}

	// Token: 0x060032A1 RID: 12961 RVA: 0x0018B27E File Offset: 0x0018947E
	public void hwd()
	{
		global::UnityEngine.Object.Destroy(this.summon_num.GetComponent<SummomNum>().fx_mouse_follow_obj);
		this.summon_num.SetActive(false);
	}

	// Token: 0x060032A2 RID: 12962 RVA: 0x0018B4AB File Offset: 0x001896AB
	public void feo()
	{
		this.summon_num.SetActive(true);
		this.summon_num.GetComponent<SummomNum>().va(MenuDataManager.kfu.genMonsterData.gen_count_remain);
	}

	// Token: 0x060032A3 RID: 12963 RVA: 0x0018BA3C File Offset: 0x00189C3C
	public void fel()
	{
		if (this.lkp == UIMainMenu.ik.Stats)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnStats.GetComponent<PnStats>().fbc();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wun(), this.t_title);
		this.lkp = UIMainMenu.ik.Stats;
	}

	// Token: 0x060032A4 RID: 12964 RVA: 0x0018BAA0 File Offset: 0x00189CA0
	public void fem()
	{
		if (this.lkp == UIMainMenu.ik.Decorate)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnDecorate.GetComponent<PnDecorate>().eoe();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wuo(), this.t_title);
		this.lkp = UIMainMenu.ik.Decorate;
	}

	// Token: 0x060032A5 RID: 12965 RVA: 0x0018BB02 File Offset: 0x00189D02
	public void nwq()
	{
		if (this.isOpenPanel)
		{
			gi.dto(base.gameObject, a.wup());
			this.isOpenPanel = false;
			this.fdx();
		}
	}

	// Token: 0x060032A6 RID: 12966 RVA: 0x0018BB29 File Offset: 0x00189D29
	public void koz()
	{
		if (this.isOpenPanel)
		{
			this.fek();
			return;
		}
		gi.dtp(base.gameObject, a.wuq());
		this.isOpenPanel = true;
		this.fek();
	}

	// Token: 0x060032A7 RID: 12967 RVA: 0x0018BB58 File Offset: 0x00189D58
	public void fni()
	{
		if (this.lkp == UIMainMenu.ik.Guild)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnGuild.GetComponent<PnGuild>().esj();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wur(), this.t_title);
		this.lkp = UIMainMenu.ik.Guild;
	}

	// Token: 0x060032A8 RID: 12968 RVA: 0x0018BBBC File Offset: 0x00189DBC
	public void kdl()
	{
		if (this.lkp == UIMainMenu.ik.Inventory)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnInventory.GetComponent<PnInventory>().ewu();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wus(), this.t_title);
		this.lkp = UIMainMenu.ik.Inventory;
	}

	// Token: 0x060032A9 RID: 12969 RVA: 0x0018B27E File Offset: 0x0018947E
	public void epv()
	{
		global::UnityEngine.Object.Destroy(this.summon_num.GetComponent<SummomNum>().fx_mouse_follow_obj);
		this.summon_num.SetActive(false);
	}

	// Token: 0x060032AA RID: 12970 RVA: 0x0018BC20 File Offset: 0x00189E20
	private void huq()
	{
		this.lko += Time.deltaTime;
		if (TownMng.kli.altarController.altarUnit.level >= 3)
		{
			this.heroManagerTab.gameObject.SetActive(true);
			return;
		}
		this.heroManagerTab.gameObject.SetActive(false);
	}

	// Token: 0x060032AB RID: 12971 RVA: 0x0018BC7C File Offset: 0x00189E7C
	private void msf()
	{
		this.lkl = base.GetComponent<DOTweenAnimation>();
		this.monsterTab.onClick.AddListener(new UnityAction(this.fdz));
		this.CodexTab.onClick.AddListener(new UnityAction(this.feb));
		this.backBtn.onClick.AddListener(new UnityAction(this.fen));
		this.settingTab.onClick.AddListener(new UnityAction(this.fdy));
		this.guildTab.onClick.AddListener(new UnityAction(this.fea));
		this.decorateTab.onClick.AddListener(new UnityAction(this.fec));
		this.statsTab.onClick.AddListener(new UnityAction(this.fed));
		this.btn_mainMenuHide.onClick.AddListener(new UnityAction(this.fef));
		this.btn_wishlist.onClick.AddListener(new UnityAction(this.fes));
		this.inventoryTab.onClick.AddListener(new UnityAction(this.fee));
		this.lkm = base.GetComponent<RectTransform>();
		this.lkn = MainController.kfg.canvas;
		EventTrigger eventTrigger = this.btn_mainMenuHide.gameObject.GetComponent<EventTrigger>();
		if (eventTrigger == null)
		{
			eventTrigger = this.btn_mainMenuHide.gameObject.AddComponent<EventTrigger>();
		}
		EventTrigger.Entry entry = new EventTrigger.Entry();
		entry.eventID = EventTriggerType.PointerDown;
		entry.callback.AddListener(new UnityAction<BaseEventData>(this.fev));
		eventTrigger.triggers.Add(entry);
		EventTrigger.Entry entry2 = new EventTrigger.Entry();
		entry2.eventID = EventTriggerType.Drag;
		entry2.callback.AddListener(new UnityAction<BaseEventData>(this.few));
		eventTrigger.triggers.Add(entry2);
		EventTrigger.Entry entry3 = new EventTrigger.Entry();
		entry3.eventID = EventTriggerType.PointerUp;
		entry3.callback.AddListener(new UnityAction<BaseEventData>(this.fex));
		eventTrigger.triggers.Add(entry3);
		this.feq();
	}

	// Token: 0x060032AC RID: 12972 RVA: 0x0018BE8A File Offset: 0x0018A08A
	public void fen()
	{
		if (this.isOpenPanel)
		{
			gi.dto(base.gameObject, a.el());
			this.isOpenPanel = false;
			this.fdx();
		}
	}

	// Token: 0x060032AD RID: 12973 RVA: 0x0018BEB1 File Offset: 0x0018A0B1
	public void jut()
	{
		if (this.isOpenPanel)
		{
			this.fem();
			return;
		}
		gi.dtp(base.gameObject, a.wut());
		this.isOpenPanel = true;
		this.fem();
	}

	// Token: 0x060032AE RID: 12974 RVA: 0x0018BEE0 File Offset: 0x0018A0E0
	public void lnk()
	{
		if (this.lkp == UIMainMenu.ik.Codex)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnCodex.GetComponent<PnCodex>().ena();
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wuu(), this.t_title);
		this.lkp = UIMainMenu.ik.Codex;
	}

	// Token: 0x060032AF RID: 12975 RVA: 0x0018BF42 File Offset: 0x0018A142
	public void qq()
	{
		if (this.isOpenPanel)
		{
			this.feh();
			return;
		}
		gi.dtp(base.gameObject, a.wuv());
		this.isOpenPanel = true;
		this.feh();
	}

	// Token: 0x060032B0 RID: 12976 RVA: 0x0018BF70 File Offset: 0x0018A170
	public void hty()
	{
		if (this.isOpenPanel)
		{
			this.fel();
			return;
		}
		gi.dtp(base.gameObject, a.wuw());
		this.isOpenPanel = true;
		this.fel();
	}

	// Token: 0x060032B1 RID: 12977 RVA: 0x0018BFA0 File Offset: 0x0018A1A0
	private void fcl()
	{
		this.lko += Time.deltaTime;
		if (TownMng.kli.altarController.altarUnit.level >= 3)
		{
			this.heroManagerTab.gameObject.SetActive(true);
			return;
		}
		this.heroManagerTab.gameObject.SetActive(false);
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x0018BFFC File Offset: 0x0018A1FC
	public void nub()
	{
		if (this.lko > 8282f)
		{
			this.lko = 405f;
			return;
		}
		if (this.lkq)
		{
			gi.dto(base.gameObject, a.wuy());
			this.lkq = false;
			return;
		}
		if (this.isOpenPanel)
		{
			this.fen();
			return;
		}
		gi.dtp(base.gameObject, a.wux());
		this.lkq = true;
		this.isOpenPanel = false;
		this.fdx();
	}

	// Token: 0x060032B3 RID: 12979 RVA: 0x0018C075 File Offset: 0x0018A275
	public void esa(PointerEventData a)
	{
		this.lko = 1357f;
	}

	// Token: 0x060032B4 RID: 12980 RVA: 0x0018B38F File Offset: 0x0018958F
	[CompilerGenerated]
	private void wb(BaseEventData a)
	{
		this.fer((PointerEventData)a);
	}

	// Token: 0x060032B5 RID: 12981 RVA: 0x0018C084 File Offset: 0x0018A284
	public void nmx()
	{
		if (this.lkp == UIMainMenu.ik.Monster)
		{
			return;
		}
		this.fdx();
		UIController.oac.pnMonster.SetActive(true);
		this.t_title.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhi(a.wuz(), this.t_title);
		this.lkp = UIMainMenu.ik.Monster;
	}

	// Token: 0x060032B6 RID: 12982 RVA: 0x0018C0E2 File Offset: 0x0018A2E2
	public void ika()
	{
		if (this.isOpenPanel)
		{
			this.fel();
			return;
		}
		gi.dtp(base.gameObject, a.wva());
		this.isOpenPanel = true;
		this.fel();
	}

	// Token: 0x060032B7 RID: 12983 RVA: 0x0018B325 File Offset: 0x00189525
	[CompilerGenerated]
	private void ejg(BaseEventData a)
	{
		this.feu((PointerEventData)a);
	}

	// Token: 0x04000EAC RID: 3756
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button monsterTab;

	// Token: 0x04000EAD RID: 3757
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject monster_red_point;

	// Token: 0x04000EAE RID: 3758
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button CodexTab;

	// Token: 0x04000EAF RID: 3759
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button settingTab;

	// Token: 0x04000EB0 RID: 3760
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button backBtn;

	// Token: 0x04000EB1 RID: 3761
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button guildTab;

	// Token: 0x04000EB2 RID: 3762
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button statsTab;

	// Token: 0x04000EB3 RID: 3763
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button decorateTab;

	// Token: 0x04000EB4 RID: 3764
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button inventoryTab;

	// Token: 0x04000EB5 RID: 3765
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button heroManagerTab;

	// Token: 0x04000EB6 RID: 3766
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject decorate_red_point;

	// Token: 0x04000EB7 RID: 3767
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_mainMenuHide;

	// Token: 0x04000EB8 RID: 3768
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject summon_num;

	// Token: 0x04000EB9 RID: 3769
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_title;

	// Token: 0x04000EBA RID: 3770
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_wishlist;

	// Token: 0x04000EBB RID: 3771
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isOpenPanel;

	// Token: 0x04000EBC RID: 3772
	private DOTweenAnimation lkl;

	// Token: 0x04000EBD RID: 3773
	private RectTransform lkm;

	// Token: 0x04000EBE RID: 3774
	private Canvas lkn;

	// Token: 0x04000EBF RID: 3775
	private float lko;

	// Token: 0x04000EC0 RID: 3776
	private UIMainMenu.ik lkp;

	// Token: 0x04000EC1 RID: 3777
	private bool lkq;

	// Token: 0x02000258 RID: 600
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum ik
	{
		// Token: 0x04000EC3 RID: 3779
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		None,
		// Token: 0x04000EC4 RID: 3780
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Monster,
		// Token: 0x04000EC5 RID: 3781
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Codex,
		// Token: 0x04000EC6 RID: 3782
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Setting,
		// Token: 0x04000EC7 RID: 3783
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Guild,
		// Token: 0x04000EC8 RID: 3784
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Stats,
		// Token: 0x04000EC9 RID: 3785
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Decorate,
		// Token: 0x04000ECA RID: 3786
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Inventory
	}
}
