using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001E6 RID: 486
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnActivityEvent : MonoBehaviour
{
	// Token: 0x06002793 RID: 10131 RVA: 0x0013DF06 File Offset: 0x0013C106
	private void ege()
	{
		MainController.kfg.activityEventManager.bzr(this.nyd);
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x06002794 RID: 10132 RVA: 0x0013DF1D File Offset: 0x0013C11D
	public string nyd
	{
		get
		{
			return ix.flx(this.ActivityEventId).lob;
		}
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x0012E825 File Offset: 0x0012CA25
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnMouseExit()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002796 RID: 10134 RVA: 0x0013DF1D File Offset: 0x0013C11D
	public string mbp()
	{
		return ix.flx(this.ActivityEventId).lob;
	}

	// Token: 0x06002797 RID: 10135 RVA: 0x0013DF30 File Offset: 0x0013C130
	private void ipg()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tyo(), null), a.typ(), null, 6482f);
			return;
		}
		if (MainController.kfg.activityEventManager.eventDict[this.nyd].summoning)
		{
			return;
		}
		MainController.kfg.activityEventManager.bzq(this.nyd);
		this.btn_img.color = new Color(-656f, 9700f, -5335f, 4056f);
		this.text_name.gameObject.SetActive(true);
		TownMng.kli.townData.cvm();
		SteamAchievementMng.Instance.dnf(this.nyd);
	}

	// Token: 0x06002798 RID: 10136 RVA: 0x0013DF06 File Offset: 0x0013C106
	private void bib()
	{
		MainController.kfg.activityEventManager.bzr(this.nyd);
	}

	// Token: 0x06002799 RID: 10137 RVA: 0x0013E010 File Offset: 0x0013C210
	private void lcw()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(ix.flx(this.ActivityEventId).lom, null), a.tyq(), base.transform.position + new Vector3(7973f, 7535f, 6168f));
		MainController.kfg.activityEventManager.eventDict[this.nyd].isNew = false;
		this.mark.SetActive(false);
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x0013E0A8 File Offset: 0x0013C2A8
	private void jgg()
	{
		this.egf();
	}

	// Token: 0x0600279B RID: 10139 RVA: 0x0013E0B0 File Offset: 0x0013C2B0
	private void mps()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug.SetActive(true);
			return;
		}
		this.btn_debug.SetActive(false);
	}

	// Token: 0x0600279C RID: 10140 RVA: 0x0013E0E4 File Offset: 0x0013C2E4
	private void iya()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
		this.btn_debug.GetComponent<Button>().onClick.AddListener(new UnityAction(this.ege));
	}

	// Token: 0x0600279D RID: 10141 RVA: 0x0013E164 File Offset: 0x0013C364
	private void kjj()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
		this.btn_debug.GetComponent<Button>().onClick.AddListener(new UnityAction(this.ege));
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x0013E1E4 File Offset: 0x0013C3E4
	private void dpt()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
		this.btn_debug.GetComponent<Button>().onClick.AddListener(new UnityAction(this.ege));
	}

	// Token: 0x0600279F RID: 10143 RVA: 0x0013DF1D File Offset: 0x0013C11D
	public string jqc()
	{
		return ix.flx(this.ActivityEventId).lob;
	}

	// Token: 0x060027A0 RID: 10144 RVA: 0x0013E0B0 File Offset: 0x0013C2B0
	private void egf()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug.SetActive(true);
			return;
		}
		this.btn_debug.SetActive(false);
	}

	// Token: 0x060027A1 RID: 10145 RVA: 0x0013E0A8 File Offset: 0x0013C2A8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.egf();
	}

	// Token: 0x060027A2 RID: 10146 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void clx()
	{
	}

	// Token: 0x060027A3 RID: 10147 RVA: 0x0013E264 File Offset: 0x0013C464
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnMouseEnter()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(ix.flx(this.ActivityEventId).lom, null), a.s(), base.transform.position + new Vector3(0f, 10f, 0f));
		MainController.kfg.activityEventManager.eventDict[this.nyd].isNew = false;
		this.mark.SetActive(false);
	}

	// Token: 0x060027A4 RID: 10148 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	// Token: 0x060027A5 RID: 10149 RVA: 0x0013E2FC File Offset: 0x0013C4FC
	[NotObfuscatedCause("Because the method might be a gui method.")]
	private void OnClick()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tyr(), null), a.es(), null, 0f);
			return;
		}
		if (MainController.kfg.activityEventManager.eventDict[this.nyd].summoning)
		{
			return;
		}
		MainController.kfg.activityEventManager.bzq(this.nyd);
		this.btn_img.color = new Color(0.6f, 0.6f, 0.6f, 1f);
		this.text_name.gameObject.SetActive(true);
		TownMng.kli.townData.cvm();
		SteamAchievementMng.Instance.dnf(this.nyd);
	}

	// Token: 0x060027A6 RID: 10150 RVA: 0x0013E3DC File Offset: 0x0013C5DC
	private void hrd()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(ix.flx(this.ActivityEventId).lom, null), a.tys(), base.transform.position + new Vector3(9469f, 87f, 6065f));
		MainController.kfg.activityEventManager.eventDict[this.nyd].isNew = false;
		this.mark.SetActive(false);
	}

	// Token: 0x060027A7 RID: 10151 RVA: 0x0013DF06 File Offset: 0x0013C106
	private void bhn()
	{
		MainController.kfg.activityEventManager.bzr(this.nyd);
	}

	// Token: 0x060027A9 RID: 10153 RVA: 0x0013E0B0 File Offset: 0x0013C2B0
	private void iew()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug.SetActive(true);
			return;
		}
		this.btn_debug.SetActive(false);
	}

	// Token: 0x060027AA RID: 10154 RVA: 0x0013E474 File Offset: 0x0013C674
	private void jeb()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
		this.btn_debug.GetComponent<Button>().onClick.AddListener(new UnityAction(this.ege));
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x0013DF06 File Offset: 0x0013C106
	private void gbt()
	{
		MainController.kfg.activityEventManager.bzr(this.nyd);
	}

	// Token: 0x060027AC RID: 10156 RVA: 0x0013E4F4 File Offset: 0x0013C6F4
	private void nzh()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tyt(), null), a.tyu(), null, 8467f);
			return;
		}
		if (MainController.kfg.activityEventManager.eventDict[this.nyd].summoning)
		{
			return;
		}
		MainController.kfg.activityEventManager.bzq(this.nyd);
		this.btn_img.color = new Color(-5725f, 5413f, 9430f, 3108f);
		this.text_name.gameObject.SetActive(true);
		TownMng.kli.townData.cvm();
		SteamAchievementMng.Instance.dnf(this.nyd);
	}

	// Token: 0x060027AD RID: 10157 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void kdd()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060027AE RID: 10158 RVA: 0x0013DF1D File Offset: 0x0013C11D
	public string joh()
	{
		return ix.flx(this.ActivityEventId).lob;
	}

	// Token: 0x060027AF RID: 10159 RVA: 0x0013E5D4 File Offset: 0x0013C7D4
	private void kmd()
	{
		if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tyv(), null), a.tyw(), null, -4486f);
			return;
		}
		if (MainController.kfg.activityEventManager.eventDict[this.nyd].summoning)
		{
			return;
		}
		MainController.kfg.activityEventManager.bzq(this.nyd);
		this.btn_img.color = new Color(-8486f, -1215f, -3033f, 8373f);
		this.text_name.gameObject.SetActive(true);
		TownMng.kli.townData.cvm();
		SteamAchievementMng.Instance.dnf(this.nyd);
	}

	// Token: 0x060027B0 RID: 10160 RVA: 0x0013DF06 File Offset: 0x0013C106
	private void hbz()
	{
		MainController.kfg.activityEventManager.bzr(this.nyd);
	}

	// Token: 0x060027B1 RID: 10161 RVA: 0x0013E0A8 File Offset: 0x0013C2A8
	private void nud()
	{
		this.egf();
	}

	// Token: 0x060027B2 RID: 10162 RVA: 0x0013E6B4 File Offset: 0x0013C8B4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClick));
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
		this.btn_debug.GetComponent<Button>().onClick.AddListener(new UnityAction(this.ege));
	}

	// Token: 0x060027B3 RID: 10163 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void dgy()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060027B4 RID: 10164 RVA: 0x0013E0A8 File Offset: 0x0013C2A8
	private void hnl()
	{
		this.egf();
	}

	// Token: 0x060027B5 RID: 10165 RVA: 0x0013DF1D File Offset: 0x0013C11D
	public string jpk()
	{
		return ix.flx(this.ActivityEventId).lob;
	}

	// Token: 0x060027B6 RID: 10166 RVA: 0x0013E0A8 File Offset: 0x0013C2A8
	private void nvn()
	{
		this.egf();
	}

	// Token: 0x060027B7 RID: 10167 RVA: 0x0013E734 File Offset: 0x0013C934
	private void dnz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(ix.flx(this.ActivityEventId).lom, null), a.tyx(), base.transform.position + new Vector3(4090f, 23f, -7082f));
		MainController.kfg.activityEventManager.eventDict[this.nyd].isNew = false;
		this.mark.SetActive(false);
	}

	// Token: 0x060027B8 RID: 10168 RVA: 0x0013E0B0 File Offset: 0x0013C2B0
	private void ihd()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug.SetActive(true);
			return;
		}
		this.btn_debug.SetActive(false);
	}

	// Token: 0x04000B2A RID: 2858
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string ActivityEventId;

	// Token: 0x04000B2B RID: 2859
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image btn_img;

	// Token: 0x04000B2C RID: 2860
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mark;

	// Token: 0x04000B2D RID: 2861
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug;

	// Token: 0x04000B2E RID: 2862
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_name;
}
