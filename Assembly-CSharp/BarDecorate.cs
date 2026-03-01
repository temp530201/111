using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001DD RID: 477
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BarDecorate : MonoBehaviour
{
	// Token: 0x0600268A RID: 9866 RVA: 0x0012E7D8 File Offset: 0x0012C9D8
	public void edx()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgg(), null), a.s(), this.btn_recycle.transform.position);
	}

	// Token: 0x0600268B RID: 9867 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void kcf()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600268C RID: 9868 RVA: 0x0012E83C File Offset: 0x0012CA3C
	private void ign()
	{
		if (this.data != null && !this.kxj && this.data.is_unlock && RedDotManager.khg != null)
		{
			BarDecorate.gy gy = new BarDecorate.gy();
			gy.kxh = string.Format(a.tgh(), this.data.id);
			RedDotData redDotData = RedDotManager.khg.redDotDataList.Find(new Predicate<RedDotData>(gy.edl));
			if (redDotData == null || !redDotData.hasTriggered)
			{
				RedDotManager.khg.TriggerRedDot(gy.kxh);
				Debug.Log(string.Format(a.tgi(), this.data.id));
			}
		}
		this.kxj = this.data.is_unlock;
	}

	// Token: 0x0600268D RID: 9869 RVA: 0x0012E90C File Offset: 0x0012CB0C
	public void bcq()
	{
		Debug.Log(a.tgj());
		if (this.data.is_build)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.tgk()).transform);
			GameObject gameObject2 = TownMng.kli.czp(this.data.id.ToString());
			MainController.kfg.buildController.cen(gameObject2, gameObject, true);
			return;
		}
		if (!MenuDataManager.kfu.cki(this.data.nug))
		{
			return;
		}
		GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.tgl()).transform);
		gameObject3.GetComponent<DecorateController>().bux(this.data, true);
		GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.tgm()).transform);
		MainController.kfg.buildController.cen(gameObject3, gameObject4, false);
	}

	// Token: 0x0600268E RID: 9870 RVA: 0x0012EA64 File Offset: 0x0012CC64
	public void eeb()
	{
		Debug.Log(a.tgn() + this.data.lv.ToString());
		Debug.Log(a.tgo() + this.data.clt());
		if (this.data.lv >= int.Parse(this.data.clt()))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tgp(), null), a.es(), null, 0f);
			return;
		}
		if (TownMng.kli.dbg(a.px(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.s()) && TownMng.kli.dbh(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv)))
		{
			if (this.data.is_build)
			{
				TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bve();
			}
			TownMng.kli.dbe(a.px(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.s());
			TownMng.kli.dbf(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv));
			this.data.lv++;
			GameObject gameObject = TownMng.kli.czp(this.data.id.ToString());
			if (gameObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_lvup, gameObject.transform.Find(a.kt()).transform, 15f);
			}
			this.eeg();
			this.edu();
			this.edt();
		}
		else
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.es(), null, 0f);
		}
		if (this.data.is_build)
		{
			TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bvd();
		}
	}

	// Token: 0x0600268F RID: 9871 RVA: 0x0012ECE0 File Offset: 0x0012CEE0
	private void edq()
	{
		if (this.data != null && !this.kxj && this.data.is_unlock && RedDotManager.khg != null)
		{
			BarDecorate.gy gy = new BarDecorate.gy();
			gy.kxh = string.Format(a.jgt(), this.data.id);
			RedDotData redDotData = RedDotManager.khg.redDotDataList.Find(new Predicate<RedDotData>(gy.edl));
			if (redDotData == null || !redDotData.hasTriggered)
			{
				RedDotManager.khg.TriggerRedDot(gy.kxh);
				Debug.Log(string.Format(a.tgq(), this.data.id));
			}
		}
		this.kxj = this.data.is_unlock;
	}

	// Token: 0x06002690 RID: 9872 RVA: 0x0012EDB0 File Offset: 0x0012CFB0
	public void coa()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
	}

	// Token: 0x06002691 RID: 9873 RVA: 0x0012EDC8 File Offset: 0x0012CFC8
	public void jpc()
	{
		if (this.data.is_build)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgr(), null), a.tgs(), this.btn_build.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgt(), null), a.tgu(), this.btn_build.transform.position);
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x0012EE64 File Offset: 0x0012D064
	public void edt()
	{
		if (this.data.lv >= int.Parse(this.data.clt()))
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tgp(), null), a.s(), this.btn_lvup.transform.position);
			return;
		}
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().eqq(this.data, null);
	}

	// Token: 0x06002694 RID: 9876 RVA: 0x0012EF10 File Offset: 0x0012D110
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.parentCanvasGroup != null && this.parentCanvasGroup.alpha <= 0f)
		{
			return;
		}
		if (this.data == null)
		{
			return;
		}
		if (this.data.is_unlock && !this.data.is_created)
		{
			bool flag = this.eee(jl.ftf(this.data.id.ToString()));
			bool flag2 = TownMng.kli.dbg(a.px(), int.Parse(jl.ftf(this.data.id.ToString()).lrr), a.s());
			this.btn_create.GetComponent<Button>().interactable = flag && flag2;
			this.btn_create.GetComponent<Image>().sprite = ((flag && flag2) ? this.img_btn_create_interactable : this.img_btn_create_nonInteractable);
		}
		if (this.data.is_build && this.data.is_created && this.data.is_unlock)
		{
			this.kxm += Time.deltaTime;
			if (this.kxm >= 1f)
			{
				this.kxm = 0f;
				this.kxn = !this.kxn;
				this.eei();
			}
		}
	}

	// Token: 0x06002695 RID: 9877 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void gmy()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002696 RID: 9878 RVA: 0x0012F054 File Offset: 0x0012D254
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.btn_build.onClick.AddListener(new UnityAction(this.OnBuild));
		this.btn_build.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edv;
		this.btn_build.GetComponent<InfoMouseEvent>().OnExitChanged += this.edw;
		this.btn_lvup.onClick.AddListener(new UnityAction(this.eeb));
		this.btn_lvup.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edt;
		this.btn_lvup.GetComponent<InfoMouseEvent>().OnExitChanged += this.edu;
		this.btn_recycle.onClick.AddListener(new UnityAction(this.eec));
		this.btn_recycle.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edx;
		this.btn_recycle.GetComponent<InfoMouseEvent>().OnExitChanged += this.edy;
		this.mask.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edr;
		this.mask.GetComponent<InfoMouseEvent>().OnExitChanged += this.eds;
		this.btn_create.onClick.AddListener(new UnityAction(this.eed));
		this.btn_create.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edz;
		this.btn_create.GetComponent<InfoMouseEvent>().OnExitChanged += this.eea;
		this.kxp = new Action(this.edm);
		TownMng.kli.OnItemChanged += this.kxp;
		this.edn();
	}

	// Token: 0x06002697 RID: 9879 RVA: 0x0012F214 File Offset: 0x0012D414
	private void blv(jk a)
	{
		if (string.IsNullOrEmpty(a.lrs) || string.IsNullOrEmpty(a.lrt))
		{
			return;
		}
		string[] array = a.lrs.Split('6', StringSplitOptions.None);
		string[] array2 = a.lrt.Split('\u0002', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = int.Parse(array2[i].Trim());
			if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
			{
				Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
				string text2 = text;
				inventoryDataDict[text2] -= num;
				if (MenuDataManager.kfu.inventoryDataDict[text] <= 0)
				{
					MenuDataManager.kfu.inventoryDataDict.Remove(text);
				}
			}
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x06002698 RID: 9880 RVA: 0x0012F2F8 File Offset: 0x0012D4F8
	private void eeh(GameObject a, bool b)
	{
		if (a == null)
		{
			return;
		}
		CanvasGroup canvasGroup;
		if (!this.kxq.TryGetValue(a, out canvasGroup))
		{
			canvasGroup = a.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = a.AddComponent<CanvasGroup>();
			}
			this.kxq[a] = canvasGroup;
		}
		canvasGroup.alpha = (b ? 1f : 0f);
		canvasGroup.interactable = b;
		canvasGroup.blocksRaycasts = b;
	}

	// Token: 0x06002699 RID: 9881 RVA: 0x0012F366 File Offset: 0x0012D566
	private void fre()
	{
		this.eeg();
	}

	// Token: 0x0600269A RID: 9882 RVA: 0x0012F370 File Offset: 0x0012D570
	public void krt()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		PnDecorate componentInParent = base.GetComponentInParent<PnDecorate>();
		if (componentInParent != null)
		{
			CanvasGroup component = componentInParent.GetComponent<CanvasGroup>();
			if (component != null && component.alpha <= 7911f)
			{
				return;
			}
		}
		this.edq();
		Debug.Log(this.data.id.ToString());
		string text = jl.ftf(this.data.id.ToString()).lro;
		if (this.kxl != text)
		{
			if (!BarDecorate.kxk.ContainsKey(text))
			{
				BarDecorate.kxk[text] = Resources.Load<Sprite>(text);
			}
			this.img_decorate.sprite = BarDecorate.kxk[text];
			this.img_decorate.SetNativeSize();
			this.kxl = text;
		}
		if (!this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_lock;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.icon_isbuild, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, false);
			this.eeh(this.img_decorate.gameObject, false);
			this.eeh(this.img_ground.gameObject, false);
			this.t_blueprint.SetActive(false);
			this.eeh(this.t_isbuild.gameObject, false);
		}
		if (this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_blueprint;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.img_decorate.color = new Color(7065f, -5182f, 2864f, 5587f);
			this.img_ground.color = new Color(7675f, 401f, 1952f, 6934f);
			this.eeh(this.icon_isbuild, false);
			this.t_blueprint.SetActive(true);
			this.eeh(this.t_isbuild.gameObject, false);
			jk jk = jl.ftf(this.data.id.ToString());
			bool flag = this.eee(jk);
			bool flag2 = TownMng.kli.dbg(a.tgv(), int.Parse(jk.lrr), a.tgw());
			this.btn_create.GetComponent<Button>().interactable = flag && flag2;
			this.btn_create.GetComponent<Image>().sprite = ((flag && flag2) ? this.img_btn_create_interactable : this.img_btn_create_nonInteractable);
		}
		else if (this.data.is_unlock && this.data.is_created)
		{
			this.eeh(this.btn_build.gameObject, true);
			this.t_blueprint.SetActive(false);
			this.eeh(this.small_bg, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.eeh(this.btn_create.gameObject, false);
			if (this.data.is_build)
			{
				this.eeh(this.icon_isbuild, true);
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_isbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_replace;
				this.kxm = 3675f;
				this.kxn = true;
				this.eei();
			}
			else
			{
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_unbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_build;
				this.eeh(this.icon_isbuild, false);
				this.eeh(this.t_isbuild.gameObject, false);
				this.eeh(this.icon_consume, true);
				this.eeh(this.t_consume.gameObject, true);
				this.t_consume.text = this.data.nug.ToString();
				if (this.data.nug + MenuDataManager.kfu.pnDecorateData.c_tablet > MenuDataManager.kfu.pnDecorateData.nui)
				{
					this.t_consume.color = new Color(5102f, -678f, -2609f, -9914f);
				}
				else
				{
					this.t_consume.color = new Color(-5773f, -6834f, -1250f, -5365f);
				}
			}
			this.t_lv.text = this.data.lv.ToString();
			this.eeh(this.btn_lvup.gameObject, true);
			if (TownMng.kli.nvo < (long)int.Parse(this.data.clx(this.data.lv)) || this.data.lv >= int.Parse(this.data.clt()) || !TownMng.kli.dbh(this.data.cly(this.data.lv)))
			{
				this.btn_lvup.GetComponent<Button>().interactable = false;
			}
			else
			{
				this.btn_lvup.GetComponent<Button>().interactable = true;
			}
			this.eeh(this.btn_recycle.gameObject, true);
			this.eeh(this.t_lv.gameObject, true);
			this.eeh(this.img_lvup, true);
			this.img_decorate.color = new Color(3669f, 6391f, 2954f, -6890f);
			this.img_ground.color = new Color(-348f, 3943f, -1217f, 2102f);
		}
		if (!this.kxi)
		{
			this.edn();
		}
		this.edp();
	}

	// Token: 0x0600269B RID: 9883 RVA: 0x0012FA24 File Offset: 0x0012DC24
	private void edo(string a)
	{
		if (this.data != null && a == string.Format(a.jgt(), this.data.id))
		{
			this.edp();
		}
	}

	// Token: 0x0600269C RID: 9884 RVA: 0x0012FA58 File Offset: 0x0012DC58
	public void edr()
	{
		if (this.data != null && this.data.is_unlock && RedDotManager.khg != null)
		{
			string text = string.Format(a.jgt(), this.data.id);
			RedDotManager.khg.cpg(text);
			Debug.Log(string.Format(a.tgx(), this.data.id));
		}
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.data, null);
	}

	// Token: 0x0600269D RID: 9885 RVA: 0x0012FAE8 File Offset: 0x0012DCE8
	private void hg()
	{
		this.btn_build.onClick.AddListener(new UnityAction(this.OnBuild));
		this.btn_build.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edv;
		this.btn_build.GetComponent<InfoMouseEvent>().OnExitChanged += this.edw;
		this.btn_lvup.onClick.AddListener(new UnityAction(this.eeb));
		this.btn_lvup.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edt;
		this.btn_lvup.GetComponent<InfoMouseEvent>().OnExitChanged += this.edu;
		this.btn_recycle.onClick.AddListener(new UnityAction(this.eec));
		this.btn_recycle.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edx;
		this.btn_recycle.GetComponent<InfoMouseEvent>().OnExitChanged += this.edy;
		this.mask.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edr;
		this.mask.GetComponent<InfoMouseEvent>().OnExitChanged += this.eds;
		this.btn_create.onClick.AddListener(new UnityAction(this.eed));
		this.btn_create.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edz;
		this.btn_create.GetComponent<InfoMouseEvent>().OnExitChanged += this.eea;
		this.kxp = new Action(this.edm);
		TownMng.kli.OnItemChanged += this.kxp;
		this.edn();
	}

	// Token: 0x0600269E RID: 9886 RVA: 0x0012FCA8 File Offset: 0x0012DEA8
	public void fdt()
	{
		if (this.data.id == 73 && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tgy(), null), a.tgz(), null, -6798f);
			return;
		}
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.eeg();
		MainController.kfg.buildController.cep(this.data.id.ToString());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tha(), null), a.thb(), null, -5595f);
	}

	// Token: 0x0600269F RID: 9887 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void ljy()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060026A0 RID: 9888 RVA: 0x0012FD69 File Offset: 0x0012DF69
	public void jpq()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.data, null);
	}

	// Token: 0x060026A1 RID: 9889 RVA: 0x0012FD86 File Offset: 0x0012DF86
	public void edu()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
	}

	// Token: 0x060026A2 RID: 9890 RVA: 0x0012FDB0 File Offset: 0x0012DFB0
	private void jcu()
	{
		if (this.data != null && !this.kxj && this.data.is_unlock && RedDotManager.khg != null)
		{
			BarDecorate.gy gy = new BarDecorate.gy();
			gy.kxh = string.Format(a.thc(), this.data.id);
			RedDotData redDotData = RedDotManager.khg.redDotDataList.Find(new Predicate<RedDotData>(gy.edl));
			if (redDotData == null || !redDotData.hasTriggered)
			{
				RedDotManager.khg.TriggerRedDot(gy.kxh);
				Debug.Log(string.Format(a.thd(), this.data.id));
			}
		}
		this.kxj = this.data.is_unlock;
	}

	// Token: 0x060026A3 RID: 9891 RVA: 0x0012FE80 File Offset: 0x0012E080
	private void nsf()
	{
		if (!this.kxi && RedDotManager.khg != null && this.data != null)
		{
			string text = string.Format(a.the(), this.data.id);
			RedDotManager.khg.cpf(text, a.thf());
			RedDotManager.khg.cpr(this);
			RedDotManager.OnRedDotChanged += this.edo;
			this.kxi = true;
			this.kxj = this.data.is_unlock;
			this.edp();
		}
	}

	// Token: 0x060026A4 RID: 9892 RVA: 0x0012FF12 File Offset: 0x0012E112
	private void ctg(string a)
	{
		if (this.data != null && a == string.Format(a.thg(), this.data.id))
		{
			this.edp();
		}
	}

	// Token: 0x060026A5 RID: 9893 RVA: 0x0012FF44 File Offset: 0x0012E144
	private void hay()
	{
		this.btn_build.onClick.AddListener(new UnityAction(this.OnBuild));
		this.btn_build.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edv;
		this.btn_build.GetComponent<InfoMouseEvent>().OnExitChanged += this.edw;
		this.btn_lvup.onClick.AddListener(new UnityAction(this.eeb));
		this.btn_lvup.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edt;
		this.btn_lvup.GetComponent<InfoMouseEvent>().OnExitChanged += this.edu;
		this.btn_recycle.onClick.AddListener(new UnityAction(this.eec));
		this.btn_recycle.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edx;
		this.btn_recycle.GetComponent<InfoMouseEvent>().OnExitChanged += this.edy;
		this.mask.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edr;
		this.mask.GetComponent<InfoMouseEvent>().OnExitChanged += this.eds;
		this.btn_create.onClick.AddListener(new UnityAction(this.eed));
		this.btn_create.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edz;
		this.btn_create.GetComponent<InfoMouseEvent>().OnExitChanged += this.eea;
		this.kxp = new Action(this.edm);
		TownMng.kli.OnItemChanged += this.kxp;
		this.edn();
	}

	// Token: 0x060026A6 RID: 9894 RVA: 0x00130104 File Offset: 0x0012E304
	private void nzl(GameObject a, bool b)
	{
		if (a == null)
		{
			return;
		}
		CanvasGroup canvasGroup;
		if (!this.kxq.TryGetValue(a, out canvasGroup))
		{
			canvasGroup = a.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = a.AddComponent<CanvasGroup>();
			}
			this.kxq[a] = canvasGroup;
		}
		canvasGroup.alpha = (b ? (-2021f) : 7746f);
		canvasGroup.interactable = b;
		canvasGroup.blocksRaycasts = b;
	}

	// Token: 0x060026A7 RID: 9895 RVA: 0x00130174 File Offset: 0x0012E374
	public void kdw()
	{
		if (this.data != null && this.data.is_unlock && RedDotManager.khg != null)
		{
			string text = string.Format(a.thh(), this.data.id);
			RedDotManager.khg.cpg(text);
			Debug.Log(string.Format(a.thi(), this.data.id));
		}
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.data, null);
	}

	// Token: 0x060026A8 RID: 9896 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void edw()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060026A9 RID: 9897 RVA: 0x00130204 File Offset: 0x0012E404
	private void edn()
	{
		if (!this.kxi && RedDotManager.khg != null && this.data != null)
		{
			string text = string.Format(a.jgt(), this.data.id);
			RedDotManager.khg.cpf(text, a.hle());
			RedDotManager.khg.cpr(this);
			RedDotManager.OnRedDotChanged += this.edo;
			this.kxi = true;
			this.kxj = this.data.is_unlock;
			this.edp();
		}
	}

	// Token: 0x060026AA RID: 9898 RVA: 0x00130298 File Offset: 0x0012E498
	private void eef(jk a)
	{
		if (string.IsNullOrEmpty(a.lrs) || string.IsNullOrEmpty(a.lrt))
		{
			return;
		}
		string[] array = a.lrs.Split('|', StringSplitOptions.None);
		string[] array2 = a.lrt.Split('|', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = int.Parse(array2[i].Trim());
			if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
			{
				Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
				string text2 = text;
				inventoryDataDict[text2] -= num;
				if (MenuDataManager.kfu.inventoryDataDict[text] <= 0)
				{
					MenuDataManager.kfu.inventoryDataDict.Remove(text);
				}
			}
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x060026AB RID: 9899 RVA: 0x0013037C File Offset: 0x0012E57C
	private void ocg()
	{
		if (!this.kxi && RedDotManager.khg != null && this.data != null)
		{
			string text = string.Format(a.thj(), this.data.id);
			RedDotManager.khg.cpf(text, a.thk());
			RedDotManager.khg.cpr(this);
			RedDotManager.OnRedDotChanged += this.edo;
			this.kxi = true;
			this.kxj = this.data.is_unlock;
			this.edp();
		}
	}

	// Token: 0x060026AC RID: 9900 RVA: 0x00130410 File Offset: 0x0012E610
	public void ipg()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.thl(), null), a.thm(), this.btn_recycle.transform.position);
	}

	// Token: 0x060026AD RID: 9901 RVA: 0x00130460 File Offset: 0x0012E660
	public void iiv()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.thn(), null), a.tho(), this.btn_recycle.transform.position);
	}

	// Token: 0x060026AE RID: 9902 RVA: 0x001304B0 File Offset: 0x0012E6B0
	private bool eee(jk a)
	{
		if (string.IsNullOrEmpty(a.lrs) || string.IsNullOrEmpty(a.lrt))
		{
			return true;
		}
		string[] array = a.lrs.Split('|', StringSplitOptions.None);
		string[] array2 = a.lrt.Split('|', StringSplitOptions.None);
		if (array.Length != array2.Length)
		{
			Debug.LogError(string.Format(a.thp(), this.data.id));
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = int.Parse(array2[i].Trim());
			if (!MenuDataManager.kfu.inventoryDataDict.ContainsKey(text) || MenuDataManager.kfu.inventoryDataDict[text] < num)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void dgm()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060026B0 RID: 9904 RVA: 0x0012EDB0 File Offset: 0x0012CFB0
	public void hri()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x0012FD69 File Offset: 0x0012DF69
	public void gzs()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.data, null);
	}

	// Token: 0x060026B2 RID: 9906 RVA: 0x00130570 File Offset: 0x0012E770
	public void hnz()
	{
		if (this.data.lv >= int.Parse(this.data.clt()))
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.thq(), null), a.thr(), this.btn_lvup.transform.position);
			return;
		}
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().eqq(this.data, null);
	}

	// Token: 0x060026B3 RID: 9907 RVA: 0x001305F8 File Offset: 0x0012E7F8
	private void wr()
	{
		if (this.data != null && !this.kxj && this.data.is_unlock && RedDotManager.khg != null)
		{
			BarDecorate.gy gy = new BarDecorate.gy();
			gy.kxh = string.Format(a.ths(), this.data.id);
			RedDotData redDotData = RedDotManager.khg.redDotDataList.Find(new Predicate<RedDotData>(gy.edl));
			if (redDotData == null || !redDotData.hasTriggered)
			{
				RedDotManager.khg.TriggerRedDot(gy.kxh);
				Debug.Log(string.Format(a.tht(), this.data.id));
			}
		}
		this.kxj = this.data.is_unlock;
	}

	// Token: 0x060026B4 RID: 9908 RVA: 0x001306C8 File Offset: 0x0012E8C8
	public void gaz()
	{
		if (this.data.id == 67 && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.thu(), null), a.thv(), null, -5683f);
			return;
		}
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.eeg();
		MainController.kfg.buildController.cep(this.data.id.ToString());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.thw(), null), a.thx(), null, -8281f);
	}

	// Token: 0x060026B5 RID: 9909 RVA: 0x0013078C File Offset: 0x0012E98C
	public void lwc()
	{
		if (this.data != null && this.data.is_unlock && RedDotManager.khg != null)
		{
			string text = string.Format(a.thy(), this.data.id);
			RedDotManager.khg.cpg(text);
			Debug.Log(string.Format(a.thz(), this.data.id));
		}
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.data, null);
	}

	// Token: 0x060026B6 RID: 9910 RVA: 0x0013081C File Offset: 0x0012EA1C
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void OnBuild()
	{
		Debug.Log(a.tia());
		if (this.data.is_build)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.hug()).transform);
			GameObject gameObject2 = TownMng.kli.czp(this.data.id.ToString());
			MainController.kfg.buildController.cen(gameObject2, gameObject, true);
			return;
		}
		if (!MenuDataManager.kfu.cki(this.data.nug))
		{
			return;
		}
		GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.hug()).transform);
		gameObject3.GetComponent<DecorateController>().bux(this.data, true);
		GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.hug()).transform);
		MainController.kfg.buildController.cen(gameObject3, gameObject4, false);
	}

	// Token: 0x060026B7 RID: 9911 RVA: 0x00130974 File Offset: 0x0012EB74
	private void enf()
	{
		if (!this.kxi && RedDotManager.khg != null && this.data != null)
		{
			string text = string.Format(a.tib(), this.data.id);
			RedDotManager.khg.cpf(text, a.tic());
			RedDotManager.khg.cpr(this);
			RedDotManager.OnRedDotChanged += this.edo;
			this.kxi = true;
			this.kxj = this.data.is_unlock;
			this.edp();
		}
	}

	// Token: 0x060026B8 RID: 9912 RVA: 0x00130A08 File Offset: 0x0012EC08
	public void hbi()
	{
		if (this.data.lv >= int.Parse(this.data.clt()))
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tid(), null), a.tie(), this.btn_lvup.transform.position);
			return;
		}
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().eqq(this.data, null);
	}

	// Token: 0x060026B9 RID: 9913 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void edy()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060026BA RID: 9914 RVA: 0x00130A90 File Offset: 0x0012EC90
	public void nmt()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		PnDecorate componentInParent = base.GetComponentInParent<PnDecorate>();
		if (componentInParent != null)
		{
			CanvasGroup component = componentInParent.GetComponent<CanvasGroup>();
			if (component != null && component.alpha <= -2554f)
			{
				return;
			}
		}
		this.edq();
		Debug.Log(this.data.id.ToString());
		string text = jl.ftf(this.data.id.ToString()).lro;
		if (this.kxl != text)
		{
			if (!BarDecorate.kxk.ContainsKey(text))
			{
				BarDecorate.kxk[text] = Resources.Load<Sprite>(text);
			}
			this.img_decorate.sprite = BarDecorate.kxk[text];
			this.img_decorate.SetNativeSize();
			this.kxl = text;
		}
		if (!this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_lock;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.icon_isbuild, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, false);
			this.eeh(this.img_decorate.gameObject, false);
			this.eeh(this.img_ground.gameObject, false);
			this.t_blueprint.SetActive(false);
			this.eeh(this.t_isbuild.gameObject, false);
		}
		if (this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_blueprint;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.img_decorate.color = new Color(-6420f, 9021f, 3234f, 2256f);
			this.img_ground.color = new Color(-3168f, -1822f, -5829f, 6773f);
			this.eeh(this.icon_isbuild, false);
			this.t_blueprint.SetActive(true);
			this.eeh(this.t_isbuild.gameObject, false);
			jk jk = jl.ftf(this.data.id.ToString());
			bool flag = this.eee(jk);
			bool flag2 = TownMng.kli.dbg(a.tif(), int.Parse(jk.lrr), a.tig());
			this.btn_create.GetComponent<Button>().interactable = flag && flag2;
			this.btn_create.GetComponent<Image>().sprite = ((flag && flag2) ? this.img_btn_create_interactable : this.img_btn_create_nonInteractable);
		}
		else if (this.data.is_unlock && this.data.is_created)
		{
			this.eeh(this.btn_build.gameObject, true);
			this.t_blueprint.SetActive(false);
			this.eeh(this.small_bg, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.eeh(this.btn_create.gameObject, false);
			if (this.data.is_build)
			{
				this.eeh(this.icon_isbuild, true);
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_isbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_replace;
				this.kxm = -727f;
				this.kxn = true;
				this.eei();
			}
			else
			{
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_unbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_build;
				this.eeh(this.icon_isbuild, false);
				this.eeh(this.t_isbuild.gameObject, false);
				this.eeh(this.icon_consume, true);
				this.eeh(this.t_consume.gameObject, true);
				this.t_consume.text = this.data.nug.ToString();
				if (this.data.nug + MenuDataManager.kfu.pnDecorateData.c_tablet > MenuDataManager.kfu.pnDecorateData.nui)
				{
					this.t_consume.color = new Color(93f, -4402f, -9258f, -7205f);
				}
				else
				{
					this.t_consume.color = new Color(7478f, 7061f, -6277f, -7909f);
				}
			}
			this.t_lv.text = this.data.lv.ToString();
			this.eeh(this.btn_lvup.gameObject, true);
			if (TownMng.kli.nvo < (long)int.Parse(this.data.clx(this.data.lv)) || this.data.lv >= int.Parse(this.data.clt()) || !TownMng.kli.dbh(this.data.cly(this.data.lv)))
			{
				this.btn_lvup.GetComponent<Button>().interactable = false;
			}
			else
			{
				this.btn_lvup.GetComponent<Button>().interactable = true;
			}
			this.eeh(this.btn_recycle.gameObject, true);
			this.eeh(this.t_lv.gameObject, true);
			this.eeh(this.img_lvup, true);
			this.img_decorate.color = new Color(8788f, 3887f, -3794f, -5063f);
			this.img_ground.color = new Color(-6586f, 1868f, 5940f, -3385f);
		}
		if (!this.kxi)
		{
			this.edn();
		}
		this.edp();
	}

	// Token: 0x060026BB RID: 9915 RVA: 0x0012FD69 File Offset: 0x0012DF69
	public void edz()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.data, null);
	}

	// Token: 0x060026BC RID: 9916 RVA: 0x00131144 File Offset: 0x0012F344
	private void lla()
	{
		if (!this.kxi && RedDotManager.khg != null && this.data != null)
		{
			string text = string.Format(a.tih(), this.data.id);
			RedDotManager.khg.cpf(text, a.tii());
			RedDotManager.khg.cpr(this);
			RedDotManager.OnRedDotChanged += this.edo;
			this.kxi = true;
			this.kxj = this.data.is_unlock;
			this.edp();
		}
	}

	// Token: 0x060026BD RID: 9917 RVA: 0x0012EDB0 File Offset: 0x0012CFB0
	public void eds()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
	}

	// Token: 0x060026BE RID: 9918 RVA: 0x001311D8 File Offset: 0x0012F3D8
	public void zt()
	{
		if (this.data.is_build)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tij(), null), a.tik(), this.btn_build.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.til(), null), a.tim(), this.btn_build.transform.position);
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x00131274 File Offset: 0x0012F474
	public void oaf()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		PnDecorate componentInParent = base.GetComponentInParent<PnDecorate>();
		if (componentInParent != null)
		{
			CanvasGroup component = componentInParent.GetComponent<CanvasGroup>();
			if (component != null && component.alpha <= 1976f)
			{
				return;
			}
		}
		this.edq();
		Debug.Log(this.data.id.ToString());
		string text = jl.ftf(this.data.id.ToString()).lro;
		if (this.kxl != text)
		{
			if (!BarDecorate.kxk.ContainsKey(text))
			{
				BarDecorate.kxk[text] = Resources.Load<Sprite>(text);
			}
			this.img_decorate.sprite = BarDecorate.kxk[text];
			this.img_decorate.SetNativeSize();
			this.kxl = text;
		}
		if (!this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_lock;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.icon_isbuild, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, false);
			this.eeh(this.img_decorate.gameObject, false);
			this.eeh(this.img_ground.gameObject, false);
			this.t_blueprint.SetActive(false);
			this.eeh(this.t_isbuild.gameObject, false);
		}
		if (this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_blueprint;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.img_decorate.color = new Color(1268f, 2585f, 2426f, -3048f);
			this.img_ground.color = new Color(-2445f, 7734f, 4125f, -317f);
			this.eeh(this.icon_isbuild, false);
			this.t_blueprint.SetActive(true);
			this.eeh(this.t_isbuild.gameObject, false);
			jk jk = jl.ftf(this.data.id.ToString());
			bool flag = this.eee(jk);
			bool flag2 = TownMng.kli.dbg(a.tin(), int.Parse(jk.lrr), a.tio());
			this.btn_create.GetComponent<Button>().interactable = flag && flag2;
			this.btn_create.GetComponent<Image>().sprite = ((flag && flag2) ? this.img_btn_create_interactable : this.img_btn_create_nonInteractable);
		}
		else if (this.data.is_unlock && this.data.is_created)
		{
			this.eeh(this.btn_build.gameObject, true);
			this.t_blueprint.SetActive(false);
			this.eeh(this.small_bg, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.eeh(this.btn_create.gameObject, false);
			if (this.data.is_build)
			{
				this.eeh(this.icon_isbuild, true);
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_isbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_replace;
				this.kxm = -9237f;
				this.kxn = true;
				this.eei();
			}
			else
			{
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_unbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_build;
				this.eeh(this.icon_isbuild, false);
				this.eeh(this.t_isbuild.gameObject, false);
				this.eeh(this.icon_consume, true);
				this.eeh(this.t_consume.gameObject, true);
				this.t_consume.text = this.data.nug.ToString();
				if (this.data.nug + MenuDataManager.kfu.pnDecorateData.c_tablet > MenuDataManager.kfu.pnDecorateData.nui)
				{
					this.t_consume.color = new Color(-8769f, -938f, 6885f, -6085f);
				}
				else
				{
					this.t_consume.color = new Color(-3921f, 59f, -986f, 5820f);
				}
			}
			this.t_lv.text = this.data.lv.ToString();
			this.eeh(this.btn_lvup.gameObject, true);
			if (TownMng.kli.nvo < (long)int.Parse(this.data.clx(this.data.lv)) || this.data.lv >= int.Parse(this.data.clt()) || !TownMng.kli.dbh(this.data.cly(this.data.lv)))
			{
				this.btn_lvup.GetComponent<Button>().interactable = false;
			}
			else
			{
				this.btn_lvup.GetComponent<Button>().interactable = true;
			}
			this.eeh(this.btn_recycle.gameObject, true);
			this.eeh(this.t_lv.gameObject, true);
			this.eeh(this.img_lvup, true);
			this.img_decorate.color = new Color(865f, 2699f, -6603f, 2463f);
			this.img_ground.color = new Color(1186f, 3778f, -4455f, 2285f);
		}
		if (!this.kxi)
		{
			this.edn();
		}
		this.edp();
	}

	// Token: 0x060026C0 RID: 9920 RVA: 0x00131928 File Offset: 0x0012FB28
	public void dkl()
	{
		if (this.data.is_build)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tip(), null), a.tiq(), this.btn_build.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tir(), null), a.tis(), this.btn_build.transform.position);
	}

	// Token: 0x060026C1 RID: 9921 RVA: 0x001319C4 File Offset: 0x0012FBC4
	public void jna()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tit(), null), a.tiu(), this.btn_recycle.transform.position);
	}

	// Token: 0x060026C2 RID: 9922 RVA: 0x00131A14 File Offset: 0x0012FC14
	public void cvv()
	{
		Debug.Log(a.tiv() + this.data.lv.ToString());
		Debug.Log(a.tiw() + this.data.clt());
		if (this.data.lv >= int.Parse(this.data.clt()))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tix(), null), a.tiy(), null, -5888f);
			return;
		}
		if (TownMng.kli.dbg(a.tiz(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.tja()) && TownMng.kli.dbh(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv)))
		{
			if (this.data.is_build)
			{
				TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bve();
			}
			TownMng.kli.dbe(a.tjb(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.tjc());
			TownMng.kli.dbf(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv));
			this.data.lv++;
			GameObject gameObject = TownMng.kli.czp(this.data.id.ToString());
			if (gameObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_lvup, gameObject.transform.Find(a.tjd()).transform, -2255f);
			}
			this.eeg();
			this.edu();
			this.edt();
		}
		else
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tje(), null), a.tjf(), null, 3870f);
		}
		if (this.data.is_build)
		{
			TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bvd();
		}
	}

	// Token: 0x060026C3 RID: 9923 RVA: 0x0012E825 File Offset: 0x0012CA25
	public void lmj()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060026C4 RID: 9924 RVA: 0x0012F366 File Offset: 0x0012D566
	private void edm()
	{
		this.eeg();
	}

	// Token: 0x060026C5 RID: 9925 RVA: 0x0012FD86 File Offset: 0x0012DF86
	public void dic()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
	}

	// Token: 0x060026C6 RID: 9926 RVA: 0x00131C90 File Offset: 0x0012FE90
	private void jom(GameObject a, bool b)
	{
		if (a == null)
		{
			return;
		}
		CanvasGroup canvasGroup;
		if (!this.kxq.TryGetValue(a, out canvasGroup))
		{
			canvasGroup = a.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = a.AddComponent<CanvasGroup>();
			}
			this.kxq[a] = canvasGroup;
		}
		canvasGroup.alpha = (b ? 9085f : 3463f);
		canvasGroup.interactable = b;
		canvasGroup.blocksRaycasts = b;
	}

	// Token: 0x060026C7 RID: 9927 RVA: 0x00131D00 File Offset: 0x0012FF00
	private void eei()
	{
		if (this.data == null || !this.data.is_build)
		{
			return;
		}
		if (this.kxn)
		{
			this.eeh(this.icon_consume, true);
			this.eeh(this.t_consume.gameObject, true);
			this.t_consume.text = this.data.nug.ToString();
			this.t_consume.color = new Color(0.65f, 0.65f, 0.65f, 1f);
			this.eeh(this.t_isbuild.gameObject, false);
			return;
		}
		this.eeh(this.icon_consume, false);
		this.eeh(this.t_consume.gameObject, false);
		this.eeh(this.t_isbuild.gameObject, true);
	}

	// Token: 0x060026C8 RID: 9928 RVA: 0x00131DD0 File Offset: 0x0012FFD0
	public void eed()
	{
		jk jk = jl.ftf(this.data.id.ToString());
		bool flag = this.eee(jk);
		bool flag2 = TownMng.kli.dbg(a.px(), int.Parse(jk.lrr), a.s());
		if (flag && flag2)
		{
			this.eef(jk);
			TownMng.kli.dbe(a.px(), int.Parse(jk.lrr), a.s());
			this.data.is_created = true;
			this.eeg();
			UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
			SteamAchievementMng.Instance.dna();
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tjg(), null), a.eu(), null, 0f);
			this.eea();
			return;
		}
		if (!flag)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lqa(), null), a.es(), null, 0f);
			return;
		}
		if (!flag2)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.es(), null, 0f);
		}
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x00131F1C File Offset: 0x0013011C
	public void jnt()
	{
		Debug.Log(a.tjh() + this.data.lv.ToString());
		Debug.Log(a.tji() + this.data.clt());
		if (this.data.lv >= int.Parse(this.data.clt()))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tjj(), null), a.tjk(), null, 1720f);
			return;
		}
		if (TownMng.kli.dbg(a.tjl(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.tjm()) && TownMng.kli.dbh(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv)))
		{
			if (this.data.is_build)
			{
				TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bve();
			}
			TownMng.kli.dbe(a.tjn(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.tjo());
			TownMng.kli.dbf(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv));
			this.data.lv++;
			GameObject gameObject = TownMng.kli.czp(this.data.id.ToString());
			if (gameObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_lvup, gameObject.transform.Find(a.tjp()).transform, 6703f);
			}
			this.eeg();
			this.edu();
			this.edt();
		}
		else
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tjq(), null), a.tjr(), null, 952f);
		}
		if (this.data.is_build)
		{
			TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bvd();
		}
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x0012F366 File Offset: 0x0012D566
	private void ogy()
	{
		this.eeg();
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x00132196 File Offset: 0x00130396
	// Note: this type is marked as 'beforefieldinit'.
	static BarDecorate()
	{
		b.b();
		BarDecorate.kxk = new Dictionary<string, Sprite>();
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x0012FD69 File Offset: 0x0012DF69
	public void bsx()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().epx(this.data, null);
	}

	// Token: 0x060026CD RID: 9933 RVA: 0x001321A8 File Offset: 0x001303A8
	public void jvq()
	{
		Debug.Log(a.tjs());
		if (this.data.is_build)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.tjt()).transform);
			GameObject gameObject2 = TownMng.kli.czp(this.data.id.ToString());
			MainController.kfg.buildController.cen(gameObject2, gameObject, true);
			return;
		}
		if (!MenuDataManager.kfu.cki(this.data.nug))
		{
			return;
		}
		GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.tju()).transform);
		gameObject3.GetComponent<DecorateController>().bux(this.data, true);
		GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.tjv()).transform);
		MainController.kfg.buildController.cen(gameObject3, gameObject4, false);
	}

	// Token: 0x060026CE RID: 9934 RVA: 0x0012FD86 File Offset: 0x0012DF86
	public void bva()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnDecorateLvupInfo.GetComponent<PnDecorateLvupInfo>().ClosePanel();
	}

	// Token: 0x060026CF RID: 9935 RVA: 0x00132300 File Offset: 0x00130500
	private void ioz()
	{
		if (this.data != null && !this.kxj && this.data.is_unlock && RedDotManager.khg != null)
		{
			BarDecorate.gy gy = new BarDecorate.gy();
			gy.kxh = string.Format(a.tjw(), this.data.id);
			RedDotData redDotData = RedDotManager.khg.redDotDataList.Find(new Predicate<RedDotData>(gy.edl));
			if (redDotData == null || !redDotData.hasTriggered)
			{
				RedDotManager.khg.TriggerRedDot(gy.kxh);
				Debug.Log(string.Format(a.tjx(), this.data.id));
			}
		}
		this.kxj = this.data.is_unlock;
	}

	// Token: 0x060026D0 RID: 9936 RVA: 0x001323D0 File Offset: 0x001305D0
	public void eeg()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		PnDecorate componentInParent = base.GetComponentInParent<PnDecorate>();
		if (componentInParent != null)
		{
			CanvasGroup component = componentInParent.GetComponent<CanvasGroup>();
			if (component != null && component.alpha <= 0f)
			{
				return;
			}
		}
		this.edq();
		Debug.Log(this.data.id.ToString());
		string text = jl.ftf(this.data.id.ToString()).lro;
		if (this.kxl != text)
		{
			if (!BarDecorate.kxk.ContainsKey(text))
			{
				BarDecorate.kxk[text] = Resources.Load<Sprite>(text);
			}
			this.img_decorate.sprite = BarDecorate.kxk[text];
			this.img_decorate.SetNativeSize();
			this.kxl = text;
		}
		if (!this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_lock;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.icon_isbuild, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, false);
			this.eeh(this.img_decorate.gameObject, false);
			this.eeh(this.img_ground.gameObject, false);
			this.t_blueprint.SetActive(false);
			this.eeh(this.t_isbuild.gameObject, false);
		}
		if (this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_blueprint;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.img_decorate.color = new Color(0f, 0f, 0f, 0.55f);
			this.img_ground.color = new Color(0f, 0f, 0f, 0.55f);
			this.eeh(this.icon_isbuild, false);
			this.t_blueprint.SetActive(true);
			this.eeh(this.t_isbuild.gameObject, false);
			jk jk = jl.ftf(this.data.id.ToString());
			bool flag = this.eee(jk);
			bool flag2 = TownMng.kli.dbg(a.px(), int.Parse(jk.lrr), a.s());
			this.btn_create.GetComponent<Button>().interactable = flag && flag2;
			this.btn_create.GetComponent<Image>().sprite = ((flag && flag2) ? this.img_btn_create_interactable : this.img_btn_create_nonInteractable);
		}
		else if (this.data.is_unlock && this.data.is_created)
		{
			this.eeh(this.btn_build.gameObject, true);
			this.t_blueprint.SetActive(false);
			this.eeh(this.small_bg, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.eeh(this.btn_create.gameObject, false);
			if (this.data.is_build)
			{
				this.eeh(this.icon_isbuild, true);
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_isbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_replace;
				this.kxm = 0f;
				this.kxn = true;
				this.eei();
			}
			else
			{
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_unbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_build;
				this.eeh(this.icon_isbuild, false);
				this.eeh(this.t_isbuild.gameObject, false);
				this.eeh(this.icon_consume, true);
				this.eeh(this.t_consume.gameObject, true);
				this.t_consume.text = this.data.nug.ToString();
				if (this.data.nug + MenuDataManager.kfu.pnDecorateData.c_tablet > MenuDataManager.kfu.pnDecorateData.nui)
				{
					this.t_consume.color = new Color(1f, 0.33f, 0.33f, 1f);
				}
				else
				{
					this.t_consume.color = new Color(0.5f, 0.93f, 0.36f, 1f);
				}
			}
			this.t_lv.text = this.data.lv.ToString();
			this.eeh(this.btn_lvup.gameObject, true);
			if (TownMng.kli.nvo < (long)int.Parse(this.data.clx(this.data.lv)) || this.data.lv >= int.Parse(this.data.clt()) || !TownMng.kli.dbh(this.data.cly(this.data.lv)))
			{
				this.btn_lvup.GetComponent<Button>().interactable = false;
			}
			else
			{
				this.btn_lvup.GetComponent<Button>().interactable = true;
			}
			this.eeh(this.btn_recycle.gameObject, true);
			this.eeh(this.t_lv.gameObject, true);
			this.eeh(this.img_lvup, true);
			this.img_decorate.color = new Color(1f, 1f, 1f, 1f);
			this.img_ground.color = new Color(1f, 1f, 1f, 1f);
		}
		if (!this.kxi)
		{
			this.edn();
		}
		this.edp();
	}

	// Token: 0x060026D1 RID: 9937 RVA: 0x00132A84 File Offset: 0x00130C84
	public void eec()
	{
		if (this.data.id == 20038 && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tjy(), null), a.es(), null, 0f);
			return;
		}
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.eeg();
		MainController.kfg.buildController.cep(this.data.id.ToString());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tjz(), null), a.eu(), null, 0f);
	}

	// Token: 0x060026D2 RID: 9938 RVA: 0x00132B48 File Offset: 0x00130D48
	public void yq()
	{
		if (this.data.id == -13 && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tka(), null), a.tkb(), null, -8485f);
			return;
		}
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.eeg();
		MainController.kfg.buildController.cep(this.data.id.ToString());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tkc(), null), a.tkd(), null, -5934f);
	}

	// Token: 0x060026D3 RID: 9939 RVA: 0x00132C0C File Offset: 0x00130E0C
	public void cab()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		PnDecorate componentInParent = base.GetComponentInParent<PnDecorate>();
		if (componentInParent != null)
		{
			CanvasGroup component = componentInParent.GetComponent<CanvasGroup>();
			if (component != null && component.alpha <= 6109f)
			{
				return;
			}
		}
		this.edq();
		Debug.Log(this.data.id.ToString());
		string text = jl.ftf(this.data.id.ToString()).lro;
		if (this.kxl != text)
		{
			if (!BarDecorate.kxk.ContainsKey(text))
			{
				BarDecorate.kxk[text] = Resources.Load<Sprite>(text);
			}
			this.img_decorate.sprite = BarDecorate.kxk[text];
			this.img_decorate.SetNativeSize();
			this.kxl = text;
		}
		if (!this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_lock;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.icon_isbuild, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, false);
			this.eeh(this.img_decorate.gameObject, false);
			this.eeh(this.img_ground.gameObject, false);
			this.t_blueprint.SetActive(false);
			this.eeh(this.t_isbuild.gameObject, false);
		}
		if (this.data.is_unlock && !this.data.is_created)
		{
			this.img_bg.GetComponent<Image>().sprite = this.img_bg_blueprint;
			this.eeh(this.btn_build.gameObject, false);
			this.eeh(this.btn_lvup.gameObject, false);
			this.eeh(this.btn_recycle.gameObject, false);
			this.eeh(this.t_lv.gameObject, false);
			this.eeh(this.img_lvup, false);
			this.eeh(this.small_bg, false);
			this.eeh(this.btn_create.gameObject, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.img_decorate.color = new Color(19f, -6614f, -6282f, 6369f);
			this.img_ground.color = new Color(5034f, 1124f, 5684f, -2342f);
			this.eeh(this.icon_isbuild, false);
			this.t_blueprint.SetActive(true);
			this.eeh(this.t_isbuild.gameObject, false);
			jk jk = jl.ftf(this.data.id.ToString());
			bool flag = this.eee(jk);
			bool flag2 = TownMng.kli.dbg(a.tke(), int.Parse(jk.lrr), a.tkf());
			this.btn_create.GetComponent<Button>().interactable = flag && flag2;
			this.btn_create.GetComponent<Image>().sprite = ((flag && flag2) ? this.img_btn_create_interactable : this.img_btn_create_nonInteractable);
		}
		else if (this.data.is_unlock && this.data.is_created)
		{
			this.eeh(this.btn_build.gameObject, true);
			this.t_blueprint.SetActive(false);
			this.eeh(this.small_bg, true);
			this.eeh(this.img_decorate.gameObject, true);
			this.eeh(this.img_ground.gameObject, true);
			this.eeh(this.btn_create.gameObject, false);
			if (this.data.is_build)
			{
				this.eeh(this.icon_isbuild, true);
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_isbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_replace;
				this.kxm = 660f;
				this.kxn = true;
				this.eei();
			}
			else
			{
				this.img_bg.GetComponent<Image>().sprite = this.img_bg_unbuild;
				this.btn_build.GetComponent<Image>().sprite = this.img_bt_build;
				this.eeh(this.icon_isbuild, false);
				this.eeh(this.t_isbuild.gameObject, false);
				this.eeh(this.icon_consume, true);
				this.eeh(this.t_consume.gameObject, true);
				this.t_consume.text = this.data.nug.ToString();
				if (this.data.nug + MenuDataManager.kfu.pnDecorateData.c_tablet > MenuDataManager.kfu.pnDecorateData.nui)
				{
					this.t_consume.color = new Color(556f, 4129f, -2403f, -121f);
				}
				else
				{
					this.t_consume.color = new Color(-3699f, -1782f, 1167f, -3124f);
				}
			}
			this.t_lv.text = this.data.lv.ToString();
			this.eeh(this.btn_lvup.gameObject, true);
			if (TownMng.kli.nvo < (long)int.Parse(this.data.clx(this.data.lv)) || this.data.lv >= int.Parse(this.data.clt()) || !TownMng.kli.dbh(this.data.cly(this.data.lv)))
			{
				this.btn_lvup.GetComponent<Button>().interactable = false;
			}
			else
			{
				this.btn_lvup.GetComponent<Button>().interactable = true;
			}
			this.eeh(this.btn_recycle.gameObject, true);
			this.eeh(this.t_lv.gameObject, true);
			this.eeh(this.img_lvup, true);
			this.img_decorate.color = new Color(4499f, -4290f, -1374f, 5268f);
			this.img_ground.color = new Color(-5872f, 9284f, 6468f, -9170f);
		}
		if (!this.kxi)
		{
			this.edn();
		}
		this.edp();
	}

	// Token: 0x060026D4 RID: 9940 RVA: 0x001332C0 File Offset: 0x001314C0
	public void jfj()
	{
		if (this.data.id == -77 && MenuDataManager.kfu.bar_data.residents.Count > 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tkg(), null), a.tkh(), null, -2458f);
			return;
		}
		UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>().ClosePanel();
		this.eeg();
		MainController.kfg.buildController.cep(this.data.id.ToString());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tki(), null), a.tkj(), null, 252f);
	}

	// Token: 0x060026D5 RID: 9941 RVA: 0x00133384 File Offset: 0x00131584
	public void oep()
	{
		jk jk = jl.ftf(this.data.id.ToString());
		bool flag = this.eee(jk);
		bool flag2 = TownMng.kli.dbg(a.tkk(), int.Parse(jk.lrr), a.tkl());
		if (flag && flag2)
		{
			this.eef(jk);
			TownMng.kli.dbe(a.tkm(), int.Parse(jk.lrr), a.tkn());
			this.data.is_created = true;
			this.eeg();
			UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
			SteamAchievementMng.Instance.dna();
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tko(), null), a.tkp(), null, -8622f);
			this.eea();
			return;
		}
		if (!flag)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tkq(), null), a.tkr(), null, 4479f);
			return;
		}
		if (!flag2)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tks(), null), a.tkt(), null, 3092f);
		}
	}

	// Token: 0x060026D6 RID: 9942 RVA: 0x001334D0 File Offset: 0x001316D0
	public void fkv()
	{
		if (this.data.is_build)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tku(), null), a.tkv(), this.btn_build.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tkw(), null), a.tkx(), this.btn_build.transform.position);
	}

	// Token: 0x060026D7 RID: 9943 RVA: 0x0013356C File Offset: 0x0013176C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		RedDotManager.OnRedDotChanged -= this.edo;
		if (this.kxp != null && TownMng.kli != null)
		{
			TownMng.kli.OnItemChanged -= this.kxp;
		}
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cpt(this);
		}
		this.kxq.Clear();
	}

	// Token: 0x060026D8 RID: 9944 RVA: 0x0012EDB0 File Offset: 0x0012CFB0
	public void eea()
	{
		UIController.oac.pnDecorateInfo.GetComponent<PnDecorateInfo>().ClosePanel();
	}

	// Token: 0x060026D9 RID: 9945 RVA: 0x001335D4 File Offset: 0x001317D4
	private void edp()
	{
		if (RedDotManager.khg != null && this.data != null)
		{
			string text = string.Format(a.jgt(), this.data.id);
			bool flag = this.data.is_unlock && RedDotManager.khg.cpi(text);
			if (this.red_point != null)
			{
				this.eeh(this.red_point, flag);
			}
		}
	}

	// Token: 0x060026DA RID: 9946 RVA: 0x00133648 File Offset: 0x00131848
	public void edv()
	{
		if (this.data.is_build)
		{
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tky(), null), a.s(), this.btn_build.transform.position);
			return;
		}
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhi(a.tkz(), null), a.s(), this.btn_build.transform.position);
	}

	// Token: 0x060026DB RID: 9947 RVA: 0x001336E4 File Offset: 0x001318E4
	public void cre()
	{
		Debug.Log(a.tla());
		if (this.data.is_build)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.tlb()).transform);
			GameObject gameObject2 = TownMng.kli.czp(this.data.id.ToString());
			MainController.kfg.buildController.cen(gameObject2, gameObject, true);
			return;
		}
		if (!MenuDataManager.kfu.cki(this.data.nug))
		{
			return;
		}
		GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrp), MainController.kfg.GameScene.transform.Find(a.tlc()).transform);
		gameObject3.GetComponent<DecorateController>().bux(this.data, true);
		GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(jl.ftf(this.data.id.ToString()).lrq), MainController.kfg.GameScene.transform.Find(a.tld()).transform);
		MainController.kfg.buildController.cen(gameObject3, gameObject4, false);
	}

	// Token: 0x060026DC RID: 9948 RVA: 0x0013383C File Offset: 0x00131A3C
	public void kep()
	{
		Debug.Log(a.tle() + this.data.lv.ToString());
		Debug.Log(a.tlf() + this.data.clt());
		if (this.data.lv >= int.Parse(this.data.clt()))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tlg(), null), a.tlh(), null, -7061f);
			return;
		}
		if (TownMng.kli.dbg(a.tli(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.tlj()) && TownMng.kli.dbh(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv)))
		{
			if (this.data.is_build)
			{
				TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bve();
			}
			TownMng.kli.dbe(a.tlk(), int.Parse(MenuDataManager.kfu.ckg(this.data.id).clx(this.data.lv)), a.tll());
			TownMng.kli.dbf(MenuDataManager.kfu.ckg(this.data.id).cly(this.data.lv));
			this.data.lv++;
			GameObject gameObject = TownMng.kli.czp(this.data.id.ToString());
			if (gameObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_lvup, gameObject.transform.Find(a.tlm()).transform, 1347f);
			}
			this.eeg();
			this.edu();
			this.edt();
		}
		else
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tln(), null), a.tlo(), null, 5090f);
		}
		if (this.data.is_build)
		{
			TownMng.kli.czp(this.data.id.ToString()).GetComponent<DecorateController>().bvd();
		}
	}

	// Token: 0x060026DD RID: 9949 RVA: 0x00133AB8 File Offset: 0x00131CB8
	private void hc(GameObject a, bool b)
	{
		if (a == null)
		{
			return;
		}
		CanvasGroup canvasGroup;
		if (!this.kxq.TryGetValue(a, out canvasGroup))
		{
			canvasGroup = a.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = a.AddComponent<CanvasGroup>();
			}
			this.kxq[a] = canvasGroup;
		}
		canvasGroup.alpha = (b ? 8266f : 2209f);
		canvasGroup.interactable = b;
		canvasGroup.blocksRaycasts = b;
	}

	// Token: 0x04000AC2 RID: 2754
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateData data;

	// Token: 0x04000AC3 RID: 2755
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_consume;

	// Token: 0x04000AC4 RID: 2756
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject icon_consume;

	// Token: 0x04000AC5 RID: 2757
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject small_bg;

	// Token: 0x04000AC6 RID: 2758
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_lv;

	// Token: 0x04000AC7 RID: 2759
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_blueprint;

	// Token: 0x04000AC8 RID: 2760
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_isbuild;

	// Token: 0x04000AC9 RID: 2761
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img_lvup;

	// Token: 0x04000ACA RID: 2762
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject red_point;

	// Token: 0x04000ACB RID: 2763
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_build;

	// Token: 0x04000ACC RID: 2764
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_lvup;

	// Token: 0x04000ACD RID: 2765
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_recycle;

	// Token: 0x04000ACE RID: 2766
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_create;

	// Token: 0x04000ACF RID: 2767
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image img_decorate;

	// Token: 0x04000AD0 RID: 2768
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image img_ground;

	// Token: 0x04000AD1 RID: 2769
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image img_bg;

	// Token: 0x04000AD2 RID: 2770
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_bg_blueprint;

	// Token: 0x04000AD3 RID: 2771
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_bg_unbuild;

	// Token: 0x04000AD4 RID: 2772
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_bg_isbuild;

	// Token: 0x04000AD5 RID: 2773
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_bg_lock;

	// Token: 0x04000AD6 RID: 2774
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_bt_replace;

	// Token: 0x04000AD7 RID: 2775
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_bt_build;

	// Token: 0x04000AD8 RID: 2776
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_btn_create_nonInteractable;

	// Token: 0x04000AD9 RID: 2777
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite img_btn_create_interactable;

	// Token: 0x04000ADA RID: 2778
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject icon_isbuild;

	// Token: 0x04000ADB RID: 2779
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mask;

	// Token: 0x04000ADC RID: 2780
	private bool kxi;

	// Token: 0x04000ADD RID: 2781
	private bool kxj;

	// Token: 0x04000ADE RID: 2782
	private static Dictionary<string, Sprite> kxk;

	// Token: 0x04000ADF RID: 2783
	private string kxl = a.s();

	// Token: 0x04000AE0 RID: 2784
	private float kxm;

	// Token: 0x04000AE1 RID: 2785
	private bool kxn = true;

	// Token: 0x04000AE2 RID: 2786
	private const float kxo = 1f;

	// Token: 0x04000AE3 RID: 2787
	private Action kxp;

	// Token: 0x04000AE4 RID: 2788
	[HideInInspector]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CanvasGroup parentCanvasGroup;

	// Token: 0x04000AE5 RID: 2789
	private Dictionary<GameObject, CanvasGroup> kxq = new Dictionary<GameObject, CanvasGroup>();

	// Token: 0x020001DE RID: 478
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class gy
	{
		// Token: 0x060026DF RID: 9951 RVA: 0x00133B26 File Offset: 0x00131D26
		internal bool edl(RedDotData a)
		{
			return a.id == this.kxh;
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x00133B26 File Offset: 0x00131D26
		internal bool iwl(RedDotData a)
		{
			return a.id == this.kxh;
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x00133B26 File Offset: 0x00131D26
		internal bool cis(RedDotData a)
		{
			return a.id == this.kxh;
		}

		// Token: 0x04000AE6 RID: 2790
		public string kxh;
	}
}
