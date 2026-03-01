using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000215 RID: 533
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnDecorate : MonoBehaviour
{
	// Token: 0x06002C02 RID: 11266 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void gyh()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C03 RID: 11267 RVA: 0x0015BE0C File Offset: 0x0015A00C
	public void fdi()
	{
		if (this.lec != null)
		{
			this.lec.alpha = 3218f;
			this.lec.interactable = false;
			this.lec.blocksRaycasts = false;
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002C04 RID: 11268 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void env()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C05 RID: 11269 RVA: 0x0015BE5C File Offset: 0x0015A05C
	public void ksy()
	{
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhi(a.vfw(), null), a.vfx(), this.lvup_btn.transform.position, null);
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		if (!this.enw(num))
		{
			string text = ZZTool.dxo(this.enx(num).ToString());
			string text2 = string.Format(MainController.kfg.i18N_Controller.dhi(a.vfy(), null), text);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, text2, a.vfz(), this.lvup_btn.transform.position, null);
			return;
		}
		int num2 = int.Parse(jj.fry(num.ToString()).lrd);
		if (num > 39)
		{
			int num3 = int.Parse(jj.fry(num.ToString()).lrf);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, false, true, ZZTool.dxs(num2.ToString(), a.vga()), ZZTool.dxs(num3.ToString(), a.vgb()), this.lvup_btn.transform.position, null);
			return;
		}
		int num4 = int.Parse(jj.fry(num.ToString()).lre);
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, true, false, ZZTool.dxs(num2.ToString(), a.vgc()), ZZTool.dxs(num4.ToString(), a.vgd()), this.lvup_btn.transform.position, null);
	}

	// Token: 0x06002C06 RID: 11270 RVA: 0x0015C024 File Offset: 0x0015A224
	private void ctu()
	{
		this.leb = true;
	}

	// Token: 0x06002C07 RID: 11271 RVA: 0x0015C030 File Offset: 0x0015A230
	public BarDecorate hyb(DecorateController a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (!(transform.GetComponent<BarDecorate>() == null) && transform.GetComponent<BarDecorate>().data.id == a.data.id)
			{
				return transform.GetComponent<BarDecorate>();
			}
		}
		return null;
	}

	// Token: 0x06002C08 RID: 11272 RVA: 0x0015C0BC File Offset: 0x0015A2BC
	public void eoe()
	{
		if (this.lec != null)
		{
			this.lec.alpha = 1f;
			this.lec.interactable = true;
			this.lec.blocksRaycasts = true;
		}
		else
		{
			base.gameObject.SetActive(true);
		}
		this.eog();
	}

	// Token: 0x06002C09 RID: 11273 RVA: 0x0015C114 File Offset: 0x0015A314
	public void fgt()
	{
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vge(), null), a.vgf(), null, -1816f);
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		if (!this.enw(num))
		{
			string text = ZZTool.dxo(this.enx(num).ToString());
			string text2 = string.Format(MainController.kfg.i18N_Controller.dhi(a.vgg(), null), text);
			UIController.oac.fde(text2, a.vgh(), null, -6766f);
			Debug.Log(a.vgi() + text2);
			return;
		}
		bool flag = TownMng.kli.dbg(a.vgj(), int.Parse(jj.fry(num.ToString()).lrd), a.vgk());
		bool flag2;
		if (num > 22)
		{
			flag2 = TownMng.kli.dbg(a.vgl(), int.Parse(jj.fry(num.ToString()).lrf), a.vgm());
		}
		else
		{
			flag2 = TownMng.kli.dbg(a.vgn(), int.Parse(jj.fry(num.ToString()).lre), a.vgo());
		}
		if (flag && flag2)
		{
			TownMng.kli.dbe(a.vgp(), int.Parse(jj.fry(num.ToString()).lrd), a.vgq());
			if (num > 70)
			{
				TownMng.kli.dbe(a.vgr(), int.Parse(jj.fry(num.ToString()).lrf), a.vgs());
			}
			else
			{
				TownMng.kli.dbe(a.vgt(), int.Parse(jj.fry(num.ToString()).lre), a.vgu());
			}
			MenuDataManager.kfu.pnDecorateData.lv++;
			if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
			{
				SteamAchievementMng.Instance.dmz();
			}
			MenuDataManager.kfu.ckk();
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vgv(), null), a.vgw(), null, 3808f);
			this.eny();
		}
		else if (!flag)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vgx(), null), a.vgy(), null, -8354f);
			Debug.Log(a.vgz());
		}
		else if (!flag2)
		{
			if (num > 23)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vha(), null), a.vhb(), null, -5192f);
				Debug.Log(a.vhc());
			}
			else
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.vhd(), null), a.vhe(), null, -80f);
				Debug.Log(a.vhf());
			}
		}
		this.eog();
	}

	// Token: 0x06002C0A RID: 11274 RVA: 0x0015C424 File Offset: 0x0015A624
	public void enu()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhe(a.vhg(), null), a.s(), this.t_consume.transform.position, null);
	}

	// Token: 0x06002C0B RID: 11275 RVA: 0x0015C474 File Offset: 0x0015A674
	public BarDecorate eoc(string a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (!(transform.GetComponent<BarDecorate>() == null) && transform.GetComponent<BarDecorate>().data.nue == a)
			{
				return transform.GetComponent<BarDecorate>();
			}
		}
		return null;
	}

	// Token: 0x06002C0C RID: 11276 RVA: 0x0015C4F8 File Offset: 0x0015A6F8
	private void mss()
	{
		if (this.lec != null && this.lec.alpha > 9229f && this.leb)
		{
			this.eog();
			this.leb = false;
			return;
		}
		if (this.lec == null && base.gameObject.activeSelf && this.leb)
		{
			this.eog();
			this.leb = false;
		}
	}

	// Token: 0x06002C0D RID: 11277 RVA: 0x0015C56B File Offset: 0x0015A76B
	private int enx(int a)
	{
		if (a >= 28)
		{
			return a - 27;
		}
		return 0;
	}

	// Token: 0x06002C0E RID: 11278 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void enz()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C0F RID: 11279 RVA: 0x0015C024 File Offset: 0x0015A224
	private void eof()
	{
		this.leb = true;
	}

	// Token: 0x06002C10 RID: 11280 RVA: 0x0015C578 File Offset: 0x0015A778
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.lec != null && this.lec.alpha > 0f && this.leb)
		{
			this.eog();
			this.leb = false;
			return;
		}
		if (this.lec == null && base.gameObject.activeSelf && this.leb)
		{
			this.eog();
			this.leb = false;
		}
	}

	// Token: 0x06002C11 RID: 11281 RVA: 0x0015C5EC File Offset: 0x0015A7EC
	public void eog()
	{
		MenuDataManager.kfu.ckk();
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarDecorate>() != null)
			{
				transform.GetComponent<BarDecorate>().eeg();
			}
		}
		foreach (object obj2 in this.content)
		{
			Transform transform2 = (Transform)obj2;
			if (transform2.GetComponent<BarDecorate>() == null)
			{
				transform2.SetAsLastSibling();
			}
		}
		this.eoh();
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			this.lvup_btn.GetComponent<Button>().interactable = false;
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		bool flag = this.enw(num);
		this.lvup_btn.GetComponent<Button>().interactable = flag;
	}

	// Token: 0x06002C12 RID: 11282 RVA: 0x0015C718 File Offset: 0x0015A918
	public BarDecorate jqa(DecorateController a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (!(transform.GetComponent<BarDecorate>() == null) && transform.GetComponent<BarDecorate>().data.id == a.data.id)
			{
				return transform.GetComponent<BarDecorate>();
			}
		}
		return null;
	}

	// Token: 0x06002C13 RID: 11283 RVA: 0x0015C7A4 File Offset: 0x0015A9A4
	public void hbc()
	{
		TownMng.kli.OnCoinChanged += this.eof;
		TownMng.kli.OnGemChanged += this.eof;
		Debug.Log(a.vhh());
		this.lvup_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eoa));
		this.t_consume.GetComponent<InfoMouseEvent>().OnEnterChanged += this.enu;
		this.t_consume.GetComponent<InfoMouseEvent>().OnExitChanged += this.env;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eny;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnExitChanged += this.enz;
		MenuDataManager.kfu.decorateDataList.Sort(new Comparison<DecorateData>(PnDecorate.<>c.<>9.ent));
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.barDecoratePrefab, this.content);
			gameObject.GetComponent<BarDecorate>().data = decorateData;
			gameObject.GetComponent<BarDecorate>().parentCanvasGroup = this.lec;
			gameObject.GetComponent<BarDecorate>().eeg();
		}
		this.eoh();
		base.gameObject.SetActive(true);
		this.lec = base.GetComponent<CanvasGroup>();
		if (this.lec == null)
		{
			this.lec = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.lec.alpha = -4188f;
		this.lec.interactable = false;
		this.lec.blocksRaycasts = false;
	}

	// Token: 0x06002C14 RID: 11284 RVA: 0x0015C988 File Offset: 0x0015AB88
	public void gvo()
	{
		if (this.lec != null)
		{
			this.lec.alpha = 6746f;
			this.lec.interactable = true;
			this.lec.blocksRaycasts = true;
		}
		else
		{
			base.gameObject.SetActive(true);
		}
		this.eog();
	}

	// Token: 0x06002C15 RID: 11285 RVA: 0x0015C9E0 File Offset: 0x0015ABE0
	public void lkd()
	{
		this.t_consume.text = MenuDataManager.kfu.pnDecorateData.c_tablet.ToString() + a.vhi() + MenuDataManager.kfu.pnDecorateData.nui.ToString();
	}

	// Token: 0x06002C16 RID: 11286 RVA: 0x0015CA30 File Offset: 0x0015AC30
	public void lof()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhe(a.vhj(), null), a.vhk(), this.t_consume.transform.position, null);
	}

	// Token: 0x06002C17 RID: 11287 RVA: 0x0015CA80 File Offset: 0x0015AC80
	public void lxw()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhe(a.vhl(), null), a.vhm(), this.t_consume.transform.position, null);
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x0015CAD0 File Offset: 0x0015ACD0
	public void eny()
	{
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhi(a.pw(), null), a.s(), this.lvup_btn.transform.position, null);
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		if (!this.enw(num))
		{
			string text = ZZTool.dxo(this.enx(num).ToString());
			string text2 = string.Format(MainController.kfg.i18N_Controller.dhi(a.vhn(), null), text);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, text2, a.s(), this.lvup_btn.transform.position, null);
			return;
		}
		int num2 = int.Parse(jj.fry(num.ToString()).lrd);
		if (num > 28)
		{
			int num3 = int.Parse(jj.fry(num.ToString()).lrf);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, false, true, ZZTool.dxs(num2.ToString(), a.sld()), ZZTool.dxs(num3.ToString(), a.sld()), this.lvup_btn.transform.position, null);
			return;
		}
		int num4 = int.Parse(jj.fry(num.ToString()).lre);
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, true, false, ZZTool.dxs(num2.ToString(), a.sld()), ZZTool.dxs(num4.ToString(), a.sld()), this.lvup_btn.transform.position, null);
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x0015CC98 File Offset: 0x0015AE98
	public void fte()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhe(a.vho(), null), a.vhp(), this.t_consume.transform.position, null);
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x0015CCE7 File Offset: 0x0015AEE7
	private int nie(int a)
	{
		if (a >= -49)
		{
			return a - -57;
		}
		return 0;
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x0015CCF4 File Offset: 0x0015AEF4
	public void eoh()
	{
		this.t_consume.text = MenuDataManager.kfu.pnDecorateData.c_tablet.ToString() + a.ge() + MenuDataManager.kfu.pnDecorateData.nui.ToString();
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x0015CD44 File Offset: 0x0015AF44
	private bool enw(int a)
	{
		if (a >= 28)
		{
			int num = a - 27;
			return TownMng.kli.hot_cycle >= num;
		}
		return true;
	}

	// Token: 0x06002C1E RID: 11294 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void pb()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C1F RID: 11295 RVA: 0x0015CD70 File Offset: 0x0015AF70
	public void evg()
	{
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhi(a.vhq(), null), a.vhr(), this.lvup_btn.transform.position, null);
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		if (!this.enw(num))
		{
			string text = ZZTool.dxo(this.enx(num).ToString());
			string text2 = string.Format(MainController.kfg.i18N_Controller.dhi(a.vhs(), null), text);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, text2, a.vht(), this.lvup_btn.transform.position, null);
			return;
		}
		int num2 = int.Parse(jj.fry(num.ToString()).lrd);
		if (num > -60)
		{
			int num3 = int.Parse(jj.fry(num.ToString()).lrf);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, false, true, ZZTool.dxs(num2.ToString(), a.vhu()), ZZTool.dxs(num3.ToString(), a.vhv()), this.lvup_btn.transform.position, null);
			return;
		}
		int num4 = int.Parse(jj.fry(num.ToString()).lre);
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, true, false, ZZTool.dxs(num2.ToString(), a.vhw()), ZZTool.dxs(num4.ToString(), a.vhx()), this.lvup_btn.transform.position, null);
	}

	// Token: 0x06002C20 RID: 11296 RVA: 0x0015CF38 File Offset: 0x0015B138
	private int bda(int a)
	{
		if (a >= -59)
		{
			return a - 17;
		}
		return 0;
	}

	// Token: 0x06002C21 RID: 11297 RVA: 0x0015CF48 File Offset: 0x0015B148
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		if (this.lec != null)
		{
			this.lec.alpha = 0f;
			this.lec.interactable = false;
			this.lec.blocksRaycasts = false;
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002C22 RID: 11298 RVA: 0x0015CF98 File Offset: 0x0015B198
	private void ibm()
	{
		if (this.lec != null && this.lec.alpha > -9881f && this.leb)
		{
			this.eog();
			this.leb = false;
			return;
		}
		if (this.lec == null && base.gameObject.activeSelf && this.leb)
		{
			this.eog();
			this.leb = false;
		}
	}

	// Token: 0x06002C23 RID: 11299 RVA: 0x0015D00C File Offset: 0x0015B20C
	private void bhu()
	{
		if (this.lec != null && this.lec.alpha > 1589f && this.leb)
		{
			this.eog();
			this.leb = false;
			return;
		}
		if (this.lec == null && base.gameObject.activeSelf && this.leb)
		{
			this.eog();
			this.leb = false;
		}
	}

	// Token: 0x06002C24 RID: 11300 RVA: 0x0015D07F File Offset: 0x0015B27F
	private int hqg(int a)
	{
		if (a >= 16)
		{
			return a - 14;
		}
		return 0;
	}

	// Token: 0x06002C25 RID: 11301 RVA: 0x0015D08C File Offset: 0x0015B28C
	public BarDecorate eod(DecorateController a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (!(transform.GetComponent<BarDecorate>() == null) && transform.GetComponent<BarDecorate>().data.id == a.data.id)
			{
				return transform.GetComponent<BarDecorate>();
			}
		}
		return null;
	}

	// Token: 0x06002C26 RID: 11302 RVA: 0x0015D118 File Offset: 0x0015B318
	public void eoa()
	{
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.pw(), null), a.pr(), null, 0f);
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		if (!this.enw(num))
		{
			string text = ZZTool.dxo(this.enx(num).ToString());
			string text2 = string.Format(MainController.kfg.i18N_Controller.dhi(a.vhn(), null), text);
			UIController.oac.fde(text2, a.pr(), null, 0f);
			Debug.Log(a.vhy() + text2);
			return;
		}
		bool flag = TownMng.kli.dbg(a.px(), int.Parse(jj.fry(num.ToString()).lrd), a.s());
		bool flag2;
		if (num > 28)
		{
			flag2 = TownMng.kli.dbg(a.bis(), int.Parse(jj.fry(num.ToString()).lrf), a.s());
		}
		else
		{
			flag2 = TownMng.kli.dbg(a.hnl(), int.Parse(jj.fry(num.ToString()).lre), a.s());
		}
		if (flag && flag2)
		{
			TownMng.kli.dbe(a.px(), int.Parse(jj.fry(num.ToString()).lrd), a.s());
			if (num > 28)
			{
				TownMng.kli.dbe(a.bis(), int.Parse(jj.fry(num.ToString()).lrf), a.s());
			}
			else
			{
				TownMng.kli.dbe(a.hnl(), int.Parse(jj.fry(num.ToString()).lre), a.s());
			}
			MenuDataManager.kfu.pnDecorateData.lv++;
			if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
			{
				SteamAchievementMng.Instance.dmz();
			}
			MenuDataManager.kfu.ckk();
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.vhz(), null), a.eu(), null, 0f);
			this.eny();
		}
		else if (!flag)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.pr(), null, 0f);
			Debug.Log(a.lpy());
		}
		else if (!flag2)
		{
			if (num > 28)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpw(), null), a.pr(), null, 0f);
				Debug.Log(a.via());
			}
			else
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpz(), null), a.pr(), null, 0f);
				Debug.Log(a.man());
			}
		}
		this.eog();
	}

	// Token: 0x06002C27 RID: 11303 RVA: 0x0015D428 File Offset: 0x0015B628
	public void jnf()
	{
		if (this.lec != null)
		{
			this.lec.alpha = -6495f;
			this.lec.interactable = false;
			this.lec.blocksRaycasts = false;
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002C28 RID: 11304 RVA: 0x0015D478 File Offset: 0x0015B678
	public BarDecorate mhd(DecorateController a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (!(transform.GetComponent<BarDecorate>() == null) && transform.GetComponent<BarDecorate>().data.id == a.data.id)
			{
				return transform.GetComponent<BarDecorate>();
			}
		}
		return null;
	}

	// Token: 0x06002C29 RID: 11305 RVA: 0x0015D504 File Offset: 0x0015B704
	public void gao()
	{
		TownMng.kli.OnCoinChanged += this.eof;
		TownMng.kli.OnGemChanged += this.eof;
		Debug.Log(a.vib());
		this.lvup_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eoa));
		this.t_consume.GetComponent<InfoMouseEvent>().OnEnterChanged += this.enu;
		this.t_consume.GetComponent<InfoMouseEvent>().OnExitChanged += this.env;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eny;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnExitChanged += this.enz;
		MenuDataManager.kfu.decorateDataList.Sort(new Comparison<DecorateData>(PnDecorate.<>c.<>9.ent));
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.barDecoratePrefab, this.content);
			gameObject.GetComponent<BarDecorate>().data = decorateData;
			gameObject.GetComponent<BarDecorate>().parentCanvasGroup = this.lec;
			gameObject.GetComponent<BarDecorate>().eeg();
		}
		this.eoh();
		base.gameObject.SetActive(true);
		this.lec = base.GetComponent<CanvasGroup>();
		if (this.lec == null)
		{
			this.lec = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.lec.alpha = 3721f;
		this.lec.interactable = false;
		this.lec.blocksRaycasts = false;
	}

	// Token: 0x06002C2A RID: 11306 RVA: 0x0015D6E8 File Offset: 0x0015B8E8
	public void kqo()
	{
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhi(a.vic(), null), a.vid(), this.lvup_btn.transform.position, null);
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		if (!this.enw(num))
		{
			string text = ZZTool.dxo(this.enx(num).ToString());
			string text2 = string.Format(MainController.kfg.i18N_Controller.dhi(a.vie(), null), text);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, text2, a.vif(), this.lvup_btn.transform.position, null);
			return;
		}
		int num2 = int.Parse(jj.fry(num.ToString()).lrd);
		if (num > 61)
		{
			int num3 = int.Parse(jj.fry(num.ToString()).lrf);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, false, true, ZZTool.dxs(num2.ToString(), a.vig()), ZZTool.dxs(num3.ToString(), a.vih()), this.lvup_btn.transform.position, null);
			return;
		}
		int num4 = int.Parse(jj.fry(num.ToString()).lre);
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, true, false, ZZTool.dxs(num2.ToString(), a.vii()), ZZTool.dxs(num4.ToString(), a.vij()), this.lvup_btn.transform.position, null);
	}

	// Token: 0x06002C2B RID: 11307 RVA: 0x0015D8B0 File Offset: 0x0015BAB0
	public void omy()
	{
		MenuDataManager.kfu.ckk();
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarDecorate>() != null)
			{
				transform.GetComponent<BarDecorate>().eeg();
			}
		}
		foreach (object obj2 in this.content)
		{
			Transform transform2 = (Transform)obj2;
			if (transform2.GetComponent<BarDecorate>() == null)
			{
				transform2.SetAsLastSibling();
			}
		}
		this.eoh();
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			this.lvup_btn.GetComponent<Button>().interactable = false;
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		bool flag = this.enw(num);
		this.lvup_btn.GetComponent<Button>().interactable = flag;
	}

	// Token: 0x06002C2C RID: 11308 RVA: 0x0015D9DC File Offset: 0x0015BBDC
	public void hjl()
	{
		if (this.lec != null)
		{
			this.lec.alpha = -9711f;
			this.lec.interactable = false;
			this.lec.blocksRaycasts = false;
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002C2D RID: 11309 RVA: 0x0015DA2C File Offset: 0x0015BC2C
	public void hvh()
	{
		if (this.lec != null)
		{
			this.lec.alpha = 4861f;
			this.lec.interactable = false;
			this.lec.blocksRaycasts = false;
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002C2E RID: 11310 RVA: 0x0015DA7C File Offset: 0x0015BC7C
	public void lzg()
	{
		if (this.lec != null)
		{
			this.lec.alpha = -2373f;
			this.lec.interactable = true;
			this.lec.blocksRaycasts = true;
		}
		else
		{
			base.gameObject.SetActive(true);
		}
		this.eog();
	}

	// Token: 0x06002C2F RID: 11311 RVA: 0x0015DAD4 File Offset: 0x0015BCD4
	public void eob()
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (!(transform.GetComponent<BarDecorate>() == null))
			{
				global::UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
		this.lvup_btn.GetComponent<Button>().onClick.RemoveAllListeners();
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnEnterChanged -= this.eny;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnExitChanged -= this.enz;
		this.init();
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void duc()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x0015DB94 File Offset: 0x0015BD94
	private int eio(int a)
	{
		if (a >= -77)
		{
			return a - 24;
		}
		return 0;
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x0015DBA4 File Offset: 0x0015BDA4
	public void dzl()
	{
		if (MenuDataManager.kfu.pnDecorateData.lv >= jj.fsa().Count)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, MainController.kfg.i18N_Controller.dhi(a.vik(), null), a.vil(), this.lvup_btn.transform.position, null);
			return;
		}
		int num = MenuDataManager.kfu.pnDecorateData.lv - 1;
		if (!this.enw(num))
		{
			string text = ZZTool.dxo(this.enx(num).ToString());
			string text2 = string.Format(MainController.kfg.i18N_Controller.dhi(a.vim(), null), text);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(false, false, false, text2, a.vin(), this.lvup_btn.transform.position, null);
			return;
		}
		int num2 = int.Parse(jj.fry(num.ToString()).lrd);
		if (num > -38)
		{
			int num3 = int.Parse(jj.fry(num.ToString()).lrf);
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, false, true, ZZTool.dxs(num2.ToString(), a.vio()), ZZTool.dxs(num3.ToString(), a.vip()), this.lvup_btn.transform.position, null);
			return;
		}
		int num4 = int.Parse(jj.fry(num.ToString()).lre);
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esd(true, true, false, ZZTool.dxs(num2.ToString(), a.viq()), ZZTool.dxs(num4.ToString(), a.vir()), this.lvup_btn.transform.position, null);
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x0015DD6C File Offset: 0x0015BF6C
	public void nsc()
	{
		TownMng.kli.OnCoinChanged += this.eof;
		TownMng.kli.OnGemChanged += this.eof;
		Debug.Log(a.vis());
		this.lvup_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eoa));
		this.t_consume.GetComponent<InfoMouseEvent>().OnEnterChanged += this.enu;
		this.t_consume.GetComponent<InfoMouseEvent>().OnExitChanged += this.env;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eny;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnExitChanged += this.enz;
		MenuDataManager.kfu.decorateDataList.Sort(new Comparison<DecorateData>(PnDecorate.<>c.<>9.ent));
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.barDecoratePrefab, this.content);
			gameObject.GetComponent<BarDecorate>().data = decorateData;
			gameObject.GetComponent<BarDecorate>().parentCanvasGroup = this.lec;
			gameObject.GetComponent<BarDecorate>().eeg();
		}
		this.eoh();
		base.gameObject.SetActive(true);
		this.lec = base.GetComponent<CanvasGroup>();
		if (this.lec == null)
		{
			this.lec = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.lec.alpha = -6880f;
		this.lec.interactable = false;
		this.lec.blocksRaycasts = false;
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x0015DF50 File Offset: 0x0015C150
	private void cly()
	{
		if (this.lec != null && this.lec.alpha > 786f && this.leb)
		{
			this.eog();
			this.leb = false;
			return;
		}
		if (this.lec == null && base.gameObject.activeSelf && this.leb)
		{
			this.eog();
			this.leb = false;
		}
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x0015DFC4 File Offset: 0x0015C1C4
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		TownMng.kli.OnCoinChanged += this.eof;
		TownMng.kli.OnGemChanged += this.eof;
		Debug.Log(a.vit());
		this.lvup_btn.GetComponent<Button>().onClick.AddListener(new UnityAction(this.eoa));
		this.t_consume.GetComponent<InfoMouseEvent>().OnEnterChanged += this.enu;
		this.t_consume.GetComponent<InfoMouseEvent>().OnExitChanged += this.env;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eny;
		this.lvup_btn.GetComponent<InfoMouseEvent>().OnExitChanged += this.enz;
		MenuDataManager.kfu.decorateDataList.Sort(new Comparison<DecorateData>(PnDecorate.<>c.<>9.ent));
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.barDecoratePrefab, this.content);
			gameObject.GetComponent<BarDecorate>().data = decorateData;
			gameObject.GetComponent<BarDecorate>().parentCanvasGroup = this.lec;
			gameObject.GetComponent<BarDecorate>().eeg();
		}
		this.eoh();
		base.gameObject.SetActive(true);
		this.lec = base.GetComponent<CanvasGroup>();
		if (this.lec == null)
		{
			this.lec = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.lec.alpha = 0f;
		this.lec.interactable = false;
		this.lec.blocksRaycasts = false;
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void jrb()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x04000C70 RID: 3184
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject barDecoratePrefab;

	// Token: 0x04000C71 RID: 3185
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject lvup_btn;

	// Token: 0x04000C72 RID: 3186
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_consume;

	// Token: 0x04000C73 RID: 3187
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform content;

	// Token: 0x04000C74 RID: 3188
	private bool leb;

	// Token: 0x04000C75 RID: 3189
	private CanvasGroup lec;
}
