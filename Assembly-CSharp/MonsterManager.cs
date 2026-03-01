using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200016F RID: 367
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MonsterManager : CreatureManager, cc
{
	// Token: 0x06001CE5 RID: 7397 RVA: 0x000ED748 File Offset: 0x000EB948
	protected virtual void jvz(Collision collision)
	{
		if (!this.isGround && collision.gameObject.tag == a.mrc())
		{
			this.isGround = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = -46;
		}
		if (collision.gameObject.tag == a.mrd() || collision.gameObject.tag == a.mre() || collision.gameObject.tag == a.mrf())
		{
			if (this.isGrab || this.isPurchase)
			{
				return;
			}
			if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * 4171f > -138f)
			{
				if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -2350f > this.monsterUnit.maxHp / 9918f)
				{
					this.dec(this.monsterUnit.maxHp / -4329f, null, -3784f, -9075f, default(Vector3), a.mrg(), false);
					return;
				}
				this.dec(collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -8612f, null, 3001f, -8135f, default(Vector3), a.mrh(), false);
			}
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06001D30 RID: 7472 RVA: 0x000F0BB3 File Offset: 0x000EEDB3
	// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x000ED8AF File Offset: 0x000EBAAF
	float cc.nwd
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

	// Token: 0x06001CE7 RID: 7399 RVA: 0x000ED8B8 File Offset: 0x000EBAB8
	public void emi()
	{
		if (this.monsterUnit.isBoss)
		{
			this.monsterUnit.hp = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgj);
			this.monsterUnit.maxHp = this.monsterUnit.hp;
			this.monsterUnit.attack = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgk);
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl) != -8787f)
			{
				this.monsterUnit.attackSpeed = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl);
			}
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm) != 5337f)
			{
				this.monsterUnit.buff_chance = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm);
			}
		}
	}

	// Token: 0x06001CE8 RID: 7400 RVA: 0x000ED9EC File Offset: 0x000EBBEC
	public void deu(GameObject a, string b, float c)
	{
		float value = global::UnityEngine.Random.value;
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
		if (value < c)
		{
			Buff buff = Buff.vq(b, a.gy(), null, a, 1, null);
			if (buff != null && a.GetComponent<CreatureManager>() != null && a.GetComponent<CreatureManager>().buffManager != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001CE9 RID: 7401 RVA: 0x000EDA7C File Offset: 0x000EBC7C
	public void lok()
	{
		if (this.monsterUnit.isBoss)
		{
			this.monsterUnit.hp = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgj);
			this.monsterUnit.maxHp = this.monsterUnit.hp;
			this.monsterUnit.attack = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgk);
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl) != -2944f)
			{
				this.monsterUnit.attackSpeed = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl);
			}
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm) != 832f)
			{
				this.monsterUnit.buff_chance = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm);
			}
		}
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x000EDBAF File Offset: 0x000EBDAF
	private void hob()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06001CEB RID: 7403 RVA: 0x000EDBD0 File Offset: 0x000EBDD0
	[CompilerGenerated]
	private void moq()
	{
		if (this.weapon_col == null)
		{
			Debug.LogError(base.gameObject.name + a.mri());
			return;
		}
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x000EDC24 File Offset: 0x000EBE24
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void OnCollisionEnter(Collision collision)
	{
		if (!this.isGround && collision.gameObject.tag == a.bfo())
		{
			this.isGround = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 512;
		}
		if (collision.gameObject.tag == a.boo() || collision.gameObject.tag == a.bpu() || collision.gameObject.tag == a.jpn())
		{
			if (this.isGrab || this.isPurchase)
			{
				return;
			}
			if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * 0.1f > 5f)
			{
				if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * 0.1f > this.monsterUnit.maxHp / 10f)
				{
					this.dec(this.monsterUnit.maxHp / 10f, null, 1f, 0f, default(Vector3), a.pr(), false);
					return;
				}
				this.dec(collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * 0.1f, null, 1f, 0f, default(Vector3), a.pr(), false);
			}
		}
	}

	// Token: 0x06001CED RID: 7405 RVA: 0x000EDD90 File Offset: 0x000EBF90
	public virtual void flk(float a, GameObject b = null, float c = 1f, float d = 0f, Vector3 e = default(Vector3), string f = "normal", bool g = false)
	{
		if (this.monsterUnit.isDead)
		{
			return;
		}
		float num = a;
		a = this.monsterUnit.xe(a);
		if (DPSManager.ksd != null)
		{
			string text = ((b != null) ? b.name : a.mrj());
			string name = base.gameObject.name;
			DPSManager.ksd.dub(a, text, name);
		}
		if (a < num)
		{
			DamageTextManager.eip(num - a, base.transform.Find(a.mrk()), a.mrl(), false);
			FXController.ntt.chf(FXController.ntt.fx_shield_beAttack, base.transform.Find(a.mrm()));
		}
		if (a <= 8707f)
		{
			this.dfh(c, d, e);
			return;
		}
		this.dew(a, f, g);
		if (b != null)
		{
			if (b.GetComponent<HeroManager>() != null)
			{
				bool isHeroicSpirit = b.GetComponent<HeroManager>().heroUnit.isHeroicSpirit;
			}
			if (this.target == null || this.target.GetComponent<BuildingController>() != null)
			{
				this.target = b;
			}
			else if (!this.monsterUnit.isBoss && Math.Abs(this.target.transform.position.x - base.transform.position.x) > Math.Abs(b.transform.position.x - base.transform.position.x))
			{
				this.target = b;
			}
		}
		this.dfh(c, d, e);
		if (this.monsterUnit.isSlave)
		{
			SteamAchievementMng.Instance.dmt();
			a = -2704f;
		}
		this.monsterUnit.hp -= a;
		if (this.monsterUnit.hp > 8510f)
		{
			this.dex();
		}
		if (this.monsterUnit.hp <= -2250f && !this.monsterUnit.isDead)
		{
			if (b != null && b.GetComponent<HeroManager>() != null)
			{
				b.GetComponent<HeroManager>().bny();
			}
			this.buffManager.wb();
			this.col.enabled = false;
			this.monsterUnit.isDead = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 42;
			TownMng.kli.townData.cuv(this.monsterID);
			this.dee();
		}
	}

	// Token: 0x06001CEE RID: 7406 RVA: 0x000EE008 File Offset: 0x000EC208
	public void dey()
	{
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, 170f))
		{
			if (collider.gameObject.CompareTag(a.boo()) && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isHeroicSpirit && (TownMng.kli.isTrainningChild || !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild))
			{
				if (this.monsterUnit.isGeneral)
				{
					collider.gameObject.GetComponent<HeroManager>().AddCoin(Mathf.FloorToInt((float)(this.monsterUnit.drop_coin / this.dez())));
				}
				else
				{
					collider.gameObject.GetComponent<HeroManager>().AddCoin(Mathf.FloorToInt((float)((this.monsterUnit.drop_coin + this.monsterUnit.price) / this.dez())));
				}
				collider.gameObject.GetComponent<HeroManager>().bex(this.monsterUnit.drop_exp / this.dez());
			}
		}
		TownMng.kli.AddHot((float)this.monsterUnit.drop_hot);
		if (this.monsterUnit.nwe != a.hlb())
		{
			string[] array2 = this.monsterUnit.dft();
			float[] array3 = this.monsterUnit.dfu();
			int[] array4 = this.monsterUnit.dfv();
			int num = Mathf.Min(array2.Length, Mathf.Min(array3.Length, array4.Length));
			for (int j = 0; j < num; j++)
			{
				if (!string.IsNullOrEmpty(array2[j]) && TownMng.kli.townData.AccumulatedMonsterIdKilled[this.monsterUnit.id.ToString()] > array4[j] && (float)global::UnityEngine.Random.Range(0, 1000) < array3[j])
				{
					TownMng.kli.cze(a.hkz(), 1, base.transform.position, this.monsterUnit.id.ToString(), array2[j]);
				}
			}
		}
		if (TownMng.kli.game_mode != ep.Normal && !this.monsterUnit.isBoss)
		{
			return;
		}
		if (this.monsterUnit.nwj != a.hlb())
		{
			string[] array5 = this.monsterUnit.nwj.Split('|', StringSplitOptions.None);
			string[] array6 = this.monsterUnit.nwk.Split('|', StringSplitOptions.None);
			string[] array7 = this.monsterUnit.nwl.Split('|', StringSplitOptions.None);
			int num2 = Mathf.Min(array5.Length, array6.Length);
			for (int k = 0; k < num2; k++)
			{
				if (!string.IsNullOrEmpty(array5[k]))
				{
					float num3 = (float)global::UnityEngine.Random.Range(0, 1000);
					float num4 = float.Parse(array6[k]) * (1f + TownMng.kli.dbr(a.fgu()));
					int num5;
					if (int.TryParse(array5[k], out num5) && (num5 > 9100 || num5 == 9002) && this.monsterUnit.extraDropRate > 1f)
					{
						num4 *= this.monsterUnit.extraDropRate;
					}
					if (num3 < num4 && TownMng.kli.items.Count < 100)
					{
						TownMng.kli.cze(array5[k], int.Parse(array7[k]), base.transform.position, this.monsterUnit.id.ToString(), a.s());
					}
				}
			}
			return;
		}
	}

	// Token: 0x06001CEF RID: 7407 RVA: 0x000EE407 File Offset: 0x000EC607
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void FixedUpdate()
	{
		this.dff();
		this.dfg();
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x000EE415 File Offset: 0x000EC615
	public virtual void dem(MonsterSaveData a)
	{
		this.monsterUnit = a.monsterUnit;
		base.transform.position = a.position.djc();
		this.buffManager.vy(this.monsterUnit);
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x000EE44A File Offset: 0x000EC64A
	public void deq()
	{
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.mrn(), -1, 0f);
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x000EE474 File Offset: 0x000EC674
	protected virtual void msy(Collision collision)
	{
		if (!this.isGround && collision.gameObject.tag == a.mro())
		{
			this.isGround = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = -58;
		}
		if (collision.gameObject.tag == a.mrp() || collision.gameObject.tag == a.mrq() || collision.gameObject.tag == a.mrr())
		{
			if (this.isGrab || this.isPurchase)
			{
				return;
			}
			if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -1854f > -458f)
			{
				if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * 9905f > this.monsterUnit.maxHp / 1678f)
				{
					this.dec(this.monsterUnit.maxHp / 9350f, null, -9551f, 7231f, default(Vector3), a.mrs(), false);
					return;
				}
				this.dec(collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * 4860f, null, -1915f, -2055f, default(Vector3), a.mrt(), false);
			}
		}
	}

	// Token: 0x06001CF3 RID: 7411 RVA: 0x000EE5DC File Offset: 0x000EC7DC
	public void dfb()
	{
		TownMng.kli.monsters.Remove(base.gameObject);
		this.isPurchase = false;
		UIController.oac.pnMonster.GetComponent<PnMonster>().isHold = false;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fep();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001CF4 RID: 7412 RVA: 0x000EE650 File Offset: 0x000EC850
	public void iut(float a, float b, Vector3 c)
	{
		if (!this.monsterUnit.isBoss)
		{
			Vector3 zero = Vector3.zero;
			if (c.x - base.transform.position.x > -9618f)
			{
				zero.x = -8624f;
			}
			else
			{
				zero.x = 948f;
			}
			this.knockbackVelocity = new Vector3(zero.x * a * -6440f * 1579f / this.monsterUnit.mass, b * 917f * -1744f / this.monsterUnit.mass, -4296f);
		}
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x000EE6F4 File Offset: 0x000EC8F4
	public void kvm(float a, float b, Vector3 c)
	{
		if (!this.monsterUnit.isBoss)
		{
			Vector3 zero = Vector3.zero;
			if (c.x - base.transform.position.x > 4100f)
			{
				zero.x = 3225f;
			}
			else
			{
				zero.x = -9562f;
			}
			this.knockbackVelocity = new Vector3(zero.x * a * 5669f * -9651f / this.monsterUnit.mass, b * -2907f * 8748f / this.monsterUnit.mass, 5288f);
		}
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x000EE798 File Offset: 0x000EC998
	public void dfi()
	{
		this.kno += Time.deltaTime * this.knq;
		if (this.kno >= 1f)
		{
			this.kno = 0f;
			this.knp = !this.knp;
		}
		Color color;
		if (this.knp)
		{
			color = Color.Lerp(gm.kug, gm.kuh, this.kno);
		}
		else
		{
			color = Color.Lerp(gm.kuh, gm.kug, this.kno);
		}
		this.spriteMaterial.SetColor(a.ms(), color);
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void des(GameObject a)
	{
	}

	// Token: 0x06001CF8 RID: 7416 RVA: 0x000EE82C File Offset: 0x000ECA2C
	public void bar(GameObject a, string b, float c)
	{
		float value = global::UnityEngine.Random.value;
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
		if (value < c)
		{
			Buff buff = Buff.vq(b, a.mru(), null, a, 1, null);
			if (buff != null && a.GetComponent<CreatureManager>() != null && a.GetComponent<CreatureManager>().buffManager != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001CF9 RID: 7417 RVA: 0x000EE8BC File Offset: 0x000ECABC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void LateUpdate()
	{
		if (this.isGrab)
		{
			this.isGround = false;
			if (this.monsterType == fi.theif || this.monsterType == fi.fox)
			{
				this.AnimatorHelp.dsq(a.mrv());
			}
			if (this.fsm.currentState != this.fsm.states[bn.grab])
			{
				this.fsm.bhy(bn.grab);
			}
			base.GetComponent<CapsuleCollider>().excludeLayers = 0;
			this.kng = MainController.kfg.playerController.mousePosition;
			if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + ((cc)this).nqd / 2f)
			{
				MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + ((cc)this).nqd / 2f;
			}
			base.transform.position = new Vector3(MainController.kfg.playerController.mousePosition.x, MainController.kfg.playerController.mousePosition.y - ((cc)this).nqd / 2f + 10f, base.transform.position.z);
		}
		bool flag = this.isGrab;
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x000ED8AF File Offset: 0x000EBAAF
	private void lal(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x000EEA39 File Offset: 0x000ECC39
	private void cun()
	{
		this.knm += Time.deltaTime;
		if (this.knm >= 9893f)
		{
			this.knm = -9467f;
			this.dfk();
		}
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x000EEA6C File Offset: 0x000ECC6C
	public void emo(GameObject a, float b)
	{
		if (a.GetComponent<HeroManager>() != null && !this.monsterUnit.isCharm)
		{
			a.GetComponent<HeroManager>().bet(this.monsterUnit.bps(a.mrw()) * b, this.monsterUnit.hor_force, this.monsterUnit.ver_force, base.transform.position);
			this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.mrx()));
			return;
		}
		if (a.GetComponent<MonsterManager>() != null)
		{
			if (this.monsterUnit.isCharm || a.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				a.GetComponent<MonsterManager>().dec(this.monsterUnit.bps(a.mry()) * b, base.gameObject, this.monsterUnit.hor_force, this.monsterUnit.ver_force, default(Vector3), a.mrz(), false);
				this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.msa()));
				return;
			}
		}
		else if (a.GetComponent<MinionManager>() != null)
		{
			MinionManager component = a.GetComponent<MinionManager>();
			float num = this.monsterUnit.bps(a.msb());
			float hor_force = this.monsterUnit.hor_force;
			float ver_force = this.monsterUnit.ver_force;
			component.brz(num * b, base.gameObject, hor_force, ver_force, base.transform.position);
		}
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x000EEBEB File Offset: 0x000ECDEB
	private void dfj()
	{
		this.knm += Time.deltaTime;
		if (this.knm >= 1f)
		{
			this.knm = 0f;
			this.dfk();
		}
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x000EEC20 File Offset: 0x000ECE20
	public int dez()
	{
		int num = 0;
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, 170f))
		{
			if (collider.gameObject.CompareTag(a.boo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInAltar && !component.heroUnit.isInHouse && !component.isGrab && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister && !component.heroUnit.isHeroicSpirit)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x000EECD0 File Offset: 0x000ECED0
	private void dex()
	{
		base.transform.Find(a.eoj()).GetComponent<SpriteRenderer>().color = new Color(1f, 0.3f, 0.3f, 1f);
		base.Invoke(a.fei(), 0.1f);
	}

	// Token: 0x06001D00 RID: 7424 RVA: 0x000EED20 File Offset: 0x000ECF20
	public virtual void fsj()
	{
		base.GetComponent<CapsuleCollider>().excludeLayers = -96;
		this.AnimatorHelp.dsv(a.msc(), new Action(this.dfo), true);
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x000EED54 File Offset: 0x000ECF54
	public virtual void las(string a = "0")
	{
		this.monsterUnit = new MonsterUnit();
		this.monsterUnit.dgf(this.monsterID, a);
		this.fsm = base.GetComponent<MonsterFSM>();
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		Transform transform = base.transform.Find(a.msd());
		if (transform != null)
		{
			this.knj = transform.GetComponent<SpriteRenderer>();
		}
		this.spriteMaterial = this.knj.material;
		if (this.weapon_col != null && this.weapon_col is BoxCollider)
		{
			this.knk = ((BoxCollider)this.weapon_col).center;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider)
		{
			this.knl = ((BoxCollider)this.extra_weapon_col).center;
		}
		base.GetComponent<Rigidbody>().mass = this.monsterUnit.mass;
		this.del();
		this.dek();
		this.buffManager = base.GetComponent<BuffManager>();
		if (this.buffManager == null)
		{
			this.buffManager = base.gameObject.AddComponent<BuffManager>();
		}
		this.buffManager.vy(this.monsterUnit);
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void ggx(GameObject a)
	{
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x000EEEA4 File Offset: 0x000ED0A4
	public void kdc()
	{
		if (MenuDataManager.kfu.genMonsterData.total_time == 2049f)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mse(), null), a.msf(), null, -2071f);
			MenuDataManager.kfu.genMonsterData.cks();
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.msg(), null), a.msh(), null, -9583f);
			this.dfb();
			return;
		}
		if (TownMng.kli.boss_time_remain > -5802f)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.msi(), null), a.msj(), null, 8330f);
			return;
		}
		MenuDataManager.kfu.genMonsterData.gen_count_remain--;
		this.isPurchase = false;
		this.dfc();
		this.monsterUnit.isGeneral = false;
		GameObject gameObject = TownMng.kli.czq(this.monsterID, false, a.msk());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x000EEFEF File Offset: 0x000ED1EF
	public void fkf()
	{
		this.isGrab = true;
		this.rb.velocity = Vector3.zero;
		this.rb.angularVelocity = Vector3.zero;
		this.rb.useGravity = false;
	}

	// Token: 0x06001D05 RID: 7429 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void jjm(GameObject a)
	{
	}

	// Token: 0x06001D06 RID: 7430 RVA: 0x000EF024 File Offset: 0x000ED224
	public virtual void js()
	{
		this.dev();
		TownMng.kli.monsters.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x000EF050 File Offset: 0x000ED250
	private void dff()
	{
		if (this.knockbackVelocity.magnitude > 0.1f)
		{
			this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, this.kni * Time.deltaTime);
			return;
		}
		this.knockbackVelocity = Vector3.zero;
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x000EF0A0 File Offset: 0x000ED2A0
	private void lea(float a, string b = "normal", bool c = false)
	{
		Transform transform = base.transform.Find(a.msl());
		DamageTextManager.eip(a, transform, b, c);
	}

	// Token: 0x06001D09 RID: 7433 RVA: 0x000EF0C8 File Offset: 0x000ED2C8
	public virtual void gwu(string a = "0")
	{
		this.monsterUnit = new MonsterUnit();
		this.monsterUnit.dgf(this.monsterID, a);
		this.fsm = base.GetComponent<MonsterFSM>();
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		Transform transform = base.transform.Find(a.msm());
		if (transform != null)
		{
			this.knj = transform.GetComponent<SpriteRenderer>();
		}
		this.spriteMaterial = this.knj.material;
		if (this.weapon_col != null && this.weapon_col is BoxCollider)
		{
			this.knk = ((BoxCollider)this.weapon_col).center;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider)
		{
			this.knl = ((BoxCollider)this.extra_weapon_col).center;
		}
		base.GetComponent<Rigidbody>().mass = this.monsterUnit.mass;
		this.del();
		this.dek();
		this.buffManager = base.GetComponent<BuffManager>();
		if (this.buffManager == null)
		{
			this.buffManager = base.gameObject.AddComponent<BuffManager>();
		}
		this.buffManager.vy(this.monsterUnit);
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x000EF218 File Offset: 0x000ED418
	public void dfh(float a, float b, Vector3 c)
	{
		if (!this.monsterUnit.isBoss)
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
			this.knockbackVelocity = new Vector3(zero.x * a * 5f * 500f / this.monsterUnit.mass, b * 5f * 500f / this.monsterUnit.mass, 0f);
		}
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x000EF2BC File Offset: 0x000ED4BC
	protected virtual void kig(Collision collision)
	{
		if (collision.gameObject.tag == a.msn())
		{
			this.isGround = false;
		}
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x000EF2DC File Offset: 0x000ED4DC
	private void iik()
	{
		if (!this.monsterUnit.isDead && this.monsterUnit.rage_count < this.monsterUnit.rage_count_max)
		{
			float num = -3943f;
			this.monsterUnit.rage_count += num;
		}
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x000EF328 File Offset: 0x000ED528
	public virtual void dea(string a = "0")
	{
		this.monsterUnit = new MonsterUnit();
		this.monsterUnit.dgf(this.monsterID, a);
		this.fsm = base.GetComponent<MonsterFSM>();
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		Transform transform = base.transform.Find(a.eoj());
		if (transform != null)
		{
			this.knj = transform.GetComponent<SpriteRenderer>();
		}
		this.spriteMaterial = this.knj.material;
		if (this.weapon_col != null && this.weapon_col is BoxCollider)
		{
			this.knk = ((BoxCollider)this.weapon_col).center;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider)
		{
			this.knl = ((BoxCollider)this.extra_weapon_col).center;
		}
		base.GetComponent<Rigidbody>().mass = this.monsterUnit.mass;
		this.del();
		this.dek();
		this.buffManager = base.GetComponent<BuffManager>();
		if (this.buffManager == null)
		{
			this.buffManager = base.gameObject.AddComponent<BuffManager>();
		}
		this.buffManager.vy(this.monsterUnit);
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x000EF478 File Offset: 0x000ED678
	private void dfm()
	{
		if (this.monsterUnit.rage_count >= this.monsterUnit.rage_count_max)
		{
			Buff buff = Buff.vq(a.gs(), a.gy(), null, null, 10, null);
			if (buff != null)
			{
				this.buffManager.vz(buff);
				this.monsterUnit.rage_count = 0f;
			}
		}
		if (this.monsterUnit.bpz(a.gs()) && !this.monsterUnit.isDead)
		{
			this.spriteMaterial.SetFloat(a.mr(), 1f);
			this.dfi();
			return;
		}
		this.spriteMaterial.SetFloat(a.mr(), 0f);
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x000EF524 File Offset: 0x000ED724
	private void lgo()
	{
		base.transform.Find(a.mso()).GetComponent<SpriteRenderer>().color = new Color(-1435f, 4154f, 3073f, 3529f);
		base.Invoke(a.msp(), 6843f);
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x000EF574 File Offset: 0x000ED774
	public virtual void lyp(string a = "0")
	{
		this.monsterUnit = new MonsterUnit();
		this.monsterUnit.dgf(this.monsterID, a);
		this.fsm = base.GetComponent<MonsterFSM>();
		this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		this.AnimatorHelp.krl = base.GetComponent<Animator>();
		Transform transform = base.transform.Find(a.msq());
		if (transform != null)
		{
			this.knj = transform.GetComponent<SpriteRenderer>();
		}
		this.spriteMaterial = this.knj.material;
		if (this.weapon_col != null && this.weapon_col is BoxCollider)
		{
			this.knk = ((BoxCollider)this.weapon_col).center;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider)
		{
			this.knl = ((BoxCollider)this.extra_weapon_col).center;
		}
		base.GetComponent<Rigidbody>().mass = this.monsterUnit.mass;
		this.del();
		this.dek();
		this.buffManager = base.GetComponent<BuffManager>();
		if (this.buffManager == null)
		{
			this.buffManager = base.gameObject.AddComponent<BuffManager>();
		}
		this.buffManager.vy(this.monsterUnit);
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void mgl()
	{
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x000ED8AF File Offset: 0x000EBAAF
	private void kjz(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x000EF6C4 File Offset: 0x000ED8C4
	public void deo(bool a)
	{
		if (this.knj != null && this.monsterID != a.eic() && this.monsterID != a.egl() && this.monsterID != a.msr() && this.monsterID != a.mss() && this.monsterID != a.mst() && this.monsterID != a.msu())
		{
			this.knj.flipX = a;
		}
		if ((this.knj != null && this.monsterID == a.eic()) || this.monsterID == a.egl() || this.monsterID == a.msr() || this.monsterID == a.mss() || this.monsterID == a.mst() || this.monsterID == a.msu())
		{
			this.knj.flipX = !a;
		}
		if (this.weapon_col != null && this.weapon_col is BoxCollider)
		{
			BoxCollider boxCollider = (BoxCollider)this.weapon_col;
			Vector3 vector = this.knk;
			if (!a)
			{
				vector.x = -this.knk.x;
			}
			boxCollider.center = vector;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider)
		{
			BoxCollider boxCollider2 = (BoxCollider)this.extra_weapon_col;
			Vector3 vector2 = this.knl;
			if (!a)
			{
				vector2.x = -this.knl.x;
			}
			boxCollider2.center = vector2;
		}
	}

	// Token: 0x06001D14 RID: 7444 RVA: 0x000EF875 File Offset: 0x000EDA75
	public void gsu()
	{
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.msv(), -1, 6271f);
	}

	// Token: 0x06001D15 RID: 7445 RVA: 0x000EF8A0 File Offset: 0x000EDAA0
	public void nnz(float a, float b, Vector3 c)
	{
		if (!this.monsterUnit.isBoss)
		{
			Vector3 zero = Vector3.zero;
			if (c.x - base.transform.position.x > 1784f)
			{
				zero.x = 4549f;
			}
			else
			{
				zero.x = 732f;
			}
			this.knockbackVelocity = new Vector3(zero.x * a * -4923f * -1050f / this.monsterUnit.mass, b * -7268f * 6327f / this.monsterUnit.mass, -5459f);
		}
	}

	// Token: 0x06001D16 RID: 7446 RVA: 0x000EF944 File Offset: 0x000EDB44
	public virtual void esu(float a, GameObject b = null, float c = 1f, float d = 0f, Vector3 e = default(Vector3), string f = "normal", bool g = false)
	{
		if (this.monsterUnit.isDead)
		{
			return;
		}
		float num = a;
		a = this.monsterUnit.xe(a);
		if (DPSManager.ksd != null)
		{
			string text = ((b != null) ? b.name : a.msw());
			string name = base.gameObject.name;
			DPSManager.ksd.dub(a, text, name);
		}
		if (a < num)
		{
			DamageTextManager.eip(num - a, base.transform.Find(a.msx()), a.msy(), false);
			FXController.ntt.chf(FXController.ntt.fx_shield_beAttack, base.transform.Find(a.msz()));
		}
		if (a <= -4598f)
		{
			this.dfh(c, d, e);
			return;
		}
		this.dew(a, f, g);
		if (b != null)
		{
			if (b.GetComponent<HeroManager>() != null)
			{
				bool isHeroicSpirit = b.GetComponent<HeroManager>().heroUnit.isHeroicSpirit;
			}
			if (this.target == null || this.target.GetComponent<BuildingController>() != null)
			{
				this.target = b;
			}
			else if (!this.monsterUnit.isBoss && Math.Abs(this.target.transform.position.x - base.transform.position.x) > Math.Abs(b.transform.position.x - base.transform.position.x))
			{
				this.target = b;
			}
		}
		this.dfh(c, d, e);
		if (this.monsterUnit.isSlave)
		{
			SteamAchievementMng.Instance.dmt();
			a = -6079f;
		}
		this.monsterUnit.hp -= a;
		if (this.monsterUnit.hp > -6477f)
		{
			this.dex();
		}
		if (this.monsterUnit.hp <= 7055f && !this.monsterUnit.isDead)
		{
			if (b != null && b.GetComponent<HeroManager>() != null)
			{
				b.GetComponent<HeroManager>().bny();
			}
			this.buffManager.wb();
			this.col.enabled = false;
			this.monsterUnit.isDead = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 94;
			TownMng.kli.townData.cuv(this.monsterID);
			this.dee();
		}
	}

	// Token: 0x06001D17 RID: 7447 RVA: 0x000EFBBC File Offset: 0x000EDDBC
	protected virtual void dmu()
	{
		if (this.isGrab)
		{
			this.isGround = false;
			if (this.monsterType == fi.theif || this.monsterType == fi.fox)
			{
				this.AnimatorHelp.dsq(a.mta());
			}
			if (this.fsm.currentState != this.fsm.states[bn.grab])
			{
				this.fsm.bhy(bn.grab);
			}
			base.GetComponent<CapsuleCollider>().excludeLayers = 0;
			this.kng = MainController.kfg.playerController.mousePosition;
			if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.mtb()).position.y + ((cc)this).nqd / 6912f)
			{
				MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.mtc()).position.y + ((cc)this).nqd / -9610f;
			}
			base.transform.position = new Vector3(MainController.kfg.playerController.mousePosition.x, MainController.kfg.playerController.mousePosition.y - ((cc)this).nqd / -8120f + 6407f, base.transform.position.z);
		}
		bool flag = this.isGrab;
	}

	// Token: 0x06001D18 RID: 7448 RVA: 0x000EFD3C File Offset: 0x000EDF3C
	public void dsd()
	{
		if (MenuDataManager.kfu.genMonsterData.total_time == 7522f)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mtd(), null), a.mte(), null, -9726f);
			MenuDataManager.kfu.genMonsterData.cks();
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mtf(), null), a.mtg(), null, 8908f);
			this.dfb();
			return;
		}
		if (TownMng.kli.boss_time_remain > 6815f)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mth(), null), a.mti(), null, -7890f);
			return;
		}
		MenuDataManager.kfu.genMonsterData.gen_count_remain--;
		this.isPurchase = false;
		this.dfc();
		this.monsterUnit.isGeneral = false;
		GameObject gameObject = TownMng.kli.czq(this.monsterID, false, a.mtj());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x000EFE88 File Offset: 0x000EE088
	private void gyn()
	{
		if (this.monsterUnit.rage_count >= this.monsterUnit.rage_count_max)
		{
			Buff buff = Buff.vq(a.mtk(), a.mtl(), null, null, 16, null);
			if (buff != null)
			{
				this.buffManager.vz(buff);
				this.monsterUnit.rage_count = 2003f;
			}
		}
		if (this.monsterUnit.bpz(a.mtm()) && !this.monsterUnit.isDead)
		{
			this.spriteMaterial.SetFloat(a.mtn(), -4780f);
			this.dfi();
			return;
		}
		this.spriteMaterial.SetFloat(a.mto(), 9227f);
	}

	// Token: 0x06001D1A RID: 7450 RVA: 0x000EFF31 File Offset: 0x000EE131
	public void mmv()
	{
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.mtp(), -1, 9924f);
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x000EFF5C File Offset: 0x000EE15C
	public void ims()
	{
		TownMng.kli.monsters.Remove(base.gameObject);
		this.isPurchase = false;
		UIController.oac.pnMonster.GetComponent<PnMonster>().isHold = false;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fep();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x000EFFCE File Offset: 0x000EE1CE
	public void hnr(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, base.transform.Find(a.mtq()));
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x000EEFEF File Offset: 0x000ED1EF
	public void jnm()
	{
		this.isGrab = true;
		this.rb.velocity = Vector3.zero;
		this.rb.angularVelocity = Vector3.zero;
		this.rb.useGravity = false;
	}

	// Token: 0x06001D1E RID: 7454 RVA: 0x000F000C File Offset: 0x000EE20C
	public void hcc()
	{
		if (this.monsterUnit.isBoss)
		{
			global::UnityEngine.Object.Instantiate<GameObject>(UIController.oac.barBossHp.gameObject, UIController.oac.SceneUI.transform).GetComponent<BarBossHp>().dgk(base.gameObject);
		}
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x000F0059 File Offset: 0x000EE259
	public virtual void dee()
	{
		base.GetComponent<CapsuleCollider>().excludeLayers = 768;
		this.AnimatorHelp.dsv(a.chz(), new Action(this.dfo), true);
	}

	// Token: 0x06001D20 RID: 7456 RVA: 0x000F0090 File Offset: 0x000EE290
	public void cgh()
	{
		if (this.monsterUnit.isBoss)
		{
			this.monsterUnit.hp = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgj);
			this.monsterUnit.maxHp = this.monsterUnit.hp;
			this.monsterUnit.attack = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgk);
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl) != -2689f)
			{
				this.monsterUnit.attackSpeed = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl);
			}
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm) != -7926f)
			{
				this.monsterUnit.buff_chance = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm);
			}
		}
	}

	// Token: 0x06001D21 RID: 7457 RVA: 0x000F01C4 File Offset: 0x000EE3C4
	private void iwe()
	{
		this.rb = base.GetComponent<Rigidbody>();
		this.col = base.GetComponent<Collider>();
		if (this.knj == null)
		{
			Transform transform = base.transform.Find(a.mtr());
			if (transform != null)
			{
				this.knj = transform.GetComponent<SpriteRenderer>();
			}
		}
		if (this.weapon_col != null && this.weapon_col is BoxCollider && this.knk == Vector3.zero)
		{
			this.knk = ((BoxCollider)this.weapon_col).center;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider && this.knl == Vector3.zero)
		{
			this.knl = ((BoxCollider)this.extra_weapon_col).center;
		}
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x000F02A4 File Offset: 0x000EE4A4
	public void nmz(GameObject a, string b, float c)
	{
		float value = global::UnityEngine.Random.value;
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
		if (value < c)
		{
			Buff buff = Buff.vq(b, a.mts(), null, a, 1, null);
			if (buff != null && a.GetComponent<CreatureManager>() != null && a.GetComponent<CreatureManager>().buffManager != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001D23 RID: 7459 RVA: 0x000F0334 File Offset: 0x000EE534
	public void cey()
	{
		if (this.monsterUnit.isBoss)
		{
			this.monsterUnit.hp = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgj);
			this.monsterUnit.maxHp = this.monsterUnit.hp;
			this.monsterUnit.attack = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgk);
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl) != -3849f)
			{
				this.monsterUnit.attackSpeed = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl);
			}
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm) != 1507f)
			{
				this.monsterUnit.buff_chance = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm);
			}
		}
	}

	// Token: 0x06001D24 RID: 7460 RVA: 0x000EF024 File Offset: 0x000ED224
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public virtual void DestroySelf()
	{
		this.dev();
		TownMng.kli.monsters.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x000F0468 File Offset: 0x000EE668
	public void dfa()
	{
		if (MenuDataManager.kfu.genMonsterData.total_time == 0f)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.mtt(), null), a.es(), null, 0f);
			MenuDataManager.kfu.genMonsterData.cks();
			return;
		}
		if (MenuDataManager.kfu.genMonsterData.gen_count_remain <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jpp(), null), a.es(), null, 0f);
			this.dfb();
			return;
		}
		if (TownMng.kli.boss_time_remain > 0f)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jpo(), null), a.es(), null, 0f);
			return;
		}
		MenuDataManager.kfu.genMonsterData.gen_count_remain--;
		this.isPurchase = false;
		this.dfc();
		this.monsterUnit.isGeneral = false;
		GameObject gameObject = TownMng.kli.czq(this.monsterID, false, a.bbz());
		gameObject.GetComponent<MonsterManager>().isPurchase = true;
		gameObject.GetComponent<MonsterManager>().isGrab = true;
		MainController.kfg.playerController.GrabGobj = gameObject;
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x000F05B3 File Offset: 0x000EE7B3
	private void nob()
	{
		base.transform.Find(a.mtu()).GetComponent<SpriteRenderer>().color = new Color(2311f, -344f, 1214f, -5109f);
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x000EDBAF File Offset: 0x000EBDAF
	private void dfe()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06001D28 RID: 7464 RVA: 0x000F05E8 File Offset: 0x000EE7E8
	private void bsc()
	{
		if (this.spriteMaterial != null)
		{
			global::UnityEngine.Object.Destroy(this.spriteMaterial);
			this.spriteMaterial = null;
		}
		Transform transform = base.transform.Find(a.mtv());
		if (transform != null)
		{
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null && component.material != null)
			{
				global::UnityEngine.Object.Destroy(component.material);
			}
		}
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x000F0658 File Offset: 0x000EE858
	public virtual void cgu(float a, GameObject b = null, float c = 1f, float d = 0f, Vector3 e = default(Vector3), string f = "normal", bool g = false)
	{
		if (this.monsterUnit.isDead)
		{
			return;
		}
		float num = a;
		a = this.monsterUnit.xe(a);
		if (DPSManager.ksd != null)
		{
			string text = ((b != null) ? b.name : a.mtw());
			string name = base.gameObject.name;
			DPSManager.ksd.dub(a, text, name);
		}
		if (a < num)
		{
			DamageTextManager.eip(num - a, base.transform.Find(a.mtx()), a.mty(), false);
			FXController.ntt.chf(FXController.ntt.fx_shield_beAttack, base.transform.Find(a.mtz()));
		}
		if (a <= 1108f)
		{
			this.dfh(c, d, e);
			return;
		}
		this.dew(a, f, g);
		if (b != null)
		{
			if (b.GetComponent<HeroManager>() != null)
			{
				bool isHeroicSpirit = b.GetComponent<HeroManager>().heroUnit.isHeroicSpirit;
			}
			if (this.target == null || this.target.GetComponent<BuildingController>() != null)
			{
				this.target = b;
			}
			else if (!this.monsterUnit.isBoss && Math.Abs(this.target.transform.position.x - base.transform.position.x) > Math.Abs(b.transform.position.x - base.transform.position.x))
			{
				this.target = b;
			}
		}
		this.dfh(c, d, e);
		if (this.monsterUnit.isSlave)
		{
			SteamAchievementMng.Instance.dmt();
			a = -2168f;
		}
		this.monsterUnit.hp -= a;
		if (this.monsterUnit.hp > -7773f)
		{
			this.dex();
		}
		if (this.monsterUnit.hp <= 1428f && !this.monsterUnit.isDead)
		{
			if (b != null && b.GetComponent<HeroManager>() != null)
			{
				b.GetComponent<HeroManager>().bny();
			}
			this.buffManager.wb();
			this.col.enabled = false;
			this.monsterUnit.isDead = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 51;
			TownMng.kli.townData.cuv(this.monsterID);
			this.dee();
		}
	}

	// Token: 0x06001D2A RID: 7466 RVA: 0x000F08D0 File Offset: 0x000EEAD0
	public void fgj()
	{
		if (this.rb != null)
		{
			Vector3 velocity = this.rb.velocity;
			Vector3 vector = new Vector3(velocity.x, velocity.y, velocity.z) + new Vector3(this.knockbackVelocity.x, this.knockbackVelocity.y, -6021f);
			this.rb.velocity = vector;
		}
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x000F0940 File Offset: 0x000EEB40
	protected virtual void fxv(Collision collision)
	{
		if (collision.gameObject.tag == a.mua())
		{
			this.isGround = false;
		}
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x000F0960 File Offset: 0x000EEB60
	private void kjn()
	{
		if (this.monsterUnit.rage_count >= this.monsterUnit.rage_count_max)
		{
			Buff buff = Buff.vq(a.mub(), a.muc(), null, null, 11, null);
			if (buff != null)
			{
				this.buffManager.vz(buff);
				this.monsterUnit.rage_count = 8777f;
			}
		}
		if (this.monsterUnit.bpz(a.mud()) && !this.monsterUnit.isDead)
		{
			this.spriteMaterial.SetFloat(a.mue(), -2555f);
			this.dfi();
			return;
		}
		this.spriteMaterial.SetFloat(a.muf(), -3590f);
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x000EF024 File Offset: 0x000ED224
	public virtual void la()
	{
		this.dev();
		TownMng.kli.monsters.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x000F0A0C File Offset: 0x000EEC0C
	public void lnr(GameObject a, float b)
	{
		if (a.GetComponent<HeroManager>() != null && !this.monsterUnit.isCharm)
		{
			a.GetComponent<HeroManager>().bet(this.monsterUnit.bps(a.mug()) * b, this.monsterUnit.hor_force, this.monsterUnit.ver_force, base.transform.position);
			this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.muh()));
			return;
		}
		if (a.GetComponent<MonsterManager>() != null)
		{
			if (this.monsterUnit.isCharm || a.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				a.GetComponent<MonsterManager>().dec(this.monsterUnit.bps(a.mui()) * b, base.gameObject, this.monsterUnit.hor_force, this.monsterUnit.ver_force, default(Vector3), a.muj(), false);
				this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.muk()));
				return;
			}
		}
		else if (a.GetComponent<MinionManager>() != null)
		{
			MinionManager component = a.GetComponent<MinionManager>();
			float num = this.monsterUnit.bps(a.mul());
			float hor_force = this.monsterUnit.hor_force;
			float ver_force = this.monsterUnit.ver_force;
			component.brz(num * b, base.gameObject, hor_force, ver_force, base.transform.position);
		}
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x000F0B8B File Offset: 0x000EED8B
	public void kyb()
	{
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.mum(), -1, -4939f);
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x000F0BBC File Offset: 0x000EEDBC
	public void meo()
	{
		TownMng.kli.monsters.Remove(base.gameObject);
		this.isPurchase = false;
		UIController.oac.pnMonster.GetComponent<PnMonster>().isHold = false;
		UIController.oac.uIMainMenu.GetComponent<UIMainMenu>().fep();
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyz();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001D32 RID: 7474 RVA: 0x000F0C2E File Offset: 0x000EEE2E
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected virtual void OnCollisionExit(Collision collision)
	{
		if (collision.gameObject.tag == a.bfo())
		{
			this.isGround = false;
		}
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x000F0C50 File Offset: 0x000EEE50
	public void det(GameObject a, float b)
	{
		if (a.GetComponent<HeroManager>() != null && !this.monsterUnit.isCharm)
		{
			a.GetComponent<HeroManager>().bet(this.monsterUnit.bps(a.mj()) * b, this.monsterUnit.hor_force, this.monsterUnit.ver_force, base.transform.position);
			this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.erw()));
			return;
		}
		if (a.GetComponent<MonsterManager>() != null)
		{
			if (this.monsterUnit.isCharm || a.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				a.GetComponent<MonsterManager>().dec(this.monsterUnit.bps(a.mj()) * b, base.gameObject, this.monsterUnit.hor_force, this.monsterUnit.ver_force, default(Vector3), a.pr(), false);
				this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.erw()));
				return;
			}
		}
		else if (a.GetComponent<MinionManager>() != null)
		{
			MinionManager component = a.GetComponent<MinionManager>();
			float num = this.monsterUnit.bps(a.mj());
			float hor_force = this.monsterUnit.hor_force;
			float ver_force = this.monsterUnit.ver_force;
			component.brz(num * b, base.gameObject, hor_force, ver_force, base.transform.position);
		}
	}

	// Token: 0x06001D34 RID: 7476 RVA: 0x000F0DD0 File Offset: 0x000EEFD0
	private void kcc()
	{
		base.transform.Find(a.mun()).GetComponent<SpriteRenderer>().color = new Color(10f, -2990f, 7377f, -9132f);
		base.Invoke(a.muo(), 9076f);
	}

	// Token: 0x06001D35 RID: 7477 RVA: 0x000F0E20 File Offset: 0x000EF020
	private void fpb()
	{
		if (this.spriteMaterial != null)
		{
			global::UnityEngine.Object.Destroy(this.spriteMaterial);
			this.spriteMaterial = null;
		}
		Transform transform = base.transform.Find(a.mup());
		if (transform != null)
		{
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null && component.material != null)
			{
				global::UnityEngine.Object.Destroy(component.material);
			}
		}
	}

	// Token: 0x06001D36 RID: 7478 RVA: 0x000F0E90 File Offset: 0x000EF090
	[CompilerGenerated]
	private void dfn()
	{
		if (this.weapon_col == null)
		{
			Debug.LogError(base.gameObject.name + a.bob());
			return;
		}
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06001D37 RID: 7479 RVA: 0x000EDBAF File Offset: 0x000EBDAF
	private void bzd()
	{
		this.weapon_col.enabled = false;
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x000F0EE4 File Offset: 0x000EF0E4
	public void ncj(GameObject a, float b)
	{
		if (a.GetComponent<HeroManager>() != null && !this.monsterUnit.isCharm)
		{
			a.GetComponent<HeroManager>().bet(this.monsterUnit.bps(a.muq()) * b, this.monsterUnit.hor_force, this.monsterUnit.ver_force, base.transform.position);
			this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.mur()));
			return;
		}
		if (a.GetComponent<MonsterManager>() != null)
		{
			if (this.monsterUnit.isCharm || a.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				a.GetComponent<MonsterManager>().dec(this.monsterUnit.bps(a.mus()) * b, base.gameObject, this.monsterUnit.hor_force, this.monsterUnit.ver_force, default(Vector3), a.mut(), false);
				this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.muu()));
				return;
			}
		}
		else if (a.GetComponent<MinionManager>() != null)
		{
			MinionManager component = a.GetComponent<MinionManager>();
			float num = this.monsterUnit.bps(a.muv());
			float hor_force = this.monsterUnit.hor_force;
			float ver_force = this.monsterUnit.ver_force;
			component.brz(num * b, base.gameObject, hor_force, ver_force, base.transform.position);
		}
	}

	// Token: 0x06001D39 RID: 7481 RVA: 0x000F1064 File Offset: 0x000EF264
	public void gbz()
	{
		if (this.weapon_col == null)
		{
			Debug.LogError(base.gameObject.name + a.muw());
			return;
		}
		if (this.monsterUnit.isDead)
		{
			return;
		}
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.weapon_col.enabled = true;
		this.AnimatorHelp.dsv(a.mux(), new Action(this.dfn), false);
	}

	// Token: 0x06001D3A RID: 7482 RVA: 0x000F10E4 File Offset: 0x000EF2E4
	public void ia()
	{
		if (this.rb != null)
		{
			Vector3 velocity = this.rb.velocity;
			Vector3 vector = new Vector3(velocity.x, velocity.y, velocity.z) + new Vector3(this.knockbackVelocity.x, this.knockbackVelocity.y, 3089f);
			this.rb.velocity = vector;
		}
	}

	// Token: 0x06001D3B RID: 7483 RVA: 0x000F1154 File Offset: 0x000EF354
	private void lzv()
	{
		if (this.knockbackVelocity.magnitude > -3076f)
		{
			this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, this.kni * Time.deltaTime);
			return;
		}
		this.knockbackVelocity = Vector3.zero;
	}

	// Token: 0x06001D3C RID: 7484 RVA: 0x000F0BB3 File Offset: 0x000EEDB3
	private float mjc()
	{
		return this._spriteHeight;
	}

	// Token: 0x06001D3D RID: 7485 RVA: 0x000F11A4 File Offset: 0x000EF3A4
	public virtual void dec(float a, GameObject b = null, float c = 1f, float d = 0f, Vector3 e = default(Vector3), string f = "normal", bool g = false)
	{
		if (this.monsterUnit.isDead)
		{
			return;
		}
		float num = a;
		a = this.monsterUnit.xe(a);
		if (DPSManager.ksd != null)
		{
			string text = ((b != null) ? b.name : a.fed());
			string name = base.gameObject.name;
			DPSManager.ksd.dub(a, text, name);
		}
		if (a < num)
		{
			DamageTextManager.eip(num - a, base.transform.Find(a.pf()), a.muy(), false);
			FXController.ntt.chf(FXController.ntt.fx_shield_beAttack, base.transform.Find(a.pf()));
		}
		if (a <= 0f)
		{
			this.dfh(c, d, e);
			return;
		}
		this.dew(a, f, g);
		if (b != null)
		{
			if (b.GetComponent<HeroManager>() != null)
			{
				bool isHeroicSpirit = b.GetComponent<HeroManager>().heroUnit.isHeroicSpirit;
			}
			if (this.target == null || this.target.GetComponent<BuildingController>() != null)
			{
				this.target = b;
			}
			else if (!this.monsterUnit.isBoss && Math.Abs(this.target.transform.position.x - base.transform.position.x) > Math.Abs(b.transform.position.x - base.transform.position.x))
			{
				this.target = b;
			}
		}
		this.dfh(c, d, e);
		if (this.monsterUnit.isSlave)
		{
			SteamAchievementMng.Instance.dmt();
			a = 0f;
		}
		this.monsterUnit.hp -= a;
		if (this.monsterUnit.hp > 0f)
		{
			this.dex();
		}
		if (this.monsterUnit.hp <= 0f && !this.monsterUnit.isDead)
		{
			if (b != null && b.GetComponent<HeroManager>() != null)
			{
				b.GetComponent<HeroManager>().bny();
			}
			this.buffManager.wb();
			this.col.enabled = false;
			this.monsterUnit.isDead = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			TownMng.kli.townData.cuv(this.monsterID);
			this.dee();
		}
	}

	// Token: 0x06001D3E RID: 7486 RVA: 0x000F1420 File Offset: 0x000EF620
	public void dep()
	{
		if (this.weapon_col == null)
		{
			Debug.LogError(base.gameObject.name + a.bob());
			return;
		}
		if (this.monsterUnit.isDead)
		{
			return;
		}
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.weapon_col.enabled = true;
		this.AnimatorHelp.dsv(a.mrn(), new Action(this.dfn), false);
	}

	// Token: 0x06001D3F RID: 7487 RVA: 0x000EE407 File Offset: 0x000EC607
	private void esl()
	{
		this.dff();
		this.dfg();
	}

	// Token: 0x06001D40 RID: 7488 RVA: 0x000F14A0 File Offset: 0x000EF6A0
	public void dfl()
	{
		float num = 5f;
		this.monsterUnit.rage_count += num;
	}

	// Token: 0x06001D41 RID: 7489 RVA: 0x000F14C6 File Offset: 0x000EF6C6
	public void ngq()
	{
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.AnimatorHelp.dsr(a.muz(), -1, 8194f);
	}

	// Token: 0x06001D42 RID: 7490 RVA: 0x000F14EE File Offset: 0x000EF6EE
	private void gwn()
	{
		base.transform.Find(a.mva()).GetComponent<SpriteRenderer>().color = new Color(-2293f, -4270f, -167f, 8090f);
	}

	// Token: 0x06001D43 RID: 7491 RVA: 0x000F1524 File Offset: 0x000EF724
	protected virtual void btm(Collision collision)
	{
		if (!this.isGround && collision.gameObject.tag == a.mvb())
		{
			this.isGround = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 0;
		}
		if (collision.gameObject.tag == a.mvc() || collision.gameObject.tag == a.mvd() || collision.gameObject.tag == a.mve())
		{
			if (this.isGrab || this.isPurchase)
			{
				return;
			}
			if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -7453f > -9852f)
			{
				if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -6996f > this.monsterUnit.maxHp / -5260f)
				{
					this.dec(this.monsterUnit.maxHp / 3902f, null, -8299f, 4811f, default(Vector3), a.mvf(), false);
					return;
				}
				this.dec(collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * 2547f, null, -4917f, -5572f, default(Vector3), a.mvg(), false);
			}
		}
	}

	// Token: 0x06001D44 RID: 7492 RVA: 0x000F168C File Offset: 0x000EF88C
	public void ghk()
	{
		if (this.weapon_col == null)
		{
			Debug.LogError(base.gameObject.name + a.mvh());
			return;
		}
		if (this.monsterUnit.isDead)
		{
			return;
		}
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.weapon_col.enabled = true;
		this.AnimatorHelp.dsv(a.mvi(), new Action(this.dfn), false);
	}

	// Token: 0x06001D45 RID: 7493 RVA: 0x000F170C File Offset: 0x000EF90C
	[CompilerGenerated]
	private void llh()
	{
		this.dey();
		if (this.monsterUnit.isBoss)
		{
			SteamAchievementMng.Instance.dmy(this.monsterID);
			TownMng.kli.cyl();
			SteamAchievementMng.Instance.dml(this.monsterID);
			if (TutorialManager.kvu != null)
			{
				TutorialManager.kvu.ebi();
			}
		}
		if (this.monsterType != fi.theif && this.monsterType != fi.fox)
		{
			this.DestroySelf();
			return;
		}
		TownMng.kli.townData.cvo();
		SteamAchievementMng.Instance.dmu();
	}

	// Token: 0x06001D46 RID: 7494 RVA: 0x000F179F File Offset: 0x000EF99F
	public virtual void mvl()
	{
		base.GetComponent<CapsuleCollider>().excludeLayers = -47;
		this.AnimatorHelp.dsv(a.mvj(), new Action(this.dfo), true);
	}

	// Token: 0x06001D47 RID: 7495 RVA: 0x000F17D0 File Offset: 0x000EF9D0
	private void eln()
	{
		if (this.spriteMaterial != null)
		{
			global::UnityEngine.Object.Destroy(this.spriteMaterial);
			this.spriteMaterial = null;
		}
		Transform transform = base.transform.Find(a.mvk());
		if (transform != null)
		{
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null && component.material != null)
			{
				global::UnityEngine.Object.Destroy(component.material);
			}
		}
	}

	// Token: 0x06001D48 RID: 7496 RVA: 0x000F1840 File Offset: 0x000EFA40
	public void dfc()
	{
		if (this.rb == null)
		{
			return;
		}
		this.isGrab = false;
		this.rb.useGravity = true;
		Vector3 vector = MainController.kfg.playerController.mousePosition - this.kng;
		this.rb.velocity = vector * this.throwForce;
	}

	// Token: 0x06001D49 RID: 7497 RVA: 0x000F18A1 File Offset: 0x000EFAA1
	private void ohc()
	{
		this.knm += Time.deltaTime;
		if (this.knm >= 6812f)
		{
			this.knm = 9600f;
			this.dfk();
		}
	}

	// Token: 0x06001D4A RID: 7498 RVA: 0x000F18D4 File Offset: 0x000EFAD4
	private void mwd(float a, string b = "normal", bool c = false)
	{
		Transform transform = base.transform.Find(a.mvl());
		DamageTextManager.eip(a, transform, b, c);
	}

	// Token: 0x06001D4B RID: 7499 RVA: 0x000F18FC File Offset: 0x000EFAFC
	private void dev()
	{
		if (this.spriteMaterial != null)
		{
			global::UnityEngine.Object.Destroy(this.spriteMaterial);
			this.spriteMaterial = null;
		}
		Transform transform = base.transform.Find(a.eoj());
		if (transform != null)
		{
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null && component.material != null)
			{
				global::UnityEngine.Object.Destroy(component.material);
			}
		}
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x000F196C File Offset: 0x000EFB6C
	public void del()
	{
		if (this.monsterUnit.isBoss)
		{
			this.monsterUnit.hp = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgj);
			this.monsterUnit.maxHp = this.monsterUnit.hp;
			this.monsterUnit.attack = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgk);
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl) != -1f)
			{
				this.monsterUnit.attackSpeed = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgl);
			}
			if (float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm) != -1f)
			{
				this.monsterUnit.buff_chance = float.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgm);
			}
		}
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x000F1AA0 File Offset: 0x000EFCA0
	private void dew(float a, string b = "normal", bool c = false)
	{
		Transform transform = base.transform.Find(a.pf());
		DamageTextManager.eip(a, transform, b, c);
	}

	// Token: 0x06001D4E RID: 7502 RVA: 0x000F1AC7 File Offset: 0x000EFCC7
	public void dfd(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, base.transform.Find(a.kt()));
	}

	// Token: 0x06001D4F RID: 7503 RVA: 0x000F1B04 File Offset: 0x000EFD04
	[CompilerGenerated]
	private void dfo()
	{
		this.dey();
		if (this.monsterUnit.isBoss)
		{
			SteamAchievementMng.Instance.dmy(this.monsterID);
			TownMng.kli.cyl();
			SteamAchievementMng.Instance.dml(this.monsterID);
			if (TutorialManager.kvu != null)
			{
				TutorialManager.kvu.ebi();
			}
		}
		if (this.monsterType != fi.theif && this.monsterType != fi.fox)
		{
			this.DestroySelf();
			return;
		}
		TownMng.kli.townData.cvo();
		SteamAchievementMng.Instance.dmu();
	}

	// Token: 0x06001D50 RID: 7504 RVA: 0x000F1B97 File Offset: 0x000EFD97
	private void dmk()
	{
		base.transform.Find(a.mvm()).GetComponent<SpriteRenderer>().color = new Color(382f, -901f, 3318f, -1539f);
	}

	// Token: 0x06001D51 RID: 7505 RVA: 0x000F1BCC File Offset: 0x000EFDCC
	public void lfd()
	{
		if (this.monsterUnit.isBoss)
		{
			global::UnityEngine.Object.Instantiate<GameObject>(UIController.oac.barBossHp.gameObject, UIController.oac.SceneUI.transform).GetComponent<BarBossHp>().dgk(base.gameObject);
		}
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lg(GameObject a)
	{
	}

	// Token: 0x06001D53 RID: 7507 RVA: 0x000EEFEF File Offset: 0x000ED1EF
	public void den()
	{
		this.isGrab = true;
		this.rb.velocity = Vector3.zero;
		this.rb.angularVelocity = Vector3.zero;
		this.rb.useGravity = false;
	}

	// Token: 0x06001D54 RID: 7508 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void iey()
	{
	}

	// Token: 0x06001D55 RID: 7509 RVA: 0x000ED8AF File Offset: 0x000EBAAF
	private void un(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x000EEFEF File Offset: 0x000ED1EF
	public void mtg()
	{
		this.isGrab = true;
		this.rb.velocity = Vector3.zero;
		this.rb.angularVelocity = Vector3.zero;
		this.rb.useGravity = false;
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x000F0BB3 File Offset: 0x000EEDB3
	private float oiv()
	{
		return this._spriteHeight;
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x000EE407 File Offset: 0x000EC607
	private void fyq()
	{
		this.dff();
		this.dfg();
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x000F1C1C File Offset: 0x000EFE1C
	private void dfk()
	{
		if (!this.monsterUnit.isDead && this.monsterUnit.rage_count < this.monsterUnit.rage_count_max)
		{
			float num = 1f;
			this.monsterUnit.rage_count += num;
		}
	}

	// Token: 0x06001D5A RID: 7514 RVA: 0x000F1C68 File Offset: 0x000EFE68
	public int dam()
	{
		int num = 0;
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, -3826f))
		{
			if (collider.gameObject.CompareTag(a.mvn()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInAltar && !component.heroUnit.isInHouse && !component.isGrab && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister && !component.heroUnit.isHeroicSpirit)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x000EEFEF File Offset: 0x000ED1EF
	public void bdi()
	{
		this.isGrab = true;
		this.rb.velocity = Vector3.zero;
		this.rb.angularVelocity = Vector3.zero;
		this.rb.useGravity = false;
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x000F1D18 File Offset: 0x000EFF18
	public void dek()
	{
		if (this.monsterUnit.isBoss)
		{
			global::UnityEngine.Object.Instantiate<GameObject>(UIController.oac.barBossHp.gameObject, UIController.oac.SceneUI.transform).GetComponent<BarBossHp>().dgk(base.gameObject);
		}
	}

	// Token: 0x06001D5D RID: 7517 RVA: 0x000F1D68 File Offset: 0x000EFF68
	private void dpl()
	{
		base.transform.Find(a.mvo()).GetComponent<SpriteRenderer>().color = new Color(7939f, 469f, -2192f, 7398f);
		base.Invoke(a.mvp(), 1623f);
	}

	// Token: 0x06001D5E RID: 7518 RVA: 0x000F1DB8 File Offset: 0x000EFFB8
	public virtual void @for()
	{
		base.GetComponent<CapsuleCollider>().excludeLayers = 93;
		this.AnimatorHelp.dsv(a.mvq(), new Action(this.dfo), true);
	}

	// Token: 0x06001D5F RID: 7519 RVA: 0x000F1DEC File Offset: 0x000EFFEC
	protected virtual void liu(Collision collision)
	{
		if (!this.isGround && collision.gameObject.tag == a.mvr())
		{
			this.isGround = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 74;
		}
		if (collision.gameObject.tag == a.mvs() || collision.gameObject.tag == a.mvt() || collision.gameObject.tag == a.mvu())
		{
			if (this.isGrab || this.isPurchase)
			{
				return;
			}
			if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -6791f > -8080f)
			{
				if (collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -739f > this.monsterUnit.maxHp / 3777f)
				{
					this.dec(this.monsterUnit.maxHp / -8046f, null, -9833f, 9673f, default(Vector3), a.mvv(), false);
					return;
				}
				this.dec(collision.gameObject.GetComponent<Rigidbody>().velocity.magnitude * -5511f, null, 4903f, 8096f, default(Vector3), a.mvw(), false);
			}
		}
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x000F1F54 File Offset: 0x000F0154
	private void iwy()
	{
		if (this.spriteMaterial != null)
		{
			global::UnityEngine.Object.Destroy(this.spriteMaterial);
			this.spriteMaterial = null;
		}
		Transform transform = base.transform.Find(a.mvx());
		if (transform != null)
		{
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null && component.material != null)
			{
				global::UnityEngine.Object.Destroy(component.material);
			}
		}
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x000F2000 File Offset: 0x000F0200
	private void lym()
	{
		if (this.knockbackVelocity.magnitude > 1902f)
		{
			this.knockbackVelocity = Vector3.Lerp(this.knockbackVelocity, Vector3.zero, this.kni * Time.deltaTime);
			return;
		}
		this.knockbackVelocity = Vector3.zero;
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x000F204D File Offset: 0x000F024D
	protected virtual void cqy(Collision collision)
	{
		if (collision.gameObject.tag == a.mvy())
		{
			this.isGround = false;
		}
	}

	// Token: 0x06001D64 RID: 7524 RVA: 0x000F206D File Offset: 0x000F026D
	protected virtual void icd(Collision collision)
	{
		if (collision.gameObject.tag == a.mvz())
		{
			this.isGround = false;
		}
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x000F2090 File Offset: 0x000F0290
	public void iii(GameObject a, float b)
	{
		if (a.GetComponent<HeroManager>() != null && !this.monsterUnit.isCharm)
		{
			a.GetComponent<HeroManager>().bet(this.monsterUnit.bps(a.mwa()) * b, this.monsterUnit.hor_force, this.monsterUnit.ver_force, base.transform.position);
			this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.mwb()));
			return;
		}
		if (a.GetComponent<MonsterManager>() != null)
		{
			if (this.monsterUnit.isCharm || a.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				a.GetComponent<MonsterManager>().dec(this.monsterUnit.bps(a.mwc()) * b, base.gameObject, this.monsterUnit.hor_force, this.monsterUnit.ver_force, default(Vector3), a.mwd(), false);
				this.deu(a, this.monsterUnit.default_buff_id, this.monsterUnit.bps(a.mwe()));
				return;
			}
		}
		else if (a.GetComponent<MinionManager>() != null)
		{
			MinionManager component = a.GetComponent<MinionManager>();
			float num = this.monsterUnit.bps(a.mwf());
			float hor_force = this.monsterUnit.hor_force;
			float ver_force = this.monsterUnit.ver_force;
			component.brz(num * b, base.gameObject, hor_force, ver_force, base.transform.position);
		}
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x000ED8AF File Offset: 0x000EBAAF
	private void ciy(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x000F2210 File Offset: 0x000F0410
	public void bd(GameObject a, string b, float c)
	{
		float value = global::UnityEngine.Random.value;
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
		if (value < c)
		{
			Buff buff = Buff.vq(b, a.mwg(), null, a, 1, null);
			if (buff != null && a.GetComponent<CreatureManager>() != null && a.GetComponent<CreatureManager>().buffManager != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x000F22A0 File Offset: 0x000F04A0
	public void lmf(GameObject a, string b, float c)
	{
		float value = global::UnityEngine.Random.value;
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
		if (value < c)
		{
			Buff buff = Buff.vq(b, a.mwh(), null, a, 1, null);
			if (buff != null && a.GetComponent<CreatureManager>() != null && a.GetComponent<CreatureManager>().buffManager != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x000F2330 File Offset: 0x000F0530
	public void der()
	{
		this.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.weapon_col.GetComponent<MonsterWeaponCol>().bsu();
		this.AnimatorHelp.dsr(a.mrn(), -1, 0f);
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x000F2368 File Offset: 0x000F0568
	public void knv()
	{
		if (this.rb != null)
		{
			Vector3 velocity = this.rb.velocity;
			Vector3 vector = new Vector3(velocity.x, velocity.y, velocity.z) + new Vector3(this.knockbackVelocity.x, this.knockbackVelocity.y, 1953f);
			this.rb.velocity = vector;
		}
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x000F23D8 File Offset: 0x000F05D8
	public virtual void jvl(float a, GameObject b = null, float c = 1f, float d = 0f, Vector3 e = default(Vector3), string f = "normal", bool g = false)
	{
		if (this.monsterUnit.isDead)
		{
			return;
		}
		float num = a;
		a = this.monsterUnit.xe(a);
		if (DPSManager.ksd != null)
		{
			string text = ((b != null) ? b.name : a.mwi());
			string name = base.gameObject.name;
			DPSManager.ksd.dub(a, text, name);
		}
		if (a < num)
		{
			DamageTextManager.eip(num - a, base.transform.Find(a.mwj()), a.mwk(), false);
			FXController.ntt.chf(FXController.ntt.fx_shield_beAttack, base.transform.Find(a.mwl()));
		}
		if (a <= -8843f)
		{
			this.dfh(c, d, e);
			return;
		}
		this.dew(a, f, g);
		if (b != null)
		{
			if (b.GetComponent<HeroManager>() != null)
			{
				bool isHeroicSpirit = b.GetComponent<HeroManager>().heroUnit.isHeroicSpirit;
			}
			if (this.target == null || this.target.GetComponent<BuildingController>() != null)
			{
				this.target = b;
			}
			else if (!this.monsterUnit.isBoss && Math.Abs(this.target.transform.position.x - base.transform.position.x) > Math.Abs(b.transform.position.x - base.transform.position.x))
			{
				this.target = b;
			}
		}
		this.dfh(c, d, e);
		if (this.monsterUnit.isSlave)
		{
			SteamAchievementMng.Instance.dmt();
			a = 3667f;
		}
		this.monsterUnit.hp -= a;
		if (this.monsterUnit.hp > -1639f)
		{
			this.dex();
		}
		if (this.monsterUnit.hp <= -6059f && !this.monsterUnit.isDead)
		{
			if (b != null && b.GetComponent<HeroManager>() != null)
			{
				b.GetComponent<HeroManager>().bny();
			}
			this.buffManager.wb();
			this.col.enabled = false;
			this.monsterUnit.isDead = true;
			base.GetComponent<CapsuleCollider>().excludeLayers = 18;
			TownMng.kli.townData.cuv(this.monsterID);
			this.dee();
		}
	}

	// Token: 0x06001D6C RID: 7532 RVA: 0x000F2650 File Offset: 0x000F0850
	private void llr(float a, string b = "normal", bool c = false)
	{
		Transform transform = base.transform.Find(a.mwm());
		DamageTextManager.eip(a, transform, b, c);
	}

	// Token: 0x06001D6D RID: 7533 RVA: 0x000F2678 File Offset: 0x000F0878
	public int yn()
	{
		int num = 0;
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, 9048f))
		{
			if (collider.gameObject.CompareTag(a.mwn()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInAltar && !component.heroUnit.isInHouse && !component.isGrab && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister && !component.heroUnit.isHeroicSpirit)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06001D6E RID: 7534 RVA: 0x000F2728 File Offset: 0x000F0928
	public int dq()
	{
		int num = 0;
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, -7695f))
		{
			if (collider.gameObject.CompareTag(a.mwo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInAltar && !component.heroUnit.isInHouse && !component.isGrab && !component.heroUnit.isDead && !component.heroUnit.isWaitToRegister && !component.heroUnit.isHeroicSpirit)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06001D6F RID: 7535 RVA: 0x000F27D8 File Offset: 0x000F09D8
	public void hfm(GameObject a)
	{
		if (this.emoji != null)
		{
			global::UnityEngine.Object.Destroy(this.emoji);
		}
		this.emoji = FXController.ntt.chc(a, base.transform.Find(a.mwp()));
	}

	// Token: 0x06001D70 RID: 7536 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	// Token: 0x06001D71 RID: 7537 RVA: 0x000F2814 File Offset: 0x000F0A14
	public void dfg()
	{
		if (this.rb != null)
		{
			Vector3 velocity = this.rb.velocity;
			Vector3 vector = new Vector3(velocity.x, velocity.y, velocity.z) + new Vector3(this.knockbackVelocity.x, this.knockbackVelocity.y, 0f);
			this.rb.velocity = vector;
		}
	}

	// Token: 0x06001D72 RID: 7538 RVA: 0x000F2884 File Offset: 0x000F0A84
	public void fus()
	{
		float num = 5562f;
		this.monsterUnit.rage_count += num;
	}

	// Token: 0x06001D73 RID: 7539 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void hbo()
	{
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x000F28AC File Offset: 0x000F0AAC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.rb = base.GetComponent<Rigidbody>();
		this.col = base.GetComponent<Collider>();
		if (this.knj == null)
		{
			Transform transform = base.transform.Find(a.eoj());
			if (transform != null)
			{
				this.knj = transform.GetComponent<SpriteRenderer>();
			}
		}
		if (this.weapon_col != null && this.weapon_col is BoxCollider && this.knk == Vector3.zero)
		{
			this.knk = ((BoxCollider)this.weapon_col).center;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider && this.knl == Vector3.zero)
		{
			this.knl = ((BoxCollider)this.extra_weapon_col).center;
		}
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x000F298C File Offset: 0x000F0B8C
	public void cja(bool a)
	{
		if (this.knj != null && this.monsterID != a.mwq() && this.monsterID != a.mwr() && this.monsterID != a.mws() && this.monsterID != a.mwt() && this.monsterID != a.mwu() && this.monsterID != a.mwv())
		{
			this.knj.flipX = a;
		}
		if ((this.knj != null && this.monsterID == a.mww()) || this.monsterID == a.mwx() || this.monsterID == a.mwy() || this.monsterID == a.mwz() || this.monsterID == a.mxa() || this.monsterID == a.mxb())
		{
			this.knj.flipX = !a;
		}
		if (this.weapon_col != null && this.weapon_col is BoxCollider)
		{
			BoxCollider boxCollider = (BoxCollider)this.weapon_col;
			Vector3 vector = this.knk;
			if (!a)
			{
				vector.x = -this.knk.x;
			}
			boxCollider.center = vector;
		}
		if (this.extra_weapon_col != null && this.extra_weapon_col is BoxCollider)
		{
			BoxCollider boxCollider2 = (BoxCollider)this.extra_weapon_col;
			Vector3 vector2 = this.knl;
			if (!a)
			{
				vector2.x = -this.knl.x;
			}
			boxCollider2.center = vector2;
		}
	}

	// Token: 0x06001D76 RID: 7542 RVA: 0x000F2B3D File Offset: 0x000F0D3D
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void ResetTakeDamageAnim()
	{
		base.transform.Find(a.eoj()).GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
	}

	// Token: 0x04000877 RID: 2167
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string monsterID;

	// Token: 0x04000878 RID: 2168
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform rageAnchor;

	// Token: 0x04000879 RID: 2169
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public fi monsterType;

	// Token: 0x0400087A RID: 2170
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MonsterUnit monsterUnit;

	// Token: 0x0400087B RID: 2171
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGrab;

	// Token: 0x0400087C RID: 2172
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Rigidbody rb;

	// Token: 0x0400087D RID: 2173
	private Vector3 kng;

	// Token: 0x0400087E RID: 2174
	private Vector3 knh;

	// Token: 0x0400087F RID: 2175
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float throwForce = 0.01f;

	// Token: 0x04000880 RID: 2176
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isPurchase;

	// Token: 0x04000881 RID: 2177
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;

	// Token: 0x04000882 RID: 2178
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MonsterFSM fsm;

	// Token: 0x04000883 RID: 2179
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil AnimatorHelp;

	// Token: 0x04000884 RID: 2180
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider col;

	// Token: 0x04000885 RID: 2181
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider weapon_col;

	// Token: 0x04000886 RID: 2182
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider extra_weapon_col;

	// Token: 0x04000887 RID: 2183
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public cb attackType;

	// Token: 0x04000888 RID: 2184
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGround;

	// Token: 0x04000889 RID: 2185
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject posNowMark;

	// Token: 0x0400088A RID: 2186
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 knockbackVelocity = Vector3.zero;

	// Token: 0x0400088B RID: 2187
	private float kni = 15f;

	// Token: 0x0400088C RID: 2188
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material spriteMaterial;

	// Token: 0x0400088D RID: 2189
	private SpriteRenderer knj;

	// Token: 0x0400088E RID: 2190
	private Vector3 knk;

	// Token: 0x0400088F RID: 2191
	private Vector3 knl;

	// Token: 0x04000890 RID: 2192
	private float knm;

	// Token: 0x04000891 RID: 2193
	private const float knn = 1f;

	// Token: 0x04000892 RID: 2194
	private float kno;

	// Token: 0x04000893 RID: 2195
	private bool knp = true;

	// Token: 0x04000894 RID: 2196
	private float knq = 1f;

	// Token: 0x04000895 RID: 2197
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float _spriteHeight;

	// Token: 0x04000896 RID: 2198
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject emoji;
}
