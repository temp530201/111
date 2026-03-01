using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000150 RID: 336
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TownMng : MonoBehaviour
{
	// Token: 0x14000029 RID: 41
	// (add) Token: 0x06001966 RID: 6502 RVA: 0x000D1708 File Offset: 0x000CF908
	// (remove) Token: 0x06001A05 RID: 6661 RVA: 0x000D8904 File Offset: 0x000D6B04
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnTimeDayChanged;

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x06001967 RID: 6503 RVA: 0x000D173D File Offset: 0x000CF93D
	// (set) Token: 0x06001977 RID: 6519 RVA: 0x000D2152 File Offset: 0x000D0352
	public long nvn
	{
		get
		{
			return this.klc;
		}
		set
		{
			if (this.klc != value)
			{
				this.klc = value;
				Action onHonorChanged = this.OnHonorChanged;
				if (onHonorChanged == null)
				{
					return;
				}
				onHonorChanged();
			}
		}
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x000D1748 File Offset: 0x000CF948
	public void lbh(string a, int b, GameObject c)
	{
		string text = kt.gju(a).lzh;
		if (text == a.lav())
		{
			this.AddHonor(b, c);
			return;
		}
		if (text == a.law())
		{
			this.AddCoin(b, c);
			return;
		}
		if (text == a.lax())
		{
			this.AddGem(b, c);
			return;
		}
		if (!(text == a.lay()))
		{
			return;
		}
		this.dao(a, b, c);
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x000D17BC File Offset: 0x000CF9BC
	[CompilerGenerated]
	public void bvu(Action value)
	{
		Action action = this.OnGemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnGemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x000D17F1 File Offset: 0x000CF9F1
	public int dtk()
	{
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvz));
		return this.monsters.Count;
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x000D1829 File Offset: 0x000CFA29
	[CompilerGenerated]
	private static void hae(TownMng a)
	{
		TownMng.<kli>k__BackingField = a;
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x000D1834 File Offset: 0x000CFA34
	public bool egx(string a)
	{
		Debug.Log(string.Format(a.laz(), a, this.heros.Count));
		foreach (GameObject gameObject in this.heros)
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component == null)
				{
					Debug.Log(a.lba());
				}
				else
				{
					string quality = component.heroUnit.quality;
					Debug.Log(a.lbb() + quality);
					if (a == a.lbc() && (quality == a.lbd() || quality == a.lbe() || quality == a.lbf() || quality == a.lbg() || quality == a.lbh()))
					{
						Debug.Log(a.lbi() + a + a.lbj() + quality);
						return true;
					}
					if (a == a.lbk() && (quality == a.lbl() || quality == a.lbm() || quality == a.lbn() || quality == a.lbo()))
					{
						Debug.Log(a.lbp() + a + a.lbq() + quality);
						return true;
					}
					if (a == a.lbr() && (quality == a.lbs() || quality == a.lbt() || quality == a.lbu()))
					{
						Debug.Log(a.lbv() + a + a.lbw() + quality);
						return true;
					}
					if (a == a.lbx() && (quality == a.lby() || quality == a.lbz()))
					{
						Debug.Log(a.lca() + a + a.lcb() + quality);
						return true;
					}
					if (a == a.lcc() && quality == a.lcd())
					{
						Debug.Log(a.lce() + a + a.lcf() + quality);
						return true;
					}
				}
			}
		}
		Debug.Log(a.lcg() + a + a.lch());
		return false;
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x000D1AA8 File Offset: 0x000CFCA8
	public int dtv()
	{
		return this.kle;
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x06001B01 RID: 6913 RVA: 0x000D80DA File Offset: 0x000D62DA
	// (set) Token: 0x0600196E RID: 6510 RVA: 0x000D1AB0 File Offset: 0x000CFCB0
	public float nvk
	{
		get
		{
			return this.klb;
		}
		set
		{
			if (this.klb != value)
			{
				this.klb = value;
				Action onHotChanged = this.OnHotChanged;
				if (onHotChanged == null)
				{
					return;
				}
				onHotChanged();
			}
		}
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x000D1AD4 File Offset: 0x000CFCD4
	public HeroManager gxv(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		HeroManager heroManager;
		if (this.kkv.TryGetValue(a, out heroManager))
		{
			return heroManager;
		}
		return null;
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x000D1B00 File Offset: 0x000CFD00
	public GameObject czq(string a, bool b = false, string c = "0")
	{
		string text = ld.gpw(a).mcb;
		GameObject gameObject;
		if (ResourceCacheManager.ktq != null)
		{
			gameObject = ResourceCacheManager.ktq.dwk<GameObject>(text);
		}
		else
		{
			gameObject = Resources.Load<GameObject>(text);
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, new Vector3(999f, 999f, global::UnityEngine.Random.Range(-0.5f, 0.5f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject2.GetComponent<MonsterManager>().dea(c);
		if (b)
		{
			gameObject2.transform.position = MainController.kfg.GameScene.transform.Find(a.tj()).transform.position + new Vector3(0f, 0f, global::UnityEngine.Random.Range(-0.5f, 0.5f));
		}
		this.monsters.Add(gameObject2);
		this.daj(gameObject2);
		return gameObject2;
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x000D1BFC File Offset: 0x000CFDFC
	public void dau(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_gem.transform.position + new Vector3(0f, 3f, 0f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lci() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x000D1CB4 File Offset: 0x000CFEB4
	public int czj()
	{
		int num = 0;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null))
			{
				num += gameObject.GetComponent<BuildingController>().buildingUnit.npi;
			}
		}
		return num;
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x000D1D20 File Offset: 0x000CFF20
	public float lxg()
	{
		return this.kla;
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x000D1D28 File Offset: 0x000CFF28
	public bool bdr()
	{
		if (this.decorates != null)
		{
			return this.decorates.Any(new Func<GameObject, bool>(TownMng.<>c.<>9.cvv));
		}
		return false;
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x000D1D60 File Offset: 0x000CFF60
	public void mop(string a, string b, string c)
	{
		GameObject gameObject = this.czz(a, MainController.kfg.GameScene.transform.Find(a.lcj()).position, c, false, false);
		PnHeroManager.Instance.evz();
		GameObject gameObject2 = this.czw(b, MainController.kfg.GameScene.transform.Find(a.lck()).GetChild(this.czn()).position, true);
		this.dad(gameObject, gameObject2);
		gameObject.transform.position = new Vector3(gameObject2.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		gameObject2.transform.parent = MainController.kfg.GameScene.transform.Find(a.lcl());
		gameObject2.GetComponent<BuildingController>().buildingUnit.build_pos = gameObject2.transform.position;
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x000D1E5C File Offset: 0x000D005C
	private void dbu()
	{
		this.klk += Time.deltaTime;
		if (this.klk >= 300f)
		{
			this.klk = 0f;
			this.kkv = this.kkv.Where(new Func<KeyValuePair<string, HeroManager>, bool>(TownMng.<>c.<>9.cwa)).ToDictionary(new Func<KeyValuePair<string, HeroManager>, string>(TownMng.<>c.<>9.cwb), new Func<KeyValuePair<string, HeroManager>, HeroManager>(TownMng.<>c.<>9.cwc));
			this.kkw = this.kkw.Where(new Func<KeyValuePair<string, EggManager>, bool>(TownMng.<>c.<>9.cwd)).ToDictionary(new Func<KeyValuePair<string, EggManager>, string>(TownMng.<>c.<>9.cwe), new Func<KeyValuePair<string, EggManager>, EggManager>(TownMng.<>c.<>9.cwf));
			this.kkx = this.kkx.Where(new Func<KeyValuePair<string, BuildingController>, bool>(TownMng.<>c.<>9.cwg)).ToDictionary(new Func<KeyValuePair<string, BuildingController>, string>(TownMng.<>c.<>9.cwh), new Func<KeyValuePair<string, BuildingController>, BuildingController>(TownMng.<>c.<>9.cwi));
			this.kky = this.kky.Where(new Func<KeyValuePair<string, MonsterManager>, bool>(TownMng.<>c.<>9.cwj)).ToDictionary(new Func<KeyValuePair<string, MonsterManager>, string>(TownMng.<>c.<>9.cwk), new Func<KeyValuePair<string, MonsterManager>, MonsterManager>(TownMng.<>c.<>9.cwl));
			this.kkz = this.kkz.Where(new Func<KeyValuePair<string, DecorateController>, bool>(TownMng.<>c.<>9.cwm)).ToDictionary(new Func<KeyValuePair<string, DecorateController>, string>(TownMng.<>c.<>9.cwn), new Func<KeyValuePair<string, DecorateController>, DecorateController>(TownMng.<>c.<>9.cwo));
			this.kku = this.kku.Where(new Func<KeyValuePair<string, GameObject>, bool>(TownMng.<>c.<>9.cwp)).ToDictionary(new Func<KeyValuePair<string, GameObject>, string>(TownMng.<>c.<>9.cwq), new Func<KeyValuePair<string, GameObject>, GameObject>(TownMng.<>c.<>9.cwr));
			Debug.Log(a.lcm());
		}
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x000D2174 File Offset: 0x000D0374
	public Vector3 mtt()
	{
		return this.genMonsterPos.GetChild(global::UnityEngine.Random.Range(0, int.Parse(this.genMonsterPos.childCount.ToString()))).transform.position + new Vector3((float)global::UnityEngine.Random.Range(81, -30), (float)global::UnityEngine.Random.Range(-72, 55), global::UnityEngine.Random.Range(-4741f, 4443f));
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x000D21E4 File Offset: 0x000D03E4
	public int cyn()
	{
		int count = TownMng.kli.heros.Count;
		int num = TownMng.kli.nvm;
		int num2 = count;
		kj kj = kk.gfq(num2.ToString());
		if (kj == null)
		{
			Debug.LogError(string.Format(a.lcn(), num2));
			return 0;
		}
		if (num2 >= 15 && num >= 130)
		{
			return int.Parse(kj.lxn);
		}
		if (num2 < 15 && num >= 130)
		{
			kj kj2 = kk.gfq(a.fdx());
			if (kj2 != null)
			{
				return int.Parse(kj2.lxn);
			}
		}
		int num3 = int.Parse(kj.lxo);
		if (num < num3)
		{
			return int.Parse(kj.lxn);
		}
		int i = num2;
		while (i < 1000)
		{
			kj kj3 = kk.gfq(i.ToString());
			if (kj3 == null)
			{
				kj kj4 = kk.gfq((i - 1).ToString());
				if (kj4 != null)
				{
					Debug.Log(string.Format(a.lco(), i, i - 1) + kj4.lxn);
					return int.Parse(kj4.lxn);
				}
				break;
			}
			else
			{
				int num4 = int.Parse(kj3.lxo);
				if (num < num4)
				{
					kj kj5 = kk.gfq((i - 1).ToString());
					if (kj5 != null)
					{
						Debug.Log(string.Format(a.lcp(), i - 1) + kj5.lxn);
						return int.Parse(kj5.lxn);
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}
		Debug.Log(a.lcq() + kj.lxn);
		return int.Parse(kj.lxn);
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x000D2390 File Offset: 0x000D0590
	public MemberUnit dgm(string a)
	{
		if (this.czf(a) == null)
		{
			return null;
		}
		if (this.czf(a).GetComponent<HeroManager>() != null)
		{
			return this.czf(a).GetComponent<HeroManager>().heroUnit;
		}
		if (this.czf(a).GetComponent<MonsterManager>() != null)
		{
			return this.czf(a).GetComponent<MonsterManager>().monsterUnit;
		}
		if (this.czf(a).GetComponent<EggManager>() != null)
		{
			return this.czf(a).GetComponent<EggManager>().eggUnit;
		}
		return null;
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x06001ABE RID: 6846 RVA: 0x000E0630 File Offset: 0x000DE830
	// (set) Token: 0x0600197B RID: 6523 RVA: 0x000D2421 File Offset: 0x000D0621
	public long nvo
	{
		get
		{
			return this.kld;
		}
		set
		{
			if (this.kld != value)
			{
				this.kld = value;
				Action onCoinChanged = this.OnCoinChanged;
				if (onCoinChanged == null)
				{
					return;
				}
				onCoinChanged();
			}
		}
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x000D2444 File Offset: 0x000D0644
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void BuildDebug()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().building_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.s() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.lcr(), a.es(), null, 0f);
			return;
		}
		if (global::jb.fpc(text) != null)
		{
			this.czw(text.ToString(), MainController.kfg.GameScene.transform.Find(a.bit()).position, true);
			return;
		}
		UIController.oac.fde(a.lcs(), a.es(), null, 0f);
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x000D24F4 File Offset: 0x000D06F4
	[CompilerGenerated]
	public void hzi(Action value)
	{
		Action action = this.OnCoinChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCoinChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x000D252C File Offset: 0x000D072C
	public void lfx(string a, int b, Vector3 c, string d, string e = "")
	{
		TownMng.eq eq = new TownMng.eq();
		eq.kjp = e;
		if (a == a.lct())
		{
			if (!string.IsNullOrEmpty(eq.kjp))
			{
				foreach (GameObject gameObject in this.items)
				{
					if (gameObject.GetComponent<ItemManager>().itemUnit.itemID == a.lcu() && gameObject.GetComponent<ItemManager>().itemUnit.decorateId == eq.kjp)
					{
						Debug.Log(a.lcv() + eq.kjp + a.lcw());
						return;
					}
				}
				DecorateData decorateData = MenuDataManager.kfu.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(eq.cws));
				if (decorateData != null && decorateData.is_unlock)
				{
					Debug.Log(a.lcx() + eq.kjp + a.lcy());
					return;
				}
			}
			else
			{
				foreach (GameObject gameObject2 in this.items)
				{
					if (gameObject2.GetComponent<ItemManager>().itemUnit.monster_id == d && gameObject2.GetComponent<ItemManager>().itemUnit.itemID == a.lcz())
					{
						Debug.Log(a.lda() + d + a.ldb());
						return;
					}
				}
			}
		}
		GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.ldc()), new Vector3(c.x, c.y, MainController.kfg.GameScene.transform.Find(a.ldd()).transform.position.z - 1613f), Quaternion.identity);
		gameObject3.transform.parent = MainController.kfg.GameScene.transform.Find(a.lde());
		gameObject3.GetComponent<ItemManager>().cbo(a, b, gameObject3.transform.position, d, eq.kjp);
		this.items.Add(gameObject3);
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06001AED RID: 6893 RVA: 0x000D1AA8 File Offset: 0x000CFCA8
	// (set) Token: 0x0600197F RID: 6527 RVA: 0x000D277C File Offset: 0x000D097C
	public int nvp
	{
		get
		{
			return this.kle;
		}
		set
		{
			if (this.kle != value)
			{
				this.kle = value;
				Action onGemChanged = this.OnGemChanged;
				if (onGemChanged == null)
				{
					return;
				}
				onGemChanged();
			}
		}
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x000D27A0 File Offset: 0x000D09A0
	public void dbo(string a)
	{
		TownMng.er er = new TownMng.er();
		er.kjq = a;
		if (this.dbq(er.kjq) == null)
		{
			return;
		}
		this.townBuffs.RemoveAll(new Predicate<TownBuff>(er.cwt));
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x000D27E4 File Offset: 0x000D09E4
	public void dad(GameObject a, GameObject b)
	{
		if (b == null)
		{
			Debug.LogError(a.ldf());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.ldg());
			return;
		}
		BuildingController component = b.GetComponent<BuildingController>();
		if (component == null)
		{
			Debug.LogError(a.ldh() + b.name + a.ldi());
			return;
		}
		if (component.buildingUnit == null)
		{
			Debug.LogError(a.ldh() + b.name + a.ldj());
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 == null)
		{
			Debug.LogError(a.ldk() + a.name + a.tn());
			return;
		}
		if (component2.heroUnit == null)
		{
			Debug.LogError(a.ldk() + a.name + a.tp());
			return;
		}
		using (List<string>.Enumerator enumerator = component.buildingUnit.residents.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == component2.heroUnit.guid)
				{
					Debug.Log(a.ldl());
					return;
				}
			}
		}
		component.bah(component2.heroUnit);
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x000D2924 File Offset: 0x000D0B24
	[CompilerGenerated]
	public void dkn(Action value)
	{
		Action action = this.OnItemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnItemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x000D17F1 File Offset: 0x000CF9F1
	public int czv()
	{
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvz));
		return this.monsters.Count;
	}

	// Token: 0x14000030 RID: 48
	// (add) Token: 0x06001B11 RID: 6929 RVA: 0x000E41A8 File Offset: 0x000E23A8
	// (remove) Token: 0x06001984 RID: 6532 RVA: 0x000D295C File Offset: 0x000D0B5C
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnMonsterCanBeUnlockChanged;

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06001A79 RID: 6777 RVA: 0x000DC450 File Offset: 0x000DA650
	// (set) Token: 0x06001985 RID: 6533 RVA: 0x000D2991 File Offset: 0x000D0B91
	public Dictionary<string, List<bool>> nvq
	{
		get
		{
			return this.klg;
		}
		set
		{
			if (this.klg != value)
			{
				this.klg = value;
				Action onMonsterCanBeUnlockChanged = this.OnMonsterCanBeUnlockChanged;
				if (onMonsterCanBeUnlockChanged == null)
				{
					return;
				}
				onMonsterCanBeUnlockChanged();
			}
		}
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x000D29B4 File Offset: 0x000D0BB4
	public bool ccw(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.ldm()))
		{
			if (!(text == a.ldn()))
			{
				if (!(text == a.ldo()))
				{
					if (text == a.ldp())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()))
						{
							if (MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
							{
								this.dam(a.ToString(), -b);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ldz(), null), a.lea(), null, -6097f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.leb(), null), a.lec(), null, 9947f);
							Debug.Log(a.led());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ldw(), null), a.ldx(), null, -8991f);
					Debug.Log(a.ldy());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ldt(), null), a.ldu(), null, -239f);
				Debug.Log(a.ldv());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ldq(), null), a.ldr(), null, -7875f);
			Debug.Log(a.lds());
		}
		return false;
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x000D2B9C File Offset: 0x000D0D9C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void TownHotLevelDebug()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().hot_level_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.s() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.lee(), a.es(), null, 0f);
			return;
		}
		int num2 = int.Parse(text);
		if (num2 <= ls.gyu().Count - 1)
		{
			this.nvm = num2;
			return;
		}
		UIController.oac.fde(a.lef(), a.es(), null, 0f);
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x000D2C34 File Offset: 0x000D0E34
	public int cyh()
	{
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			return MainController.kfg.heroPseudoRandomManager.cid();
		}
		int num = 0;
		int num2 = -1;
		for (int i = 0; i < 4; i++)
		{
			num += int.Parse(kg.gdf(i.ToString()).lwf);
		}
		int num3 = global::UnityEngine.Random.Range(0, num);
		for (int j = 0; j < 4; j++)
		{
			num3 -= int.Parse(kg.gdf(j.ToString()).lwf);
			if (num3 < 0)
			{
				num2 = int.Parse(kg.gdf(j.ToString()).lwb);
				break;
			}
		}
		if (num2 == -1)
		{
			Debug.LogError(a.leg() + num3.ToString() + a.leh());
		}
		return num2;
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x000D2CFC File Offset: 0x000D0EFC
	public GameObject czf(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		GameObject gameObject;
		if (this.kku.TryGetValue(a, out gameObject))
		{
			return gameObject;
		}
		return null;
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x000D2D28 File Offset: 0x000D0F28
	public void cma(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_coin_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.lei()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(7034f, 9560f, -4724f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lej() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = new Color(-6527f, 1453f, -9989f, -3255f);
		}
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x000D2E20 File Offset: 0x000D1020
	public int jny()
	{
		int num = 0;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null) && gameObject.GetComponent<BuildingController>().buildingUnit.npi - gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count > 0)
			{
				num += gameObject.GetComponent<BuildingController>().buildingUnit.npi - gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count;
			}
		}
		return num;
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x000D2ECC File Offset: 0x000D10CC
	private int cyi()
	{
		int num = 0;
		int num2 = -1;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ja ja in global::jb.fpe())
		{
			int num3 = int.Parse(ja.lpy);
			using (List<GameObject>.Enumerator enumerator2 = this.buildings.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.GetComponent<BuildingController>().buildingUnit.id.ToString() == ja.lpm)
					{
						num3 = (int)Math.Floor((double)((float)num3 * 0.1f));
					}
				}
			}
			dictionary.Add(int.Parse(ja.lpm), num3);
		}
		foreach (KeyValuePair<int, int> keyValuePair in dictionary)
		{
			num += keyValuePair.Value;
			Debug.Log(keyValuePair.Key.ToString() + a.lek() + num.ToString());
		}
		int num4 = global::UnityEngine.Random.Range(0, num);
		Debug.Log(a.lel() + num4.ToString());
		foreach (KeyValuePair<int, int> keyValuePair2 in dictionary)
		{
			num4 -= keyValuePair2.Value;
			if (num4 < 0)
			{
				num2 = keyValuePair2.Key;
				break;
			}
		}
		if (num2 == -1)
		{
			Debug.LogError(a.leg() + num4.ToString() + a.lem());
		}
		return num2;
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x000D30B0 File Offset: 0x000D12B0
	public float hpw()
	{
		return float.Parse(ls.gys(this.nvm.ToString()).mgb);
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x000D30DC File Offset: 0x000D12DC
	public void hcf()
	{
		for (int i = this.monsters.Count - 1; i >= 0; i--)
		{
			if (!(this.monsters[i] == null) && !this.monsters[i].GetComponent<MonsterManager>().isPurchase && this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.monsters[i].GetComponent<CapsuleCollider>().excludeLayers = 54;
				this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				gi.dtl(this.monsters[i].transform.Find(a.len()).gameObject, a.leo());
				this.dak(this.monsters[i]);
				this.monsters.RemoveAt(i);
			}
		}
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvy));
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x000D3208 File Offset: 0x000D1408
	public void efm()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().monster_ID_input.GetComponent<TMP_InputField>().text;
		string text2 = UIController.oac.pnDebug.GetComponent<DebugController>().monster_hp_input.GetComponent<TMP_InputField>().text;
		string text3 = UIController.oac.pnDebug.GetComponent<DebugController>().monster_atk_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.lep() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.leq(), a.ler(), null, -9538f);
			return;
		}
		if (ld.gpw(text) == null)
		{
			UIController.oac.fde(a.let(), a.leu(), null, -9464f);
			return;
		}
		GameObject gameObject = this.czs(text.ToString(), a.les());
		int num2;
		if (text2 != a.lev() && !int.TryParse(text2, out num2))
		{
			UIController.oac.fde(a.lew(), a.lex(), null, -8398f);
		}
		else if (text2 != a.ley())
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp = (float)int.Parse(text2);
			gameObject.GetComponent<MonsterManager>().monsterUnit.hp = (float)int.Parse(text2);
		}
		int num3;
		if (text3 != a.lez() && !int.TryParse(text3, out num3))
		{
			UIController.oac.fde(a.lfa(), a.lfb(), null, -4729f);
			return;
		}
		if (text3 != a.lfc())
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.attack = (float)int.Parse(text3);
		}
	}

	// Token: 0x06001990 RID: 6544 RVA: 0x000D33A4 File Offset: 0x000D15A4
	public Vector3 dbb()
	{
		return this.genMonsterPos.GetChild(global::UnityEngine.Random.Range(0, int.Parse(this.genMonsterPos.childCount.ToString()))).transform.position + new Vector3((float)global::UnityEngine.Random.Range(-300, 300), (float)global::UnityEngine.Random.Range(-20, 20), global::UnityEngine.Random.Range(-0.5f, 0.5f));
	}

	// Token: 0x06001991 RID: 6545 RVA: 0x000D3418 File Offset: 0x000D1618
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void MonsterJoinDebug()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().monster_ID_input.GetComponent<TMP_InputField>().text;
		string text2 = UIController.oac.pnDebug.GetComponent<DebugController>().monster_hp_input.GetComponent<TMP_InputField>().text;
		string text3 = UIController.oac.pnDebug.GetComponent<DebugController>().monster_atk_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.s() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.lfd(), a.es(), null, 0f);
			return;
		}
		if (ld.gpw(text) == null)
		{
			UIController.oac.fde(a.lfe(), a.es(), null, 0f);
			return;
		}
		GameObject gameObject = this.czs(text.ToString(), a.bbz());
		int num2;
		if (text2 != a.s() && !int.TryParse(text2, out num2))
		{
			UIController.oac.fde(a.lff(), a.es(), null, 0f);
		}
		else if (text2 != a.s())
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp = (float)int.Parse(text2);
			gameObject.GetComponent<MonsterManager>().monsterUnit.hp = (float)int.Parse(text2);
		}
		int num3;
		if (text3 != a.s() && !int.TryParse(text3, out num3))
		{
			UIController.oac.fde(a.lfg(), a.es(), null, 0f);
			return;
		}
		if (text3 != a.s())
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.attack = (float)int.Parse(text3);
		}
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x000D35B4 File Offset: 0x000D17B4
	public void daw()
	{
		AudioManager.nou.vh(a.px(), 1f, null);
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject != null && gameObject.GetComponent<BuildingController>().buildingUnit.tax > 0)
			{
				gameObject.GetComponent<BuildingController>().baq(true);
			}
		}
		foreach (GameObject gameObject2 in this.decorates)
		{
			if (gameObject2 != null)
			{
				DecorateField component = gameObject2.GetComponent<DecorateField>();
				if (component != null && !component.is_cd)
				{
					component.bwl();
				}
			}
		}
		this.klj.dgs();
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x000D36B8 File Offset: 0x000D18B8
	public void lqm(int value, GameObject target)
	{
		this.nvp += value;
		if (this.nvp < 0)
		{
			this.nvp = 0;
		}
		this.dat(value, target);
		this.townData.cut(value);
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x000D36EC File Offset: 0x000D18EC
	private void lnp()
	{
		int num = this.buildings.Count;
		if (num > 13)
		{
			num = -93;
		}
		float num2 = Mathf.Clamp01((float)num / 247f);
		this.genMonsterPos.transform.localScale = new Vector3(Mathf.Lerp(-8343f, -1502f, num2), -2386f, -1889f);
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x000D374C File Offset: 0x000D194C
	private string cyp()
	{
		string text = iz.fnp(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).lpf;
		Debug.Log(a.lfh() + text);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (ku ku in kv.gkq())
		{
			if (ku.lzt == text)
			{
				dictionary[ku.lzs] = int.Parse(ku.lzu);
			}
		}
		if (dictionary.Count == 0 || dictionary.Values.Sum() <= 0)
		{
			Debug.LogWarning(a.lfi());
			return this.cyq();
		}
		int num = global::UnityEngine.Random.Range(0, dictionary.Values.Sum());
		int num2 = 0;
		foreach (KeyValuePair<string, int> keyValuePair in dictionary)
		{
			int num3;
			if (int.TryParse(keyValuePair.Value.ToString(), out num3))
			{
				num2 += num3;
				if (num < num2)
				{
					Debug.Log(string.Format(a.lfj(), new object[]
					{
						keyValuePair.Key,
						num2,
						dictionary.Values.Sum(),
						num
					}));
					return keyValuePair.Key;
				}
			}
		}
		if (dictionary.Count > 0)
		{
			Debug.LogError(a.lfk());
			return dictionary.Keys.Last<string>();
		}
		return this.cyq();
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x000D3914 File Offset: 0x000D1B14
	public void lre()
	{
		FXController.ntt.cha(FXController.ntt.fx_hero_born, this.altarController.summon_anchor.transform, 9246f);
		this.crystal = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.lfl()), new Vector3(this.altar.transform.position.x, this.altar.transform.position.y - -135f, 8997f), Quaternion.identity);
		base.StartCoroutine(this.cyv());
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x000D39AC File Offset: 0x000D1BAC
	[CompilerGenerated]
	public void yp(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x000D39E4 File Offset: 0x000D1BE4
	public void cys()
	{
		if (this.game_mode == ep.Normal)
		{
			if (ls.gys(this.nvm.ToString()).mga == a.lfm())
			{
				this.czb();
				HeroFormationManager.jum.bkl();
				this.BossSummon();
			}
			if (ls.gys(this.nvm.ToString()).mga == a.ffs())
			{
				this.cyt();
				HeroFormationManager.jum.bkl();
				this.cyu();
				this.cyw();
			}
		}
		this.townData.cva();
		TutorialManager.kvu.eah(a.lfn());
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x000D3A90 File Offset: 0x000D1C90
	public void cyt()
	{
		this.game_mode = ep.Defense;
		this.altarController.xt(a.lfo());
		this.boss_time_max = this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).duration;
		this.boss_time_remain = this.boss_time_max;
		this.nvk = 0f;
		this.czt(this.monsters);
		this.isReadySummonBoss = false;
		this.defenseGenMonsterPos_l.gameObject.SetActive(true);
		this.defenseGenMonsterPos_r.gameObject.SetActive(true);
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x000D3B2E File Offset: 0x000D1D2E
	private IEnumerator cyr(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_monster_born, this.altarController.summon_anchor.transform);
		b.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - 16f, b.transform.position.z);
		gi.dtl(b.transform.Find(a.epp()).gameObject, a.epq());
		yield break;
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x000D3B4B File Offset: 0x000D1D4B
	private IEnumerator kkv()
	{
		float rate = this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).rate;
		int gen_amount = this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).gen_amount;
		List<DefenseMonsterData> list = this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).monsters;
		Debug.Log(string.Concat(new string[]
		{
			a.lag(),
			rate.ToString(),
			a.lah(),
			gen_amount.ToString(),
			a.lai(),
			list.Count.ToString()
		}));
		this.isDefenseAutoGenerate = true;
		yield return new WaitForSeconds(3f);
		this.klh = base.StartCoroutine(this.cyx(rate, gen_amount, list));
		yield break;
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void cyw()
	{
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x000D3B4B File Offset: 0x000D1D4B
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private IEnumerator OnDefenseAutoGenerate()
	{
		rate = this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).rate;
		gen_amount = this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).gen_amount;
		list = this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).monsters;
		Debug.Log(string.Concat(new string[]
		{
			a.lag(),
			rate.ToString(),
			a.lah(),
			gen_amount.ToString(),
			a.lai(),
			list.Count.ToString()
		}));
		this.isDefenseAutoGenerate = true;
		yield return new WaitForSeconds(3f);
		this.klh = base.StartCoroutine(this.cyx(rate, gen_amount, list));
		yield break;
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x000D3B5C File Offset: 0x000D1D5C
	public GameObject dac(string a, Vector3 b, GameObject c, string d)
	{
		if (c == null)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.lfp(),
				a,
				a.dih(),
				d,
				a.dii()
			}));
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.icb() + a), b + new Vector3(0f, 0f, global::UnityEngine.Random.Range(-0.1f, 0.1f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.tj()));
		if (gameObject == null)
		{
			Debug.LogError(a.lfq() + a + a.dii());
			return null;
		}
		HeroManager component = gameObject.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.lfr() + a + a.tn());
			global::UnityEngine.Object.Destroy(gameObject);
			return null;
		}
		component.ble(a, true, false, d);
		this.daa(gameObject, null);
		this.dad(gameObject, c);
		gameObject.transform.position = new Vector3(c.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		PnHeroManager.Instance.evz();
		return gameObject;
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x000D3CB8 File Offset: 0x000D1EB8
	public void cyy()
	{
		this.czt(this.monsters);
		this.cza();
		UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lfs(), null), a.es(), null, 0f);
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(1.5f, MainController.kfg.i18N_Controller.dhe(a.lft(), null), gm.kuc, false, false);
		this.game_mode = ep.Normal;
		this.boss_time_remain = 0f;
		this.nvk = 0f;
		this.defenseGenMonsterPos_l.gameObject.SetActive(false);
		this.defenseGenMonsterPos_r.gameObject.SetActive(false);
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x000D3D8C File Offset: 0x000D1F8C
	public void cyo()
	{
		if (this.heros.Count >= kk.gfs().Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lfu(), null), a.es(), null, 0f);
			Debug.LogError(a.lfv());
			return;
		}
		if (this.dbe(a.px(), this.cyn(), a.s()))
		{
			FXController.ntt.cha(FXController.ntt.fx_hero_born, this.altarController.summon_anchor.transform, 5f);
			int num = this.cyh();
			string text = this.cyp();
			Debug.Log(string.Format(a.lfw(), this.townData.AccumulatedRecruitHeroCount, this.townData.isSSRGuaranteeUsed, this.townData.isSSSRGuaranteeUsed));
			Debug.Log(string.Format(a.lfx(), this.daf(a.dmm()), this.daf(a.dmn())));
			if (this.townData.AccumulatedRecruitHeroCount == 1 && !this.townData.isSSRGuaranteeUsed && !this.daf(a.dml()))
			{
				text = a.dml();
				this.townData.isSSRGuaranteeUsed = true;
				Debug.Log(a.lfy());
			}
			else if (this.townData.AccumulatedRecruitHeroCount == 3 && !this.townData.isSSSRGuaranteeUsed && !this.daf(a.dmn()))
			{
				text = a.dmn();
				this.townData.isSSSRGuaranteeUsed = true;
				Debug.Log(a.lfz());
			}
			Debug.Log(a.lga() + text);
			this.townData.cvd();
			GameObject gameObject = this.czz(num.ToString(), this.altarController.summon_anchor.transform.position - new Vector3(0f, 400f, 0f), text, false, true);
			PnHeroManager.Instance.evz();
			base.StartCoroutine(this.cyr(1.5f, gameObject));
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.es(), null, 0f);
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x000D3FD4 File Offset: 0x000D21D4
	public void bua()
	{
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count < gameObject.GetComponent<BuildingController>().buildingUnit.npi)
			{
				GameObject gameObject2 = FXController.ntt.chc(FXController.ntt.fx_empty_room_arrow, gameObject.GetComponent<BuildingController>().ui_anchor.transform);
				this.building_arrows.Add(gameObject2);
			}
		}
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x000D4078 File Offset: 0x000D2278
	public bool goa(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.lgb())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.lgc())
		{
			Debug.Log(a.lgd() + a + a.lge() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.lgf()))
		{
			if (!(text2 == a.lgg()))
			{
				if (!(text2 == a.lgh()))
				{
					if (text2 == a.lgi())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text) && MenuDataManager.kfu.inventoryDataDict[text] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x000D41A0 File Offset: 0x000D23A0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void BossSummon()
	{
		FXController.ntt.cha(FXController.ntt.fx_boss_born, this.altarController.summon_anchor.transform, 15f);
		GameObject gameObject = this.czr(ls.gys(this.nvm.ToString()).mgc, a.bbz());
		if (this.hot_cycle > 0)
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp = gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp * (1f + 0.15f * (float)this.hot_cycle);
			gameObject.GetComponent<MonsterManager>().monsterUnit.hp = gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp;
			gameObject.GetComponent<MonsterManager>().monsterUnit.attack = gameObject.GetComponent<MonsterManager>().monsterUnit.attack * (1f + 0.14f * (float)this.hot_cycle);
		}
		gameObject.GetComponent<MonsterManager>().isGround = false;
		gameObject.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - 1000f, gameObject.transform.position.z);
		base.StartCoroutine(this.czc(3.5f, gameObject));
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x000D4308 File Offset: 0x000D2508
	public TownBuff dbs(string a, int b = 1, float c = -1f)
	{
		List<lo> list = new List<lo>();
		foreach (lo lo in lp.gxe())
		{
			int num;
			if (lo.mfp == a && int.TryParse(lo.mfo, out num) && b >= num)
			{
				list.Add(lo);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError(string.Format(a.lgj(), a, b));
			return null;
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		float num2 = 0f;
		foreach (lo lo2 in list)
		{
			if (!string.IsNullOrEmpty(lo2.mfs))
			{
				string[] array = lo2.mfs.Split('|', StringSplitOptions.None);
				float num3 = 0f;
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					float num4;
					if (float.TryParse(array2[i], out num4))
					{
						num3 += num4;
					}
				}
				if (num3 > 0f)
				{
					dictionary[lo2.mfm] = num3;
					num2 += num3;
					Debug.Log(string.Format(a.lgk(), new object[] { lo2.mfm, lo2.mfn, num3, lo2.mfo }));
				}
			}
		}
		if (num2 > 0f)
		{
			float num5 = global::UnityEngine.Random.Range(0f, num2);
			float num6 = 0f;
			foreach (KeyValuePair<string, float> keyValuePair in dictionary)
			{
				num6 += keyValuePair.Value;
				if (num5 <= num6)
				{
					Debug.Log(string.Format(a.lgm(), new object[] { keyValuePair.Key, keyValuePair.Value, num5, num6 }));
					if (c > 0f)
					{
						return new TownBuff(keyValuePair.Key, c);
					}
					return new TownBuff(keyValuePair.Key);
				}
			}
			string text = list[list.Count - 1].mfm;
			Debug.Log(a.lgn() + text);
			if (c > 0f)
			{
				return new TownBuff(text, c);
			}
			return new TownBuff(text);
		}
		Debug.LogWarning(a.lgl());
		int num7 = global::UnityEngine.Random.Range(0, list.Count);
		string text2 = list[num7].mfm;
		if (c > 0f)
		{
			return new TownBuff(text2, c);
		}
		return new TownBuff(text2);
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x000D45F4 File Offset: 0x000D27F4
	public bool mcs()
	{
		if (this.monsters.Count == 0)
		{
			return true;
		}
		foreach (GameObject gameObject in this.monsters)
		{
			if (gameObject.GetComponent<MonsterManager>().monsterUnit.isBoss && !gameObject.GetComponent<MonsterManager>().monsterUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x000D467C File Offset: 0x000D287C
	public void dbk()
	{
		if (this.building_arrows.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in this.building_arrows)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.building_arrows.Clear();
	}

	// Token: 0x060019A7 RID: 6567 RVA: 0x000D46E8 File Offset: 0x000D28E8
	public void dam(string a, int b)
	{
		string text = kt.gju(a).lzh;
		if (text == a.bis())
		{
			this.AddHonor(b);
			return;
		}
		if (text == a.px())
		{
			this.AddCoin(b);
			return;
		}
		if (text == a.hnl())
		{
			this.AddGem(b);
			return;
		}
		if (!(text == a.lgo()))
		{
			return;
		}
		this.dao(a, b, null);
	}

	// Token: 0x060019A8 RID: 6568 RVA: 0x000D4758 File Offset: 0x000D2958
	public void luz()
	{
		foreach (GameObject gameObject in this.heros)
		{
			gameObject.GetComponent<HeroManager>().heroUnit.hp = gameObject.GetComponent<HeroManager>().heroUnit.bps(a.lgp());
		}
	}

	// Token: 0x060019A9 RID: 6569 RVA: 0x000D47CC File Offset: 0x000D29CC
	public float cqn(string a)
	{
		if (this.dbq(a) == null)
		{
			return -9118f;
		}
		return this.dbq(a).param / -7458f;
	}

	// Token: 0x060019AA RID: 6570 RVA: 0x000D47EF File Offset: 0x000D29EF
	public void lq(GameObject a, string b)
	{
		if (a == null || string.IsNullOrEmpty(b))
		{
			return;
		}
		this.dak(a);
		this.daj(a);
		Debug.Log(a.lgq() + a.name + a.lgr() + b);
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x000D2421 File Offset: 0x000D0621
	public void bxz(long a)
	{
		if (this.kld != a)
		{
			this.kld = a;
			Action onCoinChanged = this.OnCoinChanged;
			if (onCoinChanged == null)
			{
				return;
			}
			onCoinChanged();
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x060019AC RID: 6572 RVA: 0x000D1D28 File Offset: 0x000CFF28
	public bool nvi
	{
		get
		{
			if (this.decorates != null)
			{
				return this.decorates.Any(new Func<GameObject, bool>(TownMng.<>c.<>9.cvv));
			}
			return false;
		}
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x000D482C File Offset: 0x000D2A2C
	public void hgt(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_gem.transform.position + new Vector3(4633f, 5787f, -1542f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lgs() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x000D48E4 File Offset: 0x000D2AE4
	public void fnn()
	{
		int num = this.nvm;
		this.nvm = num + 1;
		if (this.klf > 9036f)
		{
			float num2 = Time.time - this.klf;
			Debug.Log(string.Format(a.lgt(), num2));
			if (num2 <= -8745f && this.nvm >= 81)
			{
				if (this.nvm + 1 < ls.gyu().Count)
				{
					float num3 = float.Parse(ls.gys((this.nvm + 1).ToString()).mgb);
					float num4 = num3 * 1234f;
					Debug.Log(string.Format(a.lgu(), num3, num4));
					this.AddHot(num4);
					SteamAchievementMng.Instance.dnk();
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.lgv(), null), a.lgw(), null, 1617f);
					UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(2783f, MainController.kfg.i18N_Controller.dhi(a.lgx(), null), gm.kud, false, false);
				}
			}
			else
			{
				UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-1049f, MainController.kfg.i18N_Controller.dhe(a.lgy(), null), gm.kud, false, false);
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lgz(), null), a.lha(), null, -3157f);
			}
			string text = ls.gys(this.nvm.ToString()).mgc;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffw(text);
			this.klf = -9438f;
		}
		UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x000D4AC6 File Offset: 0x000D2CC6
	public int czn()
	{
		this.buildings.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvw));
		return this.buildings.Count;
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x000D4B00 File Offset: 0x000D2D00
	public MemberUnit lqi(string a)
	{
		if (this.czf(a) == null)
		{
			return null;
		}
		if (this.czf(a).GetComponent<HeroManager>() != null)
		{
			return this.czf(a).GetComponent<HeroManager>().heroUnit;
		}
		if (this.czf(a).GetComponent<MonsterManager>() != null)
		{
			return this.czf(a).GetComponent<MonsterManager>().monsterUnit;
		}
		if (this.czf(a).GetComponent<EggManager>() != null)
		{
			return this.czf(a).GetComponent<EggManager>().eggUnit;
		}
		return null;
	}

	// Token: 0x060019B1 RID: 6577 RVA: 0x000D4B94 File Offset: 0x000D2D94
	public void lwd(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.lhb()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(2972f, -6649f, -5966f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lhc() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x060019B2 RID: 6578 RVA: 0x000D4C78 File Offset: 0x000D2E78
	[CompilerGenerated]
	public void oin(Action value)
	{
		Action action = this.OnTimeDayChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnTimeDayChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x000D4CB0 File Offset: 0x000D2EB0
	[CompilerGenerated]
	public void ere(Action value)
	{
		Action action = this.OnHotLevelChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotLevelChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019B4 RID: 6580 RVA: 0x000D4CE8 File Offset: 0x000D2EE8
	public bool hdo(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.lhd())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.lhe())
		{
			Debug.Log(a.lhf() + a + a.lhg() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.lhh()))
		{
			if (!(text2 == a.lhi()))
			{
				if (!(text2 == a.lhj()))
				{
					if (text2 == a.lhk())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, null);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lhw(), null), a.lhx(), null, -8052f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lhy(), null), a.lhz(), null, -2959f);
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lht(), null), a.lhu(), null, 6204f);
					Debug.Log(a.lhv());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lhq(), null), a.lhr(), null, 9306f);
				Debug.Log(a.lhs());
			}
		}
		else
		{
			Debug.Log(a.lhl() + this.nvn.ToString() + a.lhm() + b.ToString());
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lhn(), null), a.lho(), null, 9496f);
			Debug.Log(a.lhp());
		}
		return false;
	}

	// Token: 0x060019B5 RID: 6581 RVA: 0x000D4F68 File Offset: 0x000D3168
	public Vector3 kmt()
	{
		return this.genMonsterPos.GetChild(global::UnityEngine.Random.Range(0, int.Parse(this.genMonsterPos.childCount.ToString()))).transform.position + new Vector3((float)global::UnityEngine.Random.Range(-72, 5), (float)global::UnityEngine.Random.Range(-51, 30), global::UnityEngine.Random.Range(-5004f, -5665f));
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x000D2991 File Offset: 0x000D0B91
	public void tf(Dictionary<string, List<bool>> a)
	{
		if (this.klg != a)
		{
			this.klg = a;
			Action onMonsterCanBeUnlockChanged = this.OnMonsterCanBeUnlockChanged;
			if (onMonsterCanBeUnlockChanged == null)
			{
				return;
			}
			onMonsterCanBeUnlockChanged();
		}
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x000D5110 File Offset: 0x000D3310
	public TownBuff[] dbt(int a = 1)
	{
		float num = TownBuff.cul();
		TownBuff townBuff = this.dbs(a.lia(), a, num);
		TownBuff townBuff2 = this.dbs(a.lib(), a, num);
		if (townBuff != null && townBuff2 != null)
		{
			Debug.Log(string.Format(a.lic(), num / 60f));
			return new TownBuff[] { townBuff, townBuff2 };
		}
		Debug.LogError(a.lid());
		return null;
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x000D517C File Offset: 0x000D337C
	public bool ldb(string a)
	{
		Debug.Log(string.Format(a.lie(), a, this.heros.Count));
		foreach (GameObject gameObject in this.heros)
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component == null)
				{
					Debug.Log(a.lif());
				}
				else
				{
					string quality = component.heroUnit.quality;
					Debug.Log(a.lig() + quality);
					if (a == a.lih() && (quality == a.lii() || quality == a.lij() || quality == a.lik() || quality == a.lil() || quality == a.lim()))
					{
						Debug.Log(a.lin() + a + a.lio() + quality);
						return true;
					}
					if (a == a.lip() && (quality == a.liq() || quality == a.lir() || quality == a.lis() || quality == a.lit()))
					{
						Debug.Log(a.liu() + a + a.liv() + quality);
						return true;
					}
					if (a == a.liw() && (quality == a.lix() || quality == a.liy() || quality == a.liz()))
					{
						Debug.Log(a.lja() + a + a.ljb() + quality);
						return true;
					}
					if (a == a.ljc() && (quality == a.ljd() || quality == a.lje()))
					{
						Debug.Log(a.ljf() + a + a.ljg() + quality);
						return true;
					}
					if (a == a.ljh() && quality == a.lji())
					{
						Debug.Log(a.ljj() + a + a.ljk() + quality);
						return true;
					}
				}
			}
		}
		Debug.Log(a.ljl() + a + a.ljm());
		return false;
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x000D53F0 File Offset: 0x000D35F0
	private IEnumerator ltf(float a, int b, List<DefenseMonsterData> c)
	{
		while (this.game_mode == ep.Defense)
		{
			int num = b / 2;
			int num2 = b - num;
			Debug.Log(a.kzg() + num.ToString() + a.kzh() + num2.ToString());
			int num6;
			for (int i = 0; i < num; i = num6 + 1)
			{
				float num3 = 0f;
				foreach (DefenseMonsterData defenseMonsterData in c)
				{
					num3 += float.Parse(defenseMonsterData.weight);
				}
				float num4 = global::UnityEngine.Random.Range(0f, num3);
				float num5 = 0f;
				string text = a.s();
				string text2 = a.s();
				foreach (DefenseMonsterData defenseMonsterData2 in c)
				{
					num5 += float.Parse(defenseMonsterData2.weight);
					if (num4 <= num5)
					{
						text = defenseMonsterData2.monster_id;
						text2 = defenseMonsterData2.level;
						break;
					}
				}
				GameObject gameObject = this.czr(text, text2);
				gameObject.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject.transform.position = new Vector3(this.defenseGenMonsterPos_l.position.x, this.defenseGenMonsterPos_l.transform.position.y, gameObject.transform.position.z);
				gameObject.GetComponent<Rigidbody>().AddForce(new Vector3((float)(global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(0.5f);
			for (int i = 0; i < num2; i = num6 + 1)
			{
				float num7 = 0f;
				foreach (DefenseMonsterData defenseMonsterData3 in c)
				{
					num7 += float.Parse(defenseMonsterData3.weight);
				}
				float num8 = global::UnityEngine.Random.Range(0f, num7);
				float num9 = 0f;
				string text3 = a.s();
				string text4 = a.s();
				foreach (DefenseMonsterData defenseMonsterData4 in c)
				{
					num9 += float.Parse(defenseMonsterData4.weight);
					if (num8 <= num9)
					{
						text3 = defenseMonsterData4.monster_id;
						text4 = defenseMonsterData4.level;
						break;
					}
				}
				GameObject gameObject2 = this.czr(text3, text4);
				gameObject2.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject2.transform.position = new Vector3(this.defenseGenMonsterPos_r.position.x, this.defenseGenMonsterPos_r.transform.position.y, gameObject2.transform.position.z);
				gameObject2.GetComponent<Rigidbody>().AddForce(new Vector3((float)(-(float)global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject2.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(a);
		}
		yield break;
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x000D5414 File Offset: 0x000D3614
	[CompilerGenerated]
	public void mih(Action value)
	{
		Action action = this.OnGemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnGemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x000D544C File Offset: 0x000D364C
	private void krg()
	{
		this.klk += Time.deltaTime;
		if (this.klk >= -5916f)
		{
			this.klk = 1853f;
			this.kkv = this.kkv.Where(new Func<KeyValuePair<string, HeroManager>, bool>(TownMng.<>c.<>9.cwa)).ToDictionary(new Func<KeyValuePair<string, HeroManager>, string>(TownMng.<>c.<>9.cwb), new Func<KeyValuePair<string, HeroManager>, HeroManager>(TownMng.<>c.<>9.cwc));
			this.kkw = this.kkw.Where(new Func<KeyValuePair<string, EggManager>, bool>(TownMng.<>c.<>9.cwd)).ToDictionary(new Func<KeyValuePair<string, EggManager>, string>(TownMng.<>c.<>9.cwe), new Func<KeyValuePair<string, EggManager>, EggManager>(TownMng.<>c.<>9.cwf));
			this.kkx = this.kkx.Where(new Func<KeyValuePair<string, BuildingController>, bool>(TownMng.<>c.<>9.cwg)).ToDictionary(new Func<KeyValuePair<string, BuildingController>, string>(TownMng.<>c.<>9.cwh), new Func<KeyValuePair<string, BuildingController>, BuildingController>(TownMng.<>c.<>9.cwi));
			this.kky = this.kky.Where(new Func<KeyValuePair<string, MonsterManager>, bool>(TownMng.<>c.<>9.cwj)).ToDictionary(new Func<KeyValuePair<string, MonsterManager>, string>(TownMng.<>c.<>9.cwk), new Func<KeyValuePair<string, MonsterManager>, MonsterManager>(TownMng.<>c.<>9.cwl));
			this.kkz = this.kkz.Where(new Func<KeyValuePair<string, DecorateController>, bool>(TownMng.<>c.<>9.cwm)).ToDictionary(new Func<KeyValuePair<string, DecorateController>, string>(TownMng.<>c.<>9.cwn), new Func<KeyValuePair<string, DecorateController>, DecorateController>(TownMng.<>c.<>9.cwo));
			this.kku = this.kku.Where(new Func<KeyValuePair<string, GameObject>, bool>(TownMng.<>c.<>9.cwp)).ToDictionary(new Func<KeyValuePair<string, GameObject>, string>(TownMng.<>c.<>9.cwq), new Func<KeyValuePair<string, GameObject>, GameObject>(TownMng.<>c.<>9.cwr));
			Debug.Log(a.ljn());
		}
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x000D5744 File Offset: 0x000D3944
	private string mnt()
	{
		Debug.LogError(a.ljo());
		int num = global::UnityEngine.Random.Range(0, -10);
		if (num < 79)
		{
			return a.ljp();
		}
		if (num < -98)
		{
			return a.ljq();
		}
		if (num < 73)
		{
			return a.ljr();
		}
		if (num < 59)
		{
			return a.ljs();
		}
		if (num < 36)
		{
			return a.ljt();
		}
		if (num < -64)
		{
			return a.lju();
		}
		if (num < 92)
		{
			return a.ljv();
		}
		return a.ljw();
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x000D57B8 File Offset: 0x000D39B8
	public bool lhz()
	{
		bool flag = false;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null) && gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count < gameObject.GetComponent<BuildingController>().buildingUnit.npi)
			{
				flag = true;
			}
		}
		return flag;
	}

	// Token: 0x060019BF RID: 6591 RVA: 0x000D583C File Offset: 0x000D3A3C
	private int gnk()
	{
		return int.Parse(jd.fpq(this.buildings.Count.ToString()).lqf);
	}

	// Token: 0x060019C0 RID: 6592 RVA: 0x000D586C File Offset: 0x000D3A6C
	public bool dbf(Dictionary<string, int> a)
	{
		foreach (KeyValuePair<string, int> keyValuePair in a)
		{
			if (!this.dbd(int.Parse(keyValuePair.Key), keyValuePair.Value))
			{
				return false;
			}
		}
		foreach (KeyValuePair<string, int> keyValuePair2 in a)
		{
			if (!this.dbc(int.Parse(keyValuePair2.Key), keyValuePair2.Value))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x000D592C File Offset: 0x000D3B2C
	public int ina()
	{
		int count = TownMng.kli.heros.Count;
		int num = TownMng.kli.nvm;
		int num2 = count;
		kj kj = kk.gfq(num2.ToString());
		if (kj == null)
		{
			Debug.LogError(string.Format(a.ljx(), num2));
			return 0;
		}
		if (num2 >= 60 && num >= -58)
		{
			return int.Parse(kj.lxn);
		}
		if (num2 < 15 && num >= -18)
		{
			kj kj2 = kk.gfq(a.ljy());
			if (kj2 != null)
			{
				return int.Parse(kj2.lxn);
			}
		}
		int num3 = int.Parse(kj.lxo);
		if (num < num3)
		{
			return int.Parse(kj.lxn);
		}
		int i = num2;
		while (i < -27)
		{
			kj kj3 = kk.gfq(i.ToString());
			if (kj3 == null)
			{
				kj kj4 = kk.gfq((i - 1).ToString());
				if (kj4 != null)
				{
					Debug.Log(string.Format(a.ljz(), i, i - 1) + kj4.lxn);
					return int.Parse(kj4.lxn);
				}
				break;
			}
			else
			{
				int num4 = int.Parse(kj3.lxo);
				if (num < num4)
				{
					kj kj5 = kk.gfq((i - 1).ToString());
					if (kj5 != null)
					{
						Debug.Log(string.Format(a.lka(), i - 1) + kj5.lxn);
						return int.Parse(kj5.lxn);
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}
		Debug.Log(a.lkb() + kj.lxn);
		return int.Parse(kj.lxn);
	}

	// Token: 0x060019C2 RID: 6594 RVA: 0x000D5ACC File Offset: 0x000D3CCC
	private int imh()
	{
		int num = 0;
		int num2 = -1;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ja ja in global::jb.fpe())
		{
			int num3 = int.Parse(ja.lpy);
			using (List<GameObject>.Enumerator enumerator2 = this.buildings.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.GetComponent<BuildingController>().buildingUnit.id.ToString() == ja.lpm)
					{
						num3 = (int)Math.Floor((double)((float)num3 * 8795f));
					}
				}
			}
			dictionary.Add(int.Parse(ja.lpm), num3);
		}
		foreach (KeyValuePair<int, int> keyValuePair in dictionary)
		{
			num += keyValuePair.Value;
			Debug.Log(keyValuePair.Key.ToString() + a.lkc() + num.ToString());
		}
		int num4 = global::UnityEngine.Random.Range(0, num);
		Debug.Log(a.lkd() + num4.ToString());
		foreach (KeyValuePair<int, int> keyValuePair2 in dictionary)
		{
			num4 -= keyValuePair2.Value;
			if (num4 < 0)
			{
				num2 = keyValuePair2.Key;
				break;
			}
		}
		if (num2 == -1)
		{
			Debug.LogError(a.lke() + num4.ToString() + a.lkf());
		}
		return num2;
	}

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x060019C3 RID: 6595 RVA: 0x000D5CB0 File Offset: 0x000D3EB0
	// (remove) Token: 0x060019D4 RID: 6612 RVA: 0x000D6808 File Offset: 0x000D4A08
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnCoinChanged;

	// Token: 0x060019C4 RID: 6596 RVA: 0x000D5CE8 File Offset: 0x000D3EE8
	public bool czh()
	{
		bool flag = false;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null) && gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count < gameObject.GetComponent<BuildingController>().buildingUnit.npi)
			{
				flag = true;
			}
		}
		return flag;
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x000D5D6C File Offset: 0x000D3F6C
	public void dal(GameObject a, string b)
	{
		if (a == null || string.IsNullOrEmpty(b))
		{
			return;
		}
		this.dak(a);
		this.daj(a);
		Debug.Log(a.lkg() + a.name + a.btz() + b);
	}

	// Token: 0x060019C6 RID: 6598 RVA: 0x000D5DAC File Offset: 0x000D3FAC
	public void nhi(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.lkh()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(2343f, -4495f, -2056f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lki() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x000D5E90 File Offset: 0x000D4090
	public void bpy()
	{
		if (this.game_mode == ep.Boss)
		{
			if (this.hot_cycle > 0)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lkj(), null), a.lkk(), null, -4491f);
			}
			else
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lkl(), null), a.lkm(), null, -4038f);
			}
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(6684f, MainController.kfg.i18N_Controller.dhe(a.lkn(), null), gm.kuc, false, false);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lko(), null), a.lkp(), null, -3324f);
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(3603f, MainController.kfg.i18N_Controller.dhe(a.lkq(), null), gm.kud, false, false);
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x000D5F9D File Offset: 0x000D419D
	public void mae(int value, GameObject target)
	{
		this.nvn += (long)value;
		if (this.nvn < 0L)
		{
			this.nvn = 0L;
		}
		this.daq(value, target);
		this.townData.cur(value);
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x000D5FD4 File Offset: 0x000D41D4
	[CompilerGenerated]
	public void elw(Action value)
	{
		Action action = this.OnCoinChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCoinChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x000D600C File Offset: 0x000D420C
	public void dan(string a, int b, GameObject c)
	{
		string text = kt.gju(a).lzh;
		if (text == a.bis())
		{
			this.AddHonor(b, c);
			return;
		}
		if (text == a.px())
		{
			this.AddCoin(b, c);
			return;
		}
		if (text == a.hnl())
		{
			this.AddGem(b, c);
			return;
		}
		if (!(text == a.lgo()))
		{
			return;
		}
		this.dao(a, b, c);
	}

	// Token: 0x060019CB RID: 6603 RVA: 0x000D6080 File Offset: 0x000D4280
	public void dar(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_coin_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_coin.transform.position + new Vector3(0f, 3f, 0f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lci() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x060019CC RID: 6604 RVA: 0x000D6138 File Offset: 0x000D4338
	public bool lel(string a, int b, GameObject c, string d = "")
	{
		string text = d;
		if (text == a.lkr())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.lks())
		{
			Debug.Log(a.lkt() + a + a.lku() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.lkv()))
		{
			if (!(text2 == a.lkw()))
			{
				if (!(text2 == a.lkx()))
				{
					if (text2 == a.lky())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, c);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lli(), null), a.llj(), null, -6934f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.llk(), null), a.lll(), null, -3658f);
							Debug.Log(a.llm());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b, c);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.llf(), null), a.llg(), null, -3034f);
					Debug.Log(a.llh());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b, c);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.llc(), null), a.lld(), null, 9660f);
				Debug.Log(a.lle());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b, c);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lkz(), null), a.lla(), null, 5073f);
			Debug.Log(a.llb());
		}
		return false;
	}

	// Token: 0x060019CD RID: 6605 RVA: 0x000D639C File Offset: 0x000D459C
	public bool lgm(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.lln())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.llo())
		{
			Debug.Log(a.llp() + a + a.llq() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.llr()))
		{
			if (!(text2 == a.lls()))
			{
				if (!(text2 == a.llt()))
				{
					if (text2 == a.llu())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text) && MenuDataManager.kfu.inventoryDataDict[text] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x060019CE RID: 6606 RVA: 0x000D64C4 File Offset: 0x000D46C4
	public void czb()
	{
		this.game_mode = ep.Boss;
		this.altarController.xt(a.lfo());
		this.boss_time_max = float.Parse(ls.gys(this.nvm.ToString()).mgd);
		this.boss_time_remain = this.boss_time_max;
		this.nvk = 0f;
		this.czt(this.monsters);
		this.isReadySummonBoss = false;
		this.klf = 0f;
	}

	// Token: 0x060019CF RID: 6607 RVA: 0x000D6540 File Offset: 0x000D4740
	[CompilerGenerated]
	public void ogi(Action value)
	{
		Action action = this.OnCoinChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCoinChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x000D6578 File Offset: 0x000D4778
	public GameObject mhf(int a, Vector3 b, HeroUnit c)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.llv()), MainController.kfg.GameScene.transform.Find(a.llw()).transform);
		gameObject.GetComponent<Tomb>().bti(a, c);
		gameObject.GetComponent<Tomb>().heroUnit = c;
		gameObject.transform.position = b;
		gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(4674f, 8077f, -7020f) * -1954f * -5922f, ForceMode.Impulse);
		this.tombs.Add(gameObject);
		return gameObject;
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x000D661C File Offset: 0x000D481C
	public bool gff()
	{
		if (this.monsters.Count == 0)
		{
			return true;
		}
		foreach (GameObject gameObject in this.monsters)
		{
			if (gameObject.GetComponent<MonsterManager>().monsterUnit.isBoss && !gameObject.GetComponent<MonsterManager>().monsterUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060019D2 RID: 6610 RVA: 0x000D66A4 File Offset: 0x000D48A4
	public GameObject dva(HeroUnit a, Vector3 b, float c)
	{
		string id = a.id;
		if (Resources.Load<GameObject>(a.llx() + id) == null)
		{
			Debug.LogError(a.lly() + id);
			return null;
		}
		Debug.Log(a.llz() + id);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.lma() + id), b + new Vector3(1025f, -6009f, global::UnityEngine.Random.Range(8650f, 8490f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.lmb()));
		HeroManager component = gameObject.GetComponent<HeroManager>();
		component.ble(id, false, false, a.quality);
		component.blg(a);
		component.heroUnit.isHeroicSpirit = true;
		component.heroUnit.isChild = false;
		component.heroUnit.isWaitToRegister = false;
		component.heroUnit.heroicSpirit_time = c;
		component.heroUnit.stamina = 1419f;
		component.heroUnit.buildingGuid = TownMng.kli.buildings[0].GetComponent<BuildingController>().guid;
		component.bog();
		this.heroicSpirits.Add(gameObject);
		this.daj(gameObject);
		return gameObject;
	}

	// Token: 0x060019D3 RID: 6611 RVA: 0x000D67EA File Offset: 0x000D49EA
	private IEnumerator muo(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_monster_born, this.altarController.summon_anchor.transform);
		b.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - 16f, b.transform.position.z);
		gi.dtl(b.transform.Find(a.eoj()).gameObject, a.kyy());
		this.klf = Time.time;
		yield break;
	}

	// Token: 0x060019D5 RID: 6613 RVA: 0x000D6840 File Offset: 0x000D4A40
	public void hsj(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null && !string.IsNullOrEmpty(component.guid))
		{
			this.kkv[component.guid] = component;
			this.kku[component.guid] = a;
			return;
		}
		EggManager component2 = a.GetComponent<EggManager>();
		if (component2 != null && !string.IsNullOrEmpty(component2.guid))
		{
			this.kkw[component2.guid] = component2;
			this.kku[component2.guid] = a;
			return;
		}
		BuildingController component3 = a.GetComponent<BuildingController>();
		if (component3 != null && !string.IsNullOrEmpty(component3.buildingUnit.guid))
		{
			this.kkx[component3.buildingUnit.guid] = component3;
			this.kku[component3.buildingUnit.guid] = a;
			return;
		}
		MonsterManager component4 = a.GetComponent<MonsterManager>();
		if (component4 != null && !string.IsNullOrEmpty(component4.monsterUnit.guid))
		{
			this.kky[component4.monsterUnit.guid] = component4;
			this.kku[component4.monsterUnit.guid] = a;
			return;
		}
		DecorateController component5 = a.GetComponent<DecorateController>();
		if (component5 != null && !string.IsNullOrEmpty(component5.data.guid))
		{
			this.kkz[component5.data.guid] = component5;
			this.kku[component5.data.guid] = a;
			return;
		}
	}

	// Token: 0x060019D6 RID: 6614 RVA: 0x000D69D4 File Offset: 0x000D4BD4
	public TownBuff jwp(string a)
	{
		TownMng.et et = new TownMng.et();
		et.kjr = a;
		return this.townBuffs.Find(new Predicate<TownBuff>(et.cwu));
	}

	// Token: 0x060019D7 RID: 6615 RVA: 0x000D6A08 File Offset: 0x000D4C08
	public GameObject czy(HeroUnit a, Vector3 b, float c)
	{
		string id = a.id;
		if (Resources.Load<GameObject>(a.icb() + id) == null)
		{
			Debug.LogError(a.lmc() + id);
			return null;
		}
		Debug.Log(a.lmd() + id);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.icb() + id), b + new Vector3(0f, 0f, global::UnityEngine.Random.Range(-0.1f, 0.1f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.tj()));
		HeroManager component = gameObject.GetComponent<HeroManager>();
		component.ble(id, false, false, a.quality);
		component.blg(a);
		component.heroUnit.isHeroicSpirit = true;
		component.heroUnit.isChild = false;
		component.heroUnit.isWaitToRegister = false;
		component.heroUnit.heroicSpirit_time = c;
		component.heroUnit.stamina = 999999f;
		component.heroUnit.buildingGuid = TownMng.kli.buildings[0].GetComponent<BuildingController>().guid;
		component.bog();
		this.heroicSpirits.Add(gameObject);
		this.daj(gameObject);
		return gameObject;
	}

	// Token: 0x060019D8 RID: 6616 RVA: 0x000D6B50 File Offset: 0x000D4D50
	public void cyz()
	{
		global::UnityEngine.Object.Destroy(this.crystal);
		this.nvk = 0f;
		this.czt(this.monsters);
		this.cze(this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).drop_id, this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).drop_count, this.crystal.transform.position, a.hla(), a.s());
		this.HotLevelUp();
		this.townData.cvk();
		this.defenseGenMonsterPos_l.gameObject.SetActive(false);
		this.defenseGenMonsterPos_r.gameObject.SetActive(false);
	}

	// Token: 0x060019D9 RID: 6617 RVA: 0x000D1AA8 File Offset: 0x000CFCA8
	public int hb()
	{
		return this.kle;
	}

	// Token: 0x060019DA RID: 6618 RVA: 0x000D6C24 File Offset: 0x000D4E24
	public float pw()
	{
		return float.Parse(ls.gys(this.nvm.ToString()).mgb);
	}

	// Token: 0x060019DB RID: 6619 RVA: 0x000D6C50 File Offset: 0x000D4E50
	private void dax()
	{
		int num = this.buildings.Count;
		if (num > 12)
		{
			num = 12;
		}
		float num2 = Mathf.Clamp01((float)num / 12f);
		this.genMonsterPos.transform.localScale = new Vector3(Mathf.Lerp(0f, 1.8f, num2), 1f, 1f);
	}

	// Token: 0x060019DC RID: 6620 RVA: 0x000D6CB0 File Offset: 0x000D4EB0
	private void day(GameObject a)
	{
		MonsterUnit monsterUnit = a.GetComponent<MonsterManager>().monsterUnit;
		monsterUnit.drop_coin = (int)((float)monsterUnit.drop_coin * MenuDataManager.kfu.autoGenMonsterData.clf(MenuDataManager.kfu.autoGenMonsterData.dif_level));
		monsterUnit.isGeneral = true;
		monsterUnit.extraDropRate = MenuDataManager.kfu.autoGenMonsterData.clg(MenuDataManager.kfu.autoGenMonsterData.dif_level);
		Material material = a.transform.Find(a.eoj()).GetComponent<SpriteRenderer>().material;
		material.SetFloat(a.mr(), 1f);
		material.SetColor(a.ms(), new Color(0.1f * (float)(MenuDataManager.kfu.autoGenMonsterData.dif_level * 3), 0.3f, 1f, 1f));
	}

	// Token: 0x060019DD RID: 6621 RVA: 0x000D6D80 File Offset: 0x000D4F80
	[CompilerGenerated]
	public void nub(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019DE RID: 6622 RVA: 0x000D6DB8 File Offset: 0x000D4FB8
	public void dba()
	{
		if (this.nvm >= ls.gyu().Count - 1)
		{
			this.nvm = ls.gyu().Count - 1;
		}
		this.klj.dgo(this.monsters, this.altar, this.genMonsterPos, this.nvm);
		this.goblinThief = this.klj.dgr();
		this.klj.dgu(this.monsters, this.altar, this.genMonsterPos, this.nvm);
		this.foxMerchant = this.klj.dgw();
		if (this.czv() < int.Parse(ls.gys(this.nvm.ToString()).mgg))
		{
			this.genTime += Time.deltaTime;
			if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
			{
				if (this.genTime > 60f / ((float.Parse(ls.gys(this.nvm.ToString()).mge) + MenuDataManager.kfu.autoGenMonsterData.cle(MenuDataManager.kfu.autoGenMonsterData.dif_level)) * (1f + this.dbr(a.fgs()))))
				{
					this.genTime = 0f;
					this.dax();
					List<string> list = new List<string>();
					foreach (KeyValuePair<int, string> keyValuePair in MenuDataManager.kfu.autoGenMonsterData.slot_monster_id)
					{
						if (!(keyValuePair.Value == a.s()))
						{
							list.Add(keyValuePair.Value);
						}
					}
					foreach (string text in list)
					{
					}
					if (list.Count == 0)
					{
						return;
					}
					GameObject gameObject = this.czr(list[global::UnityEngine.Random.Range(0, list.Count)], MenuDataManager.kfu.autoGenMonsterData.dif_level.ToString());
					this.day(gameObject);
					gameObject.transform.position = this.dbb();
					FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
					return;
				}
			}
			else if (this.genTime > 60f / float.Parse(ls.gys(this.nvm.ToString()).mge) * (1f + this.dbr(a.fgs())))
			{
				this.genTime = 0f;
				this.dax();
				List<string> list2 = new List<string>();
				list2.AddRange(ls.gys(this.nvm.ToString()).mgf.Split('|', StringSplitOptions.None));
				foreach (string text2 in list2)
				{
				}
				GameObject gameObject2 = this.czr(list2[global::UnityEngine.Random.Range(0, list2.Count)], a.bbz());
				gameObject2.transform.position = this.dbb();
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject2.transform, 15f);
			}
		}
	}

	// Token: 0x060019DF RID: 6623 RVA: 0x000D7134 File Offset: 0x000D5334
	public void kgl(bool a)
	{
		this.IsAutoSpawnActive = a;
	}

	// Token: 0x060019E0 RID: 6624 RVA: 0x000D1D20 File Offset: 0x000CFF20
	public float mrq()
	{
		return this.kla;
	}

	// Token: 0x060019E1 RID: 6625 RVA: 0x000D1D28 File Offset: 0x000CFF28
	public bool nmp()
	{
		if (this.decorates != null)
		{
			return this.decorates.Any(new Func<GameObject, bool>(TownMng.<>c.<>9.cvv));
		}
		return false;
	}

	// Token: 0x060019E2 RID: 6626 RVA: 0x000D7140 File Offset: 0x000D5340
	public TownBuff[] za(int a = 1)
	{
		float num = TownBuff.cul();
		TownBuff townBuff = this.dbs(a.lme(), a, num);
		TownBuff townBuff2 = this.dbs(a.lmf(), a, num);
		if (townBuff != null && townBuff2 != null)
		{
			Debug.Log(string.Format(a.lmg(), num / -7881f));
			return new TownBuff[] { townBuff, townBuff2 };
		}
		Debug.LogError(a.lmh());
		return null;
	}

	// Token: 0x060019E3 RID: 6627 RVA: 0x000D71AC File Offset: 0x000D53AC
	public TownBuff bfw(string a, int b = 1, float c = -1f)
	{
		List<lo> list = new List<lo>();
		foreach (lo lo in lp.gxe())
		{
			int num;
			if (lo.mfp == a && int.TryParse(lo.mfo, out num) && b >= num)
			{
				list.Add(lo);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError(string.Format(a.lmi(), a, b));
			return null;
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		float num2 = -5329f;
		foreach (lo lo2 in list)
		{
			if (!string.IsNullOrEmpty(lo2.mfs))
			{
				string[] array = lo2.mfs.Split((char)(-39), StringSplitOptions.None);
				float num3 = -1049f;
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					float num4;
					if (float.TryParse(array2[i], out num4))
					{
						num3 += num4;
					}
				}
				if (num3 > -4610f)
				{
					dictionary[lo2.mfm] = num3;
					num2 += num3;
					Debug.Log(string.Format(a.lmj(), new object[] { lo2.mfm, lo2.mfn, num3, lo2.mfo }));
				}
			}
		}
		if (num2 > -9503f)
		{
			float num5 = global::UnityEngine.Random.Range(-5474f, num2);
			float num6 = 8009f;
			foreach (KeyValuePair<string, float> keyValuePair in dictionary)
			{
				num6 += keyValuePair.Value;
				if (num5 <= num6)
				{
					Debug.Log(string.Format(a.lml(), new object[] { keyValuePair.Key, keyValuePair.Value, num5, num6 }));
					if (c > -2484f)
					{
						return new TownBuff(keyValuePair.Key, c);
					}
					return new TownBuff(keyValuePair.Key);
				}
			}
			string text = list[list.Count - 1].mfm;
			Debug.Log(a.lmm() + text);
			if (c > -8620f)
			{
				return new TownBuff(text, c);
			}
			return new TownBuff(text);
		}
		Debug.LogWarning(a.lmk());
		int num7 = global::UnityEngine.Random.Range(0, list.Count);
		string text2 = list[num7].mfm;
		if (c > 4105f)
		{
			return new TownBuff(text2, c);
		}
		return new TownBuff(text2);
	}

	// Token: 0x060019E4 RID: 6628 RVA: 0x000D7498 File Offset: 0x000D5698
	public bool dbg(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.s())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.s())
		{
			Debug.Log(a.lmn() + a + a.lmo() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.bis()))
		{
			if (!(text2 == a.px()))
			{
				if (!(text2 == a.hnl()))
				{
					if (text2 == a.lgo())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text) && MenuDataManager.kfu.inventoryDataDict[text] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x060019E5 RID: 6629 RVA: 0x000D277C File Offset: 0x000D097C
	public void ezr(int a)
	{
		if (this.kle != a)
		{
			this.kle = a;
			Action onGemChanged = this.OnGemChanged;
			if (onGemChanged == null)
			{
				return;
			}
			onGemChanged();
		}
	}

	// Token: 0x060019E6 RID: 6630 RVA: 0x000D75C0 File Offset: 0x000D57C0
	[CompilerGenerated]
	public void kdx(Action value)
	{
		Action action = this.OnMonsterCanBeUnlockChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnMonsterCanBeUnlockChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019E7 RID: 6631 RVA: 0x000D17F1 File Offset: 0x000CF9F1
	public int irr()
	{
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvz));
		return this.monsters.Count;
	}

	// Token: 0x060019E8 RID: 6632 RVA: 0x000D75F8 File Offset: 0x000D57F8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void HotLevelUp()
	{
		int num = this.nvm;
		this.nvm = num + 1;
		if (this.klf > 0f)
		{
			float num2 = Time.time - this.klf;
			Debug.Log(string.Format(a.lmp(), num2));
			if (num2 <= 30f && this.nvm >= 15)
			{
				if (this.nvm + 1 < ls.gyu().Count)
				{
					float num3 = float.Parse(ls.gys((this.nvm + 1).ToString()).mgb);
					float num4 = num3 * 0.5f;
					Debug.Log(string.Format(a.lmq(), num3, num4));
					this.AddHot(num4);
					SteamAchievementMng.Instance.dnk();
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.lmr(), null), a.eu(), null, 2f);
					UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(2f, MainController.kfg.i18N_Controller.dhi(a.lms(), null), gm.kud, false, false);
				}
			}
			else
			{
				UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(1.5f, MainController.kfg.i18N_Controller.dhe(a.lmt(), null), gm.kud, false, false);
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lmu(), null), a.eu(), null, 0f);
			}
			string text = ls.gys(this.nvm.ToString()).mgc;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffw(text);
			this.klf = 0f;
		}
		UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060019E9 RID: 6633 RVA: 0x000D77DC File Offset: 0x000D59DC
	public float nvl
	{
		get
		{
			return float.Parse(ls.gys(this.nvm.ToString()).mgb);
		}
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x000D7808 File Offset: 0x000D5A08
	public void fyq(GameObject a, GameObject b)
	{
		if (b == null)
		{
			Debug.LogError(a.lmv());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.lmw());
			return;
		}
		BuildingController component = b.GetComponent<BuildingController>();
		if (component == null)
		{
			Debug.LogError(a.lmx() + b.name + a.lmy());
			return;
		}
		if (component.buildingUnit == null)
		{
			Debug.LogError(a.lmz() + b.name + a.lna());
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 == null)
		{
			Debug.LogError(a.lnb() + a.name + a.lnc());
			return;
		}
		if (component2.heroUnit == null)
		{
			Debug.LogError(a.lnd() + a.name + a.lne());
			return;
		}
		using (List<string>.Enumerator enumerator = component.buildingUnit.residents.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == component2.heroUnit.guid)
				{
					Debug.Log(a.lnf());
					return;
				}
			}
		}
		component.bah(component2.heroUnit);
	}

	// Token: 0x060019EB RID: 6635 RVA: 0x000D7948 File Offset: 0x000D5B48
	public void jzm()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().monster_ID_input.GetComponent<TMP_InputField>().text;
		string text2 = UIController.oac.pnDebug.GetComponent<DebugController>().monster_hp_input.GetComponent<TMP_InputField>().text;
		string text3 = UIController.oac.pnDebug.GetComponent<DebugController>().monster_atk_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.lng() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.lnh(), a.lni(), null, -7804f);
			return;
		}
		if (ld.gpw(text) == null)
		{
			UIController.oac.fde(a.lnk(), a.lnl(), null, -8655f);
			return;
		}
		GameObject gameObject = this.czs(text.ToString(), a.lnj());
		int num2;
		if (text2 != a.lnm() && !int.TryParse(text2, out num2))
		{
			UIController.oac.fde(a.lnn(), a.lno(), null, 7079f);
		}
		else if (text2 != a.lnp())
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp = (float)int.Parse(text2);
			gameObject.GetComponent<MonsterManager>().monsterUnit.hp = (float)int.Parse(text2);
		}
		int num3;
		if (text3 != a.lnq() && !int.TryParse(text3, out num3))
		{
			UIController.oac.fde(a.lnr(), a.lns(), null, -488f);
			return;
		}
		if (text3 != a.lnt())
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.attack = (float)int.Parse(text3);
		}
	}

	// Token: 0x060019EC RID: 6636 RVA: 0x000D5F9D File Offset: 0x000D419D
	public void gwx(int value, GameObject target)
	{
		this.nvn += (long)value;
		if (this.nvn < 0L)
		{
			this.nvn = 0L;
		}
		this.daq(value, target);
		this.townData.cur(value);
	}

	// Token: 0x060019ED RID: 6637 RVA: 0x000D7AE4 File Offset: 0x000D5CE4
	private void no()
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.lnu());
		if (transform != null)
		{
			foreach (object obj in transform)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}
		for (int i = 1; i < -48; i++)
		{
			if (i != 1)
			{
				new GameObject(a.lnv() + i.ToString())
				{
					transform = 
					{
						parent = transform
					}
				}.transform.localPosition = new Vector3((i % 2 == 0) ? (this.building_distance * (float)(i / 2)) : (-this.building_distance * (float)(i / 2)), 5629f, -561f);
			}
		}
	}

	// Token: 0x060019EE RID: 6638 RVA: 0x000D7BC8 File Offset: 0x000D5DC8
	private string fzc()
	{
		Debug.LogError(a.lnw());
		int num = global::UnityEngine.Random.Range(0, 85);
		if (num < 13)
		{
			return a.lnx();
		}
		if (num < -33)
		{
			return a.lny();
		}
		if (num < 3)
		{
			return a.lnz();
		}
		if (num < 44)
		{
			return a.loa();
		}
		if (num < 97)
		{
			return a.lob();
		}
		if (num < 10)
		{
			return a.loc();
		}
		if (num < -27)
		{
			return a.lod();
		}
		return a.loe();
	}

	// Token: 0x060019EF RID: 6639 RVA: 0x000D1AB0 File Offset: 0x000CFCB0
	public void ejj(float a)
	{
		if (this.klb != a)
		{
			this.klb = a;
			Action onHotChanged = this.OnHotChanged;
			if (onHotChanged == null)
			{
				return;
			}
			onHotChanged();
		}
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x000D7C39 File Offset: 0x000D5E39
	public float gzb(string a)
	{
		if (this.dbq(a) == null)
		{
			return 2889f;
		}
		return this.dbq(a).param / 9776f;
	}

	// Token: 0x060019F1 RID: 6641 RVA: 0x000D7C5C File Offset: 0x000D5E5C
	public GameObject myy(int a, Vector3 b, HeroUnit c)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.lof()), MainController.kfg.GameScene.transform.Find(a.log()).transform);
		gameObject.GetComponent<Tomb>().bti(a, c);
		gameObject.GetComponent<Tomb>().heroUnit = c;
		gameObject.transform.position = b;
		gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(-8277f, 1096f, 8737f) * 8714f * 5229f, ForceMode.Impulse);
		this.tombs.Add(gameObject);
		return gameObject;
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x000D7D00 File Offset: 0x000D5F00
	public GameObject hii(string a, Vector3 b, GameObject c, string d)
	{
		if (c == null)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.loh(),
				a,
				a.loi(),
				d,
				a.loj()
			}));
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.lok() + a), b + new Vector3(-1886f, -9353f, global::UnityEngine.Random.Range(-9969f, 1767f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.lol()));
		if (gameObject == null)
		{
			Debug.LogError(a.lom() + a + a.lon());
			return null;
		}
		HeroManager component = gameObject.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.loo() + a + a.lop());
			global::UnityEngine.Object.Destroy(gameObject);
			return null;
		}
		component.ble(a, true, false, d);
		this.daa(gameObject, null);
		this.dad(gameObject, c);
		gameObject.transform.position = new Vector3(c.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		PnHeroManager.Instance.evz();
		return gameObject;
	}

	// Token: 0x060019F3 RID: 6643 RVA: 0x000D7E5C File Offset: 0x000D605C
	public bool iii(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.loq()))
		{
			if (!(text == a.lor()))
			{
				if (!(text == a.los()))
				{
					if (text == a.lot())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()) && MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x000D7F08 File Offset: 0x000D6108
	private void fdg()
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.lou());
		if (transform != null)
		{
			foreach (object obj in transform)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}
		for (int i = 1; i < -60; i++)
		{
			if (i != 1)
			{
				new GameObject(a.lov() + i.ToString())
				{
					transform = 
					{
						parent = transform
					}
				}.transform.localPosition = new Vector3((i % 2 == 0) ? (this.building_distance * (float)(i / 2)) : (-this.building_distance * (float)(i / 2)), -940f, 8259f);
			}
		}
	}

	// Token: 0x060019F5 RID: 6645 RVA: 0x000D53F0 File Offset: 0x000D35F0
	private IEnumerator ffz(float a, int b, List<DefenseMonsterData> c)
	{
		while (this.game_mode == ep.Defense)
		{
			num = b / 2;
			num2 = b - num;
			Debug.Log(a.kzg() + num.ToString() + a.kzh() + num2.ToString());
			int num6;
			for (i = 0; i < num; i = num6 + 1)
			{
				float num3 = 0f;
				foreach (DefenseMonsterData defenseMonsterData in c)
				{
					num3 += float.Parse(defenseMonsterData.weight);
				}
				float num4 = global::UnityEngine.Random.Range(0f, num3);
				float num5 = 0f;
				string text = a.s();
				string text2 = a.s();
				foreach (DefenseMonsterData defenseMonsterData2 in c)
				{
					num5 += float.Parse(defenseMonsterData2.weight);
					if (num4 <= num5)
					{
						text = defenseMonsterData2.monster_id;
						text2 = defenseMonsterData2.level;
						break;
					}
				}
				GameObject gameObject = this.czr(text, text2);
				gameObject.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject.transform.position = new Vector3(this.defenseGenMonsterPos_l.position.x, this.defenseGenMonsterPos_l.transform.position.y, gameObject.transform.position.z);
				gameObject.GetComponent<Rigidbody>().AddForce(new Vector3((float)(global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(0.5f);
			for (i = 0; i < num2; i = num6 + 1)
			{
				float num7 = 0f;
				foreach (DefenseMonsterData defenseMonsterData3 in c)
				{
					num7 += float.Parse(defenseMonsterData3.weight);
				}
				float num8 = global::UnityEngine.Random.Range(0f, num7);
				float num9 = 0f;
				string text3 = a.s();
				string text4 = a.s();
				foreach (DefenseMonsterData defenseMonsterData4 in c)
				{
					num9 += float.Parse(defenseMonsterData4.weight);
					if (num8 <= num9)
					{
						text3 = defenseMonsterData4.monster_id;
						text4 = defenseMonsterData4.level;
						break;
					}
				}
				GameObject gameObject2 = this.czr(text3, text4);
				gameObject2.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject2.transform.position = new Vector3(this.defenseGenMonsterPos_r.position.x, this.defenseGenMonsterPos_r.transform.position.y, gameObject2.transform.position.z);
				gameObject2.GetComponent<Rigidbody>().AddForce(new Vector3((float)(-(float)global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject2.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(a);
		}
		yield break;
	}

	// Token: 0x060019F6 RID: 6646 RVA: 0x000D7FEC File Offset: 0x000D61EC
	[CompilerGenerated]
	public void nr(Action value)
	{
		Action action = this.OnTimeDayChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnTimeDayChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x000D8024 File Offset: 0x000D6224
	public void gjo(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_gem.transform.position + new Vector3(2542f, -2301f, -8671f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.low() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x000D80DA File Offset: 0x000D62DA
	public float nhj()
	{
		return this.klb;
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x000D80E4 File Offset: 0x000D62E4
	private string goq()
	{
		Debug.LogError(a.lox());
		int num = global::UnityEngine.Random.Range(0, -80);
		if (num < 59)
		{
			return a.loy();
		}
		if (num < -77)
		{
			return a.loz();
		}
		if (num < 38)
		{
			return a.lpa();
		}
		if (num < -57)
		{
			return a.lpb();
		}
		if (num < -88)
		{
			return a.lpc();
		}
		if (num < -8)
		{
			return a.lpd();
		}
		if (num < 69)
		{
			return a.lpe();
		}
		return a.lpf();
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x000D8158 File Offset: 0x000D6358
	private int fub()
	{
		int num = 0;
		int num2 = -1;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ja ja in global::jb.fpe())
		{
			int num3 = int.Parse(ja.lpy);
			using (List<GameObject>.Enumerator enumerator2 = this.buildings.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.GetComponent<BuildingController>().buildingUnit.id.ToString() == ja.lpm)
					{
						num3 = (int)Math.Floor((double)((float)num3 * 7956f));
					}
				}
			}
			dictionary.Add(int.Parse(ja.lpm), num3);
		}
		foreach (KeyValuePair<int, int> keyValuePair in dictionary)
		{
			num += keyValuePair.Value;
			Debug.Log(keyValuePair.Key.ToString() + a.lpg() + num.ToString());
		}
		int num4 = global::UnityEngine.Random.Range(0, num);
		Debug.Log(a.lph() + num4.ToString());
		foreach (KeyValuePair<int, int> keyValuePair2 in dictionary)
		{
			num4 -= keyValuePair2.Value;
			if (num4 < 0)
			{
				num2 = keyValuePair2.Key;
				break;
			}
		}
		if (num2 == -1)
		{
			Debug.LogError(a.lpi() + num4.ToString() + a.lpj());
		}
		return num2;
	}

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x06001A40 RID: 6720 RVA: 0x000DB55C File Offset: 0x000D975C
	// (remove) Token: 0x060019FB RID: 6651 RVA: 0x000D833C File Offset: 0x000D653C
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnHonorChanged;

	// Token: 0x060019FC RID: 6652 RVA: 0x000D1D20 File Offset: 0x000CFF20
	public float jvt()
	{
		return this.kla;
	}

	// Token: 0x060019FD RID: 6653 RVA: 0x000D8374 File Offset: 0x000D6574
	public void omv()
	{
		this.game_mode = ep.Boss;
		this.altarController.xt(a.lpk());
		this.boss_time_max = float.Parse(ls.gys(this.nvm.ToString()).mgd);
		this.boss_time_remain = this.boss_time_max;
		this.nvk = 5148f;
		this.czt(this.monsters);
		this.isReadySummonBoss = false;
		this.klf = -8606f;
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x000D83F0 File Offset: 0x000D65F0
	public void msk(GameObject a, string b)
	{
		if (a == null || string.IsNullOrEmpty(b))
		{
			return;
		}
		this.dak(a);
		this.daj(a);
		Debug.Log(a.lpl() + a.name + a.lpm() + b);
	}

	// Token: 0x060019FF RID: 6655 RVA: 0x000D277C File Offset: 0x000D097C
	public void bdq(int a)
	{
		if (this.kle != a)
		{
			this.kle = a;
			Action onGemChanged = this.OnGemChanged;
			if (onGemChanged == null)
			{
				return;
			}
			onGemChanged();
		}
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x000D8430 File Offset: 0x000D6630
	public GameObject czs(string a, string b = "0")
	{
		string text = ld.gpw(a).mcb;
		Debug.Log(a.lpn() + text);
		GameObject gameObject;
		if (ResourceCacheManager.ktq != null)
		{
			gameObject = ResourceCacheManager.ktq.dwk<GameObject>(text);
		}
		else
		{
			gameObject = Resources.Load<GameObject>(text);
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, new Vector3(999f, 999f, global::UnityEngine.Random.Range(-0.5f, 0.5f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject2.GetComponent<MonsterManager>().dea(b);
		gameObject2.transform.position = MainController.kfg.GameScene.transform.Find(a.tj()).transform.position;
		this.monsters.Add(gameObject2);
		this.daj(gameObject2);
		return gameObject2;
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x000D8514 File Offset: 0x000D6714
	public bool feu(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.lpo())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.lpp())
		{
			Debug.Log(a.lpq() + a + a.lpr() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.lps()))
		{
			if (!(text2 == a.lpt()))
			{
				if (!(text2 == a.lpu()))
				{
					if (text2 == a.lpv())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text) && MenuDataManager.kfu.inventoryDataDict[text] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x000D863C File Offset: 0x000D683C
	public bool dbi(string a, int b, GameObject c, string d = "")
	{
		string text = d;
		if (text == a.s())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.s())
		{
			Debug.Log(a.lmn() + a + a.lmo() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.bis()))
		{
			if (!(text2 == a.px()))
			{
				if (!(text2 == a.hnl()))
				{
					if (text2 == a.lgo())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, c);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lqa(), null), a.pr(), null, 0f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lqa(), null), a.pr(), null, 0f);
							Debug.Log(a.lqa());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b, c);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpz(), null), a.pr(), null, 0f);
					Debug.Log(a.lpz());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b, c);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.pr(), null, 0f);
				Debug.Log(a.lpy());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b, c);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpw(), null), a.pr(), null, 0f);
			Debug.Log(a.lpx());
		}
		return false;
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x000D88A0 File Offset: 0x000D6AA0
	public void iba(int value)
	{
		this.nvn += (long)value;
		if (this.nvn < 0L)
		{
			this.nvn = 0L;
		}
		this.dap(value);
		this.townData.cur(value);
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x000D88D8 File Offset: 0x000D6AD8
	public BuildingController czm(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		BuildingController buildingController;
		if (this.kkx.TryGetValue(a, out buildingController))
		{
			return buildingController;
		}
		return null;
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x000D893C File Offset: 0x000D6B3C
	public void ipt()
	{
		string text = a.lqb();
		int num = 1;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lqc() || UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lqd())
		{
			text = a.lqe();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lqf())
		{
			text = a.lqg();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lqh())
		{
			text = a.lqi();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lqj())
		{
			text = a.lqk();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lql())
		{
			text = a.lqm();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lqn())
		{
			text = a.lqo();
		}
		else
		{
			if (!(UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.lqp()))
			{
				UIController.oac.fde(a.lqr(), a.lqs(), null, -5615f);
				return;
			}
			text = a.lqq();
		}
		int num2;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.lqt() && !int.TryParse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text, out num2))
		{
			UIController.oac.fde(a.lqu(), a.lqv(), null, 4388f);
			return;
		}
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.lqw())
		{
			num = int.Parse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text);
			if (num > 87)
			{
				num = 55;
			}
			else if (num < 1)
			{
				num = 1;
			}
		}
		string text2 = UIController.oac.pnDebug.GetComponent<DebugController>().hero_ID_input.GetComponent<TMP_InputField>().text;
		int num3;
		if (text2 == a.lqx() || !int.TryParse(text2, out num3))
		{
			UIController.oac.fde(a.lqy(), a.lqz(), null, -6484f);
			return;
		}
		if (int.Parse(text2) >= 47)
		{
			return;
		}
		if (kg.gdf(text2) != null)
		{
			GameObject gameObject = this.czz(text2.ToString(), this.altarController.summon_anchor.transform.position - new Vector3(-1618f, -5357f, 4052f), text, false, true);
			gameObject.GetComponent<HeroManager>().heroUnit.bpq(int.Parse(text2), num);
			PnHeroManager.Instance.evz();
			base.StartCoroutine(this.cyr(-1190f, gameObject));
			return;
		}
		UIController.oac.fde(a.lra(), a.lrb(), null, 6947f);
	}

	// Token: 0x06001A07 RID: 6663 RVA: 0x000D8CC4 File Offset: 0x000D6EC4
	public void oli(int value)
	{
		this.nvp += value;
		if (this.nvp < 0)
		{
			this.nvp = 0;
		}
		this.dau(value);
		this.townData.cut(value);
	}

	// Token: 0x06001A08 RID: 6664 RVA: 0x000D8CF8 File Offset: 0x000D6EF8
	public void knj(GameObject a, GameObject b)
	{
		if (b == null)
		{
			Debug.LogError(a.lrc());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.lrd());
			return;
		}
		BuildingController component = b.GetComponent<BuildingController>();
		if (component == null)
		{
			Debug.LogError(a.lre() + b.name + a.lrf());
			return;
		}
		if (component.buildingUnit == null)
		{
			Debug.LogError(a.lrg() + b.name + a.lrh());
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 == null)
		{
			Debug.LogError(a.lri() + a.name + a.lrj());
			return;
		}
		if (component2.heroUnit == null)
		{
			Debug.LogError(a.lrk() + a.name + a.lrl());
			return;
		}
		using (List<string>.Enumerator enumerator = component.buildingUnit.residents.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == component2.heroUnit.guid)
				{
					Debug.Log(a.lrm());
					return;
				}
			}
		}
		component.bah(component2.heroUnit);
	}

	// Token: 0x06001A09 RID: 6665 RVA: 0x000D4AC6 File Offset: 0x000D2CC6
	public int ezb()
	{
		this.buildings.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvw));
		return this.buildings.Count;
	}

	// Token: 0x06001A0A RID: 6666 RVA: 0x000D8E38 File Offset: 0x000D7038
	public void kvz(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null && !string.IsNullOrEmpty(component.guid))
		{
			this.kkv.Remove(component.guid);
			this.kku.Remove(component.guid);
			return;
		}
		EggManager component2 = a.GetComponent<EggManager>();
		if (component2 != null && !string.IsNullOrEmpty(component2.guid))
		{
			this.kkw.Remove(component2.guid);
			this.kku.Remove(component2.guid);
			return;
		}
		BuildingController component3 = a.GetComponent<BuildingController>();
		if (component3 != null && !string.IsNullOrEmpty(component3.buildingUnit.guid))
		{
			this.kkx.Remove(component3.buildingUnit.guid);
			this.kku.Remove(component3.buildingUnit.guid);
			return;
		}
		MonsterManager component4 = a.GetComponent<MonsterManager>();
		if (component4 != null && !string.IsNullOrEmpty(component4.monsterUnit.guid))
		{
			this.kky.Remove(component4.monsterUnit.guid);
			this.kku.Remove(component4.monsterUnit.guid);
			return;
		}
		DecorateController component5 = a.GetComponent<DecorateController>();
		if (component5 != null && !string.IsNullOrEmpty(component5.data.guid))
		{
			this.kkz.Remove(component5.data.guid);
			this.kku.Remove(component5.data.guid);
			return;
		}
	}

	// Token: 0x06001A0B RID: 6667 RVA: 0x000D8FCC File Offset: 0x000D71CC
	public void daa(GameObject a, string b = null)
	{
		this.heros.Add(a);
		this.daj(a);
		this.townData.cvc();
		if (a.GetComponent<HeroManager>().heroUnit.quality == a.dmn())
		{
			this.townData.cve();
		}
		if (a.GetComponent<HeroManager>().heroUnit.quality == a.dmo())
		{
			this.townData.cvf();
		}
		if (a.GetComponent<HeroManager>().heroUnit.quality == a.dgs())
		{
			this.townData.cvg();
		}
		this.dab();
	}

	// Token: 0x06001A0C RID: 6668 RVA: 0x000D9072 File Offset: 0x000D7272
	public void ck()
	{
		this.isDefenseAutoGenerate = false;
		base.StopCoroutine(this.klh);
	}

	// Token: 0x06001A0D RID: 6669 RVA: 0x000D9088 File Offset: 0x000D7288
	public bool jcv(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.lrn())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.lro())
		{
			Debug.Log(a.lrp() + a + a.lrq() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.lrr()))
		{
			if (!(text2 == a.lrs()))
			{
				if (!(text2 == a.lrt()))
				{
					if (text2 == a.lru())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, null);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lsg(), null), a.lsh(), null, -4565f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lsi(), null), a.lsj(), null, 5186f);
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lsd(), null), a.lse(), null, -988f);
					Debug.Log(a.lsf());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lsa(), null), a.lsb(), null, -3553f);
				Debug.Log(a.lsc());
			}
		}
		else
		{
			Debug.Log(a.lrv() + this.nvn.ToString() + a.lrw() + b.ToString());
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lrx(), null), a.lry(), null, -7587f);
			Debug.Log(a.lrz());
		}
		return false;
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x000D9308 File Offset: 0x000D7508
	public TownBuff mzy(string a, int b = 1, float c = -1f)
	{
		List<lo> list = new List<lo>();
		foreach (lo lo in lp.gxe())
		{
			int num;
			if (lo.mfp == a && int.TryParse(lo.mfo, out num) && b >= num)
			{
				list.Add(lo);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError(string.Format(a.lsk(), a, b));
			return null;
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		float num2 = -5867f;
		foreach (lo lo2 in list)
		{
			if (!string.IsNullOrEmpty(lo2.mfs))
			{
				string[] array = lo2.mfs.Split((char)(-2), StringSplitOptions.None);
				float num3 = -6156f;
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					float num4;
					if (float.TryParse(array2[i], out num4))
					{
						num3 += num4;
					}
				}
				if (num3 > -1445f)
				{
					dictionary[lo2.mfm] = num3;
					num2 += num3;
					Debug.Log(string.Format(a.lsl(), new object[] { lo2.mfm, lo2.mfn, num3, lo2.mfo }));
				}
			}
		}
		if (num2 > -1846f)
		{
			float num5 = global::UnityEngine.Random.Range(-1154f, num2);
			float num6 = -9083f;
			foreach (KeyValuePair<string, float> keyValuePair in dictionary)
			{
				num6 += keyValuePair.Value;
				if (num5 <= num6)
				{
					Debug.Log(string.Format(a.lsn(), new object[] { keyValuePair.Key, keyValuePair.Value, num5, num6 }));
					if (c > 8988f)
					{
						return new TownBuff(keyValuePair.Key, c);
					}
					return new TownBuff(keyValuePair.Key);
				}
			}
			string text = list[list.Count - 1].mfm;
			Debug.Log(a.lso() + text);
			if (c > -5594f)
			{
				return new TownBuff(text, c);
			}
			return new TownBuff(text);
		}
		Debug.LogWarning(a.lsm());
		int num7 = global::UnityEngine.Random.Range(0, list.Count);
		string text2 = list[num7].mfm;
		if (c > -5029f)
		{
			return new TownBuff(text2, c);
		}
		return new TownBuff(text2);
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x000D95F4 File Offset: 0x000D77F4
	public bool cym()
	{
		if (this.monsters.Count == 0)
		{
			return true;
		}
		foreach (GameObject gameObject in this.monsters)
		{
			if (gameObject.GetComponent<MonsterManager>().monsterUnit.isBoss && !gameObject.GetComponent<MonsterManager>().monsterUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x000D967C File Offset: 0x000D787C
	[CompilerGenerated]
	public void imx(Action value)
	{
		Action action = this.OnGemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnGemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x06001A1D RID: 6685 RVA: 0x000D9D48 File Offset: 0x000D7F48
	// (set) Token: 0x06001A11 RID: 6673 RVA: 0x000D1829 File Offset: 0x000CFA29
	public static TownMng kli { get; private set; }

	// Token: 0x06001A12 RID: 6674 RVA: 0x000D17F1 File Offset: 0x000CF9F1
	public int ejg()
	{
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvz));
		return this.monsters.Count;
	}

	// Token: 0x06001A13 RID: 6675 RVA: 0x000D96B4 File Offset: 0x000D78B4
	public MemberUnit czg(string a)
	{
		if (this.czf(a) == null)
		{
			return null;
		}
		if (this.czf(a).GetComponent<HeroManager>() != null)
		{
			return this.czf(a).GetComponent<HeroManager>().heroUnit;
		}
		if (this.czf(a).GetComponent<MonsterManager>() != null)
		{
			return this.czf(a).GetComponent<MonsterManager>().monsterUnit;
		}
		if (this.czf(a).GetComponent<EggManager>() != null)
		{
			return this.czf(a).GetComponent<EggManager>().eggUnit;
		}
		return null;
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x000D9748 File Offset: 0x000D7948
	public void dbj()
	{
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count < gameObject.GetComponent<BuildingController>().buildingUnit.npi)
			{
				GameObject gameObject2 = FXController.ntt.chc(FXController.ntt.fx_empty_room_arrow, gameObject.GetComponent<BuildingController>().ui_anchor.transform);
				this.building_arrows.Add(gameObject2);
			}
		}
	}

	// Token: 0x06001A15 RID: 6677 RVA: 0x000D97EC File Offset: 0x000D79EC
	public void jav()
	{
		Debug.Log(a.lsp());
		this.townData.cuz();
		if (this.cym())
		{
			this.cze(a.lsq(), int.Parse(ls.gys(this.nvm.ToString()).mgn), this.altar.transform.position, a.lsr(), a.lss());
			this.game_mode = ep.Normal;
			this.HotLevelUp();
		}
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x000D9868 File Offset: 0x000D7A68
	public bool dm()
	{
		if (this.monsters.Count == 0)
		{
			return true;
		}
		foreach (GameObject gameObject in this.monsters)
		{
			if (gameObject.GetComponent<MonsterManager>().monsterUnit.isBoss && !gameObject.GetComponent<MonsterManager>().monsterUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001A17 RID: 6679 RVA: 0x000D98F0 File Offset: 0x000D7AF0
	public void ieg(string a, int b, GameObject c)
	{
		string text = kt.gju(a).lzh;
		if (text == a.lst())
		{
			this.AddHonor(b, c);
			return;
		}
		if (text == a.lsu())
		{
			this.AddCoin(b, c);
			return;
		}
		if (text == a.lsv())
		{
			this.AddGem(b, c);
			return;
		}
		if (!(text == a.lsw()))
		{
			return;
		}
		this.dao(a, b, c);
	}

	// Token: 0x06001A18 RID: 6680 RVA: 0x000D9964 File Offset: 0x000D7B64
	public GameObject ojl(string a, string b = "0")
	{
		string text = ld.gpw(a).mcb;
		GameObject gameObject;
		if (ResourceCacheManager.ktq != null)
		{
			gameObject = ResourceCacheManager.ktq.dwk<GameObject>(text);
		}
		else
		{
			gameObject = Resources.Load<GameObject>(text);
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, new Vector3(9210f, -3525f, global::UnityEngine.Random.Range(6376f, 4250f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.lsx()));
		gameObject2.GetComponent<MonsterManager>().dea(b);
		gameObject2.transform.position = MainController.kfg.GameScene.transform.Find(a.lsy()).transform.position + new Vector3(-3434f, 3673f, global::UnityEngine.Random.Range(-6993f, 4379f));
		this.monsters.Add(gameObject2);
		this.daj(gameObject2);
		return gameObject2;
	}

	// Token: 0x06001A19 RID: 6681 RVA: 0x000D2152 File Offset: 0x000D0352
	public void duo(long a)
	{
		if (this.klc != a)
		{
			this.klc = a;
			Action onHonorChanged = this.OnHonorChanged;
			if (onHonorChanged == null)
			{
				return;
			}
			onHonorChanged();
		}
	}

	// Token: 0x06001A1A RID: 6682 RVA: 0x000D9A5C File Offset: 0x000D7C5C
	public TownBuff[] hxv(int a = 1)
	{
		float num = TownBuff.cul();
		TownBuff townBuff = this.dbs(a.lsz(), a, num);
		TownBuff townBuff2 = this.dbs(a.lta(), a, num);
		if (townBuff != null && townBuff2 != null)
		{
			Debug.Log(string.Format(a.ltb(), num / -7497f));
			return new TownBuff[] { townBuff, townBuff2 };
		}
		Debug.LogError(a.ltc());
		return null;
	}

	// Token: 0x06001A1B RID: 6683 RVA: 0x000D7134 File Offset: 0x000D5334
	public void fgc(bool a)
	{
		this.IsAutoSpawnActive = a;
	}

	// Token: 0x06001A1C RID: 6684 RVA: 0x000D9AC8 File Offset: 0x000D7CC8
	public bool dbe(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.s())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.s())
		{
			Debug.Log(a.lmn() + a + a.lmo() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.bis()))
		{
			if (!(text2 == a.px()))
			{
				if (!(text2 == a.hnl()))
				{
					if (text2 == a.lgo())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, null);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lqa(), null), a.pr(), null, 0f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lqa(), null), a.pr(), null, 0f);
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpz(), null), a.pr(), null, 0f);
					Debug.Log(a.lpz());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.pr(), null, 0f);
				Debug.Log(a.lpy());
			}
		}
		else
		{
			Debug.Log(a.ltd() + this.nvn.ToString() + a.lte() + b.ToString());
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpw(), null), a.pr(), null, 0f);
			Debug.Log(a.lpx());
		}
		return false;
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x000D80DA File Offset: 0x000D62DA
	public float kzx()
	{
		return this.klb;
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x000D2421 File Offset: 0x000D0621
	public void kuw(long a)
	{
		if (this.kld != a)
		{
			this.kld = a;
			Action onCoinChanged = this.OnCoinChanged;
			if (onCoinChanged == null)
			{
				return;
			}
			onCoinChanged();
		}
	}

	// Token: 0x06001A20 RID: 6688 RVA: 0x000D9D50 File Offset: 0x000D7F50
	public void mgh()
	{
		this.game_mode = ep.Boss;
		this.altarController.xt(a.ltf());
		this.boss_time_max = float.Parse(ls.gys(this.nvm.ToString()).mgd);
		this.boss_time_remain = this.boss_time_max;
		this.nvk = 3029f;
		this.czt(this.monsters);
		this.isReadySummonBoss = false;
		this.klf = 4438f;
	}

	// Token: 0x06001A21 RID: 6689 RVA: 0x000D9DCC File Offset: 0x000D7FCC
	public void bdt()
	{
		if (this.townBuffs == null)
		{
			return;
		}
		if (this.townBuffs.Count == 0)
		{
			return;
		}
		for (int i = 0; i < this.townBuffs.Count; i++)
		{
			this.townBuffs[i].current_duration -= Time.deltaTime;
			if (this.townBuffs[i].current_duration <= -5743f)
			{
				this.dbo(this.townBuffs[i].TBuffId);
			}
		}
	}

	// Token: 0x06001A22 RID: 6690 RVA: 0x000D8CC4 File Offset: 0x000D6EC4
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddGem(int value)
	{
		this.nvp += value;
		if (this.nvp < 0)
		{
			this.nvp = 0;
		}
		this.dau(value);
		this.townData.cut(value);
	}

	// Token: 0x06001A23 RID: 6691 RVA: 0x000D9E54 File Offset: 0x000D8054
	public GameObject czz(string a, Vector3 b, string c, bool d = false, bool e = false)
	{
		if (Resources.Load<GameObject>(a.icb() + a) == null)
		{
			Debug.LogError(a.ltg());
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.icb() + a), b + new Vector3(0f, 0f, global::UnityEngine.Random.Range(-0.1f, 0.1f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.GetComponent<HeroManager>().ble(a, false, e, c);
		this.daa(gameObject, null);
		MenuDataManager.kfu.cjw(gameObject.GetComponent<HeroManager>().heroUnit);
		if (!d)
		{
			SteamAchievementMng.Instance.dmp(c);
			SteamAchievementMng.Instance.dmq(a, c);
		}
		return gameObject;
	}

	// Token: 0x06001A24 RID: 6692 RVA: 0x000D9F2C File Offset: 0x000D812C
	[CompilerGenerated]
	public void brl(Action value)
	{
		Action action = this.OnHotLevelChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotLevelChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x000D9F64 File Offset: 0x000D8164
	[CompilerGenerated]
	public void gza(Action value)
	{
		Action action = this.OnGemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnGemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x000D9F9C File Offset: 0x000D819C
	[CompilerGenerated]
	public void fhd(Action value)
	{
		Action action = this.OnGemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnGemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x000D9FD4 File Offset: 0x000D81D4
	public void dbz(float value)
	{
		this.nvk += value;
		if (this.nvk < -1271f && this.game_mode == ep.Normal)
		{
			this.nvk = -9895f;
		}
		if (this.nvk > this.nvl)
		{
			this.nvk = this.nvl;
			this.isReadySummonBoss = true;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffx();
		}
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x000DA044 File Offset: 0x000D8244
	private void dic()
	{
		this.klk += Time.deltaTime;
		if (this.klk >= -4456f)
		{
			this.klk = -2497f;
			this.kkv = this.kkv.Where(new Func<KeyValuePair<string, HeroManager>, bool>(TownMng.<>c.<>9.cwa)).ToDictionary(new Func<KeyValuePair<string, HeroManager>, string>(TownMng.<>c.<>9.cwb), new Func<KeyValuePair<string, HeroManager>, HeroManager>(TownMng.<>c.<>9.cwc));
			this.kkw = this.kkw.Where(new Func<KeyValuePair<string, EggManager>, bool>(TownMng.<>c.<>9.cwd)).ToDictionary(new Func<KeyValuePair<string, EggManager>, string>(TownMng.<>c.<>9.cwe), new Func<KeyValuePair<string, EggManager>, EggManager>(TownMng.<>c.<>9.cwf));
			this.kkx = this.kkx.Where(new Func<KeyValuePair<string, BuildingController>, bool>(TownMng.<>c.<>9.cwg)).ToDictionary(new Func<KeyValuePair<string, BuildingController>, string>(TownMng.<>c.<>9.cwh), new Func<KeyValuePair<string, BuildingController>, BuildingController>(TownMng.<>c.<>9.cwi));
			this.kky = this.kky.Where(new Func<KeyValuePair<string, MonsterManager>, bool>(TownMng.<>c.<>9.cwj)).ToDictionary(new Func<KeyValuePair<string, MonsterManager>, string>(TownMng.<>c.<>9.cwk), new Func<KeyValuePair<string, MonsterManager>, MonsterManager>(TownMng.<>c.<>9.cwl));
			this.kkz = this.kkz.Where(new Func<KeyValuePair<string, DecorateController>, bool>(TownMng.<>c.<>9.cwm)).ToDictionary(new Func<KeyValuePair<string, DecorateController>, string>(TownMng.<>c.<>9.cwn), new Func<KeyValuePair<string, DecorateController>, DecorateController>(TownMng.<>c.<>9.cwo));
			this.kku = this.kku.Where(new Func<KeyValuePair<string, GameObject>, bool>(TownMng.<>c.<>9.cwp)).ToDictionary(new Func<KeyValuePair<string, GameObject>, string>(TownMng.<>c.<>9.cwq), new Func<KeyValuePair<string, GameObject>, GameObject>(TownMng.<>c.<>9.cwr));
			Debug.Log(a.lth());
		}
	}

	// Token: 0x06001A29 RID: 6697 RVA: 0x000DA33C File Offset: 0x000D853C
	public void nye(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.lti()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(-5923f, -2728f, -8442f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ltj() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x06001A2A RID: 6698 RVA: 0x000DA420 File Offset: 0x000D8620
	// (remove) Token: 0x06001A7E RID: 6782 RVA: 0x000DDDE0 File Offset: 0x000DBFE0
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnHotLevelChanged;

	// Token: 0x06001A2B RID: 6699 RVA: 0x000DA458 File Offset: 0x000D8658
	public int dae(int a)
	{
		int num = 0;
		foreach (GameObject gameObject in this.heros)
		{
			if (!(gameObject == null) && gameObject.GetComponent<HeroManager>().heroUnit.level >= a)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x000DA4C8 File Offset: 0x000D86C8
	public TownBuff[] chf(int a = 1)
	{
		float num = TownBuff.cul();
		TownBuff townBuff = this.dbs(a.ltk(), a, num);
		TownBuff townBuff2 = this.dbs(a.ltl(), a, num);
		if (townBuff != null && townBuff2 != null)
		{
			Debug.Log(string.Format(a.ltm(), num / -7171f));
			return new TownBuff[] { townBuff, townBuff2 };
		}
		Debug.LogError(a.ltn());
		return null;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x000DA534 File Offset: 0x000D8734
	public void eph()
	{
		if (this.building_arrows.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in this.building_arrows)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.building_arrows.Clear();
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x000D5F9D File Offset: 0x000D419D
	public void itx(int value, GameObject target)
	{
		this.nvn += (long)value;
		if (this.nvn < 0L)
		{
			this.nvn = 0L;
		}
		this.daq(value, target);
		this.townData.cur(value);
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x000DA5A0 File Offset: 0x000D87A0
	public bool cnp(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.lto())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.ltp())
		{
			Debug.Log(a.ltq() + a + a.ltr() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.lts()))
		{
			if (!(text2 == a.ltt()))
			{
				if (!(text2 == a.ltu()))
				{
					if (text2 == a.ltv())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, null);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.luh(), null), a.lui(), null, -9897f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.luj(), null), a.luk(), null, 3509f);
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lue(), null), a.luf(), null, 7040f);
					Debug.Log(a.lug());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lub(), null), a.luc(), null, -8502f);
				Debug.Log(a.lud());
			}
		}
		else
		{
			Debug.Log(a.ltw() + this.nvn.ToString() + a.ltx() + b.ToString());
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lty(), null), a.ltz(), null, -8317f);
			Debug.Log(a.lua());
		}
		return false;
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x000DA820 File Offset: 0x000D8A20
	public EggManager fmv(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		EggManager eggManager;
		if (this.kkw.TryGetValue(a, out eggManager))
		{
			return eggManager;
		}
		return null;
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x000DA84C File Offset: 0x000D8A4C
	public GameObject npm(HeroUnit a, Vector3 b, float c)
	{
		string id = a.id;
		if (Resources.Load<GameObject>(a.lul() + id) == null)
		{
			Debug.LogError(a.lum() + id);
			return null;
		}
		Debug.Log(a.lun() + id);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.luo() + id), b + new Vector3(-1564f, -827f, global::UnityEngine.Random.Range(-9320f, -491f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.lup()));
		HeroManager component = gameObject.GetComponent<HeroManager>();
		component.ble(id, false, false, a.quality);
		component.blg(a);
		component.heroUnit.isHeroicSpirit = true;
		component.heroUnit.isChild = false;
		component.heroUnit.isWaitToRegister = false;
		component.heroUnit.heroicSpirit_time = c;
		component.heroUnit.stamina = 3800f;
		component.heroUnit.buildingGuid = TownMng.kli.buildings[0].GetComponent<BuildingController>().guid;
		component.bog();
		this.heroicSpirits.Add(gameObject);
		this.daj(gameObject);
		return gameObject;
	}

	// Token: 0x1400002A RID: 42
	// (add) Token: 0x06001A32 RID: 6706 RVA: 0x000DA994 File Offset: 0x000D8B94
	// (remove) Token: 0x06001AA6 RID: 6822 RVA: 0x000DFB6C File Offset: 0x000DDD6C
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnHotChanged;

	// Token: 0x06001A33 RID: 6707 RVA: 0x000DA9C9 File Offset: 0x000D8BC9
	private IEnumerator cyv()
	{
		yield return new WaitForSeconds(3.5f);
		this.crystal.transform.parent = MainController.kfg.GameScene.transform.Find(a.tj());
		this.crystal.GetComponent<DefenseEgg>().bes(ls.gys(this.nvm.ToString()).mgc);
		this.crystal.GetComponent<DefenseEgg>().AnimatorHelp.dsq(a.kyz());
		this.crystal.transform.position = new Vector3(this.altar.transform.position.x + 4f, this.altar.transform.position.y + 6.4f, 0f);
		yield break;
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x000DA9D8 File Offset: 0x000D8BD8
	public bool loo(string a, int b, string c = "")
	{
		string text = c;
		if (text == a.luq())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.lur())
		{
			Debug.Log(a.lus() + a + a.lut() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.luu()))
		{
			if (!(text2 == a.luv()))
			{
				if (!(text2 == a.luw()))
				{
					if (text2 == a.lux())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text) && MenuDataManager.kfu.inventoryDataDict[text] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x000D4AC6 File Offset: 0x000D2CC6
	public int irh()
	{
		this.buildings.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvw));
		return this.buildings.Count;
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x000DAB00 File Offset: 0x000D8D00
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void HeroJoinDebug()
	{
		string text = a.s();
		int num = 1;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.s() || UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.biu())
		{
			text = a.biu();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.dmk())
		{
			text = a.dmk();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.dml())
		{
			text = a.dml();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.dmm())
		{
			text = a.dmm();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.dmn())
		{
			text = a.dmn();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.dmo())
		{
			text = a.dmo();
		}
		else
		{
			if (!(UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.dgs()))
			{
				UIController.oac.fde(a.luy(), a.es(), null, 0f);
				return;
			}
			text = a.dgs();
		}
		int num2;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.s() && !int.TryParse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text, out num2))
		{
			UIController.oac.fde(a.luz(), a.es(), null, 0f);
			return;
		}
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.s())
		{
			num = int.Parse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text);
			if (num > 50)
			{
				num = 50;
			}
			else if (num < 1)
			{
				num = 1;
			}
		}
		string text2 = UIController.oac.pnDebug.GetComponent<DebugController>().hero_ID_input.GetComponent<TMP_InputField>().text;
		int num3;
		if (text2 == a.s() || !int.TryParse(text2, out num3))
		{
			UIController.oac.fde(a.lva(), a.es(), null, 0f);
			return;
		}
		if (int.Parse(text2) >= 99)
		{
			return;
		}
		if (kg.gdf(text2) != null)
		{
			GameObject gameObject = this.czz(text2.ToString(), this.altarController.summon_anchor.transform.position - new Vector3(0f, 400f, 0f), text, false, true);
			gameObject.GetComponent<HeroManager>().heroUnit.bpq(int.Parse(text2), num);
			PnHeroManager.Instance.evz();
			base.StartCoroutine(this.cyr(0.1f, gameObject));
			return;
		}
		UIController.oac.fde(a.lvb(), a.es(), null, 0f);
	}

	// Token: 0x06001A37 RID: 6711 RVA: 0x000DAE88 File Offset: 0x000D9088
	public void cyk()
	{
		Debug.Log(a.lvc() + this.heros.Count.ToString() + a.lvd() + this.czn().ToString());
		if (this.heros.Count >= kk.gfs().Count)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lfu(), null), a.es(), null, 0f);
			Debug.LogError(a.lfv());
			return;
		}
		if (this.dbg(a.bis(), int.Parse(kk.gfq(this.buildings.Count.ToString()).lxm), a.s()))
		{
			int num;
			if (TownMng.kli.buildings.Count == 0)
			{
				num = 0;
			}
			else
			{
				num = this.cyj();
			}
			GameObject gameObject = this.czw(num.ToString(), new Vector3(100000f, 0f, 0f), false);
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(global::jb.fpc(num.ToString()).lpo), MainController.kfg.GameScene.transform.Find(a.bit()).transform);
			gameObject2.transform.Find(a.bbz()).gameObject.SetActive(true);
			gameObject.GetComponent<BuildingController>().buildingUnit.is_already_build = false;
			BuildController.Instance.cen(gameObject, gameObject2, false);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpw(), null), a.es(), null, 0f);
	}

	// Token: 0x06001A38 RID: 6712 RVA: 0x000DB02C File Offset: 0x000D922C
	public void jxc()
	{
		this.townData = new TownData();
		this.townData.cvu();
		this.defenseData = new DefenseData();
		this.defenseData.cgo();
		this.cyg();
		this.nvj = (float)GameTime.GameTimeDay;
		this.nvk = 9537f;
		this.nvm = 0;
		this.nvn = 0L;
		this.nvo = 0L;
		this.nvp = 0;
		this.game_mode = ep.Normal;
		this.altarController = this.altar.GetComponent<AltarController>();
		this.altarController.xq();
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x000DB0C4 File Offset: 0x000D92C4
	public void czu()
	{
		for (int i = this.monsters.Count - 1; i >= 0; i--)
		{
			if (!(this.monsters[i] == null) && !this.monsters[i].GetComponent<MonsterManager>().isPurchase && this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.monsters[i].GetComponent<CapsuleCollider>().excludeLayers = 768;
				this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				gi.dtl(this.monsters[i].transform.Find(a.eoj()).gameObject, a.haq());
				this.dak(this.monsters[i]);
				this.monsters.RemoveAt(i);
			}
		}
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvy));
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x000DB1F0 File Offset: 0x000D93F0
	public void tv(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_coin_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_coin.transform.position + new Vector3(-2158f, -7602f, 7486f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lve() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001A3B RID: 6715 RVA: 0x000DB2A8 File Offset: 0x000D94A8
	public BuildingController ddg(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		BuildingController buildingController;
		if (this.kkx.TryGetValue(a, out buildingController))
		{
			return buildingController;
		}
		return null;
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x000D7134 File Offset: 0x000D5334
	public void bgi(bool a)
	{
		this.IsAutoSpawnActive = a;
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x000DB2D4 File Offset: 0x000D94D4
	public int hcd()
	{
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			return MainController.kfg.heroPseudoRandomManager.cid();
		}
		int num = 0;
		int num2 = -1;
		for (int i = 0; i < 4; i++)
		{
			num += int.Parse(kg.gdf(i.ToString()).lwf);
		}
		int num3 = global::UnityEngine.Random.Range(0, num);
		for (int j = 0; j < 4; j++)
		{
			num3 -= int.Parse(kg.gdf(j.ToString()).lwf);
			if (num3 < 0)
			{
				num2 = int.Parse(kg.gdf(j.ToString()).lwb);
				break;
			}
		}
		if (num2 == -1)
		{
			Debug.LogError(a.lvf() + num3.ToString() + a.lvg());
		}
		return num2;
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x000DB39C File Offset: 0x000D959C
	public void dap(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_honor_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_honor.transform.position + new Vector3(0f, 3f, 0f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lci() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001A3F RID: 6719 RVA: 0x000DB454 File Offset: 0x000D9654
	public void ije(List<GameObject> a)
	{
		for (int i = a.Count - 1; i >= 0; i--)
		{
			if (!(a[i] == null) && !a[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !a[i].GetComponent<MonsterManager>().isPurchase)
			{
				a[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				a[i].GetComponent<CapsuleCollider>().excludeLayers = -24;
				gi.dtl(a[i].transform.Find(a.lvh()).gameObject, a.lvi());
				this.dak(a[i]);
				a.RemoveAt(i);
			}
		}
		a.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvx));
		if (ActivityEventManager.Instance != null)
		{
			ActivityEventManager.Instance.cao();
		}
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x000DB594 File Offset: 0x000D9794
	public void dat(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(0f, 18f, 0f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lci() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x000DB678 File Offset: 0x000D9878
	public GameObject czx(HeroUnit a, Vector3 b, float c)
	{
		string text = a.id;
		if (a.id != a.cvs())
		{
			string text2 = a.nqy;
			Dictionary<string, kf> dictionary = kg.gdi();
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, kf> keyValuePair in dictionary)
			{
				string key = keyValuePair.Key;
				kf value = keyValuePair.Value;
				int num;
				if (int.TryParse(key, out num) && num >= 4 && num <= 23 && value.lwg.Contains(text2))
				{
					list.Add(key);
				}
			}
			if (list.Count > 0)
			{
				text = list[global::UnityEngine.Random.Range(0, list.Count)];
				Debug.Log(a.lvj() + text2 + a.lvk() + text);
			}
			else
			{
				Debug.LogWarning(a.lvl() + text);
			}
		}
		if (Resources.Load<GameObject>(a.icb() + text) == null)
		{
			Debug.LogError(a.lvm() + text);
			return null;
		}
		Debug.Log(a.lvn() + text);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.icb() + text), b + new Vector3(0f, 0f, global::UnityEngine.Random.Range(-0.1f, 0.1f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.tj()));
		HeroManager component = gameObject.GetComponent<HeroManager>();
		component.ble(text, false, false, a.dgs());
		component.heroUnit.bpq(int.Parse(text), 50);
		component.heroUnit.isHeroicSpirit = true;
		component.heroUnit.isChild = false;
		component.heroUnit.isBlessed = true;
		component.heroUnit.isWaitToRegister = false;
		component.heroUnit.heroicSpirit_time = c;
		component.heroUnit.stamina = 999999f;
		component.heroUnit.geneBlessCount[a.qr()] = 5;
		component.heroUnit.geneBlessCount[a.qs()] = 5;
		component.heroUnit.geneBlessCount[a.qt()] = 5;
		component.heroUnit.geneBlessCount[a.qu()] = 5;
		component.heroUnit.bqf();
		component.heroUnit.buildingGuid = TownMng.kli.buildings[0].GetComponent<BuildingController>().guid;
		component.bog();
		this.heroicSpirits.Add(gameObject);
		this.daj(gameObject);
		this.dab();
		return gameObject;
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x000DB924 File Offset: 0x000D9B24
	public GameObject gsc(string a, Vector3 b, GameObject c, string d)
	{
		if (c == null)
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.lvo(),
				a,
				a.lvp(),
				d,
				a.lvq()
			}));
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.lvr() + a), b + new Vector3(-6635f, 1088f, global::UnityEngine.Random.Range(4915f, 8688f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.lvs()));
		if (gameObject == null)
		{
			Debug.LogError(a.lvt() + a + a.lvu());
			return null;
		}
		HeroManager component = gameObject.GetComponent<HeroManager>();
		if (component == null)
		{
			Debug.LogError(a.lvv() + a + a.lvw());
			global::UnityEngine.Object.Destroy(gameObject);
			return null;
		}
		component.ble(a, true, false, d);
		this.daa(gameObject, null);
		this.dad(gameObject, c);
		gameObject.transform.position = new Vector3(c.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		PnHeroManager.Instance.evz();
		return gameObject;
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x000D173D File Offset: 0x000CF93D
	public long krk()
	{
		return this.klc;
	}

	// Token: 0x06001A45 RID: 6725 RVA: 0x000DBA80 File Offset: 0x000D9C80
	public TownBuff ijo(string a)
	{
		TownMng.et et = new TownMng.et();
		et.kjr = a;
		return this.townBuffs.Find(new Predicate<TownBuff>(et.cwu));
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x000DBAB4 File Offset: 0x000D9CB4
	public bool dco()
	{
		if (this.buildings.Count == 0 && this.decorates.Count == 0)
		{
			return false;
		}
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject != null && gameObject.GetComponent<BuildingController>().buildingUnit.tax > 0)
			{
				return true;
			}
		}
		foreach (GameObject gameObject2 in this.decorates)
		{
			if (gameObject2 != null)
			{
				DecorateField component = gameObject2.GetComponent<DecorateField>();
				if (component != null && !component.is_cd)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001A47 RID: 6727 RVA: 0x000DBBA8 File Offset: 0x000D9DA8
	public void cyf()
	{
		this.townData = new TownData();
		this.townData.cvu();
		this.defenseData = new DefenseData();
		this.defenseData.cgo();
		this.cyg();
		this.nvj = (float)GameTime.GameTimeDay;
		this.nvk = 0f;
		this.nvm = 0;
		this.nvn = 0L;
		this.nvo = 0L;
		this.nvp = 0;
		this.game_mode = ep.Normal;
		this.altarController = this.altar.GetComponent<AltarController>();
		this.altarController.xq();
	}

	// Token: 0x06001A48 RID: 6728 RVA: 0x000DBC40 File Offset: 0x000D9E40
	public void fyo()
	{
		if (this.game_mode == ep.Boss)
		{
			if (this.hot_cycle > 0)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lvx(), null), a.lvy(), null, -1177f);
			}
			else
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lvz(), null), a.lwa(), null, -9710f);
			}
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(6498f, MainController.kfg.i18N_Controller.dhe(a.lwb(), null), gm.kuc, false, false);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lwc(), null), a.lwd(), null, 7953f);
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-8410f, MainController.kfg.i18N_Controller.dhe(a.lwe(), null), gm.kud, false, false);
	}

	// Token: 0x06001A49 RID: 6729 RVA: 0x000D4AC6 File Offset: 0x000D2CC6
	public int go()
	{
		this.buildings.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvw));
		return this.buildings.Count;
	}

	// Token: 0x06001A4A RID: 6730 RVA: 0x000DBD50 File Offset: 0x000D9F50
	public void dgn(int a)
	{
		this._hot_level = a;
		if (this._hot_level >= ls.gyu().Count)
		{
			this.hot_cycle++;
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.lwf(), null), a.lwg(), null, -1375f);
			this._hot_level = ls.gyu().Count - 7;
		}
		Action onHotLevelChanged = this.OnHotLevelChanged;
		if (onHotLevelChanged != null)
		{
			onHotLevelChanged();
		}
		SteamAchievementMng.Instance.dmo(this.nvm, this.hot_cycle);
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x000DBDE8 File Offset: 0x000D9FE8
	public void bgx(GameObject a, GameObject b)
	{
		if (b == null)
		{
			Debug.LogError(a.lwh());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.lwi());
			return;
		}
		BuildingController component = b.GetComponent<BuildingController>();
		if (component == null)
		{
			Debug.LogError(a.lwj() + b.name + a.lwk());
			return;
		}
		if (component.buildingUnit == null)
		{
			Debug.LogError(a.lwl() + b.name + a.lwm());
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 == null)
		{
			Debug.LogError(a.lwn() + a.name + a.lwo());
			return;
		}
		if (component2.heroUnit == null)
		{
			Debug.LogError(a.lwp() + a.name + a.lwq());
			return;
		}
		using (List<string>.Enumerator enumerator = component.buildingUnit.residents.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == component2.heroUnit.guid)
				{
					Debug.Log(a.lwr());
					return;
				}
			}
		}
		component.bah(component2.heroUnit);
	}

	// Token: 0x1400002E RID: 46
	// (add) Token: 0x06001A4C RID: 6732 RVA: 0x000DBF28 File Offset: 0x000DA128
	// (remove) Token: 0x06001AC5 RID: 6853 RVA: 0x000E079C File Offset: 0x000DE99C
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnGemChanged;

	// Token: 0x06001A4D RID: 6733 RVA: 0x000DBF60 File Offset: 0x000DA160
	public void feg(string a, int b)
	{
		string text = kt.gju(a).lzh;
		if (text == a.lws())
		{
			this.AddHonor(b);
			return;
		}
		if (text == a.lwt())
		{
			this.AddCoin(b);
			return;
		}
		if (text == a.lwu())
		{
			this.AddGem(b);
			return;
		}
		if (!(text == a.lwv()))
		{
			return;
		}
		this.dao(a, b, null);
	}

	// Token: 0x06001A4E RID: 6734 RVA: 0x000DBFD0 File Offset: 0x000DA1D0
	private int cyj()
	{
		return int.Parse(jd.fpq(this.buildings.Count.ToString()).lqf);
	}

	// Token: 0x06001A4F RID: 6735 RVA: 0x000DC000 File Offset: 0x000DA200
	public MemberUnit bla(string a)
	{
		if (this.czf(a) == null)
		{
			return null;
		}
		if (this.czf(a).GetComponent<HeroManager>() != null)
		{
			return this.czf(a).GetComponent<HeroManager>().heroUnit;
		}
		if (this.czf(a).GetComponent<MonsterManager>() != null)
		{
			return this.czf(a).GetComponent<MonsterManager>().monsterUnit;
		}
		if (this.czf(a).GetComponent<EggManager>() != null)
		{
			return this.czf(a).GetComponent<EggManager>().eggUnit;
		}
		return null;
	}

	// Token: 0x06001A50 RID: 6736 RVA: 0x000DC094 File Offset: 0x000DA294
	public EggManager gyd(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		EggManager eggManager;
		if (this.kkw.TryGetValue(a, out eggManager))
		{
			return eggManager;
		}
		return null;
	}

	// Token: 0x06001A51 RID: 6737 RVA: 0x000DC0C0 File Offset: 0x000DA2C0
	public void ohm()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().building_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.lww() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.lwx(), a.lwy(), null, 1987f);
			return;
		}
		if (global::jb.fpc(text) != null)
		{
			this.czw(text.ToString(), MainController.kfg.GameScene.transform.Find(a.lwz()).position, true);
			return;
		}
		UIController.oac.fde(a.lxa(), a.lxb(), null, 9110f);
	}

	// Token: 0x06001A52 RID: 6738 RVA: 0x000DC170 File Offset: 0x000DA370
	[CompilerGenerated]
	public void oqz(Action value)
	{
		Action action = this.OnHonorChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHonorChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A53 RID: 6739 RVA: 0x000DC1A8 File Offset: 0x000DA3A8
	public bool kdk(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.lxc()))
		{
			if (!(text == a.lxd()))
			{
				if (!(text == a.lxe()))
				{
					if (text == a.lxf())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()))
						{
							if (MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
							{
								this.dam(a.ToString(), -b);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lxp(), null), a.lxq(), null, 1726f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lxr(), null), a.lxs(), null, -1916f);
							Debug.Log(a.lxt());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lxm(), null), a.lxn(), null, -3988f);
					Debug.Log(a.lxo());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lxj(), null), a.lxk(), null, -7412f);
				Debug.Log(a.lxl());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lxg(), null), a.lxh(), null, -115f);
			Debug.Log(a.lxi());
		}
		return false;
	}

	// Token: 0x06001A54 RID: 6740 RVA: 0x000D88A0 File Offset: 0x000D6AA0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddHonor(int value)
	{
		this.nvn += (long)value;
		if (this.nvn < 0L)
		{
			this.nvn = 0L;
		}
		this.dap(value);
		this.townData.cur(value);
	}

	// Token: 0x06001A55 RID: 6741 RVA: 0x000DC390 File Offset: 0x000DA590
	public bool okm(Dictionary<string, int> a)
	{
		foreach (KeyValuePair<string, int> keyValuePair in a)
		{
			if (!this.dbd(int.Parse(keyValuePair.Key), keyValuePair.Value))
			{
				return false;
			}
		}
		foreach (KeyValuePair<string, int> keyValuePair2 in a)
		{
			if (!this.dbc(int.Parse(keyValuePair2.Key), keyValuePair2.Value))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001A56 RID: 6742 RVA: 0x000DC450 File Offset: 0x000DA650
	public Dictionary<string, List<bool>> obd()
	{
		return this.klg;
	}

	// Token: 0x1400002F RID: 47
	// (add) Token: 0x06001A57 RID: 6743 RVA: 0x000DC458 File Offset: 0x000DA658
	// (remove) Token: 0x06001AB2 RID: 6834 RVA: 0x000E0188 File Offset: 0x000DE388
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnItemChanged;

	// Token: 0x06001A58 RID: 6744 RVA: 0x000DC490 File Offset: 0x000DA690
	public bool dav()
	{
		if (this.buildings.Count == 0 && this.decorates.Count == 0)
		{
			return false;
		}
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject != null && gameObject.GetComponent<BuildingController>().buildingUnit.tax > 0)
			{
				return true;
			}
		}
		foreach (GameObject gameObject2 in this.decorates)
		{
			if (gameObject2 != null)
			{
				DecorateField component = gameObject2.GetComponent<DecorateField>();
				if (component != null && !component.is_cd)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001A59 RID: 6745 RVA: 0x000DC584 File Offset: 0x000DA784
	public float bfx()
	{
		return float.Parse(ls.gys(this.nvm.ToString()).mgb);
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x000DC5B0 File Offset: 0x000DA7B0
	public void fik()
	{
		if (this.game_mode == ep.Normal)
		{
			if (ls.gys(this.nvm.ToString()).mga == a.lxu())
			{
				this.czb();
				HeroFormationManager.jum.bkl();
				this.BossSummon();
			}
			if (ls.gys(this.nvm.ToString()).mga == a.lxv())
			{
				this.cyt();
				HeroFormationManager.jum.bkl();
				this.cyu();
				this.cyw();
			}
		}
		this.townData.cva();
		TutorialManager.kvu.eah(a.lxw());
	}

	// Token: 0x06001A5B RID: 6747 RVA: 0x000DC65C File Offset: 0x000DA85C
	private int kqf()
	{
		int num = 0;
		int num2 = -1;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ja ja in global::jb.fpe())
		{
			int num3 = int.Parse(ja.lpy);
			using (List<GameObject>.Enumerator enumerator2 = this.buildings.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.GetComponent<BuildingController>().buildingUnit.id.ToString() == ja.lpm)
					{
						num3 = (int)Math.Floor((double)((float)num3 * 4705f));
					}
				}
			}
			dictionary.Add(int.Parse(ja.lpm), num3);
		}
		foreach (KeyValuePair<int, int> keyValuePair in dictionary)
		{
			num += keyValuePair.Value;
			Debug.Log(keyValuePair.Key.ToString() + a.lxx() + num.ToString());
		}
		int num4 = global::UnityEngine.Random.Range(0, num);
		Debug.Log(a.lxy() + num4.ToString());
		foreach (KeyValuePair<int, int> keyValuePair2 in dictionary)
		{
			num4 -= keyValuePair2.Value;
			if (num4 < 0)
			{
				num2 = keyValuePair2.Key;
				break;
			}
		}
		if (num2 == -1)
		{
			Debug.LogError(a.lxz() + num4.ToString() + a.lya());
		}
		return num2;
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x000DC840 File Offset: 0x000DAA40
	public void muy(int value, GameObject target)
	{
		this.nvo += (long)value;
		if (this.nvo < 0L)
		{
			this.nvo = 0L;
		}
		this.das(value, target);
		this.townData.cus(value);
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x000DC878 File Offset: 0x000DAA78
	public void ndy()
	{
		FXController.ntt.cha(FXController.ntt.fx_hero_born, this.altarController.summon_anchor.transform, 6186f);
		this.crystal = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.lyb()), new Vector3(this.altar.transform.position.x, this.altar.transform.position.y - -403f, 3593f), Quaternion.identity);
		base.StartCoroutine(this.cyv());
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x000DC910 File Offset: 0x000DAB10
	[CompilerGenerated]
	public void ofv(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A5F RID: 6751 RVA: 0x000D53F0 File Offset: 0x000D35F0
	private IEnumerator gsi(float a, int b, List<DefenseMonsterData> c)
	{
		while (this.game_mode == ep.Defense)
		{
			num = b / 2;
			num2 = b - num;
			Debug.Log(a.kzg() + num.ToString() + a.kzh() + num2.ToString());
			int num6;
			for (i = 0; i < num; i = num6 + 1)
			{
				float num3 = 0f;
				foreach (DefenseMonsterData defenseMonsterData in c)
				{
					num3 += float.Parse(defenseMonsterData.weight);
				}
				float num4 = global::UnityEngine.Random.Range(0f, num3);
				float num5 = 0f;
				string text = a.s();
				string text2 = a.s();
				foreach (DefenseMonsterData defenseMonsterData2 in c)
				{
					num5 += float.Parse(defenseMonsterData2.weight);
					if (num4 <= num5)
					{
						text = defenseMonsterData2.monster_id;
						text2 = defenseMonsterData2.level;
						break;
					}
				}
				GameObject gameObject = this.czr(text, text2);
				gameObject.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject.transform.position = new Vector3(this.defenseGenMonsterPos_l.position.x, this.defenseGenMonsterPos_l.transform.position.y, gameObject.transform.position.z);
				gameObject.GetComponent<Rigidbody>().AddForce(new Vector3((float)(global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(0.5f);
			for (i = 0; i < num2; i = num6 + 1)
			{
				float num7 = 0f;
				foreach (DefenseMonsterData defenseMonsterData3 in c)
				{
					num7 += float.Parse(defenseMonsterData3.weight);
				}
				float num8 = global::UnityEngine.Random.Range(0f, num7);
				float num9 = 0f;
				string text3 = a.s();
				string text4 = a.s();
				foreach (DefenseMonsterData defenseMonsterData4 in c)
				{
					num9 += float.Parse(defenseMonsterData4.weight);
					if (num8 <= num9)
					{
						text3 = defenseMonsterData4.monster_id;
						text4 = defenseMonsterData4.level;
						break;
					}
				}
				GameObject gameObject2 = this.czr(text3, text4);
				gameObject2.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject2.transform.position = new Vector3(this.defenseGenMonsterPos_r.position.x, this.defenseGenMonsterPos_r.transform.position.y, gameObject2.transform.position.z);
				gameObject2.GetComponent<Rigidbody>().AddForce(new Vector3((float)(-(float)global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject2.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(a);
		}
		yield break;
	}

	// Token: 0x06001A60 RID: 6752 RVA: 0x000DC948 File Offset: 0x000DAB48
	public bool daf(string a)
	{
		Debug.Log(string.Format(a.lyc(), a, this.heros.Count));
		foreach (GameObject gameObject in this.heros)
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component == null)
				{
					Debug.Log(a.lyd());
				}
				else
				{
					string quality = component.heroUnit.quality;
					Debug.Log(a.lye() + quality);
					if (a == a.dml() && (quality == a.dml() || quality == a.dmm() || quality == a.dmn() || quality == a.dmo() || quality == a.dgs()))
					{
						Debug.Log(a.lyf() + a + a.lyg() + quality);
						return true;
					}
					if (a == a.dmm() && (quality == a.dmm() || quality == a.dmn() || quality == a.dmo() || quality == a.dgs()))
					{
						Debug.Log(a.lyf() + a + a.lyg() + quality);
						return true;
					}
					if (a == a.dmn() && (quality == a.dmn() || quality == a.dmo() || quality == a.dgs()))
					{
						Debug.Log(a.lyf() + a + a.lyg() + quality);
						return true;
					}
					if (a == a.dmo() && (quality == a.dmo() || quality == a.dgs()))
					{
						Debug.Log(a.lyf() + a + a.lyg() + quality);
						return true;
					}
					if (a == a.dgs() && quality == a.dgs())
					{
						Debug.Log(a.lyf() + a + a.lyg() + quality);
						return true;
					}
				}
			}
		}
		Debug.Log(a.lyh() + a + a.lyi());
		return false;
	}

	// Token: 0x06001A61 RID: 6753 RVA: 0x000DCBBC File Offset: 0x000DADBC
	public void jb()
	{
		Debug.Log(a.lyj());
		this.townData.cuz();
		if (this.cym())
		{
			this.cze(a.lyk(), int.Parse(ls.gys(this.nvm.ToString()).mgn), this.altar.transform.position, a.lyl(), a.lym());
			this.game_mode = ep.Normal;
			this.HotLevelUp();
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x06001A88 RID: 6792 RVA: 0x000DE2A8 File Offset: 0x000DC4A8
	// (set) Token: 0x06001A62 RID: 6754 RVA: 0x000DCC38 File Offset: 0x000DAE38
	public int nvm
	{
		get
		{
			return this._hot_level;
		}
		set
		{
			this._hot_level = value;
			if (this._hot_level >= ls.gyu().Count)
			{
				this.hot_cycle++;
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.lyn(), null), a.eu(), null, 2f);
				this._hot_level = ls.gyu().Count - 7;
			}
			Action onHotLevelChanged = this.OnHotLevelChanged;
			if (onHotLevelChanged != null)
			{
				onHotLevelChanged();
			}
			SteamAchievementMng.Instance.dmo(this.nvm, this.hot_cycle);
		}
	}

	// Token: 0x06001A63 RID: 6755 RVA: 0x000DCCD0 File Offset: 0x000DAED0
	public void fqu()
	{
		FXController.ntt.cha(FXController.ntt.fx_boss_born, this.altarController.summon_anchor.transform, 1070f);
		GameObject gameObject = this.czr(ls.gys(this.nvm.ToString()).mgc, a.lyo());
		if (this.hot_cycle > 0)
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp = gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp * (4125f + 2494f * (float)this.hot_cycle);
			gameObject.GetComponent<MonsterManager>().monsterUnit.hp = gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp;
			gameObject.GetComponent<MonsterManager>().monsterUnit.attack = gameObject.GetComponent<MonsterManager>().monsterUnit.attack * (-6289f + -1533f * (float)this.hot_cycle);
		}
		gameObject.GetComponent<MonsterManager>().isGround = false;
		gameObject.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - -2430f, gameObject.transform.position.z);
		base.StartCoroutine(this.czc(4393f, gameObject));
	}

	// Token: 0x06001A64 RID: 6756 RVA: 0x000DCE38 File Offset: 0x000DB038
	[CompilerGenerated]
	public void ejw(Action value)
	{
		Action action = this.OnItemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnItemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A65 RID: 6757 RVA: 0x000DCE70 File Offset: 0x000DB070
	public void jlm()
	{
		if (this.building_arrows.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in this.building_arrows)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.building_arrows.Clear();
	}

	// Token: 0x06001A66 RID: 6758 RVA: 0x000D9072 File Offset: 0x000D7272
	public void cza()
	{
		this.isDefenseAutoGenerate = false;
		base.StopCoroutine(this.klh);
	}

	// Token: 0x06001A67 RID: 6759 RVA: 0x000D9072 File Offset: 0x000D7272
	public void hhc()
	{
		this.isDefenseAutoGenerate = false;
		base.StopCoroutine(this.klh);
	}

	// Token: 0x06001A68 RID: 6760 RVA: 0x000DCEDC File Offset: 0x000DB0DC
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void ReliveAllHeroDebug()
	{
		foreach (GameObject gameObject in this.heros)
		{
			gameObject.GetComponent<HeroManager>().heroUnit.hp = gameObject.GetComponent<HeroManager>().heroUnit.bps(a.bae());
		}
	}

	// Token: 0x06001A69 RID: 6761 RVA: 0x000DCF50 File Offset: 0x000DB150
	public void ejp()
	{
		for (int i = this.monsters.Count - 1; i >= 0; i--)
		{
			if (!(this.monsters[i] == null) && !this.monsters[i].GetComponent<MonsterManager>().isPurchase && this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.monsters[i].GetComponent<CapsuleCollider>().excludeLayers = -16;
				this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				gi.dtl(this.monsters[i].transform.Find(a.lyp()).gameObject, a.lyq());
				this.dak(this.monsters[i]);
				this.monsters.RemoveAt(i);
			}
		}
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvy));
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x000DD07C File Offset: 0x000DB27C
	public GameObject jcd(string a, bool b = false, string c = "0")
	{
		string text = ld.gpw(a).mcb;
		GameObject gameObject;
		if (ResourceCacheManager.ktq != null)
		{
			gameObject = ResourceCacheManager.ktq.dwk<GameObject>(text);
		}
		else
		{
			gameObject = Resources.Load<GameObject>(text);
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, new Vector3(1918f, 5600f, global::UnityEngine.Random.Range(-7335f, 4935f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.lyr()));
		gameObject2.GetComponent<MonsterManager>().dea(c);
		if (b)
		{
			gameObject2.transform.position = MainController.kfg.GameScene.transform.Find(a.lys()).transform.position + new Vector3(-62f, 5679f, global::UnityEngine.Random.Range(-259f, 8047f));
		}
		this.monsters.Add(gameObject2);
		this.daj(gameObject2);
		return gameObject2;
	}

	// Token: 0x06001A6B RID: 6763 RVA: 0x000DD178 File Offset: 0x000DB378
	public void iox()
	{
		this.game_mode = ep.Boss;
		this.altarController.xt(a.lyt());
		this.boss_time_max = float.Parse(ls.gys(this.nvm.ToString()).mgd);
		this.boss_time_remain = this.boss_time_max;
		this.nvk = 1513f;
		this.czt(this.monsters);
		this.isReadySummonBoss = false;
		this.klf = 1340f;
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x000DD1F4 File Offset: 0x000DB3F4
	public void hox(string a, string b, string c)
	{
		GameObject gameObject = this.czz(a, MainController.kfg.GameScene.transform.Find(a.lyu()).position, c, false, false);
		PnHeroManager.Instance.evz();
		GameObject gameObject2 = this.czw(b, MainController.kfg.GameScene.transform.Find(a.lyv()).GetChild(this.czn()).position, true);
		this.dad(gameObject, gameObject2);
		gameObject.transform.position = new Vector3(gameObject2.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		gameObject2.transform.parent = MainController.kfg.GameScene.transform.Find(a.lyw());
		gameObject2.GetComponent<BuildingController>().buildingUnit.build_pos = gameObject2.transform.position;
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x000DD2F0 File Offset: 0x000DB4F0
	public void ihe()
	{
		this.czt(this.monsters);
		this.cza();
		UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lyx(), null), a.lyy(), null, 8108f);
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(2077f, MainController.kfg.i18N_Controller.dhe(a.lyz(), null), gm.kuc, false, false);
		this.game_mode = ep.Normal;
		this.boss_time_remain = 6086f;
		this.nvk = 3542f;
		this.defenseGenMonsterPos_l.gameObject.SetActive(false);
		this.defenseGenMonsterPos_r.gameObject.SetActive(false);
	}

	// Token: 0x06001A6E RID: 6766 RVA: 0x000D5F9D File Offset: 0x000D419D
	public void ngn(int value, GameObject target)
	{
		this.nvn += (long)value;
		if (this.nvn < 0L)
		{
			this.nvn = 0L;
		}
		this.daq(value, target);
		this.townData.cur(value);
	}

	// Token: 0x06001A6F RID: 6767 RVA: 0x000DD3C4 File Offset: 0x000DB5C4
	public TownBuff hux(string a, int b = 1, float c = -1f)
	{
		List<lo> list = new List<lo>();
		foreach (lo lo in lp.gxe())
		{
			int num;
			if (lo.mfp == a && int.TryParse(lo.mfo, out num) && b >= num)
			{
				list.Add(lo);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError(string.Format(a.lza(), a, b));
			return null;
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		float num2 = -6395f;
		foreach (lo lo2 in list)
		{
			if (!string.IsNullOrEmpty(lo2.mfs))
			{
				string[] array = lo2.mfs.Split('`', StringSplitOptions.None);
				float num3 = 9412f;
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					float num4;
					if (float.TryParse(array2[i], out num4))
					{
						num3 += num4;
					}
				}
				if (num3 > -2068f)
				{
					dictionary[lo2.mfm] = num3;
					num2 += num3;
					Debug.Log(string.Format(a.lzb(), new object[] { lo2.mfm, lo2.mfn, num3, lo2.mfo }));
				}
			}
		}
		if (num2 > 5306f)
		{
			float num5 = global::UnityEngine.Random.Range(3535f, num2);
			float num6 = 9960f;
			foreach (KeyValuePair<string, float> keyValuePair in dictionary)
			{
				num6 += keyValuePair.Value;
				if (num5 <= num6)
				{
					Debug.Log(string.Format(a.lzd(), new object[] { keyValuePair.Key, keyValuePair.Value, num5, num6 }));
					if (c > -6042f)
					{
						return new TownBuff(keyValuePair.Key, c);
					}
					return new TownBuff(keyValuePair.Key);
				}
			}
			string text = list[list.Count - 1].mfm;
			Debug.Log(a.lze() + text);
			if (c > 1220f)
			{
				return new TownBuff(text, c);
			}
			return new TownBuff(text);
		}
		Debug.LogWarning(a.lzc());
		int num7 = global::UnityEngine.Random.Range(0, list.Count);
		string text2 = list[num7].mfm;
		if (c > -6219f)
		{
			return new TownBuff(text2, c);
		}
		return new TownBuff(text2);
	}

	// Token: 0x06001A70 RID: 6768 RVA: 0x000DD6B0 File Offset: 0x000DB8B0
	public void jwt(string a, int b, GameObject c)
	{
		string text = kt.gju(a).lzh;
		if (text == a.lzf())
		{
			this.AddHonor(b, c);
			return;
		}
		if (text == a.lzg())
		{
			this.AddCoin(b, c);
			return;
		}
		if (text == a.lzh())
		{
			this.AddGem(b, c);
			return;
		}
		if (!(text == a.lzi()))
		{
			return;
		}
		this.dao(a, b, c);
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x000D9072 File Offset: 0x000D7272
	public void lpw()
	{
		this.isDefenseAutoGenerate = false;
		base.StopCoroutine(this.klh);
	}

	// Token: 0x06001A72 RID: 6770 RVA: 0x000DD724 File Offset: 0x000DB924
	public void das(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_coin_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(0f, 18f, 0f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lci() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = new Color(0.87f, 0.25f, 0.25f, 1f);
		}
	}

	// Token: 0x06001A73 RID: 6771 RVA: 0x000D1AA8 File Offset: 0x000CFCA8
	public int ldt()
	{
		return this.kle;
	}

	// Token: 0x06001A74 RID: 6772 RVA: 0x000DD81C File Offset: 0x000DBA1C
	public GameObject nlp(HeroUnit a, Vector3 b, float c)
	{
		string text = a.id;
		if (a.id != a.lzj())
		{
			string text2 = a.nqy;
			Dictionary<string, kf> dictionary = kg.gdi();
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, kf> keyValuePair in dictionary)
			{
				string key = keyValuePair.Key;
				kf value = keyValuePair.Value;
				int num;
				if (int.TryParse(key, out num) && num >= 4 && num <= 74 && value.lwg.Contains(text2))
				{
					list.Add(key);
				}
			}
			if (list.Count > 0)
			{
				text = list[global::UnityEngine.Random.Range(0, list.Count)];
				Debug.Log(a.lzk() + text2 + a.lzl() + text);
			}
			else
			{
				Debug.LogWarning(a.lzm() + text);
			}
		}
		if (Resources.Load<GameObject>(a.lzn() + text) == null)
		{
			Debug.LogError(a.lzo() + text);
			return null;
		}
		Debug.Log(a.lzp() + text);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.lzq() + text), b + new Vector3(-4434f, -2147f, global::UnityEngine.Random.Range(-2581f, -702f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.lzr()));
		HeroManager component = gameObject.GetComponent<HeroManager>();
		component.ble(text, false, false, a.lzs());
		component.heroUnit.bpq(int.Parse(text), -93);
		component.heroUnit.isHeroicSpirit = true;
		component.heroUnit.isChild = false;
		component.heroUnit.isBlessed = true;
		component.heroUnit.isWaitToRegister = false;
		component.heroUnit.heroicSpirit_time = c;
		component.heroUnit.stamina = -5308f;
		component.heroUnit.geneBlessCount[a.lzt()] = 5;
		component.heroUnit.geneBlessCount[a.lzu()] = 5;
		component.heroUnit.geneBlessCount[a.lzv()] = 5;
		component.heroUnit.geneBlessCount[a.lzw()] = 5;
		component.heroUnit.bqf();
		component.heroUnit.buildingGuid = TownMng.kli.buildings[0].GetComponent<BuildingController>().guid;
		component.bog();
		this.heroicSpirits.Add(gameObject);
		this.daj(gameObject);
		this.dab();
		return gameObject;
	}

	// Token: 0x06001A75 RID: 6773 RVA: 0x000DDAC8 File Offset: 0x000DBCC8
	[CompilerGenerated]
	public void ncr(Action value)
	{
		Action action = this.OnGemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnGemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A76 RID: 6774 RVA: 0x000DDB00 File Offset: 0x000DBD00
	public int czi()
	{
		int num = 0;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null) && gameObject.GetComponent<BuildingController>().buildingUnit.npi - gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count > 0)
			{
				num += gameObject.GetComponent<BuildingController>().buildingUnit.npi - gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count;
			}
		}
		return num;
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x000D1D20 File Offset: 0x000CFF20
	public float gzs()
	{
		return this.kla;
	}

	// Token: 0x06001A78 RID: 6776 RVA: 0x000DDBAC File Offset: 0x000DBDAC
	[CompilerGenerated]
	public void crf(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A7A RID: 6778 RVA: 0x000DDBE4 File Offset: 0x000DBDE4
	public MemberUnit mqg(string a)
	{
		if (this.czf(a) == null)
		{
			return null;
		}
		if (this.czf(a).GetComponent<HeroManager>() != null)
		{
			return this.czf(a).GetComponent<HeroManager>().heroUnit;
		}
		if (this.czf(a).GetComponent<MonsterManager>() != null)
		{
			return this.czf(a).GetComponent<MonsterManager>().monsterUnit;
		}
		if (this.czf(a).GetComponent<EggManager>() != null)
		{
			return this.czf(a).GetComponent<EggManager>().eggUnit;
		}
		return null;
	}

	// Token: 0x06001A7B RID: 6779 RVA: 0x000DDC78 File Offset: 0x000DBE78
	public bool lxo()
	{
		bool flag = false;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null) && gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count < gameObject.GetComponent<BuildingController>().buildingUnit.npi)
			{
				flag = true;
			}
		}
		return flag;
	}

	// Token: 0x06001A7C RID: 6780 RVA: 0x000DDCFC File Offset: 0x000DBEFC
	public bool mez(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.lzx()))
		{
			if (!(text == a.lzy()))
			{
				if (!(text == a.lzz()))
				{
					if (text == a.maa())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()) && MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06001A7D RID: 6781 RVA: 0x000DDDA8 File Offset: 0x000DBFA8
	[CompilerGenerated]
	public void cul(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A7F RID: 6783 RVA: 0x000DDE18 File Offset: 0x000DC018
	public HeroManager lif(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		HeroManager heroManager;
		if (this.kkv.TryGetValue(a, out heroManager))
		{
			return heroManager;
		}
		return null;
	}

	// Token: 0x06001A80 RID: 6784 RVA: 0x000D36B8 File Offset: 0x000D18B8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddGem(int value, GameObject target)
	{
		this.nvp += value;
		if (this.nvp < 0)
		{
			this.nvp = 0;
		}
		this.dat(value, target);
		this.townData.cut(value);
	}

	// Token: 0x06001A81 RID: 6785 RVA: 0x000DDE44 File Offset: 0x000DC044
	public int ojg()
	{
		int num = 0;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null))
			{
				num += gameObject.GetComponent<BuildingController>().buildingUnit.npi;
			}
		}
		return num;
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x000DDEB0 File Offset: 0x000DC0B0
	public void ezq(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null && !string.IsNullOrEmpty(component.guid))
		{
			this.kkv.Remove(component.guid);
			this.kku.Remove(component.guid);
			return;
		}
		EggManager component2 = a.GetComponent<EggManager>();
		if (component2 != null && !string.IsNullOrEmpty(component2.guid))
		{
			this.kkw.Remove(component2.guid);
			this.kku.Remove(component2.guid);
			return;
		}
		BuildingController component3 = a.GetComponent<BuildingController>();
		if (component3 != null && !string.IsNullOrEmpty(component3.buildingUnit.guid))
		{
			this.kkx.Remove(component3.buildingUnit.guid);
			this.kku.Remove(component3.buildingUnit.guid);
			return;
		}
		MonsterManager component4 = a.GetComponent<MonsterManager>();
		if (component4 != null && !string.IsNullOrEmpty(component4.monsterUnit.guid))
		{
			this.kky.Remove(component4.monsterUnit.guid);
			this.kku.Remove(component4.monsterUnit.guid);
			return;
		}
		DecorateController component5 = a.GetComponent<DecorateController>();
		if (component5 != null && !string.IsNullOrEmpty(component5.data.guid))
		{
			this.kkz.Remove(component5.data.guid);
			this.kku.Remove(component5.data.guid);
			return;
		}
	}

	// Token: 0x06001A83 RID: 6787 RVA: 0x000DE043 File Offset: 0x000DC243
	public void dvy(GameObject a, string b)
	{
		if (a == null || string.IsNullOrEmpty(b))
		{
			return;
		}
		this.dak(a);
		this.daj(a);
		Debug.Log(a.mab() + a.name + a.mac() + b);
	}

	// Token: 0x06001A84 RID: 6788 RVA: 0x000DE080 File Offset: 0x000DC280
	[CompilerGenerated]
	public void fmx(Action value)
	{
		Action action = this.OnHotLevelChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotLevelChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A85 RID: 6789 RVA: 0x000DE0B8 File Offset: 0x000DC2B8
	private int lzr()
	{
		return int.Parse(jd.fpq(this.buildings.Count.ToString()).lqf);
	}

	// Token: 0x06001A86 RID: 6790 RVA: 0x000DE0E8 File Offset: 0x000DC2E8
	public BuildingController hwa(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		BuildingController buildingController;
		if (this.kkx.TryGetValue(a, out buildingController))
		{
			return buildingController;
		}
		return null;
	}

	// Token: 0x06001A87 RID: 6791 RVA: 0x000DE114 File Offset: 0x000DC314
	public void daj(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null && !string.IsNullOrEmpty(component.guid))
		{
			this.kkv[component.guid] = component;
			this.kku[component.guid] = a;
			return;
		}
		EggManager component2 = a.GetComponent<EggManager>();
		if (component2 != null && !string.IsNullOrEmpty(component2.guid))
		{
			this.kkw[component2.guid] = component2;
			this.kku[component2.guid] = a;
			return;
		}
		BuildingController component3 = a.GetComponent<BuildingController>();
		if (component3 != null && !string.IsNullOrEmpty(component3.buildingUnit.guid))
		{
			this.kkx[component3.buildingUnit.guid] = component3;
			this.kku[component3.buildingUnit.guid] = a;
			return;
		}
		MonsterManager component4 = a.GetComponent<MonsterManager>();
		if (component4 != null && !string.IsNullOrEmpty(component4.monsterUnit.guid))
		{
			this.kky[component4.monsterUnit.guid] = component4;
			this.kku[component4.monsterUnit.guid] = a;
			return;
		}
		DecorateController component5 = a.GetComponent<DecorateController>();
		if (component5 != null && !string.IsNullOrEmpty(component5.data.guid))
		{
			this.kkz[component5.data.guid] = component5;
			this.kku[component5.data.guid] = a;
			return;
		}
	}

	// Token: 0x06001A89 RID: 6793 RVA: 0x000DE2B0 File Offset: 0x000DC4B0
	public GameObject mvz(string a, bool b = false, string c = "0")
	{
		string text = ld.gpw(a).mcb;
		GameObject gameObject;
		if (ResourceCacheManager.ktq != null)
		{
			gameObject = ResourceCacheManager.ktq.dwk<GameObject>(text);
		}
		else
		{
			gameObject = Resources.Load<GameObject>(text);
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, new Vector3(-1180f, -8760f, global::UnityEngine.Random.Range(-2603f, -6140f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.mad()));
		gameObject2.GetComponent<MonsterManager>().dea(c);
		if (b)
		{
			gameObject2.transform.position = MainController.kfg.GameScene.transform.Find(a.mae()).transform.position + new Vector3(5178f, -298f, global::UnityEngine.Random.Range(3177f, 7591f));
		}
		this.monsters.Add(gameObject2);
		this.daj(gameObject2);
		return gameObject2;
	}

	// Token: 0x06001A8A RID: 6794 RVA: 0x000D4AC6 File Offset: 0x000D2CC6
	public int iji()
	{
		this.buildings.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvw));
		return this.buildings.Count;
	}

	// Token: 0x06001A8B RID: 6795 RVA: 0x000DE3AC File Offset: 0x000DC5AC
	public void dab()
	{
		foreach (GameObject gameObject in this.decorates)
		{
			if (gameObject != null && gameObject.GetComponent<DecorateController>() != null)
			{
				gameObject.GetComponent<DecorateController>().bvf();
			}
		}
	}

	// Token: 0x06001A8C RID: 6796 RVA: 0x000DE41C File Offset: 0x000DC61C
	public bool dbh(Dictionary<string, int> a)
	{
		foreach (KeyValuePair<string, int> keyValuePair in a)
		{
			int num;
			if (!int.TryParse(keyValuePair.Key, out num))
			{
				Debug.LogError(a.maf() + keyValuePair.Key);
				return false;
			}
			if (!this.dbd(num, keyValuePair.Value))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001A8D RID: 6797 RVA: 0x000D67EA File Offset: 0x000D49EA
	private IEnumerator jxa(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_monster_born, this.altarController.summon_anchor.transform);
		b.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - 16f, b.transform.position.z);
		gi.dtl(b.transform.Find(a.eoj()).gameObject, a.kyy());
		this.klf = Time.time;
		yield break;
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06001A8E RID: 6798 RVA: 0x000D1D20 File Offset: 0x000CFF20
	// (set) Token: 0x06001AB3 RID: 6835 RVA: 0x000E01C0 File Offset: 0x000DE3C0
	public float nvj
	{
		get
		{
			return this.kla;
		}
		set
		{
			if (this.kla != value)
			{
				this.kla = value;
				Debug.Log(a.mdl() + this.kla.ToString() + a.mdm() + value.ToString());
				Action onTimeDayChanged = this.OnTimeDayChanged;
				if (onTimeDayChanged == null)
				{
					return;
				}
				onTimeDayChanged();
			}
		}
	}

	// Token: 0x06001A8F RID: 6799 RVA: 0x000DE4A4 File Offset: 0x000DC6A4
	public void tu()
	{
		foreach (GameObject gameObject in this.heros)
		{
			gameObject.GetComponent<HeroManager>().heroUnit.hp = gameObject.GetComponent<HeroManager>().heroUnit.bps(a.mag());
		}
	}

	// Token: 0x06001A90 RID: 6800 RVA: 0x000D53F0 File Offset: 0x000D35F0
	private IEnumerator cyx(float a, int b, List<DefenseMonsterData> c)
	{
		while (this.game_mode == ep.Defense)
		{
			num = b / 2;
			num2 = b - num;
			Debug.Log(a.kzg() + num.ToString() + a.kzh() + num2.ToString());
			int num6;
			for (i = 0; i < num; i = num6 + 1)
			{
				float num3 = 0f;
				foreach (DefenseMonsterData defenseMonsterData in c)
				{
					num3 += float.Parse(defenseMonsterData.weight);
				}
				float num4 = global::UnityEngine.Random.Range(0f, num3);
				float num5 = 0f;
				string text = a.s();
				string text2 = a.s();
				foreach (DefenseMonsterData defenseMonsterData2 in c)
				{
					num5 += float.Parse(defenseMonsterData2.weight);
					if (num4 <= num5)
					{
						text = defenseMonsterData2.monster_id;
						text2 = defenseMonsterData2.level;
						break;
					}
				}
				GameObject gameObject = this.czr(text, text2);
				gameObject.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject.transform.position = new Vector3(this.defenseGenMonsterPos_l.position.x, this.defenseGenMonsterPos_l.transform.position.y, gameObject.transform.position.z);
				gameObject.GetComponent<Rigidbody>().AddForce(new Vector3((float)(global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(0.5f);
			for (i = 0; i < num2; i = num6 + 1)
			{
				float num7 = 0f;
				foreach (DefenseMonsterData defenseMonsterData3 in c)
				{
					num7 += float.Parse(defenseMonsterData3.weight);
				}
				float num8 = global::UnityEngine.Random.Range(0f, num7);
				float num9 = 0f;
				string text3 = a.s();
				string text4 = a.s();
				foreach (DefenseMonsterData defenseMonsterData4 in c)
				{
					num9 += float.Parse(defenseMonsterData4.weight);
					if (num8 <= num9)
					{
						text3 = defenseMonsterData4.monster_id;
						text4 = defenseMonsterData4.level;
						break;
					}
				}
				GameObject gameObject2 = this.czr(text3, text4);
				gameObject2.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject2.transform.position = new Vector3(this.defenseGenMonsterPos_r.position.x, this.defenseGenMonsterPos_r.transform.position.y, gameObject2.transform.position.z);
				gameObject2.GetComponent<Rigidbody>().AddForce(new Vector3((float)(-(float)global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject2.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(a);
		}
		yield break;
	}

	// Token: 0x06001A91 RID: 6801 RVA: 0x000DE518 File Offset: 0x000DC718
	public void mfn(List<GameObject> a)
	{
		for (int i = a.Count - 1; i >= 0; i--)
		{
			if (!(a[i] == null) && !a[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !a[i].GetComponent<MonsterManager>().isPurchase)
			{
				a[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				a[i].GetComponent<CapsuleCollider>().excludeLayers = -62;
				gi.dtl(a[i].transform.Find(a.mah()).gameObject, a.mai());
				this.dak(a[i]);
				a.RemoveAt(i);
			}
		}
		a.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvx));
		if (ActivityEventManager.Instance != null)
		{
			ActivityEventManager.Instance.cao();
		}
	}

	// Token: 0x06001A92 RID: 6802 RVA: 0x000DE620 File Offset: 0x000DC820
	private void jeg()
	{
		this.klk += Time.deltaTime;
		if (this.klk >= -49f)
		{
			this.klk = -4837f;
			this.kkv = this.kkv.Where(new Func<KeyValuePair<string, HeroManager>, bool>(TownMng.<>c.<>9.cwa)).ToDictionary(new Func<KeyValuePair<string, HeroManager>, string>(TownMng.<>c.<>9.cwb), new Func<KeyValuePair<string, HeroManager>, HeroManager>(TownMng.<>c.<>9.cwc));
			this.kkw = this.kkw.Where(new Func<KeyValuePair<string, EggManager>, bool>(TownMng.<>c.<>9.cwd)).ToDictionary(new Func<KeyValuePair<string, EggManager>, string>(TownMng.<>c.<>9.cwe), new Func<KeyValuePair<string, EggManager>, EggManager>(TownMng.<>c.<>9.cwf));
			this.kkx = this.kkx.Where(new Func<KeyValuePair<string, BuildingController>, bool>(TownMng.<>c.<>9.cwg)).ToDictionary(new Func<KeyValuePair<string, BuildingController>, string>(TownMng.<>c.<>9.cwh), new Func<KeyValuePair<string, BuildingController>, BuildingController>(TownMng.<>c.<>9.cwi));
			this.kky = this.kky.Where(new Func<KeyValuePair<string, MonsterManager>, bool>(TownMng.<>c.<>9.cwj)).ToDictionary(new Func<KeyValuePair<string, MonsterManager>, string>(TownMng.<>c.<>9.cwk), new Func<KeyValuePair<string, MonsterManager>, MonsterManager>(TownMng.<>c.<>9.cwl));
			this.kkz = this.kkz.Where(new Func<KeyValuePair<string, DecorateController>, bool>(TownMng.<>c.<>9.cwm)).ToDictionary(new Func<KeyValuePair<string, DecorateController>, string>(TownMng.<>c.<>9.cwn), new Func<KeyValuePair<string, DecorateController>, DecorateController>(TownMng.<>c.<>9.cwo));
			this.kku = this.kku.Where(new Func<KeyValuePair<string, GameObject>, bool>(TownMng.<>c.<>9.cwp)).ToDictionary(new Func<KeyValuePair<string, GameObject>, string>(TownMng.<>c.<>9.cwq), new Func<KeyValuePair<string, GameObject>, GameObject>(TownMng.<>c.<>9.cwr));
			Debug.Log(a.maj());
		}
	}

	// Token: 0x06001A93 RID: 6803 RVA: 0x000DE918 File Offset: 0x000DCB18
	private void cyg()
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.bit());
		if (transform != null)
		{
			foreach (object obj in transform)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}
		for (int i = 1; i < 30; i++)
		{
			if (i != 1)
			{
				new GameObject(a.mak() + i.ToString())
				{
					transform = 
					{
						parent = transform
					}
				}.transform.localPosition = new Vector3((i % 2 == 0) ? (this.building_distance * (float)(i / 2)) : (-this.building_distance * (float)(i / 2)), -20.5f, 0f);
			}
		}
	}

	// Token: 0x06001A94 RID: 6804 RVA: 0x000DE9FC File Offset: 0x000DCBFC
	public void fbb()
	{
		for (int i = this.monsters.Count - 1; i >= 0; i--)
		{
			if (!(this.monsters[i] == null) && !this.monsters[i].GetComponent<MonsterManager>().isPurchase && this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.monsters[i].GetComponent<CapsuleCollider>().excludeLayers = -34;
				this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				gi.dtl(this.monsters[i].transform.Find(a.mal()).gameObject, a.mam());
				this.dak(this.monsters[i]);
				this.monsters.RemoveAt(i);
			}
		}
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvy));
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x000DEB28 File Offset: 0x000DCD28
	public bool dbc(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.bis()))
		{
			if (!(text == a.px()))
			{
				if (!(text == a.hnl()))
				{
					if (text == a.lgo())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()))
						{
							if (MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
							{
								this.dam(a.ToString(), -b);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lqa(), null), a.pr(), null, 0f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lqa(), null), a.pr(), null, 0f);
							Debug.Log(a.lqa());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpz(), null), a.pr(), null, 0f);
					Debug.Log(a.man());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.baf(), null), a.pr(), null, 0f);
				Debug.Log(a.lpy());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpw(), null), a.pr(), null, 0f);
			Debug.Log(a.lpx());
		}
		return false;
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x000DED10 File Offset: 0x000DCF10
	public void moq(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_honor_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_honor.transform.position + new Vector3(8784f, -2194f, -9849f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.mao() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x000DEDC8 File Offset: 0x000DCFC8
	public bool dbd(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.bis()))
		{
			if (!(text == a.px()))
			{
				if (!(text == a.hnl()))
				{
					if (text == a.lgo())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()) && MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06001A98 RID: 6808 RVA: 0x000DEE74 File Offset: 0x000DD074
	public HeroManager czk(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		HeroManager heroManager;
		if (this.kkv.TryGetValue(a, out heroManager))
		{
			return heroManager;
		}
		return null;
	}

	// Token: 0x06001A99 RID: 6809 RVA: 0x000DEEA0 File Offset: 0x000DD0A0
	[CompilerGenerated]
	public void lvm(Action value)
	{
		Action action = this.OnItemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnItemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001A9A RID: 6810 RVA: 0x000DEED8 File Offset: 0x000DD0D8
	public void lwf()
	{
		if (this.game_mode == ep.Normal)
		{
			if (ls.gys(this.nvm.ToString()).mga == a.map())
			{
				this.czb();
				HeroFormationManager.jum.bkl();
				this.BossSummon();
			}
			if (ls.gys(this.nvm.ToString()).mga == a.maq())
			{
				this.cyt();
				HeroFormationManager.jum.bkl();
				this.cyu();
				this.cyw();
			}
		}
		this.townData.cva();
		TutorialManager.kvu.eah(a.mar());
	}

	// Token: 0x06001A9B RID: 6811 RVA: 0x000DEF84 File Offset: 0x000DD184
	public TownBuff izl(string a, int b = 1, float c = -1f)
	{
		List<lo> list = new List<lo>();
		foreach (lo lo in lp.gxe())
		{
			int num;
			if (lo.mfp == a && int.TryParse(lo.mfo, out num) && b >= num)
			{
				list.Add(lo);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError(string.Format(a.mas(), a, b));
			return null;
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		float num2 = -4264f;
		foreach (lo lo2 in list)
		{
			if (!string.IsNullOrEmpty(lo2.mfs))
			{
				string[] array = lo2.mfs.Split('5', StringSplitOptions.None);
				float num3 = 8044f;
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					float num4;
					if (float.TryParse(array2[i], out num4))
					{
						num3 += num4;
					}
				}
				if (num3 > -1472f)
				{
					dictionary[lo2.mfm] = num3;
					num2 += num3;
					Debug.Log(string.Format(a.mat(), new object[] { lo2.mfm, lo2.mfn, num3, lo2.mfo }));
				}
			}
		}
		if (num2 > -8650f)
		{
			float num5 = global::UnityEngine.Random.Range(7553f, num2);
			float num6 = -8539f;
			foreach (KeyValuePair<string, float> keyValuePair in dictionary)
			{
				num6 += keyValuePair.Value;
				if (num5 <= num6)
				{
					Debug.Log(string.Format(a.mav(), new object[] { keyValuePair.Key, keyValuePair.Value, num5, num6 }));
					if (c > 9127f)
					{
						return new TownBuff(keyValuePair.Key, c);
					}
					return new TownBuff(keyValuePair.Key);
				}
			}
			string text = list[list.Count - 1].mfm;
			Debug.Log(a.maw() + text);
			if (c > 4791f)
			{
				return new TownBuff(text, c);
			}
			return new TownBuff(text);
		}
		Debug.LogWarning(a.mau());
		int num7 = global::UnityEngine.Random.Range(0, list.Count);
		string text2 = list[num7].mfm;
		if (c > -3737f)
		{
			return new TownBuff(text2, c);
		}
		return new TownBuff(text2);
	}

	// Token: 0x06001A9C RID: 6812 RVA: 0x000D36B8 File Offset: 0x000D18B8
	public void jtd(int value, GameObject target)
	{
		this.nvp += value;
		if (this.nvp < 0)
		{
			this.nvp = 0;
		}
		this.dat(value, target);
		this.townData.cut(value);
	}

	// Token: 0x06001A9D RID: 6813 RVA: 0x000DF270 File Offset: 0x000DD470
	public int hgi()
	{
		int num = 0;
		foreach (GameObject gameObject in this.buildings)
		{
			if (!(gameObject == null))
			{
				num += gameObject.GetComponent<BuildingController>().buildingUnit.npi;
			}
		}
		return num;
	}

	// Token: 0x06001A9E RID: 6814 RVA: 0x000DF2DC File Offset: 0x000DD4DC
	public float dnx(string a)
	{
		if (this.dbq(a) == null)
		{
			return 7893f;
		}
		return this.dbq(a).param / -5739f;
	}

	// Token: 0x06001A9F RID: 6815 RVA: 0x000DF300 File Offset: 0x000DD500
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.dbp();
		if (this.game_mode == ep.Boss || this.game_mode == ep.Defense)
		{
			this.dbm(false);
		}
		else
		{
			this.dbm(true);
		}
		this.nvj = (float)GameTime.GameTimeDay;
		if (this.IsAutoSpawnActive && !this.tutorial_ban_auto_spawn)
		{
			this.dba();
		}
		bool flag = false;
		if (ActivityEventManager.Instance != null && ActivityEventManager.Instance.eventDict != null)
		{
			using (Dictionary<string, ActivityEventUnit>.ValueCollection.Enumerator enumerator = ActivityEventManager.Instance.eventDict.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.summoning)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (MenuDataManager.kfu != null && MenuDataManager.kfu.isAutoBoss && this.isReadySummonBoss && this.game_mode == ep.Normal && !flag)
		{
			try
			{
				if (iz.fnq(this.altarController.altarUnit.level.ToString()).low == a.bca())
				{
					int num;
					if (int.TryParse(ls.gys(this.nvm.ToString()).mgc, out num) && num >= 900 && num < 1000)
					{
						UIController.oac.uISceneTop.GetComponent<UISceneTop>().BossSummon();
					}
				}
				else if (iz.fnq(this.altarController.altarUnit.level.ToString()).low == a.fgs())
				{
					UIController.oac.uISceneTop.GetComponent<UISceneTop>().BossSummon();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.max() + ex.Message);
			}
		}
		if (this.game_mode == ep.Defense && !this.isDefenseAutoGenerate)
		{
			ZZTool.dxf(this, a.may(), this.OnDefenseAutoGenerate());
		}
		if (this.boss_time_remain > 0f)
		{
			this.boss_time_remain -= Time.deltaTime;
			if (this.boss_time_remain <= 1.5f)
			{
				if (TutorialManager.kvu != null)
				{
					TutorialManager.kvu.ebi();
				}
				if (this.game_mode == ep.Boss)
				{
					UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
					this.czu();
					if (this.hot_cycle > 0 && this.nvm > ls.gyu().Count - 14)
					{
						int num2 = this.nvm;
						this.nvm = num2 - 1;
					}
				}
				if (this.game_mode == ep.Defense)
				{
					this.cza();
					UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
					this.cyz();
				}
			}
			if (this.boss_time_remain <= 0f)
			{
				this.dbl();
				this.game_mode = ep.Normal;
				this.klf = 0f;
			}
		}
		this.dbu();
	}

	// Token: 0x06001AA0 RID: 6816 RVA: 0x000DF5EC File Offset: 0x000DD7EC
	public bool gsj(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.maz()))
		{
			if (!(text == a.mba()))
			{
				if (!(text == a.mbb()))
				{
					if (text == a.mbc())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()) && MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x000DF698 File Offset: 0x000DD898
	public void dbl()
	{
		if (this.game_mode == ep.Boss)
		{
			if (this.hot_cycle > 0)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mbd(), null), a.es(), null, 0f);
			}
			else
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mbe(), null), a.es(), null, 0f);
			}
			UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(1.5f, MainController.kfg.i18N_Controller.dhe(a.lft(), null), gm.kuc, false, false);
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mbf(), null), a.eu(), null, 0f);
		UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(1.5f, MainController.kfg.i18N_Controller.dhe(a.lmt(), null), gm.kud, false, false);
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x000DF7A8 File Offset: 0x000DD9A8
	public void oud()
	{
		if (this.game_mode == ep.Normal)
		{
			if (ls.gys(this.nvm.ToString()).mga == a.mbg())
			{
				this.czb();
				HeroFormationManager.jum.bkl();
				this.BossSummon();
			}
			if (ls.gys(this.nvm.ToString()).mga == a.mbh())
			{
				this.cyt();
				HeroFormationManager.jum.bkl();
				this.cyu();
				this.cyw();
			}
		}
		this.townData.cva();
		TutorialManager.kvu.eah(a.mbi());
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x000DF854 File Offset: 0x000DDA54
	private int eoq()
	{
		int num = 0;
		int num2 = -1;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ja ja in global::jb.fpe())
		{
			int num3 = int.Parse(ja.lpy);
			using (List<GameObject>.Enumerator enumerator2 = this.buildings.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.GetComponent<BuildingController>().buildingUnit.id.ToString() == ja.lpm)
					{
						num3 = (int)Math.Floor((double)((float)num3 * -785f));
					}
				}
			}
			dictionary.Add(int.Parse(ja.lpm), num3);
		}
		foreach (KeyValuePair<int, int> keyValuePair in dictionary)
		{
			num += keyValuePair.Value;
			Debug.Log(keyValuePair.Key.ToString() + a.mbj() + num.ToString());
		}
		int num4 = global::UnityEngine.Random.Range(0, num);
		Debug.Log(a.mbk() + num4.ToString());
		foreach (KeyValuePair<int, int> keyValuePair2 in dictionary)
		{
			num4 -= keyValuePair2.Value;
			if (num4 < 0)
			{
				num2 = keyValuePair2.Key;
				break;
			}
		}
		if (num2 == -1)
		{
			Debug.LogError(a.mbl() + num4.ToString() + a.mbm());
		}
		return num2;
	}

	// Token: 0x06001AA4 RID: 6820 RVA: 0x000DFA38 File Offset: 0x000DDC38
	private string cyq()
	{
		Debug.LogError(a.mbn());
		int num = global::UnityEngine.Random.Range(0, 134);
		if (num < 100)
		{
			return a.biu();
		}
		if (num < 120)
		{
			return a.dmk();
		}
		if (num < 130)
		{
			return a.dml();
		}
		if (num < 133)
		{
			return a.dmm();
		}
		if (num < 134)
		{
			return a.dmn();
		}
		if (num < 135)
		{
			return a.dmo();
		}
		if (num < 136)
		{
			return a.dgs();
		}
		return a.biu();
	}

	// Token: 0x06001AA5 RID: 6821 RVA: 0x000DFABC File Offset: 0x000DDCBC
	public void jdy()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().building_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.mbo() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.mbp(), a.mbq(), null, 8561f);
			return;
		}
		if (global::jb.fpc(text) != null)
		{
			this.czw(text.ToString(), MainController.kfg.GameScene.transform.Find(a.mbr()).position, true);
			return;
		}
		UIController.oac.fde(a.mbs(), a.mbt(), null, 1440f);
	}

	// Token: 0x06001AA7 RID: 6823 RVA: 0x000DFBA4 File Offset: 0x000DDDA4
	[CompilerGenerated]
	public void doy(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001AA8 RID: 6824 RVA: 0x000DFBDC File Offset: 0x000DDDDC
	[CompilerGenerated]
	public void mex(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001AA9 RID: 6825 RVA: 0x000DFC14 File Offset: 0x000DDE14
	public bool ngp(string a)
	{
		Debug.Log(string.Format(a.mbu(), a, this.heros.Count));
		foreach (GameObject gameObject in this.heros)
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component == null)
				{
					Debug.Log(a.mbv());
				}
				else
				{
					string quality = component.heroUnit.quality;
					Debug.Log(a.mbw() + quality);
					if (a == a.mbx() && (quality == a.mby() || quality == a.mbz() || quality == a.mca() || quality == a.mcb() || quality == a.mcc()))
					{
						Debug.Log(a.mcd() + a + a.mce() + quality);
						return true;
					}
					if (a == a.mcf() && (quality == a.mcg() || quality == a.mch() || quality == a.mci() || quality == a.mcj()))
					{
						Debug.Log(a.mck() + a + a.mcl() + quality);
						return true;
					}
					if (a == a.mcm() && (quality == a.mcn() || quality == a.mco() || quality == a.mcp()))
					{
						Debug.Log(a.mcq() + a + a.mcr() + quality);
						return true;
					}
					if (a == a.mcs() && (quality == a.mct() || quality == a.mcu()))
					{
						Debug.Log(a.mcv() + a + a.mcw() + quality);
						return true;
					}
					if (a == a.mcx() && quality == a.mcy())
					{
						Debug.Log(a.mcz() + a + a.mda() + quality);
						return true;
					}
				}
			}
		}
		Debug.Log(a.mdb() + a + a.mdc());
		return false;
	}

	// Token: 0x06001AAA RID: 6826 RVA: 0x000DFE88 File Offset: 0x000DE088
	public void jnk()
	{
		int num = this.nvm;
		this.nvm = num + 1;
		if (this.klf > 7524f)
		{
			float num2 = Time.time - this.klf;
			Debug.Log(string.Format(a.mdd(), num2));
			if (num2 <= -5299f && this.nvm >= 66)
			{
				if (this.nvm + 1 < ls.gyu().Count)
				{
					float num3 = float.Parse(ls.gys((this.nvm + 1).ToString()).mgb);
					float num4 = num3 * -4373f;
					Debug.Log(string.Format(a.mde(), num3, num4));
					this.AddHot(num4);
					SteamAchievementMng.Instance.dnk();
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.mdf(), null), a.mdg(), null, 7830f);
					UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-179f, MainController.kfg.i18N_Controller.dhi(a.mdh(), null), gm.kud, false, false);
				}
			}
			else
			{
				UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-2725f, MainController.kfg.i18N_Controller.dhe(a.mdi(), null), gm.kud, false, false);
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mdj(), null), a.mdk(), null, 6367f);
			}
			string text = ls.gys(this.nvm.ToString()).mgc;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffw(text);
			this.klf = 6604f;
		}
		UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x000DC840 File Offset: 0x000DAA40
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddCoin(int value, GameObject target)
	{
		this.nvo += (long)value;
		if (this.nvo < 0L)
		{
			this.nvo = 0L;
		}
		this.das(value, target);
		this.townData.cus(value);
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x000E006C File Offset: 0x000DE26C
	public void gkd(float value)
	{
		this.nvk += value;
		if (this.nvk < 4559f && this.game_mode == ep.Normal)
		{
			this.nvk = 8779f;
		}
		if (this.nvk > this.nvl)
		{
			this.nvk = this.nvl;
			this.isReadySummonBoss = true;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffx();
		}
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x000D1829 File Offset: 0x000CFA29
	[CompilerGenerated]
	private static void jxb(TownMng a)
	{
		TownMng.<kli>k__BackingField = a;
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x000E00DC File Offset: 0x000DE2DC
	public int fvw()
	{
		int num = 0;
		foreach (KeyValuePair<string, List<bool>> keyValuePair in this.nvq)
		{
			if (!keyValuePair.Value[0] && !keyValuePair.Value[1])
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x000D1829 File Offset: 0x000CFA29
	[CompilerGenerated]
	private static void kzy(TownMng a)
	{
		TownMng.<kli>k__BackingField = a;
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x000E0150 File Offset: 0x000DE350
	[CompilerGenerated]
	public void nsr(Action value)
	{
		Action action = this.OnGemChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnGemChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001AB1 RID: 6833 RVA: 0x000D2991 File Offset: 0x000D0B91
	public void dug(Dictionary<string, List<bool>> a)
	{
		if (this.klg != a)
		{
			this.klg = a;
			Action onMonsterCanBeUnlockChanged = this.OnMonsterCanBeUnlockChanged;
			if (onMonsterCanBeUnlockChanged == null)
			{
				return;
			}
			onMonsterCanBeUnlockChanged();
		}
	}

	// Token: 0x06001AB4 RID: 6836 RVA: 0x000E0214 File Offset: 0x000DE414
	private void blq()
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.mdn());
		if (transform != null)
		{
			foreach (object obj in transform)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}
		for (int i = 1; i < -19; i++)
		{
			if (i != 1)
			{
				new GameObject(a.mdo() + i.ToString())
				{
					transform = 
					{
						parent = transform
					}
				}.transform.localPosition = new Vector3((i % 2 == 0) ? (this.building_distance * (float)(i / 2)) : (-this.building_distance * (float)(i / 2)), 2968f, -3808f);
			}
		}
	}

	// Token: 0x06001AB5 RID: 6837 RVA: 0x000E02F8 File Offset: 0x000DE4F8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddCoin(int value)
	{
		this.nvo += (long)value;
		if (this.nvo < 0L)
		{
			this.nvo = 0L;
		}
		this.dar(value);
		this.townData.cus(value);
	}

	// Token: 0x06001AB6 RID: 6838 RVA: 0x000E0330 File Offset: 0x000DE530
	public void ieh(float value)
	{
		this.nvk += value;
		if (this.nvk < 5174f && this.game_mode == ep.Normal)
		{
			this.nvk = -7944f;
		}
		if (this.nvk > this.nvl)
		{
			this.nvk = this.nvl;
			this.isReadySummonBoss = true;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffx();
		}
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x000E03A0 File Offset: 0x000DE5A0
	public GameObject ias(string a, bool b = false, string c = "0")
	{
		string text = ld.gpw(a).mcb;
		GameObject gameObject;
		if (ResourceCacheManager.ktq != null)
		{
			gameObject = ResourceCacheManager.ktq.dwk<GameObject>(text);
		}
		else
		{
			gameObject = Resources.Load<GameObject>(text);
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, new Vector3(4755f, 9213f, global::UnityEngine.Random.Range(-5361f, -9766f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.mdp()));
		gameObject2.GetComponent<MonsterManager>().dea(c);
		if (b)
		{
			gameObject2.transform.position = MainController.kfg.GameScene.transform.Find(a.mdq()).transform.position + new Vector3(-5349f, 5984f, global::UnityEngine.Random.Range(1182f, -9863f));
		}
		this.monsters.Add(gameObject2);
		this.daj(gameObject2);
		return gameObject2;
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x000E049C File Offset: 0x000DE69C
	public void cyl()
	{
		Debug.Log(a.mdr());
		this.townData.cuz();
		if (this.cym())
		{
			this.cze(a.elm(), int.Parse(ls.gys(this.nvm.ToString()).mgn), this.altar.transform.position, a.mdr(), a.s());
			this.game_mode = ep.Normal;
			this.HotLevelUp();
		}
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x000E0518 File Offset: 0x000DE718
	public TownBuff iav(string a)
	{
		TownMng.et et = new TownMng.et();
		et.kjr = a;
		return this.townBuffs.Find(new Predicate<TownBuff>(et.cwu));
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x000E054C File Offset: 0x000DE74C
	public void ejk()
	{
		foreach (GameObject gameObject in this.heros)
		{
			gameObject.GetComponent<HeroManager>().heroUnit.hp = gameObject.GetComponent<HeroManager>().heroUnit.bps(a.mds());
		}
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x000E05C0 File Offset: 0x000DE7C0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddHot(float value)
	{
		this.nvk += value;
		if (this.nvk < 0f && this.game_mode == ep.Normal)
		{
			this.nvk = 0f;
		}
		if (this.nvk > this.nvl)
		{
			this.nvk = this.nvl;
			this.isReadySummonBoss = true;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffx();
		}
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x000D67EA File Offset: 0x000D49EA
	private IEnumerator kyo(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_monster_born, this.altarController.summon_anchor.transform);
		b.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - 16f, b.transform.position.z);
		gi.dtl(b.transform.Find(a.eoj()).gameObject, a.kyy());
		this.klf = Time.time;
		yield break;
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x000D53F0 File Offset: 0x000D35F0
	private IEnumerator lmc(float a, int b, List<DefenseMonsterData> c)
	{
		while (this.game_mode == ep.Defense)
		{
			num = b / 2;
			num2 = b - num;
			Debug.Log(a.kzg() + num.ToString() + a.kzh() + num2.ToString());
			int num6;
			for (i = 0; i < num; i = num6 + 1)
			{
				float num3 = 0f;
				foreach (DefenseMonsterData defenseMonsterData in c)
				{
					num3 += float.Parse(defenseMonsterData.weight);
				}
				float num4 = global::UnityEngine.Random.Range(0f, num3);
				float num5 = 0f;
				string text = a.s();
				string text2 = a.s();
				foreach (DefenseMonsterData defenseMonsterData2 in c)
				{
					num5 += float.Parse(defenseMonsterData2.weight);
					if (num4 <= num5)
					{
						text = defenseMonsterData2.monster_id;
						text2 = defenseMonsterData2.level;
						break;
					}
				}
				GameObject gameObject = this.czr(text, text2);
				gameObject.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject.transform.position = new Vector3(this.defenseGenMonsterPos_l.position.x, this.defenseGenMonsterPos_l.transform.position.y, gameObject.transform.position.z);
				gameObject.GetComponent<Rigidbody>().AddForce(new Vector3((float)(global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(0.5f);
			for (i = 0; i < num2; i = num6 + 1)
			{
				float num7 = 0f;
				foreach (DefenseMonsterData defenseMonsterData3 in c)
				{
					num7 += float.Parse(defenseMonsterData3.weight);
				}
				float num8 = global::UnityEngine.Random.Range(0f, num7);
				float num9 = 0f;
				string text3 = a.s();
				string text4 = a.s();
				foreach (DefenseMonsterData defenseMonsterData4 in c)
				{
					num9 += float.Parse(defenseMonsterData4.weight);
					if (num8 <= num9)
					{
						text3 = defenseMonsterData4.monster_id;
						text4 = defenseMonsterData4.level;
						break;
					}
				}
				GameObject gameObject2 = this.czr(text3, text4);
				gameObject2.GetComponent<MonsterManager>().monsterUnit.isDenfenseGeneral = true;
				gameObject2.transform.position = new Vector3(this.defenseGenMonsterPos_r.position.x, this.defenseGenMonsterPos_r.transform.position.y, gameObject2.transform.position.z);
				gameObject2.GetComponent<Rigidbody>().AddForce(new Vector3((float)(-(float)global::UnityEngine.Random.Range(1, 8) * 50000), (float)(global::UnityEngine.Random.Range(1, 4) * 50000), 0f), ForceMode.Impulse);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject2.transform, 15f);
				yield return new WaitForSeconds(0.2f);
				num6 = i;
			}
			yield return new WaitForSeconds(a);
		}
		yield break;
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x000E0638 File Offset: 0x000DE838
	public void kvj(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_coin_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.mdt()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(-2509f, 1938f, 6417f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.mdu() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = new Color(3785f, -124f, 3087f, 3552f);
		}
	}

	// Token: 0x06001AC0 RID: 6848 RVA: 0x000E02F8 File Offset: 0x000DE4F8
	public void kpn(int value)
	{
		this.nvo += (long)value;
		if (this.nvo < 0L)
		{
			this.nvo = 0L;
		}
		this.dar(value);
		this.townData.cus(value);
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x000E02F8 File Offset: 0x000DE4F8
	public void fjk(int value)
	{
		this.nvo += (long)value;
		if (this.nvo < 0L)
		{
			this.nvo = 0L;
		}
		this.dar(value);
		this.townData.cus(value);
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x000E072E File Offset: 0x000DE92E
	public void dbn(TownBuff a)
	{
		this.townBuffs.Add(a);
	}

	// Token: 0x06001AC3 RID: 6851 RVA: 0x000D2991 File Offset: 0x000D0B91
	public void myq(Dictionary<string, List<bool>> a)
	{
		if (this.klg != a)
		{
			this.klg = a;
			Action onMonsterCanBeUnlockChanged = this.OnMonsterCanBeUnlockChanged;
			if (onMonsterCanBeUnlockChanged == null)
			{
				return;
			}
			onMonsterCanBeUnlockChanged();
		}
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x000E073C File Offset: 0x000DE93C
	private void cqu()
	{
		int num = this.buildings.Count;
		if (num > 27)
		{
			num = 85;
		}
		float num2 = Mathf.Clamp01((float)num / -4678f);
		this.genMonsterPos.transform.localScale = new Vector3(Mathf.Lerp(-3121f, -1301f, num2), -3059f, 7547f);
	}

	// Token: 0x06001AC6 RID: 6854 RVA: 0x000E07D4 File Offset: 0x000DE9D4
	public TownBuff oib(string a)
	{
		TownMng.et et = new TownMng.et();
		et.kjr = a;
		return this.townBuffs.Find(new Predicate<TownBuff>(et.cwu));
	}

	// Token: 0x06001AC7 RID: 6855 RVA: 0x000E0808 File Offset: 0x000DEA08
	public void bul()
	{
		if (this.game_mode == ep.Normal)
		{
			if (ls.gys(this.nvm.ToString()).mga == a.mdv())
			{
				this.czb();
				HeroFormationManager.jum.bkl();
				this.BossSummon();
			}
			if (ls.gys(this.nvm.ToString()).mga == a.mdw())
			{
				this.cyt();
				HeroFormationManager.jum.bkl();
				this.cyu();
				this.cyw();
			}
		}
		this.townData.cva();
		TutorialManager.kvu.eah(a.mdx());
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x000E08B4 File Offset: 0x000DEAB4
	[CompilerGenerated]
	public void bt(Action value)
	{
		Action action = this.OnCoinChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCoinChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001AC9 RID: 6857 RVA: 0x000E08EC File Offset: 0x000DEAEC
	public void clq()
	{
		if (this.townBuffs == null)
		{
			return;
		}
		if (this.townBuffs.Count == 0)
		{
			return;
		}
		for (int i = 0; i < this.townBuffs.Count; i++)
		{
			this.townBuffs[i].current_duration -= Time.deltaTime;
			if (this.townBuffs[i].current_duration <= -2600f)
			{
				this.dbo(this.townBuffs[i].TBuffId);
			}
		}
	}

	// Token: 0x06001ACA RID: 6858 RVA: 0x000E0974 File Offset: 0x000DEB74
	public void nni(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_honor_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.mdy()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.mdz() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x000E0A2C File Offset: 0x000DEC2C
	public void odd(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_coin_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_coin.transform.position + new Vector3(4156f, -3839f, 3560f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.mea() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x000E0AE4 File Offset: 0x000DECE4
	public void nll()
	{
		if (this.building_arrows.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in this.building_arrows)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.building_arrows.Clear();
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x000E0B50 File Offset: 0x000DED50
	private void ghb()
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.meb());
		if (transform != null)
		{
			foreach (object obj in transform)
			{
				global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
			}
		}
		for (int i = 1; i < 88; i++)
		{
			if (i != 1)
			{
				new GameObject(a.mec() + i.ToString())
				{
					transform = 
					{
						parent = transform
					}
				}.transform.localPosition = new Vector3((i % 2 == 0) ? (this.building_distance * (float)(i / 2)) : (-this.building_distance * (float)(i / 2)), 3785f, -8576f);
			}
		}
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x000E0C34 File Offset: 0x000DEE34
	public void nmr()
	{
		int num = this.nvm;
		this.nvm = num + 1;
		if (this.klf > 6167f)
		{
			float num2 = Time.time - this.klf;
			Debug.Log(string.Format(a.med(), num2));
			if (num2 <= 8621f && this.nvm >= 13)
			{
				if (this.nvm + 1 < ls.gyu().Count)
				{
					float num3 = float.Parse(ls.gys((this.nvm + 1).ToString()).mgb);
					float num4 = num3 * -5365f;
					Debug.Log(string.Format(a.mee(), num3, num4));
					this.AddHot(num4);
					SteamAchievementMng.Instance.dnk();
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.mef(), null), a.meg(), null, -4506f);
					UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-4123f, MainController.kfg.i18N_Controller.dhi(a.meh(), null), gm.kud, false, false);
				}
			}
			else
			{
				UIController.oac.pnAltarTalk.GetComponent<PnAltarTalk>().elb(-2894f, MainController.kfg.i18N_Controller.dhe(a.mei(), null), gm.kud, false, false);
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mej(), null), a.mek(), null, -6208f);
			}
			string text = ls.gys(this.nvm.ToString()).mgc;
			UIController.oac.uISceneTop.GetComponent<UISceneTop>().ffw(text);
			this.klf = -2259f;
		}
		UIController.oac.uISceneTop.GetComponent<UISceneTop>().fga();
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x000E0E18 File Offset: 0x000DF018
	public GameObject czp(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			Debug.LogError(a.mel());
			return null;
		}
		if (this.decorates == null)
		{
			Debug.LogError(a.mem());
			return null;
		}
		foreach (GameObject gameObject in this.decorates)
		{
			if (!(gameObject == null))
			{
				DecorateController component = gameObject.GetComponent<DecorateController>();
				if (component == null)
				{
					Debug.LogWarning(a.men() + gameObject.name + a.meo());
				}
				else if (component.data == null)
				{
					Debug.LogWarning(a.mep() + gameObject.name + a.meq());
				}
				else if (component.data.id.ToString() == a)
				{
					return gameObject;
				}
			}
		}
		if (MainController.kfg == null || MainController.kfg.GameScene == null)
		{
			Debug.LogError(a.mer());
			return null;
		}
		Transform transform = MainController.kfg.GameScene.transform.Find(a.hug());
		if (transform == null)
		{
			Debug.LogError(a.mes());
			return null;
		}
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			if (!(transform2 == null))
			{
				DecorateController component2 = transform2.GetComponent<DecorateController>();
				if (!(component2 == null))
				{
					if (component2.data == null)
					{
						Debug.LogWarning(a.met() + transform2.name + a.meq());
					}
					else if (component2.data.id.ToString() == a)
					{
						if (!this.decorates.Contains(transform2.gameObject))
						{
							Debug.LogWarning(a.meu() + a + a.mev());
							this.decorates.Add(transform2.gameObject);
							this.daj(transform2.gameObject);
						}
						return transform2.gameObject;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x000E1068 File Offset: 0x000DF268
	public void emw(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_gem_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.mew()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		gameObject.transform.position += new Vector3(-4284f, -8700f, 342f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.mex() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x000D67EA File Offset: 0x000D49EA
	private IEnumerator kjm(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_monster_born, this.altarController.summon_anchor.transform);
		b.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - 16f, b.transform.position.z);
		gi.dtl(b.transform.Find(a.eoj()).gameObject, a.kyy());
		this.klf = Time.time;
		yield break;
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x000D1AB0 File Offset: 0x000CFCB0
	public void ikd(float a)
	{
		if (this.klb != a)
		{
			this.klb = a;
			Action onHotChanged = this.OnHotChanged;
			if (onHotChanged == null)
			{
				return;
			}
			onHotChanged();
		}
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x000E114C File Offset: 0x000DF34C
	public float izt()
	{
		return float.Parse(ls.gys(this.nvm.ToString()).mgb);
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x000E1178 File Offset: 0x000DF378
	[CompilerGenerated]
	public void to(Action value)
	{
		Action action = this.OnHotChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x000E11B0 File Offset: 0x000DF3B0
	public void dao(string a, int b, GameObject c = null)
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		if (inventoryDataDict.ContainsKey(a))
		{
			Dictionary<string, int> dictionary = inventoryDataDict;
			dictionary[a] += b;
		}
		else
		{
			inventoryDataDict[a] = b;
		}
		if (b > 0)
		{
			this.townData.cuu(a, b);
		}
		Action onItemChanged = this.OnItemChanged;
		if (onItemChanged == null)
		{
			return;
		}
		onItemChanged();
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x000E1210 File Offset: 0x000DF410
	public void olu()
	{
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count < gameObject.GetComponent<BuildingController>().buildingUnit.npi)
			{
				GameObject gameObject2 = FXController.ntt.chc(FXController.ntt.fx_empty_room_arrow, gameObject.GetComponent<BuildingController>().ui_anchor.transform);
				this.building_arrows.Add(gameObject2);
			}
		}
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x000E12B4 File Offset: 0x000DF4B4
	public void hxd(GameObject a, GameObject b)
	{
		if (b == null)
		{
			Debug.LogError(a.mey());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.mez());
			return;
		}
		BuildingController component = b.GetComponent<BuildingController>();
		if (component == null)
		{
			Debug.LogError(a.mfa() + b.name + a.mfb());
			return;
		}
		if (component.buildingUnit == null)
		{
			Debug.LogError(a.mfc() + b.name + a.mfd());
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 == null)
		{
			Debug.LogError(a.mfe() + a.name + a.mff());
			return;
		}
		if (component2.heroUnit == null)
		{
			Debug.LogError(a.mfg() + a.name + a.mfh());
			return;
		}
		using (List<string>.Enumerator enumerator = component.buildingUnit.residents.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == component2.heroUnit.guid)
				{
					Debug.Log(a.mfi());
					return;
				}
			}
		}
		component.bah(component2.heroUnit);
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x000E13F4 File Offset: 0x000DF5F4
	[CompilerGenerated]
	public void nwy(Action value)
	{
		Action action = this.OnCoinChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCoinChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x000D1D28 File Offset: 0x000CFF28
	public bool ey()
	{
		if (this.decorates != null)
		{
			return this.decorates.Any(new Func<GameObject, bool>(TownMng.<>c.<>9.cvv));
		}
		return false;
	}

	// Token: 0x06001ADA RID: 6874 RVA: 0x000E142C File Offset: 0x000DF62C
	public bool ntm()
	{
		if (this.buildings.Count == 0 && this.decorates.Count == 0)
		{
			return false;
		}
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject != null && gameObject.GetComponent<BuildingController>().buildingUnit.tax > 0)
			{
				return true;
			}
		}
		foreach (GameObject gameObject2 in this.decorates)
		{
			if (gameObject2 != null)
			{
				DecorateField component = gameObject2.GetComponent<DecorateField>();
				if (component != null && !component.is_cd)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001ADB RID: 6875 RVA: 0x000D5F9D File Offset: 0x000D419D
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddHonor(int value, GameObject target)
	{
		this.nvn += (long)value;
		if (this.nvn < 0L)
		{
			this.nvn = 0L;
		}
		this.daq(value, target);
		this.townData.cur(value);
	}

	// Token: 0x06001ADC RID: 6876 RVA: 0x000E1520 File Offset: 0x000DF720
	public void czd(string a, string b, string c)
	{
		GameObject gameObject = this.czz(a, MainController.kfg.GameScene.transform.Find(a.tj()).position, c, false, false);
		PnHeroManager.Instance.evz();
		GameObject gameObject2 = this.czw(b, MainController.kfg.GameScene.transform.Find(a.bit()).GetChild(this.czn()).position, true);
		this.dad(gameObject, gameObject2);
		gameObject.transform.position = new Vector3(gameObject2.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		gameObject2.transform.parent = MainController.kfg.GameScene.transform.Find(a.bit());
		gameObject2.GetComponent<BuildingController>().buildingUnit.build_pos = gameObject2.transform.position;
	}

	// Token: 0x06001ADD RID: 6877 RVA: 0x000E161C File Offset: 0x000DF81C
	private void ilm()
	{
		int num = this.buildings.Count;
		if (num > -88)
		{
			num = -7;
		}
		float num2 = Mathf.Clamp01((float)num / -7623f);
		this.genMonsterPos.transform.localScale = new Vector3(Mathf.Lerp(7597f, -7368f, num2), -8826f, -6155f);
	}

	// Token: 0x06001ADE RID: 6878 RVA: 0x000E167C File Offset: 0x000DF87C
	public void ixh(int a)
	{
		this._hot_level = a;
		if (this._hot_level >= ls.gyu().Count)
		{
			this.hot_cycle++;
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.mfj(), null), a.mfk(), null, 1965f);
			this._hot_level = ls.gyu().Count - 7;
		}
		Action onHotLevelChanged = this.OnHotLevelChanged;
		if (onHotLevelChanged != null)
		{
			onHotLevelChanged();
		}
		SteamAchievementMng.Instance.dmo(this.nvm, this.hot_cycle);
	}

	// Token: 0x06001ADF RID: 6879 RVA: 0x000E1714 File Offset: 0x000DF914
	public void krq()
	{
		if (this.nvm >= ls.gyu().Count - 1)
		{
			this.nvm = ls.gyu().Count - 1;
		}
		this.klj.dgo(this.monsters, this.altar, this.genMonsterPos, this.nvm);
		this.goblinThief = this.klj.dgr();
		this.klj.dgu(this.monsters, this.altar, this.genMonsterPos, this.nvm);
		this.foxMerchant = this.klj.dgw();
		if (this.czv() < int.Parse(ls.gys(this.nvm.ToString()).mgg))
		{
			this.genTime += Time.deltaTime;
			if (MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
			{
				if (this.genTime > -5030f / ((float.Parse(ls.gys(this.nvm.ToString()).mge) + MenuDataManager.kfu.autoGenMonsterData.cle(MenuDataManager.kfu.autoGenMonsterData.dif_level)) * (931f + this.dbr(a.mfl()))))
				{
					this.genTime = 8605f;
					this.dax();
					List<string> list = new List<string>();
					foreach (KeyValuePair<int, string> keyValuePair in MenuDataManager.kfu.autoGenMonsterData.slot_monster_id)
					{
						if (!(keyValuePair.Value == a.mfm()))
						{
							list.Add(keyValuePair.Value);
						}
					}
					foreach (string text in list)
					{
					}
					if (list.Count == 0)
					{
						return;
					}
					GameObject gameObject = this.czr(list[global::UnityEngine.Random.Range(0, list.Count)], MenuDataManager.kfu.autoGenMonsterData.dif_level.ToString());
					this.day(gameObject);
					gameObject.transform.position = this.dbb();
					FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -7626f);
					return;
				}
			}
			else if (this.genTime > -3454f / float.Parse(ls.gys(this.nvm.ToString()).mge) * (-4447f + this.dbr(a.mfn())))
			{
				this.genTime = 932f;
				this.dax();
				List<string> list2 = new List<string>();
				list2.AddRange(ls.gys(this.nvm.ToString()).mgf.Split((char)(-18), StringSplitOptions.None));
				foreach (string text2 in list2)
				{
				}
				GameObject gameObject2 = this.czr(list2[global::UnityEngine.Random.Range(0, list2.Count)], a.mfo());
				gameObject2.transform.position = this.dbb();
				FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject2.transform, -5463f);
			}
		}
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x000E1A90 File Offset: 0x000DFC90
	public void czt(List<GameObject> a)
	{
		for (int i = a.Count - 1; i >= 0; i--)
		{
			if (!(a[i] == null) && !a[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !a[i].GetComponent<MonsterManager>().isPurchase)
			{
				a[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				a[i].GetComponent<CapsuleCollider>().excludeLayers = 768;
				gi.dtl(a[i].transform.Find(a.eoj()).gameObject, a.haq());
				this.dak(a[i]);
				a.RemoveAt(i);
			}
		}
		a.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvx));
		if (ActivityEventManager.Instance != null)
		{
			ActivityEventManager.Instance.cao();
		}
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x000E1BA0 File Offset: 0x000DFDA0
	public void hqv()
	{
		string text = a.mfp();
		int num = 1;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mfq() || UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mfr())
		{
			text = a.mfs();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mft())
		{
			text = a.mfu();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mfv())
		{
			text = a.mfw();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mfx())
		{
			text = a.mfy();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mfz())
		{
			text = a.mga();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mgb())
		{
			text = a.mgc();
		}
		else
		{
			if (!(UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mgd()))
			{
				UIController.oac.fde(a.mgf(), a.mgg(), null, -1239f);
				return;
			}
			text = a.mge();
		}
		int num2;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.mgh() && !int.TryParse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text, out num2))
		{
			UIController.oac.fde(a.mgi(), a.mgj(), null, -2323f);
			return;
		}
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.mgk())
		{
			num = int.Parse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text);
			if (num > 63)
			{
				num = 39;
			}
			else if (num < 1)
			{
				num = 1;
			}
		}
		string text2 = UIController.oac.pnDebug.GetComponent<DebugController>().hero_ID_input.GetComponent<TMP_InputField>().text;
		int num3;
		if (text2 == a.mgl() || !int.TryParse(text2, out num3))
		{
			UIController.oac.fde(a.mgm(), a.mgn(), null, 8800f);
			return;
		}
		if (int.Parse(text2) >= -87)
		{
			return;
		}
		if (kg.gdf(text2) != null)
		{
			GameObject gameObject = this.czz(text2.ToString(), this.altarController.summon_anchor.transform.position - new Vector3(-7177f, -8312f, -4653f), text, false, true);
			gameObject.GetComponent<HeroManager>().heroUnit.bpq(int.Parse(text2), num);
			PnHeroManager.Instance.evz();
			base.StartCoroutine(this.cyr(6408f, gameObject));
			return;
		}
		UIController.oac.fde(a.mgo(), a.mgp(), null, -7337f);
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x000E1F28 File Offset: 0x000E0128
	public BuildingController hih(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		BuildingController buildingController;
		if (this.kkx.TryGetValue(a, out buildingController))
		{
			return buildingController;
		}
		return null;
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x000E1F54 File Offset: 0x000E0154
	private void exa()
	{
		this.klk += Time.deltaTime;
		if (this.klk >= -2725f)
		{
			this.klk = 5595f;
			this.kkv = this.kkv.Where(new Func<KeyValuePair<string, HeroManager>, bool>(TownMng.<>c.<>9.cwa)).ToDictionary(new Func<KeyValuePair<string, HeroManager>, string>(TownMng.<>c.<>9.cwb), new Func<KeyValuePair<string, HeroManager>, HeroManager>(TownMng.<>c.<>9.cwc));
			this.kkw = this.kkw.Where(new Func<KeyValuePair<string, EggManager>, bool>(TownMng.<>c.<>9.cwd)).ToDictionary(new Func<KeyValuePair<string, EggManager>, string>(TownMng.<>c.<>9.cwe), new Func<KeyValuePair<string, EggManager>, EggManager>(TownMng.<>c.<>9.cwf));
			this.kkx = this.kkx.Where(new Func<KeyValuePair<string, BuildingController>, bool>(TownMng.<>c.<>9.cwg)).ToDictionary(new Func<KeyValuePair<string, BuildingController>, string>(TownMng.<>c.<>9.cwh), new Func<KeyValuePair<string, BuildingController>, BuildingController>(TownMng.<>c.<>9.cwi));
			this.kky = this.kky.Where(new Func<KeyValuePair<string, MonsterManager>, bool>(TownMng.<>c.<>9.cwj)).ToDictionary(new Func<KeyValuePair<string, MonsterManager>, string>(TownMng.<>c.<>9.cwk), new Func<KeyValuePair<string, MonsterManager>, MonsterManager>(TownMng.<>c.<>9.cwl));
			this.kkz = this.kkz.Where(new Func<KeyValuePair<string, DecorateController>, bool>(TownMng.<>c.<>9.cwm)).ToDictionary(new Func<KeyValuePair<string, DecorateController>, string>(TownMng.<>c.<>9.cwn), new Func<KeyValuePair<string, DecorateController>, DecorateController>(TownMng.<>c.<>9.cwo));
			this.kku = this.kku.Where(new Func<KeyValuePair<string, GameObject>, bool>(TownMng.<>c.<>9.cwp)).ToDictionary(new Func<KeyValuePair<string, GameObject>, string>(TownMng.<>c.<>9.cwq), new Func<KeyValuePair<string, GameObject>, GameObject>(TownMng.<>c.<>9.cwr));
			Debug.Log(a.mgq());
		}
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x000E224C File Offset: 0x000E044C
	public bool kmo(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.mgr()))
		{
			if (!(text == a.mgs()))
			{
				if (!(text == a.mgt()))
				{
					if (text == a.mgu())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()))
						{
							if (MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
							{
								this.dam(a.ToString(), -b);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mhe(), null), a.mhf(), null, -9868f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mhg(), null), a.mhh(), null, -4619f);
							Debug.Log(a.mhi());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mhb(), null), a.mhc(), null, -6450f);
					Debug.Log(a.mhd());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mgy(), null), a.mgz(), null, 5900f);
				Debug.Log(a.mha());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mgv(), null), a.mgw(), null, 1592f);
			Debug.Log(a.mgx());
		}
		return false;
	}

	// Token: 0x06001AE5 RID: 6885 RVA: 0x000E2434 File Offset: 0x000E0634
	public GameObject ein(HeroUnit a, Vector3 b, float c)
	{
		string text = a.id;
		if (a.id != a.mhj())
		{
			string text2 = a.nqy;
			Dictionary<string, kf> dictionary = kg.gdi();
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, kf> keyValuePair in dictionary)
			{
				string key = keyValuePair.Key;
				kf value = keyValuePair.Value;
				int num;
				if (int.TryParse(key, out num) && num >= 4 && num <= 34 && value.lwg.Contains(text2))
				{
					list.Add(key);
				}
			}
			if (list.Count > 0)
			{
				text = list[global::UnityEngine.Random.Range(0, list.Count)];
				Debug.Log(a.mhk() + text2 + a.mhl() + text);
			}
			else
			{
				Debug.LogWarning(a.mhm() + text);
			}
		}
		if (Resources.Load<GameObject>(a.mhn() + text) == null)
		{
			Debug.LogError(a.mho() + text);
			return null;
		}
		Debug.Log(a.mhp() + text);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.mhq() + text), b + new Vector3(-7032f, -3671f, global::UnityEngine.Random.Range(6902f, -1269f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.mhr()));
		HeroManager component = gameObject.GetComponent<HeroManager>();
		component.ble(text, false, false, a.mhs());
		component.heroUnit.bpq(int.Parse(text), -32);
		component.heroUnit.isHeroicSpirit = true;
		component.heroUnit.isChild = false;
		component.heroUnit.isBlessed = true;
		component.heroUnit.isWaitToRegister = false;
		component.heroUnit.heroicSpirit_time = c;
		component.heroUnit.stamina = 2110f;
		component.heroUnit.geneBlessCount[a.mht()] = 5;
		component.heroUnit.geneBlessCount[a.mhu()] = 5;
		component.heroUnit.geneBlessCount[a.mhv()] = 5;
		component.heroUnit.geneBlessCount[a.mhw()] = 5;
		component.heroUnit.bqf();
		component.heroUnit.buildingGuid = TownMng.kli.buildings[0].GetComponent<BuildingController>().guid;
		component.bog();
		this.heroicSpirits.Add(gameObject);
		this.daj(gameObject);
		this.dab();
		return gameObject;
	}

	// Token: 0x06001AE6 RID: 6886 RVA: 0x000E26E0 File Offset: 0x000E08E0
	public BuildingController njs(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		BuildingController buildingController;
		if (this.kkx.TryGetValue(a, out buildingController))
		{
			return buildingController;
		}
		return null;
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x000E270C File Offset: 0x000E090C
	public EggManager czl(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return null;
		}
		EggManager eggManager;
		if (this.kkw.TryGetValue(a, out eggManager))
		{
			return eggManager;
		}
		return null;
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x000E2738 File Offset: 0x000E0938
	public GameObject czw(string a, Vector3 b, bool c = true)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.mhx() + a), b, base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.bit()));
		gameObject.GetComponent<BuildingController>().bam(a);
		gameObject.GetComponent<BuildingController>().bbg(c);
		this.buildings.Add(gameObject);
		this.daj(gameObject);
		return gameObject;
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x000E27AC File Offset: 0x000E09AC
	public void buc()
	{
		for (int i = this.monsters.Count - 1; i >= 0; i--)
		{
			if (!(this.monsters[i] == null) && !this.monsters[i].GetComponent<MonsterManager>().isPurchase && this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.monsters[i].GetComponent<CapsuleCollider>().excludeLayers = 21;
				this.monsters[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				gi.dtl(this.monsters[i].transform.Find(a.mhy()).gameObject, a.mhz());
				this.dak(this.monsters[i]);
				this.monsters.RemoveAt(i);
			}
		}
		this.monsters.RemoveAll(new Predicate<GameObject>(TownMng.<>c.<>9.cvy));
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x000E28D8 File Offset: 0x000E0AD8
	public void lcs(string a, string b, string c)
	{
		GameObject gameObject = this.czz(a, MainController.kfg.GameScene.transform.Find(a.mia()).position, c, false, false);
		PnHeroManager.Instance.evz();
		GameObject gameObject2 = this.czw(b, MainController.kfg.GameScene.transform.Find(a.mib()).GetChild(this.czn()).position, true);
		this.dad(gameObject, gameObject2);
		gameObject.transform.position = new Vector3(gameObject2.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		gameObject2.transform.parent = MainController.kfg.GameScene.transform.Find(a.mic());
		gameObject2.GetComponent<BuildingController>().buildingUnit.build_pos = gameObject2.transform.position;
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x000D36B8 File Offset: 0x000D18B8
	public void nmn(int value, GameObject target)
	{
		this.nvp += value;
		if (this.nvp < 0)
		{
			this.nvp = 0;
		}
		this.dat(value, target);
		this.townData.cut(value);
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x000E29D4 File Offset: 0x000E0BD4
	public void bxq()
	{
		FXController.ntt.cha(FXController.ntt.fx_boss_born, this.altarController.summon_anchor.transform, -9675f);
		GameObject gameObject = this.czr(ls.gys(this.nvm.ToString()).mgc, a.mid());
		if (this.hot_cycle > 0)
		{
			gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp = gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp * (1971f + 6012f * (float)this.hot_cycle);
			gameObject.GetComponent<MonsterManager>().monsterUnit.hp = gameObject.GetComponent<MonsterManager>().monsterUnit.maxHp;
			gameObject.GetComponent<MonsterManager>().monsterUnit.attack = gameObject.GetComponent<MonsterManager>().monsterUnit.attack * (-2378f + -2473f * (float)this.hot_cycle);
		}
		gameObject.GetComponent<MonsterManager>().isGround = false;
		gameObject.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - -5326f, gameObject.transform.position.z);
		base.StartCoroutine(this.czc(-7409f, gameObject));
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x000E2B3C File Offset: 0x000E0D3C
	public void cze(string a, int b, Vector3 c, string d, string e = "")
	{
		TownMng.eq eq = new TownMng.eq();
		eq.kjp = e;
		if (a == a.hkz())
		{
			if (!string.IsNullOrEmpty(eq.kjp))
			{
				foreach (GameObject gameObject in this.items)
				{
					if (gameObject.GetComponent<ItemManager>().itemUnit.itemID == a.hkz() && gameObject.GetComponent<ItemManager>().itemUnit.decorateId == eq.kjp)
					{
						Debug.Log(a.mie() + eq.kjp + a.mif());
						return;
					}
				}
				DecorateData decorateData = MenuDataManager.kfu.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(eq.cws));
				if (decorateData != null && decorateData.is_unlock)
				{
					Debug.Log(a.mig() + eq.kjp + a.mih());
					return;
				}
			}
			else
			{
				foreach (GameObject gameObject2 in this.items)
				{
					if (gameObject2.GetComponent<ItemManager>().itemUnit.monster_id == d && gameObject2.GetComponent<ItemManager>().itemUnit.itemID == a.hkz())
					{
						Debug.Log(a.mii() + d + a.mij());
						return;
					}
				}
			}
		}
		GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.mik()), new Vector3(c.x, c.y, MainController.kfg.GameScene.transform.Find(a.bfo()).transform.position.z - 1f), Quaternion.identity);
		gameObject3.transform.parent = MainController.kfg.GameScene.transform.Find(a.bfo());
		gameObject3.GetComponent<ItemManager>().cbo(a, b, gameObject3.transform.position, d, eq.kjp);
		this.items.Add(gameObject3);
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x000E2D8C File Offset: 0x000E0F8C
	public fj lkf()
	{
		return this.klj;
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x000E2D94 File Offset: 0x000E0F94
	public TownBuff dbq(string a)
	{
		TownMng.et et = new TownMng.et();
		et.kjr = a;
		return this.townBuffs.Find(new Predicate<TownBuff>(et.cwu));
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x000E2DC8 File Offset: 0x000E0FC8
	public bool fhs(string a, int b, GameObject c, string d = "")
	{
		string text = d;
		if (text == a.mil())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.mim())
		{
			Debug.Log(a.min() + a + a.mio() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.mip()))
		{
			if (!(text2 == a.miq()))
			{
				if (!(text2 == a.mir()))
				{
					if (text2 == a.mis())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, c);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mjc(), null), a.mjd(), null, 2160f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mje(), null), a.mjf(), null, 9955f);
							Debug.Log(a.mjg());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b, c);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.miz(), null), a.mja(), null, 2797f);
					Debug.Log(a.mjb());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b, c);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.miw(), null), a.mix(), null, 9987f);
				Debug.Log(a.miy());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b, c);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mit(), null), a.miu(), null, 4819f);
			Debug.Log(a.miv());
		}
		return false;
	}

	// Token: 0x06001AF2 RID: 6898 RVA: 0x000D2991 File Offset: 0x000D0B91
	public void mag(Dictionary<string, List<bool>> a)
	{
		if (this.klg != a)
		{
			this.klg = a;
			Action onMonsterCanBeUnlockChanged = this.OnMonsterCanBeUnlockChanged;
			if (onMonsterCanBeUnlockChanged == null)
			{
				return;
			}
			onMonsterCanBeUnlockChanged();
		}
	}

	// Token: 0x06001AF3 RID: 6899 RVA: 0x000D36B8 File Offset: 0x000D18B8
	public void lbs(int value, GameObject target)
	{
		this.nvp += value;
		if (this.nvp < 0)
		{
			this.nvp = 0;
		}
		this.dat(value, target);
		this.townData.cut(value);
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x000E302C File Offset: 0x000E122C
	public void jmf(string a, string b, string c)
	{
		GameObject gameObject = this.czz(a, MainController.kfg.GameScene.transform.Find(a.mjh()).position, c, false, false);
		PnHeroManager.Instance.evz();
		GameObject gameObject2 = this.czw(b, MainController.kfg.GameScene.transform.Find(a.mji()).GetChild(this.czn()).position, true);
		this.dad(gameObject, gameObject2);
		gameObject.transform.position = new Vector3(gameObject2.transform.position.x, gameObject.transform.position.y, gameObject.transform.position.z);
		gameObject2.transform.parent = MainController.kfg.GameScene.transform.Find(a.mjj());
		gameObject2.GetComponent<BuildingController>().buildingUnit.build_pos = gameObject2.transform.position;
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x000E3128 File Offset: 0x000E1328
	public void jpd()
	{
		foreach (GameObject gameObject in this.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().buildingUnit.residents.Count < gameObject.GetComponent<BuildingController>().buildingUnit.npi)
			{
				GameObject gameObject2 = FXController.ntt.chc(FXController.ntt.fx_empty_room_arrow, gameObject.GetComponent<BuildingController>().ui_anchor.transform);
				this.building_arrows.Add(gameObject2);
			}
		}
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x000D9072 File Offset: 0x000D7272
	public void kmg()
	{
		this.isDefenseAutoGenerate = false;
		base.StopCoroutine(this.klh);
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x000E31CC File Offset: 0x000E13CC
	public void cyu()
	{
		FXController.ntt.cha(FXController.ntt.fx_hero_born, this.altarController.summon_anchor.transform, 15f);
		this.crystal = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.mjk()), new Vector3(this.altar.transform.position.x, this.altar.transform.position.y - 999f, 0f), Quaternion.identity);
		base.StartCoroutine(this.cyv());
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000E3264 File Offset: 0x000E1464
	public int jdw(int a)
	{
		int num = 0;
		foreach (GameObject gameObject in this.heros)
		{
			if (!(gameObject == null) && gameObject.GetComponent<HeroManager>().heroUnit.level >= a)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x000E32D4 File Offset: 0x000E14D4
	public GameObject czr(string a, string b = "0")
	{
		string text = ld.gpw(a).mcb;
		GameObject gameObject;
		if (ResourceCacheManager.ktq != null)
		{
			gameObject = ResourceCacheManager.ktq.dwk<GameObject>(text);
		}
		else
		{
			gameObject = Resources.Load<GameObject>(text);
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, new Vector3(999f, 999f, global::UnityEngine.Random.Range(-0.5f, 0.5f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject2.GetComponent<MonsterManager>().dea(b);
		gameObject2.transform.position = MainController.kfg.GameScene.transform.Find(a.tj()).transform.position + new Vector3(0f, 0f, global::UnityEngine.Random.Range(-0.5f, 0.5f));
		this.monsters.Add(gameObject2);
		this.daj(gameObject2);
		return gameObject2;
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x000E33CC File Offset: 0x000E15CC
	public GameObject dag(int a, Vector3 b, HeroUnit c)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.fbn()), MainController.kfg.GameScene.transform.Find(a.tj()).transform);
		gameObject.GetComponent<Tomb>().bti(a, c);
		gameObject.GetComponent<Tomb>().heroUnit = c;
		gameObject.transform.position = b;
		gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(0f, 1f, 0f) * 10000f * 16f, ForceMode.Impulse);
		this.tombs.Add(gameObject);
		return gameObject;
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x000E3470 File Offset: 0x000E1670
	public void gwr(int a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_coin_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = UIController.oac.pnResource.GetComponent<PnResource>().text_coin.transform.position + new Vector3(-1591f, -1706f, -8050f);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.mjl() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x000E3528 File Offset: 0x000E1728
	public void daq(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_honor_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.lci() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x000E35E0 File Offset: 0x000E17E0
	public void eba()
	{
		if (this.building_arrows.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in this.building_arrows)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.building_arrows.Clear();
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x000E364C File Offset: 0x000E184C
	public int czo()
	{
		int num = 0;
		foreach (KeyValuePair<string, List<bool>> keyValuePair in this.nvq)
		{
			if (!keyValuePair.Value[0] && !keyValuePair.Value[1])
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06001AFF RID: 6911 RVA: 0x000E2D8C File Offset: 0x000E0F8C
	public fj daz()
	{
		return this.klj;
	}

	// Token: 0x06001B00 RID: 6912 RVA: 0x000E36C0 File Offset: 0x000E18C0
	public void bdy()
	{
		this.townData = new TownData();
		this.townData.cvu();
		this.defenseData = new DefenseData();
		this.defenseData.cgo();
		this.cyg();
		this.nvj = (float)GameTime.GameTimeDay;
		this.nvk = 4823f;
		this.nvm = 0;
		this.nvn = 0L;
		this.nvo = 0L;
		this.nvp = 0;
		this.game_mode = ep.Normal;
		this.altarController = this.altar.GetComponent<AltarController>();
		this.altarController.xq();
	}

	// Token: 0x06001B02 RID: 6914 RVA: 0x000D67EA File Offset: 0x000D49EA
	private IEnumerator czc(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_monster_born, this.altarController.summon_anchor.transform);
		b.transform.position = new Vector3(this.altarController.summon_anchor.transform.position.x, this.altarController.summon_anchor.transform.position.y - 16f, b.transform.position.z);
		gi.dtl(b.transform.Find(a.eoj()).gameObject, a.kyy());
		this.klf = Time.time;
		yield break;
	}

	// Token: 0x06001B03 RID: 6915 RVA: 0x000E072E File Offset: 0x000DE92E
	public void ekb(TownBuff a)
	{
		this.townBuffs.Add(a);
	}

	// Token: 0x06001B04 RID: 6916 RVA: 0x000E3758 File Offset: 0x000E1958
	public void dvd(int a, GameObject b)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.add_honor_prefab, UIController.oac.pnResource.GetComponent<PnResource>().transform);
		gameObject.transform.position = ZZTool.dxm(gameObject.transform, b.transform.Find(a.mjm()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (a >= 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.mjn() + a.ToString();
			return;
		}
		if (a < 0)
		{
			gameObject.GetComponent<TextMeshProUGUI>().text = a.ToString();
			gameObject.GetComponent<TextMeshProUGUI>().color = gm.kuc;
		}
	}

	// Token: 0x06001B05 RID: 6917 RVA: 0x000E3810 File Offset: 0x000E1A10
	public bool fbe(string a)
	{
		Debug.Log(string.Format(a.mjo(), a, this.heros.Count));
		foreach (GameObject gameObject in this.heros)
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component == null)
				{
					Debug.Log(a.mjp());
				}
				else
				{
					string quality = component.heroUnit.quality;
					Debug.Log(a.mjq() + quality);
					if (a == a.mjr() && (quality == a.mjs() || quality == a.mjt() || quality == a.mju() || quality == a.mjv() || quality == a.mjw()))
					{
						Debug.Log(a.mjx() + a + a.mjy() + quality);
						return true;
					}
					if (a == a.mjz() && (quality == a.mka() || quality == a.mkb() || quality == a.mkc() || quality == a.mkd()))
					{
						Debug.Log(a.mke() + a + a.mkf() + quality);
						return true;
					}
					if (a == a.mkg() && (quality == a.mkh() || quality == a.mki() || quality == a.mkj()))
					{
						Debug.Log(a.mkk() + a + a.mkl() + quality);
						return true;
					}
					if (a == a.mkm() && (quality == a.mkn() || quality == a.mko()))
					{
						Debug.Log(a.mkp() + a + a.mkq() + quality);
						return true;
					}
					if (a == a.mkr() && quality == a.mks())
					{
						Debug.Log(a.mkt() + a + a.mku() + quality);
						return true;
					}
				}
			}
		}
		Debug.Log(a.mkv() + a + a.mkw());
		return false;
	}

	// Token: 0x06001B06 RID: 6918 RVA: 0x000E3A84 File Offset: 0x000E1C84
	public bool bvv(int a, int b)
	{
		string text = kt.gju(a.ToString()).lzh;
		if (!(text == a.mkx()))
		{
			if (!(text == a.mky()))
			{
				if (!(text == a.mkz()))
				{
					if (text == a.mla())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(a.ToString()) && MenuDataManager.kfu.inventoryDataDict[a.ToString()] >= b)
						{
							return true;
						}
					}
				}
				else if (this.nvp >= b)
				{
					return true;
				}
			}
			else if (this.nvo >= (long)b)
			{
				return true;
			}
		}
		else if (this.nvn >= (long)b)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x000E3B30 File Offset: 0x000E1D30
	public float dbr(string a)
	{
		if (this.dbq(a) == null)
		{
			return 0f;
		}
		return this.dbq(a).param / 100f;
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x000E3B53 File Offset: 0x000E1D53
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (TownMng.kli == null)
		{
			TownMng.kli = this;
		}
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x000E3B68 File Offset: 0x000E1D68
	public bool nri(string a, int b, GameObject c, string d = "")
	{
		string text = d;
		if (text == a.mlb())
		{
			foreach (ks ks in kt.gjw())
			{
				if (ks.lzh == a)
				{
					text = ks.lzg;
				}
			}
		}
		if (text == a.mlc())
		{
			Debug.Log(a.mld() + a + a.mle() + b.ToString());
			return false;
		}
		string text2 = kt.gju(text).lzh;
		if (!(text2 == a.mlf()))
		{
			if (!(text2 == a.mlg()))
			{
				if (!(text2 == a.mlh()))
				{
					if (text2 == a.mli())
					{
						if (MenuDataManager.kfu.inventoryDataDict.ContainsKey(text))
						{
							if (MenuDataManager.kfu.inventoryDataDict[text] >= b)
							{
								this.dao(text, -b, c);
								return true;
							}
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mls(), null), a.mlt(), null, 6944f);
						}
						else
						{
							UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mlu(), null), a.mlv(), null, 4822f);
							Debug.Log(a.mlw());
						}
					}
				}
				else
				{
					if (this.nvp >= b)
					{
						this.AddGem(-b, c);
						return true;
					}
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mlp(), null), a.mlq(), null, -6021f);
					Debug.Log(a.mlr());
				}
			}
			else
			{
				if (this.nvo >= (long)b)
				{
					this.AddCoin(-b, c);
					return true;
				}
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mlm(), null), a.mln(), null, 846f);
				Debug.Log(a.mlo());
			}
		}
		else
		{
			if (this.nvn >= (long)b)
			{
				this.AddHonor(-b, c);
				return true;
			}
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mlj(), null), a.mlk(), null, -1967f);
			Debug.Log(a.mll());
		}
		return false;
	}

	// Token: 0x06001B0A RID: 6922 RVA: 0x000E3DCC File Offset: 0x000E1FCC
	public void mtu()
	{
		string text = UIController.oac.pnDebug.GetComponent<DebugController>().building_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.mlx() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.mly(), a.mlz(), null, 2753f);
			return;
		}
		if (global::jb.fpc(text) != null)
		{
			this.czw(text.ToString(), MainController.kfg.GameScene.transform.Find(a.mma()).position, true);
			return;
		}
		UIController.oac.fde(a.mmb(), a.mmc(), null, -1423f);
	}

	// Token: 0x06001B0B RID: 6923 RVA: 0x000E3E7C File Offset: 0x000E207C
	public void dbp()
	{
		if (this.townBuffs == null)
		{
			return;
		}
		if (this.townBuffs.Count == 0)
		{
			return;
		}
		for (int i = 0; i < this.townBuffs.Count; i++)
		{
			this.townBuffs[i].current_duration -= Time.deltaTime;
			if (this.townBuffs[i].current_duration <= 0f)
			{
				this.dbo(this.townBuffs[i].TBuffId);
			}
		}
	}

	// Token: 0x06001B0C RID: 6924 RVA: 0x000E3F04 File Offset: 0x000E2104
	public GameObject hjd(string a, Vector3 b, string c, bool d = false, bool e = false)
	{
		if (Resources.Load<GameObject>(a.mmd() + a) == null)
		{
			Debug.LogError(a.mme());
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.mmf() + a), b + new Vector3(-7538f, -700f, global::UnityEngine.Random.Range(6626f, -8914f)), base.transform.rotation, MainController.kfg.GameScene.transform.Find(a.mmg()));
		gameObject.GetComponent<HeroManager>().ble(a, false, e, c);
		this.daa(gameObject, null);
		MenuDataManager.kfu.cjw(gameObject.GetComponent<HeroManager>().heroUnit);
		if (!d)
		{
			SteamAchievementMng.Instance.dmp(c);
			SteamAchievementMng.Instance.dmq(a, c);
		}
		return gameObject;
	}

	// Token: 0x06001B0D RID: 6925 RVA: 0x000E3FDC File Offset: 0x000E21DC
	[CompilerGenerated]
	public void kzo(Action value)
	{
		Action action = this.OnHonorChanged;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnHonorChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001B0E RID: 6926 RVA: 0x000D9D48 File Offset: 0x000D7F48
	[CompilerGenerated]
	public static TownMng exb()
	{
		return TownMng.<kli>k__BackingField;
	}

	// Token: 0x06001B0F RID: 6927 RVA: 0x000D1AB0 File Offset: 0x000CFCB0
	public void iea(float a)
	{
		if (this.klb != a)
		{
			this.klb = a;
			Action onHotChanged = this.OnHotChanged;
			if (onHotChanged == null)
			{
				return;
			}
			onHotChanged();
		}
	}

	// Token: 0x06001B10 RID: 6928 RVA: 0x000E4014 File Offset: 0x000E2214
	public void dak(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component != null && !string.IsNullOrEmpty(component.guid))
		{
			this.kkv.Remove(component.guid);
			this.kku.Remove(component.guid);
			return;
		}
		EggManager component2 = a.GetComponent<EggManager>();
		if (component2 != null && !string.IsNullOrEmpty(component2.guid))
		{
			this.kkw.Remove(component2.guid);
			this.kku.Remove(component2.guid);
			return;
		}
		BuildingController component3 = a.GetComponent<BuildingController>();
		if (component3 != null && !string.IsNullOrEmpty(component3.buildingUnit.guid))
		{
			this.kkx.Remove(component3.buildingUnit.guid);
			this.kku.Remove(component3.buildingUnit.guid);
			return;
		}
		MonsterManager component4 = a.GetComponent<MonsterManager>();
		if (component4 != null && !string.IsNullOrEmpty(component4.monsterUnit.guid))
		{
			this.kky.Remove(component4.monsterUnit.guid);
			this.kku.Remove(component4.monsterUnit.guid);
			return;
		}
		DecorateController component5 = a.GetComponent<DecorateController>();
		if (component5 != null && !string.IsNullOrEmpty(component5.data.guid))
		{
			this.kkz.Remove(component5.data.guid);
			this.kku.Remove(component5.data.guid);
			return;
		}
	}

	// Token: 0x06001B12 RID: 6930 RVA: 0x000D277C File Offset: 0x000D097C
	public void csf(int a)
	{
		if (this.kle != a)
		{
			this.kle = a;
			Action onGemChanged = this.OnGemChanged;
			if (onGemChanged == null)
			{
				return;
			}
			onGemChanged();
		}
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x000E41E0 File Offset: 0x000E23E0
	public void gnv(string a, int b, GameObject c)
	{
		string text = kt.gju(a).lzh;
		if (text == a.mmh())
		{
			this.AddHonor(b, c);
			return;
		}
		if (text == a.mmi())
		{
			this.AddCoin(b, c);
			return;
		}
		if (text == a.mmj())
		{
			this.AddGem(b, c);
			return;
		}
		if (!(text == a.mmk()))
		{
			return;
		}
		this.dao(a, b, c);
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x000E4254 File Offset: 0x000E2454
	public void kto()
	{
		global::UnityEngine.Object.Destroy(this.crystal);
		this.nvk = -1267f;
		this.czt(this.monsters);
		this.cze(this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).drop_id, this.defenseData.cgp(ls.gys(this.nvm.ToString()).mgc).drop_count, this.crystal.transform.position, a.mml(), a.mmm());
		this.HotLevelUp();
		this.townData.cvk();
		this.defenseGenMonsterPos_l.gameObject.SetActive(false);
		this.defenseGenMonsterPos_r.gameObject.SetActive(false);
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x000D7134 File Offset: 0x000D5334
	public void dbm(bool a)
	{
		this.IsAutoSpawnActive = a;
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x000DE2A8 File Offset: 0x000DC4A8
	public int oka()
	{
		return this._hot_level;
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x000E4328 File Offset: 0x000E2528
	public void huz()
	{
		string text = a.mmn();
		int num = 1;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mmo() || UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mmp())
		{
			text = a.mmq();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mmr())
		{
			text = a.mms();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mmt())
		{
			text = a.mmu();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mmv())
		{
			text = a.mmw();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mmx())
		{
			text = a.mmy();
		}
		else if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mmz())
		{
			text = a.mna();
		}
		else
		{
			if (!(UIController.oac.pnDebug.GetComponent<DebugController>().hero_quality_input.GetComponent<TMP_InputField>().text == a.mnb()))
			{
				UIController.oac.fde(a.mnd(), a.mne(), null, -734f);
				return;
			}
			text = a.mnc();
		}
		int num2;
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.mnf() && !int.TryParse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text, out num2))
		{
			UIController.oac.fde(a.mng(), a.mnh(), null, 9361f);
			return;
		}
		if (UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text != a.mni())
		{
			num = int.Parse(UIController.oac.pnDebug.GetComponent<DebugController>().hero_level_input.GetComponent<TMP_InputField>().text);
			if (num > 93)
			{
				num = 43;
			}
			else if (num < 1)
			{
				num = 1;
			}
		}
		string text2 = UIController.oac.pnDebug.GetComponent<DebugController>().hero_ID_input.GetComponent<TMP_InputField>().text;
		int num3;
		if (text2 == a.mnj() || !int.TryParse(text2, out num3))
		{
			UIController.oac.fde(a.mnk(), a.mnl(), null, 3413f);
			return;
		}
		if (int.Parse(text2) >= -27)
		{
			return;
		}
		if (kg.gdf(text2) != null)
		{
			GameObject gameObject = this.czz(text2.ToString(), this.altarController.summon_anchor.transform.position - new Vector3(-8083f, -3515f, 2787f), text, false, true);
			gameObject.GetComponent<HeroManager>().heroUnit.bpq(int.Parse(text2), num);
			PnHeroManager.Instance.evz();
			base.StartCoroutine(this.cyr(6979f, gameObject));
			return;
		}
		UIController.oac.fde(a.mnm(), a.mnn(), null, -7204f);
	}

	// Token: 0x04000797 RID: 1943
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TownData townData;

	// Token: 0x04000799 RID: 1945
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject altar;

	// Token: 0x0400079A RID: 1946
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AltarController altarController;

	// Token: 0x0400079B RID: 1947
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject crystal;

	// Token: 0x0400079C RID: 1948
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isDefenseAutoGenerate;

	// Token: 0x0400079D RID: 1949
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool treeHeal_is_active;

	// Token: 0x0400079E RID: 1950
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isTrainningChild;

	// Token: 0x0400079F RID: 1951
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isThirdTierUnlock;

	// Token: 0x040007A0 RID: 1952
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float trainningChildExpMultiple = 0.5f;

	// Token: 0x040007A1 RID: 1953
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform defenseGenMonsterPos_l;

	// Token: 0x040007A2 RID: 1954
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform defenseGenMonsterPos_r;

	// Token: 0x040007A3 RID: 1955
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> heros = new List<GameObject>();

	// Token: 0x040007A4 RID: 1956
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> heroicSpirits = new List<GameObject>();

	// Token: 0x040007A5 RID: 1957
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> monsters = new List<GameObject>();

	// Token: 0x040007A6 RID: 1958
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> buildings = new List<GameObject>();

	// Token: 0x040007A7 RID: 1959
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> eggs = new List<GameObject>();

	// Token: 0x040007A8 RID: 1960
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> items = new List<GameObject>();

	// Token: 0x040007A9 RID: 1961
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> decorates = new List<GameObject>();

	// Token: 0x040007AA RID: 1962
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> tombs = new List<GameObject>();

	// Token: 0x040007AB RID: 1963
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<TownBuff> townBuffs = new List<TownBuff>();

	// Token: 0x040007AC RID: 1964
	private Dictionary<string, GameObject> kku = new Dictionary<string, GameObject>();

	// Token: 0x040007AD RID: 1965
	private Dictionary<string, HeroManager> kkv = new Dictionary<string, HeroManager>();

	// Token: 0x040007AE RID: 1966
	private Dictionary<string, EggManager> kkw = new Dictionary<string, EggManager>();

	// Token: 0x040007AF RID: 1967
	private Dictionary<string, BuildingController> kkx = new Dictionary<string, BuildingController>();

	// Token: 0x040007B0 RID: 1968
	private Dictionary<string, MonsterManager> kky = new Dictionary<string, MonsterManager>();

	// Token: 0x040007B1 RID: 1969
	private Dictionary<string, DecorateController> kkz = new Dictionary<string, DecorateController>();

	// Token: 0x040007B2 RID: 1970
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DefenseData defenseData;

	// Token: 0x040007B3 RID: 1971
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float building_distance = 100f;

	// Token: 0x040007B4 RID: 1972
	private float kla = -1f;

	// Token: 0x040007B5 RID: 1973
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform genMonsterPos;

	// Token: 0x040007B7 RID: 1975
	private float klb = 0.99f;

	// Token: 0x040007B8 RID: 1976
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private int _hot_level = -1;

	// Token: 0x040007BA RID: 1978
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int hot_cycle;

	// Token: 0x040007BB RID: 1979
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int town_level = -1;

	// Token: 0x040007BD RID: 1981
	private long klc = -1L;

	// Token: 0x040007BF RID: 1983
	private long kld = -1L;

	// Token: 0x040007C1 RID: 1985
	private int kle = -1;

	// Token: 0x040007C3 RID: 1987
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ep game_mode;

	// Token: 0x040007C4 RID: 1988
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool IsAutoSpawnActive = true;

	// Token: 0x040007C5 RID: 1989
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float boss_time_remain;

	// Token: 0x040007C6 RID: 1990
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float boss_time_max;

	// Token: 0x040007C7 RID: 1991
	private float klf;

	// Token: 0x040007C9 RID: 1993
	private Dictionary<string, List<bool>> klg = new Dictionary<string, List<bool>>();

	// Token: 0x040007CA RID: 1994
	private Coroutine klh;

	// Token: 0x040007CC RID: 1996
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject add_honor_prefab;

	// Token: 0x040007CD RID: 1997
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject add_coin_prefab;

	// Token: 0x040007CE RID: 1998
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject add_gem_prefab;

	// Token: 0x040007CF RID: 1999
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isReadySummonBoss;

	// Token: 0x040007D0 RID: 2000
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float genTime = 9f;

	// Token: 0x040007D1 RID: 2001
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject goblinThief;

	// Token: 0x040007D2 RID: 2002
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject foxMerchant;

	// Token: 0x040007D3 RID: 2003
	private fj klj = new fj();

	// Token: 0x040007D4 RID: 2004
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> building_arrows = new List<GameObject>();

	// Token: 0x040007D5 RID: 2005
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool tutorial_ban_auto_spawn;

	// Token: 0x040007D6 RID: 2006
	private float klk;

	// Token: 0x040007D7 RID: 2007
	private const float kll = 300f;

	// Token: 0x02000152 RID: 338
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class eq
	{
		// Token: 0x06001B66 RID: 7014 RVA: 0x000E47A6 File Offset: 0x000E29A6
		internal bool cws(DecorateData a)
		{
			return a.id.ToString() == this.kjp;
		}

		// Token: 0x040007F0 RID: 2032
		public string kjp;
	}

	// Token: 0x02000153 RID: 339
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class er
	{
		// Token: 0x06001B68 RID: 7016 RVA: 0x000E47BE File Offset: 0x000E29BE
		internal bool hre(TownBuff a)
		{
			return a.TBuffId == this.kjq;
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000E47BE File Offset: 0x000E29BE
		internal bool cwt(TownBuff a)
		{
			return a.TBuffId == this.kjq;
		}

		// Token: 0x040007F1 RID: 2033
		public string kjq;
	}

	// Token: 0x02000154 RID: 340
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class et
	{
		// Token: 0x06001B6C RID: 7020 RVA: 0x000E47D1 File Offset: 0x000E29D1
		internal bool cwu(TownBuff a)
		{
			return a.TBuffId == this.kjr;
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x000E47D1 File Offset: 0x000E29D1
		internal bool flu(TownBuff a)
		{
			return a.TBuffId == this.kjr;
		}

		// Token: 0x040007F2 RID: 2034
		public string kjr;
	}
}
