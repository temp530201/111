using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001E0 RID: 480
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BarHeroManager : MonoBehaviour
{
	// Token: 0x060026ED RID: 9965 RVA: 0x00134278 File Offset: 0x00132478
	private void mwg()
	{
		if (this.kxw != null)
		{
			this.kxw.ewj(false);
		}
	}

	// Token: 0x060026EE RID: 9966 RVA: 0x00134294 File Offset: 0x00132494
	public void mrg()
	{
		if (this.btn_rename != null)
		{
			this.btn_rename.onClick.RemoveAllListeners();
		}
		if (this.btn_scrf != null)
		{
			this.btn_scrf.onClick.RemoveAllListeners();
		}
		if (this.btn_kickout != null)
		{
			this.btn_kickout.onClick.RemoveAllListeners();
		}
		if (this.btn_bury != null)
		{
			this.btn_bury.onClick.RemoveAllListeners();
		}
		if (this.btn_bar != null)
		{
			this.btn_bar.onClick.RemoveAllListeners();
		}
		if (this.btn_bless != null)
		{
			this.btn_bless.onClick.RemoveAllListeners();
			if (this.kxz != null)
			{
				this.kxz.OnEnterChanged -= this.eer;
				this.kxz.OnExitChanged -= this.ees;
				this.kxz = null;
			}
			this.kya = false;
		}
		this.kxv = null;
	}

	// Token: 0x060026EF RID: 9967 RVA: 0x001343A8 File Offset: 0x001325A8
	private void eey()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxv.nqi == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tmk(), null), a.es(), null, 0f);
			return;
		}
		this.kxv.nqi.bak(this.kxv.heroUnit);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tml(), null), a.pr(), null, 0f);
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component != null)
			{
				component.etz();
			}
		}
		if (this.kxw != null)
		{
			this.kxw.evz();
		}
	}

	// Token: 0x060026F0 RID: 9968 RVA: 0x00134278 File Offset: 0x00132478
	private void idg()
	{
		if (this.kxw != null)
		{
			this.kxw.ewj(false);
		}
	}

	// Token: 0x060026F1 RID: 9969 RVA: 0x001344AC File Offset: 0x001326AC
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ScrollCellReturn()
	{
		if (this.btn_rename != null)
		{
			this.btn_rename.onClick.RemoveAllListeners();
		}
		if (this.btn_scrf != null)
		{
			this.btn_scrf.onClick.RemoveAllListeners();
		}
		if (this.btn_kickout != null)
		{
			this.btn_kickout.onClick.RemoveAllListeners();
		}
		if (this.btn_bury != null)
		{
			this.btn_bury.onClick.RemoveAllListeners();
		}
		if (this.btn_bar != null)
		{
			this.btn_bar.onClick.RemoveAllListeners();
		}
		if (this.btn_bless != null)
		{
			this.btn_bless.onClick.RemoveAllListeners();
			if (this.kxz != null)
			{
				this.kxz.OnEnterChanged -= this.eer;
				this.kxz.OnExitChanged -= this.ees;
				this.kxz = null;
			}
			this.kya = false;
		}
		this.kxv = null;
	}

	// Token: 0x060026F2 RID: 9970 RVA: 0x00134278 File Offset: 0x00132478
	private void ees()
	{
		if (this.kxw != null)
		{
			this.kxw.ewj(false);
		}
	}

	// Token: 0x060026F3 RID: 9971 RVA: 0x001345C0 File Offset: 0x001327C0
	private void lgf()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (!this.kxv.heroUnit.isBlessed)
		{
			return;
		}
		if (this.kxw != null)
		{
			this.kxw.ewi(this.kxv);
			this.kxw.ewj(true);
		}
	}

	// Token: 0x060026F4 RID: 9972 RVA: 0x00134628 File Offset: 0x00132828
	private void iwd()
	{
		if (this.kxv != null)
		{
			this.kyb += Time.deltaTime;
			if (this.kyb >= 9215f)
			{
				this.kyb = 4707f;
				this.efc(this.kxv);
			}
		}
	}

	// Token: 0x060026F6 RID: 9974 RVA: 0x0013467C File Offset: 0x0013287C
	private void gzu()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
			if (this.btn_bless != null)
			{
				this.btn_bless.gameObject.SetActive(false);
			}
			if (this.btn_bar != null)
			{
				this.btn_bar.gameObject.SetActive(true);
			}
			return;
		}
		if (this.kxv.heroUnit.isHeroicSpirit)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
		}
		else
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(true);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(true);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(true);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(!this.kxv.heroUnit.isChild);
			}
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.kxv.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.kxv.heroUnit.bpo(this.kxv.heroUnit.quality)) >= 6 && !this.kxv.heroUnit.isChild;
		}
		if (this.btn_bless != null)
		{
			if (flag)
			{
				this.btn_bless.gameObject.SetActive(true);
				if (this.kxy == null)
				{
					Transform transform = this.btn_bless.transform.Find(a.tmm());
					this.kxy = ((transform != null) ? transform.GetComponent<Image>() : null);
					if (this.kxy == null)
					{
						this.kxy = this.btn_bless.GetComponent<Image>();
					}
				}
				if (this.kxy != null && this.kxw != null)
				{
					this.kxy.sprite = (this.kxv.heroUnit.isBlessed ? this.kxw.gene_bless_count_bg_bless : this.kxw.gene_bless_count_bg_normal);
				}
				this.btn_bless.interactable = !this.kxv.heroUnit.isBlessed;
			}
			else
			{
				this.btn_bless.gameObject.SetActive(false);
			}
		}
		if (this.btn_bar != null)
		{
			if (TownMng.kli != null && TownMng.kli.czp(a.tmn()) != null)
			{
				this.btn_bar.gameObject.SetActive(true);
				return;
			}
			this.btn_bar.gameObject.SetActive(false);
		}
	}

	// Token: 0x060026F7 RID: 9975 RVA: 0x00134A98 File Offset: 0x00132C98
	private void eev()
	{
		if (this.kxv == null || this.kxv.heroUnit == null || this.gene_content == null)
		{
			return;
		}
		string text = this.kxv.heroUnit.nqy;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (string text2 in new string[]
		{
			a.qr(),
			a.qs(),
			a.qt(),
			a.qu()
		})
		{
			Transform transform = this.gene_content.Find(text2);
			if (transform != null)
			{
				transform.gameObject.SetActive(text.Contains(text2));
			}
		}
	}

	// Token: 0x060026F8 RID: 9976 RVA: 0x00134B50 File Offset: 0x00132D50
	private void ndn()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
			if (this.btn_bless != null)
			{
				this.btn_bless.gameObject.SetActive(false);
			}
			if (this.btn_bar != null)
			{
				this.btn_bar.gameObject.SetActive(true);
			}
			return;
		}
		if (this.kxv.heroUnit.isHeroicSpirit)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
		}
		else
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(true);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(true);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(true);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(!this.kxv.heroUnit.isChild);
			}
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.kxv.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.kxv.heroUnit.bpo(this.kxv.heroUnit.quality)) >= 6 && !this.kxv.heroUnit.isChild;
		}
		if (this.btn_bless != null)
		{
			if (flag)
			{
				this.btn_bless.gameObject.SetActive(true);
				if (this.kxy == null)
				{
					Transform transform = this.btn_bless.transform.Find(a.tmo());
					this.kxy = ((transform != null) ? transform.GetComponent<Image>() : null);
					if (this.kxy == null)
					{
						this.kxy = this.btn_bless.GetComponent<Image>();
					}
				}
				if (this.kxy != null && this.kxw != null)
				{
					this.kxy.sprite = (this.kxv.heroUnit.isBlessed ? this.kxw.gene_bless_count_bg_bless : this.kxw.gene_bless_count_bg_normal);
				}
				this.btn_bless.interactable = !this.kxv.heroUnit.isBlessed;
			}
			else
			{
				this.btn_bless.gameObject.SetActive(false);
			}
		}
		if (this.btn_bar != null)
		{
			if (TownMng.kli != null && TownMng.kli.czp(a.tmp()) != null)
			{
				this.btn_bar.gameObject.SetActive(true);
				return;
			}
			this.btn_bar.gameObject.SetActive(false);
		}
	}

	// Token: 0x060026F9 RID: 9977 RVA: 0x00134F6C File Offset: 0x0013316C
	private void eex()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tmq());
			return;
		}
		if (this.kxv.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tmr(), null), a.es(), null, 0f);
			return;
		}
		if (this.kxv.heroUnit.isInAltar)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.tms(), null), a.es(), null, 0f);
			return;
		}
		if (TownMng.kli == null || TownMng.kli.altar == null)
		{
			Debug.LogError(a.tmt());
			return;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		if (component == null)
		{
			Debug.LogError(a.tmu());
			return;
		}
		bool flag = component.yk(this.kxv.gameObject);
		if (!flag)
		{
			return;
		}
		if (flag && this.kxv.heroUnit.isInHouse && this.kxv.bmq(true, false))
		{
			Collider component2 = this.kxv.GetComponent<Collider>();
			if (component2 != null)
			{
				component2.excludeLayers = 256;
			}
		}
		this.kxv.fsm.bga(m.grab);
		this.kxv.GetComponent<Collider>().excludeLayers = 768;
		component.yj(this.kxv.gameObject);
	}

	// Token: 0x060026FA RID: 9978 RVA: 0x00135104 File Offset: 0x00133304
	public void mpa(int idx)
	{
		PnHeroManager pnHeroManager = base.GetComponentInParent<PnHeroManager>();
		if (pnHeroManager == null)
		{
			pnHeroManager = global::UnityEngine.Object.FindObjectOfType<PnHeroManager>();
		}
		if (pnHeroManager != null)
		{
			HeroManager heroManager = pnHeroManager.evf(idx);
			if (heroManager != null)
			{
				if (this.kxv != heroManager)
				{
					this.btn_rename.onClick.RemoveAllListeners();
					this.btn_scrf.onClick.RemoveAllListeners();
					this.btn_kickout.onClick.RemoveAllListeners();
					this.btn_bury.onClick.RemoveAllListeners();
					this.btn_bar.onClick.RemoveAllListeners();
					this.btn_bless.onClick.RemoveAllListeners();
					this.init(heroManager);
				}
				else
				{
					this.efc(heroManager);
				}
				this.efe();
				if (this.kxx != null)
				{
					if (Input.GetKey((KeyCode)85) || Input.GetKey(KeyCode.Alpha7))
					{
						this.kxx.egn();
						return;
					}
					this.kxx.ego();
					return;
				}
			}
			else
			{
				this.eeu();
				if (this.bg_outline != null)
				{
					this.bg_outline.SetActive(false);
				}
			}
		}
	}

	// Token: 0x060026FB RID: 9979 RVA: 0x00135224 File Offset: 0x00133424
	private void eez()
	{
		BarHeroManager.gz gz = new BarHeroManager.gz();
		gz.kxs = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tmv());
			return;
		}
		gz.kxr = this.kxv;
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.tmw(), null), a.jcz(), new Action(gz.eem), null, 510f);
	}

	// Token: 0x060026FC RID: 9980 RVA: 0x001352B0 File Offset: 0x001334B0
	private void een()
	{
		if (this.kxv == null || this.kxv.heroUnit == null || this.gene_content == null)
		{
			return;
		}
		string text = this.kxv.heroUnit.nqy;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (string text2 in new string[]
		{
			a.tmx(),
			a.tmy(),
			a.tmz(),
			a.tna()
		})
		{
			Transform transform = this.gene_content.Find(text2);
			if (transform != null)
			{
				transform.gameObject.SetActive(text.Contains(text2));
			}
		}
	}

	// Token: 0x060026FD RID: 9981 RVA: 0x00135368 File Offset: 0x00133568
	private void efb()
	{
		BarHeroManager.ha ha = new BarHeroManager.ha();
		ha.kxu = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tmv());
			return;
		}
		ha.kxt = this.kxv;
		PnPopupComfirm component = UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>();
		string text = MainController.kfg.i18N_Controller.dhe(a.tnb(), null);
		string text2 = a.jcz();
		Action action = new Action(ha.een);
		Action action2 = null;
		int width = Screen.width;
		component.eyy(text, text2, action, action2, (float)0);
	}

	// Token: 0x060026FE RID: 9982 RVA: 0x001353F8 File Offset: 0x001335F8
	private void mmc()
	{
		if (this.btn_bless == null || this.kya)
		{
			return;
		}
		this.kxz = this.btn_bless.gameObject.GetComponent<InfoMouseEvent>();
		if (this.kxz == null)
		{
			this.kxz = this.btn_bless.gameObject.AddComponent<InfoMouseEvent>();
		}
		this.kxz.OnEnterChanged += this.eer;
		this.kxz.OnExitChanged += this.ees;
		this.kya = true;
	}

	// Token: 0x060026FF RID: 9983 RVA: 0x0013548C File Offset: 0x0013368C
	private void fim()
	{
		if (this.kxv == null || this.kxv.heroUnit == null || this.gene_content == null)
		{
			return;
		}
		string text = this.kxv.heroUnit.nqy;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (string text2 in new string[]
		{
			a.tnc(),
			a.tnd(),
			a.tne(),
			a.tnf()
		})
		{
			Transform transform = this.gene_content.Find(text2);
			if (transform != null)
			{
				transform.gameObject.SetActive(text.Contains(text2));
			}
		}
	}

	// Token: 0x06002700 RID: 9984 RVA: 0x00135544 File Offset: 0x00133744
	private void ccw()
	{
		if (this.btn_bless == null || this.kya)
		{
			return;
		}
		this.kxz = this.btn_bless.gameObject.GetComponent<InfoMouseEvent>();
		if (this.kxz == null)
		{
			this.kxz = this.btn_bless.gameObject.AddComponent<InfoMouseEvent>();
		}
		this.kxz.OnEnterChanged += this.eer;
		this.kxz.OnExitChanged += this.ees;
		this.kya = true;
	}

	// Token: 0x06002701 RID: 9985 RVA: 0x001355D8 File Offset: 0x001337D8
	private void eer()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (!this.kxv.heroUnit.isBlessed)
		{
			return;
		}
		if (this.kxw != null)
		{
			this.kxw.ewi(this.kxv);
			this.kxw.ewj(true);
		}
	}

	// Token: 0x06002702 RID: 9986 RVA: 0x00135640 File Offset: 0x00133840
	public void lqm(int idx)
	{
		PnHeroManager pnHeroManager = base.GetComponentInParent<PnHeroManager>();
		if (pnHeroManager == null)
		{
			pnHeroManager = global::UnityEngine.Object.FindObjectOfType<PnHeroManager>();
		}
		if (pnHeroManager != null)
		{
			HeroManager heroManager = pnHeroManager.evf(idx);
			if (heroManager != null)
			{
				if (this.kxv != heroManager)
				{
					this.btn_rename.onClick.RemoveAllListeners();
					this.btn_scrf.onClick.RemoveAllListeners();
					this.btn_kickout.onClick.RemoveAllListeners();
					this.btn_bury.onClick.RemoveAllListeners();
					this.btn_bar.onClick.RemoveAllListeners();
					this.btn_bless.onClick.RemoveAllListeners();
					this.init(heroManager);
				}
				else
				{
					this.efc(heroManager);
				}
				this.efe();
				if (this.kxx != null)
				{
					if (Input.GetKey((KeyCode)(-35)) || Input.GetKey(KeyCode.DoubleQuote))
					{
						this.kxx.egn();
						return;
					}
					this.kxx.ego();
					return;
				}
			}
			else
			{
				this.eeu();
				if (this.bg_outline != null)
				{
					this.bg_outline.SetActive(false);
				}
			}
		}
	}

	// Token: 0x06002703 RID: 9987 RVA: 0x00135760 File Offset: 0x00133960
	public void iol(HeroManager a)
	{
		if (a == this.kxv)
		{
			if (a.heroUnit.custom_name == a.tng())
			{
				this.t_name.text = MainController.kfg.i18N_Controller.dhe(a.heroUnit.heroName, null);
			}
			else
			{
				this.t_name.text = a.heroUnit.custom_name;
			}
			if (this.t_name != null && a.heroUnit != null)
			{
				this.t_name.color = gm.dxw(a.heroUnit.quality);
			}
			this.eep();
			this.eet();
			this.efe();
			this.efd();
			if ((Input.GetKey((KeyCode)(-50)) || Input.GetKey((KeyCode)24)) && this.kxx != null)
			{
				this.kxx.egn();
				return;
			}
		}
		else
		{
			this.btn_rename.onClick.RemoveAllListeners();
			this.btn_scrf.onClick.RemoveAllListeners();
			this.btn_kickout.onClick.RemoveAllListeners();
			this.btn_bury.onClick.RemoveAllListeners();
			this.btn_bar.onClick.RemoveAllListeners();
			this.btn_bless.onClick.RemoveAllListeners();
			this.init(a);
		}
	}

	// Token: 0x06002704 RID: 9988 RVA: 0x00134278 File Offset: 0x00132478
	private void yz()
	{
		if (this.kxw != null)
		{
			this.kxw.ewj(false);
		}
	}

	// Token: 0x06002705 RID: 9989 RVA: 0x001358B4 File Offset: 0x00133AB4
	private void kef()
	{
		BarHeroManager.gz gz = new BarHeroManager.gz();
		gz.kxs = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tnh());
			return;
		}
		gz.kxr = this.kxv;
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.tni(), null), a.tnj(), new Action(gz.eem), null, -474f);
	}

	// Token: 0x06002706 RID: 9990 RVA: 0x00135940 File Offset: 0x00133B40
	public void cjf()
	{
		if (this.portrait == null || this.kxx == null || this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxx.img != null)
		{
			Image component = this.kxx.img.GetComponent<Image>();
			if (component != null)
			{
				bool isInBar = this.kxv.heroUnit.isInBar;
				component.raycastTarget = !isInBar;
				if (isInBar)
				{
					component.color = new Color(7246f, -8076f, -2129f, component.color.a);
				}
				else
				{
					component.color = new Color(3727f, 9249f, -5185f, component.color.a);
				}
			}
			InfoMouseEvent component2 = this.kxx.img.GetComponent<InfoMouseEvent>();
			if (component2 != null)
			{
				component2.enabled = !this.kxv.heroUnit.isInBar;
			}
		}
		if (this.SleepState != null)
		{
			this.SleepState.SetActive(this.kxv.heroUnit.isInHouse);
		}
	}

	// Token: 0x06002707 RID: 9991 RVA: 0x00135A7C File Offset: 0x00133C7C
	private void ml()
	{
		if (this.btn_bless == null || this.kya)
		{
			return;
		}
		this.kxz = this.btn_bless.gameObject.GetComponent<InfoMouseEvent>();
		if (this.kxz == null)
		{
			this.kxz = this.btn_bless.gameObject.AddComponent<InfoMouseEvent>();
		}
		this.kxz.OnEnterChanged += this.eer;
		this.kxz.OnExitChanged += this.ees;
		this.kya = true;
	}

	// Token: 0x06002708 RID: 9992 RVA: 0x00135B10 File Offset: 0x00133D10
	private void hcg()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tnk());
			return;
		}
		if (this.kxv.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tnl(), null), a.tnm(), null, 5326f);
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.kxv.bmr(true))
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tnn(), null), a.tno(), null, 4965f);
				if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
				{
					PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
					if (component != null)
					{
						component.ClosePanel();
					}
				}
				if (this.kxw != null)
				{
					this.kxw.evz();
				}
				if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
				{
					PnDecorateDefault component2 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
					if (component2 != null)
					{
						component2.epc();
					}
				}
			}
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a.tnp());
		if (gameObject == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tnq(), null), a.tnr(), null, 6855f);
			return;
		}
		DecorateBar component3 = gameObject.GetComponent<DecorateBar>();
		if (component3 == null)
		{
			Debug.LogError(a.tns());
			return;
		}
		if (!component3.data.is_build)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tnt(), null), a.tnu(), null, -9175f);
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(component3.nrr) && int.TryParse(component3.nrr, out num) && component3.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tnv(), null), a.tnw(), null, 1081f);
			return;
		}
		if (this.kxv.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component4 = TownMng.kli.altar.GetComponent<AltarController>();
			if (component4 != null)
			{
				component4.zf(this.kxv.gameObject);
			}
		}
		if (this.kxv.heroUnit.isInHouse && this.kxv.nqi != null)
		{
			this.kxv.nqi.bak(this.kxv.heroUnit);
		}
		this.kxv.bmo(component3);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tnx(), null), a.tny(), null, 7071f);
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component5 = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component5 != null)
			{
				component5.ClosePanel();
			}
		}
		if (this.kxw != null)
		{
			this.kxw.evz();
		}
		if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
		{
			PnDecorateDefault component6 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
			if (component6 != null)
			{
				component6.epc();
			}
		}
	}

	// Token: 0x06002709 RID: 9993 RVA: 0x00135EC8 File Offset: 0x001340C8
	private void okr()
	{
		if (this.t_name != null)
		{
			this.t_name.text = a.tnz();
		}
		if (this.state_name1 != null)
		{
			this.state_name1.text = a.toa();
		}
		if (this.state_value1 != null)
		{
			this.state_value1.text = a.tob();
		}
		if (this.state_name2 != null)
		{
			this.state_name2.text = a.toc();
		}
		if (this.state_value2 != null)
		{
			this.state_value2.text = a.tod();
		}
		this.kxv = null;
	}

	// Token: 0x0600270A RID: 9994 RVA: 0x00135F74 File Offset: 0x00134174
	private void noq()
	{
		BarHeroManager.gz gz = new BarHeroManager.gz();
		gz.kxs = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.toe());
			return;
		}
		gz.kxr = this.kxv;
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.tof(), null), a.tog(), new Action(gz.eem), null, 6740f);
	}

	// Token: 0x0600270B RID: 9995 RVA: 0x00136000 File Offset: 0x00134200
	private void eju()
	{
		if (this.kxv != null)
		{
			this.kyb += Time.deltaTime;
			if (this.kyb >= 788f)
			{
				this.kyb = -5720f;
				this.efc(this.kxv);
			}
		}
	}

	// Token: 0x0600270C RID: 9996 RVA: 0x00136054 File Offset: 0x00134254
	public void fsb(HeroManager a)
	{
		if (a == this.kxv)
		{
			if (a.heroUnit.custom_name == a.toh())
			{
				this.t_name.text = MainController.kfg.i18N_Controller.dhe(a.heroUnit.heroName, null);
			}
			else
			{
				this.t_name.text = a.heroUnit.custom_name;
			}
			if (this.t_name != null && a.heroUnit != null)
			{
				this.t_name.color = gm.dxw(a.heroUnit.quality);
			}
			this.eep();
			this.eet();
			this.efe();
			this.efd();
			if ((Input.GetKey((KeyCode)(-37)) || Input.GetKey((KeyCode)30)) && this.kxx != null)
			{
				this.kxx.egn();
				return;
			}
		}
		else
		{
			this.btn_rename.onClick.RemoveAllListeners();
			this.btn_scrf.onClick.RemoveAllListeners();
			this.btn_kickout.onClick.RemoveAllListeners();
			this.btn_bury.onClick.RemoveAllListeners();
			this.btn_bar.onClick.RemoveAllListeners();
			this.btn_bless.onClick.RemoveAllListeners();
			this.init(a);
		}
	}

	// Token: 0x0600270D RID: 9997 RVA: 0x001361A8 File Offset: 0x001343A8
	private void gxa()
	{
		if (this.t_name != null)
		{
			this.t_name.text = a.toi();
		}
		if (this.state_name1 != null)
		{
			this.state_name1.text = a.toj();
		}
		if (this.state_value1 != null)
		{
			this.state_value1.text = a.tok();
		}
		if (this.state_name2 != null)
		{
			this.state_name2.text = a.tol();
		}
		if (this.state_value2 != null)
		{
			this.state_value2.text = a.tom();
		}
		this.kxv = null;
	}

	// Token: 0x0600270E RID: 9998 RVA: 0x00136254 File Offset: 0x00134454
	private void hsx()
	{
		if (this.kxv == null || this.kxv.heroUnit == null || this.kxw == null)
		{
			return;
		}
		int num = this.kxw.nzv;
		this.state.gameObject.SetActive(true);
		this.dps.gameObject.SetActive(false);
		switch (num)
		{
		case 0:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text.text = num2.ToString() + a.ton() + MainController.kfg.i18N_Controller.dhe(a.too(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.top(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nql).ToString();
				return;
			}
			break;
		case 1:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text2 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text2.text = num2.ToString() + a.toq() + MainController.kfg.i18N_Controller.dhe(a.tor(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tos(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 2:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text3 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text3.text = num2.ToString() + a.tot() + MainController.kfg.i18N_Controller.dhe(a.tou(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tov(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 3:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text4 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text4.text = num2.ToString() + a.tow() + MainController.kfg.i18N_Controller.dhe(a.tox(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.toy(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 4:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text5 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text5.text = num2.ToString() + a.toz() + MainController.kfg.i18N_Controller.dhe(a.tpa(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpb(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 5:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text6 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text6.text = num2.ToString() + a.tpc() + MainController.kfg.i18N_Controller.dhe(a.tpd(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpe(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
				return;
			}
			break;
		case 6:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text7 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text7.text = num2.ToString() + a.tpf() + MainController.kfg.i18N_Controller.dhe(a.tpg(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tph(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = this.kxv.heroUnit.bps(a.tpi()).ToString(a.tpj());
				return;
			}
			break;
		case 7:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text8 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text8.text = num2.ToString() + a.tpk() + MainController.kfg.i18N_Controller.dhe(a.tpl(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpm(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = (this.kxv.heroUnit.bps(a.tpn()) * 3264f).ToString(a.tpo()) + a.tpp();
				return;
			}
			break;
		case 8:
		{
			this.state.gameObject.SetActive(false);
			this.dps.gameObject.SetActive(true);
			float num3 = HeroDPSTracker.ksl.duw(this.kxv.heroUnit.guid).dvf();
			float num4 = HeroDPSTracker.ksl.dur();
			this.slider_dps.value = ((num4 > 7380f) ? (num3 / num4) : 3741f);
			this.text_dps.text = num3.ToString(a.tpq());
			return;
		}
		default:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text9 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text9.text = num2.ToString() + a.tpr() + MainController.kfg.i18N_Controller.dhe(a.tps(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpt(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
			}
			break;
		}
	}

	// Token: 0x0600270F RID: 9999 RVA: 0x001369E0 File Offset: 0x00134BE0
	public void efe()
	{
		if (this.bg_outline == null)
		{
			return;
		}
		bool flag = false;
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component != null && component.cur_hero != null && this.kxv != null)
			{
				flag = component.cur_hero == this.kxv;
			}
		}
		this.bg_outline.SetActive(flag);
		if (this.bg != null)
		{
			Image component2 = this.bg.GetComponent<Image>();
			if (component2 != null)
			{
				if (flag)
				{
					component2.color = new Color(0.65f, 0.67f, 0.68f);
					return;
				}
				component2.color = new Color(1f, 1f, 1f);
			}
		}
	}

	// Token: 0x06002710 RID: 10000 RVA: 0x00136ACC File Offset: 0x00134CCC
	private void eew()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		this.rename_input.SetActive(true);
		this.t_name.transform.localPosition = new Vector3(0f, this.t_name.transform.localPosition.y, this.t_name.transform.localPosition.z);
		this.rename_input.GetComponent<RenameController>().fbs(this.kxv);
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x06002711 RID: 10001 RVA: 0x00136B5B File Offset: 0x00134D5B
	public HeroManager nxz
	{
		get
		{
			return this.kxv;
		}
	}

	// Token: 0x06002712 RID: 10002 RVA: 0x00136B64 File Offset: 0x00134D64
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init(HeroManager heroManager)
	{
		this.kxw = PnHeroManager.Instance;
		this.kxv = heroManager;
		if (heroManager.heroUnit.custom_name == a.s())
		{
			this.t_name.text = MainController.kfg.i18N_Controller.dhe(heroManager.heroUnit.heroName, null);
		}
		else
		{
			this.t_name.text = heroManager.heroUnit.custom_name;
		}
		if (this.t_name != null && heroManager.heroUnit != null)
		{
			this.t_name.color = gm.dxw(heroManager.heroUnit.quality);
		}
		if (this.rename_input != null)
		{
			this.rename_input.GetComponent<RenameController>().init(this.t_name.gameObject);
		}
		this.kxx = this.portrait.GetComponent<BtnPortrait>();
		this.kxx.target = heroManager.gameObject;
		this.kxx.eha(heroManager.heroUnit.guid, false);
		this.eep();
		this.btn_rename.onClick.AddListener(new UnityAction(this.eew));
		this.btn_scrf.onClick.AddListener(new UnityAction(this.eex));
		this.btn_kickout.onClick.AddListener(new UnityAction(this.eey));
		this.btn_bury.onClick.AddListener(new UnityAction(this.eez));
		this.btn_bar.onClick.AddListener(new UnityAction(this.efa));
		this.btn_bless.onClick.AddListener(new UnityAction(this.efb));
		this.eev();
		this.eet();
		this.eeq();
		this.efe();
		this.efd();
	}

	// Token: 0x06002713 RID: 10003 RVA: 0x00136D38 File Offset: 0x00134F38
	public void gcb(HeroManager heroManager)
	{
		this.kxw = PnHeroManager.Instance;
		this.kxv = heroManager;
		if (heroManager.heroUnit.custom_name == a.tpu())
		{
			this.t_name.text = MainController.kfg.i18N_Controller.dhe(heroManager.heroUnit.heroName, null);
		}
		else
		{
			this.t_name.text = heroManager.heroUnit.custom_name;
		}
		if (this.t_name != null && heroManager.heroUnit != null)
		{
			this.t_name.color = gm.dxw(heroManager.heroUnit.quality);
		}
		if (this.rename_input != null)
		{
			this.rename_input.GetComponent<RenameController>().init(this.t_name.gameObject);
		}
		this.kxx = this.portrait.GetComponent<BtnPortrait>();
		this.kxx.target = heroManager.gameObject;
		this.kxx.eha(heroManager.heroUnit.guid, false);
		this.eep();
		this.btn_rename.onClick.AddListener(new UnityAction(this.eew));
		this.btn_scrf.onClick.AddListener(new UnityAction(this.eex));
		this.btn_kickout.onClick.AddListener(new UnityAction(this.eey));
		this.btn_bury.onClick.AddListener(new UnityAction(this.eez));
		this.btn_bar.onClick.AddListener(new UnityAction(this.efa));
		this.btn_bless.onClick.AddListener(new UnityAction(this.efb));
		this.eev();
		this.eet();
		this.eeq();
		this.efe();
		this.efd();
	}

	// Token: 0x06002714 RID: 10004 RVA: 0x00136F0C File Offset: 0x0013510C
	public void xt(int idx)
	{
		PnHeroManager pnHeroManager = base.GetComponentInParent<PnHeroManager>();
		if (pnHeroManager == null)
		{
			pnHeroManager = global::UnityEngine.Object.FindObjectOfType<PnHeroManager>();
		}
		if (pnHeroManager != null)
		{
			HeroManager heroManager = pnHeroManager.evf(idx);
			if (heroManager != null)
			{
				if (this.kxv != heroManager)
				{
					this.btn_rename.onClick.RemoveAllListeners();
					this.btn_scrf.onClick.RemoveAllListeners();
					this.btn_kickout.onClick.RemoveAllListeners();
					this.btn_bury.onClick.RemoveAllListeners();
					this.btn_bar.onClick.RemoveAllListeners();
					this.btn_bless.onClick.RemoveAllListeners();
					this.init(heroManager);
				}
				else
				{
					this.efc(heroManager);
				}
				this.efe();
				if (this.kxx != null)
				{
					if (Input.GetKey(KeyCode.Underscore) || Input.GetKey((KeyCode)(-34)))
					{
						this.kxx.egn();
						return;
					}
					this.kxx.ego();
					return;
				}
			}
			else
			{
				this.eeu();
				if (this.bg_outline != null)
				{
					this.bg_outline.SetActive(false);
				}
			}
		}
	}

	// Token: 0x06002715 RID: 10005 RVA: 0x0013702C File Offset: 0x0013522C
	private void efd()
	{
		if (this.kxv == null || this.kxv.heroUnit == null || this.kxw == null)
		{
			return;
		}
		int num = this.kxw.nzv;
		this.state.gameObject.SetActive(true);
		this.dps.gameObject.SetActive(false);
		switch (num)
		{
		case 0:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpw(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nql).ToString();
				return;
			}
			break;
		case 1:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text2 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text2.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpx(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 2:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text3 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text3.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpx(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 3:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text4 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text4.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpx(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 4:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text5 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text5.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpx(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 5:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text6 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text6.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.fmk(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
				return;
			}
			break;
		case 6:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text7 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text7.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpy(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = this.kxv.heroUnit.bps(a.lf()).ToString(a.tv());
				return;
			}
			break;
		case 7:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text8 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text8.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tpz(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = (this.kxv.heroUnit.bps(a.bad()) * 100f).ToString(a.mc()) + a.vk();
				return;
			}
			break;
		case 8:
		{
			this.state.gameObject.SetActive(false);
			this.dps.gameObject.SetActive(true);
			float num3 = HeroDPSTracker.ksl.duw(this.kxv.heroUnit.guid).dvf();
			float num4 = HeroDPSTracker.ksl.dur();
			this.slider_dps.value = ((num4 > 0f) ? (num3 / num4) : 0f);
			this.text_dps.text = num3.ToString(a.sjn());
			return;
		}
		default:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text9 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text9.text = num2.ToString() + a.bl() + MainController.kfg.i18N_Controller.dhe(a.tpv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.fmk(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
			}
			break;
		}
	}

	// Token: 0x06002716 RID: 10006 RVA: 0x001377B8 File Offset: 0x001359B8
	private void gjh()
	{
		BarHeroManager.ha ha = new BarHeroManager.ha();
		ha.kxu = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tqa());
			return;
		}
		ha.kxt = this.kxv;
		PnPopupComfirm component = UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>();
		string text = MainController.kfg.i18N_Controller.dhe(a.tqb(), null);
		string text2 = a.tqc();
		Action action = new Action(ha.een);
		Action action2 = null;
		int width = Screen.width;
		component.eyy(text, text2, action, action2, (float)0);
	}

	// Token: 0x06002717 RID: 10007 RVA: 0x00137848 File Offset: 0x00135A48
	public void fmz(int idx)
	{
		PnHeroManager pnHeroManager = base.GetComponentInParent<PnHeroManager>();
		if (pnHeroManager == null)
		{
			pnHeroManager = global::UnityEngine.Object.FindObjectOfType<PnHeroManager>();
		}
		if (pnHeroManager != null)
		{
			HeroManager heroManager = pnHeroManager.evf(idx);
			if (heroManager != null)
			{
				if (this.kxv != heroManager)
				{
					this.btn_rename.onClick.RemoveAllListeners();
					this.btn_scrf.onClick.RemoveAllListeners();
					this.btn_kickout.onClick.RemoveAllListeners();
					this.btn_bury.onClick.RemoveAllListeners();
					this.btn_bar.onClick.RemoveAllListeners();
					this.btn_bless.onClick.RemoveAllListeners();
					this.init(heroManager);
				}
				else
				{
					this.efc(heroManager);
				}
				this.efe();
				if (this.kxx != null)
				{
					if (Input.GetKey((KeyCode)(-37)) || Input.GetKey((KeyCode)(-94)))
					{
						this.kxx.egn();
						return;
					}
					this.kxx.ego();
					return;
				}
			}
			else
			{
				this.eeu();
				if (this.bg_outline != null)
				{
					this.bg_outline.SetActive(false);
				}
			}
		}
	}

	// Token: 0x06002718 RID: 10008 RVA: 0x00137968 File Offset: 0x00135B68
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ScrollCellIndex(int idx)
	{
		PnHeroManager pnHeroManager = base.GetComponentInParent<PnHeroManager>();
		if (pnHeroManager == null)
		{
			pnHeroManager = global::UnityEngine.Object.FindObjectOfType<PnHeroManager>();
		}
		if (pnHeroManager != null)
		{
			HeroManager heroManager = pnHeroManager.evf(idx);
			if (heroManager != null)
			{
				if (this.kxv != heroManager)
				{
					this.btn_rename.onClick.RemoveAllListeners();
					this.btn_scrf.onClick.RemoveAllListeners();
					this.btn_kickout.onClick.RemoveAllListeners();
					this.btn_bury.onClick.RemoveAllListeners();
					this.btn_bar.onClick.RemoveAllListeners();
					this.btn_bless.onClick.RemoveAllListeners();
					this.init(heroManager);
				}
				else
				{
					this.efc(heroManager);
				}
				this.efe();
				if (this.kxx != null)
				{
					if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
					{
						this.kxx.egn();
						return;
					}
					this.kxx.ego();
					return;
				}
			}
			else
			{
				this.eeu();
				if (this.bg_outline != null)
				{
					this.bg_outline.SetActive(false);
				}
			}
		}
	}

	// Token: 0x06002719 RID: 10009 RVA: 0x00137A90 File Offset: 0x00135C90
	public void far(HeroManager a)
	{
		if (a == this.kxv)
		{
			if (a.heroUnit.custom_name == a.tqd())
			{
				this.t_name.text = MainController.kfg.i18N_Controller.dhe(a.heroUnit.heroName, null);
			}
			else
			{
				this.t_name.text = a.heroUnit.custom_name;
			}
			if (this.t_name != null && a.heroUnit != null)
			{
				this.t_name.color = gm.dxw(a.heroUnit.quality);
			}
			this.eep();
			this.eet();
			this.efe();
			this.efd();
			if ((Input.GetKey((KeyCode)(-3)) || Input.GetKey(KeyCode.Return)) && this.kxx != null)
			{
				this.kxx.egn();
				return;
			}
		}
		else
		{
			this.btn_rename.onClick.RemoveAllListeners();
			this.btn_scrf.onClick.RemoveAllListeners();
			this.btn_kickout.onClick.RemoveAllListeners();
			this.btn_bury.onClick.RemoveAllListeners();
			this.btn_bar.onClick.RemoveAllListeners();
			this.btn_bless.onClick.RemoveAllListeners();
			this.init(a);
		}
	}

	// Token: 0x0600271A RID: 10010 RVA: 0x00137BE4 File Offset: 0x00135DE4
	public void jbt()
	{
		if (this.portrait == null || this.kxx == null || this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxx.img != null)
		{
			Image component = this.kxx.img.GetComponent<Image>();
			if (component != null)
			{
				bool isInBar = this.kxv.heroUnit.isInBar;
				component.raycastTarget = !isInBar;
				if (isInBar)
				{
					component.color = new Color(9379f, 9087f, 2726f, component.color.a);
				}
				else
				{
					component.color = new Color(3964f, -4222f, -9681f, component.color.a);
				}
			}
			InfoMouseEvent component2 = this.kxx.img.GetComponent<InfoMouseEvent>();
			if (component2 != null)
			{
				component2.enabled = !this.kxv.heroUnit.isInBar;
			}
		}
		if (this.SleepState != null)
		{
			this.SleepState.SetActive(this.kxv.heroUnit.isInHouse);
		}
	}

	// Token: 0x0600271B RID: 10011 RVA: 0x00137D20 File Offset: 0x00135F20
	private void iti()
	{
		if (this.t_name != null)
		{
			this.t_name.text = a.tqe();
		}
		if (this.state_name1 != null)
		{
			this.state_name1.text = a.tqf();
		}
		if (this.state_value1 != null)
		{
			this.state_value1.text = a.tqg();
		}
		if (this.state_name2 != null)
		{
			this.state_name2.text = a.tqh();
		}
		if (this.state_value2 != null)
		{
			this.state_value2.text = a.tqi();
		}
		this.kxv = null;
	}

	// Token: 0x0600271C RID: 10012 RVA: 0x00137DCC File Offset: 0x00135FCC
	public void eep()
	{
		if (this.portrait == null || this.kxx == null || this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxx.img != null)
		{
			Image component = this.kxx.img.GetComponent<Image>();
			if (component != null)
			{
				bool isInBar = this.kxv.heroUnit.isInBar;
				component.raycastTarget = !isInBar;
				if (isInBar)
				{
					component.color = new Color(0.5f, 0.5f, 0.5f, component.color.a);
				}
				else
				{
					component.color = new Color(1f, 1f, 1f, component.color.a);
				}
			}
			InfoMouseEvent component2 = this.kxx.img.GetComponent<InfoMouseEvent>();
			if (component2 != null)
			{
				component2.enabled = !this.kxv.heroUnit.isInBar;
			}
		}
		if (this.SleepState != null)
		{
			this.SleepState.SetActive(this.kxv.heroUnit.isInHouse);
		}
	}

	// Token: 0x0600271D RID: 10013 RVA: 0x00137F08 File Offset: 0x00136108
	private void efa()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tqj());
			return;
		}
		if (this.kxv.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqk(), null), a.es(), null, 0f);
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.kxv.bmr(true))
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tql(), null), a.pr(), null, 0f);
				if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
				{
					PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
					if (component != null)
					{
						component.ClosePanel();
					}
				}
				if (this.kxw != null)
				{
					this.kxw.evz();
				}
				if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
				{
					PnDecorateDefault component2 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
					if (component2 != null)
					{
						component2.epc();
					}
				}
			}
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a.fdl());
		if (gameObject == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqm(), null), a.es(), null, 0f);
			return;
		}
		DecorateBar component3 = gameObject.GetComponent<DecorateBar>();
		if (component3 == null)
		{
			Debug.LogError(a.tqn());
			return;
		}
		if (!component3.data.is_build)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqm(), null), a.es(), null, 0f);
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(component3.nrr) && int.TryParse(component3.nrr, out num) && component3.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqo(), null), a.es(), null, 0f);
			return;
		}
		if (this.kxv.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component4 = TownMng.kli.altar.GetComponent<AltarController>();
			if (component4 != null)
			{
				component4.zf(this.kxv.gameObject);
			}
		}
		if (this.kxv.heroUnit.isInHouse && this.kxv.nqi != null)
		{
			this.kxv.nqi.bak(this.kxv.heroUnit);
		}
		this.kxv.bmo(component3);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqp(), null), a.pr(), null, 0f);
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component5 = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component5 != null)
			{
				component5.ClosePanel();
			}
		}
		if (this.kxw != null)
		{
			this.kxw.evz();
		}
		if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
		{
			PnDecorateDefault component6 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
			if (component6 != null)
			{
				component6.epc();
			}
		}
	}

	// Token: 0x0600271E RID: 10014 RVA: 0x001382C0 File Offset: 0x001364C0
	private void jmt()
	{
		BarHeroManager.gz gz = new BarHeroManager.gz();
		gz.kxs = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tqq());
			return;
		}
		gz.kxr = this.kxv;
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.tqr(), null), a.tqs(), new Action(gz.eem), null, 5756f);
	}

	// Token: 0x0600271F RID: 10015 RVA: 0x0013834C File Offset: 0x0013654C
	private void cbf()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
			if (this.btn_bless != null)
			{
				this.btn_bless.gameObject.SetActive(false);
			}
			if (this.btn_bar != null)
			{
				this.btn_bar.gameObject.SetActive(true);
			}
			return;
		}
		if (this.kxv.heroUnit.isHeroicSpirit)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
		}
		else
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(true);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(true);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(true);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(!this.kxv.heroUnit.isChild);
			}
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.kxv.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.kxv.heroUnit.bpo(this.kxv.heroUnit.quality)) >= 6 && !this.kxv.heroUnit.isChild;
		}
		if (this.btn_bless != null)
		{
			if (flag)
			{
				this.btn_bless.gameObject.SetActive(true);
				if (this.kxy == null)
				{
					Transform transform = this.btn_bless.transform.Find(a.tqt());
					this.kxy = ((transform != null) ? transform.GetComponent<Image>() : null);
					if (this.kxy == null)
					{
						this.kxy = this.btn_bless.GetComponent<Image>();
					}
				}
				if (this.kxy != null && this.kxw != null)
				{
					this.kxy.sprite = (this.kxv.heroUnit.isBlessed ? this.kxw.gene_bless_count_bg_bless : this.kxw.gene_bless_count_bg_normal);
				}
				this.btn_bless.interactable = !this.kxv.heroUnit.isBlessed;
			}
			else
			{
				this.btn_bless.gameObject.SetActive(false);
			}
		}
		if (this.btn_bar != null)
		{
			if (TownMng.kli != null && TownMng.kli.czp(a.tqu()) != null)
			{
				this.btn_bar.gameObject.SetActive(true);
				return;
			}
			this.btn_bar.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002720 RID: 10016 RVA: 0x00138768 File Offset: 0x00136968
	private void mwn()
	{
		BarHeroManager.ha ha = new BarHeroManager.ha();
		ha.kxu = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tqv());
			return;
		}
		ha.kxt = this.kxv;
		PnPopupComfirm component = UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>();
		string text = MainController.kfg.i18N_Controller.dhe(a.tqw(), null);
		string text2 = a.tqx();
		Action action = new Action(ha.een);
		Action action2 = null;
		int width = Screen.width;
		component.eyy(text, text2, action, action2, (float)0);
	}

	// Token: 0x06002721 RID: 10017 RVA: 0x001387F8 File Offset: 0x001369F8
	private void myf()
	{
		if (this.kxv != null)
		{
			this.kyb += Time.deltaTime;
			if (this.kyb >= -8764f)
			{
				this.kyb = 6164f;
				this.efc(this.kxv);
			}
		}
	}

	// Token: 0x06002722 RID: 10018 RVA: 0x0013884C File Offset: 0x00136A4C
	private void eit()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tqy());
			return;
		}
		if (this.kxv.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tqz(), null), a.tra(), null, -1690f);
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.kxv.bmr(true))
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.trb(), null), a.trc(), null, -8991f);
				if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
				{
					PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
					if (component != null)
					{
						component.ClosePanel();
					}
				}
				if (this.kxw != null)
				{
					this.kxw.evz();
				}
				if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
				{
					PnDecorateDefault component2 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
					if (component2 != null)
					{
						component2.epc();
					}
				}
			}
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a.trd());
		if (gameObject == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tre(), null), a.trf(), null, -8976f);
			return;
		}
		DecorateBar component3 = gameObject.GetComponent<DecorateBar>();
		if (component3 == null)
		{
			Debug.LogError(a.trg());
			return;
		}
		if (!component3.data.is_build)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.trh(), null), a.tri(), null, -9498f);
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(component3.nrr) && int.TryParse(component3.nrr, out num) && component3.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.trj(), null), a.trk(), null, -7815f);
			return;
		}
		if (this.kxv.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component4 = TownMng.kli.altar.GetComponent<AltarController>();
			if (component4 != null)
			{
				component4.zf(this.kxv.gameObject);
			}
		}
		if (this.kxv.heroUnit.isInHouse && this.kxv.nqi != null)
		{
			this.kxv.nqi.bak(this.kxv.heroUnit);
		}
		this.kxv.bmo(component3);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.trl(), null), a.trm(), null, -6028f);
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component5 = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component5 != null)
			{
				component5.ClosePanel();
			}
		}
		if (this.kxw != null)
		{
			this.kxw.evz();
		}
		if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
		{
			PnDecorateDefault component6 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
			if (component6 != null)
			{
				component6.epc();
			}
		}
	}

	// Token: 0x06002723 RID: 10019 RVA: 0x00138C04 File Offset: 0x00136E04
	private void chg()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
			if (this.btn_bless != null)
			{
				this.btn_bless.gameObject.SetActive(false);
			}
			if (this.btn_bar != null)
			{
				this.btn_bar.gameObject.SetActive(true);
			}
			return;
		}
		if (this.kxv.heroUnit.isHeroicSpirit)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
		}
		else
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(true);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(true);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(true);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(!this.kxv.heroUnit.isChild);
			}
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.kxv.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.kxv.heroUnit.bpo(this.kxv.heroUnit.quality)) >= 6 && !this.kxv.heroUnit.isChild;
		}
		if (this.btn_bless != null)
		{
			if (flag)
			{
				this.btn_bless.gameObject.SetActive(true);
				if (this.kxy == null)
				{
					Transform transform = this.btn_bless.transform.Find(a.trn());
					this.kxy = ((transform != null) ? transform.GetComponent<Image>() : null);
					if (this.kxy == null)
					{
						this.kxy = this.btn_bless.GetComponent<Image>();
					}
				}
				if (this.kxy != null && this.kxw != null)
				{
					this.kxy.sprite = (this.kxv.heroUnit.isBlessed ? this.kxw.gene_bless_count_bg_bless : this.kxw.gene_bless_count_bg_normal);
				}
				this.btn_bless.interactable = !this.kxv.heroUnit.isBlessed;
			}
			else
			{
				this.btn_bless.gameObject.SetActive(false);
			}
		}
		if (this.btn_bar != null)
		{
			if (TownMng.kli != null && TownMng.kli.czp(a.tro()) != null)
			{
				this.btn_bar.gameObject.SetActive(true);
				return;
			}
			this.btn_bar.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002724 RID: 10020 RVA: 0x00139020 File Offset: 0x00137220
	private void fhm()
	{
		if (this.t_name != null)
		{
			this.t_name.text = a.trp();
		}
		if (this.state_name1 != null)
		{
			this.state_name1.text = a.trq();
		}
		if (this.state_value1 != null)
		{
			this.state_value1.text = a.trr();
		}
		if (this.state_name2 != null)
		{
			this.state_name2.text = a.trs();
		}
		if (this.state_value2 != null)
		{
			this.state_value2.text = a.trt();
		}
		this.kxv = null;
	}

	// Token: 0x06002725 RID: 10021 RVA: 0x001390CC File Offset: 0x001372CC
	public void otq()
	{
		if (this.btn_rename != null)
		{
			this.btn_rename.onClick.RemoveAllListeners();
		}
		if (this.btn_scrf != null)
		{
			this.btn_scrf.onClick.RemoveAllListeners();
		}
		if (this.btn_kickout != null)
		{
			this.btn_kickout.onClick.RemoveAllListeners();
		}
		if (this.btn_bury != null)
		{
			this.btn_bury.onClick.RemoveAllListeners();
		}
		if (this.btn_bar != null)
		{
			this.btn_bar.onClick.RemoveAllListeners();
		}
		if (this.btn_bless != null)
		{
			this.btn_bless.onClick.RemoveAllListeners();
			if (this.kxz != null)
			{
				this.kxz.OnEnterChanged -= this.eer;
				this.kxz.OnExitChanged -= this.ees;
				this.kxz = null;
			}
			this.kya = false;
		}
		this.kxv = null;
	}

	// Token: 0x06002726 RID: 10022 RVA: 0x001391E0 File Offset: 0x001373E0
	private void eeq()
	{
		if (this.btn_bless == null || this.kya)
		{
			return;
		}
		this.kxz = this.btn_bless.gameObject.GetComponent<InfoMouseEvent>();
		if (this.kxz == null)
		{
			this.kxz = this.btn_bless.gameObject.AddComponent<InfoMouseEvent>();
		}
		this.kxz.OnEnterChanged += this.eer;
		this.kxz.OnExitChanged += this.ees;
		this.kya = true;
	}

	// Token: 0x06002727 RID: 10023 RVA: 0x00139274 File Offset: 0x00137474
	public void efc(HeroManager a)
	{
		if (a == this.kxv)
		{
			if (a.heroUnit.custom_name == a.s())
			{
				this.t_name.text = MainController.kfg.i18N_Controller.dhe(a.heroUnit.heroName, null);
			}
			else
			{
				this.t_name.text = a.heroUnit.custom_name;
			}
			if (this.t_name != null && a.heroUnit != null)
			{
				this.t_name.color = gm.dxw(a.heroUnit.quality);
			}
			this.eep();
			this.eet();
			this.efe();
			this.efd();
			if ((Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) && this.kxx != null)
			{
				this.kxx.egn();
				return;
			}
		}
		else
		{
			this.btn_rename.onClick.RemoveAllListeners();
			this.btn_scrf.onClick.RemoveAllListeners();
			this.btn_kickout.onClick.RemoveAllListeners();
			this.btn_bury.onClick.RemoveAllListeners();
			this.btn_bar.onClick.RemoveAllListeners();
			this.btn_bless.onClick.RemoveAllListeners();
			this.init(a);
		}
	}

	// Token: 0x06002728 RID: 10024 RVA: 0x001393CC File Offset: 0x001375CC
	private void hul()
	{
		BarHeroManager.ha ha = new BarHeroManager.ha();
		ha.kxu = this;
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tru());
			return;
		}
		ha.kxt = this.kxv;
		PnPopupComfirm component = UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>();
		string text = MainController.kfg.i18N_Controller.dhe(a.trv(), null);
		string text2 = a.trw();
		Action action = new Action(ha.een);
		Action action2 = null;
		int width = Screen.width;
		component.eyy(text, text2, action, action2, (float)0);
	}

	// Token: 0x06002729 RID: 10025 RVA: 0x0013945C File Offset: 0x0013765C
	public void ikj(HeroManager heroManager)
	{
		this.kxw = PnHeroManager.Instance;
		this.kxv = heroManager;
		if (heroManager.heroUnit.custom_name == a.trx())
		{
			this.t_name.text = MainController.kfg.i18N_Controller.dhe(heroManager.heroUnit.heroName, null);
		}
		else
		{
			this.t_name.text = heroManager.heroUnit.custom_name;
		}
		if (this.t_name != null && heroManager.heroUnit != null)
		{
			this.t_name.color = gm.dxw(heroManager.heroUnit.quality);
		}
		if (this.rename_input != null)
		{
			this.rename_input.GetComponent<RenameController>().init(this.t_name.gameObject);
		}
		this.kxx = this.portrait.GetComponent<BtnPortrait>();
		this.kxx.target = heroManager.gameObject;
		this.kxx.eha(heroManager.heroUnit.guid, false);
		this.eep();
		this.btn_rename.onClick.AddListener(new UnityAction(this.eew));
		this.btn_scrf.onClick.AddListener(new UnityAction(this.eex));
		this.btn_kickout.onClick.AddListener(new UnityAction(this.eey));
		this.btn_bury.onClick.AddListener(new UnityAction(this.eez));
		this.btn_bar.onClick.AddListener(new UnityAction(this.efa));
		this.btn_bless.onClick.AddListener(new UnityAction(this.efb));
		this.eev();
		this.eet();
		this.eeq();
		this.efe();
		this.efd();
	}

	// Token: 0x0600272A RID: 10026 RVA: 0x00139630 File Offset: 0x00137830
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.kxv != null)
		{
			this.kyb += Time.deltaTime;
			if (this.kyb >= 1f)
			{
				this.kyb = 0f;
				this.efc(this.kxv);
			}
		}
	}

	// Token: 0x0600272B RID: 10027 RVA: 0x00139684 File Offset: 0x00137884
	private void llt()
	{
		if (this.kxv == null || this.kxv.heroUnit == null || this.kxw == null)
		{
			return;
		}
		int num = this.kxw.nzv;
		this.state.gameObject.SetActive(true);
		this.dps.gameObject.SetActive(false);
		switch (num)
		{
		case 0:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text.text = num2.ToString() + a.@try() + MainController.kfg.i18N_Controller.dhe(a.trz(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tsa(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nql).ToString();
				return;
			}
			break;
		case 1:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text2 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text2.text = num2.ToString() + a.tsb() + MainController.kfg.i18N_Controller.dhe(a.tsc(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tsd(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 2:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text3 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text3.text = num2.ToString() + a.tse() + MainController.kfg.i18N_Controller.dhe(a.tsf(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tsg(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 3:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text4 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text4.text = num2.ToString() + a.tsh() + MainController.kfg.i18N_Controller.dhe(a.tsi(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tsj(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 4:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text5 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text5.text = num2.ToString() + a.tsk() + MainController.kfg.i18N_Controller.dhe(a.tsl(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tsm(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 5:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text6 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text6.text = num2.ToString() + a.tsn() + MainController.kfg.i18N_Controller.dhe(a.tso(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tsp(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
				return;
			}
			break;
		case 6:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text7 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text7.text = num2.ToString() + a.tsq() + MainController.kfg.i18N_Controller.dhe(a.tsr(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tss(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = this.kxv.heroUnit.bps(a.tst()).ToString(a.tsu());
				return;
			}
			break;
		case 7:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text8 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text8.text = num2.ToString() + a.tsv() + MainController.kfg.i18N_Controller.dhe(a.tsw(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tsx(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = (this.kxv.heroUnit.bps(a.tsy()) * -957f).ToString(a.tsz()) + a.tta();
				return;
			}
			break;
		case 8:
		{
			this.state.gameObject.SetActive(false);
			this.dps.gameObject.SetActive(true);
			float num3 = HeroDPSTracker.ksl.duw(this.kxv.heroUnit.guid).dvf();
			float num4 = HeroDPSTracker.ksl.dur();
			this.slider_dps.value = ((num4 > 3621f) ? (num3 / num4) : (-9630f));
			this.text_dps.text = num3.ToString(a.ttb());
			return;
		}
		default:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text9 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text9.text = num2.ToString() + a.ttc() + MainController.kfg.i18N_Controller.dhe(a.ttd(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tte(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
			}
			break;
		}
	}

	// Token: 0x0600272C RID: 10028 RVA: 0x00139E10 File Offset: 0x00138010
	private void eet()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
			if (this.btn_bless != null)
			{
				this.btn_bless.gameObject.SetActive(false);
			}
			if (this.btn_bar != null)
			{
				this.btn_bar.gameObject.SetActive(true);
			}
			return;
		}
		if (this.kxv.heroUnit.isHeroicSpirit)
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(false);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(false);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(false);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(false);
			}
		}
		else
		{
			if (this.btn_rename != null)
			{
				this.btn_rename.gameObject.SetActive(true);
			}
			if (this.btn_bury != null)
			{
				this.btn_bury.gameObject.SetActive(true);
			}
			if (this.btn_kickout != null)
			{
				this.btn_kickout.gameObject.SetActive(true);
			}
			if (this.btn_scrf != null)
			{
				this.btn_scrf.gameObject.SetActive(!this.kxv.heroUnit.isChild);
			}
		}
		int num = 8;
		if (TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null && component.altarUnit != null)
			{
				num = component.altarUnit.level;
			}
		}
		bool flag;
		if (num < 8)
		{
			flag = this.kxv.heroUnit.isBlessed;
		}
		else
		{
			flag = int.Parse(this.kxv.heroUnit.bpo(this.kxv.heroUnit.quality)) >= 6 && !this.kxv.heroUnit.isChild;
		}
		if (this.btn_bless != null)
		{
			if (flag)
			{
				this.btn_bless.gameObject.SetActive(true);
				if (this.kxy == null)
				{
					Transform transform = this.btn_bless.transform.Find(a.hnq());
					this.kxy = ((transform != null) ? transform.GetComponent<Image>() : null);
					if (this.kxy == null)
					{
						this.kxy = this.btn_bless.GetComponent<Image>();
					}
				}
				if (this.kxy != null && this.kxw != null)
				{
					this.kxy.sprite = (this.kxv.heroUnit.isBlessed ? this.kxw.gene_bless_count_bg_bless : this.kxw.gene_bless_count_bg_normal);
				}
				this.btn_bless.interactable = !this.kxv.heroUnit.isBlessed;
			}
			else
			{
				this.btn_bless.gameObject.SetActive(false);
			}
		}
		if (this.btn_bar != null)
		{
			if (TownMng.kli != null && TownMng.kli.czp(a.fdl()) != null)
			{
				this.btn_bar.gameObject.SetActive(true);
				return;
			}
			this.btn_bar.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600272D RID: 10029 RVA: 0x0013A22C File Offset: 0x0013842C
	private void hzk()
	{
		if (this.kxv != null)
		{
			this.kyb += Time.deltaTime;
			if (this.kyb >= -3636f)
			{
				this.kyb = 8354f;
				this.efc(this.kxv);
			}
		}
	}

	// Token: 0x0600272E RID: 10030 RVA: 0x0013A280 File Offset: 0x00138480
	private void grk()
	{
		if (this.kxv == null || this.kxv.heroUnit == null || this.kxw == null)
		{
			return;
		}
		int num = this.kxw.nzv;
		this.state.gameObject.SetActive(true);
		this.dps.gameObject.SetActive(false);
		switch (num)
		{
		case 0:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text.text = num2.ToString() + a.ttf() + MainController.kfg.i18N_Controller.dhe(a.ttg(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tth(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nql).ToString();
				return;
			}
			break;
		case 1:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text2 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text2.text = num2.ToString() + a.tti() + MainController.kfg.i18N_Controller.dhe(a.ttj(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.ttk(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 2:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text3 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text3.text = num2.ToString() + a.ttl() + MainController.kfg.i18N_Controller.dhe(a.ttm(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.ttn(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 3:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text4 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text4.text = num2.ToString() + a.tto() + MainController.kfg.i18N_Controller.dhe(a.ttp(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.ttq(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 4:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text5 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text5.text = num2.ToString() + a.ttr() + MainController.kfg.i18N_Controller.dhe(a.tts(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.ttt(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqs).ToString();
				return;
			}
			break;
		case 5:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text6 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text6.text = num2.ToString() + a.ttu() + MainController.kfg.i18N_Controller.dhe(a.ttv(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.ttw(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
				return;
			}
			break;
		case 6:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text7 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text7.text = num2.ToString() + a.ttx() + MainController.kfg.i18N_Controller.dhe(a.tty(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.ttz(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = this.kxv.heroUnit.bps(a.tua()).ToString(a.tub());
				return;
			}
			break;
		case 7:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text8 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text8.text = num2.ToString() + a.tuc() + MainController.kfg.i18N_Controller.dhe(a.tud(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tue(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = (this.kxv.heroUnit.bps(a.tuf()) * 7266f).ToString(a.tug()) + a.tuh();
				return;
			}
			break;
		case 8:
		{
			this.state.gameObject.SetActive(false);
			this.dps.gameObject.SetActive(true);
			float num3 = HeroDPSTracker.ksl.duw(this.kxv.heroUnit.guid).dvf();
			float num4 = HeroDPSTracker.ksl.dur();
			this.slider_dps.value = ((num4 > -5816f) ? (num3 / num4) : 2762f);
			this.text_dps.text = num3.ToString(a.tui());
			return;
		}
		default:
			if (this.state_value1 != null)
			{
				TMP_Text tmp_Text9 = this.state_value1;
				int num2 = this.kxv.heroUnit.age;
				tmp_Text9.text = num2.ToString() + a.tuj() + MainController.kfg.i18N_Controller.dhe(a.tuk(), null);
			}
			if (this.state_name2 != null)
			{
				this.state_name2.text = MainController.kfg.i18N_Controller.dhi(a.tul(), null);
			}
			if (this.state_value2 != null)
			{
				this.state_value2.text = ((int)this.kxv.heroUnit.nqk).ToString();
			}
			break;
		}
	}

	// Token: 0x0600272F RID: 10031 RVA: 0x0013AA0C File Offset: 0x00138C0C
	private void esx()
	{
		if (this.kxv == null || this.kxv.heroUnit == null)
		{
			Debug.LogError(a.tum());
			return;
		}
		if (this.kxv.heroUnit.isDead)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tun(), null), a.tuo(), null, -5948f);
			return;
		}
		if (this.kxv.heroUnit.isInBar)
		{
			if (this.kxv.bmr(true))
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tup(), null), a.tuq(), null, 5414f);
				if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
				{
					PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
					if (component != null)
					{
						component.ClosePanel();
					}
				}
				if (this.kxw != null)
				{
					this.kxw.evz();
				}
				if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
				{
					PnDecorateDefault component2 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
					if (component2 != null)
					{
						component2.epc();
					}
				}
			}
			return;
		}
		GameObject gameObject = TownMng.kli.czp(a.tur());
		if (gameObject == null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tus(), null), a.tut(), null, -4680f);
			return;
		}
		DecorateBar component3 = gameObject.GetComponent<DecorateBar>();
		if (component3 == null)
		{
			Debug.LogError(a.tuu());
			return;
		}
		if (!component3.data.is_build)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tuv(), null), a.tuw(), null, 68f);
			return;
		}
		int num = 0;
		if (!string.IsNullOrEmpty(component3.nrr) && int.TryParse(component3.nrr, out num) && component3.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tux(), null), a.tuy(), null, -9866f);
			return;
		}
		if (this.kxv.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component4 = TownMng.kli.altar.GetComponent<AltarController>();
			if (component4 != null)
			{
				component4.zf(this.kxv.gameObject);
			}
		}
		if (this.kxv.heroUnit.isInHouse && this.kxv.nqi != null)
		{
			this.kxv.nqi.bak(this.kxv.heroUnit);
		}
		this.kxv.bmo(component3);
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tuz(), null), a.tva(), null, -9299f);
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component5 = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component5 != null)
			{
				component5.ClosePanel();
			}
		}
		if (this.kxw != null)
		{
			this.kxw.evz();
		}
		if (UIController.oac != null && UIController.oac.pnDecorateDefault != null)
		{
			PnDecorateDefault component6 = UIController.oac.pnDecorateDefault.GetComponent<PnDecorateDefault>();
			if (component6 != null)
			{
				component6.epc();
			}
		}
	}

	// Token: 0x06002730 RID: 10032 RVA: 0x0013ADC4 File Offset: 0x00138FC4
	private void eeu()
	{
		if (this.t_name != null)
		{
			this.t_name.text = a.s();
		}
		if (this.state_name1 != null)
		{
			this.state_name1.text = a.s();
		}
		if (this.state_value1 != null)
		{
			this.state_value1.text = a.s();
		}
		if (this.state_name2 != null)
		{
			this.state_name2.text = a.s();
		}
		if (this.state_value2 != null)
		{
			this.state_value2.text = a.s();
		}
		this.kxv = null;
	}

	// Token: 0x04000AEE RID: 2798
	private HeroManager kxv;

	// Token: 0x04000AEF RID: 2799
	private PnHeroManager kxw;

	// Token: 0x04000AF0 RID: 2800
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject portrait;

	// Token: 0x04000AF1 RID: 2801
	private BtnPortrait kxx;

	// Token: 0x04000AF2 RID: 2802
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_name;

	// Token: 0x04000AF3 RID: 2803
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform gene_content;

	// Token: 0x04000AF4 RID: 2804
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg_outline;

	// Token: 0x04000AF5 RID: 2805
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg;

	// Token: 0x04000AF6 RID: 2806
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject SleepState;

	// Token: 0x04000AF7 RID: 2807
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_rename;

	// Token: 0x04000AF8 RID: 2808
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_scrf;

	// Token: 0x04000AF9 RID: 2809
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_kickout;

	// Token: 0x04000AFA RID: 2810
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_bury;

	// Token: 0x04000AFB RID: 2811
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_bar;

	// Token: 0x04000AFC RID: 2812
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_bless;

	// Token: 0x04000AFD RID: 2813
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI state_name1;

	// Token: 0x04000AFE RID: 2814
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI state_value1;

	// Token: 0x04000AFF RID: 2815
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI state_name2;

	// Token: 0x04000B00 RID: 2816
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI state_value2;

	// Token: 0x04000B01 RID: 2817
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject state;

	// Token: 0x04000B02 RID: 2818
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject dps;

	// Token: 0x04000B03 RID: 2819
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Slider slider_dps;

	// Token: 0x04000B04 RID: 2820
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_dps;

	// Token: 0x04000B05 RID: 2821
	private Image kxy;

	// Token: 0x04000B06 RID: 2822
	private InfoMouseEvent kxz;

	// Token: 0x04000B07 RID: 2823
	private bool kya;

	// Token: 0x04000B08 RID: 2824
	private float kyb;

	// Token: 0x04000B09 RID: 2825
	private const float kyc = 1f;

	// Token: 0x04000B0A RID: 2826
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject rename_input;

	// Token: 0x020001E1 RID: 481
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class gz
	{
		// Token: 0x06002731 RID: 10033 RVA: 0x0013AE70 File Offset: 0x00139070
		internal void eem()
		{
			if (this.kxr == null)
			{
				Debug.LogError(a.tmb());
				return;
			}
			Debug.Log(a.tmc());
			this.kxr.bna();
			if (this.kxs.kxw != null)
			{
				this.kxs.kxw.evz();
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x0013AED0 File Offset: 0x001390D0
		internal void dzc()
		{
			if (this.kxr == null)
			{
				Debug.LogError(a.tmd());
				return;
			}
			Debug.Log(a.tme());
			this.kxr.bna();
			if (this.kxs.kxw != null)
			{
				this.kxs.kxw.evz();
			}
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x0013AF30 File Offset: 0x00139130
		internal void bpb()
		{
			if (this.kxr == null)
			{
				Debug.LogError(a.tmf());
				return;
			}
			Debug.Log(a.tmg());
			this.kxr.bna();
			if (this.kxs.kxw != null)
			{
				this.kxs.kxw.evz();
			}
		}

		// Token: 0x04000B0B RID: 2827
		public HeroManager kxr;

		// Token: 0x04000B0C RID: 2828
		public BarHeroManager kxs;
	}

	// Token: 0x020001E2 RID: 482
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ha
	{
		// Token: 0x06002736 RID: 10038 RVA: 0x0013AF90 File Offset: 0x00139190
		internal void een()
		{
			if (this.kxt == null || this.kxt.heroUnit == null)
			{
				Debug.LogError(a.tmh());
				return;
			}
			if (this.kxt.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
			{
				AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
				if (component != null)
				{
					GameObject gameObject = null;
					if (component.hero1 != null && component.hero1 == this.kxt.gameObject)
					{
						gameObject = component.hero2;
					}
					else if (component.hero2 != null && component.hero2 == this.kxt.gameObject)
					{
						gameObject = component.hero1;
					}
					if (gameObject != null)
					{
						HeroManager component2 = gameObject.GetComponent<HeroManager>();
						if (component2 != null && component2.heroUnit != null && component2.heroUnit.isBlessed)
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.tmi(), null), a.es(), null, 0f);
							return;
						}
					}
				}
			}
			Debug.Log(a.tmj());
			this.kxt.heroUnit.isBlessed = true;
			if (FXController.ntt != null && this.kxt.transform != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_bless_light, this.kxt.transform, 15f);
			}
			if (SteamAchievementMng.Instance != null)
			{
				SteamAchievementMng.Instance.dnl();
			}
			if (this.kxu.kxv == this.kxt)
			{
				this.kxu.eet();
			}
			if (this.kxu.kxw != null)
			{
				this.kxu.kxw.evz();
			}
		}

		// Token: 0x04000B0D RID: 2829
		public HeroManager kxt;

		// Token: 0x04000B0E RID: 2830
		public BarHeroManager kxu;
	}
}
