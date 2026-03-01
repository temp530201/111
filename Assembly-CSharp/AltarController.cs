using System;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using Unity.VisualScripting;
using UnityEngine;

// Token: 0x0200002A RID: 42
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class AltarController : MonoBehaviour, cu
{
	// Token: 0x14000004 RID: 4
	// (add) Token: 0x0600021F RID: 543 RVA: 0x00010CE0 File Offset: 0x0000EEE0
	// (remove) Token: 0x060001FF RID: 511 RVA: 0x00010040 File Offset: 0x0000E240
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnEggCreated;

	// Token: 0x06000200 RID: 512 RVA: 0x00010075 File Offset: 0x0000E275
	public void xt(string a)
	{
		this.AnimatorHelp.dsq(a);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00010084 File Offset: 0x0000E284
	[CompilerGenerated]
	public void fse(Action value)
	{
		Action action = this.OnEggCreated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEggCreated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void nyw()
	{
	}

	// Token: 0x06000203 RID: 515 RVA: 0x000100B9 File Offset: 0x0000E2B9
	public void jzc()
	{
		UIController.oac.pnAltarRite.GetComponent<PnAltarRite>().ux();
	}

	// Token: 0x06000204 RID: 516 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void xw(float a)
	{
	}

	// Token: 0x06000205 RID: 517 RVA: 0x000100CF File Offset: 0x0000E2CF
	public void jlr()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
	}

	// Token: 0x06000206 RID: 518 RVA: 0x000100E8 File Offset: 0x0000E2E8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.jcy = this.altarTrans.Find(a.pf()).transform.localPosition;
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.isAlatarSkin = false;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.spriteMaterial = this.altarTrans.Find(a.pg()).GetComponent<SpriteRenderer>().material;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0001018C File Offset: 0x0000E38C
	public void xo()
	{
		this.altarTrans.transform.localPosition = new Vector3(0f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph), 0f);
		base.GetComponent<BoxCollider>().center = new Vector3(0f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph) + 33f, 0f);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00010218 File Offset: 0x0000E418
	public void xp()
	{
		this.isAlatarSkin = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.devSupportAltarSkin;
		if (this.isAlatarSkin)
		{
			FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.ph()), new Vector3(0f, 0f, 0f));
			this.altar_0.SetActive(false);
			this.altar_1.SetActive(true);
			this.spriteMaterial = this.altarTrans.Find(a.pi()).GetComponent<SpriteRenderer>().material;
			this.current_altar_animator.runtimeAnimatorController = this.altar_skin_animator;
			this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
			this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
			this.altarTrans.Find(a.pf()).transform.localPosition = this.jcy + new Vector3(0f, 30f, 0f);
			return;
		}
		FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.ph()), new Vector3(0f, 0f, 0f));
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.spriteMaterial = this.altarTrans.Find(a.pg()).GetComponent<SpriteRenderer>().material;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
		this.altarTrans.Find(a.pf()).transform.localPosition = this.jcy;
	}

	// Token: 0x06000209 RID: 521 RVA: 0x000103FB File Offset: 0x0000E5FB
	public void ta()
	{
		Debug.Log(a.pj());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.pk(), null), a.pl(), null, 834f);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00010434 File Offset: 0x0000E634
	private void zb(HeroUnit a, string b, float c, string d)
	{
		float num = c / 100f;
		a.bpt(b, num, ch.Blessed, a.pm() + d);
	}

	// Token: 0x0600020B RID: 523 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void olc(Vector3 position)
	{
	}

	// Token: 0x0600020C RID: 524 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void gft(float a)
	{
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00010460 File Offset: 0x0000E660
	public bool xu()
	{
		return (this.hero1 != null && this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed) || (this.hero2 != null && this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x000104BC File Offset: 0x0000E6BC
	private void eav(GameObject a)
	{
		bool flag = a == this.hero1;
		(flag ? this.fx_lightning_l : this.fx_lightning_r).SetActive(false);
		a.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.pn()));
		a.GetComponent<Collider>().excludeLayers = 81;
		a.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)29;
		HeroManager component = a.GetComponent<HeroManager>();
		component.fsm.bga(m.patrol);
		component.heroUnit.isInAltar = false;
		component.bnq();
		component.bno();
		if (flag)
		{
			this.hero1 = null;
			return;
		}
		this.hero2 = null;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00010569 File Offset: 0x0000E769
	private float mll(float a, float b, int c)
	{
		return ge.dta(a, b, c);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00010574 File Offset: 0x0000E774
	public bool yj(GameObject a)
	{
		bool flag = this.yk(a);
		Debug.Log(a.po());
		if (flag)
		{
			a.GetComponent<HeroAction>().bka();
			this.yl(a);
			if (UIController.oac.pnAltar.activeSelf)
			{
				UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
			}
			this.ym();
			return true;
		}
		a.GetComponent<HeroManager>().heroUnit.isInAltar = false;
		a.GetComponent<HeroManager>().fsm.bga(m.patrol);
		return false;
	}

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x0600026E RID: 622 RVA: 0x00013928 File Offset: 0x00011B28
	// (remove) Token: 0x06000211 RID: 529 RVA: 0x000105F8 File Offset: 0x0000E7F8
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnHeroRecruited;

	// Token: 0x06000212 RID: 530 RVA: 0x0001062D File Offset: 0x0000E82D
	public void yh()
	{
		Debug.Log(a.pp());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.pq(), null), a.pr(), null, 0f);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x000100CF File Offset: 0x0000E2CF
	public void joz()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00010664 File Offset: 0x0000E864
	private void gtc(HeroUnit a, string b, float c, string d)
	{
		float num = c / -3608f;
		a.bpt(b, num, ch.Blessed, a.ps() + d);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0001068E File Offset: 0x0000E88E
	public dk njc()
	{
		return dk.Altar;
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00010691 File Offset: 0x0000E891
	public void dji()
	{
		Debug.Log(a.pt());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.pu(), null), a.pv(), null, 8546f);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x000106C7 File Offset: 0x0000E8C7
	public void oha()
	{
		this.fx_altar_light.SetActive(false);
	}

	// Token: 0x06000218 RID: 536 RVA: 0x000106D8 File Offset: 0x0000E8D8
	public void gmz()
	{
		if (this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero1, this.hero2);
			this.hero2.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
			this.hero2 = null;
		}
		else if (this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero2, this.hero1);
			this.hero1.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
			this.hero1 = null;
		}
		if (this.hero1 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
		}
		else if (this.hero2 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
		}
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00010850 File Offset: 0x0000EA50
	public void ye()
	{
		if (this.altarUnit.level >= iz.fnr().Count - 1)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.pw(), null), a.es(), null, 0f);
			return;
		}
		TownMng.kli.dbe(a.px(), this.altarUnit.npb, a.s());
		this.altarUnit.zu();
		ActivityEventManager.Instance.bzk();
		this.yi();
		MainController.kfg.wallAutoAdapter.dcv();
		this.yh();
		SteamAchievementMng.Instance.dnb(this.altarUnit.level.ToString());
		if (int.Parse(iz.fnp(this.altarUnit.level.ToString()).lpe) > 0)
		{
			SteamAchievementMng.Instance.dne();
		}
		this.xo();
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00010940 File Offset: 0x0000EB40
	private void kmo()
	{
		this.jcy = this.altarTrans.Find(a.py()).transform.localPosition;
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.isAlatarSkin = false;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.spriteMaterial = this.altarTrans.Find(a.pz()).GetComponent<SpriteRenderer>().material;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
	}

	// Token: 0x0600021B RID: 539 RVA: 0x000109E4 File Offset: 0x0000EBE4
	public void htr()
	{
		this.altarTrans.transform.localPosition = new Vector3(-5547f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph), 1338f);
		base.GetComponent<BoxCollider>().center = new Vector3(1122f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph) + 6490f, 490f);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00010A70 File Offset: 0x0000EC70
	public bool ezq(GameObject a)
	{
		if (TownMng.kli.game_mode != ep.Normal)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.qa(), null), a.qb(), null, 610f);
			return false;
		}
		if (!this.altarUnit.noy)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.qc(), null), a.qd(), null, 6519f);
			return false;
		}
		if (!this.altarUnit.zv())
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.qe(), null), a.qf(), null, -213f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.qg(), null), a.qh(), null, 5998f);
			return false;
		}
		if (this.hero1 != null && this.hero2 != null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.qi(), null), a.qj(), null, 9374f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.age < -42)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.qk(), null), a.ql(), null, -8169f);
			return false;
		}
		if (this.hero1 != null && this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.qm(), null), a.qn(), null, -1545f);
			return false;
		}
		if (this.hero2 != null && this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.qo(), null), a.qp(), null, -595f);
			return false;
		}
		return true;
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00010CB4 File Offset: 0x0000EEB4
	private void mpe(HeroUnit a, string b, float c, string d)
	{
		float num = c / -4621f;
		a.bpt(b, num, ch.Blessed, a.qq() + d);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00010075 File Offset: 0x0000E275
	public void bsq(string a)
	{
		this.AnimatorHelp.dsq(a);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void grl()
	{
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00010D15 File Offset: 0x0000EF15
	public void yd()
	{
		UIController.oac.fdj();
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekd(this);
	}

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000222 RID: 546 RVA: 0x00010D38 File Offset: 0x0000EF38
	// (remove) Token: 0x0600027B RID: 635 RVA: 0x000141A8 File Offset: 0x000123A8
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnAltarAnimComplete;

	// Token: 0x06000223 RID: 547 RVA: 0x00010D6D File Offset: 0x0000EF6D
	public void lmg()
	{
		this.yb();
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00010D75 File Offset: 0x0000EF75
	public void yr()
	{
		this.fx_altar_light.SetActive(true);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00010D84 File Offset: 0x0000EF84
	public void yq()
	{
		this.yp();
		FriendshipMng.kdz.cgv(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy, TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.quality, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.quality, this.spawn_point.transform.position, (float)TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.age, (float)TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.age, TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nra, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nra);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, this.spawn_point.transform, 5f);
		TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().bev();
		TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().bev();
		TownMng.kli.townData.cvh(2);
		TownMng.kli.townData.cuw(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.guid);
		TownMng.kli.townData.cuw(TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.guid);
		TownMng.kli.altar.GetComponent<AltarController>().hero1 = null;
		TownMng.kli.altar.GetComponent<AltarController>().hero2 = null;
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
		Action onEggCreated = this.OnEggCreated;
		if (onEggCreated == null)
		{
			return;
		}
		onEggCreated();
	}

	// Token: 0x06000226 RID: 550 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lzl()
	{
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00011000 File Offset: 0x0000F200
	public void btj()
	{
		if (this.xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.yv();
			if (this.hero1 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h2_anchor.transform, -4624f);
			}
			if (this.hero2 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h1_anchor.transform, -2522f);
			}
		}
		else
		{
			TownMng.kli.cyo();
		}
		this.yi();
		Action onHeroRecruited = this.OnHeroRecruited;
		if (onHeroRecruited != null)
		{
			onHeroRecruited();
		}
		TownMng.kli.townData.cuq();
	}

	// Token: 0x06000228 RID: 552 RVA: 0x000110D4 File Offset: 0x0000F2D4
	private string yy(string a)
	{
		if (a == a.qr())
		{
			return MainController.kfg.i18N_Controller.dhi(a.qv(), null);
		}
		if (a == a.qs())
		{
			return MainController.kfg.i18N_Controller.dhi(a.qw(), null);
		}
		if (a == a.qt())
		{
			return MainController.kfg.i18N_Controller.dhi(a.qx(), null);
		}
		if (!(a == a.qu()))
		{
			return a.s();
		}
		return MainController.kfg.i18N_Controller.dhi(a.qy(), null);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00011174 File Offset: 0x0000F374
	public void xs(float a, string b)
	{
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(a, b, default(Color), false, false);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x000111A2 File Offset: 0x0000F3A2
	public void yf()
	{
		TownMng.kli.cyk();
		this.yi();
	}

	// Token: 0x0600022B RID: 555 RVA: 0x000111B4 File Offset: 0x0000F3B4
	public void cok()
	{
		this.spriteMaterial.SetFloat(a.qz(), -4083f);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x000111CB File Offset: 0x0000F3CB
	public void gii()
	{
		this.ya();
	}

	// Token: 0x0600022D RID: 557 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void mvq(Vector3 position)
	{
	}

	// Token: 0x0600022E RID: 558 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void cbh()
	{
	}

	// Token: 0x0600022F RID: 559 RVA: 0x000100B9 File Offset: 0x0000E2B9
	public void ned()
	{
		UIController.oac.pnAltarRite.GetComponent<PnAltarRite>().ux();
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00010D15 File Offset: 0x0000EF15
	public void hbs()
	{
		UIController.oac.fdj();
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekd(this);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x000111D4 File Offset: 0x0000F3D4
	private void zc(GameObject a)
	{
		if (this.fx_altar_light != null)
		{
			this.fx_altar_light.SetActive(true);
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null)
		{
			component.bob();
		}
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00011214 File Offset: 0x0000F414
	public void gur()
	{
		if (this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero1, this.hero2);
			this.hero2.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
			this.hero2 = null;
		}
		else if (this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero2, this.hero1);
			this.hero1.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
			this.hero1 = null;
		}
		if (this.hero1 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
		}
		else if (this.hero2 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
		}
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0001138C File Offset: 0x0000F58C
	public void cme()
	{
		if (this.xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.yv();
			if (this.hero1 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h2_anchor.transform, 3301f);
			}
			if (this.hero2 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h1_anchor.transform, 9142f);
			}
		}
		else
		{
			TownMng.kli.cyo();
		}
		this.yi();
		Action onHeroRecruited = this.OnHeroRecruited;
		if (onHeroRecruited != null)
		{
			onHeroRecruited();
		}
		TownMng.kli.townData.cuq();
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0001145D File Offset: 0x0000F65D
	public void zf(GameObject a)
	{
		Debug.Log(a.ra());
		if (a != this.hero1 && a != this.hero2)
		{
			return;
		}
		this.zg(a);
		this.ym();
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00011494 File Offset: 0x0000F694
	private void fqm(GameObject a, GameObject b)
	{
		HeroUnit heroUnit = a.GetComponent<HeroManager>().heroUnit;
		string text = b.GetComponent<HeroManager>().heroUnit.nqy;
		string text2 = a.rb();
		string text3 = text;
		for (int i = 0; i < text3.Length; i++)
		{
			string text4 = text3[i].ToString();
			string text5 = this.yz(text4);
			if (!string.IsNullOrEmpty(text5))
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text4))
				{
					heroUnit.geneBlessCount[text4] = 0;
				}
				int num = heroUnit.geneBlessCount[text4];
				kd kd = ke.gbz(text4);
				if (kd == null)
				{
					Debug.LogWarning(a.rc() + text4 + a.rd());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					Debug.Log(a.re() + num4.ToString() + a.rf());
					text2 = string.Concat(new string[]
					{
						text2,
						this.yy(text4),
						a.rg(),
						num4.ToString(a.rh()),
						a.ri()
					});
					this.zb(heroUnit, text5, num4, text4);
					heroUnit.geneBlessCount[text4] = num + 1;
					Debug.Log(string.Format(a.rj(), new object[] { heroUnit.heroName, text4, text5, num4 }) + text2 + a.rk());
				}
			}
		}
		UIController.oac.fde(text2, a.rl(), a.transform.Find(a.rm()), -2367f);
		this.zc(a);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00011660 File Offset: 0x0000F860
	private string mvv(string a)
	{
		if (a == a.rn())
		{
			return MainController.kfg.i18N_Controller.dhi(a.rr(), null);
		}
		if (a == a.ro())
		{
			return MainController.kfg.i18N_Controller.dhi(a.rs(), null);
		}
		if (a == a.rp())
		{
			return MainController.kfg.i18N_Controller.dhi(a.rt(), null);
		}
		if (!(a == a.rq()))
		{
			return a.rv();
		}
		return MainController.kfg.i18N_Controller.dhi(a.ru(), null);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lnm(Vector3 a)
	{
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00011700 File Offset: 0x0000F900
	public void dkj()
	{
		this.isAlatarSkin = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.devSupportAltarSkin;
		if (this.isAlatarSkin)
		{
			FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.rw()), new Vector3(5516f, 7786f, -5590f));
			this.altar_0.SetActive(false);
			this.altar_1.SetActive(true);
			this.spriteMaterial = this.altarTrans.Find(a.rx()).GetComponent<SpriteRenderer>().material;
			this.current_altar_animator.runtimeAnimatorController = this.altar_skin_animator;
			this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
			this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
			this.altarTrans.Find(a.ry()).transform.localPosition = this.jcy + new Vector3(-7715f, 6914f, -4562f);
			return;
		}
		FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.rz()), new Vector3(-3155f, -5884f, 2215f));
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.spriteMaterial = this.altarTrans.Find(a.sa()).GetComponent<SpriteRenderer>().material;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
		this.altarTrans.Find(a.sb()).transform.localPosition = this.jcy;
	}

	// Token: 0x06000239 RID: 569 RVA: 0x000118E3 File Offset: 0x0000FAE3
	public void ze()
	{
		this.fx_rite_wait_hero.SetActive(false);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000111CB File Offset: 0x0000F3CB
	public void zh()
	{
		this.ya();
	}

	// Token: 0x0600023B RID: 571 RVA: 0x000118F4 File Offset: 0x0000FAF4
	public void cmu()
	{
		if (this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero1, this.hero2);
			this.hero2.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
			this.hero2 = null;
		}
		else if (this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero2, this.hero1);
			this.hero1.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
			this.hero1 = null;
		}
		if (this.hero1 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
		}
		else if (this.hero2 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
		}
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00010569 File Offset: 0x0000E769
	private float za(float a, float b, int c)
	{
		return ge.dta(a, b, c);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00011A6C File Offset: 0x0000FC6C
	public void chv()
	{
		this.altarTrans.transform.localPosition = new Vector3(-3909f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph), -6382f);
		base.GetComponent<BoxCollider>().center = new Vector3(1282f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph) + -3370f, -2601f);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00011AF8 File Offset: 0x0000FCF8
	[CompilerGenerated]
	public void cmk(Action value)
	{
		Action action = this.OnAltarAnimComplete;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnAltarAnimComplete, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00011B30 File Offset: 0x0000FD30
	public void yn()
	{
		if (this.hero1 == null || this.hero2 == null)
		{
			if (this.hero1 != null)
			{
				this.hero1.GetComponent<HeroManager>().bno();
			}
			if (this.hero2 != null)
			{
				this.hero2.GetComponent<HeroManager>().bno();
			}
			this.altarUnit.currentRiteReadyProcess = 0f;
			this.altarUnit.riteReady = false;
			this.ys();
			if (UIController.oac.BtnCreateEgg.activeSelf)
			{
				UIController.oac.BtnCreateEgg.SetActive(false);
			}
			if (this.hero1 == null && this.hero2 == null)
			{
				this.fx_lightning_l.SetActive(false);
				this.fx_lightning_r.SetActive(false);
				this.fx_book.SetActive(false);
			}
			return;
		}
		if (this.hero1 != null && this.hero2 != null)
		{
			this.altarUnit.currentRiteReadyProcess += Time.deltaTime;
			this.hero1.GetComponent<HeroManager>().bnn(this.altarUnit.currentRiteReadyProcess / this.jcz);
			this.hero2.GetComponent<HeroManager>().bnn(this.altarUnit.currentRiteReadyProcess / this.jcz);
			if (this.altarUnit.currentRiteReadyProcess >= this.jcz)
			{
				this.altarUnit.currentRiteReadyProcess = this.jcz;
				if (!this.altarUnit.riteReady)
				{
					this.altarUnit.riteReady = true;
					this.yr();
				}
			}
		}
		if (this.altarUnit.riteReady)
		{
			this.yo();
			return;
		}
		this.ys();
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00010D6D File Offset: 0x0000EF6D
	public void zi()
	{
		this.yb();
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00011CF8 File Offset: 0x0000FEF8
	public bool jxy(GameObject a)
	{
		if (TownMng.kli.game_mode != ep.Normal)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.sc(), null), a.sd(), null, 5138f);
			return false;
		}
		if (!this.altarUnit.noy)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.se(), null), a.sf(), null, 7422f);
			return false;
		}
		if (!this.altarUnit.zv())
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.sg(), null), a.sh(), null, 2818f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.si(), null), a.sj(), null, -7340f);
			return false;
		}
		if (this.hero1 != null && this.hero2 != null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.sk(), null), a.sl(), null, 4875f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.age < -18)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.sm(), null), a.sn(), null, 3916f);
			return false;
		}
		if (this.hero1 != null && this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.so(), null), a.sp(), null, -2774f);
			return false;
		}
		if (this.hero2 != null && this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.sq(), null), a.sr(), null, -8426f);
			return false;
		}
		return true;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00011F3C File Offset: 0x0001013C
	public void mbn()
	{
		this.fx_rite_wait_hero.SetActive(true);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00011F4A File Offset: 0x0001014A
	public void kqs()
	{
		this.altarUnit = new AltarUnit();
		this.altarUnit.zt(0);
		this.xo();
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00011F69 File Offset: 0x00010169
	public void yo()
	{
		if (!UIController.oac.BtnCreateEgg.activeSelf)
		{
			UIController.oac.BtnCreateEgg.SetActive(true);
		}
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00011F8C File Offset: 0x0001018C
	public void jvd()
	{
		this.isAlatarSkin = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.devSupportAltarSkin;
		if (this.isAlatarSkin)
		{
			FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.ss()), new Vector3(4171f, -6775f, -7040f));
			this.altar_0.SetActive(false);
			this.altar_1.SetActive(true);
			this.spriteMaterial = this.altarTrans.Find(a.st()).GetComponent<SpriteRenderer>().material;
			this.current_altar_animator.runtimeAnimatorController = this.altar_skin_animator;
			this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
			this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
			this.altarTrans.Find(a.su()).transform.localPosition = this.jcy + new Vector3(-8661f, -4215f, 864f);
			return;
		}
		FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.sv()), new Vector3(1327f, 941f, -1830f));
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.spriteMaterial = this.altarTrans.Find(a.sw()).GetComponent<SpriteRenderer>().material;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
		this.altarTrans.Find(a.sx()).transform.localPosition = this.jcy;
	}

	// Token: 0x06000246 RID: 582 RVA: 0x0001216F File Offset: 0x0001036F
	public void ym()
	{
		this.fx_book.SetActive(this.fx_lightning_l.activeSelf || this.fx_lightning_r.activeSelf);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00012198 File Offset: 0x00010398
	[CompilerGenerated]
	public void epw(Action value)
	{
		Action action = this.OnEggCreated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEggCreated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x000121D0 File Offset: 0x000103D0
	public void fsq()
	{
		this.isAlatarSkin = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.devSupportAltarSkin;
		if (this.isAlatarSkin)
		{
			FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.sy()), new Vector3(410f, 241f, -1158f));
			this.altar_0.SetActive(false);
			this.altar_1.SetActive(true);
			this.spriteMaterial = this.altarTrans.Find(a.sz()).GetComponent<SpriteRenderer>().material;
			this.current_altar_animator.runtimeAnimatorController = this.altar_skin_animator;
			this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
			this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
			this.altarTrans.Find(a.ta()).transform.localPosition = this.jcy + new Vector3(-8915f, -6428f, 5099f);
			return;
		}
		FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.tb()), new Vector3(7600f, 5792f, 6771f));
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.spriteMaterial = this.altarTrans.Find(a.tc()).GetComponent<SpriteRenderer>().material;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
		this.altarTrans.Find(a.td()).transform.localPosition = this.jcy;
	}

	// Token: 0x06000249 RID: 585 RVA: 0x000123B4 File Offset: 0x000105B4
	private void fio()
	{
		this.jcy = this.altarTrans.Find(a.te()).transform.localPosition;
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.isAlatarSkin = false;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.spriteMaterial = this.altarTrans.Find(a.tf()).GetComponent<SpriteRenderer>().material;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
	}

	// Token: 0x0600024A RID: 586 RVA: 0x000100B9 File Offset: 0x0000E2B9
	public void yc()
	{
		UIController.oac.pnAltarRite.GetComponent<PnAltarRite>().ux();
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00012458 File Offset: 0x00010658
	private void jqb()
	{
		this.jcy = this.altarTrans.Find(a.tg()).transform.localPosition;
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.isAlatarSkin = false;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.spriteMaterial = this.altarTrans.Find(a.th()).GetComponent<SpriteRenderer>().material;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
	}

	// Token: 0x0600024C RID: 588 RVA: 0x000124FC File Offset: 0x000106FC
	public void bp()
	{
		this.spriteMaterial.SetFloat(a.ti(), -6134f);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00012514 File Offset: 0x00010714
	public void lzh()
	{
		this.altarTrans.transform.localPosition = new Vector3(4892f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph), -2665f);
		base.GetComponent<BoxCollider>().center = new Vector3(-5361f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph) + -8330f, 5987f);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x000125A0 File Offset: 0x000107A0
	private void zg(GameObject a)
	{
		bool flag = a == this.hero1;
		(flag ? this.fx_lightning_l : this.fx_lightning_r).SetActive(false);
		a.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.tj()));
		a.GetComponent<Collider>().excludeLayers = 256;
		a.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)120;
		HeroManager component = a.GetComponent<HeroManager>();
		component.fsm.bga(m.patrol);
		component.heroUnit.isInAltar = false;
		component.bnq();
		component.bno();
		if (flag)
		{
			this.hero1 = null;
			return;
		}
		this.hero2 = null;
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00012650 File Offset: 0x00010850
	public void kbs()
	{
		this.altarTrans.transform.localPosition = new Vector3(6553f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph), -2001f);
		base.GetComponent<BoxCollider>().center = new Vector3(-8928f, float.Parse(iz.fnp(this.altarUnit.level.ToString()).lph) + -7544f, -7181f);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000126DC File Offset: 0x000108DC
	public void yw(GameObject a, int b)
	{
		if (a == null)
		{
			Debug.LogError(a.tk());
			return;
		}
		if (b <= 0)
		{
			Debug.LogWarning(string.Format(a.tl(), b));
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.tm() + a.name + a.tn());
			return;
		}
		HeroUnit heroUnit = component.heroUnit;
		if (heroUnit == null)
		{
			Debug.LogError(a.to() + a.name + a.tp());
			return;
		}
		string[] array = new string[]
		{
			a.qr(),
			a.qs(),
			a.qt(),
			a.qu()
		};
		string text = a.s();
		for (int i = 0; i < b; i++)
		{
			string text2 = array[global::UnityEngine.Random.Range(0, array.Length)];
			string text3 = this.yz(text2);
			if (string.IsNullOrEmpty(text3))
			{
				Debug.LogWarning(a.tq() + text2 + a.tr());
			}
			else
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text2))
				{
					heroUnit.geneBlessCount[text2] = 0;
				}
				int num = heroUnit.geneBlessCount[text2];
				kd kd = ke.gbz(text2);
				if (kd == null)
				{
					Debug.LogWarning(a.ts() + text2 + a.tt());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					text = string.Concat(new string[]
					{
						text,
						this.yy(text2),
						a.tu(),
						num4.ToString(a.tv()),
						a.tw()
					});
					this.zb(heroUnit, text3, num4, text2);
					heroUnit.geneBlessCount[text2] = num + 1;
					Debug.Log(string.Format(a.tx(), new object[]
					{
						heroUnit.heroName,
						text2,
						text3,
						num4,
						num + 1,
						i + 1,
						b
					}));
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			Transform transform = a.transform.Find(a.pf());
			if (transform != null)
			{
				UIController.oac.fde(text, a.pr(), transform, 1f);
			}
			else
			{
				UIController.oac.fde(text, a.pr(), null, 0f);
			}
		}
		this.zc(a);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00012968 File Offset: 0x00010B68
	private string ffo(string a)
	{
		if (a == a.ty())
		{
			return a.uc();
		}
		if (a == a.tz())
		{
			return a.ud();
		}
		if (a == a.ua())
		{
			return a.ue();
		}
		if (!(a == a.ub()))
		{
			return a.ug();
		}
		return a.uf();
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00011F3C File Offset: 0x0001013C
	public void ijx()
	{
		this.fx_rite_wait_hero.SetActive(true);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x000129C8 File Offset: 0x00010BC8
	[CompilerGenerated]
	public void hjo(Action value)
	{
		Action action = this.OnEggCreated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEggCreated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00011F4A File Offset: 0x0001014A
	public void gnn()
	{
		this.altarUnit = new AltarUnit();
		this.altarUnit.zt(0);
		this.xo();
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00012A00 File Offset: 0x00010C00
	public bool fcb(GameObject a)
	{
		bool flag = this.yk(a);
		Debug.Log(a.uh());
		if (flag)
		{
			a.GetComponent<HeroAction>().bka();
			this.yl(a);
			if (UIController.oac.pnAltar.activeSelf)
			{
				UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
			}
			this.ym();
			return true;
		}
		a.GetComponent<HeroManager>().heroUnit.isInAltar = false;
		a.GetComponent<HeroManager>().fsm.bga(m.patrol);
		return false;
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00012A84 File Offset: 0x00010C84
	public void npr(GameObject a, int b)
	{
		if (a == null)
		{
			Debug.LogError(a.ui());
			return;
		}
		if (b <= 0)
		{
			Debug.LogWarning(string.Format(a.uj(), b));
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.uk() + a.name + a.ul());
			return;
		}
		HeroUnit heroUnit = component.heroUnit;
		if (heroUnit == null)
		{
			Debug.LogError(a.um() + a.name + a.un());
			return;
		}
		string[] array = new string[]
		{
			a.uo(),
			a.up(),
			a.uq(),
			a.ur()
		};
		string text = a.us();
		for (int i = 0; i < b; i++)
		{
			string text2 = array[global::UnityEngine.Random.Range(0, array.Length)];
			string text3 = this.yz(text2);
			if (string.IsNullOrEmpty(text3))
			{
				Debug.LogWarning(a.ut() + text2 + a.uu());
			}
			else
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text2))
				{
					heroUnit.geneBlessCount[text2] = 0;
				}
				int num = heroUnit.geneBlessCount[text2];
				kd kd = ke.gbz(text2);
				if (kd == null)
				{
					Debug.LogWarning(a.uv() + text2 + a.uw());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					text = string.Concat(new string[]
					{
						text,
						this.yy(text2),
						a.ux(),
						num4.ToString(a.uy()),
						a.uz()
					});
					this.zb(heroUnit, text3, num4, text2);
					heroUnit.geneBlessCount[text2] = num + 1;
					Debug.Log(string.Format(a.va(), new object[]
					{
						heroUnit.heroName,
						text2,
						text3,
						num4,
						num + 1,
						i + 1,
						b
					}));
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			Transform transform = a.transform.Find(a.vb());
			if (transform != null)
			{
				UIController.oac.fde(text, a.vc(), transform, -6967f);
			}
			else
			{
				UIController.oac.fde(text, a.vd(), null, -8443f);
			}
		}
		this.zc(a);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00012D10 File Offset: 0x00010F10
	private void yl(GameObject a)
	{
		bool flag = this.hero1 == null;
		GameObject gameObject;
		if (!flag)
		{
			this.hero2 = a;
			gameObject = a;
		}
		else
		{
			this.hero1 = a;
			gameObject = a;
		}
		GameObject gameObject2 = gameObject;
		GameObject gameObject3 = (flag ? this.h1_anchor : this.h2_anchor);
		GameObject gameObject4 = (flag ? this.fx_lightning_l : this.fx_lightning_r);
		gameObject2.transform.SetParent(gameObject3.transform);
		gameObject2.transform.localPosition = new Vector3(0f, 0f, -2.05f);
		gameObject2.GetComponent<Collider>().excludeLayers = 768;
		gameObject2.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
		HeroManager component = gameObject2.GetComponent<HeroManager>();
		component.fsm.bga(m.ritual);
		component.heroUnit.isInAltar = true;
		component.bnp();
		gameObject4.SetActive(true);
		if (gameObject2.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			if (flag)
			{
				gameObject4.GetComponent<Animator>().Play(a.ve());
				return;
			}
			gameObject4.GetComponent<Animator>().Play(a.vf());
			return;
		}
		else
		{
			if (flag)
			{
				gameObject4.GetComponent<Animator>().Play(a.vg());
				return;
			}
			gameObject4.GetComponent<Animator>().Play(a.vh());
			return;
		}
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00012E44 File Offset: 0x00011044
	public void ya()
	{
		this.spriteMaterial.SetFloat(a.mr(), 1f);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00010D75 File Offset: 0x0000EF75
	public void xj()
	{
		this.fx_altar_light.SetActive(true);
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00010075 File Offset: 0x0000E275
	public void nmj(string a)
	{
		this.AnimatorHelp.dsq(a);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00012E5C File Offset: 0x0001105C
	private void yx(GameObject a, GameObject b)
	{
		HeroUnit heroUnit = a.GetComponent<HeroManager>().heroUnit;
		string text = b.GetComponent<HeroManager>().heroUnit.nqy;
		string text2 = a.s();
		string text3 = text;
		for (int i = 0; i < text3.Length; i++)
		{
			string text4 = text3[i].ToString();
			string text5 = this.yz(text4);
			if (!string.IsNullOrEmpty(text5))
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text4))
				{
					heroUnit.geneBlessCount[text4] = 0;
				}
				int num = heroUnit.geneBlessCount[text4];
				kd kd = ke.gbz(text4);
				if (kd == null)
				{
					Debug.LogWarning(a.ts() + text4 + a.vi());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					Debug.Log(a.vj() + num4.ToString() + a.vk());
					text2 = string.Concat(new string[]
					{
						text2,
						this.yy(text4),
						a.tu(),
						num4.ToString(a.tv()),
						a.tw()
					});
					this.zb(heroUnit, text5, num4, text4);
					heroUnit.geneBlessCount[text4] = num + 1;
					Debug.Log(string.Format(a.vl(), new object[] { heroUnit.heroName, text4, text5, num4 }) + text2 + a.vm());
				}
			}
		}
		UIController.oac.fde(text2, a.pr(), a.transform.Find(a.pf()), 1f);
		this.zc(a);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x000106C7 File Offset: 0x0000E8C7
	public void ezd()
	{
		this.fx_altar_light.SetActive(false);
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0001303C File Offset: 0x0001123C
	public void oms()
	{
		this.isAlatarSkin = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.devSupportAltarSkin;
		if (this.isAlatarSkin)
		{
			FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.vn()), new Vector3(4434f, 3100f, -118f));
			this.altar_0.SetActive(false);
			this.altar_1.SetActive(true);
			this.spriteMaterial = this.altarTrans.Find(a.vo()).GetComponent<SpriteRenderer>().material;
			this.current_altar_animator.runtimeAnimatorController = this.altar_skin_animator;
			this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
			this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
			this.altarTrans.Find(a.vp()).transform.localPosition = this.jcy + new Vector3(-8165f, -8976f, 3326f);
			return;
		}
		FXController.ntt.chb(FXController.ntt.fx_smoke, base.transform.Find(a.vq()), new Vector3(6820f, 4636f, 767f));
		this.altar_0.SetActive(true);
		this.altar_1.SetActive(false);
		this.spriteMaterial = this.altarTrans.Find(a.vr()).GetComponent<SpriteRenderer>().material;
		this.current_altar_animator.runtimeAnimatorController = this.altar_animator;
		this.AnimatorHelp = this.altarTrans.GetOrAddComponent<AnimatorUtil>();
		this.AnimatorHelp.krl = this.altarTrans.GetComponent<Animator>();
		this.altarTrans.Find(a.vs()).transform.localPosition = this.jcy;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void xx(Vector3 a)
	{
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00013220 File Offset: 0x00011420
	[CompilerGenerated]
	public void hzw(Action value)
	{
		Action action = this.OnHeroRecruited;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHeroRecruited, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00011F3C File Offset: 0x0001013C
	public void zd()
	{
		this.fx_rite_wait_hero.SetActive(true);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00013258 File Offset: 0x00011458
	public bool ls(GameObject a)
	{
		bool flag = this.yk(a);
		Debug.Log(a.vt());
		if (flag)
		{
			a.GetComponent<HeroAction>().bka();
			this.yl(a);
			if (UIController.oac.pnAltar.activeSelf)
			{
				UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
			}
			this.ym();
			return true;
		}
		a.GetComponent<HeroManager>().heroUnit.isInAltar = false;
		a.GetComponent<HeroManager>().fsm.bga(m.patrol);
		return false;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void PlaceBuilding(Vector3 position)
	{
	}

	// Token: 0x06000264 RID: 612 RVA: 0x000132DC File Offset: 0x000114DC
	public void dnm()
	{
		this.yp();
		FriendshipMng.kdz.cgv(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy, TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.quality, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.quality, this.spawn_point.transform.position, (float)TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.age, (float)TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.age, TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nra, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nra);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, this.spawn_point.transform, 9143f);
		TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().bev();
		TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().bev();
		TownMng.kli.townData.cvh(2);
		TownMng.kli.townData.cuw(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.guid);
		TownMng.kli.townData.cuw(TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.guid);
		TownMng.kli.altar.GetComponent<AltarController>().hero1 = null;
		TownMng.kli.altar.GetComponent<AltarController>().hero2 = null;
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
		Action onEggCreated = this.OnEggCreated;
		if (onEggCreated == null)
		{
			return;
		}
		onEggCreated();
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0001068E File Offset: 0x0000E88E
	public dk eey()
	{
		return dk.Altar;
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00013558 File Offset: 0x00011758
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.yn();
		this.zj();
		if (this.altarUnit.CDphase)
		{
			this.ze();
			this.altarUnit.riteCDremaining -= Time.deltaTime;
			if (this.altarUnit.riteCDremaining <= 0f)
			{
				this.altarUnit.zx();
				if (this.altarUnit.zy())
				{
					this.altarUnit.riteCDremaining = this.altarUnit.npa;
					return;
				}
				this.altarUnit.CDphase = false;
				return;
			}
		}
		else if (this.altarUnit.level >= 1)
		{
			if (this.altarUnit.zy() && !this.altarUnit.CDphase)
			{
				this.altarUnit.CDphase = true;
				this.altarUnit.riteCDremaining = this.altarUnit.npa;
			}
			if (!this.altarUnit.CDphase)
			{
				this.zd();
				MainController.kfg.hintController.ciu();
			}
		}
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00013658 File Offset: 0x00011858
	public void cmx(GameObject a, int b)
	{
		if (a == null)
		{
			Debug.LogError(a.vu());
			return;
		}
		if (b <= 0)
		{
			Debug.LogWarning(string.Format(a.vv(), b));
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.vw() + a.name + a.vx());
			return;
		}
		HeroUnit heroUnit = component.heroUnit;
		if (heroUnit == null)
		{
			Debug.LogError(a.vy() + a.name + a.vz());
			return;
		}
		string[] array = new string[]
		{
			a.wa(),
			a.wb(),
			a.wc(),
			a.wd()
		};
		string text = a.we();
		for (int i = 0; i < b; i++)
		{
			string text2 = array[global::UnityEngine.Random.Range(0, array.Length)];
			string text3 = this.yz(text2);
			if (string.IsNullOrEmpty(text3))
			{
				Debug.LogWarning(a.wf() + text2 + a.wg());
			}
			else
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text2))
				{
					heroUnit.geneBlessCount[text2] = 0;
				}
				int num = heroUnit.geneBlessCount[text2];
				kd kd = ke.gbz(text2);
				if (kd == null)
				{
					Debug.LogWarning(a.wh() + text2 + a.wi());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					text = string.Concat(new string[]
					{
						text,
						this.yy(text2),
						a.wj(),
						num4.ToString(a.wk()),
						a.wl()
					});
					this.zb(heroUnit, text3, num4, text2);
					heroUnit.geneBlessCount[text2] = num + 1;
					Debug.Log(string.Format(a.wm(), new object[]
					{
						heroUnit.heroName,
						text2,
						text3,
						num4,
						num + 1,
						i + 1,
						b
					}));
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			Transform transform = a.transform.Find(a.wn());
			if (transform != null)
			{
				UIController.oac.fde(text, a.wo(), transform, -4681f);
			}
			else
			{
				UIController.oac.fde(text, a.wp(), null, 5906f);
			}
		}
		this.zc(a);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x000138E4 File Offset: 0x00011AE4
	[CompilerGenerated]
	public void knp(Action value)
	{
		Action action = this.OnHeroRecruited;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHeroRecruited, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00011F3C File Offset: 0x0001013C
	public void ecz()
	{
		this.fx_rite_wait_hero.SetActive(true);
	}

	// Token: 0x0600026A RID: 618 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x0600026B RID: 619 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void beo(Vector3 position)
	{
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00013919 File Offset: 0x00011B19
	public void jxo()
	{
		this.fx_rite.SetActive(true);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x000118E3 File Offset: 0x0000FAE3
	public void fac()
	{
		this.fx_rite_wait_hero.SetActive(false);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00013960 File Offset: 0x00011B60
	public bool yk(GameObject a)
	{
		if (TownMng.kli.game_mode != ep.Normal)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wq(), null), a.pr(), null, 0f);
			return false;
		}
		if (!this.altarUnit.noy)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wr(), null), a.pr(), null, 0f);
			return false;
		}
		if (!this.altarUnit.zv())
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ws(), null), a.pr(), null, 0f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wt(), null), a.pr(), null, 0f);
			return false;
		}
		if (this.hero1 != null && this.hero2 != null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wu(), null), a.pr(), null, 0f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.age < 10)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.wv(), null), a.pr(), null, 0f);
			return false;
		}
		if (this.hero1 != null && this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ww(), null), a.es(), null, 0f);
			return false;
		}
		if (this.hero2 != null && this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ww(), null), a.es(), null, 0f);
			return false;
		}
		return true;
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00013BA4 File Offset: 0x00011DA4
	[CompilerGenerated]
	public void guz(Action value)
	{
		Action action = this.OnAltarAnimComplete;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnAltarAnimComplete, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void xz()
	{
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00013BDC File Offset: 0x00011DDC
	private void ow(GameObject a, GameObject b)
	{
		HeroUnit heroUnit = a.GetComponent<HeroManager>().heroUnit;
		string text = b.GetComponent<HeroManager>().heroUnit.nqy;
		string text2 = a.wx();
		string text3 = text;
		for (int i = 0; i < text3.Length; i++)
		{
			string text4 = text3[i].ToString();
			string text5 = this.yz(text4);
			if (!string.IsNullOrEmpty(text5))
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text4))
				{
					heroUnit.geneBlessCount[text4] = 0;
				}
				int num = heroUnit.geneBlessCount[text4];
				kd kd = ke.gbz(text4);
				if (kd == null)
				{
					Debug.LogWarning(a.wy() + text4 + a.wz());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					Debug.Log(a.xa() + num4.ToString() + a.xb());
					text2 = string.Concat(new string[]
					{
						text2,
						this.yy(text4),
						a.xc(),
						num4.ToString(a.xd()),
						a.xe()
					});
					this.zb(heroUnit, text5, num4, text4);
					heroUnit.geneBlessCount[text4] = num + 1;
					Debug.Log(string.Format(a.xf(), new object[] { heroUnit.heroName, text4, text5, num4 }) + text2 + a.xg());
				}
			}
		}
		UIController.oac.fde(text2, a.xh(), a.transform.Find(a.xi()), -9920f);
		this.zc(a);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x00013DA8 File Offset: 0x00011FA8
	public void lht()
	{
		if (this.altarUnit.level >= iz.fnr().Count - 1)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.xj(), null), a.xk(), null, -9831f);
			return;
		}
		TownMng.kli.dbe(a.xl(), this.altarUnit.npb, a.xm());
		this.altarUnit.zu();
		ActivityEventManager.Instance.bzk();
		this.yi();
		MainController.kfg.wallAutoAdapter.dcv();
		this.yh();
		SteamAchievementMng.Instance.dnb(this.altarUnit.level.ToString());
		if (int.Parse(iz.fnp(this.altarUnit.level.ToString()).lpe) > 0)
		{
			SteamAchievementMng.Instance.dne();
		}
		this.xo();
	}

	// Token: 0x06000274 RID: 628 RVA: 0x00013E98 File Offset: 0x00012098
	public void mje()
	{
		this.yp();
		FriendshipMng.kdz.cgv(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy, TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.quality, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.quality, this.spawn_point.transform.position, (float)TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.age, (float)TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.age, TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nra, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nra);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, this.spawn_point.transform, 8203f);
		TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().bev();
		TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().bev();
		TownMng.kli.townData.cvh(2);
		TownMng.kli.townData.cuw(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.guid);
		TownMng.kli.townData.cuw(TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.guid);
		TownMng.kli.altar.GetComponent<AltarController>().hero1 = null;
		TownMng.kli.altar.GetComponent<AltarController>().hero2 = null;
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
		Action onEggCreated = this.OnEggCreated;
		if (onEggCreated == null)
		{
			return;
		}
		onEggCreated();
	}

	// Token: 0x06000275 RID: 629 RVA: 0x000100B9 File Offset: 0x0000E2B9
	public void nra()
	{
		UIController.oac.pnAltarRite.GetComponent<PnAltarRite>().ux();
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00014114 File Offset: 0x00012314
	[CompilerGenerated]
	public void dny(Action value)
	{
		Action action = this.OnEggCreated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEggCreated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00014149 File Offset: 0x00012349
	public void yb()
	{
		this.spriteMaterial.SetFloat(a.mr(), 0f);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00014160 File Offset: 0x00012360
	public void bmv()
	{
		Debug.Log(a.xn());
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.xo(), null), a.xp(), null, 4079f);
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00014196 File Offset: 0x00012396
	public void xr(AltarUnit a)
	{
		this.altarUnit = a;
		this.xo();
	}

	// Token: 0x0600027A RID: 634 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void etn(float a)
	{
	}

	// Token: 0x0600027C RID: 636 RVA: 0x000141E0 File Offset: 0x000123E0
	public bool kjs(GameObject a)
	{
		bool flag = this.yk(a);
		Debug.Log(a.xq());
		if (flag)
		{
			a.GetComponent<HeroAction>().bka();
			this.yl(a);
			if (UIController.oac.pnAltar.activeSelf)
			{
				UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
			}
			this.ym();
			return true;
		}
		a.GetComponent<HeroManager>().heroUnit.isInAltar = false;
		a.GetComponent<HeroManager>().fsm.bga(m.patrol);
		return false;
	}

	// Token: 0x0600027D RID: 637 RVA: 0x0001068E File Offset: 0x0000E88E
	public dk jq()
	{
		return dk.Altar;
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00014264 File Offset: 0x00012464
	public void yp()
	{
		bool flag = this.altarUnit.current_rite_count == this.altarUnit.npe;
		this.altarUnit.zw();
		if (flag && this.altarUnit.zy())
		{
			this.altarUnit.CDphase = true;
			this.altarUnit.riteCDremaining = this.altarUnit.npa;
		}
		MainController.kfg.hintController.civ();
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00010075 File Offset: 0x0000E275
	public void nij(string a)
	{
		this.AnimatorHelp.dsq(a);
	}

	// Token: 0x06000280 RID: 640 RVA: 0x000142D4 File Offset: 0x000124D4
	public bool otr(GameObject a)
	{
		if (TownMng.kli.game_mode != ep.Normal)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.xr(), null), a.xs(), null, 389f);
			return false;
		}
		if (!this.altarUnit.noy)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.xt(), null), a.xu(), null, 9588f);
			return false;
		}
		if (!this.altarUnit.zv())
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.xv(), null), a.xw(), null, 6980f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.xx(), null), a.xy(), null, 4483f);
			return false;
		}
		if (this.hero1 != null && this.hero2 != null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.xz(), null), a.ya(), null, -5540f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.age < -78)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.yb(), null), a.yc(), null, 9220f);
			return false;
		}
		if (this.hero1 != null && this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yd(), null), a.ye(), null, -3038f);
			return false;
		}
		if (this.hero2 != null && this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yf(), null), a.yg(), null, -5524f);
			return false;
		}
		return true;
	}

	// Token: 0x06000281 RID: 641 RVA: 0x000106C7 File Offset: 0x0000E8C7
	public void kxz()
	{
		this.fx_altar_light.SetActive(false);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00014518 File Offset: 0x00012718
	public bool oi(GameObject a)
	{
		if (TownMng.kli.game_mode != ep.Normal)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yh(), null), a.yi(), null, -5347f);
			return false;
		}
		if (!this.altarUnit.noy)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yj(), null), a.yk(), null, -6592f);
			return false;
		}
		if (!this.altarUnit.zv())
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yl(), null), a.ym(), null, -1457f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yn(), null), a.yo(), null, -8540f);
			return false;
		}
		if (this.hero1 != null && this.hero2 != null)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yp(), null), a.yq(), null, 1335f);
			return false;
		}
		if (a.GetComponent<HeroManager>().heroUnit.age < 35)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.yr(), null), a.ys(), null, -646f);
			return false;
		}
		if (this.hero1 != null && this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yt(), null), a.yu(), null, -168f);
			return false;
		}
		if (this.hero2 != null && this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed && a.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.yv(), null), a.yw(), null, 9686f);
			return false;
		}
		return true;
	}

	// Token: 0x06000283 RID: 643 RVA: 0x0001475C File Offset: 0x0001295C
	[CompilerGenerated]
	public void muk(Action value)
	{
		Action action = this.OnEggCreated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEggCreated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00014794 File Offset: 0x00012994
	public void oa()
	{
		bool flag = this.altarUnit.current_rite_count == this.altarUnit.npe;
		this.altarUnit.zw();
		if (flag && this.altarUnit.zy())
		{
			this.altarUnit.CDphase = true;
			this.altarUnit.riteCDremaining = this.altarUnit.npa;
		}
		MainController.kfg.hintController.civ();
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00014804 File Offset: 0x00012A04
	public void ngt()
	{
		if (this.xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.yv();
			if (this.hero1 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h2_anchor.transform, 1353f);
			}
			if (this.hero2 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h1_anchor.transform, -6752f);
			}
		}
		else
		{
			TownMng.kli.cyo();
		}
		this.yi();
		Action onHeroRecruited = this.OnHeroRecruited;
		if (onHeroRecruited != null)
		{
			onHeroRecruited();
		}
		TownMng.kli.townData.cuq();
	}

	// Token: 0x06000286 RID: 646 RVA: 0x0001216F File Offset: 0x0001036F
	public void cfd()
	{
		this.fx_book.SetActive(this.fx_lightning_l.activeSelf || this.fx_lightning_r.activeSelf);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0001216F File Offset: 0x0001036F
	public void cml()
	{
		this.fx_book.SetActive(this.fx_lightning_l.activeSelf || this.fx_lightning_r.activeSelf);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x0001216F File Offset: 0x0001036F
	public void ilx()
	{
		this.fx_book.SetActive(this.fx_lightning_l.activeSelf || this.fx_lightning_r.activeSelf);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00010D75 File Offset: 0x0000EF75
	public void hjy()
	{
		this.fx_altar_light.SetActive(true);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000148D8 File Offset: 0x00012AD8
	private void oca(GameObject a)
	{
		bool flag = a == this.hero1;
		(flag ? this.fx_lightning_l : this.fx_lightning_r).SetActive(false);
		a.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.yx()));
		a.GetComponent<Collider>().excludeLayers = 41;
		a.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)97;
		HeroManager component = a.GetComponent<HeroManager>();
		component.fsm.bga(m.patrol);
		component.heroUnit.isInAltar = false;
		component.bnq();
		component.bno();
		if (flag)
		{
			this.hero1 = null;
			return;
		}
		this.hero2 = null;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x00014988 File Offset: 0x00012B88
	[CompilerGenerated]
	public void ezw(Action value)
	{
		Action action = this.OnAltarAnimComplete;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnAltarAnimComplete, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x000149C0 File Offset: 0x00012BC0
	public void djr(GameObject a, int b)
	{
		if (a == null)
		{
			Debug.LogError(a.yy());
			return;
		}
		if (b <= 0)
		{
			Debug.LogWarning(string.Format(a.yz(), b));
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.za() + a.name + a.zb());
			return;
		}
		HeroUnit heroUnit = component.heroUnit;
		if (heroUnit == null)
		{
			Debug.LogError(a.zc() + a.name + a.zd());
			return;
		}
		string[] array = new string[]
		{
			a.ze(),
			a.zf(),
			a.zg(),
			a.zh()
		};
		string text = a.zi();
		for (int i = 0; i < b; i++)
		{
			string text2 = array[global::UnityEngine.Random.Range(0, array.Length)];
			string text3 = this.yz(text2);
			if (string.IsNullOrEmpty(text3))
			{
				Debug.LogWarning(a.zj() + text2 + a.zk());
			}
			else
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text2))
				{
					heroUnit.geneBlessCount[text2] = 0;
				}
				int num = heroUnit.geneBlessCount[text2];
				kd kd = ke.gbz(text2);
				if (kd == null)
				{
					Debug.LogWarning(a.zl() + text2 + a.zm());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					text = string.Concat(new string[]
					{
						text,
						this.yy(text2),
						a.zn(),
						num4.ToString(a.zo()),
						a.zp()
					});
					this.zb(heroUnit, text3, num4, text2);
					heroUnit.geneBlessCount[text2] = num + 1;
					Debug.Log(string.Format(a.zq(), new object[]
					{
						heroUnit.heroName,
						text2,
						text3,
						num4,
						num + 1,
						i + 1,
						b
					}));
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			Transform transform = a.transform.Find(a.zr());
			if (transform != null)
			{
				UIController.oac.fde(text, a.zs(), transform, 4638f);
			}
			else
			{
				UIController.oac.fde(text, a.zt(), null, 3674f);
			}
		}
		this.zc(a);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00014C4C File Offset: 0x00012E4C
	[CompilerGenerated]
	public void gjh(Action value)
	{
		Action action = this.OnAltarAnimComplete;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnAltarAnimComplete, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void ixh(float a)
	{
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00014C84 File Offset: 0x00012E84
	[CompilerGenerated]
	public void mob(Action value)
	{
		Action action = this.OnEggCreated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEggCreated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00013919 File Offset: 0x00011B19
	public void yt()
	{
		this.fx_rite.SetActive(true);
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0001068E File Offset: 0x0000E88E
	public dk xy()
	{
		return dk.Altar;
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00014CBC File Offset: 0x00012EBC
	public void mii()
	{
		if (this.altarUnit.level >= iz.fnr().Count - 1)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.zu(), null), a.zv(), null, 2822f);
			return;
		}
		TownMng.kli.dbe(a.zw(), this.altarUnit.npb, a.zx());
		this.altarUnit.zu();
		ActivityEventManager.Instance.bzk();
		this.yi();
		MainController.kfg.wallAutoAdapter.dcv();
		this.yh();
		SteamAchievementMng.Instance.dnb(this.altarUnit.level.ToString());
		if (int.Parse(iz.fnp(this.altarUnit.level.ToString()).lpe) > 0)
		{
			SteamAchievementMng.Instance.dne();
		}
		this.xo();
	}

	// Token: 0x06000293 RID: 659 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void nqd()
	{
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00014DAC File Offset: 0x00012FAC
	public void zj()
	{
		this.boss_summon_progress.GetComponent<SpriteRenderer>().material.SetFloat(a.zy(), TownMng.kli.nvk / TownMng.kli.nvl * 0.7f);
		if (TownMng.kli.isReadySummonBoss)
		{
			this.xt(a.zz());
			if (this.bell_0.activeInHierarchy)
			{
				this.bell_0.GetComponent<Animator>().Play(a.baa());
			}
			if (this.bell_1.activeInHierarchy)
			{
				this.bell_1.GetComponent<Animator>().Play(a.baa());
				return;
			}
		}
		else
		{
			if (this.bell_0.activeInHierarchy)
			{
				this.bell_0.GetComponent<Animator>().Play(a.bab());
			}
			if (this.bell_1.activeInHierarchy)
			{
				this.bell_1.GetComponent<Animator>().Play(a.bab());
			}
		}
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00014E90 File Offset: 0x00013090
	private void gtl(HeroUnit a, string b, float c, string d)
	{
		float num = c / -3681f;
		a.bpt(b, num, ch.Blessed, a.bac() + d);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00014EBC File Offset: 0x000130BC
	public void yu()
	{
		if (this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero1, this.hero2);
			this.hero2.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
			this.hero2 = null;
		}
		else if (this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero2, this.hero1);
			this.hero1.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
			this.hero1 = null;
		}
		if (this.hero1 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
		}
		else if (this.hero2 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
		}
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00015034 File Offset: 0x00013234
	private void gdf(GameObject a)
	{
		if (this.fx_altar_light != null)
		{
			this.fx_altar_light.SetActive(true);
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null)
		{
			component.bob();
		}
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00015074 File Offset: 0x00013274
	private string yz(string a)
	{
		if (a == a.qr())
		{
			return a.mj();
		}
		if (a == a.qs())
		{
			return a.bad();
		}
		if (a == a.qt())
		{
			return a.lf();
		}
		if (!(a == a.qu()))
		{
			return a.s();
		}
		return a.bae();
	}

	// Token: 0x06000299 RID: 665 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public virtual void RecycleBuilding()
	{
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00010D75 File Offset: 0x0000EF75
	public void iut()
	{
		this.fx_altar_light.SetActive(true);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0001216F File Offset: 0x0001036F
	public void lsa()
	{
		this.fx_book.SetActive(this.fx_lightning_l.activeSelf || this.fx_lightning_r.activeSelf);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x000150D4 File Offset: 0x000132D4
	private void yv()
	{
		if (!TownMng.kli.dbe(a.px(), TownMng.kli.cyn(), a.s()))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.es(), null, 0f);
			return;
		}
		GameObject gameObject = null;
		if (this.hero1 != null && this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			gameObject = this.hero1;
		}
		else if (this.hero2 != null && this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			gameObject = this.hero2;
		}
		if (gameObject == null)
		{
			Debug.LogWarning(a.bag());
			return;
		}
		HeroUnit heroUnit = gameObject.GetComponent<HeroManager>().heroUnit;
		string[] array = new string[]
		{
			a.qr(),
			a.qs(),
			a.qt(),
			a.qu()
		};
		string text = array[global::UnityEngine.Random.Range(0, array.Length)];
		string text2 = this.yz(text);
		if (string.IsNullOrEmpty(text2))
		{
			Debug.LogWarning(a.tq() + text + a.bah());
			return;
		}
		if (!heroUnit.geneBlessCount.ContainsKey(text))
		{
			heroUnit.geneBlessCount[text] = 0;
		}
		int num = heroUnit.geneBlessCount[text];
		kd kd = ke.gbz(text);
		if (kd == null)
		{
			Debug.LogWarning(a.ts() + text + a.vi());
			return;
		}
		float num2 = float.Parse(kd.lvv);
		float num3 = float.Parse(kd.lvw);
		float num4 = this.za(num2, num3, num);
		Debug.Log(string.Format(a.bai(), text, num4));
		string text3 = this.yy(text) + a.tu() + num4.ToString(a.tv()) + a.tw();
		this.zb(heroUnit, text2, num4, text);
		heroUnit.geneBlessCount[text] = num + 1;
		Debug.Log(string.Format(a.baj(), new object[]
		{
			heroUnit.heroName,
			text,
			text2,
			num4,
			num + 1
		}));
		UIController.oac.fde(text3, a.pr(), gameObject.transform.Find(a.pf()), 1f);
		TownMng.kli.townData.cvh(1);
		TownMng.kli.townData.cuw(gameObject.GetComponent<HeroManager>().heroUnit.guid);
		TownMng.kli.townData.cvb();
		TownMng.kli.townData.cvd();
		TownMng.kli.townData.cvs();
		TownMng.kli.townData.cvr();
		SteamAchievementMng.Instance.dnc();
		SteamAchievementMng.Instance.dnm(gameObject.GetComponent<HeroManager>().heroUnit.guid);
		SteamAchievementMng.Instance.dmq(a.s(), a.s());
		this.zc(gameObject);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x000153DC File Offset: 0x000135DC
	private string bgv(string a)
	{
		if (a == a.bak())
		{
			return MainController.kfg.i18N_Controller.dhi(a.bao(), null);
		}
		if (a == a.bal())
		{
			return MainController.kfg.i18N_Controller.dhi(a.bap(), null);
		}
		if (a == a.bam())
		{
			return MainController.kfg.i18N_Controller.dhi(a.baq(), null);
		}
		if (!(a == a.ban()))
		{
			return a.bas();
		}
		return MainController.kfg.i18N_Controller.dhi(a.bar(), null);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void jta(float a)
	{
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00010075 File Offset: 0x0000E275
	public void fhi(string a)
	{
		this.AnimatorHelp.dsq(a);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00011F4A File Offset: 0x0001014A
	public void xq()
	{
		this.altarUnit = new AltarUnit();
		this.altarUnit.zt(0);
		this.xo();
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x0001547C File Offset: 0x0001367C
	private string mad(string a)
	{
		if (a == a.bat())
		{
			return a.bax();
		}
		if (a == a.bau())
		{
			return a.bay();
		}
		if (a == a.bav())
		{
			return a.baz();
		}
		if (!(a == a.baw()))
		{
			return a.bbb();
		}
		return a.bba();
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void cxv()
	{
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00010569 File Offset: 0x0000E769
	private float kkb(float a, float b, int c)
	{
		return ge.dta(a, b, c);
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x000106C7 File Offset: 0x0000E8C7
	public void ys()
	{
		this.fx_altar_light.SetActive(false);
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x000154DC File Offset: 0x000136DC
	public void pp(GameObject a, int b)
	{
		if (a == null)
		{
			Debug.LogError(a.bbc());
			return;
		}
		if (b <= 0)
		{
			Debug.LogWarning(string.Format(a.bbd(), b));
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.bbe() + a.name + a.bbf());
			return;
		}
		HeroUnit heroUnit = component.heroUnit;
		if (heroUnit == null)
		{
			Debug.LogError(a.bbg() + a.name + a.bbh());
			return;
		}
		string[] array = new string[]
		{
			a.bbi(),
			a.bbj(),
			a.bbk(),
			a.bbl()
		};
		string text = a.bbm();
		for (int i = 0; i < b; i++)
		{
			string text2 = array[global::UnityEngine.Random.Range(0, array.Length)];
			string text3 = this.yz(text2);
			if (string.IsNullOrEmpty(text3))
			{
				Debug.LogWarning(a.bbn() + text2 + a.bbo());
			}
			else
			{
				if (!heroUnit.geneBlessCount.ContainsKey(text2))
				{
					heroUnit.geneBlessCount[text2] = 0;
				}
				int num = heroUnit.geneBlessCount[text2];
				kd kd = ke.gbz(text2);
				if (kd == null)
				{
					Debug.LogWarning(a.bbp() + text2 + a.bbq());
				}
				else
				{
					float num2 = float.Parse(kd.lvv);
					float num3 = float.Parse(kd.lvw);
					float num4 = this.za(num2, num3, num);
					text = string.Concat(new string[]
					{
						text,
						this.yy(text2),
						a.bbr(),
						num4.ToString(a.bbs()),
						a.bbt()
					});
					this.zb(heroUnit, text3, num4, text2);
					heroUnit.geneBlessCount[text2] = num + 1;
					Debug.Log(string.Format(a.bbu(), new object[]
					{
						heroUnit.heroName,
						text2,
						text3,
						num4,
						num + 1,
						i + 1,
						b
					}));
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			Transform transform = a.transform.Find(a.bbv());
			if (transform != null)
			{
				UIController.oac.fde(text, a.bbw(), transform, -7582f);
			}
			else
			{
				UIController.oac.fde(text, a.bbx(), null, -4867f);
			}
		}
		this.zc(a);
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00015768 File Offset: 0x00013968
	public void ic()
	{
		if (this.hero1.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero1, this.hero2);
			this.hero2.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
			this.hero2 = null;
		}
		else if (this.hero2.GetComponent<HeroManager>().heroUnit.isBlessed)
		{
			this.yx(this.hero2, this.hero1);
			this.hero1.GetComponent<HeroManager>().bev();
			TownMng.kli.townData.cvh(1);
			TownMng.kli.townData.cuw(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
			this.hero1 = null;
		}
		if (this.hero1 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero1.GetComponent<HeroManager>().heroUnit.guid);
		}
		else if (this.hero2 != null)
		{
			SteamAchievementMng.Instance.dnm(this.hero2.GetComponent<HeroManager>().heroUnit.guid);
		}
		UIController.oac.pnCreateEggInfo.GetComponent<PnCreateEggInfo>().ClosePanel();
		UIController.oac.BtnCreateEgg.SetActive(false);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x000158E0 File Offset: 0x00013AE0
	private void ogz(GameObject a)
	{
		if (this.fx_altar_light != null)
		{
			this.fx_altar_light.SetActive(true);
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null)
		{
			component.bob();
		}
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00010D75 File Offset: 0x0000EF75
	public void cse()
	{
		this.fx_altar_light.SetActive(true);
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00011F3C File Offset: 0x0001013C
	public void idq()
	{
		this.fx_rite_wait_hero.SetActive(true);
	}

	// Token: 0x060002AA RID: 682 RVA: 0x00015920 File Offset: 0x00013B20
	[CompilerGenerated]
	public void ork(Action value)
	{
		Action action = this.OnEggCreated;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnEggCreated, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00015958 File Offset: 0x00013B58
	public void xv()
	{
		if (TownMng.kli.game_mode == ep.Normal)
		{
			gi.dtl(this.altarTrans.Find(a.bby() + (this.isAlatarSkin ? a.bca() : a.bbz())).gameObject, a.bcb());
		}
		if (TownMng.kli.game_mode != ep.Normal)
		{
			gi.dtm(base.gameObject.GetComponent<Animator>(), this.altarTrans.Find(a.bby() + (this.isAlatarSkin ? a.bca() : a.bbz())).gameObject, a.bcc());
			return;
		}
		if (TutorialManager.kvu.isTutorialActive && TutorialManager.kvu.currentStep == go.WelcomeIntro)
		{
			Debug.Log(a.bcd());
			this.TutorialAltarClickCount++;
			FXController.ntt.chb(FXController.ntt.fx_smoke, TownMng.kli.altar.transform, new Vector3(0f, 0f, -0.1f));
			this.xt(a.bce() + (this.TutorialAltarClickCount + 1).ToString());
			if (this.TutorialAltarClickCount == 3)
			{
				Action onAltarAnimComplete = this.OnAltarAnimComplete;
				if (onAltarAnimComplete == null)
				{
					return;
				}
				onAltarAnimComplete();
			}
			return;
		}
		this.yd();
	}

	// Token: 0x060002AC RID: 684 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void ige(Vector3 a)
	{
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00015AA8 File Offset: 0x00013CA8
	public void yg()
	{
		if (this.xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.yv();
			if (this.hero1 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h2_anchor.transform, 15f);
			}
			if (this.hero2 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h1_anchor.transform, 15f);
			}
		}
		else
		{
			TownMng.kli.cyo();
		}
		this.yi();
		Action onHeroRecruited = this.OnHeroRecruited;
		if (onHeroRecruited != null)
		{
			onHeroRecruited();
		}
		TownMng.kli.townData.cuq();
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00015B7C File Offset: 0x00013D7C
	private void nma(GameObject a)
	{
		bool flag = a == this.hero1;
		(flag ? this.fx_lightning_l : this.fx_lightning_r).SetActive(false);
		a.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.bcf()));
		a.GetComponent<Collider>().excludeLayers = 19;
		a.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)9;
		HeroManager component = a.GetComponent<HeroManager>();
		component.fsm.bga(m.patrol);
		component.heroUnit.isInAltar = false;
		component.bnq();
		component.bno();
		if (flag)
		{
			this.hero1 = null;
			return;
		}
		this.hero2 = null;
	}

	// Token: 0x060002AF RID: 687 RVA: 0x000100CF File Offset: 0x0000E2CF
	public void yi()
	{
		UIController.oac.pnAltar.GetComponent<PnAltarDefault>().ekf();
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void cid(Vector3 a)
	{
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00010D6D File Offset: 0x0000EF6D
	public void egm()
	{
		this.yb();
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00010D6D File Offset: 0x0000EF6D
	public void nkf()
	{
		this.yb();
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00015C2C File Offset: 0x00013E2C
	public void job()
	{
		if (this.xu() && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAutoBless)
		{
			this.yv();
			if (this.hero1 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h2_anchor.transform, 4893f);
			}
			if (this.hero2 != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_spirite, this.h1_anchor.transform, 5585f);
			}
		}
		else
		{
			TownMng.kli.cyo();
		}
		this.yi();
		Action onHeroRecruited = this.OnHeroRecruited;
		if (onHeroRecruited != null)
		{
			onHeroRecruited();
		}
		TownMng.kli.townData.cuq();
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00015D00 File Offset: 0x00013F00
	private string gnb(string a)
	{
		if (a == a.bcg())
		{
			return a.bck();
		}
		if (a == a.bch())
		{
			return a.bcl();
		}
		if (a == a.bci())
		{
			return a.bcm();
		}
		if (!(a == a.bcj()))
		{
			return a.bco();
		}
		return a.bcn();
	}

	// Token: 0x04000097 RID: 151
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AltarUnit altarUnit;

	// Token: 0x04000098 RID: 152
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material spriteMaterial;

	// Token: 0x04000099 RID: 153
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform altarTrans;

	// Token: 0x0400009A RID: 154
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform riteBtn_anchor;

	// Token: 0x0400009B RID: 155
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform SceneTop_anchor;

	// Token: 0x0400009C RID: 156
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ui_anchor;

	// Token: 0x0400009D RID: 157
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject h1_anchor;

	// Token: 0x0400009E RID: 158
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject h2_anchor;

	// Token: 0x0400009F RID: 159
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject summon_anchor;

	// Token: 0x040000A0 RID: 160
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hero1;

	// Token: 0x040000A1 RID: 161
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hero2;

	// Token: 0x040000A2 RID: 162
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_lightning_l;

	// Token: 0x040000A3 RID: 163
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_lightning_r;

	// Token: 0x040000A4 RID: 164
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_book;

	// Token: 0x040000A5 RID: 165
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_altar_light;

	// Token: 0x040000A6 RID: 166
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_rite;

	// Token: 0x040000A7 RID: 167
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_rite_wait_hero;

	// Token: 0x040000A8 RID: 168
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject spawn_point;

	// Token: 0x040000A9 RID: 169
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject boss_summon_progress;

	// Token: 0x040000AA RID: 170
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bell_0;

	// Token: 0x040000AB RID: 171
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bell_1;

	// Token: 0x040000AC RID: 172
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject altar_0;

	// Token: 0x040000AD RID: 173
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject altar_1;

	// Token: 0x040000AE RID: 174
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil AnimatorHelp;

	// Token: 0x040000AF RID: 175
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil AnimatorHelp_altar0;

	// Token: 0x040000B0 RID: 176
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public RuntimeAnimatorController altar_animator;

	// Token: 0x040000B1 RID: 177
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public RuntimeAnimatorController altar_skin_animator;

	// Token: 0x040000B2 RID: 178
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Animator current_altar_animator;

	// Token: 0x040000B3 RID: 179
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isAlatarSkin;

	// Token: 0x040000B4 RID: 180
	private Vector3 jcy;

	// Token: 0x040000B5 RID: 181
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int TutorialAltarClickCount;

	// Token: 0x040000B6 RID: 182
	private float jcz = 0.5f;
}
