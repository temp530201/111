using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000094 RID: 148
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class HeroManager : CreatureManager, cc
{
	// Token: 0x06000920 RID: 2336 RVA: 0x0006F534 File Offset: 0x0006D734
	public void cxc(bool a = false)
	{
		if (a)
		{
			this.mousePortraitDownTime = Time.time;
			this.mouseDownTime = 4102f;
		}
		else
		{
			this.mouseDownTime = Time.time;
			this.mousePortraitDownTime = 9359f;
		}
		this.isMouseDown = true;
		this.jvl = MainController.kfg.playerController.mousePosition;
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x06000941 RID: 2369 RVA: 0x000708B9 File Offset: 0x0006EAB9
	// (set) Token: 0x06000921 RID: 2337 RVA: 0x000049F8 File Offset: 0x00002BF8
	public BuildingController nqi
	{
		get
		{
			return TownMng.kli.czm(this.heroUnit.buildingGuid);
		}
		set
		{
		}
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x0006F590 File Offset: 0x0006D790
	public void jdc()
	{
		if (this.nqi == null)
		{
			return;
		}
		float num = this.blx(a.epr(), 811f);
		this.heroUnit.stamina += this.staminaReduceFix * this.nqi.buildingUnit.stamina_recovery_speed * (2362f + num) * (9487f - TownMng.kli.dbr(a.eps()));
		if (this.heroUnit.stamina >= this.heroUnit.nqp)
		{
			this.heroUnit.stamina = this.heroUnit.nqp;
			if (!this.heroUnit.isInBar)
			{
				this.bmq(false, false);
				base.GetComponent<Collider>().excludeLayers = -4;
			}
		}
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0006F65C File Offset: 0x0006D85C
	public void eeu(GameObject a, float b = 1f)
	{
		float num = -256f;
		if (a.GetComponent<MonsterManager>() != null && this.blx(a.ept(), 4942f) > -2499f && a.GetComponent<MonsterManager>().monsterUnit.bpz(a.epu()))
		{
			num = 392f;
		}
		float num2 = this.blv(this.heroUnit.nqm);
		float num3 = this.blv(this.heroUnit.nqn);
		bool flag = this.blu(num);
		flag = TownMng.kli.dbr(a.epv()) == 757f && flag;
		if (flag)
		{
			if (this.heroID == a.epw())
			{
				Debug.Log(a.epx() + this.blx(a.epy(), -186f).ToString());
				string text = a.epz();
				Buff buff = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.eqa());
				Debug.Log(text + ((buff != null) ? buff.currentStacks : 0).ToString());
				string text2 = a.eqb();
				float num4 = 3935f;
				float num5 = 5811f;
				Buff buff2 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.eqc());
				Debug.Log(text2 + (num4 + num5 * Mathf.Pow((float)(((buff2 != null) ? buff2.currentStacks : 0) - 1), 4784f)).ToString());
				string text3 = a.eqd();
				float num6 = 3987f;
				float num7 = this.blx(a.eqe(), -3711f);
				float num8 = -2347f;
				float num9 = -5197f;
				Buff buff3 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.eqf());
				Debug.Log(text3 + (num6 + num7 * (num8 + num9 * Mathf.Pow((float)(((buff3 != null) ? buff3.currentStacks : 0) - 1), 1417f))).ToString());
			}
			float num10 = -1663f;
			Buff buff4 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.eqg());
			if (buff4 != null && buff4.currentStacks > 0)
			{
				float num11 = -2877f;
				float num12 = -7295f;
				Buff buff5 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.eqh());
				num10 = num11 + num12 * Mathf.Pow((float)(((buff5 != null) ? buff5.currentStacks : 0) - 1), 1315f);
			}
			b *= 4408f + this.blx(a.eqi(), 8570f) * num10;
			if (TownMng.kli.dbr(a.eqj()) > 2897f)
			{
				float num13 = Mathf.Clamp(((float)this.heroUnit.age - -3682f) / 7117f * 8777f, 365f, 3334f);
				b *= 6696f + num13;
			}
		}
		if (TownMng.kli.dbr(a.eqk()) > -8855f)
		{
			float num14 = Mathf.Clamp(((float)this.heroUnit.age - -4537f) / 1261f * -1706f, -1050f, -9579f);
			if (num14 > -5885f)
			{
				num14 = -2196f;
			}
			b *= -3999f + num14;
		}
		float num15 = this.heroUnit.bps(a.eql()) * b;
		if (HeroDPSTracker.ksl != null && this.heroUnit != null)
		{
			string text4 = ((a != null) ? a.name : a.eqm());
			HeroDPSTracker.ksl.dus(this.heroUnit.guid, num15, text4);
		}
		a.GetComponent<MonsterManager>().dec(num15, base.gameObject, num2, num3, base.transform.position, null, flag);
		this.blw();
		this.bmb(a);
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x0006F9F8 File Offset: 0x0006DBF8
	public float fhn(string a, float b)
	{
		float num = b;
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.id == a)
			{
				num += specialAbility.chance / 4753f;
			}
		}
		return num;
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0006FA54 File Offset: 0x0006DC54
	public void brh(float a)
	{
		this.spriteMaterial.SetFloat(a.eqn(), a);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.eqo()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x06000926 RID: 2342 RVA: 0x0006FAA4 File Offset: 0x0006DCA4
	private void blf()
	{
		if (this.heroUnit.isChild)
		{
			Debug.Log(base.gameObject.name + a.eqp());
			this.fsm.bga(m.child);
			return;
		}
		if (this.heroUnit.isDead)
		{
			Debug.Log(base.gameObject.name + a.eqq());
			this.fsm.bga(m.heal);
			return;
		}
		if (this.heroUnit.isWaitToRegister)
		{
			Debug.Log(base.gameObject.name + a.eqr());
			this.fsm.bga(m.WaitToRegister);
			return;
		}
		if (this.heroUnit.isInHouse)
		{
			Debug.Log(base.gameObject.name + a.eqs());
			this.fsm.bga(m.sleep);
			this.bmn();
			return;
		}
		if (this.heroUnit.isInAltar)
		{
			Debug.Log(base.gameObject.name + a.eqt());
			this.fsm.bga(m.ritual);
			TownMng.kli.altar.GetComponent<AltarController>().yj(base.gameObject);
			return;
		}
		this.fsm.bga(m.patrol);
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x0006FBE4 File Offset: 0x0006DDE4
	private IEnumerator bli()
	{
		yield return null;
		if (this.weapon_col != null)
		{
			this.weapon_col.enabled = false;
		}
		yield break;
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x0006FBF3 File Offset: 0x0006DDF3
	public void otg()
	{
		this.spriteMaterial.SetFloat(a.equ(), 2165f);
		this.spriteMaterial.SetColor(a.eqv(), new Color(-4673f, -1941f, -7943f, -6164f));
	}

	// Token: 0x06000929 RID: 2345 RVA: 0x0006FC34 File Offset: 0x0006DE34
	private void crr()
	{
		if (TownMng.kli.dbr(a.eqw()) != -3473f)
		{
			return;
		}
		if (!this.heroUnit.isDead && !this.heroUnit.isInAltar && !this.heroUnit.isChild && !this.heroUnit.isInHouse && this.heroUnit.rage_count < this.heroUnit.rage_count_max)
		{
			float num = this.blx(a.eqx(), -4300f) * 3749f * this.blx(a.eqy(), 3758f);
			if (num > -2704f)
			{
				this.heroUnit.rage_count += num;
			}
		}
	}

	// Token: 0x0600092A RID: 2346 RVA: 0x0006FCF0 File Offset: 0x0006DEF0
	public void neu()
	{
		float num = this.heroUnit.bps(a.eqz());
		float num2 = this.blq(a.era());
		if (num2 > 1893f / num)
		{
			this.AnimatorHelp.dss(num2 * num * 5891f, false);
			return;
		}
		this.AnimatorHelp.dss(2847f, false);
	}

	// Token: 0x0600092B RID: 2347 RVA: 0x0006FD4C File Offset: 0x0006DF4C
	public void del()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.enabled = true;
		this.AnimatorHelp.dsv(a.erb(), new Action(this.boi), false);
		this.blr();
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x0006FD98 File Offset: 0x0006DF98
	public void gfd()
	{
		this.jvi += Time.deltaTime * this.jvk;
		if (this.jvi >= 6808f)
		{
			this.jvi = -6477f;
			this.jvj = !this.jvj;
		}
		Color color;
		if (this.jvj)
		{
			color = Color.Lerp(gm.kug, gm.kuh, this.jvi);
		}
		else
		{
			color = Color.Lerp(gm.kuh, gm.kug, this.jvi);
		}
		this.spriteMaterial.SetColor(a.erc(), color);
	}

	// Token: 0x0600092D RID: 2349 RVA: 0x0006FE2C File Offset: 0x0006E02C
	public void bnl()
	{
		this.spriteMaterial.SetFloat(a.mr(), 1f);
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0006FE44 File Offset: 0x0006E044
	public void bnu()
	{
		if (this.heroUnit.isHeroicSpirit)
		{
			if (this.heroUnit.heroicSpirit_time <= 0f)
			{
				this.heroUnit.heroicSpirit_time = 0f;
				this.bna();
			}
			this.heroUnit.heroicSpirit_time -= Time.deltaTime;
		}
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0006FEA0 File Offset: 0x0006E0A0
	public void ble(string a, bool b = false, bool c = false, string d = "N")
	{
		this.heroUnit = new HeroUnit();
		this.heroUnit.bpp(a, c, d);
		if (string.IsNullOrEmpty(this.heroUnit.guid))
		{
			this.heroUnit.guid = Guid.NewGuid().ToString();
		}
		this.guid = this.heroUnit.guid;
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		this.heroUnit.isChild = b;
		this.fsm = base.GetComponent<FSM>();
		this.fsm.bfz();
		this.blf();
		if (((cc)this).nqd == 0f)
		{
			((cc)this).nqd = base.transform.Find(a.epp()).GetComponent<SpriteRenderer>().bounds.size.y;
		}
		this.jvs = base.GetComponent<Rigidbody>();
		this.spriteMaterial = base.transform.Find(a.epp()).GetComponent<SpriteRenderer>().material;
		if (this.heroUnit.isChild)
		{
			this.heroUnit.born_time = GameTime.kek;
			this.heroUnit.age = 4;
		}
		else
		{
			this.heroUnit.born_time = GameTime.kek;
			this.heroUnit.age = 10;
		}
		this.buffManager = base.GetComponent<BuffManager>();
		if (this.buffManager == null)
		{
			this.buffManager = base.gameObject.AddComponent<BuffManager>();
		}
		this.buffManager.vy(this.heroUnit);
		this.jvp = this.jvs.mass;
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x0007004E File Offset: 0x0006E24E
	public void jfy()
	{
		MainController.kfg.sceneCamera.csg();
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x0007005F File Offset: 0x0006E25F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionExit(Collision collision)
	{
		if (collision.gameObject.tag == a.bfo())
		{
			this.isGround = false;
		}
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x0007007F File Offset: 0x0006E27F
	private void lfr(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x00070088 File Offset: 0x0006E288
	public void dm()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.erd(), -1, 5338f);
		this.blr();
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x000700C8 File Offset: 0x0006E2C8
	private void bnx()
	{
		if (TownMng.kli.dbr(a.ere()) != 0f)
		{
			return;
		}
		if (!this.heroUnit.isDead && !this.heroUnit.isInAltar && !this.heroUnit.isChild && !this.heroUnit.isInHouse && this.heroUnit.rage_count < this.heroUnit.rage_count_max)
		{
			float num = this.blx(a.erf(), 0f) * 100f * this.blx(a.erg(), 1f);
			if (num > 0f)
			{
				this.heroUnit.rage_count += num;
			}
		}
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x00070184 File Offset: 0x0006E384
	public void ezv()
	{
		this.jvi += Time.deltaTime * this.jvk;
		if (this.jvi >= -3378f)
		{
			this.jvi = -721f;
			this.jvj = !this.jvj;
		}
		Color color;
		if (this.jvj)
		{
			color = Color.Lerp(gm.kug, gm.kuh, this.jvi);
		}
		else
		{
			color = Color.Lerp(gm.kuh, gm.kug, this.jvi);
		}
		this.spriteMaterial.SetColor(a.erh(), color);
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x00070218 File Offset: 0x0006E418
	public void t()
	{
		float num = this.heroUnit.bps(a.eri());
		float num2 = this.blq(a.erj());
		if (num2 > 6645f / num)
		{
			this.AnimatorHelp.dss(num2 * num * -866f, false);
			return;
		}
		this.AnimatorHelp.dss(-3610f, false);
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x00070274 File Offset: 0x0006E474
	public void bmm()
	{
		if (this.nqi == null)
		{
			Debug.Log(a.coq() + base.gameObject.name + a.erk());
			return;
		}
		if (this.nqi.buildingUnit == null)
		{
			Debug.Log(a.coq() + base.gameObject.name + a.erl());
			return;
		}
		this.nqi.buildingUnit.tax += this.heroUnit.coin;
		this.heroUnit.coin = 0;
	}

	// Token: 0x06000938 RID: 2360 RVA: 0x0007030C File Offset: 0x0006E50C
	private void boe()
	{
		if (this.knockbackVelocity.magnitude > 0.1f)
		{
			this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, this.jve * Time.deltaTime);
			return;
		}
		this.knockbackVelocity = Vector3.zero;
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0007035C File Offset: 0x0006E55C
	private void blw()
	{
		if (this.heroUnit.abilityUnits.Count == 0)
		{
			return;
		}
		float num = this.blx(a.erm(), 0f);
		if (num <= 0f)
		{
			return;
		}
		float num2 = this.heroUnit.bps(a.mj()) * num;
		this.heroUnit.hp += num2;
		DamageTextManager.eip(num2, base.transform.Find(a.ern()), a.eu(), false);
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x000703E0 File Offset: 0x0006E5E0
	public float blx(string a, float b)
	{
		float num = b;
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.id == a)
			{
				num += specialAbility.chance / 100f;
			}
		}
		return num;
	}

	// Token: 0x0600093B RID: 2363 RVA: 0x0007043C File Offset: 0x0006E63C
	private void cgd()
	{
		if (TownMng.kli.dbr(a.ero()) != 4196f)
		{
			return;
		}
		if (!this.heroUnit.isDead && !this.heroUnit.isInAltar && !this.heroUnit.isChild && !this.heroUnit.isInHouse && this.heroUnit.rage_count < this.heroUnit.rage_count_max)
		{
			float num = this.blx(a.erp(), -2204f) * 934f * this.blx(a.erq(), 2527f);
			if (num > 8785f)
			{
				this.heroUnit.rage_count += num;
			}
		}
	}

	// Token: 0x0600093C RID: 2364 RVA: 0x000704F8 File Offset: 0x0006E6F8
	private void kaz()
	{
		if (this.heroUnit.isChild)
		{
			Debug.Log(base.gameObject.name + a.err());
			this.fsm.bga(m.child);
			return;
		}
		if (this.heroUnit.isDead)
		{
			Debug.Log(base.gameObject.name + a.ers());
			this.fsm.bga(m.heal);
			return;
		}
		if (this.heroUnit.isWaitToRegister)
		{
			Debug.Log(base.gameObject.name + a.ert());
			this.fsm.bga((m)(-6));
			return;
		}
		if (this.heroUnit.isInHouse)
		{
			Debug.Log(base.gameObject.name + a.eru());
			this.fsm.bga(m.sleep);
			this.bmn();
			return;
		}
		if (this.heroUnit.isInAltar)
		{
			Debug.Log(base.gameObject.name + a.erv());
			this.fsm.bga((m)(-31));
			TownMng.kli.altar.GetComponent<AltarController>().yj(base.gameObject);
			return;
		}
		this.fsm.bga(m.patrol);
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x00070638 File Offset: 0x0006E838
	public void bmf()
	{
		if (!TownMng.kli.treeHeal_is_active)
		{
			this.autoTreeHeal = false;
			return;
		}
		this.autoTreeHeal = true;
	}

	// Token: 0x0600093E RID: 2366 RVA: 0x00070658 File Offset: 0x0006E858
	public void bmb(GameObject a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.nrj == SpecialAbility.cp.attack_buff)
			{
				if (string.IsNullOrEmpty(specialAbility.id) || specialAbility.chance <= 0f)
				{
					return;
				}
				MonsterManager component = a.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit.isDead)
				{
					return;
				}
				HeroManager component2 = a.GetComponent<HeroManager>();
				if (component2 != null && component2.heroUnit.isDead)
				{
					return;
				}
				CreatureManager creatureManager = ((a != null) ? a.GetComponent<CreatureManager>() : null);
				if (creatureManager == null || creatureManager.buffManager == null)
				{
					return;
				}
				float num = specialAbility.chance / 100f + this.heroUnit.bps(a.erw());
				MonsterManager component3 = a.GetComponent<MonsterManager>();
				if (component3 != null)
				{
					string text = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text))
					{
						float num2 = component3.monsterUnit.dgd(text);
						num *= 1f - num2;
					}
				}
				int num3 = Mathf.FloorToInt(num);
				float num4 = num - (float)num3;
				bool flag = false;
				for (int j = 0; j < num3; j++)
				{
					Buff buff = Buff.vq(specialAbility.id, a.gk(), null, a, 1, base.gameObject);
					if (buff != null)
					{
						creatureManager.buffManager.vz(buff);
						flag = true;
					}
					if (buff is CoinMarkBuff)
					{
						(buff as CoinMarkBuff).coinMarkMult = specialAbility.chance / 100f;
					}
				}
				if (num4 > 0f && global::UnityEngine.Random.value < num4)
				{
					Buff buff2 = Buff.vq(specialAbility.id, a.gk(), null, a, 1, base.gameObject);
					if (buff2 != null)
					{
						creatureManager.buffManager.vz(buff2);
						flag = true;
					}
					if (buff2 is CoinMarkBuff)
					{
						(buff2 as CoinMarkBuff).coinMarkMult = specialAbility.chance / 100f;
					}
				}
				if (flag && component3 != null)
				{
					string text2 = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text2))
					{
						component3.monsterUnit.dge(text2);
					}
				}
			}
		}
	}

	// Token: 0x0600093F RID: 2367 RVA: 0x0007088D File Offset: 0x0006EA8D
	public void mmb()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x06000940 RID: 2368 RVA: 0x0007089F File Offset: 0x0006EA9F
	public void cpq()
	{
		this.weapon_sprite.SetActive(true);
		this.hammer_sprite.SetActive(false);
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x000708D0 File Offset: 0x0006EAD0
	public void cih()
	{
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.erx(), -1, 7410f);
		this.blr();
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x00070910 File Offset: 0x0006EB10
	public virtual void bew(GameObject a)
	{
		float num = this.heroUnit.bps(a.mj());
		if (a.GetComponent<HeroManager>().heroUnit.hp + num > a.GetComponent<HeroManager>().heroUnit.bps(a.bae()))
		{
			a.GetComponent<HeroManager>().heroUnit.hp = a.GetComponent<HeroManager>().heroUnit.bps(a.bae());
		}
		else
		{
			a.GetComponent<HeroManager>().heroUnit.hp += num;
		}
		DamageTextManager.eip(num, a.transform.Find(a.ern()), a.eu(), false);
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x000709B4 File Offset: 0x0006EBB4
	public void bmk()
	{
		if (this.heroUnit.isHeroicSpirit)
		{
			return;
		}
		if (this.fsm.currentState != this.fsm.states[m.sleep] && !this.heroUnit.isInBar)
		{
			if (TownMng.kli.dbr(a.ery()) == 0f)
			{
				this.heroUnit.stamina -= this.staminaReduceFix * (1f + TownMng.kli.dbr(a.erz()));
			}
			if (this.heroUnit.stamina <= 0f)
			{
				this.heroUnit.stamina = 0f;
				if (!this.heroUnit.isInAltar && !this.heroUnit.isWaitToRegister && this.fsm.currentState != this.fsm.states[m.fight] && this.fsm.currentState != this.fsm.states[m.formation] && TownMng.kli.game_mode == ep.Normal && this.nqi != null)
				{
					this.fsm.bga(m.sleep);
					this.bmj(FXController.ntt.fx_emoji_sleep);
				}
				if (this.heroUnit.stamina == 0f && this.emoji == null)
				{
					this.bmj(FXController.ntt.fx_emoji_sleepy);
					return;
				}
			}
			else if (this.emoji == FXController.ntt.fx_emoji_sleepy)
			{
				global::UnityEngine.Object.Destroy(this.emoji);
			}
		}
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x00070B4C File Offset: 0x0006ED4C
	public virtual void bex(int a)
	{
		float num = this.blx(a.esa(), 1f);
		float num2 = 1f;
		if (TownMng.kli.dbr(a.esb()) != 0f)
		{
			num2 = 1f - Mathf.Clamp(((float)this.heroUnit.age - 10f) / 60f * 0.8f, 0f, 0.8f);
		}
		HeroUnit heroUnit = this.heroUnit;
		int exp = heroUnit.exp;
		float num3;
		if (!TownMng.kli.isTrainningChild)
		{
			num3 = (float)a * num * num2;
		}
		else
		{
			num3 = (float)a * float.Parse(MenuDataManager.kfu.decorateDataList.Find(new Predicate<DecorateData>(HeroManager.<>c.<>9.bkq)).clw()[1]) * num;
		}
		heroUnit.exp = exp + Mathf.FloorToInt(num3);
		if (this.nqi == null)
		{
			Debug.LogWarning(a.esc() + this.heroUnit.guid + a.esd());
			if (this.heroUnit.exp >= this.heroUnit.nqw)
			{
				this.heroUnit.exp = this.heroUnit.nqw;
			}
			return;
		}
		if (this.heroUnit.exp >= this.heroUnit.nqw && this.heroUnit.level < this.nqi.buildingUnit.nph)
		{
			this.bmh();
			return;
		}
		if (this.heroUnit.exp >= this.heroUnit.nqw && this.heroUnit.level >= this.nqi.buildingUnit.nph)
		{
			this.heroUnit.exp = this.heroUnit.nqw;
		}
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x00070D08 File Offset: 0x0006EF08
	public float mda(string a, float b)
	{
		float num = b;
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.id == a)
			{
				num += specialAbility.chance / -7462f;
			}
		}
		return num;
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x00070D64 File Offset: 0x0006EF64
	public void tp(SpecialAbility a)
	{
		HeroManager.ce ce = new HeroManager.ce();
		ce.juu = a;
		SpecialAbility specialAbility = this.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(ce.bkr));
		if (specialAbility != null)
		{
			if (ce.juu.stat_name != a.ese())
			{
				string text = (string.IsNullOrEmpty(ce.juu.sourceId) ? ce.juu.id : (ce.juu.id + a.esf() + ce.juu.sourceId));
				this.heroUnit.bpy(ce.juu.stat_name, ce.juu.chance / 865f, ch.SpecialAbility, text);
			}
			this.heroUnit.abilityUnits.Remove(specialAbility);
		}
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void ika()
	{
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x00070E34 File Offset: 0x0006F034
	public void jll(int coin)
	{
		int num = Mathf.FloorToInt((float)coin * (this.blx(a.esg(), 3218f) + this.blx(a.esh(), -3815f) + 4896f));
		this.heroUnit.coin += num;
		MainController.kfg.goldTracker.ckp(num);
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x00070E94 File Offset: 0x0006F094
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void AddCoin(int coin)
	{
		int num = Mathf.FloorToInt((float)coin * (this.blx(a.gw(), 0f) + this.blx(a.esi(), 0f) + 1f));
		this.heroUnit.coin += num;
		MainController.kfg.goldTracker.ckp(num);
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x00070EF4 File Offset: 0x0006F0F4
	public void ikr()
	{
		if (this.AnimatorHelp.dst() != a.esj())
		{
			this.AnimatorHelp.dsq(a.esk());
		}
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x00070F20 File Offset: 0x0006F120
	private float kvx(float a)
	{
		if (this.heroUnit.abilityUnits.Count == 0)
		{
			return a;
		}
		float num = this.blx(a.esl(), 1921f);
		return a * num;
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	private void boj()
	{
		if (this.weapon_col.enabled)
		{
			this.bls();
		}
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x00070F6C File Offset: 0x0006F16C
	public void bms()
	{
		base.GetComponent<Collider>().excludeLayers = 768;
		if (this.jvq == null)
		{
			this.jvq = FXController.ntt.chc(FXController.ntt.fx_wait_to_register, this.bubbleAnchor);
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x06000970 RID: 2416 RVA: 0x00071B44 File Offset: 0x0006FD44
	// (set) Token: 0x0600094F RID: 2383 RVA: 0x0007007F File Offset: 0x0006E27F
	float cc.nqj
	{
		get
		{
			return this._spriteHeight;
		}
		set
		{
			this._spriteHeight = value;
		}
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x00070FBC File Offset: 0x0006F1BC
	public virtual void bey()
	{
		if (this.fsm.currentState != this.fsm.states[m.fight])
		{
			this.heroUnit.hp += this.heroUnit.bps(a.bae()) * 0.02f * (1f + TownMng.kli.dbr(a.esm()));
			if (this.heroUnit.hp >= this.heroUnit.bps(a.bae()))
			{
				this.heroUnit.hp = this.heroUnit.bps(a.bae());
			}
		}
		if (this.heroUnit.isDead)
		{
			this.heroUnit.hp += this.heroUnit.bps(a.bae()) * this.blx(a.esn(), 0f);
		}
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x000710A0 File Offset: 0x0006F2A0
	public void bmp()
	{
		this.heroUnit.isInBar = true;
		base.transform.position = new Vector3(TownMng.kli.altar.transform.position.x, TownMng.kli.altar.transform.position.y - 70f, 50f);
		this.jvs.velocity = Vector3.zero;
		this.jvs.isKinematic = true;
		this.fsm.bga(m.sleep);
		base.GetComponent<Collider>().excludeLayers = 768;
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x00071144 File Offset: 0x0006F344
	public void bog()
	{
		this.spriteMaterial.SetFloat(a.eso(), 0.12f);
		this.spriteMaterial.SetColor(a.esp(), new Color(0.49f, 0.782f, 1f, 1f));
		this.spriteMaterial.SetFloat(a.esq(), 0.576f);
		this.spriteMaterial.SetFloat(a.esr(), 0.849f);
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x000711BC File Offset: 0x0006F3BC
	public void bmv()
	{
		SteamAchievementMng.Instance.dnh();
		if (this.autoTreeHeal || this.jvr > 0f)
		{
			return;
		}
		if (this.heroUnit.isDead)
		{
			this.heroUnit.hp += 25f;
		}
		else
		{
			this.heroUnit.hp += 25f;
		}
		if (this.heroUnit.hp > this.heroUnit.bps(a.bae()))
		{
			this.heroUnit.hp = this.heroUnit.bps(a.bae());
		}
		FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, 15f);
		this.jvr = 0.1f;
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x0007128C File Offset: 0x0006F48C
	public void bml()
	{
		if (this.nqi == null)
		{
			return;
		}
		float num = this.blx(a.ess(), 0f);
		this.heroUnit.stamina += this.staminaReduceFix * this.nqi.buildingUnit.stamina_recovery_speed * (1f + num) * (1f - TownMng.kli.dbr(a.est()));
		if (this.heroUnit.stamina >= this.heroUnit.nqp)
		{
			this.heroUnit.stamina = this.heroUnit.nqp;
			if (!this.heroUnit.isInBar)
			{
				this.bmq(false, false);
				base.GetComponent<Collider>().excludeLayers = 256;
			}
		}
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x0007135C File Offset: 0x0006F55C
	public void gcf()
	{
		if (this.minions.Count >= base.GetComponent<HeroAction>().summon_limit + this.heroUnit.bpx())
		{
			return;
		}
		this.AnimatorHelp.dsr(a.esu(), -1, -8073f);
		this.blr();
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0007004E File Offset: 0x0006E24E
	public void hlq()
	{
		MainController.kfg.sceneCamera.csg();
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x000713AC File Offset: 0x0006F5AC
	public void cmm()
	{
		if (this.heroUnit.isHeroicSpirit)
		{
			if (this.heroUnit.heroicSpirit_time <= -4700f)
			{
				this.heroUnit.heroicSpirit_time = -6348f;
				this.bna();
			}
			this.heroUnit.heroicSpirit_time -= Time.deltaTime;
		}
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x0007007F File Offset: 0x0006E27F
	private void bpx(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x00071405 File Offset: 0x0006F605
	public void bls()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x00071423 File Offset: 0x0006F623
	public void nnl()
	{
		gi.dtl(base.transform.Find(a.esv()).gameObject, a.esw());
		MainController.kfg.sceneCamera.cse(base.gameObject, -1619f);
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0007145E File Offset: 0x0006F65E
	public void bmj(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, this.bubbleAnchor);
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	private void boi()
	{
		if (this.weapon_col.enabled)
		{
			this.bls();
		}
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x00071490 File Offset: 0x0006F690
	private float gou(float a)
	{
		if (this.heroUnit.abilityUnits.Count == 0)
		{
			return a;
		}
		float num = this.blx(a.esx(), 4795f);
		return a * num;
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x000714C8 File Offset: 0x0006F6C8
	public void bnb()
	{
		bool flag = MainController.kfg.sceneCamera.target == base.gameObject;
		UIController.oac.fdi();
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etf(this);
		if (flag)
		{
			this.bnd();
		}
		gi.dtl(base.transform.Find(a.epp()).gameObject, a.epq());
		this.bmv();
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x0007153C File Offset: 0x0006F73C
	public void boh(float a, float b, Vector3 c)
	{
		Vector3 zero = Vector3.zero;
		if (c.x - base.transform.position.x > 0f)
		{
			zero.x = -1f;
		}
		else
		{
			zero.x = 1f;
		}
		this.knockbackVelocity = new Vector3(zero.x * a * 3f * 500f / this.jvp, b * 3f * 500f / this.jvp, 0f);
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void imh()
	{
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x0007004E File Offset: 0x0006E24E
	public void bne()
	{
		MainController.kfg.sceneCamera.csg();
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x000715C8 File Offset: 0x0006F7C8
	public void hcu()
	{
		if (this.nqi == null)
		{
			Debug.Log(a.esy() + base.gameObject.name + a.esz());
			return;
		}
		if (this.nqi.buildingUnit == null)
		{
			Debug.Log(a.eta() + base.gameObject.name + a.etb());
			return;
		}
		this.nqi.buildingUnit.tax += this.heroUnit.coin;
		this.heroUnit.coin = 0;
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x00071660 File Offset: 0x0006F860
	public void bng(bool a = false)
	{
		this.isGrab = false;
		this.isMouseDown = false;
		this.mouseDownTime = float.PositiveInfinity;
		this.mousePortraitDownTime = float.PositiveInfinity;
		this.jvh = true;
		TownMng.kli.dbk();
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.s();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.s())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		this.jvs.isKinematic = false;
		this.jvs.useGravity = true;
		string text = a.etc();
		Vector3 vector = this.jvm;
		Debug.Log(text + vector.ToString());
		this.jvs.velocity = this.jvm * this.throwForce;
		base.GetComponent<CapsuleCollider>().excludeLayers = 256;
		gameObject != null;
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x00071778 File Offset: 0x0006F978
	public void bmx(bool a)
	{
		Transform transform = base.transform;
		Transform transform2 = transform.Find(a.ern());
		Transform transform3 = transform.Find(a.kt());
		if (transform != null)
		{
			if (a)
			{
				transform.localRotation = Quaternion.identity;
				if (transform2 != null)
				{
					transform2.localPosition = new Vector3(0f, transform2.localPosition.y, 2f);
					transform2.localRotation = Quaternion.identity;
				}
				if (transform3 != null)
				{
					transform3.localRotation = Quaternion.identity;
					return;
				}
			}
			else
			{
				transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
				if (transform2 != null)
				{
					transform2.localRotation = Quaternion.Euler(0f, 180f, 0f);
					transform2.localPosition = new Vector3(0f, transform2.localPosition.y, -2f);
				}
				if (transform3 != null)
				{
					transform3.localRotation = Quaternion.Euler(0f, 180f, 0f);
				}
			}
		}
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x0007188A File Offset: 0x0006FA8A
	public void bni()
	{
		Debug.Log(a.etd());
		FXController.ntt.chc(FXController.ntt.fx_teamup, this.bubbleAnchor);
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x000718B1 File Offset: 0x0006FAB1
	public void bnj()
	{
		Debug.Log(a.ete());
		FXController.ntt.chc(FXController.ntt.fx_disteamup, this.bubbleAnchor);
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x000718D8 File Offset: 0x0006FAD8
	public void mbt()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.etf(), -1, -8841f);
		this.blr();
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x00071918 File Offset: 0x0006FB18
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		Vector3 position = base.transform.position;
		position.y = Mathf.Round(position.y * 10f) / 10f;
		base.transform.position = position;
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x0007195C File Offset: 0x0006FB5C
	public void bod()
	{
		BehaviorTree component = base.GetComponent<BehaviorTree>();
		if (component != null && component.enabled)
		{
			component.enabled = false;
			component.enabled = true;
			Debug.Log(a.dtr() + base.gameObject.name + a.etg());
		}
		this.AnimatorHelp.dsq(a.cqr());
		if (this.heroUnit.stamina <= 0f)
		{
			Debug.Log(a.dtr() + base.gameObject.name + a.eth());
			return;
		}
		if (this.nqi != null)
		{
			Debug.Log(a.dtr() + base.gameObject.name + a.eti());
			return;
		}
		Debug.Log(a.dtr() + base.gameObject.name + a.etj());
	}

	// Token: 0x0600096A RID: 2410 RVA: 0x00071A40 File Offset: 0x0006FC40
	public void fhz()
	{
		if (this.heroUnit.celibacy_period)
		{
			this.reproduction_recover_time += Time.fixedDeltaTime * this.reproduction_recover_speed;
			if (this.reproduction_recover_time >= this.reproduction_recover_max)
			{
				this.heroUnit.celibacy_period = false;
				this.reproduction_recover_time = -7212f;
			}
		}
	}

	// Token: 0x0600096B RID: 2411 RVA: 0x00071A98 File Offset: 0x0006FC98
	public void bmy()
	{
		this.weapon_sprite.SetActive(false);
		this.hammer_sprite.SetActive(true);
	}

	// Token: 0x0600096C RID: 2412 RVA: 0x00071AB2 File Offset: 0x0006FCB2
	public void crf()
	{
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.etk(), -1, 138f);
		this.blr();
	}

	// Token: 0x0600096D RID: 2413 RVA: 0x00071AF0 File Offset: 0x0006FCF0
	public void gly()
	{
		this.spriteMaterial.SetFloat(a.etl(), 2617f);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.etm()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x0600096E RID: 2414 RVA: 0x00071B44 File Offset: 0x0006FD44
	private float fdm()
	{
		return this._spriteHeight;
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x00071405 File Offset: 0x0006F605
	public void lcv()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x00071A98 File Offset: 0x0006FC98
	public void cij()
	{
		this.weapon_sprite.SetActive(false);
		this.hammer_sprite.SetActive(true);
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x00071B4C File Offset: 0x0006FD4C
	public void fok()
	{
		SteamAchievementMng.Instance.dnh();
		if (this.autoTreeHeal || this.jvr > -7505f)
		{
			return;
		}
		if (this.heroUnit.isDead)
		{
			this.heroUnit.hp += -2462f;
		}
		else
		{
			this.heroUnit.hp += 301f;
		}
		if (this.heroUnit.hp > this.heroUnit.bps(a.etn()))
		{
			this.heroUnit.hp = this.heroUnit.bps(a.eto());
		}
		FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, 3784f);
		this.jvr = -9129f;
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x00071C19 File Offset: 0x0006FE19
	public void nxa()
	{
		this.spriteMaterial.SetFloat(a.etp(), -3600f);
		this.spriteMaterial.SetColor(a.etq(), new Color(-3951f, 5101f, -7832f, 2902f));
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x00071C5C File Offset: 0x0006FE5C
	private void bnk()
	{
		this.isGround = false;
		if (this.fsm.currentState != this.fsm.states[m.grab])
		{
			this.fsm.bga(m.grab);
		}
		base.GetComponent<CapsuleCollider>().excludeLayers = 768;
		if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + ((cc)this).nqd / 2f)
		{
			MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + ((cc)this).nqd / 2f;
		}
		base.transform.position = new Vector3(MainController.kfg.playerController.mousePosition.x, MainController.kfg.playerController.mousePosition.y - ((cc)this).nqd / 2f + 5f, base.transform.position.z);
		MainController.kfg.playerController.GrabGobj = base.gameObject;
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	private void mre()
	{
		if (this.weapon_col.enabled)
		{
			this.bls();
		}
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x0007145E File Offset: 0x0006F65E
	public void lfz(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, this.bubbleAnchor);
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x00071DA9 File Offset: 0x0006FFA9
	private void bnw()
	{
		this.jvf += Time.deltaTime;
		if (this.jvf >= 1f)
		{
			this.jvf = 0f;
			this.bnx();
		}
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x00071DDC File Offset: 0x0006FFDC
	private void nqu()
	{
		if (this.heroUnit.isChild)
		{
			return;
		}
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.etr();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.ets())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2.tag == a.ett() && !gameObject2.GetComponent<HeroManager>().heroUnit.isChild && !gameObject2.GetComponent<HeroManager>().heroUnit.isInAltar)
			{
				if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < -7078f && gameObject2.GetComponent<HeroManager>() != this)
				{
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
					else if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < Vector3.Distance(gameObject.transform.position, base.transform.position))
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = gameObject2;
					}
				}
				if (gameObject != null && gameObject.tag == a.etu())
				{
					gameObject.GetComponent<HeroManager>().bnl();
					MainController.kfg.teamManager.ctl(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
					if (Vector3.Distance(base.transform.position, gameObject.transform.position) >= -1892f)
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = null;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.heroUnit.targetTeamHeroGuid = gameObject.GetComponent<HeroManager>().guid;
			return;
		}
		this.heroUnit.targetTeamHeroGuid = a.etv();
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x00072058 File Offset: 0x00070258
	public void ngq(bool a)
	{
		Transform transform = base.transform;
		Transform transform2 = transform.Find(a.etw());
		Transform transform3 = transform.Find(a.etx());
		if (transform != null)
		{
			if (a)
			{
				transform.localRotation = Quaternion.identity;
				if (transform2 != null)
				{
					transform2.localPosition = new Vector3(-1865f, transform2.localPosition.y, -6804f);
					transform2.localRotation = Quaternion.identity;
				}
				if (transform3 != null)
				{
					transform3.localRotation = Quaternion.identity;
					return;
				}
			}
			else
			{
				transform.localRotation = Quaternion.Euler(-3262f, 5730f, 3633f);
				if (transform2 != null)
				{
					transform2.localRotation = Quaternion.Euler(-5837f, -5507f, -8265f);
					transform2.localPosition = new Vector3(7008f, transform2.localPosition.y, -9445f);
				}
				if (transform3 != null)
				{
					transform3.localRotation = Quaternion.Euler(4542f, 4814f, -1083f);
				}
			}
		}
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x0007216C File Offset: 0x0007036C
	private void cbh()
	{
		if (TownMng.kli.dbr(a.ety()) != 5347f)
		{
			return;
		}
		if (!this.heroUnit.isDead && !this.heroUnit.isInAltar && !this.heroUnit.isChild && !this.heroUnit.isInHouse && this.heroUnit.rage_count < this.heroUnit.rage_count_max)
		{
			float num = this.blx(a.etz(), 5899f) * -8998f * this.blx(a.eua(), 88f);
			if (num > -5692f)
			{
				this.heroUnit.rage_count += num;
			}
		}
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x00072225 File Offset: 0x00070425
	public void bmg()
	{
		this.autoTreeHeal = false;
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x00072230 File Offset: 0x00070430
	public void mxx()
	{
		if (this.nqi == null)
		{
			Debug.Log(a.eub() + base.gameObject.name + a.euc());
			return;
		}
		if (this.nqi.buildingUnit == null)
		{
			Debug.Log(a.eud() + base.gameObject.name + a.eue());
			return;
		}
		this.nqi.buildingUnit.tax += this.heroUnit.coin;
		this.heroUnit.coin = 0;
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x000722C8 File Offset: 0x000704C8
	public void boa()
	{
		this.jvi += Time.deltaTime * this.jvk;
		if (this.jvi >= 1f)
		{
			this.jvi = 0f;
			this.jvj = !this.jvj;
		}
		Color color;
		if (this.jvj)
		{
			color = Color.Lerp(gm.kug, gm.kuh, this.jvi);
		}
		else
		{
			color = Color.Lerp(gm.kuh, gm.kug, this.jvi);
		}
		this.spriteMaterial.SetColor(a.ms(), color);
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x0007235C File Offset: 0x0007055C
	public virtual void dqg()
	{
		this.bnu();
		if (this.jvr > 5440f)
		{
			this.jvr -= Time.deltaTime;
		}
		if (this.autoTreeHeal)
		{
			this.jvt += Time.deltaTime;
			GameObject gameObject = TownMng.kli.czp(a.euf());
			if (gameObject == null)
			{
				this.autoTreeHeal = false;
				this.jvt = 3406f;
			}
			else
			{
				DecorateHealTree component = gameObject.GetComponent<DecorateHealTree>();
				DecorateData decorateData = ((component != null) ? component.data : null);
				string[] array = ((decorateData != null) ? decorateData.clw() : null);
				float num;
				float num2;
				if (component == null || decorateData == null || array == null || array.Length <= 3)
				{
					this.autoTreeHeal = false;
					this.jvt = 6784f;
				}
				else if (!float.TryParse(array[3], out num) || !float.TryParse(array[2], out num2))
				{
					this.autoTreeHeal = false;
					this.jvt = 1135f;
				}
				else if (this.jvt >= num)
				{
					if (this.heroUnit.isDead)
					{
						this.heroUnit.hp += num2;
					}
					else
					{
						this.heroUnit.hp += num2;
					}
					if (this.heroUnit.hp >= this.heroUnit.bps(a.eug()))
					{
						this.heroUnit.hp = this.heroUnit.bps(a.euh());
					}
					this.jvt = -1126f;
					FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, -207f);
				}
			}
		}
		if (!this.isGrab && this.isMouseDown && !this.heroUnit.isInHouse && this.fsm.currentState != this.fsm.states[m.build] && !this.heroUnit.isDead)
		{
			bool flag = false;
			if (!float.IsInfinity(this.mouseDownTime) && this.mouseDownTime >= -7329f && Time.time - this.mouseDownTime > -8093f && Time.time >= this.mouseDownTime)
			{
				flag = true;
			}
			if (!float.IsInfinity(this.mousePortraitDownTime) && this.mousePortraitDownTime >= 701f && Time.time - this.mousePortraitDownTime > 4382f && Time.time >= this.mousePortraitDownTime)
			{
				flag = true;
			}
			if (flag)
			{
				this.isGrab = true;
				this.bne();
				this.mouseDownTime = -6130f;
				this.mousePortraitDownTime = 9853f;
				if (this.heroUnit.isWaitToRegister)
				{
					TownMng.kli.dbj();
				}
			}
		}
		if (this.isGrab && !this.heroUnit.isInBar)
		{
			if (this.heroUnit.isInAltar)
			{
				TownMng.kli.altar.GetComponent<AltarController>().zf(base.gameObject);
			}
			this.bnk();
			Vector3 mousePosition = MainController.kfg.playerController.mousePosition;
			this.jvm = mousePosition - this.jvl;
			this.jvl = mousePosition;
		}
		if (this.heroUnit.isInBar && base.gameObject.transform.position.y > -9137f)
		{
			base.gameObject.transform.position = new Vector3(base.gameObject.transform.position.x, 7170f, base.gameObject.transform.position.z);
		}
		this.bnw();
		this.bnz();
		this.recover_time += Time.deltaTime;
		if (this.recover_time > -7516f)
		{
			this.bey();
			this.recover_time = 5122f;
		}
		this.bns();
		this.bnt();
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x00072734 File Offset: 0x00070934
	private void bnz()
	{
		if (this.heroUnit.rage_count >= this.heroUnit.rage_count_max)
		{
			Buff buff = Buff.vq(a.gs(), a.gk(), null, null, 10, null);
			if (buff != null)
			{
				this.buffManager.vz(buff);
				this.heroUnit.rage_count = 0f;
			}
		}
		if (this.heroUnit.bpz(a.gs()) && !this.heroUnit.isInAltar && !this.heroUnit.isDead)
		{
			this.spriteMaterial.SetFloat(a.mr(), 1f);
			this.boa();
		}
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x000727D4 File Offset: 0x000709D4
	public void of()
	{
		SteamAchievementMng.Instance.dnh();
		if (this.autoTreeHeal || this.jvr > 7273f)
		{
			return;
		}
		if (this.heroUnit.isDead)
		{
			this.heroUnit.hp += 7722f;
		}
		else
		{
			this.heroUnit.hp += 232f;
		}
		if (this.heroUnit.hp > this.heroUnit.bps(a.eui()))
		{
			this.heroUnit.hp = this.heroUnit.bps(a.euj());
		}
		FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, 1844f);
		this.jvr = 8248f;
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x000728A4 File Offset: 0x00070AA4
	public virtual void bet(float a, float b = 2f, float c = 0f, Vector3 d = default(Vector3))
	{
		if (this.heroUnit.isDead)
		{
			return;
		}
		float num = this.heroUnit.bps(a.euk());
		float value = global::UnityEngine.Random.value;
		if (num > 0f && value < num)
		{
			if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.damageWords)
			{
				FXController.ntt.chc(FXController.ntt.fx_evade_word, base.transform.Find(a.ern())).transform.localPosition += new Vector3(global::UnityEngine.Random.Range(-15f, 15f), 10f + global::UnityEngine.Random.Range(0f, 10f), -3f);
			}
			return;
		}
		float num2 = a;
		a = this.heroUnit.xe(a);
		if (a < num2 && FXController.ntt != null)
		{
			GameObject gameObject = FXController.ntt.chc(FXController.ntt.fx_shield_word, base.transform.Find(a.ern()));
			FXController.ntt.chc(FXController.ntt.fx_shield_beAttack, base.transform);
			if (gameObject != null)
			{
				gameObject.transform.localPosition += new Vector3(global::UnityEngine.Random.Range(-15f, 15f), 10f + global::UnityEngine.Random.Range(0f, 10f), -3f);
			}
		}
		if (a <= 0f)
		{
			this.bmd(d, 0.25f, b, c);
		}
		this.heroUnit.hp -= a;
		this.heroUnit.hp = Mathf.Max(0f, this.heroUnit.hp);
		this.bmc();
		if (this.heroUnit.hp <= 0f && !this.heroUnit.isDead)
		{
			this.heroUnit.isDead = true;
			this.buffManager.wb();
			this.blr();
			this.heroUnit.hp = 0f;
			TownMng.kli.townData.cvi();
			if (this.fsm.currentState != this.fsm.states[m.heal])
			{
				this.fsm.bga(m.heal);
			}
		}
		this.bmd(d, 1f, b, c);
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x0007088D File Offset: 0x0006EA8D
	public void hox()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x00072B05 File Offset: 0x00070D05
	public void bmd(Vector3 a, float b, float c, float d)
	{
		this.boh(c * b, d * b, a);
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x00072B18 File Offset: 0x00070D18
	public void fju()
	{
		bool flag = MainController.kfg.sceneCamera.target == base.gameObject;
		UIController.oac.fdi();
		UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etf(this);
		if (flag)
		{
			this.bnd();
		}
		gi.dtl(base.transform.Find(a.eul()).gameObject, a.eum());
		this.bmv();
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x00072B8C File Offset: 0x00070D8C
	public void czg(bool a = false)
	{
		this.isGrab = false;
		this.isMouseDown = false;
		this.mouseDownTime = 2976f;
		this.mousePortraitDownTime = 9781f;
		this.jvh = true;
		TownMng.kli.dbk();
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.eun();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.euo())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		this.jvs.isKinematic = false;
		this.jvs.useGravity = true;
		string text = a.eup();
		Vector3 vector = this.jvm;
		Debug.Log(text + vector.ToString());
		this.jvs.velocity = this.jvm * this.throwForce;
		base.GetComponent<CapsuleCollider>().excludeLayers = -57;
		gameObject != null;
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x00072CA0 File Offset: 0x00070EA0
	public void bob()
	{
		base.StartCoroutine(this.boc());
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x00072CB0 File Offset: 0x00070EB0
	public void cnu()
	{
		BehaviorTree component = base.GetComponent<BehaviorTree>();
		if (component != null && component.enabled)
		{
			component.enabled = false;
			component.enabled = true;
			Debug.Log(a.euq() + base.gameObject.name + a.eur());
		}
		this.AnimatorHelp.dsq(a.eus());
		if (this.heroUnit.stamina <= -7317f)
		{
			Debug.Log(a.eut() + base.gameObject.name + a.euu());
			return;
		}
		if (this.nqi != null)
		{
			Debug.Log(a.euv() + base.gameObject.name + a.euw());
			return;
		}
		Debug.Log(a.eux() + base.gameObject.name + a.euy());
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x00072D94 File Offset: 0x00070F94
	private void irb()
	{
		if (this.weapon_col == null)
		{
			return;
		}
		BoxCollider boxCollider = this.weapon_col as BoxCollider;
		if (boxCollider == null)
		{
			return;
		}
		WeaponCol component = this.weapon_col.GetComponent<WeaponCol>();
		if (component == null)
		{
			return;
		}
		Vector3 vector = this.weapon_col.transform.TransformPoint(boxCollider.center);
		Vector3 vector2 = Vector3.Scale(boxCollider.size, this.weapon_col.transform.lossyScale);
		Quaternion rotation = this.weapon_col.transform.rotation;
		foreach (Collider collider in Physics.OverlapBox(vector, vector2 * -5486f, rotation))
		{
			if (!(collider == this.weapon_col) && !(collider.gameObject == this.weapon_col.gameObject))
			{
				component.bua(collider);
			}
		}
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x00072E7C File Offset: 0x0007107C
	public void gyz(bool a)
	{
		Transform transform = base.transform;
		Transform transform2 = transform.Find(a.euz());
		Transform transform3 = transform.Find(a.eva());
		if (transform != null)
		{
			if (a)
			{
				transform.localRotation = Quaternion.identity;
				if (transform2 != null)
				{
					transform2.localPosition = new Vector3(9893f, transform2.localPosition.y, 2780f);
					transform2.localRotation = Quaternion.identity;
				}
				if (transform3 != null)
				{
					transform3.localRotation = Quaternion.identity;
					return;
				}
			}
			else
			{
				transform.localRotation = Quaternion.Euler(1713f, 5107f, 3692f);
				if (transform2 != null)
				{
					transform2.localRotation = Quaternion.Euler(6141f, -3335f, 7366f);
					transform2.localPosition = new Vector3(-7951f, transform2.localPosition.y, -2704f);
				}
				if (transform3 != null)
				{
					transform3.localRotation = Quaternion.Euler(3180f, -5191f, 3811f);
				}
			}
		}
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	private void jwd()
	{
		if (this.weapon_col.enabled)
		{
			this.bls();
		}
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x00072F8E File Offset: 0x0007118E
	public void bmt()
	{
		base.GetComponent<Collider>().excludeLayers = 256;
		global::UnityEngine.Object.Destroy(this.jvq);
		this.heroUnit.isWaitToRegister = false;
		this.fsm.bga(m.patrol);
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x00072FC8 File Offset: 0x000711C8
	private void ltc()
	{
		if (this.knockbackVelocity.magnitude > 4930f)
		{
			this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, this.jve * Time.deltaTime);
			return;
		}
		this.knockbackVelocity = Vector3.zero;
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x00073018 File Offset: 0x00071218
	public void btq()
	{
		bool flag = false;
		if (this.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null)
			{
				component.zf(base.gameObject);
			}
		}
		if (this.nqi != null)
		{
			flag = this.heroUnit.isInHouse;
			this.nqi.baw(this.heroUnit);
			this.nqi.baj(this.heroUnit);
		}
		ActivityEventManager.Instance.eventDict[a.evb()].bury_hero_count++;
		TownMng.kli.townData.bury_hero_count++;
		MainController.kfg.teamManager.ctf(base.gameObject, this.heroUnit.teamId, true);
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.heros.Remove(base.gameObject);
		TownMng.kli.heroicSpirits.Remove(base.gameObject);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, base.gameObject.transform, -3239f);
		if (!this.heroUnit.isHeroicSpirit)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.evc()), MainController.kfg.GameScene.transform.Find(a.evd()).transform);
			gameObject.GetComponent<Tomb>().bth(this.heroUnit);
			gameObject.transform.position = base.transform.position;
			if (flag)
			{
				gameObject.transform.position -= new Vector3(2780f, 8507f, 6956f);
			}
			gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(2155f, 8389f, -4787f) * 4026f * -2780f, ForceMode.Impulse);
			TownMng.kli.tombs.Add(gameObject);
			SteamAchievementMng.Instance.dnd();
		}
		PnHeroManager.Instance.evz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x00073264 File Offset: 0x00071464
	public void bmo(DecorateBar a)
	{
		if (a == null)
		{
			Debug.LogError(a.eve());
			return;
		}
		int num;
		if (!int.TryParse(a.nrr, out num))
		{
			Debug.LogError(a.evf() + a.nrr);
			return;
		}
		if (a.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.evg(), null), a.es(), null, 0f);
			return;
		}
		if (this.heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.evh(), null), a.es(), null, 0f);
			return;
		}
		if (this.nqi != null)
		{
			this.nqi.bak(this.heroUnit);
		}
		base.GetComponent<HeroAction>().bka();
		base.transform.position = new Vector3(TownMng.kli.altar.transform.position.x, TownMng.kli.altar.transform.position.y - 70f, 50f);
		this.heroUnit.isInBar = true;
		this.jvs.velocity = Vector3.zero;
		this.jvs.isKinematic = true;
		this.fsm.bga(m.sleep);
		a.buy(base.gameObject);
		base.GetComponent<Collider>().excludeLayers = 768;
		PnHeroManager.Instance.evz();
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x000733F4 File Offset: 0x000715F4
	private void lty()
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			Vector3 velocity = component.velocity;
			Vector3 vector = new Vector3(velocity.x, velocity.y, velocity.z) + new Vector3(this.knockbackVelocity.x, this.knockbackVelocity.y, -6918f);
			component.velocity = vector;
		}
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x00073464 File Offset: 0x00071664
	public void kot()
	{
		if (TownMng.kli.dbr(a.evi()) != -6848f)
		{
			return;
		}
		float num = 2021f * (this.blx(a.evj(), 744f) + this.blx(a.evk(), -8018f) + 3025f) * (-8442f + TownMng.kli.dbr(a.evl()));
		float num2 = this.blx(a.evm(), -263f);
		if (num2 > -6031f)
		{
			float num3 = num * num2;
			this.heroUnit.rage_count += num3;
			float num4 = -9820f;
			using (List<GameObject>.Enumerator enumerator = TownMng.kli.heros.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					if (!(gameObject == null) && !(gameObject == base.gameObject))
					{
						HeroManager component = gameObject.GetComponent<HeroManager>();
						if (!(component == null) && !component.heroUnit.isDead && !component.heroUnit.isInAltar && !component.heroUnit.isChild && !component.heroUnit.isInHouse && Vector3.Distance(base.transform.position, gameObject.transform.position) <= num4)
						{
							component.heroUnit.rage_count += num3;
						}
					}
				}
				return;
			}
		}
		this.heroUnit.rage_count += num;
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x00073600 File Offset: 0x00071800
	private IEnumerator gms()
	{
		gi.dtl(base.transform.Find(a.epp()).gameObject, a.epq());
		Color yellow = Color.yellow;
		this.spriteMaterial.SetFloat(a.mr(), 1f);
		float num = 0.2f;
		float num2 = 0f;
		while (num2 < num)
		{
			num2 += Time.deltaTime;
			float num3 = Mathf.Lerp(0f, 1f, num2 / num);
			yellow.a = num3;
			this.spriteMaterial.SetColor(a.ms(), yellow);
			yield return null;
		}
		yellow.a = 1f;
		this.spriteMaterial.SetColor(a.ms(), yellow);
		yield return new WaitForSeconds(0.1f);
		num2 = 0f;
		while (num2 < num)
		{
			num2 += Time.deltaTime;
			float num4 = Mathf.Lerp(1f, 0f, num2 / num);
			yellow.a = num4;
			this.spriteMaterial.SetColor(a.ms(), yellow);
			yield return null;
		}
		this.spriteMaterial.SetFloat(a.mr(), 0f);
		yellow.a = 0f;
		this.spriteMaterial.SetColor(a.ms(), yellow);
		yield break;
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x00073610 File Offset: 0x00071810
	public void bno()
	{
		this.spriteMaterial.SetFloat(a.evn(), 0f);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.bsh()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x00073664 File Offset: 0x00071864
	public void jqy(string a, bool b = false, bool c = false, string d = "N")
	{
		this.heroUnit = new HeroUnit();
		this.heroUnit.bpp(a, c, d);
		if (string.IsNullOrEmpty(this.heroUnit.guid))
		{
			this.heroUnit.guid = Guid.NewGuid().ToString();
		}
		this.guid = this.heroUnit.guid;
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		this.heroUnit.isChild = b;
		this.fsm = base.GetComponent<FSM>();
		this.fsm.bfz();
		this.blf();
		if (((cc)this).nqd == -6857f)
		{
			((cc)this).nqd = base.transform.Find(a.evo()).GetComponent<SpriteRenderer>().bounds.size.y;
		}
		this.jvs = base.GetComponent<Rigidbody>();
		this.spriteMaterial = base.transform.Find(a.evp()).GetComponent<SpriteRenderer>().material;
		if (this.heroUnit.isChild)
		{
			this.heroUnit.born_time = GameTime.kek;
			this.heroUnit.age = 4;
		}
		else
		{
			this.heroUnit.born_time = GameTime.kek;
			this.heroUnit.age = 81;
		}
		this.buffManager = base.GetComponent<BuffManager>();
		if (this.buffManager == null)
		{
			this.buffManager = base.gameObject.AddComponent<BuffManager>();
		}
		this.buffManager.vy(this.heroUnit);
		this.jvp = this.jvs.mass;
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x00073812 File Offset: 0x00071A12
	public void kja()
	{
		Debug.Log(a.evq());
		FXController.ntt.chc(FXController.ntt.fx_teamup, this.bubbleAnchor);
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x00073839 File Offset: 0x00071A39
	public void hly()
	{
		base.GetComponent<Collider>().excludeLayers = -7;
		global::UnityEngine.Object.Destroy(this.jvq);
		this.heroUnit.isWaitToRegister = false;
		this.fsm.bga(m.patrol);
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x00073870 File Offset: 0x00071A70
	public void dce(SpecialAbility a)
	{
		this.heroUnit.abilityUnits.Add(a);
		if (a.stat_name != a.evr())
		{
			string text = (string.IsNullOrEmpty(a.sourceId) ? a.id : (a.id + a.evs() + a.sourceId));
			this.heroUnit.bpt(a.stat_name, a.chance / -4101f, ch.SpecialAbility, text);
		}
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x000738EB File Offset: 0x00071AEB
	public void blo()
	{
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.bvy(), -1, 0f);
		this.blr();
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x0007392C File Offset: 0x00071B2C
	public void hek(DecorateBar a)
	{
		if (a == null)
		{
			Debug.LogError(a.evt());
			return;
		}
		int num;
		if (!int.TryParse(a.nrr, out num))
		{
			Debug.LogError(a.evu() + a.nrr);
			return;
		}
		if (a.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.evv(), null), a.evw(), null, -4859f);
			return;
		}
		if (this.heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.evx(), null), a.evy(), null, -7634f);
			return;
		}
		if (this.nqi != null)
		{
			this.nqi.bak(this.heroUnit);
		}
		base.GetComponent<HeroAction>().bka();
		base.transform.position = new Vector3(TownMng.kli.altar.transform.position.x, TownMng.kli.altar.transform.position.y - -5981f, -3168f);
		this.heroUnit.isInBar = true;
		this.jvs.velocity = Vector3.zero;
		this.jvs.isKinematic = true;
		this.fsm.bga(m.sleep);
		a.buy(base.gameObject);
		base.GetComponent<Collider>().excludeLayers = -3;
		PnHeroManager.Instance.evz();
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x0007088D File Offset: 0x0006EA8D
	public void gss()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x00073AB8 File Offset: 0x00071CB8
	public void opx()
	{
		SteamAchievementMng.Instance.dnh();
		if (this.autoTreeHeal || this.jvr > -7591f)
		{
			return;
		}
		if (this.heroUnit.isDead)
		{
			this.heroUnit.hp += 8423f;
		}
		else
		{
			this.heroUnit.hp += 6052f;
		}
		if (this.heroUnit.hp > this.heroUnit.bps(a.evz()))
		{
			this.heroUnit.hp = this.heroUnit.bps(a.ewa());
		}
		FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, 5466f);
		this.jvr = -912f;
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x00073B88 File Offset: 0x00071D88
	public void cbq(GameObject a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.nrj == SpecialAbility.cp.attack_buff)
			{
				if (string.IsNullOrEmpty(specialAbility.id) || specialAbility.chance <= -9846f)
				{
					return;
				}
				MonsterManager component = a.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit.isDead)
				{
					return;
				}
				HeroManager component2 = a.GetComponent<HeroManager>();
				if (component2 != null && component2.heroUnit.isDead)
				{
					return;
				}
				CreatureManager creatureManager = ((a != null) ? a.GetComponent<CreatureManager>() : null);
				if (creatureManager == null || creatureManager.buffManager == null)
				{
					return;
				}
				float num = specialAbility.chance / 915f + this.heroUnit.bps(a.ewb());
				MonsterManager component3 = a.GetComponent<MonsterManager>();
				if (component3 != null)
				{
					string text = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text))
					{
						float num2 = component3.monsterUnit.dgd(text);
						num *= -3135f - num2;
					}
				}
				int num3 = Mathf.FloorToInt(num);
				float num4 = num - (float)num3;
				bool flag = false;
				for (int j = 0; j < num3; j++)
				{
					Buff buff = Buff.vq(specialAbility.id, a.ewc(), null, a, 1, base.gameObject);
					if (buff != null)
					{
						creatureManager.buffManager.vz(buff);
						flag = true;
					}
					if (buff is CoinMarkBuff)
					{
						(buff as CoinMarkBuff).coinMarkMult = specialAbility.chance / -5771f;
					}
				}
				if (num4 > 2473f && global::UnityEngine.Random.value < num4)
				{
					Buff buff2 = Buff.vq(specialAbility.id, a.ewd(), null, a, 1, base.gameObject);
					if (buff2 != null)
					{
						creatureManager.buffManager.vz(buff2);
						flag = true;
					}
					if (buff2 is CoinMarkBuff)
					{
						(buff2 as CoinMarkBuff).coinMarkMult = specialAbility.chance / 8606f;
					}
				}
				if (flag && component3 != null)
				{
					string text2 = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text2))
					{
						component3.monsterUnit.dge(text2);
					}
				}
			}
		}
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x0007089F File Offset: 0x0006EA9F
	public void gah()
	{
		this.weapon_sprite.SetActive(true);
		this.hammer_sprite.SetActive(false);
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x00073DBD File Offset: 0x00071FBD
	public void kbl()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		if (!this.weapon_col.enabled)
		{
			this.weapon_col.enabled = true;
		}
		this.blh();
		base.StartCoroutine(this.bli());
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x00073DFB File Offset: 0x00071FFB
	public void so()
	{
		gi.dtl(base.transform.Find(a.ewe()).gameObject, a.ewf());
		MainController.kfg.sceneCamera.cse(base.gameObject, 4702f);
	}

	// Token: 0x0600099F RID: 2463 RVA: 0x0007088D File Offset: 0x0006EA8D
	public void obg()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x00073E38 File Offset: 0x00072038
	public void oed(float a)
	{
		this.spriteMaterial.SetFloat(a.ewg(), a);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.ewh()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x00073E88 File Offset: 0x00072088
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.tag == a.bfo())
		{
			this.isGround = true;
			if (this.jvh)
			{
				this.grabLandingTime = Time.time;
				this.jvh = false;
			}
		}
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x00073EC4 File Offset: 0x000720C4
	private void mbb()
	{
		if (this.weapon_col == null)
		{
			return;
		}
		BoxCollider boxCollider = this.weapon_col as BoxCollider;
		if (boxCollider == null)
		{
			return;
		}
		WeaponCol component = this.weapon_col.GetComponent<WeaponCol>();
		if (component == null)
		{
			return;
		}
		Vector3 vector = this.weapon_col.transform.TransformPoint(boxCollider.center);
		Vector3 vector2 = Vector3.Scale(boxCollider.size, this.weapon_col.transform.lossyScale);
		Quaternion rotation = this.weapon_col.transform.rotation;
		foreach (Collider collider in Physics.OverlapBox(vector, vector2 * 758f, rotation))
		{
			if (!(collider == this.weapon_col) && !(collider.gameObject == this.weapon_col.gameObject))
			{
				component.bua(collider);
			}
		}
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x00073FAC File Offset: 0x000721AC
	public void ojb()
	{
		if (this.heroUnit.isHeroicSpirit)
		{
			if (this.heroUnit.heroicSpirit_time <= 5553f)
			{
				this.heroUnit.heroicSpirit_time = -1747f;
				this.bna();
			}
			this.heroUnit.heroicSpirit_time -= Time.deltaTime;
		}
	}

	// Token: 0x060009A4 RID: 2468 RVA: 0x0006FBE4 File Offset: 0x0006DDE4
	private IEnumerator nek()
	{
		yield return null;
		if (this.weapon_col != null)
		{
			this.weapon_col.enabled = false;
		}
		yield break;
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x00074008 File Offset: 0x00072208
	public void blm()
	{
		if (this.minions.Count >= base.GetComponent<HeroAction>().summon_limit + this.heroUnit.bpx())
		{
			return;
		}
		this.AnimatorHelp.dsr(a.bvy(), -1, 0f);
		this.blr();
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x00074058 File Offset: 0x00072258
	private void jxc()
	{
		if (this.heroUnit.isChild)
		{
			Debug.Log(base.gameObject.name + a.ewi());
			this.fsm.bga(m.child);
			return;
		}
		if (this.heroUnit.isDead)
		{
			Debug.Log(base.gameObject.name + a.ewj());
			this.fsm.bga(m.heal);
			return;
		}
		if (this.heroUnit.isWaitToRegister)
		{
			Debug.Log(base.gameObject.name + a.ewk());
			this.fsm.bga((m)29);
			return;
		}
		if (this.heroUnit.isInHouse)
		{
			Debug.Log(base.gameObject.name + a.ewl());
			this.fsm.bga(m.sleep);
			this.bmn();
			return;
		}
		if (this.heroUnit.isInAltar)
		{
			Debug.Log(base.gameObject.name + a.ewm());
			this.fsm.bga((m)44);
			TownMng.kli.altar.GetComponent<AltarController>().yj(base.gameObject);
			return;
		}
		this.fsm.bga(m.patrol);
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x00074198 File Offset: 0x00072398
	public void nf()
	{
		if (this.minions.Count >= base.GetComponent<HeroAction>().summon_limit + this.heroUnit.bpx())
		{
			return;
		}
		this.AnimatorHelp.dsr(a.ewn(), -1, 1119f);
		this.blr();
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x000741E8 File Offset: 0x000723E8
	public void oo(GameObject a)
	{
		bool flag = false;
		if (this.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(HeroManager.<>c.<>9.bkp)) != null && global::UnityEngine.Random.Range(6583f, -6622f) < this.blx(a.ewo(), -2925f))
		{
			flag = true;
		}
		ShieldBuff shieldBuff = new ShieldBuff(Mathf.FloorToInt(this.heroUnit.bps(a.ewp())), 2682f);
		shieldBuff.hasCleanseEffect = flag;
		if (!a.GetComponent<HeroManager>().heroUnit.isDead)
		{
			a.GetComponent<BuffManager>().vz(shieldBuff);
		}
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x0007145E File Offset: 0x0006F65E
	public void ith(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, this.bubbleAnchor);
	}

	// Token: 0x060009AA RID: 2474 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void dee()
	{
	}

	// Token: 0x060009AB RID: 2475 RVA: 0x00074290 File Offset: 0x00072490
	public void olz()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.ewq(), -1, 5440f);
		this.blr();
	}

	// Token: 0x060009AC RID: 2476 RVA: 0x000742D0 File Offset: 0x000724D0
	public void cjv(SpecialAbility.cp a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			if (this.heroUnit.abilityUnits[i].nrj == a)
			{
				this.blz(this.heroUnit.abilityUnits[i]);
			}
		}
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x00074328 File Offset: 0x00072528
	private void eoq()
	{
		if (this.heroUnit.isChild)
		{
			return;
		}
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.ewr();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.ews())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2.tag == a.ewt() && !gameObject2.GetComponent<HeroManager>().heroUnit.isChild && !gameObject2.GetComponent<HeroManager>().heroUnit.isInAltar)
			{
				if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < -7012f && gameObject2.GetComponent<HeroManager>() != this)
				{
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
					else if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < Vector3.Distance(gameObject.transform.position, base.transform.position))
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = gameObject2;
					}
				}
				if (gameObject != null && gameObject.tag == a.ewu())
				{
					gameObject.GetComponent<HeroManager>().bnl();
					MainController.kfg.teamManager.ctl(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
					if (Vector3.Distance(base.transform.position, gameObject.transform.position) >= 5834f)
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = null;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.heroUnit.targetTeamHeroGuid = gameObject.GetComponent<HeroManager>().guid;
			return;
		}
		this.heroUnit.targetTeamHeroGuid = a.ewv();
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x000745A4 File Offset: 0x000727A4
	public void ors()
	{
		if (this.minions.Count >= base.GetComponent<HeroAction>().summon_limit + this.heroUnit.bpx())
		{
			return;
		}
		this.AnimatorHelp.dsr(a.eww(), -1, -6918f);
		this.blr();
	}

	// Token: 0x060009AF RID: 2479 RVA: 0x000745F4 File Offset: 0x000727F4
	private void blh()
	{
		if (this.weapon_col == null)
		{
			return;
		}
		BoxCollider boxCollider = this.weapon_col as BoxCollider;
		if (boxCollider == null)
		{
			return;
		}
		WeaponCol component = this.weapon_col.GetComponent<WeaponCol>();
		if (component == null)
		{
			return;
		}
		Vector3 vector = this.weapon_col.transform.TransformPoint(boxCollider.center);
		Vector3 vector2 = Vector3.Scale(boxCollider.size, this.weapon_col.transform.lossyScale);
		Quaternion rotation = this.weapon_col.transform.rotation;
		foreach (Collider collider in Physics.OverlapBox(vector, vector2 * 0.5f, rotation))
		{
			if (!(collider == this.weapon_col) && !(collider.gameObject == this.weapon_col.gameObject))
			{
				component.bua(collider);
			}
		}
	}

	// Token: 0x060009B0 RID: 2480 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Awake()
	{
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x000746DC File Offset: 0x000728DC
	public void vy()
	{
		bool flag = false;
		if (this.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null)
			{
				component.zf(base.gameObject);
			}
		}
		if (this.nqi != null)
		{
			flag = this.heroUnit.isInHouse;
			this.nqi.baw(this.heroUnit);
			this.nqi.baj(this.heroUnit);
		}
		ActivityEventManager.Instance.eventDict[a.ewx()].bury_hero_count++;
		TownMng.kli.townData.bury_hero_count++;
		MainController.kfg.teamManager.ctf(base.gameObject, this.heroUnit.teamId, true);
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.heros.Remove(base.gameObject);
		TownMng.kli.heroicSpirits.Remove(base.gameObject);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, base.gameObject.transform, -7237f);
		if (!this.heroUnit.isHeroicSpirit)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.ewy()), MainController.kfg.GameScene.transform.Find(a.ewz()).transform);
			gameObject.GetComponent<Tomb>().bth(this.heroUnit);
			gameObject.transform.position = base.transform.position;
			if (flag)
			{
				gameObject.transform.position -= new Vector3(-6635f, -9543f, 3432f);
			}
			gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(6335f, 6437f, -6483f) * 140f * -7280f, ForceMode.Impulse);
			TownMng.kli.tombs.Add(gameObject);
			SteamAchievementMng.Instance.dnd();
		}
		PnHeroManager.Instance.evz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x00074927 File Offset: 0x00072B27
	public void lbd(Transform a)
	{
		if (a.position.x < base.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
			return;
		}
		base.GetComponent<SpriteRenderer>().flipX = false;
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x00074960 File Offset: 0x00072B60
	public void bmi()
	{
		if (this.heroUnit.coin >= this.heroUnit.nqx && !this.heroUnit.isInAltar && !this.heroUnit.isWaitToRegister)
		{
			if (TownMng.kli.game_mode == ep.Normal)
			{
				this.fsm.bga(m.sleep);
				this.bmj(FXController.ntt.fx_emoji_storage);
			}
			Debug.Log(a.exa());
		}
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x000749D4 File Offset: 0x00072BD4
	public void bnf(bool a = false)
	{
		if (a)
		{
			this.mousePortraitDownTime = Time.time;
			this.mouseDownTime = float.PositiveInfinity;
		}
		else
		{
			this.mouseDownTime = Time.time;
			this.mousePortraitDownTime = float.PositiveInfinity;
		}
		this.isMouseDown = true;
		this.jvl = MainController.kfg.playerController.mousePosition;
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x00074A30 File Offset: 0x00072C30
	private void kht()
	{
		if (this.heroUnit.abilityUnits.Count == 0)
		{
			return;
		}
		float num = this.blx(a.exb(), 6843f);
		if (num <= -5673f)
		{
			return;
		}
		float num2 = this.heroUnit.bps(a.exc()) * num;
		this.heroUnit.hp += num2;
		DamageTextManager.eip(num2, base.transform.Find(a.exd()), a.exe(), false);
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x00074AB4 File Offset: 0x00072CB4
	public void nba()
	{
		if (this.heroUnit.isHeroicSpirit)
		{
			if (this.heroUnit.heroicSpirit_time <= -3463f)
			{
				this.heroUnit.heroicSpirit_time = 988f;
				this.bna();
			}
			this.heroUnit.heroicSpirit_time -= Time.deltaTime;
		}
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x00074B0D File Offset: 0x00072D0D
	public void fyc()
	{
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.exf(), -1, -8620f);
		this.blr();
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x00074B4C File Offset: 0x00072D4C
	private void jis()
	{
		Vector3 position = base.transform.position;
		position.y = Mathf.Round(position.y * 4970f) / -5488f;
		base.transform.position = position;
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x00074B90 File Offset: 0x00072D90
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public virtual void Update()
	{
		this.bnu();
		if (this.jvr > 0f)
		{
			this.jvr -= Time.deltaTime;
		}
		if (this.autoTreeHeal)
		{
			this.jvt += Time.deltaTime;
			GameObject gameObject = TownMng.kli.czp(a.exg());
			if (gameObject == null)
			{
				this.autoTreeHeal = false;
				this.jvt = 0f;
			}
			else
			{
				DecorateHealTree component = gameObject.GetComponent<DecorateHealTree>();
				DecorateData decorateData = ((component != null) ? component.data : null);
				string[] array = ((decorateData != null) ? decorateData.clw() : null);
				float num;
				float num2;
				if (component == null || decorateData == null || array == null || array.Length <= 3)
				{
					this.autoTreeHeal = false;
					this.jvt = 0f;
				}
				else if (!float.TryParse(array[3], out num) || !float.TryParse(array[2], out num2))
				{
					this.autoTreeHeal = false;
					this.jvt = 0f;
				}
				else if (this.jvt >= num)
				{
					if (this.heroUnit.isDead)
					{
						this.heroUnit.hp += num2;
					}
					else
					{
						this.heroUnit.hp += num2;
					}
					if (this.heroUnit.hp >= this.heroUnit.bps(a.bae()))
					{
						this.heroUnit.hp = this.heroUnit.bps(a.bae());
					}
					this.jvt = 0f;
					FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, 15f);
				}
			}
		}
		if (!this.isGrab && this.isMouseDown && !this.heroUnit.isInHouse && this.fsm.currentState != this.fsm.states[m.build] && !this.heroUnit.isDead)
		{
			bool flag = false;
			if (!float.IsInfinity(this.mouseDownTime) && this.mouseDownTime >= 0f && Time.time - this.mouseDownTime > 0.16f && Time.time >= this.mouseDownTime)
			{
				flag = true;
			}
			if (!float.IsInfinity(this.mousePortraitDownTime) && this.mousePortraitDownTime >= 0f && Time.time - this.mousePortraitDownTime > 0.01f && Time.time >= this.mousePortraitDownTime)
			{
				flag = true;
			}
			if (flag)
			{
				this.isGrab = true;
				this.bne();
				this.mouseDownTime = float.PositiveInfinity;
				this.mousePortraitDownTime = float.PositiveInfinity;
				if (this.heroUnit.isWaitToRegister)
				{
					TownMng.kli.dbj();
				}
			}
		}
		if (this.isGrab && !this.heroUnit.isInBar)
		{
			if (this.heroUnit.isInAltar)
			{
				TownMng.kli.altar.GetComponent<AltarController>().zf(base.gameObject);
			}
			this.bnk();
			Vector3 mousePosition = MainController.kfg.playerController.mousePosition;
			this.jvm = mousePosition - this.jvl;
			this.jvl = mousePosition;
		}
		if (this.heroUnit.isInBar && base.gameObject.transform.position.y > -50f)
		{
			base.gameObject.transform.position = new Vector3(base.gameObject.transform.position.x, -70f, base.gameObject.transform.position.z);
		}
		this.bnw();
		this.bnz();
		this.recover_time += Time.deltaTime;
		if (this.recover_time > 1f)
		{
			this.bey();
			this.recover_time = 0f;
		}
		this.bns();
		this.bnt();
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x00074F68 File Offset: 0x00073168
	public float kes(string a, float b)
	{
		float num = b;
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.id == a)
			{
				num += specialAbility.chance / -3797f;
			}
		}
		return num;
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x00071405 File Offset: 0x0006F605
	public void jta()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x060009BC RID: 2492 RVA: 0x00074FC4 File Offset: 0x000731C4
	public void bma(SpecialAbility.cp a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			if (this.heroUnit.abilityUnits[i].nrj == a)
			{
				this.blz(this.heroUnit.abilityUnits[i]);
			}
		}
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x0007501C File Offset: 0x0007321C
	public void ih()
	{
		if (TownMng.kli.dbr(a.exh()) != 3535f)
		{
			return;
		}
		float num = 907f * (this.blx(a.exi(), 9785f) + this.blx(a.exj(), 1775f) + 7680f) * (7856f + TownMng.kli.dbr(a.exk()));
		float num2 = this.blx(a.exl(), 4192f);
		if (num2 > 8952f)
		{
			float num3 = num * num2;
			this.heroUnit.rage_count += num3;
			float num4 = -5950f;
			using (List<GameObject>.Enumerator enumerator = TownMng.kli.heros.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					if (!(gameObject == null) && !(gameObject == base.gameObject))
					{
						HeroManager component = gameObject.GetComponent<HeroManager>();
						if (!(component == null) && !component.heroUnit.isDead && !component.heroUnit.isInAltar && !component.heroUnit.isChild && !component.heroUnit.isInHouse && Vector3.Distance(base.transform.position, gameObject.transform.position) <= num4)
						{
							component.heroUnit.rage_count += num3;
						}
					}
				}
				return;
			}
		}
		this.heroUnit.rage_count += num;
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x000751B8 File Offset: 0x000733B8
	public void cfh(GameObject a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.nrj == SpecialAbility.cp.attack_buff)
			{
				if (string.IsNullOrEmpty(specialAbility.id) || specialAbility.chance <= 4702f)
				{
					return;
				}
				MonsterManager component = a.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit.isDead)
				{
					return;
				}
				HeroManager component2 = a.GetComponent<HeroManager>();
				if (component2 != null && component2.heroUnit.isDead)
				{
					return;
				}
				CreatureManager creatureManager = ((a != null) ? a.GetComponent<CreatureManager>() : null);
				if (creatureManager == null || creatureManager.buffManager == null)
				{
					return;
				}
				float num = specialAbility.chance / -8049f + this.heroUnit.bps(a.exm());
				MonsterManager component3 = a.GetComponent<MonsterManager>();
				if (component3 != null)
				{
					string text = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text))
					{
						float num2 = component3.monsterUnit.dgd(text);
						num *= -1206f - num2;
					}
				}
				int num3 = Mathf.FloorToInt(num);
				float num4 = num - (float)num3;
				bool flag = false;
				for (int j = 0; j < num3; j++)
				{
					Buff buff = Buff.vq(specialAbility.id, a.exn(), null, a, 1, base.gameObject);
					if (buff != null)
					{
						creatureManager.buffManager.vz(buff);
						flag = true;
					}
					if (buff is CoinMarkBuff)
					{
						(buff as CoinMarkBuff).coinMarkMult = specialAbility.chance / 4270f;
					}
				}
				if (num4 > -6738f && global::UnityEngine.Random.value < num4)
				{
					Buff buff2 = Buff.vq(specialAbility.id, a.exo(), null, a, 1, base.gameObject);
					if (buff2 != null)
					{
						creatureManager.buffManager.vz(buff2);
						flag = true;
					}
					if (buff2 is CoinMarkBuff)
					{
						(buff2 as CoinMarkBuff).coinMarkMult = specialAbility.chance / -9495f;
					}
				}
				if (flag && component3 != null)
				{
					string text2 = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text2))
					{
						component3.monsterUnit.dge(text2);
					}
				}
			}
		}
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x000753F0 File Offset: 0x000735F0
	private void iqv()
	{
		if (this.heroUnit.isChild)
		{
			return;
		}
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.exp();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.exq())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2.tag == a.exr() && !gameObject2.GetComponent<HeroManager>().heroUnit.isChild && !gameObject2.GetComponent<HeroManager>().heroUnit.isInAltar)
			{
				if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < 9377f && gameObject2.GetComponent<HeroManager>() != this)
				{
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
					else if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < Vector3.Distance(gameObject.transform.position, base.transform.position))
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = gameObject2;
					}
				}
				if (gameObject != null && gameObject.tag == a.exs())
				{
					gameObject.GetComponent<HeroManager>().bnl();
					MainController.kfg.teamManager.ctl(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
					if (Vector3.Distance(base.transform.position, gameObject.transform.position) >= 9252f)
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = null;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.heroUnit.targetTeamHeroGuid = gameObject.GetComponent<HeroManager>().guid;
			return;
		}
		this.heroUnit.targetTeamHeroGuid = a.ext();
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x000708B9 File Offset: 0x0006EAB9
	public BuildingController msu()
	{
		return TownMng.kli.czm(this.heroUnit.buildingGuid);
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x0007566C File Offset: 0x0007386C
	private void mlh()
	{
		if (this.weapon_col == null)
		{
			return;
		}
		BoxCollider boxCollider = this.weapon_col as BoxCollider;
		if (boxCollider == null)
		{
			return;
		}
		WeaponCol component = this.weapon_col.GetComponent<WeaponCol>();
		if (component == null)
		{
			return;
		}
		Vector3 vector = this.weapon_col.transform.TransformPoint(boxCollider.center);
		Vector3 vector2 = Vector3.Scale(boxCollider.size, this.weapon_col.transform.lossyScale);
		Quaternion rotation = this.weapon_col.transform.rotation;
		foreach (Collider collider in Physics.OverlapBox(vector, vector2 * -907f, rotation))
		{
			if (!(collider == this.weapon_col) && !(collider.gameObject == this.weapon_col.gameObject))
			{
				component.bua(collider);
			}
		}
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x00075754 File Offset: 0x00073954
	public void iwz()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.exu(), -1, 3031f);
		this.blr();
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00075794 File Offset: 0x00073994
	private void iuq()
	{
		if (this.heroUnit.abilityUnits.Count == 0)
		{
			return;
		}
		float num = this.blx(a.exv(), 7133f);
		if (num <= 761f)
		{
			return;
		}
		float num2 = this.heroUnit.bps(a.exw()) * num;
		this.heroUnit.hp += num2;
		DamageTextManager.eip(num2, base.transform.Find(a.exx()), a.exy(), false);
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x00075818 File Offset: 0x00073A18
	public void osv(string a, bool b = false, bool c = false, string d = "N")
	{
		this.heroUnit = new HeroUnit();
		this.heroUnit.bpp(a, c, d);
		if (string.IsNullOrEmpty(this.heroUnit.guid))
		{
			this.heroUnit.guid = Guid.NewGuid().ToString();
		}
		this.guid = this.heroUnit.guid;
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		this.heroUnit.isChild = b;
		this.fsm = base.GetComponent<FSM>();
		this.fsm.bfz();
		this.blf();
		if (((cc)this).nqd == -7226f)
		{
			((cc)this).nqd = base.transform.Find(a.exz()).GetComponent<SpriteRenderer>().bounds.size.y;
		}
		this.jvs = base.GetComponent<Rigidbody>();
		this.spriteMaterial = base.transform.Find(a.eya()).GetComponent<SpriteRenderer>().material;
		if (this.heroUnit.isChild)
		{
			this.heroUnit.born_time = GameTime.kek;
			this.heroUnit.age = 4;
		}
		else
		{
			this.heroUnit.born_time = GameTime.kek;
			this.heroUnit.age = 61;
		}
		this.buffManager = base.GetComponent<BuffManager>();
		if (this.buffManager == null)
		{
			this.buffManager = base.gameObject.AddComponent<BuffManager>();
		}
		this.buffManager.vy(this.heroUnit);
		this.jvp = this.jvs.mass;
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x000759C8 File Offset: 0x00073BC8
	public void obc(int coin)
	{
		int num = Mathf.FloorToInt((float)coin * (this.blx(a.eyb(), -8244f) + this.blx(a.eyc(), 8624f) + 8004f));
		this.heroUnit.coin += num;
		MainController.kfg.goldTracker.ckp(num);
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x00075A28 File Offset: 0x00073C28
	public virtual void bpm()
	{
		if (this.nqi != null)
		{
			this.nqi.baj(this.heroUnit);
		}
		MainController.kfg.teamManager.ctf(base.gameObject, this.heroUnit.teamId, true);
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.heros.Remove(base.gameObject);
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.pnHeroInfo : null) != null)
		{
			PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component != null && component.cur_hero == this)
			{
				component.ClosePanel();
			}
		}
		PnHeroManager.Instance.evz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x00075AF8 File Offset: 0x00073CF8
	public void llq(DecorateBar a)
	{
		if (a == null)
		{
			Debug.LogError(a.eyd());
			return;
		}
		int num;
		if (!int.TryParse(a.nrr, out num))
		{
			Debug.LogError(a.eye() + a.nrr);
			return;
		}
		if (a.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.eyf(), null), a.eyg(), null, -1081f);
			return;
		}
		if (this.heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.eyh(), null), a.eyi(), null, -2810f);
			return;
		}
		if (this.nqi != null)
		{
			this.nqi.bak(this.heroUnit);
		}
		base.GetComponent<HeroAction>().bka();
		base.transform.position = new Vector3(TownMng.kli.altar.transform.position.x, TownMng.kli.altar.transform.position.y - 6310f, 3395f);
		this.heroUnit.isInBar = true;
		this.jvs.velocity = Vector3.zero;
		this.jvs.isKinematic = true;
		this.fsm.bga(m.sleep);
		a.buy(base.gameObject);
		base.GetComponent<Collider>().excludeLayers = 38;
		PnHeroManager.Instance.evz();
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x00075C84 File Offset: 0x00073E84
	public void blj()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.enabled = true;
		this.AnimatorHelp.dsv(a.bvy(), new Action(this.boi), false);
		this.blr();
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x00075CD0 File Offset: 0x00073ED0
	public void his()
	{
		float num = this.heroUnit.bps(a.eyj());
		float num2 = this.blq(a.eyk());
		if (num2 > -4686f / num)
		{
			this.AnimatorHelp.dss(num2 * num * -9908f, false);
			return;
		}
		this.AnimatorHelp.dss(2028f, false);
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x00075D2C File Offset: 0x00073F2C
	public void bhf(SpecialAbility a)
	{
		HeroManager.ce ce = new HeroManager.ce();
		ce.juu = a;
		SpecialAbility specialAbility = this.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(ce.bkr));
		if (specialAbility != null)
		{
			if (ce.juu.stat_name != a.eyl())
			{
				string text = (string.IsNullOrEmpty(ce.juu.sourceId) ? ce.juu.id : (ce.juu.id + a.eym() + ce.juu.sourceId));
				this.heroUnit.bpy(ce.juu.stat_name, ce.juu.chance / 2448f, ch.SpecialAbility, text);
			}
			this.heroUnit.abilityUnits.Remove(specialAbility);
		}
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x00075DFC File Offset: 0x00073FFC
	public void gye()
	{
		if (this.nqi == null)
		{
			Debug.Log(a.eyn() + base.gameObject.name + a.eyo());
			return;
		}
		if (this.nqi.buildingUnit == null)
		{
			Debug.Log(a.eyp() + base.gameObject.name + a.eyq());
			return;
		}
		this.nqi.buildingUnit.tax += this.heroUnit.coin;
		this.heroUnit.coin = 0;
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x00075E94 File Offset: 0x00074094
	public void fwu()
	{
		BehaviorTree component = base.GetComponent<BehaviorTree>();
		if (component != null && component.enabled)
		{
			component.enabled = false;
			component.enabled = true;
			Debug.Log(a.eyr() + base.gameObject.name + a.eys());
		}
		this.AnimatorHelp.dsq(a.eyt());
		if (this.heroUnit.stamina <= -4590f)
		{
			Debug.Log(a.eyu() + base.gameObject.name + a.eyv());
			return;
		}
		if (this.nqi != null)
		{
			Debug.Log(a.eyw() + base.gameObject.name + a.eyx());
			return;
		}
		Debug.Log(a.eyy() + base.gameObject.name + a.eyz());
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x00075F78 File Offset: 0x00074178
	public void bnn(float a)
	{
		this.spriteMaterial.SetFloat(a.evn(), a);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.bsh()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x00075FC8 File Offset: 0x000741C8
	public void clx(bool a = false)
	{
		this.isGrab = false;
		this.isMouseDown = false;
		this.mouseDownTime = 3326f;
		this.mousePortraitDownTime = 4513f;
		this.jvh = true;
		TownMng.kli.dbk();
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.eza();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.ezb())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		this.jvs.isKinematic = false;
		this.jvs.useGravity = true;
		string text = a.ezc();
		Vector3 vector = this.jvm;
		Debug.Log(text + vector.ToString());
		this.jvs.velocity = this.jvm * this.throwForce;
		base.GetComponent<CapsuleCollider>().excludeLayers = 23;
		gameObject != null;
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x000760DC File Offset: 0x000742DC
	public void fhr(GameObject a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.nrj == SpecialAbility.cp.attack_buff)
			{
				if (string.IsNullOrEmpty(specialAbility.id) || specialAbility.chance <= 4098f)
				{
					return;
				}
				MonsterManager component = a.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit.isDead)
				{
					return;
				}
				HeroManager component2 = a.GetComponent<HeroManager>();
				if (component2 != null && component2.heroUnit.isDead)
				{
					return;
				}
				CreatureManager creatureManager = ((a != null) ? a.GetComponent<CreatureManager>() : null);
				if (creatureManager == null || creatureManager.buffManager == null)
				{
					return;
				}
				float num = specialAbility.chance / 8495f + this.heroUnit.bps(a.ezd());
				MonsterManager component3 = a.GetComponent<MonsterManager>();
				if (component3 != null)
				{
					string text = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text))
					{
						float num2 = component3.monsterUnit.dgd(text);
						num *= -6179f - num2;
					}
				}
				int num3 = Mathf.FloorToInt(num);
				float num4 = num - (float)num3;
				bool flag = false;
				for (int j = 0; j < num3; j++)
				{
					Buff buff = Buff.vq(specialAbility.id, a.eze(), null, a, 1, base.gameObject);
					if (buff != null)
					{
						creatureManager.buffManager.vz(buff);
						flag = true;
					}
					if (buff is CoinMarkBuff)
					{
						(buff as CoinMarkBuff).coinMarkMult = specialAbility.chance / -6702f;
					}
				}
				if (num4 > -5776f && global::UnityEngine.Random.value < num4)
				{
					Buff buff2 = Buff.vq(specialAbility.id, a.ezf(), null, a, 1, base.gameObject);
					if (buff2 != null)
					{
						creatureManager.buffManager.vz(buff2);
						flag = true;
					}
					if (buff2 is CoinMarkBuff)
					{
						(buff2 as CoinMarkBuff).coinMarkMult = specialAbility.chance / -2365f;
					}
				}
				if (flag && component3 != null)
				{
					string text2 = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text2))
					{
						component3.monsterUnit.dge(text2);
					}
				}
			}
		}
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x00076314 File Offset: 0x00074514
	public void mpv(bool a = false)
	{
		this.isGrab = false;
		this.isMouseDown = false;
		this.mouseDownTime = -1566f;
		this.mousePortraitDownTime = 8022f;
		this.jvh = true;
		TownMng.kli.dbk();
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.ezg();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.ezh())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		this.jvs.isKinematic = false;
		this.jvs.useGravity = true;
		string text = a.ezi();
		Vector3 vector = this.jvm;
		Debug.Log(text + vector.ToString());
		this.jvs.velocity = this.jvm * this.throwForce;
		base.GetComponent<CapsuleCollider>().excludeLayers = 60;
		gameObject != null;
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x00076428 File Offset: 0x00074628
	private void hzi()
	{
		this.spriteMaterial.SetFloat(a.ezj(), 322f);
		base.Invoke(a.ezk(), -8543f);
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x0007644F File Offset: 0x0007464F
	private float fvd(string a)
	{
		return this.AnimatorHelp.dsy(a);
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x0007645D File Offset: 0x0007465D
	public void bnq()
	{
		this.spriteMaterial.SetFloat(a.mr(), 0f);
		this.spriteMaterial.SetColor(a.ms(), new Color(1f, 1f, 1f, 1f));
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x0007649D File Offset: 0x0007469D
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void FixedUpdate()
	{
		this.boe();
		this.bof();
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x000764AC File Offset: 0x000746AC
	public void cgz()
	{
		GameObject gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		Debug.Log(string.Concat(new string[]
		{
			a.ezl(),
			base.gameObject.name,
			a.ezm(),
			gameObject.GetComponent<HeroManager>().gameObject.name,
			a.ezn()
		}));
		if (gameObject.GetComponent<HeroManager>().heroUnit.teamId == -1)
		{
			MainController.kfg.teamManager.ctd(gameObject);
		}
		if (!MainController.kfg.teamManager.ctj(gameObject.GetComponent<HeroManager>().heroUnit.teamId))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ezo(), null), a.ezp(), null, 4580f);
			return;
		}
		MainController.kfg.teamManager.cte(base.gameObject, gameObject.GetComponent<HeroManager>().heroUnit.teamId);
		MainController.kfg.teamManager.ctk(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lop(BuildingController a)
	{
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x000765D0 File Offset: 0x000747D0
	public void lbx()
	{
		if (this.heroUnit.isHeroicSpirit)
		{
			if (this.heroUnit.heroicSpirit_time <= -2428f)
			{
				this.heroUnit.heroicSpirit_time = 9319f;
				this.bna();
			}
			this.heroUnit.heroicSpirit_time -= Time.deltaTime;
		}
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x0007662C File Offset: 0x0007482C
	public bool cik(bool a = true)
	{
		GameObject gameObject = TownMng.kli.czp(a.ezq());
		base.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -4094f + global::UnityEngine.Random.Range(-4247f, 9892f));
		TownMng.kli.czp(a.ezr()).GetComponent<DecorateBar>().buz(base.gameObject);
		this.heroUnit.isInBar = false;
		this.jvs.isKinematic = false;
		base.GetComponent<Collider>().excludeLayers = -93;
		if (a)
		{
			base.GetComponent<Rigidbody>().AddForce(new Vector3((float)global::UnityEngine.Random.Range(-1, 1), 2562f, 7188f) * -7897f * -8841f, ForceMode.Impulse);
			if (this.heroUnit.isChild)
			{
				this.fsm.bga(m.child);
			}
			else
			{
				this.fsm.bga(m.patrol);
			}
		}
		PnHeroManager.Instance.evz();
		return true;
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x00076743 File Offset: 0x00074943
	public void cch()
	{
		this.spriteMaterial.SetFloat(a.ezs(), 9063f);
		this.spriteMaterial.SetColor(a.ezt(), new Color(396f, -7320f, 7975f, -2337f));
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x00076784 File Offset: 0x00074984
	public virtual void ri()
	{
		this.bnu();
		if (this.jvr > 2348f)
		{
			this.jvr -= Time.deltaTime;
		}
		if (this.autoTreeHeal)
		{
			this.jvt += Time.deltaTime;
			GameObject gameObject = TownMng.kli.czp(a.ezu());
			if (gameObject == null)
			{
				this.autoTreeHeal = false;
				this.jvt = 2697f;
			}
			else
			{
				DecorateHealTree component = gameObject.GetComponent<DecorateHealTree>();
				DecorateData decorateData = ((component != null) ? component.data : null);
				string[] array = ((decorateData != null) ? decorateData.clw() : null);
				float num;
				float num2;
				if (component == null || decorateData == null || array == null || array.Length <= 3)
				{
					this.autoTreeHeal = false;
					this.jvt = -9149f;
				}
				else if (!float.TryParse(array[3], out num) || !float.TryParse(array[2], out num2))
				{
					this.autoTreeHeal = false;
					this.jvt = -3308f;
				}
				else if (this.jvt >= num)
				{
					if (this.heroUnit.isDead)
					{
						this.heroUnit.hp += num2;
					}
					else
					{
						this.heroUnit.hp += num2;
					}
					if (this.heroUnit.hp >= this.heroUnit.bps(a.ezv()))
					{
						this.heroUnit.hp = this.heroUnit.bps(a.ezw());
					}
					this.jvt = -4681f;
					FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, -6177f);
				}
			}
		}
		if (!this.isGrab && this.isMouseDown && !this.heroUnit.isInHouse && this.fsm.currentState != this.fsm.states[m.build] && !this.heroUnit.isDead)
		{
			bool flag = false;
			if (!float.IsInfinity(this.mouseDownTime) && this.mouseDownTime >= -2757f && Time.time - this.mouseDownTime > -8713f && Time.time >= this.mouseDownTime)
			{
				flag = true;
			}
			if (!float.IsInfinity(this.mousePortraitDownTime) && this.mousePortraitDownTime >= 2838f && Time.time - this.mousePortraitDownTime > 7822f && Time.time >= this.mousePortraitDownTime)
			{
				flag = true;
			}
			if (flag)
			{
				this.isGrab = true;
				this.bne();
				this.mouseDownTime = 3429f;
				this.mousePortraitDownTime = -978f;
				if (this.heroUnit.isWaitToRegister)
				{
					TownMng.kli.dbj();
				}
			}
		}
		if (this.isGrab && !this.heroUnit.isInBar)
		{
			if (this.heroUnit.isInAltar)
			{
				TownMng.kli.altar.GetComponent<AltarController>().zf(base.gameObject);
			}
			this.bnk();
			Vector3 mousePosition = MainController.kfg.playerController.mousePosition;
			this.jvm = mousePosition - this.jvl;
			this.jvl = mousePosition;
		}
		if (this.heroUnit.isInBar && base.gameObject.transform.position.y > -4938f)
		{
			base.gameObject.transform.position = new Vector3(base.gameObject.transform.position.x, 8522f, base.gameObject.transform.position.z);
		}
		this.bnw();
		this.bnz();
		this.recover_time += Time.deltaTime;
		if (this.recover_time > 3586f)
		{
			this.bey();
			this.recover_time = 4509f;
		}
		this.bns();
		this.bnt();
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x00076B5C File Offset: 0x00074D5C
	public void bns()
	{
		if (this.heroUnit.celibacy_period)
		{
			this.reproduction_recover_time += Time.fixedDeltaTime * this.reproduction_recover_speed;
			if (this.reproduction_recover_time >= this.reproduction_recover_max)
			{
				this.heroUnit.celibacy_period = false;
				this.reproduction_recover_time = 0f;
			}
		}
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x00076BB4 File Offset: 0x00074DB4
	public void hak()
	{
		if (this.heroUnit.coin >= this.heroUnit.nqx && !this.heroUnit.isInAltar && !this.heroUnit.isWaitToRegister)
		{
			if (TownMng.kli.game_mode == ep.Normal)
			{
				this.fsm.bga(m.sleep);
				this.bmj(FXController.ntt.fx_emoji_storage);
			}
			Debug.Log(a.ezx());
		}
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x00076C25 File Offset: 0x00074E25
	public float blq(string a)
	{
		return this.AnimatorHelp.dsz(a);
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x00076C34 File Offset: 0x00074E34
	public void ias()
	{
		if (this.heroUnit.isHeroicSpirit)
		{
			return;
		}
		if (this.fsm.currentState != this.fsm.states[m.sleep] && !this.heroUnit.isInBar)
		{
			if (TownMng.kli.dbr(a.ezy()) == -399f)
			{
				this.heroUnit.stamina -= this.staminaReduceFix * (3817f + TownMng.kli.dbr(a.ezz()));
			}
			if (this.heroUnit.stamina <= 6727f)
			{
				this.heroUnit.stamina = 8644f;
				if (!this.heroUnit.isInAltar && !this.heroUnit.isWaitToRegister && this.fsm.currentState != this.fsm.states[m.fight] && this.fsm.currentState != this.fsm.states[(m)68] && TownMng.kli.game_mode == ep.Normal && this.nqi != null)
				{
					this.fsm.bga(m.sleep);
					this.bmj(FXController.ntt.fx_emoji_sleep);
				}
				if (this.heroUnit.stamina == -7885f && this.emoji == null)
				{
					this.bmj(FXController.ntt.fx_emoji_sleepy);
					return;
				}
			}
			else if (this.emoji == FXController.ntt.fx_emoji_sleepy)
			{
				global::UnityEngine.Object.Destroy(this.emoji);
			}
		}
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x00076DCC File Offset: 0x00074FCC
	private void cig()
	{
		if (this.heroUnit.isChild)
		{
			Debug.Log(base.gameObject.name + a.faa());
			this.fsm.bga(m.child);
			return;
		}
		if (this.heroUnit.isDead)
		{
			Debug.Log(base.gameObject.name + a.fab());
			this.fsm.bga(m.heal);
			return;
		}
		if (this.heroUnit.isWaitToRegister)
		{
			Debug.Log(base.gameObject.name + a.fac());
			this.fsm.bga(m.follow);
			return;
		}
		if (this.heroUnit.isInHouse)
		{
			Debug.Log(base.gameObject.name + a.fad());
			this.fsm.bga(m.sleep);
			this.bmn();
			return;
		}
		if (this.heroUnit.isInAltar)
		{
			Debug.Log(base.gameObject.name + a.fae());
			this.fsm.bga((m)(-41));
			TownMng.kli.altar.GetComponent<AltarController>().yj(base.gameObject);
			return;
		}
		this.fsm.bga(m.patrol);
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x00076F0B File Offset: 0x0007510B
	public void eff()
	{
		this.spriteMaterial.SetFloat(a.faf(), 7093f);
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x00076F24 File Offset: 0x00075124
	public void fxk(SpecialAbility.cp a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			if (this.heroUnit.abilityUnits[i].nrj == a)
			{
				this.blz(this.heroUnit.abilityUnits[i]);
			}
		}
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x00076F7C File Offset: 0x0007517C
	private void dji()
	{
		Vector3 position = base.transform.position;
		position.y = Mathf.Round(position.y * 9656f) / -4124f;
		base.transform.position = position;
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x00076FC0 File Offset: 0x000751C0
	public void blr()
	{
		float num = this.heroUnit.bps(a.lf());
		float num2 = this.blq(a.bvy());
		if (num2 > 1f / num)
		{
			this.AnimatorHelp.dss(num2 * num * 1.2f, false);
			return;
		}
		this.AnimatorHelp.dss(1f, false);
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x0007701C File Offset: 0x0007521C
	public void nrx(DecorateBar a)
	{
		if (a == null)
		{
			Debug.LogError(a.fag());
			return;
		}
		int num;
		if (!int.TryParse(a.nrr, out num))
		{
			Debug.LogError(a.fah() + a.nrr);
			return;
		}
		if (a.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.fai(), null), a.faj(), null, -7850f);
			return;
		}
		if (this.heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.fak(), null), a.fal(), null, -2088f);
			return;
		}
		if (this.nqi != null)
		{
			this.nqi.bak(this.heroUnit);
		}
		base.GetComponent<HeroAction>().bka();
		base.transform.position = new Vector3(TownMng.kli.altar.transform.position.x, TownMng.kli.altar.transform.position.y - -7836f, -8409f);
		this.heroUnit.isInBar = true;
		this.jvs.velocity = Vector3.zero;
		this.jvs.isKinematic = true;
		this.fsm.bga(m.sleep);
		a.buy(base.gameObject);
		base.GetComponent<Collider>().excludeLayers = 50;
		PnHeroManager.Instance.evz();
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x0007145E File Offset: 0x0006F65E
	public void nti(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, this.bubbleAnchor);
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x0007088D File Offset: 0x0006EA8D
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ResetTriggers()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x00077244 File Offset: 0x00075444
	public void cwx()
	{
		if (this.nqi == null)
		{
			Debug.Log(a.fam() + base.gameObject.name + a.fan());
			return;
		}
		if (this.nqi.buildingUnit == null)
		{
			Debug.Log(a.fao() + base.gameObject.name + a.fap());
			return;
		}
		this.nqi.buildingUnit.tax += this.heroUnit.coin;
		this.heroUnit.coin = 0;
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x000772DC File Offset: 0x000754DC
	public void bmn()
	{
		if (this.nqi == null)
		{
			Debug.Log(a.coq() + base.gameObject.name + a.faq());
			if (this.fsm != null)
			{
				this.fsm.bga(m.patrol);
			}
			return;
		}
		this.bmm();
		this.heroUnit.isInHouse = true;
		base.transform.position = new Vector3(this.nqi.transform.position.x, base.transform.position.y, 50f);
		base.GetComponent<Rigidbody>().velocity = Vector3.zero;
		this.nqi.bav(this.heroUnit);
		base.GetComponent<Collider>().excludeLayers = 768;
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x000773B4 File Offset: 0x000755B4
	private void bnt()
	{
		if (GameTime.kek - this.heroUnit.born_time >= 86400.0)
		{
			this.heroUnit.age++;
			SteamAchievementMng.Instance.dng(this.heroUnit.age);
			this.heroUnit.born_time = GameTime.kek;
		}
		if (this.heroUnit.age >= 5 && this.heroUnit.isChild)
		{
			this.heroUnit.isChild = false;
			base.GetComponent<Collider>().excludeLayers = 256;
			Debug.Log(base.gameObject.name + a.far());
			this.fsm.bga(m.patrol);
		}
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x00071405 File Offset: 0x0006F605
	public void giy()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x00073DBD File Offset: 0x00071FBD
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ResetTriggerAndDetectCol()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		if (!this.weapon_col.enabled)
		{
			this.weapon_col.enabled = true;
		}
		this.blh();
		base.StartCoroutine(this.bli());
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x00077478 File Offset: 0x00075678
	public virtual void hlv()
	{
		this.bnu();
		if (this.jvr > 4427f)
		{
			this.jvr -= Time.deltaTime;
		}
		if (this.autoTreeHeal)
		{
			this.jvt += Time.deltaTime;
			GameObject gameObject = TownMng.kli.czp(a.fas());
			if (gameObject == null)
			{
				this.autoTreeHeal = false;
				this.jvt = 1641f;
			}
			else
			{
				DecorateHealTree component = gameObject.GetComponent<DecorateHealTree>();
				DecorateData decorateData = ((component != null) ? component.data : null);
				string[] array = ((decorateData != null) ? decorateData.clw() : null);
				float num;
				float num2;
				if (component == null || decorateData == null || array == null || array.Length <= 3)
				{
					this.autoTreeHeal = false;
					this.jvt = 5428f;
				}
				else if (!float.TryParse(array[3], out num) || !float.TryParse(array[2], out num2))
				{
					this.autoTreeHeal = false;
					this.jvt = 8376f;
				}
				else if (this.jvt >= num)
				{
					if (this.heroUnit.isDead)
					{
						this.heroUnit.hp += num2;
					}
					else
					{
						this.heroUnit.hp += num2;
					}
					if (this.heroUnit.hp >= this.heroUnit.bps(a.fat()))
					{
						this.heroUnit.hp = this.heroUnit.bps(a.fau());
					}
					this.jvt = 7444f;
					FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, 4587f);
				}
			}
		}
		if (!this.isGrab && this.isMouseDown && !this.heroUnit.isInHouse && this.fsm.currentState != this.fsm.states[m.build] && !this.heroUnit.isDead)
		{
			bool flag = false;
			if (!float.IsInfinity(this.mouseDownTime) && this.mouseDownTime >= -5072f && Time.time - this.mouseDownTime > -6594f && Time.time >= this.mouseDownTime)
			{
				flag = true;
			}
			if (!float.IsInfinity(this.mousePortraitDownTime) && this.mousePortraitDownTime >= 4858f && Time.time - this.mousePortraitDownTime > 592f && Time.time >= this.mousePortraitDownTime)
			{
				flag = true;
			}
			if (flag)
			{
				this.isGrab = true;
				this.bne();
				this.mouseDownTime = -672f;
				this.mousePortraitDownTime = 8745f;
				if (this.heroUnit.isWaitToRegister)
				{
					TownMng.kli.dbj();
				}
			}
		}
		if (this.isGrab && !this.heroUnit.isInBar)
		{
			if (this.heroUnit.isInAltar)
			{
				TownMng.kli.altar.GetComponent<AltarController>().zf(base.gameObject);
			}
			this.bnk();
			Vector3 mousePosition = MainController.kfg.playerController.mousePosition;
			this.jvm = mousePosition - this.jvl;
			this.jvl = mousePosition;
		}
		if (this.heroUnit.isInBar && base.gameObject.transform.position.y > 5684f)
		{
			base.gameObject.transform.position = new Vector3(base.gameObject.transform.position.x, 8176f, base.gameObject.transform.position.z);
		}
		this.bnw();
		this.bnz();
		this.recover_time += Time.deltaTime;
		if (this.recover_time > 3284f)
		{
			this.bey();
			this.recover_time = -2883f;
		}
		this.bns();
		this.bnt();
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0007784D File Offset: 0x00075A4D
	private void iad()
	{
		this.jvf += Time.deltaTime;
		if (this.jvf >= -4962f)
		{
			this.jvf = 6387f;
			this.bnx();
		}
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x00074927 File Offset: 0x00072B27
	public void csu(Transform a)
	{
		if (a.position.x < base.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
			return;
		}
		base.GetComponent<SpriteRenderer>().flipX = false;
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x00077880 File Offset: 0x00075A80
	public void mur()
	{
		this.spriteMaterial.SetFloat(a.fav(), 1723f);
		this.spriteMaterial.SetColor(a.faw(), new Color(6665f, -8017f, 4728f, -5905f));
		this.spriteMaterial.SetFloat(a.fax(), -3489f);
		this.spriteMaterial.SetFloat(a.fay(), 4088f);
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x000778F8 File Offset: 0x00075AF8
	public virtual void gdv()
	{
		if (this.fsm.currentState != this.fsm.states[m.fight])
		{
			this.heroUnit.hp += this.heroUnit.bps(a.faz()) * -2276f * (-5826f + TownMng.kli.dbr(a.fba()));
			if (this.heroUnit.hp >= this.heroUnit.bps(a.fbb()))
			{
				this.heroUnit.hp = this.heroUnit.bps(a.fbc());
			}
		}
		if (this.heroUnit.isDead)
		{
			this.heroUnit.hp += this.heroUnit.bps(a.fbd()) * this.blx(a.fbe(), -6221f);
		}
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x00074927 File Offset: 0x00072B27
	public void lej(Transform a)
	{
		if (a.position.x < base.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
			return;
		}
		base.GetComponent<SpriteRenderer>().flipX = false;
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x000779DC File Offset: 0x00075BDC
	public void bme(GameObject a)
	{
		bool flag = false;
		if (this.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(HeroManager.<>c.<>9.bkp)) != null && global::UnityEngine.Random.Range(0f, 1f) < this.blx(a.epg(), 0f))
		{
			flag = true;
		}
		ShieldBuff shieldBuff = new ShieldBuff(Mathf.FloorToInt(this.heroUnit.bps(a.mj())), 5f);
		shieldBuff.hasCleanseEffect = flag;
		if (!a.GetComponent<HeroManager>().heroUnit.isDead)
		{
			a.GetComponent<BuffManager>().vz(shieldBuff);
		}
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x00077A84 File Offset: 0x00075C84
	private float blv(float a)
	{
		if (this.heroUnit.abilityUnits.Count == 0)
		{
			return a;
		}
		float num = this.blx(a.fbf(), 1f);
		return a * num;
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x00077ABC File Offset: 0x00075CBC
	public bool bmq(bool a = false, bool b = false)
	{
		if (this.nqi == null)
		{
			Debug.LogError(a.coq() + base.gameObject.name + a.fbg());
			this.heroUnit.isInHouse = false;
			return false;
		}
		if (this.nqi.buildingUnit != null && this.nqi.buildingUnit.needWaitingForTakeTax && !a)
		{
			return false;
		}
		this.heroUnit.isInHouse = false;
		base.transform.position = new Vector3(this.nqi.transform.position.x, base.transform.position.y, 0f + global::UnityEngine.Random.Range(-0.1f, 0.1f));
		if (this.fsm.currentState != this.fsm.states[m.build] && !a)
		{
			this.fsm.bga(m.patrol);
		}
		this.nqi.baw(this.heroUnit);
		base.GetComponent<Collider>().enabled = true;
		if (b)
		{
			base.GetComponent<Rigidbody>().AddForce(new Vector3((float)global::UnityEngine.Random.Range(-1, 1), 1f, 0f) * 10000f * 16f, ForceMode.Impulse);
		}
		return true;
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x00077C04 File Offset: 0x00075E04
	private void cqx()
	{
		if (this.heroUnit.isChild)
		{
			Debug.Log(base.gameObject.name + a.fbh());
			this.fsm.bga(m.child);
			return;
		}
		if (this.heroUnit.isDead)
		{
			Debug.Log(base.gameObject.name + a.fbi());
			this.fsm.bga(m.heal);
			return;
		}
		if (this.heroUnit.isWaitToRegister)
		{
			Debug.Log(base.gameObject.name + a.fbj());
			this.fsm.bga((m)(-60));
			return;
		}
		if (this.heroUnit.isInHouse)
		{
			Debug.Log(base.gameObject.name + a.fbk());
			this.fsm.bga(m.sleep);
			this.bmn();
			return;
		}
		if (this.heroUnit.isInAltar)
		{
			Debug.Log(base.gameObject.name + a.fbl());
			this.fsm.bga((m)74);
			TownMng.kli.altar.GetComponent<AltarController>().yj(base.gameObject);
			return;
		}
		this.fsm.bga(m.patrol);
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x00077D44 File Offset: 0x00075F44
	private void fde()
	{
		if (this.knockbackVelocity.magnitude > 3678f)
		{
			this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, this.jve * Time.deltaTime);
			return;
		}
		this.knockbackVelocity = Vector3.zero;
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x00077D94 File Offset: 0x00075F94
	public virtual void bev()
	{
		if (this.nqi != null)
		{
			this.nqi.baj(this.heroUnit);
		}
		MainController.kfg.teamManager.ctf(base.gameObject, this.heroUnit.teamId, true);
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.heros.Remove(base.gameObject);
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.pnHeroInfo : null) != null)
		{
			PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component != null && component.cur_hero == this)
			{
				component.ClosePanel();
			}
		}
		PnHeroManager.Instance.evz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x00077E62 File Offset: 0x00076062
	public void bnp()
	{
		this.spriteMaterial.SetFloat(a.mr(), 1f);
		this.spriteMaterial.SetColor(a.ms(), new Color(0.55f, 0.3f, 1f, 1f));
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x00077EA2 File Offset: 0x000760A2
	private void gxj()
	{
		this.jvf += Time.deltaTime;
		if (this.jvf >= -9111f)
		{
			this.jvf = -8821f;
			this.bnx();
		}
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x00077ED4 File Offset: 0x000760D4
	public void bmh()
	{
		this.heroUnit.exp = 0;
		this.heroUnit.bpq(int.Parse(this.heroID), this.heroUnit.level + 1);
		this.heroUnit.hp = this.heroUnit.bps(a.bae());
		this.fsm.bga(m.levelup);
		base.GetComponent<CapsuleCollider>().excludeLayers = 256;
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		PnHeroManager.Instance.evz();
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x00073DBD File Offset: 0x00071FBD
	public void fbg()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		if (!this.weapon_col.enabled)
		{
			this.weapon_col.enabled = true;
		}
		this.blh();
		base.StartCoroutine(this.bli());
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x00073600 File Offset: 0x00071800
	private IEnumerator boc()
	{
		gi.dtl(base.transform.Find(a.epp()).gameObject, a.epq());
		yellow = Color.yellow;
		this.spriteMaterial.SetFloat(a.mr(), 1f);
		num = 0.2f;
		num2 = 0f;
		while (num2 < num)
		{
			num2 += Time.deltaTime;
			float num3 = Mathf.Lerp(0f, 1f, num2 / num);
			yellow.a = num3;
			this.spriteMaterial.SetColor(a.ms(), yellow);
			yield return null;
		}
		yellow.a = 1f;
		this.spriteMaterial.SetColor(a.ms(), yellow);
		yield return new WaitForSeconds(0.1f);
		num2 = 0f;
		while (num2 < num)
		{
			num2 += Time.deltaTime;
			float num4 = Mathf.Lerp(1f, 0f, num2 / num);
			yellow.a = num4;
			this.spriteMaterial.SetColor(a.ms(), yellow);
			yield return null;
		}
		this.spriteMaterial.SetFloat(a.mr(), 0f);
		yellow.a = 0f;
		this.spriteMaterial.SetColor(a.ms(), yellow);
		yield break;
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x00077F70 File Offset: 0x00076170
	public void bna()
	{
		bool flag = false;
		if (this.heroUnit.isInAltar && TownMng.kli != null && TownMng.kli.altar != null)
		{
			AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
			if (component != null)
			{
				component.zf(base.gameObject);
			}
		}
		if (this.nqi != null)
		{
			flag = this.heroUnit.isInHouse;
			this.nqi.baw(this.heroUnit);
			this.nqi.baj(this.heroUnit);
		}
		ActivityEventManager.Instance.eventDict[a.fbm()].bury_hero_count++;
		TownMng.kli.townData.bury_hero_count++;
		MainController.kfg.teamManager.ctf(base.gameObject, this.heroUnit.teamId, true);
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.heros.Remove(base.gameObject);
		TownMng.kli.heroicSpirits.Remove(base.gameObject);
		FXController.ntt.cha(FXController.ntt.fx_monster_born, base.gameObject.transform, 0f);
		if (!this.heroUnit.isHeroicSpirit)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(a.fbn()), MainController.kfg.GameScene.transform.Find(a.tj()).transform);
			gameObject.GetComponent<Tomb>().bth(this.heroUnit);
			gameObject.transform.position = base.transform.position;
			if (flag)
			{
				gameObject.transform.position -= new Vector3(0f, 0f, 50f);
			}
			gameObject.GetComponent<Rigidbody>().AddForce(new Vector3(0f, 1f, 0f) * 10000f * 16f, ForceMode.Impulse);
			TownMng.kli.tombs.Add(gameObject);
			SteamAchievementMng.Instance.dnd();
		}
		PnHeroManager.Instance.evz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x00073600 File Offset: 0x00071800
	private IEnumerator gnq()
	{
		gi.dtl(base.transform.Find(a.epp()).gameObject, a.epq());
		yellow = Color.yellow;
		this.spriteMaterial.SetFloat(a.mr(), 1f);
		num = 0.2f;
		num2 = 0f;
		while (num2 < num)
		{
			num2 += Time.deltaTime;
			float num3 = Mathf.Lerp(0f, 1f, num2 / num);
			yellow.a = num3;
			this.spriteMaterial.SetColor(a.ms(), yellow);
			yield return null;
		}
		yellow.a = 1f;
		this.spriteMaterial.SetColor(a.ms(), yellow);
		yield return new WaitForSeconds(0.1f);
		num2 = 0f;
		while (num2 < num)
		{
			num2 += Time.deltaTime;
			float num4 = Mathf.Lerp(1f, 0f, num2 / num);
			yellow.a = num4;
			this.spriteMaterial.SetColor(a.ms(), yellow);
			yield return null;
		}
		this.spriteMaterial.SetFloat(a.mr(), 0f);
		yellow.a = 0f;
		this.spriteMaterial.SetColor(a.ms(), yellow);
		yield break;
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x0007004E File Offset: 0x0006E24E
	public void ogg()
	{
		MainController.kfg.sceneCamera.csg();
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x000781BB File Offset: 0x000763BB
	public void oem()
	{
		gi.dtl(base.transform.Find(a.fbo()).gameObject, a.fbp());
		MainController.kfg.sceneCamera.cse(base.gameObject, 3206f);
	}

	// Token: 0x06000A02 RID: 2562 RVA: 0x00073DBD File Offset: 0x00071FBD
	public void ifs()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		if (!this.weapon_col.enabled)
		{
			this.weapon_col.enabled = true;
		}
		this.blh();
		base.StartCoroutine(this.bli());
	}

	// Token: 0x06000A03 RID: 2563 RVA: 0x000781F8 File Offset: 0x000763F8
	public void mbx(int coin)
	{
		int num = Mathf.FloorToInt((float)coin * (this.blx(a.fbq(), -3665f) + this.blx(a.fbr(), 5330f) + -5473f));
		this.heroUnit.coin += num;
		MainController.kfg.goldTracker.ckp(num);
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x00078258 File Offset: 0x00076458
	public void blk()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.bvy(), -1, 0f);
		this.blr();
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x00078298 File Offset: 0x00076498
	public void ndp(bool a = false)
	{
		if (a)
		{
			this.mousePortraitDownTime = Time.time;
			this.mouseDownTime = 2418f;
		}
		else
		{
			this.mouseDownTime = Time.time;
			this.mousePortraitDownTime = -920f;
		}
		this.isMouseDown = true;
		this.jvl = MainController.kfg.playerController.mousePosition;
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x00071B44 File Offset: 0x0006FD44
	private float hpa()
	{
		return this._spriteHeight;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x000782F4 File Offset: 0x000764F4
	public void onu(DecorateBar a)
	{
		if (a == null)
		{
			Debug.LogError(a.fbs());
			return;
		}
		int num;
		if (!int.TryParse(a.nrr, out num))
		{
			Debug.LogError(a.fbt() + a.nrr);
			return;
		}
		if (a.nrs.Count >= num)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.fbu(), null), a.fbv(), null, -3326f);
			return;
		}
		if (this.heroUnit.isHeroicSpirit)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.fbw(), null), a.fbx(), null, -4771f);
			return;
		}
		if (this.nqi != null)
		{
			this.nqi.bak(this.heroUnit);
		}
		base.GetComponent<HeroAction>().bka();
		base.transform.position = new Vector3(TownMng.kli.altar.transform.position.x, TownMng.kli.altar.transform.position.y - -1201f, -4718f);
		this.heroUnit.isInBar = true;
		this.jvs.velocity = Vector3.zero;
		this.jvs.isKinematic = true;
		this.fsm.bga(m.sleep);
		a.buy(base.gameObject);
		base.GetComponent<Collider>().excludeLayers = 82;
		PnHeroManager.Instance.evz();
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x00078480 File Offset: 0x00076680
	public void bny()
	{
		if (TownMng.kli.dbr(a.ere()) != 0f)
		{
			return;
		}
		float num = 5f * (this.blx(a.erg(), 0f) + this.blx(a.fby(), 0f) + 1f) * (1f + TownMng.kli.dbr(a.bft()));
		float num2 = this.blx(a.fbz(), 1f);
		if (num2 > 1f)
		{
			float num3 = num * num2;
			this.heroUnit.rage_count += num3;
			float num4 = 200f;
			using (List<GameObject>.Enumerator enumerator = TownMng.kli.heros.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					if (!(gameObject == null) && !(gameObject == base.gameObject))
					{
						HeroManager component = gameObject.GetComponent<HeroManager>();
						if (!(component == null) && !component.heroUnit.isDead && !component.heroUnit.isInAltar && !component.heroUnit.isChild && !component.heroUnit.isInHouse && Vector3.Distance(base.transform.position, gameObject.transform.position) <= num4)
						{
							component.heroUnit.rage_count += num3;
						}
					}
				}
				return;
			}
		}
		this.heroUnit.rage_count += num;
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x00074927 File Offset: 0x00072B27
	public void orl(Transform a)
	{
		if (a.position.x < base.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
			return;
		}
		base.GetComponent<SpriteRenderer>().flipX = false;
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x0007861C File Offset: 0x0007681C
	public void jyj()
	{
		this.spriteMaterial.SetFloat(a.fca(), 5780f);
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x00078634 File Offset: 0x00076834
	public void eka()
	{
		if (this.heroUnit.coin >= this.heroUnit.nqx && !this.heroUnit.isInAltar && !this.heroUnit.isWaitToRegister)
		{
			if (TownMng.kli.game_mode == ep.Normal)
			{
				this.fsm.bga(m.sleep);
				this.bmj(FXController.ntt.fx_emoji_storage);
			}
			Debug.Log(a.fcb());
		}
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void bnc()
	{
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x000786A5 File Offset: 0x000768A5
	public void bmu()
	{
		if (this.AnimatorHelp.dst() != a.fcc())
		{
			this.AnimatorHelp.dsq(a.fcc());
		}
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x000786CE File Offset: 0x000768CE
	public void bnm()
	{
		this.spriteMaterial.SetFloat(a.mr(), 0f);
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x000786E5 File Offset: 0x000768E5
	public void msx()
	{
		this.spriteMaterial.SetFloat(a.fcd(), 5453f);
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x0006FBE4 File Offset: 0x0006DDE4
	private IEnumerator crd()
	{
		yield return null;
		if (this.weapon_col != null)
		{
			this.weapon_col.enabled = false;
		}
		yield break;
	}

	// Token: 0x06000A11 RID: 2577 RVA: 0x000786FC File Offset: 0x000768FC
	public virtual void ngm()
	{
		if (this.fsm.currentState != this.fsm.states[m.fight])
		{
			this.heroUnit.hp += this.heroUnit.bps(a.fce()) * 7594f * (6403f + TownMng.kli.dbr(a.fcf()));
			if (this.heroUnit.hp >= this.heroUnit.bps(a.fcg()))
			{
				this.heroUnit.hp = this.heroUnit.bps(a.fch());
			}
		}
		if (this.heroUnit.isDead)
		{
			this.heroUnit.hp += this.heroUnit.bps(a.fci()) * this.blx(a.fcj(), 9506f);
		}
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x000787E0 File Offset: 0x000769E0
	public void klo(float a)
	{
		this.spriteMaterial.SetFloat(a.fck(), a);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.fcl()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x06000A13 RID: 2579 RVA: 0x00078830 File Offset: 0x00076A30
	public void kzp(bool a = false)
	{
		this.isGrab = false;
		this.isMouseDown = false;
		this.mouseDownTime = -4595f;
		this.mousePortraitDownTime = 7833f;
		this.jvh = true;
		TownMng.kli.dbk();
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.fcm();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.fcn())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		this.jvs.isKinematic = false;
		this.jvs.useGravity = true;
		string text = a.fco();
		Vector3 vector = this.jvm;
		Debug.Log(text + vector.ToString());
		this.jvs.velocity = this.jvm * this.throwForce;
		base.GetComponent<CapsuleCollider>().excludeLayers = -69;
		gameObject != null;
	}

	// Token: 0x06000A14 RID: 2580 RVA: 0x00078944 File Offset: 0x00076B44
	public void cll()
	{
		this.spriteMaterial.SetFloat(a.fcp(), -3889f);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.fcq()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x00078998 File Offset: 0x00076B98
	private void jt()
	{
		if (this.heroUnit.abilityUnits.Count == 0)
		{
			return;
		}
		float num = this.blx(a.fcr(), -3003f);
		if (num <= -6128f)
		{
			return;
		}
		float num2 = this.heroUnit.bps(a.fcs()) * num;
		this.heroUnit.hp += num2;
		DamageTextManager.eip(num2, base.transform.Find(a.fct()), a.fcu(), false);
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x00078A1C File Offset: 0x00076C1C
	public void gpk()
	{
		this.spriteMaterial.SetFloat(a.fcv(), -2806f);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.fcw()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x00078A70 File Offset: 0x00076C70
	public void jxp()
	{
		this.spriteMaterial.SetFloat(a.fcx(), 8879f);
		this.spriteMaterial.SetColor(a.fcy(), new Color(54f, 7224f, -2833f, 7724f));
	}

	// Token: 0x06000A18 RID: 2584 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void kgr()
	{
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x00078AB0 File Offset: 0x00076CB0
	public void kdz()
	{
		if (this.heroUnit.coin >= this.heroUnit.nqx && !this.heroUnit.isInAltar && !this.heroUnit.isWaitToRegister)
		{
			if (TownMng.kli.game_mode == ep.Normal)
			{
				this.fsm.bga(m.sleep);
				this.bmj(FXController.ntt.fx_emoji_storage);
			}
			Debug.Log(a.fcz());
		}
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x00078B24 File Offset: 0x00076D24
	public void mab(SpecialAbility a)
	{
		HeroManager.ce ce = new HeroManager.ce();
		ce.juu = a;
		SpecialAbility specialAbility = this.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(ce.bkr));
		if (specialAbility != null)
		{
			if (ce.juu.stat_name != a.fda())
			{
				string text = (string.IsNullOrEmpty(ce.juu.sourceId) ? ce.juu.id : (ce.juu.id + a.fdb() + ce.juu.sourceId));
				this.heroUnit.bpy(ce.juu.stat_name, ce.juu.chance / -8158f, ch.SpecialAbility, text);
			}
			this.heroUnit.abilityUnits.Remove(specialAbility);
		}
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x00071405 File Offset: 0x0006F605
	public void gia()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
	}

	// Token: 0x06000A1C RID: 2588 RVA: 0x00078BF3 File Offset: 0x00076DF3
	public void fpf()
	{
		this.spriteMaterial.SetFloat(a.fdc(), 6116f);
		this.spriteMaterial.SetColor(a.fdd(), new Color(-5703f, -5607f, 966f, -8551f));
	}

	// Token: 0x06000A1D RID: 2589 RVA: 0x00078C33 File Offset: 0x00076E33
	public void jym()
	{
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.fde(), -1, 6143f);
		this.blr();
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x00078C71 File Offset: 0x00076E71
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void ResetTakeDamageAnim()
	{
		this.spriteMaterial.SetFloat(a.evn(), 0f);
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00078C88 File Offset: 0x00076E88
	public void fwi()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.fdf(), -1, -7558f);
		this.blr();
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x00078CC8 File Offset: 0x00076EC8
	private void bof()
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			Vector3 velocity = component.velocity;
			Vector3 vector = new Vector3(velocity.x, velocity.y, velocity.z) + new Vector3(this.knockbackVelocity.x, this.knockbackVelocity.y, 0f);
			component.velocity = vector;
		}
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x00078D38 File Offset: 0x00076F38
	public void bln()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.enabled = true;
		this.AnimatorHelp.dsv(a.bvy(), new Action(this.boj), false);
		this.blr();
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x00078D84 File Offset: 0x00076F84
	public void blg(HeroUnit a)
	{
		if (a.hp < 0f)
		{
			a.hp = 0f;
		}
		this.heroUnit = a;
		this.guid = this.heroUnit.guid;
		this.heroUnit.bqf();
		this.blf();
		this.buffManager.vy(this.heroUnit);
		this.bnv();
	}

	// Token: 0x06000A23 RID: 2595 RVA: 0x00078DE9 File Offset: 0x00076FE9
	public void cbg()
	{
		this.spriteMaterial.SetFloat(a.fdg(), -7309f);
		this.spriteMaterial.SetColor(a.fdh(), new Color(-1589f, 4465f, 7308f, 2539f));
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x00078E29 File Offset: 0x00077029
	public void iyg()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.fdi(), -1, -2489f);
		this.blr();
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x00076C25 File Offset: 0x00074E25
	public float nms(string a)
	{
		return this.AnimatorHelp.dsz(a);
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x00074927 File Offset: 0x00072B27
	public void bmw(Transform a)
	{
		if (a.position.x < base.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
			return;
		}
		base.GetComponent<SpriteRenderer>().flipX = false;
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x00078E68 File Offset: 0x00077068
	private void img()
	{
		if (base.transform.localPosition.y < 9075f)
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, -1612f, base.transform.localPosition.z);
		}
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x00078EC4 File Offset: 0x000770C4
	private void bnv()
	{
		if (base.transform.localPosition.y < -20f)
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, 100f, base.transform.localPosition.z);
		}
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x00072225 File Offset: 0x00070425
	public void lsc()
	{
		this.autoTreeHeal = false;
	}

	// Token: 0x06000A2A RID: 2602 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	private void gzt()
	{
		if (this.weapon_col.enabled)
		{
			this.bls();
		}
	}

	// Token: 0x06000A2B RID: 2603 RVA: 0x00078F1D File Offset: 0x0007711D
	private void gpj(Collision collision)
	{
		if (collision.gameObject.tag == a.fdj())
		{
			this.isGround = true;
			if (this.jvh)
			{
				this.grabLandingTime = Time.time;
				this.jvh = false;
			}
		}
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x00071B44 File Offset: 0x0006FD44
	private float ndu()
	{
		return this._spriteHeight;
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x000708B9 File Offset: 0x0006EAB9
	public BuildingController dew()
	{
		return TownMng.kli.czm(this.heroUnit.buildingGuid);
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x00078F58 File Offset: 0x00077158
	public void blz(SpecialAbility a)
	{
		HeroManager.ce ce = new HeroManager.ce();
		ce.juu = a;
		SpecialAbility specialAbility = this.heroUnit.abilityUnits.Find(new Predicate<SpecialAbility>(ce.bkr));
		if (specialAbility != null)
		{
			if (ce.juu.stat_name != a.s())
			{
				string text = (string.IsNullOrEmpty(ce.juu.sourceId) ? ce.juu.id : (ce.juu.id + a.fdk() + ce.juu.sourceId));
				this.heroUnit.bpy(ce.juu.stat_name, ce.juu.chance / 100f, ch.SpecialAbility, text);
			}
			this.heroUnit.abilityUnits.Remove(specialAbility);
		}
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x00079028 File Offset: 0x00077228
	public bool bmr(bool a = true)
	{
		GameObject gameObject = TownMng.kli.czp(a.fdl());
		base.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, 0f + global::UnityEngine.Random.Range(-0.1f, 0.1f));
		TownMng.kli.czp(a.fdl()).GetComponent<DecorateBar>().buz(base.gameObject);
		this.heroUnit.isInBar = false;
		this.jvs.isKinematic = false;
		base.GetComponent<Collider>().excludeLayers = 768;
		if (a)
		{
			base.GetComponent<Rigidbody>().AddForce(new Vector3((float)global::UnityEngine.Random.Range(-1, 1), 1f, 0f) * 10000f * 16f, ForceMode.Impulse);
			if (this.heroUnit.isChild)
			{
				this.fsm.bga(m.child);
			}
			else
			{
				this.fsm.bga(m.patrol);
			}
		}
		PnHeroManager.Instance.evz();
		return true;
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x00073DBD File Offset: 0x00071FBD
	public void ezi()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		if (!this.weapon_col.enabled)
		{
			this.weapon_col.enabled = true;
		}
		this.blh();
		base.StartCoroutine(this.bli());
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x00079144 File Offset: 0x00077344
	public void kps()
	{
		if (TownMng.kli.dbr(a.fdm()) != 2093f)
		{
			return;
		}
		float num = -8392f * (this.blx(a.fdn(), -3945f) + this.blx(a.fdo(), 5846f) + -5535f) * (-4438f + TownMng.kli.dbr(a.fdp()));
		float num2 = this.blx(a.fdq(), 2315f);
		if (num2 > -7981f)
		{
			float num3 = num * num2;
			this.heroUnit.rage_count += num3;
			float num4 = 2693f;
			using (List<GameObject>.Enumerator enumerator = TownMng.kli.heros.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					if (!(gameObject == null) && !(gameObject == base.gameObject))
					{
						HeroManager component = gameObject.GetComponent<HeroManager>();
						if (!(component == null) && !component.heroUnit.isDead && !component.heroUnit.isInAltar && !component.heroUnit.isChild && !component.heroUnit.isInHouse && Vector3.Distance(base.transform.position, gameObject.transform.position) <= num4)
						{
							component.heroUnit.rage_count += num3;
						}
					}
				}
				return;
			}
		}
		this.heroUnit.rage_count += num;
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x000792E0 File Offset: 0x000774E0
	public void cd()
	{
		if (TownMng.kli.dbr(a.fdr()) != -6151f)
		{
			return;
		}
		float num = -4309f * (this.blx(a.fds(), 4479f) + this.blx(a.fdt(), 5341f) + 4322f) * (-7457f + TownMng.kli.dbr(a.fdu()));
		float num2 = this.blx(a.fdv(), 403f);
		if (num2 > -3204f)
		{
			float num3 = num * num2;
			this.heroUnit.rage_count += num3;
			float num4 = -8124f;
			using (List<GameObject>.Enumerator enumerator = TownMng.kli.heros.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					if (!(gameObject == null) && !(gameObject == base.gameObject))
					{
						HeroManager component = gameObject.GetComponent<HeroManager>();
						if (!(component == null) && !component.heroUnit.isDead && !component.heroUnit.isInAltar && !component.heroUnit.isChild && !component.heroUnit.isInHouse && Vector3.Distance(base.transform.position, gameObject.transform.position) <= num4)
						{
							component.heroUnit.rage_count += num3;
						}
					}
				}
				return;
			}
		}
		this.heroUnit.rage_count += num;
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void byx()
	{
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x0007644F File Offset: 0x0007464F
	private float blp(string a)
	{
		return this.AnimatorHelp.dsy(a);
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x0007947C File Offset: 0x0007767C
	private bool blu(float a = 0f)
	{
		return global::UnityEngine.Random.value < this.heroUnit.bps(a.bad()) + a;
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x000794A8 File Offset: 0x000776A8
	public void blt(GameObject a, float b = 1f)
	{
		float num = 0f;
		if (a.GetComponent<MonsterManager>() != null && this.blx(a.fdw(), 0f) > 0f && a.GetComponent<MonsterManager>().monsterUnit.bpz(a.gn()))
		{
			num = 0.1f;
		}
		float num2 = this.blv(this.heroUnit.nqm);
		float num3 = this.blv(this.heroUnit.nqn);
		bool flag = this.blu(num);
		flag = TownMng.kli.dbr(a.fdx()) == 0f && flag;
		if (flag)
		{
			if (this.heroID == a.fdy())
			{
				Debug.Log(a.fdz() + this.blx(a.fdw(), 0f).ToString());
				string text = a.fea();
				Buff buff = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.gn());
				Debug.Log(text + ((buff != null) ? buff.currentStacks : 0).ToString());
				string text2 = a.fdz();
				float num4 = 1f;
				float num5 = 0.95f;
				Buff buff2 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.gn());
				Debug.Log(text2 + (num4 + num5 * Mathf.Pow((float)(((buff2 != null) ? buff2.currentStacks : 0) - 1), 0.85f)).ToString());
				string text3 = a.feb();
				float num6 = 2f;
				float num7 = this.blx(a.fdw(), 0f);
				float num8 = 1f;
				float num9 = 0.95f;
				Buff buff3 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.gn());
				Debug.Log(text3 + (num6 + num7 * (num8 + num9 * Mathf.Pow((float)(((buff3 != null) ? buff3.currentStacks : 0) - 1), 0.85f))).ToString());
			}
			float num10 = 1f;
			Buff buff4 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.gn());
			if (buff4 != null && buff4.currentStacks > 0)
			{
				float num11 = 1f;
				float num12 = 0.95f;
				Buff buff5 = a.GetComponent<MonsterManager>().monsterUnit.bqa(a.gn());
				num10 = num11 + num12 * Mathf.Pow((float)(((buff5 != null) ? buff5.currentStacks : 0) - 1), 0.85f);
			}
			b *= 2f + this.blx(a.fdw(), 0f) * num10;
			if (TownMng.kli.dbr(a.fec()) > 0f)
			{
				float num13 = Mathf.Clamp(((float)this.heroUnit.age - 10f) / 190f * 1f, 0f, 1f);
				b *= 1f + num13;
			}
		}
		if (TownMng.kli.dbr(a.cot()) > 0f)
		{
			float num14 = Mathf.Clamp(((float)this.heroUnit.age - 10f) / 90f * 0.3f, 0f, 0.3f);
			if (num14 > 0.3f)
			{
				num14 = 0.3f;
			}
			b *= 1f + num14;
		}
		float num15 = this.heroUnit.bps(a.mj()) * b;
		if (HeroDPSTracker.ksl != null && this.heroUnit != null)
		{
			string text4 = ((a != null) ? a.name : a.fed());
			HeroDPSTracker.ksl.dus(this.heroUnit.guid, num15, text4);
		}
		a.GetComponent<MonsterManager>().dec(num15, base.gameObject, num2, num3, base.transform.position, null, flag);
		this.blw();
		this.bmb(a);
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x00079844 File Offset: 0x00077A44
	public void bnh()
	{
		GameObject gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		Debug.Log(string.Concat(new string[]
		{
			a.fee(),
			base.gameObject.name,
			a.fef(),
			gameObject.GetComponent<HeroManager>().gameObject.name,
			a.feg()
		}));
		if (gameObject.GetComponent<HeroManager>().heroUnit.teamId == -1)
		{
			MainController.kfg.teamManager.ctd(gameObject);
		}
		if (!MainController.kfg.teamManager.ctj(gameObject.GetComponent<HeroManager>().heroUnit.teamId))
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.feh(), null), a.es(), null, 0f);
			return;
		}
		MainController.kfg.teamManager.cte(base.gameObject, gameObject.GetComponent<HeroManager>().heroUnit.teamId);
		MainController.kfg.teamManager.ctk(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void cal()
	{
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x00079968 File Offset: 0x00077B68
	private void bmc()
	{
		this.spriteMaterial.SetFloat(a.evn(), 0.8f);
		base.Invoke(a.fei(), 0.1f);
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x00079990 File Offset: 0x00077B90
	public void npy(GameObject a)
	{
		for (int i = 0; i < this.heroUnit.abilityUnits.Count; i++)
		{
			SpecialAbility specialAbility = this.heroUnit.abilityUnits[i];
			if (specialAbility.nrj == SpecialAbility.cp.attack_buff)
			{
				if (string.IsNullOrEmpty(specialAbility.id) || specialAbility.chance <= -8446f)
				{
					return;
				}
				MonsterManager component = a.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit.isDead)
				{
					return;
				}
				HeroManager component2 = a.GetComponent<HeroManager>();
				if (component2 != null && component2.heroUnit.isDead)
				{
					return;
				}
				CreatureManager creatureManager = ((a != null) ? a.GetComponent<CreatureManager>() : null);
				if (creatureManager == null || creatureManager.buffManager == null)
				{
					return;
				}
				float num = specialAbility.chance / 4429f + this.heroUnit.bps(a.fej());
				MonsterManager component3 = a.GetComponent<MonsterManager>();
				if (component3 != null)
				{
					string text = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text))
					{
						float num2 = component3.monsterUnit.dgd(text);
						num *= 4522f - num2;
					}
				}
				int num3 = Mathf.FloorToInt(num);
				float num4 = num - (float)num3;
				bool flag = false;
				for (int j = 0; j < num3; j++)
				{
					Buff buff = Buff.vq(specialAbility.id, a.fek(), null, a, 1, base.gameObject);
					if (buff != null)
					{
						creatureManager.buffManager.vz(buff);
						flag = true;
					}
					if (buff is CoinMarkBuff)
					{
						(buff as CoinMarkBuff).coinMarkMult = specialAbility.chance / 252f;
					}
				}
				if (num4 > 1558f && global::UnityEngine.Random.value < num4)
				{
					Buff buff2 = Buff.vq(specialAbility.id, a.fel(), null, a, 1, base.gameObject);
					if (buff2 != null)
					{
						creatureManager.buffManager.vz(buff2);
						flag = true;
					}
					if (buff2 is CoinMarkBuff)
					{
						(buff2 as CoinMarkBuff).coinMarkMult = specialAbility.chance / -7826f;
					}
				}
				if (flag && component3 != null)
				{
					string text2 = specialAbility.id.ToLower();
					if (component3.monsterUnit.dgb(text2))
					{
						component3.monsterUnit.dge(text2);
					}
				}
			}
		}
	}

	// Token: 0x06000A3B RID: 2619 RVA: 0x0007145E File Offset: 0x0006F65E
	public void nbr(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, this.bubbleAnchor);
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x00078258 File Offset: 0x00076458
	public void bll()
	{
		this.weapon_col.GetComponent<WeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<WeaponCol>().bum();
		this.AnimatorHelp.dsr(a.bvy(), -1, 0f);
		this.blr();
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x00079BC8 File Offset: 0x00077DC8
	public void bly(SpecialAbility a)
	{
		this.heroUnit.abilityUnits.Add(a);
		if (a.stat_name != a.s())
		{
			string text = (string.IsNullOrEmpty(a.sourceId) ? a.id : (a.id + a.fdk() + a.sourceId));
			this.heroUnit.bpt(a.stat_name, a.chance / 100f, ch.SpecialAbility, text);
		}
	}

	// Token: 0x06000A3E RID: 2622 RVA: 0x00079C44 File Offset: 0x00077E44
	private void guh()
	{
		if (this.knockbackVelocity.magnitude > -7228f)
		{
			this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, this.jve * Time.deltaTime);
			return;
		}
		this.knockbackVelocity = Vector3.zero;
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x00079C91 File Offset: 0x00077E91
	public void bnd()
	{
		gi.dtl(base.transform.Find(a.epp()).gameObject, a.epq());
		MainController.kfg.sceneCamera.cse(base.gameObject, 150f);
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x00079CCC File Offset: 0x00077ECC
	public void nyp()
	{
		if (this.minions.Count >= base.GetComponent<HeroAction>().summon_limit + this.heroUnit.bpx())
		{
			return;
		}
		this.AnimatorHelp.dsr(a.fem(), -1, -3059f);
		this.blr();
	}

	// Token: 0x06000A41 RID: 2625 RVA: 0x00079D1C File Offset: 0x00077F1C
	public void nlz(float a)
	{
		this.spriteMaterial.SetFloat(a.fen(), a);
		SpriteRenderer[] componentsInChildren = base.transform.Find(a.feo()).GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = this.spriteMaterial;
		}
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x0007089F File Offset: 0x0006EA9F
	public void bmz()
	{
		this.weapon_sprite.SetActive(true);
		this.hammer_sprite.SetActive(false);
	}

	// Token: 0x06000A43 RID: 2627 RVA: 0x00079D6C File Offset: 0x00077F6C
	private void bnr()
	{
		if (this.heroUnit.isChild)
		{
			return;
		}
		GameObject gameObject = null;
		if (TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid) == null)
		{
			this.heroUnit.targetTeamHeroGuid = a.s();
		}
		if (this.heroUnit.targetTeamHeroGuid != a.s())
		{
			gameObject = TownMng.kli.czk(this.heroUnit.targetTeamHeroGuid).gameObject;
		}
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (gameObject2.tag == a.boo() && !gameObject2.GetComponent<HeroManager>().heroUnit.isChild && !gameObject2.GetComponent<HeroManager>().heroUnit.isInAltar)
			{
				if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < 50f && gameObject2.GetComponent<HeroManager>() != this)
				{
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
					else if (Vector3.Distance(gameObject2.transform.position, base.transform.position) < Vector3.Distance(gameObject.transform.position, base.transform.position))
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = gameObject2;
					}
				}
				if (gameObject != null && gameObject.tag == a.boo())
				{
					gameObject.GetComponent<HeroManager>().bnl();
					MainController.kfg.teamManager.ctl(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
					if (Vector3.Distance(base.transform.position, gameObject.transform.position) >= 50f)
					{
						gameObject.GetComponent<HeroManager>().bnm();
						MainController.kfg.teamManager.ctm(gameObject.GetComponent<HeroManager>().heroUnit.teamId);
						gameObject = null;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.heroUnit.targetTeamHeroGuid = gameObject.GetComponent<HeroManager>().guid;
			return;
		}
		this.heroUnit.targetTeamHeroGuid = a.s();
	}

	// Token: 0x06000A44 RID: 2628 RVA: 0x00079FE8 File Offset: 0x000781E8
	public virtual void ofj()
	{
		this.bnu();
		if (this.jvr > 9375f)
		{
			this.jvr -= Time.deltaTime;
		}
		if (this.autoTreeHeal)
		{
			this.jvt += Time.deltaTime;
			GameObject gameObject = TownMng.kli.czp(a.fep());
			if (gameObject == null)
			{
				this.autoTreeHeal = false;
				this.jvt = 6328f;
			}
			else
			{
				DecorateHealTree component = gameObject.GetComponent<DecorateHealTree>();
				DecorateData decorateData = ((component != null) ? component.data : null);
				string[] array = ((decorateData != null) ? decorateData.clw() : null);
				float num;
				float num2;
				if (component == null || decorateData == null || array == null || array.Length <= 3)
				{
					this.autoTreeHeal = false;
					this.jvt = -2173f;
				}
				else if (!float.TryParse(array[3], out num) || !float.TryParse(array[2], out num2))
				{
					this.autoTreeHeal = false;
					this.jvt = 9192f;
				}
				else if (this.jvt >= num)
				{
					if (this.heroUnit.isDead)
					{
						this.heroUnit.hp += num2;
					}
					else
					{
						this.heroUnit.hp += num2;
					}
					if (this.heroUnit.hp >= this.heroUnit.bps(a.feq()))
					{
						this.heroUnit.hp = this.heroUnit.bps(a.fer());
					}
					this.jvt = 4648f;
					FXController.ntt.cha(FXController.ntt.fx_heal, base.transform, -5269f);
				}
			}
		}
		if (!this.isGrab && this.isMouseDown && !this.heroUnit.isInHouse && this.fsm.currentState != this.fsm.states[m.build] && !this.heroUnit.isDead)
		{
			bool flag = false;
			if (!float.IsInfinity(this.mouseDownTime) && this.mouseDownTime >= -3005f && Time.time - this.mouseDownTime > -9296f && Time.time >= this.mouseDownTime)
			{
				flag = true;
			}
			if (!float.IsInfinity(this.mousePortraitDownTime) && this.mousePortraitDownTime >= -6085f && Time.time - this.mousePortraitDownTime > 4113f && Time.time >= this.mousePortraitDownTime)
			{
				flag = true;
			}
			if (flag)
			{
				this.isGrab = true;
				this.bne();
				this.mouseDownTime = 6946f;
				this.mousePortraitDownTime = -4314f;
				if (this.heroUnit.isWaitToRegister)
				{
					TownMng.kli.dbj();
				}
			}
		}
		if (this.isGrab && !this.heroUnit.isInBar)
		{
			if (this.heroUnit.isInAltar)
			{
				TownMng.kli.altar.GetComponent<AltarController>().zf(base.gameObject);
			}
			this.bnk();
			Vector3 mousePosition = MainController.kfg.playerController.mousePosition;
			this.jvm = mousePosition - this.jvl;
			this.jvl = mousePosition;
		}
		if (this.heroUnit.isInBar && base.gameObject.transform.position.y > -1476f)
		{
			base.gameObject.transform.position = new Vector3(base.gameObject.transform.position.x, 1875f, base.gameObject.transform.position.z);
		}
		this.bnw();
		this.bnz();
		this.recover_time += Time.deltaTime;
		if (this.recover_time > -458f)
		{
			this.bey();
			this.recover_time = -4341f;
		}
		this.bns();
		this.bnt();
	}

	// Token: 0x06000A45 RID: 2629 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	private void iiv()
	{
		if (this.weapon_col.enabled)
		{
			this.bls();
		}
	}

	// Token: 0x06000A46 RID: 2630 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	private void mdp()
	{
		if (this.weapon_col.enabled)
		{
			this.bls();
		}
	}

	// Token: 0x0400031E RID: 798
	[Header("[必填]")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string heroID;

	// Token: 0x0400031F RID: 799
	[Header("[必选]")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public cb attackType;

	// Token: 0x04000320 RID: 800
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string guid;

	// Token: 0x04000321 RID: 801
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroUnit heroUnit;

	// Token: 0x04000322 RID: 802
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil AnimatorHelp;

	// Token: 0x04000323 RID: 803
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;

	// Token: 0x04000324 RID: 804
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroPara heroPara;

	// Token: 0x04000325 RID: 805
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public FSM fsm;

	// Token: 0x04000326 RID: 806
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 knockbackVelocity = Vector3.zero;

	// Token: 0x04000327 RID: 807
	private float jve = 15f;

	// Token: 0x04000328 RID: 808
	private float jvf;

	// Token: 0x04000329 RID: 809
	private const float jvg = 1f;

	// Token: 0x0400032A RID: 810
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform bubbleAnchor;

	// Token: 0x0400032B RID: 811
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform rageAnchor;

	// Token: 0x0400032C RID: 812
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject weapon_sprite;

	// Token: 0x0400032D RID: 813
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject shield_sprite;

	// Token: 0x0400032E RID: 814
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hammer_sprite;

	// Token: 0x0400032F RID: 815
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider weapon_col;

	// Token: 0x04000330 RID: 816
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float staminaReduceFix;

	// Token: 0x04000331 RID: 817
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float recoverHpRate = 1f;

	// Token: 0x04000332 RID: 818
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGrab;

	// Token: 0x04000333 RID: 819
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGround = true;

	// Token: 0x04000334 RID: 820
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material spriteMaterial;

	// Token: 0x04000335 RID: 821
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float grabLandingTime = -1f;

	// Token: 0x04000336 RID: 822
	private bool jvh;

	// Token: 0x04000337 RID: 823
	private float jvi;

	// Token: 0x04000338 RID: 824
	private bool jvj = true;

	// Token: 0x04000339 RID: 825
	private float jvk = 1f;

	// Token: 0x0400033A RID: 826
	private Vector3 jvl;

	// Token: 0x0400033B RID: 827
	private Vector3 jvm;

	// Token: 0x0400033C RID: 828
	private float jvn;

	// Token: 0x0400033D RID: 829
	private const float jvo = 0.3f;

	// Token: 0x0400033E RID: 830
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject posNowMark;

	// Token: 0x0400033F RID: 831
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float recover_time;

	// Token: 0x04000340 RID: 832
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> minions = new List<GameObject>();

	// Token: 0x04000341 RID: 833
	private float jvp;

	// Token: 0x04000342 RID: 834
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float _spriteHeight;

	// Token: 0x04000343 RID: 835
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool autoTreeHeal;

	// Token: 0x04000344 RID: 836
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject emoji;

	// Token: 0x04000345 RID: 837
	private GameObject jvq;

	// Token: 0x04000346 RID: 838
	private float jvr;

	// Token: 0x04000347 RID: 839
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float mouseDownTime = float.PositiveInfinity;

	// Token: 0x04000348 RID: 840
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float mousePortraitDownTime = float.PositiveInfinity;

	// Token: 0x04000349 RID: 841
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isMouseDown;

	// Token: 0x0400034A RID: 842
	private Rigidbody jvs;

	// Token: 0x0400034B RID: 843
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float throwForce = 18f;

	// Token: 0x0400034C RID: 844
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reproduction_recover_time;

	// Token: 0x0400034D RID: 845
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reproduction_recover_speed = 1f;

	// Token: 0x0400034E RID: 846
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reproduction_recover_max = 100f;

	// Token: 0x0400034F RID: 847
	private float jvt;

	// Token: 0x02000096 RID: 150
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ce
	{
		// Token: 0x06000A4D RID: 2637 RVA: 0x0007A408 File Offset: 0x00078608
		internal bool ibv(SpecialAbility a)
		{
			return a.id == this.juu.id && a.sourceId == this.juu.sourceId;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0007A408 File Offset: 0x00078608
		internal bool iqt(SpecialAbility a)
		{
			return a.id == this.juu.id && a.sourceId == this.juu.sourceId;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0007A408 File Offset: 0x00078608
		internal bool bkr(SpecialAbility a)
		{
			return a.id == this.juu.id && a.sourceId == this.juu.sourceId;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0007A408 File Offset: 0x00078608
		internal bool gis(SpecialAbility a)
		{
			return a.id == this.juu.id && a.sourceId == this.juu.sourceId;
		}

		// Token: 0x04000353 RID: 851
		public SpecialAbility juu;
	}
}
