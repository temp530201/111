using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200002C RID: 44
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BuildingController : MonoBehaviour, cu, fb
{
	// Token: 0x060002E4 RID: 740 RVA: 0x00016224 File Offset: 0x00014424
	public Vector3 cqx(EggUnit a)
	{
		int num = 0;
		if (this.buildingUnit.hatch_index_list.Count < this.buildingUnit.npi)
		{
			for (int i = 0; i < this.buildingUnit.npi; i++)
			{
				if (!this.buildingUnit.hatch_index_list.Contains(i))
				{
					this.buildingUnit.hatch_index_list.Add(i);
					num = i;
					a.hatch_index = i;
					break;
				}
			}
		}
		return this.egg_anchor.transform.position + new Vector3((float)num * 7264f, 3251f, 8873f * (float)num - 6786f);
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x000162CC File Offset: 0x000144CC
	public void bbp(GameObject a)
	{
		BuildingController.g g = new BuildingController.g();
		if (a == null)
		{
			Debug.Log(a.bcq());
			return;
		}
		g.jdb = a.GetComponent<HeroManager>();
		if (g.jdb == null || g.jdb.heroUnit == null)
		{
			Debug.LogError(a.bcr());
			return;
		}
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bcs());
			return;
		}
		if (g.jdb.heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bct(), null), a.es(), a.transform.Find(a.kt()), 0f);
			return;
		}
		if (!this.bbo(a))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bcu(), null), a.es(), a.transform.Find(a.kt()), 0f);
			return;
		}
		if (this.bbn())
		{
			if (this.buildingUnit.residents.Find(new Predicate<string>(g.bag)) != null)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bcv(), null), a.es(), a.transform.Find(a.kt()), 0f);
				return;
			}
			if (g.jdb.nqi != null)
			{
				g.jdb.nqi.baj(g.jdb.heroUnit);
			}
			bool flag = false;
			foreach (GameObject gameObject in TownMng.kli.buildings)
			{
				if (!(gameObject == null) && !(gameObject == base.gameObject))
				{
					BuildingController component = gameObject.GetComponent<BuildingController>();
					if (!(component == null) && component.buildingUnit != null && component.buildingUnit.residents.Contains(g.jdb.heroUnit.guid))
					{
						component.buildingUnit.residents.Remove(g.jdb.heroUnit.guid);
						component.bay(g.jdb);
						PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(component);
						if (pnBuildingPortrait != null)
						{
							pnBuildingPortrait.emv();
						}
						Debug.LogWarning(string.Concat(new string[]
						{
							a.bcw(),
							gameObject.name,
							a.bcx(),
							g.jdb.heroUnit.guid,
							a.bcy()
						}));
						flag = true;
					}
				}
			}
			if (flag)
			{
				g.jdb.heroUnit.buildingGuid = null;
			}
			TownMng.kli.dad(a, base.gameObject);
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bcz(), null), a.pr(), a.transform.Find(a.kt()), 0f);
			if (g.jdb.heroUnit.isWaitToRegister)
			{
				g.jdb.bmt();
			}
		}
		else
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bda(), null), a.es(), a.transform.Find(a.kt()), 0f);
		}
		this.yb();
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x0001665C File Offset: 0x0001485C
	public void ya()
	{
		this.spriteMaterial.SetFloat(a.mr(), 1f);
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00016674 File Offset: 0x00014874
	[CompilerGenerated]
	public static void kwm(Action value)
	{
		Action action = BuildingController.OnBuildingCompleted;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnBuildingCompleted, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x000166A8 File Offset: 0x000148A8
	public void ndk(bool a = true)
	{
		for (int i = 0; i < 5; i++)
		{
			base.transform.Find(i.ToString()).gameObject.SetActive(false);
		}
		int num = this.buildingUnit.level - 1;
		GameObject gameObject = base.transform.Find(num.ToString()).gameObject;
		gameObject.SetActive(true);
		this.spriteMaterial = gameObject.GetComponent<SpriteRenderer>().material;
		string text = string.Format(a.bdb(), this.buildingUnit.id, this.buildingUnit.level - 1);
		if (this.buildingUnit.isBuild)
		{
			text = a.bdc();
		}
		if (this.buildingUnit.id == 5 && num == 3 && !this.buildingUnit.isBuild)
		{
			base.transform.Find(a.bdd()).Find(a.bde()).gameObject.SetActive(true);
		}
		gameObject.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(text);
		if (a)
		{
			FXController.ntt.cha(FXController.ntt.fx_smoke, this.smoke_anchor.transform, -4182f);
		}
		this.bbr();
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x000167DF File Offset: 0x000149DF
	public void biq()
	{
		Debug.Log(a.bdf());
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x060002EA RID: 746 RVA: 0x000167FC File Offset: 0x000149FC
	public void lyv(MemberUnit a)
	{
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bdg());
		if (a is HeroUnit)
		{
			this.buildingUnit.herosInBuilding.Remove(a.guid);
			return;
		}
		if (a is EggUnit)
		{
			this.buildingUnit.herosInBuilding.Remove(a.guid);
			return;
		}
		Debug.LogError(a.bdh());
	}

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x060002EB RID: 747 RVA: 0x00016884 File Offset: 0x00014A84
	// (remove) Token: 0x0600037A RID: 890 RVA: 0x0001B05C File Offset: 0x0001925C
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action OnBuildingUpgraded;

	// Token: 0x060002EC RID: 748 RVA: 0x000168B8 File Offset: 0x00014AB8
	public void dji(EggUnit a)
	{
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bdi() + base.gameObject.name + a.bdj());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.bdk() + base.gameObject.name + a.bdl());
			return;
		}
		this.buildingUnit.residents.Add(a.guid);
		EggManager eggManager = TownMng.kli.czl(a.guid);
		if (eggManager != null && eggManager.eggUnit != null)
		{
			eggManager.eggUnit.building_guid = this.buildingUnit.guid;
		}
		else
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.bdm(),
				base.gameObject.name,
				a.bdn(),
				a.guid,
				a.bdo()
			}));
		}
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bdp() + base.gameObject.name + a.bdq());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x060002ED RID: 749 RVA: 0x000169DC File Offset: 0x00014BDC
	public void bav(MemberUnit a)
	{
		BuildingController.f f = new BuildingController.f();
		f.jda = a;
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bcb());
		if (f.jda is HeroUnit)
		{
			if (this.buildingUnit.herosInBuilding.Find(new Predicate<string>(f.bae)) == null)
			{
				this.buildingUnit.herosInBuilding.Add(f.jda.guid);
				return;
			}
		}
		else if (f.jda is EggUnit && this.buildingUnit.herosInBuilding.Find(new Predicate<string>(f.baf)) == null)
		{
			this.buildingUnit.herosInBuilding.Add(f.jda.guid);
		}
	}

	// Token: 0x060002EE RID: 750 RVA: 0x00016AB4 File Offset: 0x00014CB4
	public void baj(HeroUnit a)
	{
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bds());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bdt());
			return;
		}
		HeroManager heroManager = TownMng.kli.czk(a.guid);
		if (heroManager == null)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.bdr(),
				base.gameObject.name,
				a.bdu(),
				a.guid,
				a.bdv()
			}));
		}
		else
		{
			this.bay(heroManager);
			heroManager.heroUnit.buildingGuid = null;
		}
		this.buildingUnit.residents.Remove(a.guid);
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bdw());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x060002EF RID: 751 RVA: 0x00016BCC File Offset: 0x00014DCC
	[CompilerGenerated]
	public static void eps(Action value)
	{
		Action action = BuildingController.OnTaxCollected;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnTaxCollected, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x00016C00 File Offset: 0x00014E00
	public void mhm(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogError(a.bdx() + base.gameObject.name + a.bdy());
			return;
		}
		this.buildingUnit = new BuildingUnit();
		this.buildingUnit.bck(a);
		this.guid = this.buildingUnit.guid;
		this.bbq();
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x00016C63 File Offset: 0x00014E63
	public void nhe()
	{
		if (this.buildingUnit.isBuild)
		{
			this.buildingUnit.build_time -= Time.deltaTime;
			if (this.buildingUnit.build_time <= 7554f)
			{
				this.bbe();
			}
		}
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00016CA4 File Offset: 0x00014EA4
	public void baq(bool a = false)
	{
		float num = 1f;
		DecorateTaxStation decorateTaxStation = null;
		foreach (GameObject gameObject in TownMng.kli.decorates)
		{
			if (gameObject != null && gameObject.GetComponent<DecorateTaxStation>() != null)
			{
				decorateTaxStation = gameObject.GetComponent<DecorateTaxStation>();
				break;
			}
		}
		if (decorateTaxStation != null)
		{
			num = float.Parse(decorateTaxStation.data.clw()[3]) / 100f + 1f;
		}
		int num2 = Mathf.FloorToInt((float)this.buildingUnit.tax * (1f + TownMng.kli.dbr(a.bbz())) * (1f - TownMng.kli.dbr(a.bdz())));
		ParticleSystem component = this.coin_particle.GetComponent<ParticleSystem>();
		component.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		component.main.duration = ZZTool.dxe((float)num2, 0f, 150000f, 0.3f, 5f, a.bea());
		this.coin_particle.SetActive(true);
		if (!a)
		{
			AudioManager.nou.vh(a.px(), 1f, null);
		}
		Debug.Log(a.beb() + num.ToString());
		TownMng.kli.AddCoin(Mathf.FloorToInt((float)num2 * num), base.gameObject);
		this.buildingUnit.tax = 0;
		Action onTaxCollected = BuildingController.OnTaxCollected;
		if (onTaxCollected == null)
		{
			return;
		}
		onTaxCollected();
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00016E40 File Offset: 0x00015040
	public void oel(Vector3 position)
	{
		Debug.Log(a.bec());
		this.buildingUnit.is_already_build = true;
		TownMng.kli.dbe(a.bed(), int.Parse(kk.gfq((TownMng.kli.buildings.Count - 1).ToString()).lxm), a.bee());
		base.transform.parent = MainController.kfg.GameScene.transform.Find(a.bef());
		base.transform.position = position;
		this.buildingUnit.build_pos = position;
		GameObject gameObject;
		if (TownMng.kli.buildings.Count == 1)
		{
			gameObject = TownMng.kli.czz(a.beg(), new Vector3(position.x, position.y, 9776f), a.beh(), false, false);
		}
		else
		{
			gameObject = TownMng.kli.czz(TownMng.kli.cyh().ToString(), new Vector3(position.x, position.y, 9578f), a.bei(), false, false);
		}
		TownMng.kli.townData.cvd();
		SteamAchievementMng.Instance.dmm(this.buildingUnit.id.ToString());
		gameObject.transform.position = new Vector3(position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		TownMng.kli.dad(gameObject, base.gameObject);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00016FD6 File Offset: 0x000151D6
	public void ida()
	{
		this.bar();
		this.bau();
		this.bbf();
		this.bbd();
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x00016FF0 File Offset: 0x000151F0
	public void bar()
	{
		if (this.buildingUnit.tax >= this.buildingUnit.npo)
		{
			this.buildingUnit.needWaitingForTakeTax = true;
			return;
		}
		this.buildingUnit.needWaitingForTakeTax = false;
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x00017024 File Offset: 0x00015224
	public void cbr()
	{
		AudioManager.nou.vh(a.bej(), 9093f, null);
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bek());
		if (this.buildingUnit.residents != null && this.buildingUnit.residents.Count > this.buildingUnit.npi)
		{
			List<string> list = new List<string>();
			foreach (string text in this.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null && heroManager.heroUnit != null)
				{
					list.Add(text);
				}
			}
			foreach (string text2 in list)
			{
				HeroManager heroManager2 = TownMng.kli.czk(text2);
				if (heroManager2 != null && heroManager2.heroUnit != null)
				{
					this.bak(heroManager2.heroUnit);
				}
			}
		}
		if (this.buildingUnit.isBuild)
		{
			if (this.buildingUnit.tax != 0)
			{
				this.baq(false);
			}
			this.bat();
			return;
		}
		if (this.buildingUnit.tax != 0)
		{
			this.baq(false);
			return;
		}
		this.bas();
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x000171CC File Offset: 0x000153CC
	public void bat()
	{
		Debug.Log(a.bel());
		UIController.oac.fdj();
		UIController.oac.pnBuild.GetComponent<PnBuild>().elz(this);
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00017211 File Offset: 0x00015411
	public void dcz()
	{
		if (this.enhanceIndicator != null)
		{
			this.enhanceIndicator.SetActive(false);
		}
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00016FD6 File Offset: 0x000151D6
	public void jon()
	{
		this.bar();
		this.bau();
		this.bbf();
		this.bbd();
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00017230 File Offset: 0x00015430
	private void kvu()
	{
		if (this.buildingUnit == null)
		{
			Debug.LogWarning(a.ben() + base.gameObject.name + a.beo());
		}
		if (this.coin_particle == null)
		{
			Debug.LogWarning(a.bep() + base.gameObject.name + a.beq());
		}
		if (this.sleep_fx == null)
		{
			Debug.LogWarning(a.ber() + base.gameObject.name + a.bes());
		}
		if (this.coin_hint == null)
		{
			Debug.LogWarning(a.bet() + base.gameObject.name + a.beu());
		}
		if (this.ui_anchor == null)
		{
			Debug.LogWarning(a.bev() + base.gameObject.name + a.bew());
		}
		if (this.egg_anchor == null)
		{
			Debug.LogWarning(a.bex() + base.gameObject.name + a.bey());
		}
		if (this.smoke_anchor == null)
		{
			Debug.LogWarning(a.bez() + base.gameObject.name + a.bfa());
		}
		if (this.portrait_anchor == null)
		{
			Debug.LogWarning(a.bfb() + base.gameObject.name + a.bfc());
		}
		if (this.spriteMaterial == null)
		{
			Debug.LogWarning(a.bfd() + base.gameObject.name + a.bfe());
		}
	}

	// Token: 0x060002FC RID: 764 RVA: 0x000173CC File Offset: 0x000155CC
	public void dur()
	{
		if (this.buildingUnit.tax > 0)
		{
			this.coin_hint.SetActive(true);
			return;
		}
		this.coin_hint.SetActive(false);
	}

	// Token: 0x060002FD RID: 765 RVA: 0x000173F5 File Offset: 0x000155F5
	public void lin()
	{
		this.spriteMaterial.SetFloat(a.bff(), -704f);
	}

	// Token: 0x060002FE RID: 766 RVA: 0x0001740C File Offset: 0x0001560C
	public void bax()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bfg());
			return;
		}
		if (TownMng.kli.decorates == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bfh());
			return;
		}
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.decorates))
		{
			if (gameObject == null)
			{
				TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bac));
			}
			else
			{
				try
				{
					DecorateRelateBuildingAbility component = gameObject.GetComponent<DecorateRelateBuildingAbility>();
					if (component != null)
					{
						component.bvf();
					}
				}
				catch (NullReferenceException ex)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						a.bdr(),
						base.gameObject.name,
						a.bfi(),
						gameObject.name,
						a.bfj(),
						ex.Message
					}));
					TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bad));
				}
			}
		}
	}

	// Token: 0x060002FF RID: 767 RVA: 0x000175A0 File Offset: 0x000157A0
	public void bbb()
	{
		this.buildingUnit.build_time = this.bbc();
	}

	// Token: 0x06000300 RID: 768 RVA: 0x000175B4 File Offset: 0x000157B4
	[CompilerGenerated]
	public static void nmp(Action value)
	{
		Action action = BuildingController.OnTaxCollected;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnTaxCollected, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000301 RID: 769 RVA: 0x000175E8 File Offset: 0x000157E8
	public void bww(MemberUnit a)
	{
		BuildingController.f f = new BuildingController.f();
		f.jda = a;
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bfk());
		if (f.jda is HeroUnit)
		{
			if (this.buildingUnit.herosInBuilding.Find(new Predicate<string>(f.bae)) == null)
			{
				this.buildingUnit.herosInBuilding.Add(f.jda.guid);
				return;
			}
		}
		else if (f.jda is EggUnit && this.buildingUnit.herosInBuilding.Find(new Predicate<string>(f.baf)) == null)
		{
			this.buildingUnit.herosInBuilding.Add(f.jda.guid);
		}
	}

	// Token: 0x06000302 RID: 770 RVA: 0x000176C0 File Offset: 0x000158C0
	public void baw(MemberUnit a)
	{
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bcb());
		if (a is HeroUnit)
		{
			this.buildingUnit.herosInBuilding.Remove(a.guid);
			return;
		}
		if (a is EggUnit)
		{
			this.buildingUnit.herosInBuilding.Remove(a.guid);
			return;
		}
		Debug.LogError(a.bfl());
	}

	// Token: 0x06000303 RID: 771 RVA: 0x00017748 File Offset: 0x00015948
	public void gsz()
	{
		this.buildingUnit.isBuild = false;
		this.buildingUnit.build_time = 2203f;
		FXController.ntt.cha(FXController.ntt.fx_smoke, base.transform.Find(a.bfm()).transform, 908f);
		this.bbg(true);
		UIController.oac.pnBuild.GetComponent<PnBuild>().ClosePanel(this);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x06000304 RID: 772 RVA: 0x000177CC File Offset: 0x000159CC
	public float bbt()
	{
		float num = 0f;
		foreach (string text in this.buildingUnit.residents)
		{
			if (!(TownMng.kli.czk(text) == null) && TownMng.kli.czk(text).blx(a.bfn(), 0f) > 0f)
			{
				num = TownMng.kli.czk(text).blx(a.bfn(), 0f);
				break;
			}
		}
		return num;
	}

	// Token: 0x06000305 RID: 773 RVA: 0x00017878 File Offset: 0x00015A78
	private void baz()
	{
		if (this.coin_particle != null)
		{
			this.coin_particle.GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.bfo()).gameObject.transform);
		}
	}

	// Token: 0x06000306 RID: 774 RVA: 0x000178CF File Offset: 0x00015ACF
	private void jfr()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x06000307 RID: 775 RVA: 0x000178E9 File Offset: 0x00015AE9
	private void bbq()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAllPortrait)
		{
			this.isPortraitAlways = true;
			UIController.oac.fda(this, -1f);
			return;
		}
		this.isPortraitAlways = false;
	}

	// Token: 0x06000308 RID: 776 RVA: 0x00017928 File Offset: 0x00015B28
	public float bbc()
	{
		int count = this.buildingUnit.residents.Count;
		int num = this.buildingUnit.npi;
		float num2 = 1f;
		if (num > 0)
		{
			num2 = 1f - (float)count / (float)num;
			num2 = Mathf.Max(0f, num2);
		}
		return num2 * this.buildingUnit.nps[this.buildingUnit.level - 2];
	}

	// Token: 0x06000309 RID: 777 RVA: 0x00017993 File Offset: 0x00015B93
	public void bbd()
	{
		if (this.buildingUnit.isBuild)
		{
			this.buildingUnit.build_time -= Time.deltaTime;
			if (this.buildingUnit.build_time <= 0f)
			{
				this.bbe();
			}
		}
	}

	// Token: 0x0600030A RID: 778 RVA: 0x000179D4 File Offset: 0x00015BD4
	public void bbe()
	{
		this.buildingUnit.isBuild = false;
		this.buildingUnit.build_time = 0f;
		FXController.ntt.cha(FXController.ntt.fx_smoke, base.transform.Find(a.bfp()).transform, 15f);
		this.bbg(true);
		UIController.oac.pnBuild.GetComponent<PnBuild>().ClosePanel(this);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x0600030B RID: 779 RVA: 0x00017A58 File Offset: 0x00015C58
	private void lwt()
	{
		this.baz();
		this.spriteMaterial = base.transform.Find((this.buildingUnit.level - 1).ToString()).GetComponent<SpriteRenderer>().material;
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00017AB3 File Offset: 0x00015CB3
	public void yt()
	{
		Debug.Log(a.bfq());
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x0600030D RID: 781 RVA: 0x00017AD0 File Offset: 0x00015CD0
	public void bbg(bool a = true)
	{
		for (int i = 0; i < 5; i++)
		{
			base.transform.Find(i.ToString()).gameObject.SetActive(false);
		}
		int num = this.buildingUnit.level - 1;
		GameObject gameObject = base.transform.Find(num.ToString()).gameObject;
		gameObject.SetActive(true);
		this.spriteMaterial = gameObject.GetComponent<SpriteRenderer>().material;
		string text = string.Format(a.bfr(), this.buildingUnit.id, this.buildingUnit.level - 1);
		if (this.buildingUnit.isBuild)
		{
			text = a.bfs();
		}
		if (this.buildingUnit.id == 5 && num == 3 && !this.buildingUnit.isBuild)
		{
			base.transform.Find(a.bft()).Find(a.bfu()).gameObject.SetActive(true);
		}
		gameObject.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(text);
		if (a)
		{
			FXController.ntt.cha(FXController.ntt.fx_smoke, this.smoke_anchor.transform, 15f);
		}
		this.bbr();
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00017C08 File Offset: 0x00015E08
	public bool bbo(GameObject a)
	{
		if (a.GetComponent<HeroManager>() == null)
		{
			Debug.LogError(a.bfv());
			return false;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component.heroUnit == null)
		{
			Debug.LogError(a.bfw());
			return false;
		}
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bcs());
			return false;
		}
		return component.heroUnit.level <= this.buildingUnit.nph;
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00017C79 File Offset: 0x00015E79
	private void lgf()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAllPortrait)
		{
			this.isPortraitAlways = true;
			UIController.oac.fda(this, -3800f);
			return;
		}
		this.isPortraitAlways = false;
	}

	// Token: 0x06000310 RID: 784 RVA: 0x00017CB5 File Offset: 0x00015EB5
	public void bbm()
	{
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x06000311 RID: 785 RVA: 0x00017CC7 File Offset: 0x00015EC7
	public bool ivh()
	{
		return this.buildingUnit.residents.Count < this.buildingUnit.npi;
	}

	// Token: 0x06000312 RID: 786 RVA: 0x00017CE8 File Offset: 0x00015EE8
	public void bam(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bfx());
			return;
		}
		this.buildingUnit = new BuildingUnit();
		this.buildingUnit.bck(a);
		this.guid = this.buildingUnit.guid;
		this.bbq();
	}

	// Token: 0x06000313 RID: 787 RVA: 0x00017D4C File Offset: 0x00015F4C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.baz();
		this.spriteMaterial = base.transform.Find((this.buildingUnit.level - 1).ToString()).GetComponent<SpriteRenderer>().material;
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x06000314 RID: 788 RVA: 0x00017DA8 File Offset: 0x00015FA8
	[CompilerGenerated]
	public static void gvx(Action value)
	{
		Action action = BuildingController.OnBuildingCompleted;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnBuildingCompleted, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000315 RID: 789 RVA: 0x00017DDB File Offset: 0x00015FDB
	public void fye()
	{
		if (this.enhanceIndicator != null)
		{
			this.enhanceIndicator.SetActive(true);
		}
	}

	// Token: 0x06000316 RID: 790 RVA: 0x00017DF8 File Offset: 0x00015FF8
	private void msn()
	{
		this.baz();
		this.spriteMaterial = base.transform.Find((this.buildingUnit.level - 1).ToString()).GetComponent<SpriteRenderer>().material;
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00017211 File Offset: 0x00015411
	public void bbv()
	{
		if (this.enhanceIndicator != null)
		{
			this.enhanceIndicator.SetActive(false);
		}
	}

	// Token: 0x06000318 RID: 792 RVA: 0x00016FF0 File Offset: 0x000151F0
	public void iiw()
	{
		if (this.buildingUnit.tax >= this.buildingUnit.npo)
		{
			this.buildingUnit.needWaitingForTakeTax = true;
			return;
		}
		this.buildingUnit.needWaitingForTakeTax = false;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00017E54 File Offset: 0x00016054
	public void har(MemberUnit a)
	{
		BuildingController.f f = new BuildingController.f();
		f.jda = a;
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bfy());
		if (f.jda is HeroUnit)
		{
			if (this.buildingUnit.herosInBuilding.Find(new Predicate<string>(f.bae)) == null)
			{
				this.buildingUnit.herosInBuilding.Add(f.jda.guid);
				return;
			}
		}
		else if (f.jda is EggUnit && this.buildingUnit.herosInBuilding.Find(new Predicate<string>(f.baf)) == null)
		{
			this.buildingUnit.herosInBuilding.Add(f.jda.guid);
		}
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00017F2C File Offset: 0x0001612C
	public void xx(Vector3 a)
	{
		base.transform.position = a;
		this.buildingUnit.build_pos = a;
		foreach (string text in this.buildingUnit.herosInBuilding)
		{
			if (TownMng.kli.czk(text) != null)
			{
				TownMng.kli.czk(text).transform.position = new Vector3(a.x, TownMng.kli.czk(text).transform.position.y, TownMng.kli.czk(text).transform.position.z);
			}
			if (TownMng.kli.czl(text) != null)
			{
				TownMng.kli.czl(text).transform.position = new Vector3(this.egg_anchor.transform.position.x, TownMng.kli.czl(text).transform.position.y, TownMng.kli.czl(text).transform.position.z);
			}
		}
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00018078 File Offset: 0x00016278
	public void ouh()
	{
		AudioManager.nou.vh(a.bfz(), -957f, null);
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bga());
		if (this.buildingUnit.residents != null && this.buildingUnit.residents.Count > this.buildingUnit.npi)
		{
			List<string> list = new List<string>();
			foreach (string text in this.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null && heroManager.heroUnit != null)
				{
					list.Add(text);
				}
			}
			foreach (string text2 in list)
			{
				HeroManager heroManager2 = TownMng.kli.czk(text2);
				if (heroManager2 != null && heroManager2.heroUnit != null)
				{
					this.bak(heroManager2.heroUnit);
				}
			}
		}
		if (this.buildingUnit.isBuild)
		{
			if (this.buildingUnit.tax != 0)
			{
				this.baq(false);
			}
			this.bat();
			return;
		}
		if (this.buildingUnit.tax != 0)
		{
			this.baq(false);
			return;
		}
		this.bas();
	}

	// Token: 0x0600031C RID: 796 RVA: 0x00016FF0 File Offset: 0x000151F0
	public void msx()
	{
		if (this.buildingUnit.tax >= this.buildingUnit.npo)
		{
			this.buildingUnit.needWaitingForTakeTax = true;
			return;
		}
		this.buildingUnit.needWaitingForTakeTax = false;
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00018220 File Offset: 0x00016420
	public void dze(EggUnit a)
	{
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bgb() + base.gameObject.name + a.bgc());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.bgd() + base.gameObject.name + a.bge());
			return;
		}
		this.buildingUnit.residents.Add(a.guid);
		EggManager eggManager = TownMng.kli.czl(a.guid);
		if (eggManager != null && eggManager.eggUnit != null)
		{
			eggManager.eggUnit.building_guid = this.buildingUnit.guid;
		}
		else
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.bgf(),
				base.gameObject.name,
				a.bgg(),
				a.guid,
				a.bgh()
			}));
		}
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bgi() + base.gameObject.name + a.bgj());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x0600031E RID: 798 RVA: 0x00018342 File Offset: 0x00016542
	public void dje()
	{
		this.bbg(false);
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00017211 File Offset: 0x00015411
	public void nsf()
	{
		if (this.enhanceIndicator != null)
		{
			this.enhanceIndicator.SetActive(false);
		}
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00017DDB File Offset: 0x00015FDB
	public void mzo()
	{
		if (this.enhanceIndicator != null)
		{
			this.enhanceIndicator.SetActive(true);
		}
	}

	// Token: 0x06000321 RID: 801 RVA: 0x0001834C File Offset: 0x0001654C
	public void fym(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogError(a.bgk() + base.gameObject.name + a.bgl());
			return;
		}
		this.buildingUnit = new BuildingUnit();
		this.buildingUnit.bck(a);
		this.guid = this.buildingUnit.guid;
		this.bbq();
	}

	// Token: 0x06000322 RID: 802 RVA: 0x00017CB5 File Offset: 0x00015EB5
	public void ntv()
	{
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x06000323 RID: 803 RVA: 0x000183B0 File Offset: 0x000165B0
	public void fjr()
	{
		this.coin_hint.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bgm()).position;
		this.sleep_fx.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bgn()).position;
		this.coin_particle.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bgo()).position;
		this.ui_anchor.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bgp()).position;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x00017211 File Offset: 0x00015411
	public void gmd()
	{
		if (this.enhanceIndicator != null)
		{
			this.enhanceIndicator.SetActive(false);
		}
	}

	// Token: 0x06000325 RID: 805 RVA: 0x000184BC File Offset: 0x000166BC
	[CompilerGenerated]
	public static void etv(Action value)
	{
		Action action = BuildingController.OnTaxCollected;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnTaxCollected, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000326 RID: 806 RVA: 0x000184EF File Offset: 0x000166EF
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void RecycleBuilding()
	{
		Debug.LogError(a.bgq());
	}

	// Token: 0x06000327 RID: 807 RVA: 0x000184FC File Offset: 0x000166FC
	[CompilerGenerated]
	public static void dmq(Action value)
	{
		Action action = BuildingController.OnBuildingUpgraded;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnBuildingUpgraded, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000328 RID: 808 RVA: 0x0001852F File Offset: 0x0001672F
	public void dfc()
	{
		Debug.LogError(a.bgr());
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00018342 File Offset: 0x00016542
	public void xz()
	{
		this.bbg(false);
	}

	// Token: 0x0600032A RID: 810 RVA: 0x0001853C File Offset: 0x0001673C
	public void jbo(HeroUnit a)
	{
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bgs() + base.gameObject.name + a.bgt());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.bgu() + base.gameObject.name + a.bgv());
			return;
		}
		HeroManager heroManager = TownMng.kli.czk(a.guid);
		if (heroManager == null)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.bgw(),
				base.gameObject.name,
				a.bgx(),
				a.guid,
				a.bgy()
			}));
			return;
		}
		if (!this.buildingUnit.residents.Contains(a.guid))
		{
			this.buildingUnit.residents.Add(a.guid);
		}
		try
		{
			this.bax();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.bgz() + base.gameObject.name + a.bha() + ex.Message);
		}
		heroManager.heroUnit.buildingGuid = this.guid;
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bhb() + base.gameObject.name + a.bhc());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x0600032B RID: 811 RVA: 0x00016FF0 File Offset: 0x000151F0
	public void ksg()
	{
		if (this.buildingUnit.tax >= this.buildingUnit.npo)
		{
			this.buildingUnit.needWaitingForTakeTax = true;
			return;
		}
		this.buildingUnit.needWaitingForTakeTax = false;
	}

	// Token: 0x0600032C RID: 812 RVA: 0x000186AC File Offset: 0x000168AC
	private void odp()
	{
		if (this.buildingUnit == null)
		{
			Debug.LogWarning(a.bhd() + base.gameObject.name + a.bhe());
		}
		if (this.coin_particle == null)
		{
			Debug.LogWarning(a.bhf() + base.gameObject.name + a.bhg());
		}
		if (this.sleep_fx == null)
		{
			Debug.LogWarning(a.bhh() + base.gameObject.name + a.bhi());
		}
		if (this.coin_hint == null)
		{
			Debug.LogWarning(a.bhj() + base.gameObject.name + a.bhk());
		}
		if (this.ui_anchor == null)
		{
			Debug.LogWarning(a.bhl() + base.gameObject.name + a.bhm());
		}
		if (this.egg_anchor == null)
		{
			Debug.LogWarning(a.bhn() + base.gameObject.name + a.bho());
		}
		if (this.smoke_anchor == null)
		{
			Debug.LogWarning(a.bhp() + base.gameObject.name + a.bhq());
		}
		if (this.portrait_anchor == null)
		{
			Debug.LogWarning(a.bhr() + base.gameObject.name + a.bhs());
		}
		if (this.spriteMaterial == null)
		{
			Debug.LogWarning(a.bht() + base.gameObject.name + a.bhu());
		}
	}

	// Token: 0x0600032D RID: 813 RVA: 0x00018848 File Offset: 0x00016A48
	private void onz()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAllPortrait)
		{
			this.isPortraitAlways = true;
			UIController.oac.fda(this, 8014f);
			return;
		}
		this.isPortraitAlways = false;
	}

	// Token: 0x0600032E RID: 814 RVA: 0x00018884 File Offset: 0x00016A84
	public void dad()
	{
		Debug.Log(a.bhv());
		UIController.oac.fdj();
		UIController.oac.pnBuild.GetComponent<PnBuild>().elz(this);
	}

	// Token: 0x0600032F RID: 815 RVA: 0x000188B0 File Offset: 0x00016AB0
	public void bal(EggUnit a)
	{
		this.buildingUnit.residents.Remove(a.guid);
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bhw());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x06000330 RID: 816 RVA: 0x0001890F File Offset: 0x00016B0F
	public void cii()
	{
		this.spriteMaterial.SetFloat(a.bhx(), 6955f);
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00018928 File Offset: 0x00016B28
	public void mum(HeroUnit a)
	{
		HeroManager heroManager = TownMng.kli.czk(a.guid);
		if (heroManager == null)
		{
			Debug.LogError(a.bhy());
			return;
		}
		if (a.isInHouse && !heroManager.bmq(false, true))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bhz(), null), a.bia(), null, 288f);
			return;
		}
		this.baj(a);
		a.isWaitToRegister = true;
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bib() + base.gameObject.name + a.bic());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x06000332 RID: 818 RVA: 0x000189E0 File Offset: 0x00016BE0
	public void ktj(EggUnit a)
	{
		this.buildingUnit.residents.Remove(a.guid);
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bid() + base.gameObject.name + a.bie());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x06000333 RID: 819 RVA: 0x00018A3F File Offset: 0x00016C3F
	public void huh()
	{
		Debug.Log(a.bif());
		UIController.oac.fdj();
		UIController.oac.fda(this, -7121f);
		this.ya();
	}

	// Token: 0x06000334 RID: 820 RVA: 0x00018A6C File Offset: 0x00016C6C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		if (this.buildingUnit == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.big());
		}
		if (this.coin_particle == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bih());
		}
		if (this.sleep_fx == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bii());
		}
		if (this.coin_hint == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bij());
		}
		if (this.ui_anchor == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bik());
		}
		if (this.egg_anchor == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bil());
		}
		if (this.smoke_anchor == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bim());
		}
		if (this.portrait_anchor == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bin());
		}
		if (this.spriteMaterial == null)
		{
			Debug.LogWarning(a.bdr() + base.gameObject.name + a.bio());
		}
	}

	// Token: 0x06000335 RID: 821 RVA: 0x00018C08 File Offset: 0x00016E08
	public float erj()
	{
		int count = this.buildingUnit.residents.Count;
		int num = this.buildingUnit.npi;
		float num2 = 8469f;
		if (num > 0)
		{
			num2 = -1049f - (float)count / (float)num;
			num2 = Mathf.Max(-6245f, num2);
		}
		return num2 * this.buildingUnit.nps[this.buildingUnit.level - 2];
	}

	// Token: 0x06000336 RID: 822 RVA: 0x00018C74 File Offset: 0x00016E74
	public float fgk()
	{
		int count = this.buildingUnit.residents.Count;
		int num = this.buildingUnit.npi;
		float num2 = 1417f;
		if (num > 0)
		{
			num2 = 6877f - (float)count / (float)num;
			num2 = Mathf.Max(-3066f, num2);
		}
		return num2 * this.buildingUnit.nps[this.buildingUnit.level - 2];
	}

	// Token: 0x06000337 RID: 823 RVA: 0x00018CE0 File Offset: 0x00016EE0
	public void omh()
	{
		AudioManager.nou.vh(a.bip(), 2550f, null);
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.biq());
		if (this.buildingUnit.residents != null && this.buildingUnit.residents.Count > this.buildingUnit.npi)
		{
			List<string> list = new List<string>();
			foreach (string text in this.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null && heroManager.heroUnit != null)
				{
					list.Add(text);
				}
			}
			foreach (string text2 in list)
			{
				HeroManager heroManager2 = TownMng.kli.czk(text2);
				if (heroManager2 != null && heroManager2.heroUnit != null)
				{
					this.bak(heroManager2.heroUnit);
				}
			}
		}
		if (this.buildingUnit.isBuild)
		{
			if (this.buildingUnit.tax != 0)
			{
				this.baq(false);
			}
			this.bat();
			return;
		}
		if (this.buildingUnit.tax != 0)
		{
			this.baq(false);
			return;
		}
		this.bas();
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00018E88 File Offset: 0x00017088
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void PlaceBuilding(Vector3 position)
	{
		Debug.Log(a.bir());
		this.buildingUnit.is_already_build = true;
		TownMng.kli.dbe(a.bis(), int.Parse(kk.gfq((TownMng.kli.buildings.Count - 1).ToString()).lxm), a.s());
		base.transform.parent = MainController.kfg.GameScene.transform.Find(a.bit());
		base.transform.position = position;
		this.buildingUnit.build_pos = position;
		GameObject gameObject;
		if (TownMng.kli.buildings.Count == 1)
		{
			gameObject = TownMng.kli.czz(a.bbz(), new Vector3(position.x, position.y, 0f), a.biu(), false, false);
		}
		else
		{
			gameObject = TownMng.kli.czz(TownMng.kli.cyh().ToString(), new Vector3(position.x, position.y, 0f), a.biu(), false, false);
		}
		TownMng.kli.townData.cvd();
		SteamAchievementMng.Instance.dmm(this.buildingUnit.id.ToString());
		gameObject.transform.position = new Vector3(position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		TownMng.kli.dad(gameObject, base.gameObject);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x06000339 RID: 825 RVA: 0x00019020 File Offset: 0x00017220
	public void nuz(Vector3 position)
	{
		Debug.Log(a.biv());
		this.buildingUnit.is_already_build = true;
		TownMng.kli.dbe(a.biw(), int.Parse(kk.gfq((TownMng.kli.buildings.Count - 1).ToString()).lxm), a.bix());
		base.transform.parent = MainController.kfg.GameScene.transform.Find(a.biy());
		base.transform.position = position;
		this.buildingUnit.build_pos = position;
		GameObject gameObject;
		if (TownMng.kli.buildings.Count == 1)
		{
			gameObject = TownMng.kli.czz(a.biz(), new Vector3(position.x, position.y, -8895f), a.bja(), false, false);
		}
		else
		{
			gameObject = TownMng.kli.czz(TownMng.kli.cyh().ToString(), new Vector3(position.x, position.y, 1324f), a.bjb(), false, false);
		}
		TownMng.kli.townData.cvd();
		SteamAchievementMng.Instance.dmm(this.buildingUnit.id.ToString());
		gameObject.transform.position = new Vector3(position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		TownMng.kli.dad(gameObject, base.gameObject);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x0600033A RID: 826 RVA: 0x000191B8 File Offset: 0x000173B8
	public float oft()
	{
		float num = -1906f;
		foreach (string text in this.buildingUnit.residents)
		{
			if (!(TownMng.kli.czk(text) == null) && TownMng.kli.czk(text).blx(a.bjc(), 5458f) > 6970f)
			{
				num = TownMng.kli.czk(text).blx(a.bjd(), -1309f);
				break;
			}
		}
		return num;
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00019264 File Offset: 0x00017464
	public void bbh()
	{
		Debug.Log(a.bje());
		UIController.oac.fdj();
		UIController.oac.fda(this, 0f);
		this.ya();
	}

	// Token: 0x0600033C RID: 828 RVA: 0x00019290 File Offset: 0x00017490
	public void og()
	{
		this.buildingUnit.isBuild = false;
		this.buildingUnit.build_time = -4681f;
		FXController.ntt.cha(FXController.ntt.fx_smoke, base.transform.Find(a.bjf()).transform, -3922f);
		this.bbg(true);
		UIController.oac.pnBuild.GetComponent<PnBuild>().ClosePanel(this);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x0600033D RID: 829 RVA: 0x00019314 File Offset: 0x00017514
	public void bba()
	{
		TownMng.kli.dbe(a.px(), this.buildingUnit.npk, a.s());
		TownMng.kli.dbe(a.bis(), this.buildingUnit.npm, a.s());
		this.buildingUnit.bcl();
		SteamAchievementMng.Instance.dmn(this.buildingUnit.level.ToString());
		AudioManager.nou.vh(a.bjg(), 1f, null);
		this.buildingUnit.isBuild = true;
		this.bbg(true);
		this.bbb();
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(1f, MainController.kfg.i18N_Controller.dhe(a.bjh(), null), default(Color), false, false);
		Debug.Log(a.bji() + this.buildingUnit.residents.Count.ToString());
		foreach (string text in this.buildingUnit.residents)
		{
			if (TownMng.kli.czk(text) != null && !TownMng.kli.czk(text).heroUnit.isChild && !TownMng.kli.czk(text).heroUnit.isInAltar && TownMng.kli.game_mode == ep.Normal)
			{
				TownMng.kli.czk(text).fsm.bga(m.build);
			}
		}
		UIController.oac.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emv();
		Action onBuildingUpgraded = BuildingController.OnBuildingUpgraded;
		if (onBuildingUpgraded == null)
		{
			return;
		}
		onBuildingUpgraded();
	}

	// Token: 0x0600033E RID: 830 RVA: 0x000194EC File Offset: 0x000176EC
	public void duf()
	{
		Debug.Log(a.bjj());
		UIController.oac.fdj();
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().eme(this);
	}

	// Token: 0x0600033F RID: 831 RVA: 0x00019517 File Offset: 0x00017717
	public void bas()
	{
		Debug.Log(a.bjk());
		UIController.oac.fdj();
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().eme(this);
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00019542 File Offset: 0x00017742
	public void bbi()
	{
		Debug.Log(a.bjl());
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0001955E File Offset: 0x0001775E
	public void bbl()
	{
		UIController.oac.fdj();
		UIController.oac.fda(this, 0f);
		this.ya();
	}

	// Token: 0x06000342 RID: 834 RVA: 0x00019580 File Offset: 0x00017780
	public void hzo()
	{
		Debug.Log(a.bjm());
		UIController.oac.fdj();
		UIController.oac.pnBuild.GetComponent<PnBuild>().elz(this);
	}

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06000343 RID: 835 RVA: 0x000195AC File Offset: 0x000177AC
	// (remove) Token: 0x0600037F RID: 895 RVA: 0x0001B214 File Offset: 0x00019414
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action OnTaxCollected;

	// Token: 0x06000344 RID: 836 RVA: 0x000195DF File Offset: 0x000177DF
	public void bay(HeroManager a)
	{
		a.bma(SpecialAbility.cp.relate_buff);
	}

	// Token: 0x06000345 RID: 837 RVA: 0x000195E8 File Offset: 0x000177E8
	public void dzd()
	{
		if (this.buildingUnit.isBuild)
		{
			this.buildingUnit.build_time -= Time.deltaTime;
			if (this.buildingUnit.build_time <= 1779f)
			{
				this.bbe();
			}
		}
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00019628 File Offset: 0x00017828
	public void bbr()
	{
		this.coin_hint.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bjn()).position;
		this.sleep_fx.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bjo()).position;
		this.coin_particle.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bjp()).position;
		this.ui_anchor.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.pf()).position;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x00019734 File Offset: 0x00017934
	public float bhr()
	{
		float num = -4913f;
		foreach (string text in this.buildingUnit.residents)
		{
			if (!(TownMng.kli.czk(text) == null) && TownMng.kli.czk(text).blx(a.bjq(), -4896f) > -17f)
			{
				num = TownMng.kli.czk(text).blx(a.bjr(), -8588f);
				break;
			}
		}
		return num;
	}

	// Token: 0x06000348 RID: 840 RVA: 0x000197E0 File Offset: 0x000179E0
	public void bbf()
	{
		bool flag = false;
		foreach (string text in this.buildingUnit.herosInBuilding)
		{
			if (TownMng.kli.czk(text) != null)
			{
				flag = true;
				break;
			}
		}
		this.sleep_fx.SetActive(flag);
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00019858 File Offset: 0x00017A58
	public void fwz()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.bjs() + base.gameObject.name + a.bjt());
			return;
		}
		if (TownMng.kli.decorates == null)
		{
			Debug.LogError(a.bju() + base.gameObject.name + a.bjv());
			return;
		}
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.decorates))
		{
			if (gameObject == null)
			{
				TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bac));
			}
			else
			{
				try
				{
					DecorateRelateBuildingAbility component = gameObject.GetComponent<DecorateRelateBuildingAbility>();
					if (component != null)
					{
						component.bvf();
					}
				}
				catch (NullReferenceException ex)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						a.bjw(),
						base.gameObject.name,
						a.bjx(),
						gameObject.name,
						a.bjy(),
						ex.Message
					}));
					TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bad));
				}
			}
		}
	}

	// Token: 0x0600034A RID: 842 RVA: 0x000199EC File Offset: 0x00017BEC
	public void jvw()
	{
		this.coin_hint.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bjz()).position;
		this.sleep_fx.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bka()).position;
		this.coin_particle.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bkb()).position;
		this.ui_anchor.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bkc()).position;
	}

	// Token: 0x0600034B RID: 843 RVA: 0x00019AF8 File Offset: 0x00017CF8
	[CompilerGenerated]
	public static void jbb(Action value)
	{
		Action action = BuildingController.OnTaxCollected;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnTaxCollected, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600034C RID: 844 RVA: 0x00019B2B File Offset: 0x00017D2B
	public void nvj()
	{
		Debug.LogError(a.bkd());
	}

	// Token: 0x0600034D RID: 845 RVA: 0x00019B38 File Offset: 0x00017D38
	public void gys()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.bke() + base.gameObject.name + a.bkf());
			return;
		}
		if (TownMng.kli.decorates == null)
		{
			Debug.LogError(a.bkg() + base.gameObject.name + a.bkh());
			return;
		}
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.decorates))
		{
			if (gameObject == null)
			{
				TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bac));
			}
			else
			{
				try
				{
					DecorateRelateBuildingAbility component = gameObject.GetComponent<DecorateRelateBuildingAbility>();
					if (component != null)
					{
						component.bvf();
					}
				}
				catch (NullReferenceException ex)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						a.bki(),
						base.gameObject.name,
						a.bkj(),
						gameObject.name,
						a.bkk(),
						ex.Message
					}));
					TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bad));
				}
			}
		}
	}

	// Token: 0x0600034E RID: 846 RVA: 0x00019CCC File Offset: 0x00017ECC
	public void cfj()
	{
		Debug.LogError(a.bkl());
	}

	// Token: 0x0600034F RID: 847 RVA: 0x000173CC File Offset: 0x000155CC
	public void gma()
	{
		if (this.buildingUnit.tax > 0)
		{
			this.coin_hint.SetActive(true);
			return;
		}
		this.coin_hint.SetActive(false);
	}

	// Token: 0x06000350 RID: 848 RVA: 0x000195DF File Offset: 0x000177DF
	public void lzl(HeroManager a)
	{
		a.bma(SpecialAbility.cp.relate_buff);
	}

	// Token: 0x06000351 RID: 849 RVA: 0x00019CD8 File Offset: 0x00017ED8
	public void bao()
	{
		AudioManager.nou.vh(a.bkm(), 1f, null);
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.bcb());
		if (this.buildingUnit.residents != null && this.buildingUnit.residents.Count > this.buildingUnit.npi)
		{
			List<string> list = new List<string>();
			foreach (string text in this.buildingUnit.residents)
			{
				HeroManager heroManager = TownMng.kli.czk(text);
				if (heroManager != null && heroManager.heroUnit != null)
				{
					list.Add(text);
				}
			}
			foreach (string text2 in list)
			{
				HeroManager heroManager2 = TownMng.kli.czk(text2);
				if (heroManager2 != null && heroManager2.heroUnit != null)
				{
					this.bak(heroManager2.heroUnit);
				}
			}
		}
		if (this.buildingUnit.isBuild)
		{
			if (this.buildingUnit.tax != 0)
			{
				this.baq(false);
			}
			this.bat();
			return;
		}
		if (this.buildingUnit.tax != 0)
		{
			this.baq(false);
			return;
		}
		this.bas();
	}

	// Token: 0x06000352 RID: 850 RVA: 0x000173CC File Offset: 0x000155CC
	public void bau()
	{
		if (this.buildingUnit.tax > 0)
		{
			this.coin_hint.SetActive(true);
			return;
		}
		this.coin_hint.SetActive(false);
	}

	// Token: 0x06000353 RID: 851 RVA: 0x00019E80 File Offset: 0x00018080
	public Vector3 jdz(EggUnit a)
	{
		int num = 0;
		if (this.buildingUnit.hatch_index_list.Count < this.buildingUnit.npi)
		{
			for (int i = 0; i < this.buildingUnit.npi; i++)
			{
				if (!this.buildingUnit.hatch_index_list.Contains(i))
				{
					this.buildingUnit.hatch_index_list.Add(i);
					num = i;
					a.hatch_index = i;
					break;
				}
			}
		}
		return this.egg_anchor.transform.position + new Vector3((float)num * 6394f, -4054f, 467f * (float)num - 681f);
	}

	// Token: 0x06000354 RID: 852 RVA: 0x00019F26 File Offset: 0x00018126
	public void kcy()
	{
		this.spriteMaterial.SetFloat(a.bkn(), 2637f);
	}

	// Token: 0x06000355 RID: 853 RVA: 0x00019F40 File Offset: 0x00018140
	public Vector3 bbk(EggUnit a)
	{
		int num = 0;
		if (this.buildingUnit.hatch_index_list.Count < this.buildingUnit.npi)
		{
			for (int i = 0; i < this.buildingUnit.npi; i++)
			{
				if (!this.buildingUnit.hatch_index_list.Contains(i))
				{
					this.buildingUnit.hatch_index_list.Add(i);
					num = i;
					a.hatch_index = i;
					break;
				}
			}
		}
		return this.egg_anchor.transform.position + new Vector3((float)num * 15f, 0f, 0.1f * (float)num - 1f);
	}

	// Token: 0x06000356 RID: 854 RVA: 0x00019FE6 File Offset: 0x000181E6
	public void jpq(BuildingUnit a)
	{
		if (a == null)
		{
			Debug.LogError(a.bko() + base.gameObject.name + a.bkp());
			return;
		}
		this.buildingUnit = a;
		this.guid = a.guid;
		this.bbq();
	}

	// Token: 0x06000357 RID: 855 RVA: 0x0001A024 File Offset: 0x00018224
	public void bai(EggUnit a)
	{
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bkq());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bkr());
			return;
		}
		this.buildingUnit.residents.Add(a.guid);
		EggManager eggManager = TownMng.kli.czl(a.guid);
		if (eggManager != null && eggManager.eggUnit != null)
		{
			eggManager.eggUnit.building_guid = this.buildingUnit.guid;
		}
		else
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.bdr(),
				base.gameObject.name,
				a.bks(),
				a.guid,
				a.bkt()
			}));
		}
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bku());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x06000358 RID: 856 RVA: 0x0001A148 File Offset: 0x00018348
	public void bbj(GameObject a)
	{
		UIController.oac.fdj();
		if (this.buildingUnit.residents.Count < this.buildingUnit.npi)
		{
			a.GetComponent<EggManager>().bfd(this, false);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bda(), null), a.es(), null, 0f);
	}

	// Token: 0x06000359 RID: 857 RVA: 0x0001A1B4 File Offset: 0x000183B4
	public void bak(HeroUnit a)
	{
		HeroManager heroManager = TownMng.kli.czk(a.guid);
		if (heroManager == null)
		{
			Debug.LogError(a.bkv());
			return;
		}
		if (a.isInHouse && !heroManager.bmq(false, true))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bkw(), null), a.es(), null, 0f);
			return;
		}
		this.baj(a);
		a.isWaitToRegister = true;
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bkx());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x0600035A RID: 858 RVA: 0x0001A26C File Offset: 0x0001846C
	[CompilerGenerated]
	public static void kgs(Action value)
	{
		Action action = BuildingController.OnTaxCollected;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnTaxCollected, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600035B RID: 859 RVA: 0x0001A2A0 File Offset: 0x000184A0
	public void jic(Vector3 position)
	{
		Debug.Log(a.bky());
		this.buildingUnit.is_already_build = true;
		TownMng.kli.dbe(a.bkz(), int.Parse(kk.gfq((TownMng.kli.buildings.Count - 1).ToString()).lxm), a.bla());
		base.transform.parent = MainController.kfg.GameScene.transform.Find(a.blb());
		base.transform.position = position;
		this.buildingUnit.build_pos = position;
		GameObject gameObject;
		if (TownMng.kli.buildings.Count == 1)
		{
			gameObject = TownMng.kli.czz(a.blc(), new Vector3(position.x, position.y, -2569f), a.bld(), false, false);
		}
		else
		{
			gameObject = TownMng.kli.czz(TownMng.kli.cyh().ToString(), new Vector3(position.x, position.y, 6786f), a.ble(), false, false);
		}
		TownMng.kli.townData.cvd();
		SteamAchievementMng.Instance.dmm(this.buildingUnit.id.ToString());
		gameObject.transform.position = new Vector3(position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		TownMng.kli.dad(gameObject, base.gameObject);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x0600035C RID: 860 RVA: 0x0001A436 File Offset: 0x00018636
	public dk xy()
	{
		return dk.Building;
	}

	// Token: 0x0600035D RID: 861 RVA: 0x0001A43C File Offset: 0x0001863C
	public void gle()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.blf() + base.gameObject.name + a.blg());
			return;
		}
		if (TownMng.kli.decorates == null)
		{
			Debug.LogError(a.blh() + base.gameObject.name + a.bli());
			return;
		}
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.decorates))
		{
			if (gameObject == null)
			{
				TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bac));
			}
			else
			{
				try
				{
					DecorateRelateBuildingAbility component = gameObject.GetComponent<DecorateRelateBuildingAbility>();
					if (component != null)
					{
						component.bvf();
					}
				}
				catch (NullReferenceException ex)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						a.blj(),
						base.gameObject.name,
						a.blk(),
						gameObject.name,
						a.bll(),
						ex.Message
					}));
					TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bad));
				}
			}
		}
	}

	// Token: 0x0600035E RID: 862 RVA: 0x0001A5D0 File Offset: 0x000187D0
	public void ecl(MemberUnit a)
	{
		gi.dtl(base.transform.Find((this.buildingUnit.level - 1).ToString()).gameObject, a.blm());
		if (a is HeroUnit)
		{
			this.buildingUnit.herosInBuilding.Remove(a.guid);
			return;
		}
		if (a is EggUnit)
		{
			this.buildingUnit.herosInBuilding.Remove(a.guid);
			return;
		}
		Debug.LogError(a.bln());
	}

	// Token: 0x0600035F RID: 863 RVA: 0x0001A658 File Offset: 0x00018858
	public void jpj()
	{
		this.coin_hint.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.blo()).position;
		this.sleep_fx.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.blp()).position;
		this.coin_particle.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.blq()).position;
		this.ui_anchor.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.blr()).position;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0001A764 File Offset: 0x00018964
	[CompilerGenerated]
	public static void mpf(Action value)
	{
		Action action = BuildingController.OnTaxCollected;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnTaxCollected, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0001A798 File Offset: 0x00018998
	public void xw(float a)
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			SpriteRenderer spriteRenderer;
			base.transform.GetChild(i).TryGetComponent<SpriteRenderer>(out spriteRenderer);
			if (spriteRenderer != null)
			{
				spriteRenderer.color = new Color(1f, 1f, 1f, a);
			}
		}
	}

	// Token: 0x06000362 RID: 866 RVA: 0x0001A7F3 File Offset: 0x000189F3
	public void nsu()
	{
		if (this.buildingUnit.isBuild)
		{
			this.buildingUnit.build_time -= Time.deltaTime;
			if (this.buildingUnit.build_time <= -8550f)
			{
				this.bbe();
			}
		}
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0001A834 File Offset: 0x00018A34
	public void evh()
	{
		TownMng.kli.dbe(a.bls(), this.buildingUnit.npk, a.blt());
		TownMng.kli.dbe(a.blu(), this.buildingUnit.npm, a.blv());
		this.buildingUnit.bcl();
		SteamAchievementMng.Instance.dmn(this.buildingUnit.level.ToString());
		AudioManager.nou.vh(a.blw(), 7286f, null);
		this.buildingUnit.isBuild = true;
		this.bbg(true);
		this.bbb();
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(9074f, MainController.kfg.i18N_Controller.dhe(a.blx(), null), default(Color), false, false);
		Debug.Log(a.bly() + this.buildingUnit.residents.Count.ToString());
		foreach (string text in this.buildingUnit.residents)
		{
			if (TownMng.kli.czk(text) != null && !TownMng.kli.czk(text).heroUnit.isChild && !TownMng.kli.czk(text).heroUnit.isInAltar && TownMng.kli.game_mode == ep.Normal)
			{
				TownMng.kli.czk(text).fsm.bga(m.build);
			}
		}
		UIController.oac.pnBuildingPortrait.GetComponent<PnBuildingPortrait>().emv();
		Action onBuildingUpgraded = BuildingController.OnBuildingUpgraded;
		if (onBuildingUpgraded == null)
		{
			return;
		}
		onBuildingUpgraded();
	}

	// Token: 0x06000364 RID: 868 RVA: 0x0001AA0C File Offset: 0x00018C0C
	private void jng()
	{
		if (this.coin_particle != null)
		{
			this.coin_particle.GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.blz()).gameObject.transform);
		}
	}

	// Token: 0x06000365 RID: 869 RVA: 0x0001AA64 File Offset: 0x00018C64
	public float fhq()
	{
		int count = this.buildingUnit.residents.Count;
		int num = this.buildingUnit.npi;
		float num2 = -5418f;
		if (num > 0)
		{
			num2 = -6712f - (float)count / (float)num;
			num2 = Mathf.Max(1540f, num2);
		}
		return num2 * this.buildingUnit.nps[this.buildingUnit.level - 2];
	}

	// Token: 0x06000366 RID: 870 RVA: 0x000175A0 File Offset: 0x000157A0
	public void cye()
	{
		this.buildingUnit.build_time = this.bbc();
	}

	// Token: 0x06000367 RID: 871 RVA: 0x00016FF0 File Offset: 0x000151F0
	public void mol()
	{
		if (this.buildingUnit.tax >= this.buildingUnit.npo)
		{
			this.buildingUnit.needWaitingForTakeTax = true;
			return;
		}
		this.buildingUnit.needWaitingForTakeTax = false;
	}

	// Token: 0x06000368 RID: 872 RVA: 0x0001AAD0 File Offset: 0x00018CD0
	[CompilerGenerated]
	public static void iyv(Action value)
	{
		Action action = BuildingController.OnBuildingCompleted;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnBuildingCompleted, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000369 RID: 873 RVA: 0x0001AB03 File Offset: 0x00018D03
	public void ban(BuildingUnit a)
	{
		if (a == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bma());
			return;
		}
		this.buildingUnit = a;
		this.guid = a.guid;
		this.bbq();
	}

	// Token: 0x0600036A RID: 874 RVA: 0x0001AB41 File Offset: 0x00018D41
	public void mnv()
	{
		Debug.Log(a.bmb());
		UIController.oac.fdj();
		UIController.oac.pnBuild.GetComponent<PnBuild>().elz(this);
	}

	// Token: 0x0600036B RID: 875 RVA: 0x0001AB6C File Offset: 0x00018D6C
	public void gtz()
	{
		this.spriteMaterial.SetFloat(a.bmc(), -1649f);
	}

	// Token: 0x0600036C RID: 876 RVA: 0x0001AB84 File Offset: 0x00018D84
	private void myh()
	{
		if (this.coin_particle != null)
		{
			this.coin_particle.GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.bmd()).gameObject.transform);
		}
	}

	// Token: 0x0600036D RID: 877 RVA: 0x0001ABDC File Offset: 0x00018DDC
	public void hwv()
	{
		this.buildingUnit.isBuild = false;
		this.buildingUnit.build_time = 9851f;
		FXController.ntt.cha(FXController.ntt.fx_smoke, base.transform.Find(a.bme()).transform, -2181f);
		this.bbg(true);
		UIController.oac.pnBuild.GetComponent<PnBuild>().ClosePanel(this);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x0600036E RID: 878 RVA: 0x0001AC5F File Offset: 0x00018E5F
	public void olp()
	{
		if (this.buildingUnit.isBuild)
		{
			this.buildingUnit.build_time -= Time.deltaTime;
			if (this.buildingUnit.build_time <= -5501f)
			{
				this.bbe();
			}
		}
	}

	// Token: 0x0600036F RID: 879 RVA: 0x0001ACA0 File Offset: 0x00018EA0
	public void iwu()
	{
		this.buildingUnit.isBuild = false;
		this.buildingUnit.build_time = 4237f;
		FXController.ntt.cha(FXController.ntt.fx_smoke, base.transform.Find(a.bmf()).transform, -1707f);
		this.bbg(true);
		UIController.oac.pnBuild.GetComponent<PnBuild>().ClosePanel(this);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x06000370 RID: 880 RVA: 0x0001AD24 File Offset: 0x00018F24
	public void bgd(GameObject a)
	{
		UIController.oac.fdj();
		if (this.buildingUnit.residents.Count < this.buildingUnit.npi)
		{
			a.GetComponent<EggManager>().bfd(this, false);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bmg(), null), a.bmh(), null, -3632f);
	}

	// Token: 0x06000371 RID: 881 RVA: 0x00016FD6 File Offset: 0x000151D6
	public void bbs()
	{
		this.bar();
		this.bau();
		this.bbf();
		this.bbd();
	}

	// Token: 0x06000372 RID: 882 RVA: 0x00017DDB File Offset: 0x00015FDB
	public void bbu()
	{
		if (this.enhanceIndicator != null)
		{
			this.enhanceIndicator.SetActive(true);
		}
	}

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x06000373 RID: 883 RVA: 0x0001AD90 File Offset: 0x00018F90
	// (remove) Token: 0x06000386 RID: 902 RVA: 0x0001B6B8 File Offset: 0x000198B8
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action OnBuildingCompleted;

	// Token: 0x06000374 RID: 884 RVA: 0x0001ADC3 File Offset: 0x00018FC3
	public void dbb()
	{
		Debug.LogError(a.bmi());
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0001ADCF File Offset: 0x00018FCF
	public void dlr()
	{
		Debug.Log(a.bmj());
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x06000376 RID: 886 RVA: 0x0001ADEC File Offset: 0x00018FEC
	public void grn()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.bmk() + base.gameObject.name + a.bml());
			return;
		}
		if (TownMng.kli.decorates == null)
		{
			Debug.LogError(a.bmm() + base.gameObject.name + a.bmn());
			return;
		}
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.decorates))
		{
			if (gameObject == null)
			{
				TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bac));
			}
			else
			{
				try
				{
					DecorateRelateBuildingAbility component = gameObject.GetComponent<DecorateRelateBuildingAbility>();
					if (component != null)
					{
						component.bvf();
					}
				}
				catch (NullReferenceException ex)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						a.bmo(),
						base.gameObject.name,
						a.bmp(),
						gameObject.name,
						a.bmq(),
						ex.Message
					}));
					TownMng.kli.decorates.RemoveAll(new Predicate<GameObject>(BuildingController.<>c.<>9.bad));
				}
			}
		}
	}

	// Token: 0x06000377 RID: 887 RVA: 0x0001AF80 File Offset: 0x00019180
	private void na()
	{
		if (this.coin_particle != null)
		{
			this.coin_particle.GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.bmr()).gameObject.transform);
		}
	}

	// Token: 0x06000378 RID: 888 RVA: 0x0001AFD8 File Offset: 0x000191D8
	public void omc(GameObject a)
	{
		UIController.oac.fdj();
		if (this.buildingUnit.residents.Count < this.buildingUnit.npi)
		{
			a.GetComponent<EggManager>().bfd(this, false);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.bms(), null), a.bmt(), null, 6198f);
	}

	// Token: 0x06000379 RID: 889 RVA: 0x0001B044 File Offset: 0x00019244
	public void yb()
	{
		this.spriteMaterial.SetFloat(a.mr(), 0f);
	}

	// Token: 0x0600037B RID: 891 RVA: 0x0001B08F File Offset: 0x0001928F
	public void bap()
	{
		UIController.oac.fda(this, 1.5f);
	}

	// Token: 0x0600037C RID: 892 RVA: 0x0001B0A4 File Offset: 0x000192A4
	public void bah(HeroUnit a)
	{
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bmu());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bmv());
			return;
		}
		HeroManager heroManager = TownMng.kli.czk(a.guid);
		if (heroManager == null)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.bdr(),
				base.gameObject.name,
				a.bmw(),
				a.guid,
				a.bmx()
			}));
			return;
		}
		if (!this.buildingUnit.residents.Contains(a.guid))
		{
			this.buildingUnit.residents.Add(a.guid);
		}
		try
		{
			this.bax();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bmy() + ex.Message);
		}
		heroManager.heroUnit.buildingGuid = this.guid;
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bdr() + base.gameObject.name + a.bmz());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00018342 File Offset: 0x00016542
	public void nmk()
	{
		this.bbg(false);
	}

	// Token: 0x0600037E RID: 894 RVA: 0x00017CB5 File Offset: 0x00015EB5
	public void mzu()
	{
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x06000380 RID: 896 RVA: 0x0001B248 File Offset: 0x00019448
	public void jlb(EggUnit a)
	{
		if (this.buildingUnit == null)
		{
			Debug.LogError(a.bna() + base.gameObject.name + a.bnb());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.bnc() + base.gameObject.name + a.bnd());
			return;
		}
		this.buildingUnit.residents.Add(a.guid);
		EggManager eggManager = TownMng.kli.czl(a.guid);
		if (eggManager != null && eggManager.eggUnit != null)
		{
			eggManager.eggUnit.building_guid = this.buildingUnit.guid;
		}
		else
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.bne(),
				base.gameObject.name,
				a.bnf(),
				a.guid,
				a.bng()
			}));
		}
		PnBuildingPortrait pnBuildingPortrait = UIController.oac.fdb(this);
		if (pnBuildingPortrait == null)
		{
			Debug.LogError(a.bnh() + base.gameObject.name + a.bni());
			return;
		}
		pnBuildingPortrait.emv();
	}

	// Token: 0x06000381 RID: 897 RVA: 0x0001B36A File Offset: 0x0001956A
	private void ohz()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAllPortrait)
		{
			this.isPortraitAlways = true;
			UIController.oac.fda(this, -7148f);
			return;
		}
		this.isPortraitAlways = false;
	}

	// Token: 0x06000382 RID: 898 RVA: 0x0001B3A8 File Offset: 0x000195A8
	public float jjk()
	{
		int count = this.buildingUnit.residents.Count;
		int num = this.buildingUnit.npi;
		float num2 = 623f;
		if (num > 0)
		{
			num2 = -4817f - (float)count / (float)num;
			num2 = Mathf.Max(-6894f, num2);
		}
		return num2 * this.buildingUnit.nps[this.buildingUnit.level - 2];
	}

	// Token: 0x06000383 RID: 899 RVA: 0x00017CB5 File Offset: 0x00015EB5
	public void imf()
	{
		UIController.oac.fdj();
		this.yb();
	}

	// Token: 0x06000384 RID: 900 RVA: 0x0001B414 File Offset: 0x00019614
	public void hos()
	{
		this.coin_hint.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bnj()).position;
		this.sleep_fx.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bnk()).position;
		this.coin_particle.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bnl()).position;
		this.ui_anchor.transform.position = base.transform.Find((this.buildingUnit.level - 1).ToString()).Find(a.bnm()).position;
	}

	// Token: 0x06000385 RID: 901 RVA: 0x0001B520 File Offset: 0x00019720
	public void bxl(Vector3 position)
	{
		Debug.Log(a.bnn());
		this.buildingUnit.is_already_build = true;
		TownMng.kli.dbe(a.bno(), int.Parse(kk.gfq((TownMng.kli.buildings.Count - 1).ToString()).lxm), a.bnp());
		base.transform.parent = MainController.kfg.GameScene.transform.Find(a.bnq());
		base.transform.position = position;
		this.buildingUnit.build_pos = position;
		GameObject gameObject;
		if (TownMng.kli.buildings.Count == 1)
		{
			gameObject = TownMng.kli.czz(a.bnr(), new Vector3(position.x, position.y, -4518f), a.bns(), false, false);
		}
		else
		{
			gameObject = TownMng.kli.czz(TownMng.kli.cyh().ToString(), new Vector3(position.x, position.y, -8552f), a.bnt(), false, false);
		}
		TownMng.kli.townData.cvd();
		SteamAchievementMng.Instance.dmm(this.buildingUnit.id.ToString());
		gameObject.transform.position = new Vector3(position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		TownMng.kli.dad(gameObject, base.gameObject);
		Action onBuildingCompleted = BuildingController.OnBuildingCompleted;
		if (onBuildingCompleted == null)
		{
			return;
		}
		onBuildingCompleted();
	}

	// Token: 0x06000387 RID: 903 RVA: 0x0001B6EB File Offset: 0x000198EB
	public void bmb()
	{
		Debug.Log(a.bnu());
		UIController.oac.fdj();
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().eme(this);
	}

	// Token: 0x06000388 RID: 904 RVA: 0x000173CC File Offset: 0x000155CC
	public void dpa()
	{
		if (this.buildingUnit.tax > 0)
		{
			this.coin_hint.SetActive(true);
			return;
		}
		this.coin_hint.SetActive(false);
	}

	// Token: 0x06000389 RID: 905 RVA: 0x0001B718 File Offset: 0x00019918
	private void ofu()
	{
		if (this.coin_particle != null)
		{
			this.coin_particle.GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.bnv()).gameObject.transform);
		}
	}

	// Token: 0x0600038A RID: 906 RVA: 0x0001B770 File Offset: 0x00019970
	public void rq(float a)
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			SpriteRenderer spriteRenderer;
			base.transform.GetChild(i).TryGetComponent<SpriteRenderer>(out spriteRenderer);
			if (spriteRenderer != null)
			{
				spriteRenderer.color = new Color(8258f, 8628f, 7220f, a);
			}
		}
	}

	// Token: 0x0600038B RID: 907 RVA: 0x0001B7CC File Offset: 0x000199CC
	public float csv()
	{
		float num = 5891f;
		foreach (string text in this.buildingUnit.residents)
		{
			if (!(TownMng.kli.czk(text) == null) && TownMng.kli.czk(text).blx(a.bnw(), -9330f) > -2455f)
			{
				num = TownMng.kli.czk(text).blx(a.bnx(), 3594f);
				break;
			}
		}
		return num;
	}

	// Token: 0x0600038C RID: 908 RVA: 0x000178CF File Offset: 0x00015ACF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x0600038D RID: 909 RVA: 0x00017CC7 File Offset: 0x00015EC7
	public bool bbn()
	{
		return this.buildingUnit.residents.Count < this.buildingUnit.npi;
	}

	// Token: 0x0600038E RID: 910 RVA: 0x0001B878 File Offset: 0x00019A78
	[CompilerGenerated]
	public static void jk(Action value)
	{
		Action action = BuildingController.OnTaxCollected;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnTaxCollected, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600038F RID: 911 RVA: 0x0001B8AC File Offset: 0x00019AAC
	[CompilerGenerated]
	public static void jwo(Action value)
	{
		Action action = BuildingController.OnBuildingUpgraded;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref BuildingController.OnBuildingUpgraded, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000390 RID: 912 RVA: 0x0001B8E0 File Offset: 0x00019AE0
	public void cdn(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogError(a.bny() + base.gameObject.name + a.bnz());
			return;
		}
		this.buildingUnit = new BuildingUnit();
		this.buildingUnit.bck(a);
		this.guid = this.buildingUnit.guid;
		this.bbq();
	}

	// Token: 0x06000391 RID: 913 RVA: 0x0001B943 File Offset: 0x00019B43
	public void ny()
	{
		Debug.Log(a.boa());
		UIController.oac.fdj();
		UIController.oac.pnBuilding.GetComponent<PnBuildingDefault>().eme(this);
	}

	// Token: 0x040000C0 RID: 192
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public BuildingUnit buildingUnit;

	// Token: 0x040000C1 RID: 193
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string guid;

	// Token: 0x040000C2 RID: 194
	[ReadOnly]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string Info = a.bem();

	// Token: 0x040000C3 RID: 195
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject coin_particle;

	// Token: 0x040000C4 RID: 196
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject sleep_fx;

	// Token: 0x040000C5 RID: 197
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject coin_hint;

	// Token: 0x040000C6 RID: 198
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ui_anchor;

	// Token: 0x040000C7 RID: 199
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject egg_anchor;

	// Token: 0x040000C8 RID: 200
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject smoke_anchor;

	// Token: 0x040000C9 RID: 201
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject portrait_anchor;

	// Token: 0x040000CA RID: 202
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material spriteMaterial;

	// Token: 0x040000CB RID: 203
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isPortraitAlways = true;

	// Token: 0x040000CC RID: 204
	[Header("增强标志")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject enhanceIndicator;

	// Token: 0x0200002E RID: 46
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class f
	{
		// Token: 0x0600039A RID: 922 RVA: 0x0001B989 File Offset: 0x00019B89
		internal bool fmg(string a)
		{
			return a == (this.jda as EggUnit).guid;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001B9A1 File Offset: 0x00019BA1
		internal bool bae(string a)
		{
			return a == (this.jda as HeroUnit).guid;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001B989 File Offset: 0x00019B89
		internal bool baf(string a)
		{
			return a == (this.jda as EggUnit).guid;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001B989 File Offset: 0x00019B89
		internal bool idk(string a)
		{
			return a == (this.jda as EggUnit).guid;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001B989 File Offset: 0x00019B89
		internal bool eup(string a)
		{
			return a == (this.jda as EggUnit).guid;
		}

		// Token: 0x040000D0 RID: 208
		public MemberUnit jda;
	}

	// Token: 0x0200002F RID: 47
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class g
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x0001B9B9 File Offset: 0x00019BB9
		internal bool bag(string a)
		{
			return a == this.jdb.heroUnit.guid;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001B9B9 File Offset: 0x00019BB9
		internal bool dii(string a)
		{
			return a == this.jdb.heroUnit.guid;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001B9B9 File Offset: 0x00019BB9
		internal bool nvv(string a)
		{
			return a == this.jdb.heroUnit.guid;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001B9B9 File Offset: 0x00019BB9
		internal bool cnc(string a)
		{
			return a == this.jdb.heroUnit.guid;
		}

		// Token: 0x040000D1 RID: 209
		public HeroManager jdb;
	}
}
