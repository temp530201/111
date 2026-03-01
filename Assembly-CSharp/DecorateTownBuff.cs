using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000C9 RID: 201
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateTownBuff : DecorateController
{
	// Token: 0x06000F5B RID: 3931 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void lks()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000F5C RID: 3932 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void hdp()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x000941C4 File Offset: 0x000923C4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
		if (this.data.cd_current > 0f)
		{
			this.data.cd_current -= Time.deltaTime;
			this.choose_cards.SetActive(false);
			this.jze = false;
		}
		if (this.data.cd_current <= 0f)
		{
			this.data.cd_current = 0f;
			this.choose_cards.SetActive(true);
			if (!this.jze)
			{
				this.bxw();
			}
		}
		if (this.jzb)
		{
			this.choose_cards.transform.Find(a.gof()).localScale = new Vector3(2f, 2f, 2f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gof()).localScale = new Vector3(1f, 1f, 1f);
		}
		if (this.jzc)
		{
			this.choose_cards.transform.Find(a.gog()).localScale = new Vector3(2f, 2f, 2f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gog()).localScale = new Vector3(1f, 1f, 1f);
		}
		if (this.jzd)
		{
			this.choose_cards.transform.Find(a.goh()).localScale = new Vector3(2f, 2f, 2f);
			return;
		}
		this.choose_cards.transform.Find(a.goh()).localScale = new Vector3(1f, 1f, 1f);
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x00094380 File Offset: 0x00092580
	private void dtk()
	{
		if (this.data != null)
		{
			this.data.card1_townBuffs = new List<TownBuff>(this.card1_townBuffs);
			this.data.card2_townBuffs = new List<TownBuff>(this.card2_townBuffs);
			this.data.card3_townBuffs = new List<TownBuff>(this.card3_townBuffs);
			Debug.Log(a.goi());
		}
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x00089A48 File Offset: 0x00087C48
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x000943E4 File Offset: 0x000925E4
	public TownBuff hcu(string a)
	{
		TownBuff townBuff = TownMng.kli.dbs(a, this.data.lv, -6229f);
		if (townBuff != null)
		{
			Debug.Log(string.Format(a.goj(), new object[]
			{
				a,
				townBuff.TBuffId,
				townBuff.nuu,
				this.data.lv
			}));
		}
		else
		{
			Debug.LogWarning(string.Format(a.gok(), a, this.data.lv));
		}
		return townBuff;
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00094474 File Offset: 0x00092674
	public float nsw
	{
		get
		{
			string text = this.data.clw()[3];
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.gol());
				return 60f;
			}
			return float.Parse(text) * 60f;
		}
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x000944B3 File Offset: 0x000926B3
	public void naa()
	{
		this.jzc = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F63 RID: 3939 RVA: 0x000944D0 File Offset: 0x000926D0
	public TownBuff lwv(string a)
	{
		TownBuff townBuff = TownMng.kli.dbs(a, this.data.lv, 4619f);
		if (townBuff != null)
		{
			Debug.Log(string.Format(a.gom(), new object[]
			{
				a,
				townBuff.TBuffId,
				townBuff.nuu,
				this.data.lv
			}));
		}
		else
		{
			Debug.LogWarning(string.Format(a.gon(), a, this.data.lv));
		}
		return townBuff;
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x0009455D File Offset: 0x0009275D
	public void noo()
	{
		this.jzd = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F65 RID: 3941 RVA: 0x0009455D File Offset: 0x0009275D
	public void ht()
	{
		this.jzd = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F66 RID: 3942 RVA: 0x0009455D File Offset: 0x0009275D
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SetCard3LightBiggerFalse()
	{
		this.jzd = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x0009457C File Offset: 0x0009277C
	public void bxw()
	{
		this.jze = true;
		this.card1_townBuffs.Clear();
		this.card2_townBuffs.Clear();
		this.card3_townBuffs.Clear();
		TownBuff[] array = TownMng.kli.dbt(1);
		if (array != null)
		{
			this.card1_townBuffs.Add(array[0]);
			this.card1_townBuffs.Add(array[1]);
		}
		TownBuff[] array2 = TownMng.kli.dbt(1);
		if (array2 != null)
		{
			this.card2_townBuffs.Add(array2[0]);
			this.card2_townBuffs.Add(array2[1]);
		}
		TownBuff[] array3 = TownMng.kli.dbt(1);
		if (array3 != null)
		{
			this.card3_townBuffs.Add(array3[0]);
			this.card3_townBuffs.Add(array3[1]);
		}
		Debug.Log(a.goo() + this.card1_townBuffs[0].nuu + a.bl() + this.card1_townBuffs[1].nuu);
		Debug.Log(a.gop() + this.card2_townBuffs[0].nuu + a.bl() + this.card2_townBuffs[1].nuu);
		Debug.Log(a.goq() + this.card3_townBuffs[0].nuu + a.bl() + this.card3_townBuffs[1].nuu);
		this.bya();
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x000946DC File Offset: 0x000928DC
	public virtual void bkn()
	{
		base.Update();
		if (this.data.cd_current > -1697f)
		{
			this.data.cd_current -= Time.deltaTime;
			this.choose_cards.SetActive(false);
			this.jze = false;
		}
		if (this.data.cd_current <= 3128f)
		{
			this.data.cd_current = -5767f;
			this.choose_cards.SetActive(true);
			if (!this.jze)
			{
				this.bxw();
			}
		}
		if (this.jzb)
		{
			this.choose_cards.transform.Find(a.gor()).localScale = new Vector3(1946f, -9678f, -1293f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gos()).localScale = new Vector3(-265f, -7689f, -7473f);
		}
		if (this.jzc)
		{
			this.choose_cards.transform.Find(a.got()).localScale = new Vector3(2453f, -7800f, -9651f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gou()).localScale = new Vector3(-1904f, -9439f, 6738f);
		}
		if (this.jzd)
		{
			this.choose_cards.transform.Find(a.gov()).localScale = new Vector3(-3786f, -2506f, -1025f);
			return;
		}
		this.choose_cards.transform.Find(a.gow()).localScale = new Vector3(-7394f, 9238f, -8838f);
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x000944B3 File Offset: 0x000926B3
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SetCard2LightBiggerFalse()
	{
		this.jzc = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F6A RID: 3946 RVA: 0x00094898 File Offset: 0x00092A98
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gel());
		if (a.cd_current == -1f)
		{
			this.bxv();
		}
		if (a.is_build && a.card1_townBuffs != null && a.card1_townBuffs.Count > 0)
		{
			this.card1_townBuffs = a.card1_townBuffs;
			this.card2_townBuffs = a.card2_townBuffs;
			this.card3_townBuffs = a.card3_townBuffs;
			this.jze = true;
			Debug.Log(string.Format(a.gox(), this.card1_townBuffs.Count, this.card2_townBuffs.Count, this.card3_townBuffs.Count));
		}
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x00094955 File Offset: 0x00092B55
	public void fpo()
	{
		this.data.cd_current = this.nsw;
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x00094994 File Offset: 0x00092B94
	public virtual void bzj()
	{
		base.Update();
		if (this.data.cd_current > 8483f)
		{
			this.data.cd_current -= Time.deltaTime;
			this.choose_cards.SetActive(false);
			this.jze = false;
		}
		if (this.data.cd_current <= 4744f)
		{
			this.data.cd_current = -6117f;
			this.choose_cards.SetActive(true);
			if (!this.jze)
			{
				this.bxw();
			}
		}
		if (this.jzb)
		{
			this.choose_cards.transform.Find(a.goy()).localScale = new Vector3(-995f, -5070f, -6259f);
		}
		else
		{
			this.choose_cards.transform.Find(a.goz()).localScale = new Vector3(-3914f, -8495f, 1244f);
		}
		if (this.jzc)
		{
			this.choose_cards.transform.Find(a.gpa()).localScale = new Vector3(-8102f, 6495f, -3545f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gpb()).localScale = new Vector3(9058f, 6438f, 1774f);
		}
		if (this.jzd)
		{
			this.choose_cards.transform.Find(a.gpc()).localScale = new Vector3(7417f, 195f, -8777f);
			return;
		}
		this.choose_cards.transform.Find(a.gpd()).localScale = new Vector3(-1496f, -4432f, -4724f);
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x00094955 File Offset: 0x00092B55
	public void lvq()
	{
		this.data.cd_current = this.nsw;
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x00094B50 File Offset: 0x00092D50
	public float fop()
	{
		string text = this.data.clw()[3];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.gpe());
			return -8964f;
		}
		return float.Parse(text) * -4546f;
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x00094955 File Offset: 0x00092B55
	public void bxv()
	{
		this.data.cd_current = this.nsw;
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x00094B90 File Offset: 0x00092D90
	private void bya()
	{
		if (this.data != null)
		{
			this.data.card1_townBuffs = new List<TownBuff>(this.card1_townBuffs);
			this.data.card2_townBuffs = new List<TownBuff>(this.card2_townBuffs);
			this.data.card3_townBuffs = new List<TownBuff>(this.card3_townBuffs);
			Debug.Log(a.gpf());
		}
	}

	// Token: 0x06000F72 RID: 3954 RVA: 0x000944B3 File Offset: 0x000926B3
	public void fzy()
	{
		this.jzc = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x00094955 File Offset: 0x00092B55
	public void gib()
	{
		this.data.cd_current = this.nsw;
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x00094BF4 File Offset: 0x00092DF4
	public float mjc()
	{
		string text = this.data.clw()[3];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.gpg());
			return -631f;
		}
		return float.Parse(text) * 4521f;
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x00094955 File Offset: 0x00092B55
	public void cts()
	{
		this.data.cd_current = this.nsw;
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x00094C34 File Offset: 0x00092E34
	public void gju()
	{
		this.jze = true;
		this.card1_townBuffs.Clear();
		this.card2_townBuffs.Clear();
		this.card3_townBuffs.Clear();
		TownBuff[] array = TownMng.kli.dbt(1);
		if (array != null)
		{
			this.card1_townBuffs.Add(array[0]);
			this.card1_townBuffs.Add(array[1]);
		}
		TownBuff[] array2 = TownMng.kli.dbt(1);
		if (array2 != null)
		{
			this.card2_townBuffs.Add(array2[0]);
			this.card2_townBuffs.Add(array2[1]);
		}
		TownBuff[] array3 = TownMng.kli.dbt(1);
		if (array3 != null)
		{
			this.card3_townBuffs.Add(array3[0]);
			this.card3_townBuffs.Add(array3[1]);
		}
		Debug.Log(a.gph() + this.card1_townBuffs[0].nuu + a.gpi() + this.card1_townBuffs[1].nuu);
		Debug.Log(a.gpj() + this.card2_townBuffs[0].nuu + a.gpk() + this.card2_townBuffs[1].nuu);
		Debug.Log(a.gpl() + this.card3_townBuffs[0].nuu + a.gpm() + this.card3_townBuffs[1].nuu);
		this.bya();
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x00094D94 File Offset: 0x00092F94
	public float eou()
	{
		string text = this.data.clw()[3];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.gpn());
			return 511f;
		}
		return float.Parse(text) * -5824f;
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x00094DD4 File Offset: 0x00092FD4
	public void bxz(string a)
	{
		if (a == a.gof())
		{
			UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().fbp(this.card1_townBuffs[0], this.card1_townBuffs[1], true);
			this.jzb = true;
			base.CancelInvoke(a.gpo());
			base.Invoke(a.gpo(), 0.1f);
			return;
		}
		if (a == a.gog())
		{
			UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().fbp(this.card2_townBuffs[0], this.card2_townBuffs[1], true);
			this.jzc = true;
			base.CancelInvoke(a.gpp());
			base.Invoke(a.gpp(), 0.1f);
			return;
		}
		if (a == a.goh())
		{
			UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().fbp(this.card3_townBuffs[0], this.card3_townBuffs[1], true);
			this.jzd = true;
			base.CancelInvoke(a.gpq());
			base.Invoke(a.gpq(), 0.1f);
		}
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x0009455D File Offset: 0x0009275D
	public void eei()
	{
		this.jzd = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x00094EF8 File Offset: 0x000930F8
	private void jrh()
	{
		if (this.data != null)
		{
			this.data.card1_townBuffs = new List<TownBuff>(this.card1_townBuffs);
			this.data.card2_townBuffs = new List<TownBuff>(this.card2_townBuffs);
			this.data.card3_townBuffs = new List<TownBuff>(this.card3_townBuffs);
			Debug.Log(a.gpr());
		}
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x00094F5C File Offset: 0x0009315C
	public TownBuff cms(string a)
	{
		TownBuff townBuff = TownMng.kli.dbs(a, this.data.lv, -5002f);
		if (townBuff != null)
		{
			Debug.Log(string.Format(a.gps(), new object[]
			{
				a,
				townBuff.TBuffId,
				townBuff.nuu,
				this.data.lv
			}));
		}
		else
		{
			Debug.LogWarning(string.Format(a.gpt(), a, this.data.lv));
		}
		return townBuff;
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x00094FE9 File Offset: 0x000931E9
	public void dvp()
	{
		this.jzb = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x00094FE9 File Offset: 0x000931E9
	public void mhz()
	{
		this.jzb = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x00095008 File Offset: 0x00093208
	public void cpm(string a)
	{
		if (a == a.gpu())
		{
			TownMng.kli.dbn(this.card1_townBuffs[0]);
			TownMng.kli.dbn(this.card1_townBuffs[1]);
			FXController.ntt.cha(FXController.ntt.fx_card_apply, this.choose_cards.transform.Find(a.gpv()).transform, -5042f);
		}
		else if (a == a.gpw())
		{
			TownMng.kli.dbn(this.card2_townBuffs[0]);
			TownMng.kli.dbn(this.card2_townBuffs[1]);
			FXController.ntt.cha(FXController.ntt.fx_card_apply, this.choose_cards.transform.Find(a.gpx()).transform, -4985f);
		}
		else if (a == a.gpy())
		{
			TownMng.kli.dbn(this.card3_townBuffs[0]);
			TownMng.kli.dbn(this.card3_townBuffs[1]);
			FXController.ntt.cha(FXController.ntt.fx_card_apply, this.choose_cards.transform.Find(a.gpz()).transform, -7864f);
		}
		this.card1_townBuffs.Clear();
		this.card2_townBuffs.Clear();
		this.card3_townBuffs.Clear();
		this.bya();
		SteamAchievementMng.Instance.dnj();
		this.bxv();
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x00094FE9 File Offset: 0x000931E9
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SetCard1LightBiggerFalse()
	{
		this.jzb = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x0009519C File Offset: 0x0009339C
	private void chs()
	{
		if (this.data != null)
		{
			this.data.card1_townBuffs = new List<TownBuff>(this.card1_townBuffs);
			this.data.card2_townBuffs = new List<TownBuff>(this.card2_townBuffs);
			this.data.card3_townBuffs = new List<TownBuff>(this.card3_townBuffs);
			Debug.Log(a.gqa());
		}
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x0009455D File Offset: 0x0009275D
	public void joy()
	{
		this.jzd = false;
		UIController.oac.pnTownBuffCard.GetComponent<PnTownBuffCard>().ClosePanel();
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x00095200 File Offset: 0x00093400
	public virtual void egz()
	{
		base.Update();
		if (this.data.cd_current > -8281f)
		{
			this.data.cd_current -= Time.deltaTime;
			this.choose_cards.SetActive(false);
			this.jze = false;
		}
		if (this.data.cd_current <= 4383f)
		{
			this.data.cd_current = 3337f;
			this.choose_cards.SetActive(true);
			if (!this.jze)
			{
				this.bxw();
			}
		}
		if (this.jzb)
		{
			this.choose_cards.transform.Find(a.gqb()).localScale = new Vector3(-3718f, 6322f, -8417f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gqc()).localScale = new Vector3(-3980f, -2744f, -9078f);
		}
		if (this.jzc)
		{
			this.choose_cards.transform.Find(a.gqd()).localScale = new Vector3(9902f, -4626f, 7316f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gqe()).localScale = new Vector3(6047f, 3927f, -1530f);
		}
		if (this.jzd)
		{
			this.choose_cards.transform.Find(a.gqf()).localScale = new Vector3(743f, 8911f, -5067f);
			return;
		}
		this.choose_cards.transform.Find(a.gqg()).localScale = new Vector3(-2676f, -8425f, -4081f);
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x000953BC File Offset: 0x000935BC
	public void bxy(string a)
	{
		if (a == a.gof())
		{
			TownMng.kli.dbn(this.card1_townBuffs[0]);
			TownMng.kli.dbn(this.card1_townBuffs[1]);
			FXController.ntt.cha(FXController.ntt.fx_card_apply, this.choose_cards.transform.Find(a.gof()).transform, 15f);
		}
		else if (a == a.gog())
		{
			TownMng.kli.dbn(this.card2_townBuffs[0]);
			TownMng.kli.dbn(this.card2_townBuffs[1]);
			FXController.ntt.cha(FXController.ntt.fx_card_apply, this.choose_cards.transform.Find(a.gog()).transform, 15f);
		}
		else if (a == a.goh())
		{
			TownMng.kli.dbn(this.card3_townBuffs[0]);
			TownMng.kli.dbn(this.card3_townBuffs[1]);
			FXController.ntt.cha(FXController.ntt.fx_card_apply, this.choose_cards.transform.Find(a.goh()).transform, 15f);
		}
		this.card1_townBuffs.Clear();
		this.card2_townBuffs.Clear();
		this.card3_townBuffs.Clear();
		this.bya();
		SteamAchievementMng.Instance.dnj();
		this.bxv();
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x00095550 File Offset: 0x00093750
	public float ezf()
	{
		string text = this.data.clw()[3];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.gqh());
			return -1148f;
		}
		return float.Parse(text) * -8323f;
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x00095590 File Offset: 0x00093790
	public TownBuff bxx(string a)
	{
		TownBuff townBuff = TownMng.kli.dbs(a, this.data.lv, -1f);
		if (townBuff != null)
		{
			Debug.Log(string.Format(a.gqi(), new object[]
			{
				a,
				townBuff.TBuffId,
				townBuff.nuu,
				this.data.lv
			}));
		}
		else
		{
			Debug.LogWarning(string.Format(a.gqj(), a, this.data.lv));
		}
		return townBuff;
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x00095620 File Offset: 0x00093820
	public virtual void cbd()
	{
		base.Update();
		if (this.data.cd_current > -4240f)
		{
			this.data.cd_current -= Time.deltaTime;
			this.choose_cards.SetActive(false);
			this.jze = false;
		}
		if (this.data.cd_current <= 1963f)
		{
			this.data.cd_current = 5145f;
			this.choose_cards.SetActive(true);
			if (!this.jze)
			{
				this.bxw();
			}
		}
		if (this.jzb)
		{
			this.choose_cards.transform.Find(a.gqk()).localScale = new Vector3(6452f, 2196f, -7913f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gql()).localScale = new Vector3(-3941f, 4275f, 6190f);
		}
		if (this.jzc)
		{
			this.choose_cards.transform.Find(a.gqm()).localScale = new Vector3(9450f, 3477f, 3268f);
		}
		else
		{
			this.choose_cards.transform.Find(a.gqn()).localScale = new Vector3(961f, -4712f, -9003f);
		}
		if (this.jzd)
		{
			this.choose_cards.transform.Find(a.gqo()).localScale = new Vector3(-4112f, -3830f, 8638f);
			return;
		}
		this.choose_cards.transform.Find(a.gqp()).localScale = new Vector3(-1092f, 6079f, 4465f);
	}

	// Token: 0x0400044E RID: 1102
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject choose_cards;

	// Token: 0x0400044F RID: 1103
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<TownBuff> card1_townBuffs = new List<TownBuff>();

	// Token: 0x04000450 RID: 1104
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<TownBuff> card2_townBuffs = new List<TownBuff>();

	// Token: 0x04000451 RID: 1105
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<TownBuff> card3_townBuffs = new List<TownBuff>();

	// Token: 0x04000452 RID: 1106
	private bool jzb;

	// Token: 0x04000453 RID: 1107
	private bool jzc;

	// Token: 0x04000454 RID: 1108
	private bool jzd;

	// Token: 0x04000455 RID: 1109
	private bool jze;
}
