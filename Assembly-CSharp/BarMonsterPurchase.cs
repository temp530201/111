using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001E5 RID: 485
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BarMonsterPurchase : MonoBehaviour
{
	// Token: 0x0600276E RID: 10094 RVA: 0x0013C598 File Offset: 0x0013A798
	public void jhc()
	{
		UIController.oac.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
	}

	// Token: 0x0600276F RID: 10095 RVA: 0x0013C5C4 File Offset: 0x0013A7C4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		if (this.nyc)
		{
			UIController.oac.pnLockInfo.GetComponent<PnLockInfo>().exw();
			UIController.oac.pnLockInfo.GetComponent<PnLockInfo>().monster_id = this.monster_id;
			UIController.oac.pnLockInfo.GetComponent<PnLockInfo>().exv(this.condition_id, this.monster_id);
			return;
		}
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().monster_id = this.monster_id;
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().erk();
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().eqz(this.monster_id);
	}

	// Token: 0x06002770 RID: 10096 RVA: 0x0013C670 File Offset: 0x0013A870
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (Time.time - this.kyq >= 0.5f)
		{
			this.kyq = Time.time;
			if (this.egc() && !this.isUnlocked)
			{
				this.ega();
			}
		}
	}

	// Token: 0x06002771 RID: 10097 RVA: 0x0013C6A6 File Offset: 0x0013A8A6
	private void hav(string a)
	{
		if (a == a.tvj() + this.monster_id)
		{
			this.efy();
		}
	}

	// Token: 0x06002772 RID: 10098 RVA: 0x0013C6C6 File Offset: 0x0013A8C6
	private void efx(string a)
	{
		if (a == a.jvp() + this.monster_id)
		{
			this.efy();
		}
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x0013C6E8 File Offset: 0x0013A8E8
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void CanBeUnlockToUnLock()
	{
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogWarning(a.tvk() + this.monster_id + a.tvl());
			return;
		}
		if (!TownMng.kli.nvq[this.monster_id][0])
		{
			return;
		}
		TownMng.kli.nvq[this.monster_id] = new List<bool> { false, false };
		if (RedDotManager.khg != null && !string.IsNullOrEmpty(this.monster_id))
		{
			string text = a.jvp() + this.monster_id;
			RedDotManager.khg.cpg(text);
		}
		this.egb();
		this.isUnlocked = true;
		this.OnMouseExit();
		this.OnMouseEnter();
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x0013C598 File Offset: 0x0013A798
	public void jkb()
	{
		UIController.oac.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
	}

	// Token: 0x06002775 RID: 10101 RVA: 0x0013C7BC File Offset: 0x0013A9BC
	private void iie()
	{
		RedDotManager.OnRedDotChanged -= this.efx;
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cps(this);
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06002776 RID: 10102 RVA: 0x0013C7E7 File Offset: 0x0013A9E7
	// (set) Token: 0x0600278E RID: 10126 RVA: 0x0013DB8C File Offset: 0x0013BD8C
	public bool nyc
	{
		get
		{
			return this.kyl;
		}
		set
		{
			this.kyl = value;
			if (value)
			{
				base.transform.Find(a.tvo()).gameObject.SetActive(false);
				base.transform.Find(a.tvp()).gameObject.SetActive(true);
				return;
			}
			base.transform.Find(a.tvo()).gameObject.SetActive(true);
			base.transform.Find(a.tvp()).gameObject.SetActive(false);
		}
	}

	// Token: 0x06002777 RID: 10103 RVA: 0x0013C7F0 File Offset: 0x0013A9F0
	private void efy()
	{
		if (RedDotManager.khg != null && !string.IsNullOrEmpty(this.monster_id))
		{
			string text = a.jvp() + this.monster_id;
			bool flag = RedDotManager.khg.cpi(text);
			if (this.red_point != null)
			{
				this.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x06002778 RID: 10104 RVA: 0x0013C850 File Offset: 0x0013AA50
	public void egb()
	{
		if (this.isUnlocked)
		{
			return;
		}
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogWarning(a.tvk() + this.monster_id + a.tvm());
			return;
		}
		if (TownMng.kli.nvq[this.monster_id][0])
		{
			base.transform.Find(a.tvn()).gameObject.SetActive(true);
		}
		else
		{
			base.transform.Find(a.tvn()).gameObject.SetActive(false);
		}
		if (TownMng.kli.nvq[this.monster_id][1])
		{
			this.nyc = true;
			base.transform.Find(a.tvo()).gameObject.SetActive(false);
			base.transform.Find(a.tvp()).gameObject.SetActive(true);
		}
		else
		{
			this.nyc = false;
			base.transform.Find(a.tvo()).gameObject.SetActive(true);
			base.transform.Find(a.tvp()).gameObject.SetActive(false);
		}
		this.monster_cost.GetComponent<TextMeshProUGUI>().text = a.lci() + (int.Parse(ld.gpw(this.monster_id).mcd) + int.Parse(ld.gpw(this.monster_id).mbv)).ToString();
		if (this.kyp.TryGetValue(this.monster_id, out this.kyk))
		{
			this.img_monster.GetComponent<Image>().sprite = this.kyk;
		}
		else
		{
			this.kyk = Resources.Load<Sprite>(ld.gpw(this.monster_id).mcc);
			this.kyp[this.monster_id] = this.kyk;
			this.img_monster.GetComponent<Image>().sprite = this.kyk;
		}
		this.img_monster.GetComponent<Image>().SetNativeSize();
		this.efy();
	}

	// Token: 0x06002779 RID: 10105 RVA: 0x0013C7BC File Offset: 0x0013A9BC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		RedDotManager.OnRedDotChanged -= this.efx;
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cps(this);
		}
	}

	// Token: 0x0600277A RID: 10106 RVA: 0x0013CA62 File Offset: 0x0013AC62
	public bool egc()
	{
		return !this.nyc || UnlockConditionMng.kln.dce(this.monster_id).dbz();
	}

	// Token: 0x0600277B RID: 10107 RVA: 0x0013C7BC File Offset: 0x0013A9BC
	private void gqq()
	{
		RedDotManager.OnRedDotChanged -= this.efx;
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cps(this);
		}
	}

	// Token: 0x0600277D RID: 10109 RVA: 0x0013CA62 File Offset: 0x0013AC62
	public bool cik()
	{
		return !this.nyc || UnlockConditionMng.kln.dce(this.monster_id).dbz();
	}

	// Token: 0x0600277E RID: 10110 RVA: 0x0013C7E7 File Offset: 0x0013A9E7
	public bool gtn()
	{
		return this.kyl;
	}

	// Token: 0x0600277F RID: 10111 RVA: 0x0013CAA0 File Offset: 0x0013ACA0
	public void cds()
	{
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogError(a.tvq() + this.monster_id + a.tvr());
			return;
		}
		if (this.kym.isHold || (!TownMng.kli.nvq[this.monster_id][0] && TownMng.kli.nvq[this.monster_id][1]))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.tvs(),
				this.kym.isHold.ToString(),
				a.tvt(),
				TownMng.kli.nvq[this.monster_id][0].ToString(),
				a.tvu(),
				TownMng.kli.nvq[this.monster_id][1].ToString()
			}));
			return;
		}
		if (TownMng.kli.nvq[this.monster_id][0])
		{
			Debug.Log(a.tvv());
			this.CanBeUnlockToUnLock();
			return;
		}
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			Debug.Log(this.monster_id + a.twb());
			this.kym.eyp(this.monster_id);
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tvw(), null), a.tvx(), null, 5379f);
			return;
		}
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().feo();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.tvy(), null), a.tvz(), null, null, -7245f);
		GameObject gameObject = TownMng.kli.czq(this.monster_id, false, a.twa());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fen();
		this.kym.isHold = true;
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x06002780 RID: 10112 RVA: 0x0013C7BC File Offset: 0x0013A9BC
	private void @if()
	{
		RedDotManager.OnRedDotChanged -= this.efx;
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cps(this);
		}
	}

	// Token: 0x06002781 RID: 10113 RVA: 0x0013CD18 File Offset: 0x0013AF18
	public void mag()
	{
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogError(a.twc() + this.monster_id + a.twd());
			return;
		}
		if (this.kym.isHold || (!TownMng.kli.nvq[this.monster_id][0] && TownMng.kli.nvq[this.monster_id][1]))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.twe(),
				this.kym.isHold.ToString(),
				a.twf(),
				TownMng.kli.nvq[this.monster_id][0].ToString(),
				a.twg(),
				TownMng.kli.nvq[this.monster_id][1].ToString()
			}));
			return;
		}
		if (TownMng.kli.nvq[this.monster_id][0])
		{
			Debug.Log(a.twh());
			this.CanBeUnlockToUnLock();
			return;
		}
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			Debug.Log(this.monster_id + a.twn());
			this.kym.eyp(this.monster_id);
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.twi(), null), a.twj(), null, 5812f);
			return;
		}
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().feo();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.twk(), null), a.twl(), null, null, -2242f);
		GameObject gameObject = TownMng.kli.czq(this.monster_id, false, a.twm());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fen();
		this.kym.isHold = true;
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x06002782 RID: 10114 RVA: 0x0013CF90 File Offset: 0x0013B190
	public void iaw()
	{
		if (!this.nyc)
		{
			return;
		}
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogWarning(a.two() + this.monster_id + a.twp());
			return;
		}
		TownMng.kli.nvq[this.monster_id] = new List<bool> { true, true };
		if (RedDotManager.khg != null && !string.IsNullOrEmpty(this.monster_id))
		{
			string text = a.twq() + this.monster_id;
			RedDotManager.khg.TriggerRedDot(text);
		}
		this.egb();
	}

	// Token: 0x06002783 RID: 10115 RVA: 0x0013C598 File Offset: 0x0013A798
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseExit()
	{
		UIController.oac.pnLockInfo.GetComponent<PnLockInfo>().ClosePanel();
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
	}

	// Token: 0x06002784 RID: 10116 RVA: 0x0013D03C File Offset: 0x0013B23C
	public void epl()
	{
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogError(a.twr() + this.monster_id + a.tws());
			return;
		}
		if (this.kym.isHold || (!TownMng.kli.nvq[this.monster_id][0] && TownMng.kli.nvq[this.monster_id][1]))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.twt(),
				this.kym.isHold.ToString(),
				a.twu(),
				TownMng.kli.nvq[this.monster_id][0].ToString(),
				a.twv(),
				TownMng.kli.nvq[this.monster_id][1].ToString()
			}));
			return;
		}
		if (TownMng.kli.nvq[this.monster_id][0])
		{
			Debug.Log(a.tww());
			this.CanBeUnlockToUnLock();
			return;
		}
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			Debug.Log(this.monster_id + a.txc());
			this.kym.eyp(this.monster_id);
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.twx(), null), a.twy(), null, 7150f);
			return;
		}
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().feo();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.twz(), null), a.txa(), null, null, -7337f);
		GameObject gameObject = TownMng.kli.czq(this.monster_id, false, a.txb());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fen();
		this.kym.isHold = true;
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x06002785 RID: 10117 RVA: 0x0013D2B4 File Offset: 0x0013B4B4
	public void ega()
	{
		if (!this.nyc)
		{
			return;
		}
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogWarning(a.tvk() + this.monster_id + a.txd());
			return;
		}
		TownMng.kli.nvq[this.monster_id] = new List<bool> { true, true };
		if (RedDotManager.khg != null && !string.IsNullOrEmpty(this.monster_id))
		{
			string text = a.jvp() + this.monster_id;
			RedDotManager.khg.TriggerRedDot(text);
		}
		this.egb();
	}

	// Token: 0x06002786 RID: 10118 RVA: 0x0013D360 File Offset: 0x0013B560
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Start()
	{
		this.condition_id = a.bca() + this.monster_id;
		if (UnlockConditionMng.kln.dce(this.monster_id) == null)
		{
			Debug.Log(a.txe());
			UnlockConditionMng.kln.AddCondition(this.monster_id, this.condition_id);
		}
		this.efw();
	}

	// Token: 0x06002787 RID: 10119 RVA: 0x0013D3BC File Offset: 0x0013B5BC
	private void efw()
	{
		if (!this.kyn && RedDotManager.khg != null && !string.IsNullOrEmpty(this.monster_id))
		{
			string text = a.jvp() + this.monster_id;
			RedDotManager.khg.cpf(text, a.gy());
			RedDotManager.khg.cpq(this);
			RedDotManager.OnRedDotChanged += this.efx;
			this.kyn = true;
			this.efy();
		}
	}

	// Token: 0x06002788 RID: 10120 RVA: 0x0013D438 File Offset: 0x0013B638
	public void fen()
	{
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogError(a.txf() + this.monster_id + a.txg());
			return;
		}
		if (this.kym.isHold || (!TownMng.kli.nvq[this.monster_id][0] && TownMng.kli.nvq[this.monster_id][1]))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.txh(),
				this.kym.isHold.ToString(),
				a.txi(),
				TownMng.kli.nvq[this.monster_id][0].ToString(),
				a.txj(),
				TownMng.kli.nvq[this.monster_id][1].ToString()
			}));
			return;
		}
		if (TownMng.kli.nvq[this.monster_id][0])
		{
			Debug.Log(a.txk());
			this.CanBeUnlockToUnLock();
			return;
		}
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			Debug.Log(this.monster_id + a.txq());
			this.kym.eyp(this.monster_id);
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.txl(), null), a.txm(), null, 655f);
			return;
		}
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().feo();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.txn(), null), a.txo(), null, null, -7742f);
		GameObject gameObject = TownMng.kli.czq(this.monster_id, false, a.txp());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fen();
		this.kym.isHold = true;
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x06002789 RID: 10121 RVA: 0x0013D6B0 File Offset: 0x0013B8B0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogError(a.tvk() + this.monster_id + a.txr());
			return;
		}
		if (this.kym.isHold || (!TownMng.kli.nvq[this.monster_id][0] && TownMng.kli.nvq[this.monster_id][1]))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.txs(),
				this.kym.isHold.ToString(),
				a.txt(),
				TownMng.kli.nvq[this.monster_id][0].ToString(),
				a.txu(),
				TownMng.kli.nvq[this.monster_id][1].ToString()
			}));
			return;
		}
		if (TownMng.kli.nvq[this.monster_id][0])
		{
			Debug.Log(a.txv());
			this.CanBeUnlockToUnLock();
			return;
		}
		if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			Debug.Log(this.monster_id + a.txx());
			this.kym.eyp(this.monster_id);
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jpp(), null), a.es(), null, 0f);
			return;
		}
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().feo();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.txw(), null), a.hva(), null, null, 480f);
		GameObject gameObject = TownMng.kli.czq(this.monster_id, false, a.bbz());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fen();
		this.kym.isHold = true;
		UIController.oac.pnDropInfo.GetComponent<PnDropInfo>().ClosePanel();
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x0600278A RID: 10122 RVA: 0x0013C7BC File Offset: 0x0013A9BC
	private void krm()
	{
		RedDotManager.OnRedDotChanged -= this.efx;
		if (RedDotManager.khg != null)
		{
			RedDotManager.khg.cps(this);
		}
	}

	// Token: 0x0600278B RID: 10123 RVA: 0x0013D928 File Offset: 0x0013BB28
	public void gxv()
	{
		if (!this.nyc)
		{
			return;
		}
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogWarning(a.txy() + this.monster_id + a.txz());
			return;
		}
		TownMng.kli.nvq[this.monster_id] = new List<bool> { true, true };
		if (RedDotManager.khg != null && !string.IsNullOrEmpty(this.monster_id))
		{
			string text = a.tya() + this.monster_id;
			RedDotManager.khg.TriggerRedDot(text);
		}
		this.egb();
	}

	// Token: 0x0600278C RID: 10124 RVA: 0x0013C7E7 File Offset: 0x0013A9E7
	public bool ibf()
	{
		return this.kyl;
	}

	// Token: 0x0600278D RID: 10125 RVA: 0x0013D9D4 File Offset: 0x0013BBD4
	public void efz()
	{
		if (this.kyo)
		{
			return;
		}
		if (this.monster_id == a.s())
		{
			Debug.LogError(a.tyb());
			return;
		}
		this.kym = UIController.oac.pnMonster.GetComponent<PnMonster>();
		this.kyk = Resources.Load<Sprite>(ld.gpw(this.monster_id).mcc);
		this.img_monster.GetComponent<Image>().sprite = this.kyk;
		this.img_monster.GetComponent<Image>().SetNativeSize();
		float width = this.kyk.rect.width;
		float height = this.kyk.rect.height;
		Vector2 pivot = this.kyk.pivot;
		Vector2 vector = new Vector2(pivot.x / width, pivot.y / height);
		this.img_monster.GetComponent<RectTransform>().pivot = vector;
		this.img_monster.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
		this.monster_cost.GetComponent<TextMeshProUGUI>().text = a.lci() + (int.Parse(ld.gpw(this.monster_id).mcd) + int.Parse(ld.gpw(this.monster_id).mbv)).ToString();
		base.GetComponent<InfoMouseEvent>().OnEnterChanged += this.OnMouseEnter;
		base.GetComponent<InfoMouseEvent>().OnExitChanged += this.OnMouseExit;
		TownMng.kli.nvq.TryAdd(this.monster_id, new List<bool> { false, true });
		this.kyo = true;
		this.efw();
	}

	// Token: 0x0600278F RID: 10127 RVA: 0x0013CA62 File Offset: 0x0013AC62
	public bool ccg()
	{
		return !this.nyc || UnlockConditionMng.kln.dce(this.monster_id).dbz();
	}

	// Token: 0x06002790 RID: 10128 RVA: 0x0013DC10 File Offset: 0x0013BE10
	private void kwb()
	{
		if (Time.time - this.kyq >= 1119f)
		{
			this.kyq = Time.time;
			if (this.egc() && !this.isUnlocked)
			{
				this.ega();
			}
		}
	}

	// Token: 0x06002791 RID: 10129 RVA: 0x0013DC48 File Offset: 0x0013BE48
	public void ifb()
	{
		if (!this.nyc)
		{
			return;
		}
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogWarning(a.tyc() + this.monster_id + a.tyd());
			return;
		}
		TownMng.kli.nvq[this.monster_id] = new List<bool> { true, true };
		if (RedDotManager.khg != null && !string.IsNullOrEmpty(this.monster_id))
		{
			string text = a.tye() + this.monster_id;
			RedDotManager.khg.TriggerRedDot(text);
		}
		this.egb();
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x0013DCF4 File Offset: 0x0013BEF4
	public void bhy()
	{
		if (this.isUnlocked)
		{
			return;
		}
		if (!TownMng.kli.nvq.ContainsKey(this.monster_id))
		{
			Debug.LogWarning(a.tyf() + this.monster_id + a.tyg());
			return;
		}
		if (TownMng.kli.nvq[this.monster_id][0])
		{
			base.transform.Find(a.tyh()).gameObject.SetActive(true);
		}
		else
		{
			base.transform.Find(a.tyi()).gameObject.SetActive(false);
		}
		if (TownMng.kli.nvq[this.monster_id][1])
		{
			this.nyc = true;
			base.transform.Find(a.tyj()).gameObject.SetActive(false);
			base.transform.Find(a.tyk()).gameObject.SetActive(true);
		}
		else
		{
			this.nyc = false;
			base.transform.Find(a.tyl()).gameObject.SetActive(true);
			base.transform.Find(a.tym()).gameObject.SetActive(false);
		}
		this.monster_cost.GetComponent<TextMeshProUGUI>().text = a.tyn() + (int.Parse(ld.gpw(this.monster_id).mcd) + int.Parse(ld.gpw(this.monster_id).mbv)).ToString();
		if (this.kyp.TryGetValue(this.monster_id, out this.kyk))
		{
			this.img_monster.GetComponent<Image>().sprite = this.kyk;
		}
		else
		{
			this.kyk = Resources.Load<Sprite>(ld.gpw(this.monster_id).mcc);
			this.kyp[this.monster_id] = this.kyk;
			this.img_monster.GetComponent<Image>().sprite = this.kyk;
		}
		this.img_monster.GetComponent<Image>().SetNativeSize();
		this.efy();
	}

	// Token: 0x04000B1D RID: 2845
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string monster_id;

	// Token: 0x04000B1E RID: 2846
	private Sprite kyk;

	// Token: 0x04000B1F RID: 2847
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject red_point;

	// Token: 0x04000B20 RID: 2848
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img_monster;

	// Token: 0x04000B21 RID: 2849
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject monster_cost;

	// Token: 0x04000B22 RID: 2850
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isUnlocked;

	// Token: 0x04000B23 RID: 2851
	private bool kyl = true;

	// Token: 0x04000B24 RID: 2852
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string condition_id;

	// Token: 0x04000B25 RID: 2853
	private PnMonster kym;

	// Token: 0x04000B26 RID: 2854
	private bool kyn;

	// Token: 0x04000B27 RID: 2855
	private bool kyo;

	// Token: 0x04000B28 RID: 2856
	private Dictionary<string, Sprite> kyp = new Dictionary<string, Sprite>();

	// Token: 0x04000B29 RID: 2857
	private float kyq;
}
