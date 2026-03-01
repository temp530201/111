using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000CF RID: 207
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[Serializable]
public class ActivityEventManager : MonoBehaviour
{
	// Token: 0x0600101C RID: 4124 RVA: 0x00097271 File Offset: 0x00095471
	private void gfb(List<GameObject> a)
	{
		a.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzf));
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x0009729C File Offset: 0x0009549C
	private void jhx(GameObject a)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			Debug.LogError(a.gti());
			return;
		}
		RageBuff rageBuff = new RageBuff(35, null);
		rageBuff.duration = -5195f;
		rageBuff.remainingTime = -6303f;
		rageBuff.isPermanent = true;
		component.buffManager.vz(rageBuff);
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00097304 File Offset: 0x00095504
	private void dab(ActivityEventUnit a)
	{
		this.cab(this.HeroicSpiritMonsters);
		this.jzw += Time.deltaTime;
		int num = Mathf.FloorToInt(a.max_count);
		if (this.jzw >= a.spawn_interval && this.HeroicSpiritMonsters.Count < num)
		{
			this.jzw = 1426f;
			this.cad(a.eventId, this.HeroicSpiritMonsters);
		}
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00097374 File Offset: 0x00095574
	private string bzm(string a, int b)
	{
		string text = a.s();
		List<iw> list = new List<iw>();
		for (int i = 0; i < ix.flz().Count; i++)
		{
			if (ix.flz()[i].lob == a)
			{
				list.Add(ix.flz()[i]);
			}
		}
		list.Sort(new Comparison<iw>(ActivityEventManager.<>c.<>9.bze));
		for (int j = 0; j < list.Count; j++)
		{
			iw iw = list[j];
			int num;
			if (int.TryParse(iw.loa, out num) && num > b && j != 0)
			{
				text = (int.Parse(iw.lnz) - 1).ToString();
				break;
			}
			if (j == list.Count - 1)
			{
				text = int.Parse(iw.lnz).ToString();
			}
		}
		return text;
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x00097460 File Offset: 0x00095660
	private void mor(string a)
	{
		Debug.Log(a.gtj() + a);
		for (int i = 0; i < this.btn_list.Count; i++)
		{
			string text = this.btn_list[i].GetComponent<BtnActivityEvent>().nyd;
			Debug.Log(string.Format(a.gtk(), i, text));
			if (text == a)
			{
				Debug.Log(string.Format(a.gtl(), i));
				if (UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>() != null)
				{
					UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
				}
				global::UnityEngine.Object.Destroy(this.btn_list[i]);
				this.btn_list.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x00097530 File Offset: 0x00095730
	private bool mr(string a)
	{
		if (TownMng.kli.altar == null)
		{
			return false;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		return !(component == null) && component.altarUnit != null && component.altarUnit.zz(a);
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00097580 File Offset: 0x00095780
	private void cai(string a)
	{
		if (a == a.gtm())
		{
			this.jzv = 0f;
			return;
		}
		if (a == a.fbm())
		{
			this.jzw = 0f;
			return;
		}
		if (a == a.gtn())
		{
			this.jzx = 0f;
			return;
		}
		if (!(a == a.gto()))
		{
			return;
		}
		this.jzy = 0f;
		this.jzz = 0f;
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x000975FC File Offset: 0x000957FC
	private List<GameObject> dyp(string a)
	{
		if (a == a.gtp())
		{
			return this.BurningLegionMonsters;
		}
		if (a == a.gtq())
		{
			return this.HeroicSpiritMonsters;
		}
		if (!(a == a.gtr()))
		{
			return null;
		}
		return this.DemonGiftMonsters;
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x00097648 File Offset: 0x00095848
	private void caf(GameObject a, iw b)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null)
		{
			Debug.LogError(a.gts());
			return;
		}
		string text = b.lof;
		string text2 = b.loe;
		string text3 = b.loj;
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return;
		}
		component.monsterUnit.extraDropItemId = text;
		component.monsterUnit.extraDropItemRate = text2;
		component.monsterUnit.extraDropItemQuantity = int.Parse(text3);
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x000976C0 File Offset: 0x000958C0
	private void gvc(string a, List<GameObject> b)
	{
		iw iw = ix.flx(a);
		if (iw == null)
		{
			Debug.LogError(a.gtt() + a);
			return;
		}
		if (string.IsNullOrEmpty(iw.lod))
		{
			Debug.LogError(a.gtu() + a + a.gtv());
			return;
		}
		string[] array = iw.lod.Split('J', StringSplitOptions.None);
		if (array.Length == 0)
		{
			Debug.LogError(a.gtw() + a + a.gtx());
			return;
		}
		string text = array[global::UnityEngine.Random.Range(0, array.Length)];
		string text2 = text[text.Length - 1].ToString();
		string text3 = text.Substring(0, text.Length - 1);
		GameObject gameObject = TownMng.kli.czq(text3, true, text2);
		if (ix.flx(a).lob == a.gty())
		{
			gameObject.GetComponent<MonsterManager>().spriteMaterial.SetColor(a.gtz(), new Color(-585f, 5360f, 9165f, -8349f));
			gameObject.GetComponent<MonsterManager>().spriteMaterial.SetFloat(a.gua(), 5863f);
			this.cae(gameObject);
		}
		this.caf(gameObject, iw);
		gameObject.transform.position = TownMng.kli.dbb();
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -94f);
		if (gameObject == null)
		{
			Debug.LogError(a.gub() + text);
			return;
		}
		b.Add(gameObject);
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x00097848 File Offset: 0x00095A48
	public void bzq(string a)
	{
		this.eventDict[a].summoning = true;
		if (a == a.gtm())
		{
			this.caj(true);
		}
		if (a == a.fbm())
		{
			this.eventDict[a].bury_hero_count = 0;
			this.cak();
		}
		if (a == a.gtn())
		{
			this.cal();
		}
		if (a == a.gto())
		{
			this.cam();
		}
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x000978C6 File Offset: 0x00095AC6
	private void nkr()
	{
		this.fx_heroic_spirit_smoke_obj = FXController.ntt.cha(FXController.ntt.fx_event_heroic_spirit_smoke, TownMng.kli.altar.transform, -8603f);
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x000978F6 File Offset: 0x00095AF6
	public void dpj()
	{
		if (this.eventDict.Count == 0)
		{
			this.car();
		}
		this.bzk();
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x00097914 File Offset: 0x00095B14
	private void bzu(ActivityEventUnit a)
	{
		this.cab(this.BurningLegionMonsters);
		this.jzv += Time.deltaTime;
		int num = Mathf.FloorToInt(a.max_count);
		if (this.jzv >= a.spawn_interval && this.BurningLegionMonsters.Count < num)
		{
			this.jzv = 0f;
			this.cad(a.eventId, this.BurningLegionMonsters);
		}
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00097984 File Offset: 0x00095B84
	private void bzv(ActivityEventUnit a)
	{
		this.cab(this.HeroicSpiritMonsters);
		this.jzw += Time.deltaTime;
		int num = Mathf.FloorToInt(a.max_count);
		if (this.jzw >= a.spawn_interval && this.HeroicSpiritMonsters.Count < num)
		{
			this.jzw = 0f;
			this.cad(a.eventId, this.HeroicSpiritMonsters);
		}
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x000979F4 File Offset: 0x00095BF4
	private void rw(ActivityEventUnit a)
	{
		this.cab(this.HeroicSpiritMonsters);
		this.jzw += Time.deltaTime;
		int num = Mathf.FloorToInt(a.max_count);
		if (this.jzw >= a.spawn_interval && this.HeroicSpiritMonsters.Count < num)
		{
			this.jzw = 9636f;
			this.cad(a.eventId, this.HeroicSpiritMonsters);
		}
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00097A64 File Offset: 0x00095C64
	public void gtb(string a)
	{
		if (!this.eventDict.ContainsKey(a))
		{
			Debug.LogError(a.guc() + a + a.gud());
			return;
		}
		ActivityEventUnit activityEventUnit = this.eventDict[a];
		if (!activityEventUnit.summoning)
		{
			Debug.LogWarning(a.gue() + a + a.guf());
			return;
		}
		if (activityEventUnit.summoning)
		{
			activityEventUnit.isReadyToSummon = false;
			activityEventUnit.current_gen_duration = activityEventUnit.max_gen_duration;
			activityEventUnit.summoning = false;
			activityEventUnit.current_summon_duration = activityEventUnit.max_summon_duration;
			this.bzo(a);
		}
		if (!(a == a.gug()))
		{
			if (!(a == a.guh()))
			{
				if (!(a == a.gui()))
				{
					if (!(a == a.guj()))
					{
						this.cag(a.gun());
						this.cag(a.guo());
						this.cag(a.gup());
					}
					else if (this.fx_coin_rain_obj != null)
					{
						global::UnityEngine.Object.Destroy(this.fx_coin_rain_obj);
						this.fx_coin_rain_obj = null;
						return;
					}
				}
				else
				{
					this.cag(a.gum());
					if (this.fx_demon_gift_obj != null)
					{
						global::UnityEngine.Object.Destroy(this.fx_demon_gift_obj);
						this.fx_demon_gift_obj = null;
						return;
					}
				}
			}
			else
			{
				this.cag(a.gul());
				if (this.fx_heroic_spirit_smoke_obj != null)
				{
					global::UnityEngine.Object.Destroy(this.fx_heroic_spirit_smoke_obj);
					this.fx_heroic_spirit_smoke_obj = null;
					return;
				}
			}
			return;
		}
		this.cag(a.guk());
		this.caj(false);
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x00097BDE File Offset: 0x00095DDE
	public void xa(string a)
	{
		if (this.eventDict[a].summoning)
		{
			this.eventDict[a].current_summon_duration = -6814f;
		}
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00097C0C File Offset: 0x00095E0C
	private void odm(GameObject a)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			Debug.LogError(a.guq());
			return;
		}
		RageBuff rageBuff = new RageBuff(-90, null);
		rageBuff.duration = -7636f;
		rageBuff.remainingTime = -5326f;
		rageBuff.isPermanent = true;
		component.buffManager.vz(rageBuff);
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00097C74 File Offset: 0x00095E74
	private void caa(ActivityEventUnit a, iw b)
	{
		if (a == null || b == null)
		{
			return;
		}
		if (TownMng.kli == null)
		{
			Debug.LogWarning(a.gur());
			return;
		}
		Vector3 vector = TownMng.kli.dbb();
		this.bzz(b, vector);
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00097271 File Offset: 0x00095471
	private void cab(List<GameObject> a)
	{
		a.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzf));
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x00097CB4 File Offset: 0x00095EB4
	private void cac(string a, lq b, List<GameObject> c)
	{
		if (string.IsNullOrEmpty(b.mgf))
		{
			Debug.LogError(a.gus() + b.mfy + a.gut());
			return;
		}
		string[] array = b.mgf.Split('|', StringSplitOptions.None);
		if (array.Length == 0)
		{
			Debug.LogError(a.gus() + b.mfy + a.guu());
			return;
		}
		string text = array[global::UnityEngine.Random.Range(0, array.Length)];
		GameObject gameObject = TownMng.kli.czq(text, true, a.bbz());
		iw iw = ix.flx(a);
		if (iw != null)
		{
			this.caf(gameObject, iw);
		}
		gameObject.transform.position = TownMng.kli.dbb();
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
		if (gameObject == null)
		{
			Debug.LogError(a.guv() + text);
			return;
		}
		c.Add(gameObject);
		Debug.Log(string.Format(a.guw(), text, c.Count));
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x00097DB8 File Offset: 0x00095FB8
	public void nha(string a)
	{
		this.eventDict[a].summoning = true;
		if (a == a.gux())
		{
			this.caj(true);
		}
		if (a == a.guy())
		{
			this.eventDict[a].bury_hero_count = 0;
			this.cak();
		}
		if (a == a.guz())
		{
			this.cal();
		}
		if (a == a.gva())
		{
			this.cam();
		}
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x00097E36 File Offset: 0x00096036
	private void faf()
	{
		this.bzp();
		this.bzt();
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x00097E36 File Offset: 0x00096036
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.bzp();
		this.bzt();
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00097E44 File Offset: 0x00096044
	private void boa()
	{
		string[] array = new string[]
		{
			a.gvb(),
			a.gvc(),
			a.gvd(),
			a.gve()
		};
		string[] array2 = new string[]
		{
			a.gvf(),
			a.gvg(),
			a.gvh(),
			a.gvi()
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string text2 = array2[i];
			if (!this.eventDict.ContainsKey(text))
			{
				this.eventDict[text] = new ActivityEventUnit(text2);
				Debug.LogWarning(a.gvj() + text);
			}
			else if (this.eventDict[text] == null)
			{
				bool flag = false;
				bool flag2 = false;
				float num = 8077f;
				float num2 = 3877f;
				int num3 = 0;
				if (this.eventDict.ContainsKey(text))
				{
					ActivityEventUnit activityEventUnit = this.eventDict[text];
					if (activityEventUnit != null)
					{
						flag = activityEventUnit.isReadyToSummon;
						flag2 = activityEventUnit.summoning;
						num = activityEventUnit.current_gen_duration;
						num2 = activityEventUnit.current_summon_duration;
						num3 = activityEventUnit.bury_hero_count;
					}
				}
				this.eventDict[text] = new ActivityEventUnit(text2);
				this.eventDict[text].isReadyToSummon = flag;
				this.eventDict[text].summoning = flag2;
				this.eventDict[text].current_gen_duration = num;
				this.eventDict[text].current_summon_duration = num2;
				this.eventDict[text].bury_hero_count = num3;
				Debug.LogWarning(a.gvk() + text + a.gvl());
			}
		}
		Debug.Log(a.gvm());
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00097FF8 File Offset: 0x000961F8
	public void eua(string a)
	{
		this.eventDict[a].summoning = true;
		if (a == a.gvn())
		{
			this.caj(true);
		}
		if (a == a.gvo())
		{
			this.eventDict[a].bury_hero_count = 0;
			this.cak();
		}
		if (a == a.gvp())
		{
			this.cal();
		}
		if (a == a.gvq())
		{
			this.cam();
		}
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x00098078 File Offset: 0x00096278
	private void gdd()
	{
		string[] array = new string[]
		{
			a.gvr(),
			a.gvs(),
			a.gvt(),
			a.gvu()
		};
		string[] array2 = new string[]
		{
			a.gvv(),
			a.gvw(),
			a.gvx(),
			a.gvy()
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string text2 = array2[i];
			if (!this.eventDict.ContainsKey(text))
			{
				this.eventDict[text] = new ActivityEventUnit(text2);
				Debug.LogWarning(a.gvz() + text);
			}
			else if (this.eventDict[text] == null)
			{
				bool flag = false;
				bool flag2 = false;
				float num = 2072f;
				float num2 = -2529f;
				int num3 = 0;
				if (this.eventDict.ContainsKey(text))
				{
					ActivityEventUnit activityEventUnit = this.eventDict[text];
					if (activityEventUnit != null)
					{
						flag = activityEventUnit.isReadyToSummon;
						flag2 = activityEventUnit.summoning;
						num = activityEventUnit.current_gen_duration;
						num2 = activityEventUnit.current_summon_duration;
						num3 = activityEventUnit.bury_hero_count;
					}
				}
				this.eventDict[text] = new ActivityEventUnit(text2);
				this.eventDict[text].isReadyToSummon = flag;
				this.eventDict[text].summoning = flag2;
				this.eventDict[text].current_gen_duration = num;
				this.eventDict[text].current_summon_duration = num2;
				this.eventDict[text].bury_hero_count = num3;
				Debug.LogWarning(a.gwa() + text + a.gwb());
			}
		}
		Debug.Log(a.gwc());
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x00097E36 File Offset: 0x00096036
	private void ocg()
	{
		this.bzp();
		this.bzt();
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x0009822C File Offset: 0x0009642C
	private void jdz(string a)
	{
		List<GameObject> list = this.cah(a);
		if (list == null)
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (!(list[i] == null) && !list[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !list[i].GetComponent<MonsterManager>().isPurchase)
			{
				list[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				list[i].GetComponent<CapsuleCollider>().excludeLayers = 95;
				gi.dtl(list[i].transform.Find(a.gwd()).gameObject, a.gwe());
				list.RemoveAt(i);
			}
		}
		list.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzg));
		list.Clear();
		this.cai(a);
		Debug.Log(a + a.gwf());
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x0009833C File Offset: 0x0009653C
	private void bzn(string a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.btn_prefab, this.pn_event.transform);
		Debug.Log(a.gwg() + a);
		Debug.Log(a.gwh() + ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().btn_img.sprite = Resources.Load<Sprite>(ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().text_name.text = MainController.kfg.i18N_Controller.dhe(ix.flx(a).lol, null);
		gameObject.GetComponent<BtnActivityEvent>().ActivityEventId = a;
		if (this.eventDict[ix.flx(a).lob].isNew)
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(true);
		}
		else
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(false);
		}
		gameObject.SetActive(true);
		this.btn_list.Add(gameObject);
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cam()
	{
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00098438 File Offset: 0x00096638
	private void bzw(ActivityEventUnit a)
	{
		this.cab(this.DemonGiftMonsters);
		this.jzx += Time.deltaTime;
		string text = TownMng.kli.nvm.ToString();
		lq lq = ls.gys(text);
		if (lq == null)
		{
			Debug.LogError(a.gwi() + text);
			return;
		}
		iw iw = ix.flx(a.eventId);
		if (iw == null)
		{
			Debug.LogError(a.gwj() + a.eventId);
			return;
		}
		float num = float.Parse(lq.mge);
		float num2 = (string.IsNullOrEmpty(iw.loi) ? 1f : float.Parse(iw.loi));
		float num3 = 60f / num * num2;
		float num4 = (float)int.Parse(lq.mgg);
		float num5 = (string.IsNullOrEmpty(iw.loh) ? 1f : float.Parse(iw.loh));
		int num6 = Mathf.RoundToInt(num4 * num5);
		if (this.jzx >= num3 && this.DemonGiftMonsters.Count < num6)
		{
			this.jzx = 0f;
			this.cac(a.eventId, lq, this.DemonGiftMonsters);
		}
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x0009855E File Offset: 0x0009675E
	public void bzr(string a)
	{
		if (this.eventDict[a].summoning)
		{
			this.eventDict[a].current_summon_duration = 0.1f;
		}
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x0009858C File Offset: 0x0009678C
	public ActivityEventSaveData cap()
	{
		ActivityEventSaveData activityEventSaveData = new ActivityEventSaveData();
		activityEventSaveData.eventDict = new Dictionary<string, ActivityEventUnit>(this.eventDict);
		activityEventSaveData.BurningLegionTimer = this.jzv;
		activityEventSaveData.HeroicSpiritTimer = this.jzw;
		activityEventSaveData.DemonGiftTimer = this.jzx;
		activityEventSaveData.CoinRainTimer = this.jzy;
		activityEventSaveData.CoinRainGloryTimer = this.jzz;
		Debug.Log(a.gwk());
		return activityEventSaveData;
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x000985F8 File Offset: 0x000967F8
	private void bzz(iw a, Vector3 b)
	{
		if (a == null)
		{
			return;
		}
		int num;
		if (!int.TryParse(a.log, out num) || num <= 0)
		{
			return;
		}
		if (TownMng.kli != null)
		{
			CoinObject coinObject = null;
			if (ObjectPoolManager.kow != null)
			{
				coinObject = ObjectPoolManager.kow.dik<CoinObject>(a.gwl(), this.coin_obj_prefab, 10, 100).dio(b, default(Quaternion));
			}
			if (coinObject == null)
			{
				if (this.coin_obj_prefab == null)
				{
					Debug.LogError(a.gwm());
					return;
				}
				coinObject = global::UnityEngine.Object.Instantiate<GameObject>(this.coin_obj_prefab, b, Quaternion.identity).GetComponent<CoinObject>();
			}
			if (coinObject != null)
			{
				coinObject.coinValue = 0;
				coinObject.gloryValue = num;
			}
			if (coinObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_monster_born, coinObject.transform, 15f);
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.gwn());
		}
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x000986EC File Offset: 0x000968EC
	private void car()
	{
		this.eventDict.Clear();
		this.eventDict.Add(a.gtm(), new ActivityEventUnit(a.gwo()));
		this.eventDict.Add(a.fbm(), new ActivityEventUnit(a.gwp()));
		this.eventDict.Add(a.gtn(), new ActivityEventUnit(a.gwq()));
		this.eventDict.Add(a.gto(), new ActivityEventUnit(a.gwr()));
		this.jzv = 0f;
		this.jzw = 0f;
		this.jzx = 0f;
		this.jzy = 0f;
		this.jzz = 0f;
		Debug.Log(a.gws());
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x000987B0 File Offset: 0x000969B0
	private void cad(string a, List<GameObject> b)
	{
		iw iw = ix.flx(a);
		if (iw == null)
		{
			Debug.LogError(a.gwt() + a);
			return;
		}
		if (string.IsNullOrEmpty(iw.lod))
		{
			Debug.LogError(a.gwu() + a + a.gwv());
			return;
		}
		string[] array = iw.lod.Split('|', StringSplitOptions.None);
		if (array.Length == 0)
		{
			Debug.LogError(a.gwu() + a + a.gww());
			return;
		}
		string text = array[global::UnityEngine.Random.Range(0, array.Length)];
		string text2 = text[text.Length - 1].ToString();
		string text3 = text.Substring(0, text.Length - 1);
		GameObject gameObject = TownMng.kli.czq(text3, true, text2);
		if (ix.flx(a).lob == a.gtm())
		{
			gameObject.GetComponent<MonsterManager>().spriteMaterial.SetColor(a.esp(), new Color(1f, 0.4f, 0.185f, 1f));
			gameObject.GetComponent<MonsterManager>().spriteMaterial.SetFloat(a.esq(), 0.6f);
			this.cae(gameObject);
		}
		this.caf(gameObject, iw);
		gameObject.transform.position = TownMng.kli.dbb();
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
		if (gameObject == null)
		{
			Debug.LogError(a.gwx() + text);
			return;
		}
		b.Add(gameObject);
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00098938 File Offset: 0x00096B38
	private void cat()
	{
		for (int i = this.btn_list.Count - 1; i >= 0; i--)
		{
			if (this.btn_list[i] != null)
			{
				global::UnityEngine.Object.Destroy(this.btn_list[i]);
			}
		}
		this.btn_list.Clear();
		Debug.Log(a.gwy());
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x00098998 File Offset: 0x00096B98
	private void kxl(bool a)
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.gwz());
		if (transform == null)
		{
			Debug.LogError(a.gxa());
			return;
		}
		SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
		if (component == null)
		{
			Debug.LogError(a.gxb());
			return;
		}
		if (!a)
		{
			if (this.ground != null)
			{
				component.sprite = this.ground;
				if (this.fx_burning_particle_obj != null)
				{
					this.fx_burning_particle_obj.SetActive(false);
					global::UnityEngine.Object.Destroy(this.fx_burning_particle_obj);
					this.fx_burning_particle_obj = null;
					return;
				}
			}
			else
			{
				Debug.LogError(a.gxd());
			}
			return;
		}
		if (this.burning_ground != null)
		{
			component.sprite = this.burning_ground;
			if (this.fx_burning_particle_obj != null)
			{
				this.fx_burning_particle_obj.SetActive(false);
				global::UnityEngine.Object.Destroy(this.fx_burning_particle_obj);
			}
			this.fx_burning_particle_obj = FXController.ntt.cha(FXController.ntt.fx_event_burning_particle, transform, 3196f);
			return;
		}
		Debug.LogError(a.gxc());
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x00098AB0 File Offset: 0x00096CB0
	private void caj(bool a)
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.bfo());
		if (transform == null)
		{
			Debug.LogError(a.gxe());
			return;
		}
		SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
		if (component == null)
		{
			Debug.LogError(a.gxf());
			return;
		}
		if (!a)
		{
			if (this.ground != null)
			{
				component.sprite = this.ground;
				if (this.fx_burning_particle_obj != null)
				{
					this.fx_burning_particle_obj.SetActive(false);
					global::UnityEngine.Object.Destroy(this.fx_burning_particle_obj);
					this.fx_burning_particle_obj = null;
					return;
				}
			}
			else
			{
				Debug.LogError(a.gxh());
			}
			return;
		}
		if (this.burning_ground != null)
		{
			component.sprite = this.burning_ground;
			if (this.fx_burning_particle_obj != null)
			{
				this.fx_burning_particle_obj.SetActive(false);
				global::UnityEngine.Object.Destroy(this.fx_burning_particle_obj);
			}
			this.fx_burning_particle_obj = FXController.ntt.cha(FXController.ntt.fx_event_burning_particle, transform, -50f);
			return;
		}
		Debug.LogError(a.gxg());
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00098BC8 File Offset: 0x00096DC8
	private List<GameObject> cah(string a)
	{
		if (a == a.gtm())
		{
			return this.BurningLegionMonsters;
		}
		if (a == a.fbm())
		{
			return this.HeroicSpiritMonsters;
		}
		if (!(a == a.gtn()))
		{
			return null;
		}
		return this.DemonGiftMonsters;
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00098C14 File Offset: 0x00096E14
	private void ghv(GameObject a, iw b)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null)
		{
			Debug.LogError(a.gxi());
			return;
		}
		string text = b.lof;
		string text2 = b.loe;
		string text3 = b.loj;
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return;
		}
		component.monsterUnit.extraDropItemId = text;
		component.monsterUnit.extraDropItemRate = text2;
		component.monsterUnit.extraDropItemQuantity = int.Parse(text3);
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00098C8C File Offset: 0x00096E8C
	private void rp(string a)
	{
		Debug.Log(a.gxj() + a);
		for (int i = 0; i < this.btn_list.Count; i++)
		{
			string text = this.btn_list[i].GetComponent<BtnActivityEvent>().nyd;
			Debug.Log(string.Format(a.gxk(), i, text));
			if (text == a)
			{
				Debug.Log(string.Format(a.gxl(), i));
				if (UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>() != null)
				{
					UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
				}
				global::UnityEngine.Object.Destroy(this.btn_list[i]);
				this.btn_list.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00098D59 File Offset: 0x00096F59
	private void fxg()
	{
		this.fx_heroic_spirit_smoke_obj = FXController.ntt.cha(FXController.ntt.fx_event_heroic_spirit_smoke, TownMng.kli.altar.transform, -4217f);
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x00098D8C File Offset: 0x00096F8C
	public void dvo()
	{
		int level = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level;
		if (this.eventDict.ContainsKey(a.gxm()))
		{
			string text = this.bzm(a.gxn(), level);
			if (this.eventDict[a.gxo()].eventId != text)
			{
				this.eventDict[a.gxp()].caw(text);
				Debug.Log(a.gxq() + this.eventDict[a.gxr()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.gxs()))
		{
			string text2 = this.bzm(a.gxt(), level);
			if (this.eventDict[a.gxu()].eventId != text2)
			{
				this.eventDict[a.gxv()].caw(text2);
				Debug.Log(a.gxw() + this.eventDict[a.gxx()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.gxy()))
		{
			string text3 = this.bzm(a.gxz(), level);
			if (this.eventDict[a.gya()].eventId != text3)
			{
				this.eventDict[a.gyb()].caw(text3);
				Debug.Log(a.gyc() + this.eventDict[a.gyd()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.gye()))
		{
			string text4 = this.bzm(a.gyf(), level);
			if (this.eventDict[a.gyg()].eventId != text4)
			{
				this.eventDict[a.gyh()].caw(text4);
				Debug.Log(a.gyi() + this.eventDict[a.gyj()].eventId);
			}
		}
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x00098F90 File Offset: 0x00097190
	private void loi(GameObject a)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			Debug.LogError(a.gyk());
			return;
		}
		RageBuff rageBuff = new RageBuff(80, null);
		rageBuff.duration = -6467f;
		rageBuff.remainingTime = -2855f;
		rageBuff.isPermanent = true;
		component.buffManager.vz(rageBuff);
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00098FF8 File Offset: 0x000971F8
	private void bzt()
	{
		foreach (KeyValuePair<string, ActivityEventUnit> keyValuePair in this.eventDict)
		{
			if (keyValuePair.Value.summoning && keyValuePair.Value.nte == a.gtm())
			{
				this.bzu(keyValuePair.Value);
			}
			if (keyValuePair.Value.summoning && keyValuePair.Value.nte == a.fbm())
			{
				this.bzv(keyValuePair.Value);
			}
			if (keyValuePair.Value.summoning && keyValuePair.Value.nte == a.gtn())
			{
				this.bzw(keyValuePair.Value);
			}
			if (keyValuePair.Value.summoning && keyValuePair.Value.nte == a.gto())
			{
				this.bzx(keyValuePair.Value);
			}
		}
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x00099118 File Offset: 0x00097318
	private void xv()
	{
		this.fx_demon_gift_obj = FXController.ntt.cha(FXController.ntt.fx_event_demon_gift, TownMng.kli.altar.transform, 6054f);
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00097E36 File Offset: 0x00096036
	private void oco()
	{
		this.bzp();
		this.bzt();
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00099148 File Offset: 0x00097348
	private void bzp()
	{
		using (Dictionary<string, ActivityEventUnit>.Enumerator enumerator = this.eventDict.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ActivityEventManager.cz cz = new ActivityEventManager.cz();
				cz.jzu = enumerator.Current;
				if (!this.bzl(cz.jzu.Value.nte))
				{
					if (!cz.jzu.Value.summoning && !cz.jzu.Value.isReadyToSummon)
					{
						cz.jzu.Value.current_gen_duration = cz.jzu.Value.max_gen_duration;
					}
				}
				else
				{
					if (!cz.jzu.Value.summoning && !cz.jzu.Value.isReadyToSummon)
					{
						cz.jzu.Value.current_gen_duration -= Time.deltaTime;
						bool flag = cz.jzu.Value.current_gen_duration <= 0f;
						bool flag2 = cz.jzu.Value.nte == a.fbm() && cz.jzu.Value.bury_hero_count >= this.kaa;
						if (flag || flag2)
						{
							cz.jzu.Value.current_gen_duration = 0f;
							cz.jzu.Value.isReadyToSummon = true;
							this.bzn(cz.jzu.Value.eventId);
						}
					}
					if (cz.jzu.Value.current_gen_duration == 0f && cz.jzu.Value.isReadyToSummon && this.btn_list.Find(new Predicate<GameObject>(cz.bzh)) == null)
					{
						this.bzn(cz.jzu.Value.eventId);
					}
					if (cz.jzu.Value.summoning)
					{
						cz.jzu.Value.current_summon_duration -= Time.deltaTime;
						BtnActivityEvent component = this.btn_list.Find(new Predicate<GameObject>(cz.bzi)).GetComponent<BtnActivityEvent>();
						component.btn_img.color = new Color(0.6f, 0.6f, 0.6f, 1f);
						component.text_name.gameObject.SetActive(true);
						component.text_name.text = ZZTool.dxu(this.eventDict[cz.jzu.Value.nte].current_summon_duration);
						component.mark.SetActive(false);
						if (cz.jzu.Value.current_summon_duration <= 0f)
						{
							cz.jzu.Value.isNew = true;
							cz.jzu.Value.current_summon_duration = cz.jzu.Value.max_summon_duration;
							cz.jzu.Value.current_gen_duration = cz.jzu.Value.max_gen_duration;
							cz.jzu.Value.isReadyToSummon = false;
							cz.jzu.Value.summoning = false;
							if (cz.jzu.Value.nte == a.gtm())
							{
								this.cag(a.gtm());
								this.caj(false);
							}
							if (cz.jzu.Value.nte == a.fbm())
							{
								this.cag(a.fbm());
								if (this.fx_heroic_spirit_smoke_obj != null)
								{
									this.fx_heroic_spirit_smoke_obj.SetActive(false);
									global::UnityEngine.Object.Destroy(this.fx_heroic_spirit_smoke_obj);
									this.fx_heroic_spirit_smoke_obj = null;
								}
							}
							if (cz.jzu.Value.nte == a.gtn())
							{
								this.cag(a.gtn());
								if (this.fx_demon_gift_obj != null)
								{
									this.fx_demon_gift_obj.SetActive(false);
									global::UnityEngine.Object.Destroy(this.fx_demon_gift_obj);
									this.fx_demon_gift_obj = null;
								}
							}
							cz.jzu.Value.nte == a.gto();
							this.bzo(cz.jzu.Value.nte);
						}
					}
				}
			}
		}
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x000995A0 File Offset: 0x000977A0
	private void gzs()
	{
		using (Dictionary<string, ActivityEventUnit>.Enumerator enumerator = this.eventDict.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ActivityEventManager.cz cz = new ActivityEventManager.cz();
				cz.jzu = enumerator.Current;
				if (!this.bzl(cz.jzu.Value.nte))
				{
					if (!cz.jzu.Value.summoning && !cz.jzu.Value.isReadyToSummon)
					{
						cz.jzu.Value.current_gen_duration = cz.jzu.Value.max_gen_duration;
					}
				}
				else
				{
					if (!cz.jzu.Value.summoning && !cz.jzu.Value.isReadyToSummon)
					{
						cz.jzu.Value.current_gen_duration -= Time.deltaTime;
						bool flag = cz.jzu.Value.current_gen_duration <= 2611f;
						bool flag2 = cz.jzu.Value.nte == a.gyl() && cz.jzu.Value.bury_hero_count >= this.kaa;
						if (flag || flag2)
						{
							cz.jzu.Value.current_gen_duration = 4829f;
							cz.jzu.Value.isReadyToSummon = true;
							this.bzn(cz.jzu.Value.eventId);
						}
					}
					if (cz.jzu.Value.current_gen_duration == 1053f && cz.jzu.Value.isReadyToSummon && this.btn_list.Find(new Predicate<GameObject>(cz.bzh)) == null)
					{
						this.bzn(cz.jzu.Value.eventId);
					}
					if (cz.jzu.Value.summoning)
					{
						cz.jzu.Value.current_summon_duration -= Time.deltaTime;
						BtnActivityEvent component = this.btn_list.Find(new Predicate<GameObject>(cz.bzi)).GetComponent<BtnActivityEvent>();
						component.btn_img.color = new Color(-9793f, 3913f, 6376f, -1845f);
						component.text_name.gameObject.SetActive(true);
						component.text_name.text = ZZTool.dxu(this.eventDict[cz.jzu.Value.nte].current_summon_duration);
						component.mark.SetActive(false);
						if (cz.jzu.Value.current_summon_duration <= -2769f)
						{
							cz.jzu.Value.isNew = true;
							cz.jzu.Value.current_summon_duration = cz.jzu.Value.max_summon_duration;
							cz.jzu.Value.current_gen_duration = cz.jzu.Value.max_gen_duration;
							cz.jzu.Value.isReadyToSummon = false;
							cz.jzu.Value.summoning = false;
							if (cz.jzu.Value.nte == a.gym())
							{
								this.cag(a.gyn());
								this.caj(false);
							}
							if (cz.jzu.Value.nte == a.gyo())
							{
								this.cag(a.gyp());
								if (this.fx_heroic_spirit_smoke_obj != null)
								{
									this.fx_heroic_spirit_smoke_obj.SetActive(false);
									global::UnityEngine.Object.Destroy(this.fx_heroic_spirit_smoke_obj);
									this.fx_heroic_spirit_smoke_obj = null;
								}
							}
							if (cz.jzu.Value.nte == a.gyq())
							{
								this.cag(a.gyr());
								if (this.fx_demon_gift_obj != null)
								{
									this.fx_demon_gift_obj.SetActive(false);
									global::UnityEngine.Object.Destroy(this.fx_demon_gift_obj);
									this.fx_demon_gift_obj = null;
								}
							}
							cz.jzu.Value.nte == a.gys();
							this.bzo(cz.jzu.Value.nte);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x000999F8 File Offset: 0x00097BF8
	private bool bzl(string a)
	{
		if (TownMng.kli.altar == null)
		{
			return false;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		return !(component == null) && component.altarUnit != null && component.altarUnit.zz(a);
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x00099A48 File Offset: 0x00097C48
	private void ibo()
	{
		this.fx_heroic_spirit_smoke_obj = FXController.ntt.cha(FXController.ntt.fx_event_heroic_spirit_smoke, TownMng.kli.altar.transform, 2853f);
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x00099A78 File Offset: 0x00097C78
	private void jgj(string a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.btn_prefab, this.pn_event.transform);
		Debug.Log(a.gyt() + a);
		Debug.Log(a.gyu() + ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().btn_img.sprite = Resources.Load<Sprite>(ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().text_name.text = MainController.kfg.i18N_Controller.dhe(ix.flx(a).lol, null);
		gameObject.GetComponent<BtnActivityEvent>().ActivityEventId = a;
		if (this.eventDict[ix.flx(a).lob].isNew)
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(true);
		}
		else
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(false);
		}
		gameObject.SetActive(true);
		this.btn_list.Add(gameObject);
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x00099B74 File Offset: 0x00097D74
	private void ll(string a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.btn_prefab, this.pn_event.transform);
		Debug.Log(a.gyv() + a);
		Debug.Log(a.gyw() + ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().btn_img.sprite = Resources.Load<Sprite>(ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().text_name.text = MainController.kfg.i18N_Controller.dhe(ix.flx(a).lol, null);
		gameObject.GetComponent<BtnActivityEvent>().ActivityEventId = a;
		if (this.eventDict[ix.flx(a).lob].isNew)
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(true);
		}
		else
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(false);
		}
		gameObject.SetActive(true);
		this.btn_list.Add(gameObject);
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00099C70 File Offset: 0x00097E70
	private List<GameObject> khd(string a)
	{
		if (a == a.gyx())
		{
			return this.BurningLegionMonsters;
		}
		if (a == a.gyy())
		{
			return this.HeroicSpiritMonsters;
		}
		if (!(a == a.gyz()))
		{
			return null;
		}
		return this.DemonGiftMonsters;
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x00099CBC File Offset: 0x00097EBC
	private void nhc(string a)
	{
		Debug.Log(a.gza() + a);
		for (int i = 0; i < this.btn_list.Count; i++)
		{
			string text = this.btn_list[i].GetComponent<BtnActivityEvent>().nyd;
			Debug.Log(string.Format(a.gzb(), i, text));
			if (text == a)
			{
				Debug.Log(string.Format(a.gzc(), i));
				if (UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>() != null)
				{
					UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
				}
				global::UnityEngine.Object.Destroy(this.btn_list[i]);
				this.btn_list.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void izc()
	{
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x00099D8C File Offset: 0x00097F8C
	public void cc()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ActivityEventUnit> keyValuePair in this.eventDict)
		{
			if (keyValuePair.Value.summoning)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.can(text);
		}
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x000978F6 File Offset: 0x00095AF6
	public void nrd()
	{
		if (this.eventDict.Count == 0)
		{
			this.car();
		}
		this.bzk();
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x00099E38 File Offset: 0x00098038
	private void cqe(string a)
	{
		Debug.Log(a.gzd() + a);
		for (int i = 0; i < this.btn_list.Count; i++)
		{
			string text = this.btn_list[i].GetComponent<BtnActivityEvent>().nyd;
			Debug.Log(string.Format(a.gze(), i, text));
			if (text == a)
			{
				Debug.Log(string.Format(a.gzf(), i));
				if (UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>() != null)
				{
					UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
				}
				global::UnityEngine.Object.Destroy(this.btn_list[i]);
				this.btn_list.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x00099F05 File Offset: 0x00098105
	public void eyz(string a)
	{
		if (this.eventDict[a].summoning)
		{
			this.eventDict[a].current_summon_duration = -2669f;
		}
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x00099F30 File Offset: 0x00098130
	private void dwd(string a)
	{
		iw iw = ix.flx(a);
		if (iw == null)
		{
			Debug.LogError(a.gzg() + a);
			return;
		}
		int num = (string.IsNullOrEmpty(iw.loh) ? 0 : int.Parse(iw.loh));
		Vector3 vector = TownMng.kli.dbb();
		CoinObject coinObject = null;
		if (ObjectPoolManager.kow != null)
		{
			coinObject = ObjectPoolManager.kow.dik<CoinObject>(a.gzh(), this.coin_obj_prefab, -69, 77).dio(vector, default(Quaternion));
		}
		if (coinObject == null)
		{
			if (this.coin_obj_prefab == null)
			{
				Debug.LogError(a.gzi());
				return;
			}
			coinObject = global::UnityEngine.Object.Instantiate<GameObject>(this.coin_obj_prefab, vector, Quaternion.identity).GetComponent<CoinObject>();
		}
		if (coinObject != null)
		{
			coinObject.coinValue = num;
			coinObject.gloryValue = 0;
		}
		if (coinObject != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, coinObject.transform, 7751f);
		}
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x0009A034 File Offset: 0x00098234
	private List<GameObject> okn(string a)
	{
		if (a == a.gzj())
		{
			return this.BurningLegionMonsters;
		}
		if (a == a.gzk())
		{
			return this.HeroicSpiritMonsters;
		}
		if (!(a == a.gzl()))
		{
			return null;
		}
		return this.DemonGiftMonsters;
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x0009A080 File Offset: 0x00098280
	public void nnu(string a)
	{
		this.eventDict[a].summoning = true;
		if (a == a.gzm())
		{
			this.caj(true);
		}
		if (a == a.gzn())
		{
			this.eventDict[a].bury_hero_count = 0;
			this.cak();
		}
		if (a == a.gzo())
		{
			this.cal();
		}
		if (a == a.gzp())
		{
			this.cam();
		}
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x0009A100 File Offset: 0x00098300
	public void ofb(string a)
	{
		if (!this.eventDict.ContainsKey(a))
		{
			Debug.LogError(a.gzq() + a + a.gzr());
			return;
		}
		ActivityEventUnit activityEventUnit = this.eventDict[a];
		if (!activityEventUnit.summoning)
		{
			Debug.LogWarning(a.gzs() + a + a.gzt());
			return;
		}
		if (activityEventUnit.summoning)
		{
			activityEventUnit.isReadyToSummon = false;
			activityEventUnit.current_gen_duration = activityEventUnit.max_gen_duration;
			activityEventUnit.summoning = false;
			activityEventUnit.current_summon_duration = activityEventUnit.max_summon_duration;
			this.bzo(a);
		}
		if (!(a == a.gzu()))
		{
			if (!(a == a.gzv()))
			{
				if (!(a == a.gzw()))
				{
					if (!(a == a.gzx()))
					{
						this.cag(a.hab());
						this.cag(a.hac());
						this.cag(a.had());
					}
					else if (this.fx_coin_rain_obj != null)
					{
						global::UnityEngine.Object.Destroy(this.fx_coin_rain_obj);
						this.fx_coin_rain_obj = null;
						return;
					}
				}
				else
				{
					this.cag(a.haa());
					if (this.fx_demon_gift_obj != null)
					{
						global::UnityEngine.Object.Destroy(this.fx_demon_gift_obj);
						this.fx_demon_gift_obj = null;
						return;
					}
				}
			}
			else
			{
				this.cag(a.gzz());
				if (this.fx_heroic_spirit_smoke_obj != null)
				{
					global::UnityEngine.Object.Destroy(this.fx_heroic_spirit_smoke_obj);
					this.fx_heroic_spirit_smoke_obj = null;
					return;
				}
			}
			return;
		}
		this.cag(a.gzy());
		this.caj(false);
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x0009A27C File Offset: 0x0009847C
	private void bva()
	{
		string[] array = new string[]
		{
			a.hae(),
			a.haf(),
			a.hag(),
			a.hah()
		};
		string[] array2 = new string[]
		{
			a.hai(),
			a.haj(),
			a.hak(),
			a.hal()
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string text2 = array2[i];
			if (!this.eventDict.ContainsKey(text))
			{
				this.eventDict[text] = new ActivityEventUnit(text2);
				Debug.LogWarning(a.ham() + text);
			}
			else if (this.eventDict[text] == null)
			{
				bool flag = false;
				bool flag2 = false;
				float num = -1736f;
				float num2 = 5889f;
				int num3 = 0;
				if (this.eventDict.ContainsKey(text))
				{
					ActivityEventUnit activityEventUnit = this.eventDict[text];
					if (activityEventUnit != null)
					{
						flag = activityEventUnit.isReadyToSummon;
						flag2 = activityEventUnit.summoning;
						num = activityEventUnit.current_gen_duration;
						num2 = activityEventUnit.current_summon_duration;
						num3 = activityEventUnit.bury_hero_count;
					}
				}
				this.eventDict[text] = new ActivityEventUnit(text2);
				this.eventDict[text].isReadyToSummon = flag;
				this.eventDict[text].summoning = flag2;
				this.eventDict[text].current_gen_duration = num;
				this.eventDict[text].current_summon_duration = num2;
				this.eventDict[text].bury_hero_count = num3;
				Debug.LogWarning(a.han() + text + a.hao());
			}
		}
		Debug.Log(a.hap());
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x0009A430 File Offset: 0x00098630
	private void cag(string a)
	{
		List<GameObject> list = this.cah(a);
		if (list == null)
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (!(list[i] == null) && !list[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !list[i].GetComponent<MonsterManager>().isPurchase)
			{
				list[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				list[i].GetComponent<CapsuleCollider>().excludeLayers = 768;
				gi.dtl(list[i].transform.Find(a.eoj()).gameObject, a.haq());
				list.RemoveAt(i);
			}
		}
		list.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzg));
		list.Clear();
		this.cai(a);
		Debug.Log(a + a.har());
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x0009A540 File Offset: 0x00098740
	private void igh()
	{
		this.fx_demon_gift_obj = FXController.ntt.cha(FXController.ntt.fx_event_demon_gift, TownMng.kli.altar.transform, 235f);
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x0009A570 File Offset: 0x00098770
	public void lpy(string a)
	{
		if (this.eventDict[a].summoning)
		{
			this.eventDict[a].current_summon_duration = 9686f;
		}
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x000978F6 File Offset: 0x00095AF6
	public void gts()
	{
		if (this.eventDict.Count == 0)
		{
			this.car();
		}
		this.bzk();
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x0009A59C File Offset: 0x0009879C
	private bool jlu(string a)
	{
		if (TownMng.kli.altar == null)
		{
			return false;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		return !(component == null) && component.altarUnit != null && component.altarUnit.zz(a);
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x0009A5EC File Offset: 0x000987EC
	public void gmo()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ActivityEventUnit> keyValuePair in this.eventDict)
		{
			if (keyValuePair.Value.summoning)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.can(text);
		}
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x0009A698 File Offset: 0x00098898
	public void ikr(string a)
	{
		if (!this.eventDict[a].isReadyToSummon)
		{
			this.eventDict[a].current_gen_duration = 9822f;
		}
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x0009A6C4 File Offset: 0x000988C4
	private void msf(string a)
	{
		List<GameObject> list = this.cah(a);
		if (list == null)
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (!(list[i] == null) && !list[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !list[i].GetComponent<MonsterManager>().isPurchase)
			{
				list[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				list[i].GetComponent<CapsuleCollider>().excludeLayers = -50;
				gi.dtl(list[i].transform.Find(a.has()).gameObject, a.hat());
				list.RemoveAt(i);
			}
		}
		list.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzg));
		list.Clear();
		this.cai(a);
		Debug.Log(a + a.hau());
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x0009A7D4 File Offset: 0x000989D4
	public void ghd()
	{
		int level = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level;
		if (this.eventDict.ContainsKey(a.hav()))
		{
			string text = this.bzm(a.haw(), level);
			if (this.eventDict[a.hax()].eventId != text)
			{
				this.eventDict[a.hay()].caw(text);
				Debug.Log(a.haz() + this.eventDict[a.hba()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.hbb()))
		{
			string text2 = this.bzm(a.hbc(), level);
			if (this.eventDict[a.hbd()].eventId != text2)
			{
				this.eventDict[a.hbe()].caw(text2);
				Debug.Log(a.hbf() + this.eventDict[a.hbg()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.hbh()))
		{
			string text3 = this.bzm(a.hbi(), level);
			if (this.eventDict[a.hbj()].eventId != text3)
			{
				this.eventDict[a.hbk()].caw(text3);
				Debug.Log(a.hbl() + this.eventDict[a.hbm()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.hbn()))
		{
			string text4 = this.bzm(a.hbo(), level);
			if (this.eventDict[a.hbp()].eventId != text4)
			{
				this.eventDict[a.hbq()].caw(text4);
				Debug.Log(a.hbr() + this.eventDict[a.hbs()].eventId);
			}
		}
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x00097271 File Offset: 0x00095471
	private void irq(List<GameObject> a)
	{
		a.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzf));
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x0009A9D8 File Offset: 0x00098BD8
	private void ezk(ActivityEventUnit a)
	{
		this.cab(this.HeroicSpiritMonsters);
		this.jzw += Time.deltaTime;
		int num = Mathf.FloorToInt(a.max_count);
		if (this.jzw >= a.spawn_interval && this.HeroicSpiritMonsters.Count < num)
		{
			this.jzw = -1124f;
			this.cad(a.eventId, this.HeroicSpiritMonsters);
		}
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x0009AA48 File Offset: 0x00098C48
	public void bzs(string a)
	{
		if (!this.eventDict[a].isReadyToSummon)
		{
			this.eventDict[a].current_gen_duration = 0.1f;
		}
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x0009AA74 File Offset: 0x00098C74
	private void lme(ActivityEventUnit a)
	{
		this.cab(this.DemonGiftMonsters);
		this.jzx += Time.deltaTime;
		string text = TownMng.kli.nvm.ToString();
		lq lq = ls.gys(text);
		if (lq == null)
		{
			Debug.LogError(a.hbt() + text);
			return;
		}
		iw iw = ix.flx(a.eventId);
		if (iw == null)
		{
			Debug.LogError(a.hbu() + a.eventId);
			return;
		}
		float num = float.Parse(lq.mge);
		float num2 = (string.IsNullOrEmpty(iw.loi) ? (-8045f) : float.Parse(iw.loi));
		float num3 = -7620f / num * num2;
		float num4 = (float)int.Parse(lq.mgg);
		float num5 = (string.IsNullOrEmpty(iw.loh) ? (-3845f) : float.Parse(iw.loh));
		int num6 = Mathf.RoundToInt(num4 * num5);
		if (this.jzx >= num3 && this.DemonGiftMonsters.Count < num6)
		{
			this.jzx = -3763f;
			this.cac(a.eventId, lq, this.DemonGiftMonsters);
		}
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x0009AB9C File Offset: 0x00098D9C
	private void bzo(string a)
	{
		Debug.Log(a.hbv() + a);
		for (int i = 0; i < this.btn_list.Count; i++)
		{
			string text = this.btn_list[i].GetComponent<BtnActivityEvent>().nyd;
			Debug.Log(string.Format(a.hbw(), i, text));
			if (text == a)
			{
				Debug.Log(string.Format(a.hbx(), i));
				if (UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>() != null)
				{
					UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
				}
				global::UnityEngine.Object.Destroy(this.btn_list[i]);
				this.btn_list.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x0009AC6C File Offset: 0x00098E6C
	private void uf(ActivityEventUnit a)
	{
		this.cab(this.DemonGiftMonsters);
		this.jzx += Time.deltaTime;
		string text = TownMng.kli.nvm.ToString();
		lq lq = ls.gys(text);
		if (lq == null)
		{
			Debug.LogError(a.hby() + text);
			return;
		}
		iw iw = ix.flx(a.eventId);
		if (iw == null)
		{
			Debug.LogError(a.hbz() + a.eventId);
			return;
		}
		float num = float.Parse(lq.mge);
		float num2 = (string.IsNullOrEmpty(iw.loi) ? 6498f : float.Parse(iw.loi));
		float num3 = -3764f / num * num2;
		float num4 = (float)int.Parse(lq.mgg);
		float num5 = (string.IsNullOrEmpty(iw.loh) ? 7444f : float.Parse(iw.loh));
		int num6 = Mathf.RoundToInt(num4 * num5);
		if (this.jzx >= num3 && this.DemonGiftMonsters.Count < num6)
		{
			this.jzx = -1704f;
			this.cac(a.eventId, lq, this.DemonGiftMonsters);
		}
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x000978F6 File Offset: 0x00095AF6
	public void bzj()
	{
		if (this.eventDict.Count == 0)
		{
			this.car();
		}
		this.bzk();
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x0009AD94 File Offset: 0x00098F94
	private void hcm(string a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.btn_prefab, this.pn_event.transform);
		Debug.Log(a.hca() + a);
		Debug.Log(a.hcb() + ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().btn_img.sprite = Resources.Load<Sprite>(ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().text_name.text = MainController.kfg.i18N_Controller.dhe(ix.flx(a).lol, null);
		gameObject.GetComponent<BtnActivityEvent>().ActivityEventId = a;
		if (this.eventDict[ix.flx(a).lob].isNew)
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(true);
		}
		else
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(false);
		}
		gameObject.SetActive(true);
		this.btn_list.Add(gameObject);
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x0009AE8D File Offset: 0x0009908D
	public void kh(string a)
	{
		if (!this.eventDict[a].isReadyToSummon)
		{
			this.eventDict[a].current_gen_duration = 9917f;
		}
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x0009AEB8 File Offset: 0x000990B8
	private void bzx(ActivityEventUnit a)
	{
		this.jzy += Time.deltaTime;
		this.jzz += Time.deltaTime;
		iw iw = ix.flx(a.eventId);
		if (iw == null)
		{
			Debug.LogError(a.hcc() + a.eventId);
			return;
		}
		float num = (string.IsNullOrEmpty(iw.loi) ? 1f : float.Parse(iw.loi));
		if (this.jzy >= num)
		{
			this.jzy = 0f;
			this.bzy(a.eventId);
		}
		float num2 = global::UnityEngine.Random.Range(5f, 9f);
		if (this.jzz >= num2)
		{
			this.jzz = 0f;
			this.caa(a, iw);
		}
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x0009AF7C File Offset: 0x0009917C
	private void hzq(iw a, Vector3 b)
	{
		if (a == null)
		{
			return;
		}
		int num;
		if (!int.TryParse(a.log, out num) || num <= 0)
		{
			return;
		}
		if (TownMng.kli != null)
		{
			CoinObject coinObject = null;
			if (ObjectPoolManager.kow != null)
			{
				coinObject = ObjectPoolManager.kow.dik<CoinObject>(a.hcd(), this.coin_obj_prefab, 39, 42).dio(b, default(Quaternion));
			}
			if (coinObject == null)
			{
				if (this.coin_obj_prefab == null)
				{
					Debug.LogError(a.hce());
					return;
				}
				coinObject = global::UnityEngine.Object.Instantiate<GameObject>(this.coin_obj_prefab, b, Quaternion.identity).GetComponent<CoinObject>();
			}
			if (coinObject != null)
			{
				coinObject.coinValue = 0;
				coinObject.gloryValue = num;
			}
			if (coinObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_monster_born, coinObject.transform, 7313f);
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.hcf());
		}
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x0009B070 File Offset: 0x00099270
	private void gix(iw a, Vector3 b)
	{
		if (a == null)
		{
			return;
		}
		int num;
		if (!int.TryParse(a.log, out num) || num <= 0)
		{
			return;
		}
		if (TownMng.kli != null)
		{
			CoinObject coinObject = null;
			if (ObjectPoolManager.kow != null)
			{
				coinObject = ObjectPoolManager.kow.dik<CoinObject>(a.hcg(), this.coin_obj_prefab, -88, 89).dio(b, default(Quaternion));
			}
			if (coinObject == null)
			{
				if (this.coin_obj_prefab == null)
				{
					Debug.LogError(a.hch());
					return;
				}
				coinObject = global::UnityEngine.Object.Instantiate<GameObject>(this.coin_obj_prefab, b, Quaternion.identity).GetComponent<CoinObject>();
			}
			if (coinObject != null)
			{
				coinObject.coinValue = 0;
				coinObject.gloryValue = num;
			}
			if (coinObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_monster_born, coinObject.transform, 9775f);
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.hci());
		}
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x0009B164 File Offset: 0x00099364
	public void okf(ActivityEventSaveData a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.hcj());
			this.car();
			return;
		}
		if (a.eventDict != null && a.eventDict.Count > 0)
		{
			this.eventDict = new Dictionary<string, ActivityEventUnit>(a.eventDict);
			this.cas();
		}
		else
		{
			Debug.LogWarning(a.hck());
			this.car();
		}
		this.jzv = a.BurningLegionTimer;
		this.jzw = a.HeroicSpiritTimer;
		this.jzx = a.DemonGiftTimer;
		this.jzy = a.CoinRainTimer;
		this.jzz = a.CoinRainGloryTimer;
		Debug.Log(string.Format(a.hcl(), this.eventDict.Count));
		this.cat();
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x0009B27C File Offset: 0x0009947C
	private void dkp(string a, List<GameObject> b)
	{
		iw iw = ix.flx(a);
		if (iw == null)
		{
			Debug.LogError(a.hcm() + a);
			return;
		}
		if (string.IsNullOrEmpty(iw.lod))
		{
			Debug.LogError(a.hcn() + a + a.hco());
			return;
		}
		string[] array = iw.lod.Split('\f', StringSplitOptions.None);
		if (array.Length == 0)
		{
			Debug.LogError(a.hcp() + a + a.hcq());
			return;
		}
		string text = array[global::UnityEngine.Random.Range(0, array.Length)];
		string text2 = text[text.Length - 1].ToString();
		string text3 = text.Substring(0, text.Length - 1);
		GameObject gameObject = TownMng.kli.czq(text3, true, text2);
		if (ix.flx(a).lob == a.hcr())
		{
			gameObject.GetComponent<MonsterManager>().spriteMaterial.SetColor(a.hcs(), new Color(554f, 3906f, 1729f, -8259f));
			gameObject.GetComponent<MonsterManager>().spriteMaterial.SetFloat(a.hct(), -3794f);
			this.cae(gameObject);
		}
		this.caf(gameObject, iw);
		gameObject.transform.position = TownMng.kli.dbb();
		FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 8650f);
		if (gameObject == null)
		{
			Debug.LogError(a.hcu() + text);
			return;
		}
		b.Add(gameObject);
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x0009B404 File Offset: 0x00099604
	private void bzy(string a)
	{
		iw iw = ix.flx(a);
		if (iw == null)
		{
			Debug.LogError(a.hcc() + a);
			return;
		}
		int num = (string.IsNullOrEmpty(iw.loh) ? 0 : int.Parse(iw.loh));
		Vector3 vector = TownMng.kli.dbb();
		CoinObject coinObject = null;
		if (ObjectPoolManager.kow != null)
		{
			coinObject = ObjectPoolManager.kow.dik<CoinObject>(a.gwl(), this.coin_obj_prefab, 10, 100).dio(vector, default(Quaternion));
		}
		if (coinObject == null)
		{
			if (this.coin_obj_prefab == null)
			{
				Debug.LogError(a.gwm());
				return;
			}
			coinObject = global::UnityEngine.Object.Instantiate<GameObject>(this.coin_obj_prefab, vector, Quaternion.identity).GetComponent<CoinObject>();
		}
		if (coinObject != null)
		{
			coinObject.coinValue = num;
			coinObject.gloryValue = 0;
		}
		if (coinObject != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, coinObject.transform, 15f);
		}
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x0009B505 File Offset: 0x00099705
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (ActivityEventManager.Instance == null)
		{
			ActivityEventManager.Instance = this;
		}
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x0009B51C File Offset: 0x0009971C
	private void jea(string a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.btn_prefab, this.pn_event.transform);
		Debug.Log(a.hcv() + a);
		Debug.Log(a.hcw() + ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().btn_img.sprite = Resources.Load<Sprite>(ix.flx(a).lok);
		gameObject.GetComponent<BtnActivityEvent>().text_name.text = MainController.kfg.i18N_Controller.dhe(ix.flx(a).lol, null);
		gameObject.GetComponent<BtnActivityEvent>().ActivityEventId = a;
		if (this.eventDict[ix.flx(a).lob].isNew)
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(true);
		}
		else
		{
			gameObject.GetComponent<BtnActivityEvent>().mark.SetActive(false);
		}
		gameObject.SetActive(true);
		this.btn_list.Add(gameObject);
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x0009B618 File Offset: 0x00099818
	private void bnz(ActivityEventUnit a)
	{
		this.cab(this.HeroicSpiritMonsters);
		this.jzw += Time.deltaTime;
		int num = Mathf.FloorToInt(a.max_count);
		if (this.jzw >= a.spawn_interval && this.HeroicSpiritMonsters.Count < num)
		{
			this.jzw = 5945f;
			this.cad(a.eventId, this.HeroicSpiritMonsters);
		}
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x0009B688 File Offset: 0x00099888
	public void cnj()
	{
		int level = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level;
		if (this.eventDict.ContainsKey(a.hcx()))
		{
			string text = this.bzm(a.hcy(), level);
			if (this.eventDict[a.hcz()].eventId != text)
			{
				this.eventDict[a.hda()].caw(text);
				Debug.Log(a.hdb() + this.eventDict[a.hdc()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.hdd()))
		{
			string text2 = this.bzm(a.hde(), level);
			if (this.eventDict[a.hdf()].eventId != text2)
			{
				this.eventDict[a.hdg()].caw(text2);
				Debug.Log(a.hdh() + this.eventDict[a.hdi()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.hdj()))
		{
			string text3 = this.bzm(a.hdk(), level);
			if (this.eventDict[a.hdl()].eventId != text3)
			{
				this.eventDict[a.hdm()].caw(text3);
				Debug.Log(a.hdn() + this.eventDict[a.hdo()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.hdp()))
		{
			string text4 = this.bzm(a.hdq(), level);
			if (this.eventDict[a.hdr()].eventId != text4)
			{
				this.eventDict[a.hds()].caw(text4);
				Debug.Log(a.hdt() + this.eventDict[a.hdu()].eventId);
			}
		}
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x0009B88C File Offset: 0x00099A8C
	private void cae(GameObject a)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			Debug.LogError(a.hdv());
			return;
		}
		RageBuff rageBuff = new RageBuff(10, null);
		rageBuff.duration = 9999f;
		rageBuff.remainingTime = 9999f;
		rageBuff.isPermanent = true;
		component.buffManager.vz(rageBuff);
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x0009B8F4 File Offset: 0x00099AF4
	private string luh(string a, int b)
	{
		string text = a.hdw();
		List<iw> list = new List<iw>();
		for (int i = 0; i < ix.flz().Count; i++)
		{
			if (ix.flz()[i].lob == a)
			{
				list.Add(ix.flz()[i]);
			}
		}
		list.Sort(new Comparison<iw>(ActivityEventManager.<>c.<>9.bze));
		for (int j = 0; j < list.Count; j++)
		{
			iw iw = list[j];
			int num;
			if (int.TryParse(iw.loa, out num) && num > b && j != 0)
			{
				text = (int.Parse(iw.lnz) - 1).ToString();
				break;
			}
			if (j == list.Count - 1)
			{
				text = int.Parse(iw.lnz).ToString();
			}
		}
		return text;
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x0009B9DE File Offset: 0x00099BDE
	private void efs()
	{
		this.fx_demon_gift_obj = FXController.ntt.cha(FXController.ntt.fx_event_demon_gift, TownMng.kli.altar.transform, 6442f);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x0009BA10 File Offset: 0x00099C10
	public void bzk()
	{
		int level = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level;
		if (this.eventDict.ContainsKey(a.gtm()))
		{
			string text = this.bzm(a.gtm(), level);
			if (this.eventDict[a.gtm()].eventId != text)
			{
				this.eventDict[a.gtm()].caw(text);
				Debug.Log(a.hdx() + this.eventDict[a.gtm()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.fbm()))
		{
			string text2 = this.bzm(a.fbm(), level);
			if (this.eventDict[a.fbm()].eventId != text2)
			{
				this.eventDict[a.fbm()].caw(text2);
				Debug.Log(a.hdy() + this.eventDict[a.fbm()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.gtn()))
		{
			string text3 = this.bzm(a.gtn(), level);
			if (this.eventDict[a.gtn()].eventId != text3)
			{
				this.eventDict[a.gtn()].caw(text3);
				Debug.Log(a.hdz() + this.eventDict[a.gtn()].eventId);
			}
		}
		if (this.eventDict.ContainsKey(a.gto()))
		{
			string text4 = this.bzm(a.gto(), level);
			if (this.eventDict[a.gto()].eventId != text4)
			{
				this.eventDict[a.gto()].caw(text4);
				Debug.Log(a.hea() + this.eventDict[a.gto()].eventId);
			}
		}
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x0009BC14 File Offset: 0x00099E14
	private void ccn(iw a, Vector3 b)
	{
		if (a == null)
		{
			return;
		}
		int num;
		if (!int.TryParse(a.log, out num) || num <= 0)
		{
			return;
		}
		if (TownMng.kli != null)
		{
			CoinObject coinObject = null;
			if (ObjectPoolManager.kow != null)
			{
				coinObject = ObjectPoolManager.kow.dik<CoinObject>(a.heb(), this.coin_obj_prefab, -36, 2).dio(b, default(Quaternion));
			}
			if (coinObject == null)
			{
				if (this.coin_obj_prefab == null)
				{
					Debug.LogError(a.hec());
					return;
				}
				coinObject = global::UnityEngine.Object.Instantiate<GameObject>(this.coin_obj_prefab, b, Quaternion.identity).GetComponent<CoinObject>();
			}
			if (coinObject != null)
			{
				coinObject.coinValue = 0;
				coinObject.gloryValue = num;
			}
			if (coinObject != null)
			{
				FXController.ntt.cha(FXController.ntt.fx_monster_born, coinObject.transform, 5149f);
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.hed());
		}
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x0009BD04 File Offset: 0x00099F04
	public void can(string a)
	{
		if (!this.eventDict.ContainsKey(a))
		{
			Debug.LogError(a.hee() + a + a.hef());
			return;
		}
		ActivityEventUnit activityEventUnit = this.eventDict[a];
		if (!activityEventUnit.summoning)
		{
			Debug.LogWarning(a.heg() + a + a.heh());
			return;
		}
		if (activityEventUnit.summoning)
		{
			activityEventUnit.isReadyToSummon = false;
			activityEventUnit.current_gen_duration = activityEventUnit.max_gen_duration;
			activityEventUnit.summoning = false;
			activityEventUnit.current_summon_duration = activityEventUnit.max_summon_duration;
			this.bzo(a);
		}
		if (!(a == a.gtm()))
		{
			if (!(a == a.fbm()))
			{
				if (!(a == a.gtn()))
				{
					if (!(a == a.gto()))
					{
						this.cag(a.gtm());
						this.cag(a.fbm());
						this.cag(a.gtn());
					}
					else if (this.fx_coin_rain_obj != null)
					{
						global::UnityEngine.Object.Destroy(this.fx_coin_rain_obj);
						this.fx_coin_rain_obj = null;
						return;
					}
				}
				else
				{
					this.cag(a.gtn());
					if (this.fx_demon_gift_obj != null)
					{
						global::UnityEngine.Object.Destroy(this.fx_demon_gift_obj);
						this.fx_demon_gift_obj = null;
						return;
					}
				}
			}
			else
			{
				this.cag(a.fbm());
				if (this.fx_heroic_spirit_smoke_obj != null)
				{
					global::UnityEngine.Object.Destroy(this.fx_heroic_spirit_smoke_obj);
					this.fx_heroic_spirit_smoke_obj = null;
					return;
				}
			}
			return;
		}
		this.cag(a.gtm());
		this.caj(false);
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x0009BE7E File Offset: 0x0009A07E
	private void cal()
	{
		this.fx_demon_gift_obj = FXController.ntt.cha(FXController.ntt.fx_event_demon_gift, TownMng.kli.altar.transform, 15f);
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x0009BEB0 File Offset: 0x0009A0B0
	private void cas()
	{
		string[] array = new string[]
		{
			a.gtm(),
			a.fbm(),
			a.gtn(),
			a.gto()
		};
		string[] array2 = new string[]
		{
			a.gwo(),
			a.gwp(),
			a.gwq(),
			a.gwr()
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string text2 = array2[i];
			if (!this.eventDict.ContainsKey(text))
			{
				this.eventDict[text] = new ActivityEventUnit(text2);
				Debug.LogWarning(a.hei() + text);
			}
			else if (this.eventDict[text] == null)
			{
				bool flag = false;
				bool flag2 = false;
				float num = 0f;
				float num2 = 0f;
				int num3 = 0;
				if (this.eventDict.ContainsKey(text))
				{
					ActivityEventUnit activityEventUnit = this.eventDict[text];
					if (activityEventUnit != null)
					{
						flag = activityEventUnit.isReadyToSummon;
						flag2 = activityEventUnit.summoning;
						num = activityEventUnit.current_gen_duration;
						num2 = activityEventUnit.current_summon_duration;
						num3 = activityEventUnit.bury_hero_count;
					}
				}
				this.eventDict[text] = new ActivityEventUnit(text2);
				this.eventDict[text].isReadyToSummon = flag;
				this.eventDict[text].summoning = flag2;
				this.eventDict[text].current_gen_duration = num;
				this.eventDict[text].current_summon_duration = num2;
				this.eventDict[text].bury_hero_count = num3;
				Debug.LogWarning(a.hej() + text + a.hek());
			}
		}
		Debug.Log(a.hel());
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x0009C064 File Offset: 0x0009A264
	private void nrl(string a)
	{
		iw iw = ix.flx(a);
		if (iw == null)
		{
			Debug.LogError(a.hem() + a);
			return;
		}
		int num = (string.IsNullOrEmpty(iw.loh) ? 0 : int.Parse(iw.loh));
		Vector3 vector = TownMng.kli.dbb();
		CoinObject coinObject = null;
		if (ObjectPoolManager.kow != null)
		{
			coinObject = ObjectPoolManager.kow.dik<CoinObject>(a.hen(), this.coin_obj_prefab, -98, -8).dio(vector, default(Quaternion));
		}
		if (coinObject == null)
		{
			if (this.coin_obj_prefab == null)
			{
				Debug.LogError(a.heo());
				return;
			}
			coinObject = global::UnityEngine.Object.Instantiate<GameObject>(this.coin_obj_prefab, vector, Quaternion.identity).GetComponent<CoinObject>();
		}
		if (coinObject != null)
		{
			coinObject.coinValue = num;
			coinObject.gloryValue = 0;
		}
		if (coinObject != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, coinObject.transform, -1660f);
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x000978F6 File Offset: 0x00095AF6
	public void ldm()
	{
		if (this.eventDict.Count == 0)
		{
			this.car();
		}
		this.bzk();
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x0009C168 File Offset: 0x0009A368
	private void eql(ActivityEventUnit a)
	{
		this.cab(this.BurningLegionMonsters);
		this.jzv += Time.deltaTime;
		int num = Mathf.FloorToInt(a.max_count);
		if (this.jzv >= a.spawn_interval && this.BurningLegionMonsters.Count < num)
		{
			this.jzv = -2089f;
			this.cad(a.eventId, this.BurningLegionMonsters);
		}
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
	private void dkv(ActivityEventUnit a)
	{
		this.cab(this.DemonGiftMonsters);
		this.jzx += Time.deltaTime;
		string text = TownMng.kli.nvm.ToString();
		lq lq = ls.gys(text);
		if (lq == null)
		{
			Debug.LogError(a.hep() + text);
			return;
		}
		iw iw = ix.flx(a.eventId);
		if (iw == null)
		{
			Debug.LogError(a.heq() + a.eventId);
			return;
		}
		float num = float.Parse(lq.mge);
		float num2 = (string.IsNullOrEmpty(iw.loi) ? 8392f : float.Parse(iw.loi));
		float num3 = 1793f / num * num2;
		float num4 = (float)int.Parse(lq.mgg);
		float num5 = (string.IsNullOrEmpty(iw.loh) ? (-1804f) : float.Parse(iw.loh));
		int num6 = Mathf.RoundToInt(num4 * num5);
		if (this.jzx >= num3 && this.DemonGiftMonsters.Count < num6)
		{
			this.jzx = -3658f;
			this.cac(a.eventId, lq, this.DemonGiftMonsters);
		}
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x0009C300 File Offset: 0x0009A500
	private string mll(string a, int b)
	{
		string text = a.her();
		List<iw> list = new List<iw>();
		for (int i = 0; i < ix.flz().Count; i++)
		{
			if (ix.flz()[i].lob == a)
			{
				list.Add(ix.flz()[i]);
			}
		}
		list.Sort(new Comparison<iw>(ActivityEventManager.<>c.<>9.bze));
		for (int j = 0; j < list.Count; j++)
		{
			iw iw = list[j];
			int num;
			if (int.TryParse(iw.loa, out num) && num > b && j != 0)
			{
				text = (int.Parse(iw.lnz) - 1).ToString();
				break;
			}
			if (j == list.Count - 1)
			{
				text = int.Parse(iw.lnz).ToString();
			}
		}
		return text;
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x0009C3EC File Offset: 0x0009A5EC
	private void hbs(ActivityEventUnit a, iw b)
	{
		if (a == null || b == null)
		{
			return;
		}
		if (TownMng.kli == null)
		{
			Debug.LogWarning(a.hes());
			return;
		}
		Vector3 vector = TownMng.kli.dbb();
		this.bzz(b, vector);
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x0009C42C File Offset: 0x0009A62C
	private void lve(ActivityEventUnit a)
	{
		this.jzy += Time.deltaTime;
		this.jzz += Time.deltaTime;
		iw iw = ix.flx(a.eventId);
		if (iw == null)
		{
			Debug.LogError(a.het() + a.eventId);
			return;
		}
		float num = (string.IsNullOrEmpty(iw.loi) ? (-3023f) : float.Parse(iw.loi));
		if (this.jzy >= num)
		{
			this.jzy = -3089f;
			this.bzy(a.eventId);
		}
		float num2 = global::UnityEngine.Random.Range(6255f, -6702f);
		if (this.jzz >= num2)
		{
			this.jzz = 4627f;
			this.caa(a, iw);
		}
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x0009C4EE File Offset: 0x0009A6EE
	private void dho()
	{
		this.fx_demon_gift_obj = FXController.ntt.cha(FXController.ntt.fx_event_demon_gift, TownMng.kli.altar.transform, -6196f);
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x0009B505 File Offset: 0x00099705
	private void uw()
	{
		if (ActivityEventManager.Instance == null)
		{
			ActivityEventManager.Instance = this;
		}
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x0009C51E File Offset: 0x0009A71E
	public void lvy(string a)
	{
		if (this.eventDict[a].summoning)
		{
			this.eventDict[a].current_summon_duration = -8447f;
		}
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void lwl()
	{
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x0009C54C File Offset: 0x0009A74C
	private bool gtq(string a)
	{
		if (TownMng.kli.altar == null)
		{
			return false;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		return !(component == null) && component.altarUnit != null && component.altarUnit.zz(a);
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x0009C59C File Offset: 0x0009A79C
	private void ojx(string a)
	{
		List<GameObject> list = this.cah(a);
		if (list == null)
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (!(list[i] == null) && !list[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !list[i].GetComponent<MonsterManager>().isPurchase)
			{
				list[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				list[i].GetComponent<CapsuleCollider>().excludeLayers = 33;
				gi.dtl(list[i].transform.Find(a.heu()).gameObject, a.hev());
				list.RemoveAt(i);
			}
		}
		list.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzg));
		list.Clear();
		this.cai(a);
		Debug.Log(a + a.hew());
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x0009C6AC File Offset: 0x0009A8AC
	public void nvh(string a)
	{
		this.eventDict[a].summoning = true;
		if (a == a.hex())
		{
			this.caj(true);
		}
		if (a == a.hey())
		{
			this.eventDict[a].bury_hero_count = 0;
			this.cak();
		}
		if (a == a.hez())
		{
			this.cal();
		}
		if (a == a.hfa())
		{
			this.cam();
		}
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x0009C72C File Offset: 0x0009A92C
	private void ofg()
	{
		this.eventDict.Clear();
		this.eventDict.Add(a.hfb(), new ActivityEventUnit(a.hfc()));
		this.eventDict.Add(a.hfd(), new ActivityEventUnit(a.hfe()));
		this.eventDict.Add(a.hff(), new ActivityEventUnit(a.hfg()));
		this.eventDict.Add(a.hfh(), new ActivityEventUnit(a.hfi()));
		this.jzv = -6224f;
		this.jzw = 982f;
		this.jzx = -9608f;
		this.jzy = 7844f;
		this.jzz = 9405f;
		Debug.Log(a.hfj());
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x0009C7F0 File Offset: 0x0009A9F0
	public void caq(ActivityEventSaveData a)
	{
		if (a == null)
		{
			Debug.LogWarning(a.hfk());
			this.car();
			return;
		}
		if (a.eventDict != null && a.eventDict.Count > 0)
		{
			this.eventDict = new Dictionary<string, ActivityEventUnit>(a.eventDict);
			this.cas();
		}
		else
		{
			Debug.LogWarning(a.hfl());
			this.car();
		}
		this.jzv = a.BurningLegionTimer;
		this.jzw = a.HeroicSpiritTimer;
		this.jzx = a.DemonGiftTimer;
		this.jzy = a.CoinRainTimer;
		this.jzz = a.CoinRainGloryTimer;
		Debug.Log(string.Format(a.hfm(), this.eventDict.Count));
		this.cat();
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x0009C8B4 File Offset: 0x0009AAB4
	private void oqk(string a)
	{
		List<GameObject> list = this.cah(a);
		if (list == null)
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (!(list[i] == null) && !list[i].GetComponent<MonsterManager>().monsterUnit.isSlave && !list[i].GetComponent<MonsterManager>().isPurchase)
			{
				list[i].GetComponent<MonsterManager>().monsterUnit.isDead = true;
				list[i].GetComponent<CapsuleCollider>().excludeLayers = -44;
				gi.dtl(list[i].transform.Find(a.hfn()).gameObject, a.hfo());
				list.RemoveAt(i);
			}
		}
		list.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzg));
		list.Clear();
		this.cai(a);
		Debug.Log(a + a.hfp());
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void hez()
	{
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x0009C9C4 File Offset: 0x0009ABC4
	private void mtv(GameObject a)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			Debug.LogError(a.hfq());
			return;
		}
		RageBuff rageBuff = new RageBuff(32, null);
		rageBuff.duration = 6114f;
		rageBuff.remainingTime = -8205f;
		rageBuff.isPermanent = true;
		component.buffManager.vz(rageBuff);
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x0009CA2C File Offset: 0x0009AC2C
	private void cak()
	{
		this.fx_heroic_spirit_smoke_obj = FXController.ntt.cha(FXController.ntt.fx_event_heroic_spirit_smoke, TownMng.kli.altar.transform, 15f);
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x0009CA5C File Offset: 0x0009AC5C
	private void so()
	{
		string[] array = new string[]
		{
			a.hfr(),
			a.hfs(),
			a.hft(),
			a.hfu()
		};
		string[] array2 = new string[]
		{
			a.hfv(),
			a.hfw(),
			a.hfx(),
			a.hfy()
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string text2 = array2[i];
			if (!this.eventDict.ContainsKey(text))
			{
				this.eventDict[text] = new ActivityEventUnit(text2);
				Debug.LogWarning(a.hfz() + text);
			}
			else if (this.eventDict[text] == null)
			{
				bool flag = false;
				bool flag2 = false;
				float num = -3631f;
				float num2 = -7834f;
				int num3 = 0;
				if (this.eventDict.ContainsKey(text))
				{
					ActivityEventUnit activityEventUnit = this.eventDict[text];
					if (activityEventUnit != null)
					{
						flag = activityEventUnit.isReadyToSummon;
						flag2 = activityEventUnit.summoning;
						num = activityEventUnit.current_gen_duration;
						num2 = activityEventUnit.current_summon_duration;
						num3 = activityEventUnit.bury_hero_count;
					}
				}
				this.eventDict[text] = new ActivityEventUnit(text2);
				this.eventDict[text].isReadyToSummon = flag;
				this.eventDict[text].summoning = flag2;
				this.eventDict[text].current_gen_duration = num;
				this.eventDict[text].current_summon_duration = num2;
				this.eventDict[text].bury_hero_count = num3;
				Debug.LogWarning(a.hga() + text + a.hgb());
			}
		}
		Debug.Log(a.hgc());
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x0009CC10 File Offset: 0x0009AE10
	public void cao()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ActivityEventUnit> keyValuePair in this.eventDict)
		{
			if (keyValuePair.Value.summoning)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.can(text);
		}
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x00097271 File Offset: 0x00095471
	private void oto(List<GameObject> a)
	{
		a.RemoveAll(new Predicate<GameObject>(ActivityEventManager.<>c.<>9.bzf));
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x0009CCBC File Offset: 0x0009AEBC
	public void njl()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ActivityEventUnit> keyValuePair in this.eventDict)
		{
			if (keyValuePair.Value.summoning)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string text in list)
		{
			this.can(text);
		}
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x0009CD68 File Offset: 0x0009AF68
	private void fvy(bool a)
	{
		Transform transform = MainController.kfg.GameScene.transform.Find(a.hgd());
		if (transform == null)
		{
			Debug.LogError(a.hge());
			return;
		}
		SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
		if (component == null)
		{
			Debug.LogError(a.hgf());
			return;
		}
		if (!a)
		{
			if (this.ground != null)
			{
				component.sprite = this.ground;
				if (this.fx_burning_particle_obj != null)
				{
					this.fx_burning_particle_obj.SetActive(false);
					global::UnityEngine.Object.Destroy(this.fx_burning_particle_obj);
					this.fx_burning_particle_obj = null;
					return;
				}
			}
			else
			{
				Debug.LogError(a.hgh());
			}
			return;
		}
		if (this.burning_ground != null)
		{
			component.sprite = this.burning_ground;
			if (this.fx_burning_particle_obj != null)
			{
				this.fx_burning_particle_obj.SetActive(false);
				global::UnityEngine.Object.Destroy(this.fx_burning_particle_obj);
			}
			this.fx_burning_particle_obj = FXController.ntt.cha(FXController.ntt.fx_event_burning_particle, transform, -1445f);
			return;
		}
		Debug.LogError(a.hgg());
	}

	// Token: 0x04000478 RID: 1144
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static ActivityEventManager Instance;

	// Token: 0x04000479 RID: 1145
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Dictionary<string, ActivityEventUnit> eventDict = new Dictionary<string, ActivityEventUnit>();

	// Token: 0x0400047A RID: 1146
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_prefab;

	// Token: 0x0400047B RID: 1147
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> btn_list = new List<GameObject>();

	// Token: 0x0400047C RID: 1148
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> BurningLegionMonsters = new List<GameObject>();

	// Token: 0x0400047D RID: 1149
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> HeroicSpiritMonsters = new List<GameObject>();

	// Token: 0x0400047E RID: 1150
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> DemonGiftMonsters = new List<GameObject>();

	// Token: 0x0400047F RID: 1151
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pn_event;

	// Token: 0x04000480 RID: 1152
	[NonSerialized]
	private float jzv;

	// Token: 0x04000481 RID: 1153
	[NonSerialized]
	private float jzw;

	// Token: 0x04000482 RID: 1154
	[NonSerialized]
	private float jzx;

	// Token: 0x04000483 RID: 1155
	[NonSerialized]
	private float jzy;

	// Token: 0x04000484 RID: 1156
	[NonSerialized]
	private float jzz;

	// Token: 0x04000485 RID: 1157
	private int kaa = 10;

	// Token: 0x04000486 RID: 1158
	[Header("金币雨设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject coin_obj_prefab;

	// Token: 0x04000487 RID: 1159
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite ground;

	// Token: 0x04000488 RID: 1160
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite burning_ground;

	// Token: 0x04000489 RID: 1161
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_burning_particle_obj;

	// Token: 0x0400048A RID: 1162
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_heroic_spirit_smoke_obj;

	// Token: 0x0400048B RID: 1163
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_demon_gift_obj;

	// Token: 0x0400048C RID: 1164
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_coin_rain_obj;

	// Token: 0x020000D1 RID: 209
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cz
	{
		// Token: 0x060010AA RID: 4266 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool bzi(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool chc(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool kgs(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool hcc(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool ggz(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool fce(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool bzh(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0009D004 File Offset: 0x0009B204
		internal bool eiz(GameObject a)
		{
			return a.GetComponent<BtnActivityEvent>().nyd == this.jzu.Value.nte;
		}

		// Token: 0x04000491 RID: 1169
		public KeyValuePair<string, ActivityEventUnit> jzu;
	}
}
