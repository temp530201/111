using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200014D RID: 333
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class TownData
{
	// Token: 0x060018FC RID: 6396 RVA: 0x000CFE68 File Offset: 0x000CE068
	public void kaz()
	{
		this.AccumulatedDefenseEggCount++;
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x000CFE78 File Offset: 0x000CE078
	public void nij(string a)
	{
		this.AccumulatedMonsterKilled++;
		this.cuy(a);
	}

	// Token: 0x060018FE RID: 6398 RVA: 0x000CFE8F File Offset: 0x000CE08F
	public void cus(int a)
	{
		if (a > 0)
		{
			this.AccumulatedCoinGet += (long)a;
		}
	}

	// Token: 0x060018FF RID: 6399 RVA: 0x000CFEA4 File Offset: 0x000CE0A4
	public void cvl()
	{
		this.AccumulatedMagicUse++;
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x000CFEB4 File Offset: 0x000CE0B4
	private void ext(Vector3 a)
	{
		string text = a.kxx();
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().bfc(text);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.kxy()));
		gameObject.transform.position = a + new Vector3(9987f, 6205f, -7507f);
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -7781f);
		Debug.Log(a.kxz());
	}

	// Token: 0x06001901 RID: 6401 RVA: 0x000CFE78 File Offset: 0x000CE078
	public void blh(string a)
	{
		this.AccumulatedMonsterKilled++;
		this.cuy(a);
	}

	// Token: 0x06001902 RID: 6402 RVA: 0x000CFF78 File Offset: 0x000CE178
	private void cuy(string a)
	{
		if (this.AccumulatedMonsterIdKilled == null)
		{
			this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdKilled.ContainsKey(a))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdKilled = this.AccumulatedMonsterIdKilled;
			int num = accumulatedMonsterIdKilled[a];
			accumulatedMonsterIdKilled[a] = num + 1;
			return;
		}
		this.AccumulatedMonsterIdKilled[a] = 1;
	}

	// Token: 0x06001903 RID: 6403 RVA: 0x000CFFD0 File Offset: 0x000CE1D0
	public void jjg(string a, int b)
	{
		if (b > 0)
		{
			if (this.AccumulatedItemId == null)
			{
				this.AccumulatedItemId = new SerializableDictionary<string, int>();
			}
			if (this.AccumulatedItemId.ContainsKey(a))
			{
				SerializableDictionary<string, int> accumulatedItemId = this.AccumulatedItemId;
				accumulatedItemId[a] += b;
				return;
			}
			this.AccumulatedItemId[a] = b;
		}
	}

	// Token: 0x06001904 RID: 6404 RVA: 0x000D002C File Offset: 0x000CE22C
	public void jmz(string a, int b)
	{
		if (b > 0)
		{
			if (this.AccumulatedItemId == null)
			{
				this.AccumulatedItemId = new SerializableDictionary<string, int>();
			}
			if (this.AccumulatedItemId.ContainsKey(a))
			{
				SerializableDictionary<string, int> accumulatedItemId = this.AccumulatedItemId;
				accumulatedItemId[a] += b;
				return;
			}
			this.AccumulatedItemId[a] = b;
		}
	}

	// Token: 0x06001905 RID: 6405 RVA: 0x000D0085 File Offset: 0x000CE285
	public void cvj()
	{
		this.egg_hatch_count++;
	}

	// Token: 0x06001906 RID: 6406 RVA: 0x000D0085 File Offset: 0x000CE285
	public void bsu()
	{
		this.egg_hatch_count++;
	}

	// Token: 0x06001907 RID: 6407 RVA: 0x000D0095 File Offset: 0x000CE295
	public void cvb()
	{
		this.AccumulatedRiteCount++;
	}

	// Token: 0x06001908 RID: 6408 RVA: 0x000CFE68 File Offset: 0x000CE068
	public void jvx()
	{
		this.AccumulatedDefenseEggCount++;
	}

	// Token: 0x06001909 RID: 6409 RVA: 0x000D00A8 File Offset: 0x000CE2A8
	public void cvu()
	{
		this.AccumulatedHonorGet = 0;
		this.AccumulatedCoinGet = 0L;
		this.AccumulatedRecruitHeroCount = 0;
		this.AccumulatedMonsterKilled = 0;
		this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		this.AccumulatedBossKilled = 0;
		this.AccumulatedRiteCount = 0;
		this.AccumulatedItemId = new SerializableDictionary<string, int>();
		this.AccumulatedHeroIdSacrifice = new SerializableDictionary<string, int>();
		foreach (lc lc in ld.gpy())
		{
			this.AccumulatedMonsterIdPurchaseCost[lc.mbk] = 0;
			this.AccumulatedMonsterIdKilled[lc.mbk] = 0;
		}
		this.coin_per_min = 0;
		this.hero_gain_count = 0;
		this.gold_hero_gain_count = 0;
		this.ur_hero_gain_count = 0;
		this.lr_hero_gain_count = 0;
		this.sacrifice_hero_count = 0;
		this.hero_dead_count = 0;
		this.egg_hatch_count = 0;
		this.AccumulatedDefenseEggCount = 0;
		this.AccumulatedEvent = 0;
		this.CatchGoblin = 0;
		this.GoblinKilled = 0;
		this.BlessedHeroCount = 0;
		this.BlessRiteCount = 0;
		this.RedQualityCount = 0;
		this.OrangeQualityCount = 0;
		this.AccumulatedSummonHeroCount = 0;
		this.isSSRGuaranteeUsed = false;
		this.isSSSRGuaranteeUsed = false;
		if (this.RareHeroGuaranteeCount == null)
		{
			this.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
	}

	// Token: 0x0600190A RID: 6410 RVA: 0x000D0208 File Offset: 0x000CE408
	public void cvd()
	{
		this.AccumulatedSummonHeroCount++;
	}

	// Token: 0x0600190B RID: 6411 RVA: 0x000D0218 File Offset: 0x000CE418
	public void eqr()
	{
		this.BlessedHeroCount++;
	}

	// Token: 0x0600190C RID: 6412 RVA: 0x000D0228 File Offset: 0x000CE428
	public void hdm()
	{
		this.hero_gain_count++;
		this.cvt();
	}

	// Token: 0x0600190D RID: 6413 RVA: 0x000D023E File Offset: 0x000CE43E
	public void iqu()
	{
		this.gold_hero_gain_count++;
	}

	// Token: 0x0600190E RID: 6414 RVA: 0x000D024E File Offset: 0x000CE44E
	public void cvo()
	{
		this.GoblinKilled++;
	}

	// Token: 0x0600190F RID: 6415 RVA: 0x000D025E File Offset: 0x000CE45E
	public void cvm()
	{
		this.AccumulatedEvent++;
	}

	// Token: 0x06001910 RID: 6416 RVA: 0x000D026E File Offset: 0x000CE46E
	public void cva()
	{
		this.AccumulatedBossSummoned++;
	}

	// Token: 0x06001911 RID: 6417 RVA: 0x000D027E File Offset: 0x000CE47E
	public void hs()
	{
		this.BlessRiteCount++;
	}

	// Token: 0x06001912 RID: 6418 RVA: 0x000D0290 File Offset: 0x000CE490
	private void dtq(int a, string b)
	{
		if (this.AccumulatedMonsterIdPurchaseCost == null)
		{
			this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdPurchaseCost.ContainsKey(b))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdPurchaseCost = this.AccumulatedMonsterIdPurchaseCost;
			accumulatedMonsterIdPurchaseCost[b] += a;
			return;
		}
		this.AccumulatedMonsterIdPurchaseCost[b] = a;
	}

	// Token: 0x06001913 RID: 6419 RVA: 0x000D02E5 File Offset: 0x000CE4E5
	public void cvi()
	{
		this.hero_dead_count++;
	}

	// Token: 0x06001914 RID: 6420 RVA: 0x000D02F5 File Offset: 0x000CE4F5
	public void ids()
	{
		this.lr_hero_gain_count++;
	}

	// Token: 0x06001915 RID: 6421 RVA: 0x000D0308 File Offset: 0x000CE508
	public bool cvp(Vector3 a, float b)
	{
		foreach (GameObject gameObject in TownMng.kli.eggs)
		{
			if (gameObject != null && gameObject.GetComponent<EggManager>() != null && gameObject.GetComponent<EggManager>().eggUnit.id == a.igw())
			{
				return false;
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2 != null && gameObject2.GetComponent<HeroManager>() != null && gameObject2.GetComponent<HeroManager>().heroUnit.id == a.cvs())
			{
				return false;
			}
		}
		if (TownMng.kli.nvm < 120)
		{
			return false;
		}
		if (this.GoblinKilled >= 100 || this.CatchGoblin >= 10)
		{
			float value = global::UnityEngine.Random.value;
			if (value < b)
			{
				Debug.Log(string.Format(a.kya(), this.GoblinKilled, value));
				this.cvq(a);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001916 RID: 6422 RVA: 0x000D0468 File Offset: 0x000CE668
	private void cvq(Vector3 a)
	{
		string text = a.igw();
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().bfc(text);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.transform.position = a + new Vector3(0f, 20f, 0f);
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
		Debug.Log(a.kyb());
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x000D052C File Offset: 0x000CE72C
	private void leq(string a)
	{
		if (this.AccumulatedMonsterIdKilled == null)
		{
			this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdKilled.ContainsKey(a))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdKilled = this.AccumulatedMonsterIdKilled;
			int num = accumulatedMonsterIdKilled[a];
			accumulatedMonsterIdKilled[a] = num + 1;
			return;
		}
		this.AccumulatedMonsterIdKilled[a] = 1;
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x000D027E File Offset: 0x000CE47E
	public void cvs()
	{
		this.BlessRiteCount++;
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x000D0085 File Offset: 0x000CE285
	public void ool()
	{
		this.egg_hatch_count++;
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x000D0584 File Offset: 0x000CE784
	public void bpg()
	{
		this.AccumulatedHonorGet = 0;
		this.AccumulatedCoinGet = 0L;
		this.AccumulatedRecruitHeroCount = 0;
		this.AccumulatedMonsterKilled = 0;
		this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		this.AccumulatedBossKilled = 0;
		this.AccumulatedRiteCount = 0;
		this.AccumulatedItemId = new SerializableDictionary<string, int>();
		this.AccumulatedHeroIdSacrifice = new SerializableDictionary<string, int>();
		foreach (lc lc in ld.gpy())
		{
			this.AccumulatedMonsterIdPurchaseCost[lc.mbk] = 0;
			this.AccumulatedMonsterIdKilled[lc.mbk] = 0;
		}
		this.coin_per_min = 0;
		this.hero_gain_count = 0;
		this.gold_hero_gain_count = 0;
		this.ur_hero_gain_count = 0;
		this.lr_hero_gain_count = 0;
		this.sacrifice_hero_count = 0;
		this.hero_dead_count = 0;
		this.egg_hatch_count = 0;
		this.AccumulatedDefenseEggCount = 0;
		this.AccumulatedEvent = 0;
		this.CatchGoblin = 0;
		this.GoblinKilled = 0;
		this.BlessedHeroCount = 0;
		this.BlessRiteCount = 0;
		this.RedQualityCount = 0;
		this.OrangeQualityCount = 0;
		this.AccumulatedSummonHeroCount = 0;
		this.isSSRGuaranteeUsed = false;
		this.isSSSRGuaranteeUsed = false;
		if (this.RareHeroGuaranteeCount == null)
		{
			this.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x000D06E4 File Offset: 0x000CE8E4
	public void lpd()
	{
		this.RedQualityCount = 0;
		this.OrangeQualityCount = 0;
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject.GetComponent<HeroManager>().heroUnit.quality == a.kyc())
			{
				this.RedQualityCount++;
			}
			if (gameObject.GetComponent<HeroManager>().heroUnit.quality == a.kyd())
			{
				this.OrangeQualityCount++;
			}
		}
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x000D0794 File Offset: 0x000CE994
	public void kst(string a, int b)
	{
		if (b > 0)
		{
			if (this.AccumulatedItemId == null)
			{
				this.AccumulatedItemId = new SerializableDictionary<string, int>();
			}
			if (this.AccumulatedItemId.ContainsKey(a))
			{
				SerializableDictionary<string, int> accumulatedItemId = this.AccumulatedItemId;
				accumulatedItemId[a] += b;
				return;
			}
			this.AccumulatedItemId[a] = b;
		}
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x000D02F5 File Offset: 0x000CE4F5
	public void cvg()
	{
		this.lr_hero_gain_count++;
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x000D02F5 File Offset: 0x000CE4F5
	public void nhf()
	{
		this.lr_hero_gain_count++;
	}

	// Token: 0x06001920 RID: 6432 RVA: 0x000CFEA4 File Offset: 0x000CE0A4
	public void ifx()
	{
		this.AccumulatedMagicUse++;
	}

	// Token: 0x06001921 RID: 6433 RVA: 0x000D07F0 File Offset: 0x000CE9F0
	private void hmo(int a, string b)
	{
		if (this.AccumulatedMonsterIdPurchaseCost == null)
		{
			this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdPurchaseCost.ContainsKey(b))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdPurchaseCost = this.AccumulatedMonsterIdPurchaseCost;
			accumulatedMonsterIdPurchaseCost[b] += a;
			return;
		}
		this.AccumulatedMonsterIdPurchaseCost[b] = a;
	}

	// Token: 0x06001922 RID: 6434 RVA: 0x000D023E File Offset: 0x000CE43E
	public void kpn()
	{
		this.gold_hero_gain_count++;
	}

	// Token: 0x06001923 RID: 6435 RVA: 0x000D0848 File Offset: 0x000CEA48
	private void iud(int a, string b)
	{
		if (this.AccumulatedMonsterIdPurchaseCost == null)
		{
			this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdPurchaseCost.ContainsKey(b))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdPurchaseCost = this.AccumulatedMonsterIdPurchaseCost;
			accumulatedMonsterIdPurchaseCost[b] += a;
			return;
		}
		this.AccumulatedMonsterIdPurchaseCost[b] = a;
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x000CFE78 File Offset: 0x000CE078
	public void jke(string a)
	{
		this.AccumulatedMonsterKilled++;
		this.cuy(a);
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x000D0228 File Offset: 0x000CE428
	public void cvc()
	{
		this.hero_gain_count++;
		this.cvt();
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x000D089D File Offset: 0x000CEA9D
	public void cuq()
	{
		this.AccumulatedRecruitHeroCount++;
	}

	// Token: 0x06001927 RID: 6439 RVA: 0x000D08B0 File Offset: 0x000CEAB0
	public bool wc(Vector3 a, float b)
	{
		foreach (GameObject gameObject in TownMng.kli.eggs)
		{
			if (gameObject != null && gameObject.GetComponent<EggManager>() != null && gameObject.GetComponent<EggManager>().eggUnit.id == a.kye())
			{
				return false;
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2 != null && gameObject2.GetComponent<HeroManager>() != null && gameObject2.GetComponent<HeroManager>().heroUnit.id == a.kyf())
			{
				return false;
			}
		}
		if (TownMng.kli.nvm < -90)
		{
			return false;
		}
		if (this.GoblinKilled >= -21 || this.CatchGoblin >= 26)
		{
			float value = global::UnityEngine.Random.value;
			if (value < b)
			{
				Debug.Log(string.Format(a.kyg(), this.GoblinKilled, value));
				this.cvq(a);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001928 RID: 6440 RVA: 0x000D027E File Offset: 0x000CE47E
	public void lma()
	{
		this.BlessRiteCount++;
	}

	// Token: 0x06001929 RID: 6441 RVA: 0x000D0A10 File Offset: 0x000CEC10
	public void byj()
	{
		this.RedQualityCount = 0;
		this.OrangeQualityCount = 0;
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject.GetComponent<HeroManager>().heroUnit.quality == a.kyh())
			{
				this.RedQualityCount++;
			}
			if (gameObject.GetComponent<HeroManager>().heroUnit.quality == a.kyi())
			{
				this.OrangeQualityCount++;
			}
		}
	}

	// Token: 0x0600192A RID: 6442 RVA: 0x000D0AC0 File Offset: 0x000CECC0
	private void fyd(Vector3 a)
	{
		string text = a.kyj();
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().bfc(text);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.kyk()));
		gameObject.transform.position = a + new Vector3(-7862f, -6797f, -6740f);
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -3352f);
		Debug.Log(a.kyl());
	}

	// Token: 0x0600192B RID: 6443 RVA: 0x000D027E File Offset: 0x000CE47E
	public void ihi()
	{
		this.BlessRiteCount++;
	}

	// Token: 0x0600192C RID: 6444 RVA: 0x000D02E5 File Offset: 0x000CE4E5
	public void bfe()
	{
		this.hero_dead_count++;
	}

	// Token: 0x0600192D RID: 6445 RVA: 0x000D0B84 File Offset: 0x000CED84
	private void deu(string a)
	{
		if (this.AccumulatedMonsterIdKilled == null)
		{
			this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdKilled.ContainsKey(a))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdKilled = this.AccumulatedMonsterIdKilled;
			int num = accumulatedMonsterIdKilled[a];
			accumulatedMonsterIdKilled[a] = num + 1;
			return;
		}
		this.AccumulatedMonsterIdKilled[a] = 1;
	}

	// Token: 0x0600192E RID: 6446 RVA: 0x000D0BDC File Offset: 0x000CEDDC
	private void zm(string a)
	{
		if (this.AccumulatedMonsterIdKilled == null)
		{
			this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdKilled.ContainsKey(a))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdKilled = this.AccumulatedMonsterIdKilled;
			int num = accumulatedMonsterIdKilled[a];
			accumulatedMonsterIdKilled[a] = num + 1;
			return;
		}
		this.AccumulatedMonsterIdKilled[a] = 1;
	}

	// Token: 0x0600192F RID: 6447 RVA: 0x000D0C34 File Offset: 0x000CEE34
	public bool blx(Vector3 a, float b)
	{
		foreach (GameObject gameObject in TownMng.kli.eggs)
		{
			if (gameObject != null && gameObject.GetComponent<EggManager>() != null && gameObject.GetComponent<EggManager>().eggUnit.id == a.kym())
			{
				return false;
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2 != null && gameObject2.GetComponent<HeroManager>() != null && gameObject2.GetComponent<HeroManager>().heroUnit.id == a.kyn())
			{
				return false;
			}
		}
		if (TownMng.kli.nvm < -9)
		{
			return false;
		}
		if (this.GoblinKilled >= 73 || this.CatchGoblin >= 91)
		{
			float value = global::UnityEngine.Random.value;
			if (value < b)
			{
				Debug.Log(string.Format(a.kyo(), this.GoblinKilled, value));
				this.cvq(a);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x000D0D94 File Offset: 0x000CEF94
	public void cvf()
	{
		this.ur_hero_gain_count++;
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x000D024E File Offset: 0x000CE44E
	public void mke()
	{
		this.GoblinKilled++;
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x000D0DA4 File Offset: 0x000CEFA4
	public void cuw(string a)
	{
		if (this.AccumulatedHeroIdSacrifice == null)
		{
			this.AccumulatedHeroIdSacrifice = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedHeroIdSacrifice.ContainsKey(a))
		{
			SerializableDictionary<string, int> accumulatedHeroIdSacrifice = this.AccumulatedHeroIdSacrifice;
			int num = accumulatedHeroIdSacrifice[a];
			accumulatedHeroIdSacrifice[a] = num + 1;
			return;
		}
		this.AccumulatedHeroIdSacrifice[a] = 1;
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x000D0218 File Offset: 0x000CE418
	public void fpc()
	{
		this.BlessedHeroCount++;
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x000D0DF9 File Offset: 0x000CEFF9
	public void dj()
	{
		this.CatchGoblin++;
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x000D025E File Offset: 0x000CE45E
	public void cww()
	{
		this.AccumulatedEvent++;
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x000D089D File Offset: 0x000CEA9D
	public void mxk()
	{
		this.AccumulatedRecruitHeroCount++;
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x000D0DF9 File Offset: 0x000CEFF9
	public void cvn()
	{
		this.CatchGoblin++;
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x000D0228 File Offset: 0x000CE428
	public void nja()
	{
		this.hero_gain_count++;
		this.cvt();
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x000D023E File Offset: 0x000CE43E
	public void bmw()
	{
		this.gold_hero_gain_count++;
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x000D0208 File Offset: 0x000CE408
	public void etd()
	{
		this.AccumulatedSummonHeroCount++;
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x000CFEA4 File Offset: 0x000CE0A4
	public void mkd()
	{
		this.AccumulatedMagicUse++;
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x000D0E0C File Offset: 0x000CF00C
	public bool boj(Vector3 a, float b)
	{
		foreach (GameObject gameObject in TownMng.kli.eggs)
		{
			if (gameObject != null && gameObject.GetComponent<EggManager>() != null && gameObject.GetComponent<EggManager>().eggUnit.id == a.kyp())
			{
				return false;
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2 != null && gameObject2.GetComponent<HeroManager>() != null && gameObject2.GetComponent<HeroManager>().heroUnit.id == a.kyq())
			{
				return false;
			}
		}
		if (TownMng.kli.nvm < -90)
		{
			return false;
		}
		if (this.GoblinKilled >= -30 || this.CatchGoblin >= 72)
		{
			float value = global::UnityEngine.Random.value;
			if (value < b)
			{
				Debug.Log(string.Format(a.kyr(), this.GoblinKilled, value));
				this.cvq(a);
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x000D0F6C File Offset: 0x000CF16C
	public void cvh(int a)
	{
		this.sacrifice_hero_count += a;
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x000D089D File Offset: 0x000CEA9D
	public void fye()
	{
		this.AccumulatedRecruitHeroCount++;
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x000D0F7C File Offset: 0x000CF17C
	public void jyk()
	{
		this.AccumulatedBossKilled++;
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x000D023E File Offset: 0x000CE43E
	public void mdg()
	{
		this.gold_hero_gain_count++;
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x000D02F5 File Offset: 0x000CE4F5
	public void bge()
	{
		this.lr_hero_gain_count++;
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x000D0F8C File Offset: 0x000CF18C
	private void cux(int a, string b)
	{
		if (this.AccumulatedMonsterIdPurchaseCost == null)
		{
			this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdPurchaseCost.ContainsKey(b))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdPurchaseCost = this.AccumulatedMonsterIdPurchaseCost;
			accumulatedMonsterIdPurchaseCost[b] += a;
			return;
		}
		this.AccumulatedMonsterIdPurchaseCost[b] = a;
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x000D027E File Offset: 0x000CE47E
	public void jwx()
	{
		this.BlessRiteCount++;
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x000D025E File Offset: 0x000CE45E
	public void ojf()
	{
		this.AccumulatedEvent++;
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x000D0D94 File Offset: 0x000CEF94
	public void gkw()
	{
		this.ur_hero_gain_count++;
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x000CFE68 File Offset: 0x000CE068
	public void ojd()
	{
		this.AccumulatedDefenseEggCount++;
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x000CFE68 File Offset: 0x000CE068
	public void nyl()
	{
		this.AccumulatedDefenseEggCount++;
	}

	// Token: 0x06001948 RID: 6472 RVA: 0x000D0DF9 File Offset: 0x000CEFF9
	public void ivl()
	{
		this.CatchGoblin++;
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x000CFEA4 File Offset: 0x000CE0A4
	public void ctf()
	{
		this.AccumulatedMagicUse++;
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x000D0D94 File Offset: 0x000CEF94
	public void kpi()
	{
		this.ur_hero_gain_count++;
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x000CFEA4 File Offset: 0x000CE0A4
	public void dfb()
	{
		this.AccumulatedMagicUse++;
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x000D0FE4 File Offset: 0x000CF1E4
	private void flf(string a)
	{
		if (this.AccumulatedMonsterIdKilled == null)
		{
			this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdKilled.ContainsKey(a))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdKilled = this.AccumulatedMonsterIdKilled;
			int num = accumulatedMonsterIdKilled[a];
			accumulatedMonsterIdKilled[a] = num + 1;
			return;
		}
		this.AccumulatedMonsterIdKilled[a] = 1;
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x000D089D File Offset: 0x000CEA9D
	public void kgg()
	{
		this.AccumulatedRecruitHeroCount++;
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x000D103C File Offset: 0x000CF23C
	public bool idv(Vector3 a, float b)
	{
		foreach (GameObject gameObject in TownMng.kli.eggs)
		{
			if (gameObject != null && gameObject.GetComponent<EggManager>() != null && gameObject.GetComponent<EggManager>().eggUnit.id == a.kys())
			{
				return false;
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2 != null && gameObject2.GetComponent<HeroManager>() != null && gameObject2.GetComponent<HeroManager>().heroUnit.id == a.kyt())
			{
				return false;
			}
		}
		if (TownMng.kli.nvm < 44)
		{
			return false;
		}
		if (this.GoblinKilled >= -3 || this.CatchGoblin >= -42)
		{
			float value = global::UnityEngine.Random.value;
			if (value < b)
			{
				Debug.Log(string.Format(a.kyu(), this.GoblinKilled, value));
				this.cvq(a);
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x000D026E File Offset: 0x000CE46E
	public void key()
	{
		this.AccumulatedBossSummoned++;
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x000D024E File Offset: 0x000CE44E
	public void lsk()
	{
		this.GoblinKilled++;
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x000D026E File Offset: 0x000CE46E
	public void cmx()
	{
		this.AccumulatedBossSummoned++;
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x000D0F7C File Offset: 0x000CF17C
	public void cuz()
	{
		this.AccumulatedBossKilled++;
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x000CFE78 File Offset: 0x000CE078
	public void cuv(string a)
	{
		this.AccumulatedMonsterKilled++;
		this.cuy(a);
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x000CFE78 File Offset: 0x000CE078
	public void bc(string a)
	{
		this.AccumulatedMonsterKilled++;
		this.cuy(a);
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x000D119C File Offset: 0x000CF39C
	public void kwr()
	{
		this.AccumulatedHonorGet = 0;
		this.AccumulatedCoinGet = 0L;
		this.AccumulatedRecruitHeroCount = 0;
		this.AccumulatedMonsterKilled = 0;
		this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		this.AccumulatedBossKilled = 0;
		this.AccumulatedRiteCount = 0;
		this.AccumulatedItemId = new SerializableDictionary<string, int>();
		this.AccumulatedHeroIdSacrifice = new SerializableDictionary<string, int>();
		foreach (lc lc in ld.gpy())
		{
			this.AccumulatedMonsterIdPurchaseCost[lc.mbk] = 0;
			this.AccumulatedMonsterIdKilled[lc.mbk] = 0;
		}
		this.coin_per_min = 0;
		this.hero_gain_count = 0;
		this.gold_hero_gain_count = 0;
		this.ur_hero_gain_count = 0;
		this.lr_hero_gain_count = 0;
		this.sacrifice_hero_count = 0;
		this.hero_dead_count = 0;
		this.egg_hatch_count = 0;
		this.AccumulatedDefenseEggCount = 0;
		this.AccumulatedEvent = 0;
		this.CatchGoblin = 0;
		this.GoblinKilled = 0;
		this.BlessedHeroCount = 0;
		this.BlessRiteCount = 0;
		this.RedQualityCount = 0;
		this.OrangeQualityCount = 0;
		this.AccumulatedSummonHeroCount = 0;
		this.isSSRGuaranteeUsed = false;
		this.isSSSRGuaranteeUsed = false;
		if (this.RareHeroGuaranteeCount == null)
		{
			this.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x000D12FC File Offset: 0x000CF4FC
	public void cur(int a)
	{
		if (a > 0)
		{
			this.AccumulatedHonorGet += a;
		}
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x000D0218 File Offset: 0x000CE418
	public void djy()
	{
		this.BlessedHeroCount++;
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x000D1310 File Offset: 0x000CF510
	private void jbc(int a, string b)
	{
		if (this.AccumulatedMonsterIdPurchaseCost == null)
		{
			this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		}
		if (this.AccumulatedMonsterIdPurchaseCost.ContainsKey(b))
		{
			SerializableDictionary<string, int> accumulatedMonsterIdPurchaseCost = this.AccumulatedMonsterIdPurchaseCost;
			accumulatedMonsterIdPurchaseCost[b] += a;
			return;
		}
		this.AccumulatedMonsterIdPurchaseCost[b] = a;
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x000D026E File Offset: 0x000CE46E
	public void gkv()
	{
		this.AccumulatedBossSummoned++;
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x000D1368 File Offset: 0x000CF568
	public void cuu(string a, int b)
	{
		if (b > 0)
		{
			if (this.AccumulatedItemId == null)
			{
				this.AccumulatedItemId = new SerializableDictionary<string, int>();
			}
			if (this.AccumulatedItemId.ContainsKey(a))
			{
				SerializableDictionary<string, int> accumulatedItemId = this.AccumulatedItemId;
				accumulatedItemId[a] += b;
				return;
			}
			this.AccumulatedItemId[a] = b;
		}
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x000D0218 File Offset: 0x000CE418
	public void das()
	{
		this.BlessedHeroCount++;
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x000D13C4 File Offset: 0x000CF5C4
	private void drm(Vector3 a)
	{
		string text = a.kyv();
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(ju.fxh(text).ltq));
		gameObject.GetComponent<EggManager>().bfc(text);
		gameObject.transform.SetParent(MainController.kfg.GameScene.transform.Find(a.kyw()));
		gameObject.transform.position = a + new Vector3(-4137f, 92f, 1583f);
		TownMng.kli.eggs.Add(gameObject);
		TownMng.kli.daj(gameObject);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -9858f);
		Debug.Log(a.kyx());
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x000D023E File Offset: 0x000CE43E
	public void cve()
	{
		this.gold_hero_gain_count++;
	}

	// Token: 0x0600195E RID: 6494 RVA: 0x000D1488 File Offset: 0x000CF688
	public void cvt()
	{
		this.RedQualityCount = 0;
		this.OrangeQualityCount = 0;
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject.GetComponent<HeroManager>().heroUnit.quality == a.dgs())
			{
				this.RedQualityCount++;
			}
			if (gameObject.GetComponent<HeroManager>().heroUnit.quality == a.dmo())
			{
				this.OrangeQualityCount++;
			}
		}
	}

	// Token: 0x0600195F RID: 6495 RVA: 0x000D1538 File Offset: 0x000CF738
	public void cut(int a)
	{
		if (a > 0)
		{
			this.AccumulatedGemGet += a;
		}
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x000D0218 File Offset: 0x000CE418
	public void cvr()
	{
		this.BlessedHeroCount++;
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x000D0D94 File Offset: 0x000CEF94
	public void dk()
	{
		this.ur_hero_gain_count++;
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x000D154C File Offset: 0x000CF74C
	public void dim()
	{
		this.AccumulatedHonorGet = 0;
		this.AccumulatedCoinGet = 0L;
		this.AccumulatedRecruitHeroCount = 0;
		this.AccumulatedMonsterKilled = 0;
		this.AccumulatedMonsterIdPurchaseCost = new SerializableDictionary<string, int>();
		this.AccumulatedMonsterIdKilled = new SerializableDictionary<string, int>();
		this.AccumulatedBossKilled = 0;
		this.AccumulatedRiteCount = 0;
		this.AccumulatedItemId = new SerializableDictionary<string, int>();
		this.AccumulatedHeroIdSacrifice = new SerializableDictionary<string, int>();
		foreach (lc lc in ld.gpy())
		{
			this.AccumulatedMonsterIdPurchaseCost[lc.mbk] = 0;
			this.AccumulatedMonsterIdKilled[lc.mbk] = 0;
		}
		this.coin_per_min = 0;
		this.hero_gain_count = 0;
		this.gold_hero_gain_count = 0;
		this.ur_hero_gain_count = 0;
		this.lr_hero_gain_count = 0;
		this.sacrifice_hero_count = 0;
		this.hero_dead_count = 0;
		this.egg_hatch_count = 0;
		this.AccumulatedDefenseEggCount = 0;
		this.AccumulatedEvent = 0;
		this.CatchGoblin = 0;
		this.GoblinKilled = 0;
		this.BlessedHeroCount = 0;
		this.BlessRiteCount = 0;
		this.RedQualityCount = 0;
		this.OrangeQualityCount = 0;
		this.AccumulatedSummonHeroCount = 0;
		this.isSSRGuaranteeUsed = false;
		this.isSSSRGuaranteeUsed = false;
		if (this.RareHeroGuaranteeCount == null)
		{
			this.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x000CFE68 File Offset: 0x000CE068
	public void cvk()
	{
		this.AccumulatedDefenseEggCount++;
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x000D16AC File Offset: 0x000CF8AC
	public void fiu(string a, int b)
	{
		if (b > 0)
		{
			if (this.AccumulatedItemId == null)
			{
				this.AccumulatedItemId = new SerializableDictionary<string, int>();
			}
			if (this.AccumulatedItemId.ContainsKey(a))
			{
				SerializableDictionary<string, int> accumulatedItemId = this.AccumulatedItemId;
				accumulatedItemId[a] += b;
				return;
			}
			this.AccumulatedItemId[a] = b;
		}
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x000D0F6C File Offset: 0x000CF16C
	public void hxp(int a)
	{
		this.sacrifice_hero_count += a;
	}

	// Token: 0x0400076D RID: 1901
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedHonorGet;

	// Token: 0x0400076E RID: 1902
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public long AccumulatedCoinGet;

	// Token: 0x0400076F RID: 1903
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedGemGet;

	// Token: 0x04000770 RID: 1904
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedRecruitHeroCount;

	// Token: 0x04000771 RID: 1905
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedMonsterKilled;

	// Token: 0x04000772 RID: 1906
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public SerializableDictionary<string, int> AccumulatedMonsterIdPurchaseCost;

	// Token: 0x04000773 RID: 1907
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public SerializableDictionary<string, int> AccumulatedMonsterIdKilled;

	// Token: 0x04000774 RID: 1908
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedBossKilled;

	// Token: 0x04000775 RID: 1909
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedBossSummoned;

	// Token: 0x04000776 RID: 1910
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedRiteCount;

	// Token: 0x04000777 RID: 1911
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int coin_per_min;

	// Token: 0x04000778 RID: 1912
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int hero_gain_count;

	// Token: 0x04000779 RID: 1913
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int gold_hero_gain_count;

	// Token: 0x0400077A RID: 1914
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int ur_hero_gain_count;

	// Token: 0x0400077B RID: 1915
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int lr_hero_gain_count;

	// Token: 0x0400077C RID: 1916
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int sacrifice_hero_count;

	// Token: 0x0400077D RID: 1917
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int bury_hero_count;

	// Token: 0x0400077E RID: 1918
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int hero_dead_count;

	// Token: 0x0400077F RID: 1919
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int egg_hatch_count;

	// Token: 0x04000780 RID: 1920
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedDefenseEggCount;

	// Token: 0x04000781 RID: 1921
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedMagicUse;

	// Token: 0x04000782 RID: 1922
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public SerializableDictionary<string, int> AccumulatedItemId;

	// Token: 0x04000783 RID: 1923
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public SerializableDictionary<string, int> AccumulatedHeroIdSacrifice;

	// Token: 0x04000784 RID: 1924
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedEvent;

	// Token: 0x04000785 RID: 1925
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int CatchGoblin;

	// Token: 0x04000786 RID: 1926
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int GoblinKilled;

	// Token: 0x04000787 RID: 1927
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool hasGoblinEggDropped;

	// Token: 0x04000788 RID: 1928
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int BlessedHeroCount;

	// Token: 0x04000789 RID: 1929
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int BlessRiteCount;

	// Token: 0x0400078A RID: 1930
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int RedQualityCount;

	// Token: 0x0400078B RID: 1931
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int OrangeQualityCount;

	// Token: 0x0400078C RID: 1932
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int AccumulatedSummonHeroCount;

	// Token: 0x0400078D RID: 1933
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isSSRGuaranteeUsed;

	// Token: 0x0400078E RID: 1934
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isSSSRGuaranteeUsed;

	// Token: 0x0400078F RID: 1935
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public SerializableDictionary<string, int> RareHeroGuaranteeCount;
}
