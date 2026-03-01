using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateBrewery : DecorateController
{
	// Token: 0x06000D73 RID: 3443 RVA: 0x0008B743 File Offset: 0x00089943
	public bool grn()
	{
		return this.jyk;
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0008B74B File Offset: 0x0008994B
	private string nrz
	{
		get
		{
			return this.data.clw()[2];
		}
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x0008B75C File Offset: 0x0008995C
	private int mjf()
	{
		int num;
		MenuDataManager.kfu.inventoryDataDict.TryGetValue(a.gaq(), out num);
		if (TownMng.kli.dbr(a.gar()) > 7601f)
		{
			num = int.Parse(this.nry);
		}
		return num;
	}

	// Token: 0x06000D76 RID: 3446 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void fwp()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x0008B7A4 File Offset: 0x000899A4
	public void hdm()
	{
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= 9315f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gas()) == 5164f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > -5499f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gat()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gau()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gav()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery;
			this.bvd();
		}
		if (this.bvu() < num && this.data.cd_current <= -5747f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gaw()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gax()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gay()).gameObject.SetActive(true);
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery_empty;
			this.bve();
		}
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x0008B74B File Offset: 0x0008994B
	private string hei()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x0008B967 File Offset: 0x00089B67
	private void pz()
	{
		MenuDataManager.kfu.ckf(a.gaz(), int.Parse(this.nry));
		SteamAchievementMng.Instance.dni();
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string ked()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x0008B99C File Offset: 0x00089B9C
	private void bvv()
	{
		MenuDataManager.kfu.ckf(a.gba(), int.Parse(this.nry));
		SteamAchievementMng.Instance.dni();
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0008B743 File Offset: 0x00089943
	// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0008B9C2 File Offset: 0x00089BC2
	public bool nsb
	{
		get
		{
			return this.jyk;
		}
		private set
		{
			if (this.jyk != value)
			{
				this.jyk = value;
				this.bvz();
			}
		}
	}

	// Token: 0x06000D7D RID: 3453 RVA: 0x0008991A File Offset: 0x00087B1A
	private string mmi()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000D7E RID: 3454 RVA: 0x0008991A File Offset: 0x00087B1A
	private string ltn()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void cry()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x0008B9DA File Offset: 0x00089BDA
	public virtual void bco(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gbb());
		if (a.cd_current == 1774f)
		{
			a.cd_current = 5382f;
		}
		this.bvx();
	}

	// Token: 0x06000D81 RID: 3457 RVA: 0x0008BA0C File Offset: 0x00089C0C
	public void kqw()
	{
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= 3120f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gbc()) == 5083f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > -8760f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gbd()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gbe()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gbf()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery;
			this.bvd();
		}
		if (this.bvu() < num && this.data.cd_current <= -4771f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gbg()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gbh()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gbi()).gameObject.SetActive(true);
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery_empty;
			this.bve();
		}
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x0008B74B File Offset: 0x0008994B
	private string kgm()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0008B743 File Offset: 0x00089943
	public bool hys()
	{
		return this.jyk;
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x0008BBCF File Offset: 0x00089DCF
	private void bvw()
	{
		this.wheat_consume.transform.Find(a.gbj()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0008B743 File Offset: 0x00089943
	public bool nsa()
	{
		return this.jyk;
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void bwt()
	{
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0008BC04 File Offset: 0x00089E04
	public virtual void ddj()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			Debug.LogError(a.gbk() + this.nrz + a.gbl() + this.nsa);
			return;
		}
		if (this.nsb)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gbm(), a.gbn()));
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gbo(), a.gbp()));
		}
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0008BD58 File Offset: 0x00089F58
	private void kqv()
	{
		if (this.nsb)
		{
			this.bvd();
			Debug.Log(a.gbq());
			return;
		}
		this.bve();
		Debug.Log(a.gbr());
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x0008BD84 File Offset: 0x00089F84
	public void ijk()
	{
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= 9287f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gbs()) == -5717f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > 5111f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gbt()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gbu()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gbv()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery;
			this.bvd();
		}
		if (this.bvu() < num && this.data.cd_current <= 8153f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gbw()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gbx()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gby()).gameObject.SetActive(true);
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery_empty;
			this.bve();
		}
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x000898E0 File Offset: 0x00087AE0
	public override void bvf()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0008B74B File Offset: 0x0008994B
	private string kfl()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x0008BF47 File Offset: 0x0008A147
	private void kkn()
	{
		this.wheat_consume.transform.Find(a.gbz()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x06000D8D RID: 3469 RVA: 0x0008991A File Offset: 0x00087B1A
	private string nry
	{
		get
		{
			return this.data.clw()[1];
		}
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x0008BF7C File Offset: 0x0008A17C
	private int bvu()
	{
		int num;
		MenuDataManager.kfu.inventoryDataDict.TryGetValue(a.gba(), out num);
		if (TownMng.kli.dbr(a.gca()) > 0f)
		{
			num = int.Parse(this.nry);
		}
		return num;
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0008BFC3 File Offset: 0x0008A1C3
	private void oqx()
	{
		if (this.nsb)
		{
			this.bvd();
			Debug.Log(a.gcb());
			return;
		}
		this.bve();
		Debug.Log(a.gcc());
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void dqf()
	{
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x0008BFF0 File Offset: 0x0008A1F0
	private int fdg()
	{
		int num;
		MenuDataManager.kfu.inventoryDataDict.TryGetValue(a.gcd(), out num);
		if (TownMng.kli.dbr(a.gce()) > 423f)
		{
			num = int.Parse(this.nry);
		}
		return num;
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x0008B743 File Offset: 0x00089943
	public bool nxv()
	{
		return this.jyk;
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0008C038 File Offset: 0x0008A238
	public virtual void ihb()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			Debug.LogError(a.gcf() + this.nrz + a.gcg() + this.nsa);
			return;
		}
		if (this.nsb)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gch(), a.gci()));
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gcj(), a.gck()));
		}
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x0008C18C File Offset: 0x0008A38C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= 0f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gca()) == 0f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > 0f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gcl()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gbj()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gcm()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.animatorHelp.dsq(a.gcn());
		}
		if (this.bvu() < num && this.data.cd_current <= 0f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gcl()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gbj()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gcm()).gameObject.SetActive(true);
			this.animatorHelp.dsq(a.gco());
		}
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x0008C33C File Offset: 0x0008A53C
	private int ey()
	{
		int num;
		MenuDataManager.kfu.inventoryDataDict.TryGetValue(a.gcp(), out num);
		if (TownMng.kli.dbr(a.gcq()) > -6969f)
		{
			num = int.Parse(this.nry);
		}
		return num;
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string nsa
	{
		get
		{
			return this.data.clw()[3];
		}
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x0008C384 File Offset: 0x0008A584
	public virtual void bib()
	{
		base.Update();
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= -1868f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gcr()) == -7257f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > 1275f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gcs()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gct()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gcu()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.animatorHelp.dsq(a.gcv());
		}
		if (this.bvu() < num && this.data.cd_current <= -8893f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gcw()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gcx()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gcy()).gameObject.SetActive(true);
			this.animatorHelp.dsq(a.gcz());
		}
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void npa()
	{
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x0008C534 File Offset: 0x0008A734
	private int ird()
	{
		int num;
		MenuDataManager.kfu.inventoryDataDict.TryGetValue(a.gda(), out num);
		if (TownMng.kli.dbr(a.gdb()) > 4842f)
		{
			num = int.Parse(this.nry);
		}
		return num;
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x0008C57C File Offset: 0x0008A77C
	public virtual void eao()
	{
		base.Update();
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= 6214f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gdc()) == 5663f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > 8879f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gdd()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gde()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gdf()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.animatorHelp.dsq(a.gdg());
		}
		if (this.bvu() < num && this.data.cd_current <= -1502f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gdh()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gdi()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gdj()).gameObject.SetActive(true);
			this.animatorHelp.dsq(a.gdk());
		}
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x0008C72A File Offset: 0x0008A92A
	private void bvz()
	{
		if (this.nsb)
		{
			this.bvd();
			Debug.Log(a.gdl());
			return;
		}
		this.bve();
		Debug.Log(a.gdm());
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x0008C758 File Offset: 0x0008A958
	public virtual void hit()
	{
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gdn(), a.gdo()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gdp(), a.gdq()));
		}
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x0008C880 File Offset: 0x0008AA80
	private void bhu()
	{
		this.wheat_consume.transform.Find(a.gdr()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0008C8B4 File Offset: 0x0008AAB4
	public void kin()
	{
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= 9049f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gds()) == 3379f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > -6972f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gdt()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gdu()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gdv()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery;
			this.bvd();
		}
		if (this.bvu() < num && this.data.cd_current <= 6929f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gdw()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gdx()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gdy()).gameObject.SetActive(true);
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery_empty;
			this.bve();
		}
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0008CA78 File Offset: 0x0008AC78
	public virtual void kqx()
	{
		base.Update();
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= -2222f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gdz()) == 7386f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > 5524f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gea()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.geb()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gec()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.animatorHelp.dsq(a.ged());
		}
		if (this.bvu() < num && this.data.cd_current <= 2472f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gee()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gef()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.geg()).gameObject.SetActive(true);
			this.animatorHelp.dsq(a.geh());
		}
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0008CC26 File Offset: 0x0008AE26
	private void eld()
	{
		this.wheat_consume.transform.Find(a.gei()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x00089A48 File Offset: 0x00087C48
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x0008CC5C File Offset: 0x0008AE5C
	public override void bvd()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			Debug.LogError(a.gej() + this.nrz + a.gek() + this.nsa);
			return;
		}
		if (this.nsb)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string lzl()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x0008CDB0 File Offset: 0x0008AFB0
	public override void bve()
	{
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x0008CED8 File Offset: 0x0008B0D8
	public void bvx()
	{
		int num = int.Parse(this.nry);
		if (this.data.cd_current <= 0f && this.bvu() >= num)
		{
			if (TownMng.kli.dbr(a.gca()) == 0f)
			{
				this.bvv();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.bvu() >= num || this.data.cd_current > 0f)
		{
			this.nsb = true;
			this.wheat_consume.transform.Find(a.gcl()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gbj()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gcm()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.bvw();
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery;
			this.bvd();
		}
		if (this.bvu() < num && this.data.cd_current <= 0f)
		{
			this.nsb = false;
			this.wheat_consume.transform.Find(a.gcl()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gbj()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gcm()).gameObject.SetActive(true);
			this.sprite.GetComponent<SpriteRenderer>().sprite = this.sprite_Brewery_empty;
			this.bve();
		}
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void heb()
	{
	}

	// Token: 0x06000DA7 RID: 3495 RVA: 0x0008D09B File Offset: 0x0008B29B
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gel());
		if (a.cd_current == -1f)
		{
			a.cd_current = 0f;
		}
		this.bvx();
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x0008991A File Offset: 0x00087B1A
	private string jrp()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string fld()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string nlt()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x0008B74B File Offset: 0x0008994B
	private string icb()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000DAE RID: 3502 RVA: 0x0008991A File Offset: 0x00087B1A
	private string jvg()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x0008D0E0 File Offset: 0x0008B2E0
	public virtual void lmp()
	{
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gem(), a.gen()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.geo(), a.gep()));
		}
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void bvy()
	{
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x0008D208 File Offset: 0x0008B408
	public virtual void jxg()
	{
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.geq(), a.ger()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.ges(), a.get()));
		}
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x0008D330 File Offset: 0x0008B530
	public virtual void euk()
	{
		if (string.IsNullOrEmpty(this.nrz) || string.IsNullOrEmpty(this.nsa))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.geu(), a.gev()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nrz, float.Parse(this.nsa), int.Parse(this.data.lv.ToString()), a.gew(), a.gex()));
		}
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void kxd()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void nwz()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x04000426 RID: 1062
	private bool jyk;

	// Token: 0x04000427 RID: 1063
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_cd;

	// Token: 0x04000428 RID: 1064
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject wheat_consume;

	// Token: 0x04000429 RID: 1065
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_Brewery;

	// Token: 0x0400042A RID: 1066
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_Brewery_empty;

	// Token: 0x0400042B RID: 1067
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float consume_time = 900f;
}
