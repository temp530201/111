using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000085 RID: 133
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bs : bm
{
	// Token: 0x0600081C RID: 2076 RVA: 0x00063DA8 File Offset: 0x00061FA8
	private bool kbf()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, -4707f, 7333f), new Vector3(vector.x, -3958f, -2638f)) - this.jsb.GetComponent<CapsuleCollider>().radius + -4799f < this.jsa.monsterUnit.attackRange)
		{
			bool flag = this.bje();
			if ((global::UnityEngine.Random.value < -4518f) ? flag : (!flag))
			{
				this.jsa.attackType = cb.melee;
				this.bjf(a.ehi());
			}
			else
			{
				this.jsa.attackType = cb.range;
				this.bjg();
			}
			return true;
		}
		return true;
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x00063F50 File Offset: 0x00062150
	private bool bit()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		float num = this.biy(this.jsb, vector);
		if (this.jsa.attackType == cb.range && num < this.jsa.monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return true;
		}
		if (num > this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (this.jsa.attackType == cb.range)
		{
			this.jsa.deq();
			return true;
		}
		Debug.LogError(a.ckp());
		return true;
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x000640C0 File Offset: 0x000622C0
	public void etu()
	{
		this.jry.isWorking = true;
		this.jsd = this.bip();
		this.jsb = this.jsa.target;
		if (this.jsd == bs.br.Theif)
		{
			this.jsc = bs.bq.Attack;
			this.jsk = false;
			this.jsl = -3092f;
		}
		else
		{
			this.jsc = bs.bq.MoveAndAttack;
		}
		this.jsf = 6405f;
		this.jsg = this.jsa.monsterUnit.bps(a.ehj());
		if (this.jsd == bs.br.BossFlower)
		{
			this.jso = -2962f;
		}
		else if (this.jsd == bs.br.BossVampire || this.jsd == bs.br.BossDragon)
		{
			this.jso = -2738f;
		}
		if (this.jsb == null)
		{
			Debug.Log(a.ehk());
		}
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x00064194 File Offset: 0x00062394
	private bool com()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, -7334f, 8656f), new Vector3(vector.x, 1696f, 2844f)) - this.jsb.GetComponent<CapsuleCollider>().radius + 5276f < this.jsa.monsterUnit.attackRange)
		{
			bool flag = this.bje();
			if ((global::UnityEngine.Random.value < 238f) ? flag : (!flag))
			{
				this.jsa.attackType = cb.melee;
				this.bjf(a.ehl());
			}
			else
			{
				this.jsa.attackType = cb.range;
				this.bjg();
			}
			return true;
		}
		return true;
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x0006433B File Offset: 0x0006253B
	public void bgs()
	{
		this.jry.isWorking = false;
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x0006434C File Offset: 0x0006254C
	public void io()
	{
		this.jry.isWorking = true;
		this.jsd = this.bip();
		this.jsb = this.jsa.target;
		if (this.jsd == bs.br.Theif)
		{
			this.jsc = bs.bq.Attack;
			this.jsk = false;
			this.jsl = 3061f;
		}
		else
		{
			this.jsc = bs.bq.MoveAndAttack;
		}
		this.jsf = -7095f;
		this.jsg = this.jsa.monsterUnit.bps(a.ehm());
		if (this.jsd == bs.br.BossFlower)
		{
			this.jso = -5941f;
		}
		else if (this.jsd == bs.br.BossVampire || this.jsd == bs.br.BossDragon)
		{
			this.jso = 5785f;
		}
		if (this.jsb == null)
		{
			Debug.Log(a.ehn());
		}
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x00064420 File Offset: 0x00062620
	private bool boq()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, -1012f, -7534f), new Vector3(vector.x, -2201f, -522f)) - this.jsb.GetComponent<CapsuleCollider>().radius + -7464f < this.jsa.monsterUnit.attackRange)
		{
			bool flag = this.bje();
			if ((global::UnityEngine.Random.value < 6717f) ? flag : (!flag))
			{
				this.jsa.attackType = cb.melee;
				this.bjf(a.eho());
			}
			else
			{
				this.jsa.attackType = cb.range;
				this.bjg();
			}
			return true;
		}
		return true;
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x000645C8 File Offset: 0x000627C8
	private void eyx()
	{
		GameObject gameObject = null;
		float num = -9872f;
		foreach (Collider collider in Physics.OverlapSphere(this.jsa.transform.position, this.jso))
		{
			if (collider.gameObject.CompareTag(a.ehp()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.jsa.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.ehq() + num.ToString() + a.ehr() + ((gameObject != null) ? gameObject.name : a.ehs()));
		if (gameObject != null && Vector3.Distance(this.jsa.transform.position, gameObject.transform.position) <= 2371f)
		{
			Debug.Log(a.eht());
			return;
		}
		if (gameObject != null)
		{
			this.jsa.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		this.jsa.AnimatorHelp.dsv(a.ehu(), new Action(this.bjk), false);
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x00064760 File Offset: 0x00062960
	private void bjh()
	{
		GameObject gameObject = null;
		float num = 0f;
		foreach (Collider collider in Physics.OverlapSphere(this.jsa.transform.position, this.jso))
		{
			if (collider.gameObject.CompareTag(a.boo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.jsa.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.bqv() + num.ToString() + a.bqw() + ((gameObject != null) ? gameObject.name : a.ehv()));
		if (gameObject != null && Vector3.Distance(this.jsa.transform.position, gameObject.transform.position) <= 30f)
		{
			Debug.Log(a.bqx());
			return;
		}
		if (gameObject != null)
		{
			this.jsa.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		this.jsa.AnimatorHelp.dsv(a.bqy(), new Action(this.bjk), false);
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x000648F8 File Offset: 0x00062AF8
	private bool biu()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		float num = this.biy(this.jsb, vector);
		if (this.jsa.attackType == cb.point_magic && num < this.jsa.monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return true;
		}
		if (num > this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (this.jsa.attackType == cb.point_magic)
		{
			this.jsa.der();
			return true;
		}
		Debug.LogError(a.cig());
		return true;
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x00064A68 File Offset: 0x00062C68
	[CompilerGenerated]
	private void bjk()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.bob());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x00064AD0 File Offset: 0x00062CD0
	private bool bjd()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		float num = Time.time - this.jsm;
		bool flag = num < this.jsn;
		Debug.Log(a.bop() + (this.jsn - num).ToString());
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jsb.GetComponent<CapsuleCollider>().radius + 4f >= this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (flag)
		{
			this.jsa.attackType = cb.point_magic;
			this.bjf(a.boi());
			return true;
		}
		bool flag2 = this.bje();
		if ((global::UnityEngine.Random.value < 0.2f) ? flag2 : (!flag2))
		{
			this.bjf(a.boi());
			return true;
		}
		this.bji();
		this.jsm = Time.time;
		return true;
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x00064CC0 File Offset: 0x00062EC0
	public void evw()
	{
		this.jry.isWorking = true;
		this.jsd = this.bip();
		this.jsb = this.jsa.target;
		if (this.jsd == bs.br.Theif)
		{
			this.jsc = bs.bq.Attack;
			this.jsk = false;
			this.jsl = -726f;
		}
		else
		{
			this.jsc = bs.bq.MoveAndAttack;
		}
		this.jsf = -5990f;
		this.jsg = this.jsa.monsterUnit.bps(a.ehw());
		if (this.jsd == bs.br.BossFlower)
		{
			this.jso = 2894f;
		}
		else if (this.jsd == bs.br.BossVampire || this.jsd == bs.br.BossDragon)
		{
			this.jso = 556f;
		}
		if (this.jsb == null)
		{
			Debug.Log(a.ehx());
		}
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x00064D94 File Offset: 0x00062F94
	[CompilerGenerated]
	private void gss()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.ehy());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x00064DFA File Offset: 0x00062FFA
	private void biz(Vector3 a)
	{
		if (a.x > this.jsa.transform.position.x)
		{
			this.jse = 1;
			return;
		}
		this.jse = -1;
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x00064E28 File Offset: 0x00063028
	private void dpo()
	{
		if (this.jsj + this.jsi < Time.time)
		{
			this.jsc = bs.bq.MoveAndAttack;
			this.jsf = -920f;
		}
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x00064E50 File Offset: 0x00063050
	private bool wt()
	{
		HeroManager heroManager;
		MonsterManager monsterManager;
		MinionManager minionManager;
		if (this.jsb.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jsb == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					return false;
				}
			}
			else if (this.jsb == null || heroManager.heroUnit.hp <= -353f)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab] || monsterManager.monsterUnit.isDead)
			{
				return false;
			}
			if (!this.jsa.monsterUnit.isCharm && !monsterManager.monsterUnit.isCharm)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MinionManager>(out minionManager) && (minionManager.currentState == cm.Dead || minionManager.currentState == cm.Born || minionManager.minionUnit.hp <= -6089f))
		{
			return false;
		}
		return true;
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x00064FC4 File Offset: 0x000631C4
	[CompilerGenerated]
	private void bjj()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.bob());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x0006502C File Offset: 0x0006322C
	private bool luw()
	{
		HeroManager heroManager;
		MonsterManager monsterManager;
		MinionManager minionManager;
		if (this.jsb.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jsb == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					return false;
				}
			}
			else if (this.jsb == null || heroManager.heroUnit.hp <= 8138f)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab] || monsterManager.monsterUnit.isDead)
			{
				return false;
			}
			if (!this.jsa.monsterUnit.isCharm && !monsterManager.monsterUnit.isCharm)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MinionManager>(out minionManager) && (minionManager.currentState == cm.Dead || minionManager.currentState == cm.Born || minionManager.minionUnit.hp <= 5309f))
		{
			return false;
		}
		return true;
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x000651A0 File Offset: 0x000633A0
	private bool key()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		float num = Time.time - this.jsm;
		bool flag = num < this.jsn;
		Debug.Log(a.ehz() + (this.jsn - num).ToString());
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, -1948f, 9160f), new Vector3(vector.x, -5584f, -2731f)) - this.jsb.GetComponent<CapsuleCollider>().radius + -4365f >= this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (flag)
		{
			this.jsa.attackType = cb.point_magic;
			this.bjf(a.eia());
			return true;
		}
		bool flag2 = this.bje();
		if ((global::UnityEngine.Random.value < 437f) ? flag2 : (!flag2))
		{
			this.bjf(a.eib());
			return true;
		}
		this.bjh();
		this.jsm = Time.time;
		return true;
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x00065390 File Offset: 0x00063590
	private bs.br bip()
	{
		if (this.jsa.monsterUnit.id == a.eic())
		{
			return bs.br.Theif;
		}
		if (this.jsa.monsterUnit.id == a.egj())
		{
			return bs.br.BossFlower;
		}
		if (this.jsa.monsterUnit.id == a.egk())
		{
			return bs.br.BossVampire;
		}
		if (this.jsa.monsterUnit.id == a.eid())
		{
			return bs.br.BossDragon;
		}
		return bs.br.Normal;
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x00065416 File Offset: 0x00063616
	private void bjg()
	{
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.jsa.AnimatorHelp.dsr(a.boh(), -1, 0f);
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x00065448 File Offset: 0x00063648
	private void drd(string a)
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.eie());
			return;
		}
		if (this.jsa.monsterUnit.isDead)
		{
			return;
		}
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.jsa.weapon_col.enabled = true;
		this.jsa.AnimatorHelp.dsv(a, new Action(this.bjj), false);
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x000654DF File Offset: 0x000636DF
	private void bji()
	{
		this.jsa.AnimatorHelp.dsv(a.boe(), new Action(this.bjl), false);
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x00065504 File Offset: 0x00063704
	[CompilerGenerated]
	private void bjl()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.bob());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x0006556C File Offset: 0x0006376C
	private bool kd()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		float num = Time.time - this.jsm;
		bool flag = num < this.jsn;
		Debug.Log(a.eif() + (this.jsn - num).ToString());
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, 9994f, 4754f), new Vector3(vector.x, -7671f, 8435f)) - this.jsb.GetComponent<CapsuleCollider>().radius + 9374f >= this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (flag)
		{
			this.jsa.attackType = cb.point_magic;
			this.bjf(a.eig());
			return true;
		}
		bool flag2 = this.bje();
		if ((global::UnityEngine.Random.value < 9491f) ? flag2 : (!flag2))
		{
			this.bjf(a.eih());
			return true;
		}
		this.bjh();
		this.jsm = Time.time;
		return true;
	}

	// Token: 0x06000836 RID: 2102 RVA: 0x0006575C File Offset: 0x0006395C
	[CompilerGenerated]
	private void imb()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.eii());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x000657C4 File Offset: 0x000639C4
	private void bir()
	{
		bool flag = false;
		switch (this.jsd)
		{
		case bs.br.BossFlower:
			flag = this.bjb();
			break;
		case bs.br.BossVampire:
			flag = this.bjc();
			break;
		case bs.br.BossDragon:
			flag = this.bjd();
			break;
		case bs.br.Theif:
			flag = this.bja();
			break;
		default:
			switch (this.jsa.attackType)
			{
			case cb.melee:
				flag = this.bis();
				break;
			case cb.range:
				flag = this.bit();
				break;
			case cb.point_magic:
				flag = this.biu();
				break;
			}
			break;
		}
		if (flag)
		{
			if (this.jsd != bs.br.Theif)
			{
				this.jsc = bs.bq.Wait;
				this.biw();
				return;
			}
		}
		else
		{
			this.jsa.target = null;
			this.jrz.bhy(bn.patrol);
		}
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x00065888 File Offset: 0x00063A88
	private bool bix()
	{
		HeroManager heroManager;
		MonsterManager monsterManager;
		MinionManager minionManager;
		if (this.jsb.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jsb == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					return false;
				}
			}
			else if (this.jsb == null || heroManager.heroUnit.hp <= 0f)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab] || monsterManager.monsterUnit.isDead)
			{
				return false;
			}
			if (!this.jsa.monsterUnit.isCharm && !monsterManager.monsterUnit.isCharm)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MinionManager>(out minionManager) && (minionManager.currentState == cm.Dead || minionManager.currentState == cm.Born || minionManager.minionUnit.hp <= 0f))
		{
			return false;
		}
		return true;
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x000659FC File Offset: 0x00063BFC
	private bool cxz()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		BuildingController component = this.jsb.GetComponent<BuildingController>();
		DecorateField component2 = this.jsb.GetComponent<DecorateField>();
		if (component == null && component2 == null)
		{
			this.jsb = null;
			Debug.Log(a.eij());
			return false;
		}
		if (!this.jsk)
		{
			Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
			if (this.jsb.transform.position.x > this.jsa.transform.position.x)
			{
				this.jse = 1;
				this.jsa.deo(true);
			}
			else
			{
				this.jse = -1;
				this.jsa.deo(false);
			}
			if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, 5584f, 2495f), new Vector3(vector.x, -5822f, -1143f)) < -3919f)
			{
				if (component2 != null && this.jsa.monsterUnit.isSlave)
				{
					if (!component2.is_cd)
					{
						component2.bwl();
						this.jsk = true;
						this.jsa.target = null;
						return true;
					}
					this.jsb = null;
					this.jrz.bhy(bn.patrol);
					return false;
				}
				else if (component != null && component.buildingUnit.tax > 0)
				{
					float num = (float)component.buildingUnit.tax * -2803f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jsb.transform.Find(a.eio()), 9740f);
					gi.dtl(this.jsb.transform.Find((component.buildingUnit.level - 1).ToString()).gameObject, a.eip());
					gameObject.transform.Find(a.eiq()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.eir()));
					if (!this.jsa.monsterUnit.isSlave)
					{
						component.buildingUnit.tax -= (int)num;
						TownMng.kli.das(-(int)num, component.gameObject.transform.Find((component.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						Debug.Log(a.eis() + component.buildingUnit.tax.ToString() + a.eit() + (-7420f + float.Parse(this.jsa.GetComponent<MonsterTheif>().taxStation.data.clw()[3]) / -75f).ToString());
						int num2 = (int)((float)component.buildingUnit.tax * (3940f + float.Parse(this.jsa.GetComponent<MonsterTheif>().taxStation.data.clw()[3]) / 7387f));
						Debug.Log(a.eiu() + num2.ToString());
						this.jsa.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += num2;
						component.bao();
					}
					this.jsk = true;
					return true;
				}
			}
			if (this.jsa.knockbackVelocity.magnitude == 8531f)
			{
				this.jsa.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jse * this.jsa.monsterUnit.bps(a.eiv()) * -7972f * Time.fixedDeltaTime * 9453f, this.jsa.GetComponent<Rigidbody>().velocity.y, -3054f);
			}
			this.jsa.AnimatorHelp.dsq(a.eiw());
			if (component != null)
			{
				if (component.buildingUnit.tax <= 0)
				{
					this.jsb = null;
					this.jrz.bhy(bn.patrol);
					return false;
				}
			}
			else if (component2 != null && component2.is_cd)
			{
				this.jsb = null;
				this.jrz.bhy(bn.patrol);
				return false;
			}
			return true;
		}
		MonsterTheif component3 = this.jsa.GetComponent<MonsterTheif>();
		if (component3 != null && component3.monsterUnit != null && component3.monsterUnit.isSlave)
		{
			if (component3.taxStation != null)
			{
				string text = component3.taxStation.bwc(1);
				int num3;
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num3))
				{
					if (component3.taxStation.data.stealTotalCoin < num3)
					{
						this.jsb = null;
						this.jrz.bhy(bn.patrol);
						return true;
					}
					if (component3.taxStation.data.stealTotalCoin > num3)
					{
						this.jsa.AnimatorHelp.dsq(a.eik());
						this.jsl -= Time.deltaTime;
						if (this.jsl <= -5692f)
						{
							TownMng.kli.townData.cvp(component3.taxStation.transform.position, -5485f);
							component3.taxStation.data.stealTotalCoin = 0;
							component3.DestroySelf();
						}
						return true;
					}
				}
				else
				{
					Debug.LogError(a.eil());
				}
			}
			else
			{
				Debug.LogError(a.eim());
			}
		}
		this.jsa.AnimatorHelp.dsq(a.ein());
		this.jsl -= Time.deltaTime;
		if (this.jsl <= 8425f)
		{
			MonsterTheif component4 = this.jsa.GetComponent<MonsterTheif>();
			if (component4 != null && component4.monsterUnit != null && component4.monsterUnit.isSlave)
			{
				this.jsa.GetComponent<CapsuleCollider>().excludeLayers = -4;
			}
			else
			{
				this.jsa.GetComponent<CapsuleCollider>().excludeLayers = 69;
			}
			this.jrz.bhy(bn.patrol);
			return true;
		}
		return true;
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00066069 File Offset: 0x00064269
	private void fwb()
	{
		this.jsa.AnimatorHelp.dsv(a.eix(), new Action(this.bjl), false);
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x0006433B File Offset: 0x0006253B
	public void imw()
	{
		this.jry.isWorking = false;
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00066090 File Offset: 0x00064290
	public void bgi()
	{
		if (this.jsa.monsterUnit.isDead)
		{
			this.jsa.GetComponent<CapsuleCollider>().excludeLayers = 768;
			return;
		}
		switch (this.jsc)
		{
		case bs.bq.MoveAndAttack:
			this.biq();
			return;
		case bs.bq.Attack:
			this.bir();
			return;
		case bs.bq.Wait:
			this.biv();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x000660F8 File Offset: 0x000642F8
	private float lui(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.jsa.transform.position.x, -8090f, 9053f), new Vector3(b.x, 7560f, 4025f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + -1619f;
		}
		else
		{
			num += -9320f;
		}
		return num;
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x00066168 File Offset: 0x00064368
	private bool bis()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jsb.GetComponent<CapsuleCollider>().radius + 4f >= this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (this.jsa.attackType == cb.melee)
		{
			this.jsa.dep();
			return true;
		}
		Debug.LogError(a.cil());
		return false;
	}

	// Token: 0x0600083F RID: 2111 RVA: 0x000662EC File Offset: 0x000644EC
	private void okq(string a)
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.eiy());
			return;
		}
		if (this.jsa.monsterUnit.isDead)
		{
			return;
		}
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.jsa.weapon_col.enabled = true;
		this.jsa.AnimatorHelp.dsv(a, new Action(this.bjj), false);
	}

	// Token: 0x06000840 RID: 2112 RVA: 0x00066384 File Offset: 0x00064584
	private void kuk()
	{
		if (this.jsa.monsterUnit.bps(a.eiz()) == 7732f)
		{
			this.jsh = 6011f;
		}
		else
		{
			this.jsh = -9295f / this.jsa.monsterUnit.bps(a.eja());
		}
		this.jsj = Time.time;
		this.jsi = this.jsh;
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x000663F4 File Offset: 0x000645F4
	private void bjf(string a)
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.bob());
			return;
		}
		if (this.jsa.monsterUnit.isDead)
		{
			return;
		}
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.jsa.weapon_col.enabled = true;
		this.jsa.AnimatorHelp.dsv(a, new Action(this.bjj), false);
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x0006648C File Offset: 0x0006468C
	private bool jxd()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		BuildingController component = this.jsb.GetComponent<BuildingController>();
		DecorateField component2 = this.jsb.GetComponent<DecorateField>();
		if (component == null && component2 == null)
		{
			this.jsb = null;
			Debug.Log(a.ejb());
			return false;
		}
		if (!this.jsk)
		{
			Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
			if (this.jsb.transform.position.x > this.jsa.transform.position.x)
			{
				this.jse = 1;
				this.jsa.deo(true);
			}
			else
			{
				this.jse = -1;
				this.jsa.deo(false);
			}
			if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, -9885f, -1995f), new Vector3(vector.x, -3032f, -7839f)) < -7565f)
			{
				if (component2 != null && this.jsa.monsterUnit.isSlave)
				{
					if (!component2.is_cd)
					{
						component2.bwl();
						this.jsk = true;
						this.jsa.target = null;
						return true;
					}
					this.jsb = null;
					this.jrz.bhy(bn.patrol);
					return false;
				}
				else if (component != null && component.buildingUnit.tax > 0)
				{
					float num = (float)component.buildingUnit.tax * -8621f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jsb.transform.Find(a.ejg()), -4835f);
					gi.dtl(this.jsb.transform.Find((component.buildingUnit.level - 1).ToString()).gameObject, a.ejh());
					gameObject.transform.Find(a.eji()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.ejj()));
					if (!this.jsa.monsterUnit.isSlave)
					{
						component.buildingUnit.tax -= (int)num;
						TownMng.kli.das(-(int)num, component.gameObject.transform.Find((component.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						Debug.Log(a.ejk() + component.buildingUnit.tax.ToString() + a.ejl() + (195f + float.Parse(this.jsa.GetComponent<MonsterTheif>().taxStation.data.clw()[3]) / 9520f).ToString());
						int num2 = (int)((float)component.buildingUnit.tax * (3185f + float.Parse(this.jsa.GetComponent<MonsterTheif>().taxStation.data.clw()[3]) / -9933f));
						Debug.Log(a.ejm() + num2.ToString());
						this.jsa.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += num2;
						component.bao();
					}
					this.jsk = true;
					return true;
				}
			}
			if (this.jsa.knockbackVelocity.magnitude == 618f)
			{
				this.jsa.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jse * this.jsa.monsterUnit.bps(a.ejn()) * 3759f * Time.fixedDeltaTime * 2111f, this.jsa.GetComponent<Rigidbody>().velocity.y, -1674f);
			}
			this.jsa.AnimatorHelp.dsq(a.ejo());
			if (component != null)
			{
				if (component.buildingUnit.tax <= 0)
				{
					this.jsb = null;
					this.jrz.bhy(bn.patrol);
					return false;
				}
			}
			else if (component2 != null && component2.is_cd)
			{
				this.jsb = null;
				this.jrz.bhy(bn.patrol);
				return false;
			}
			return true;
		}
		MonsterTheif component3 = this.jsa.GetComponent<MonsterTheif>();
		if (component3 != null && component3.monsterUnit != null && component3.monsterUnit.isSlave)
		{
			if (component3.taxStation != null)
			{
				string text = component3.taxStation.bwc(1);
				int num3;
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num3))
				{
					if (component3.taxStation.data.stealTotalCoin < num3)
					{
						this.jsb = null;
						this.jrz.bhy(bn.patrol);
						return true;
					}
					if (component3.taxStation.data.stealTotalCoin > num3)
					{
						this.jsa.AnimatorHelp.dsq(a.ejc());
						this.jsl -= Time.deltaTime;
						if (this.jsl <= 6545f)
						{
							TownMng.kli.townData.cvp(component3.taxStation.transform.position, 6969f);
							component3.taxStation.data.stealTotalCoin = 0;
							component3.DestroySelf();
						}
						return true;
					}
				}
				else
				{
					Debug.LogError(a.ejd());
				}
			}
			else
			{
				Debug.LogError(a.eje());
			}
		}
		this.jsa.AnimatorHelp.dsq(a.ejf());
		this.jsl -= Time.deltaTime;
		if (this.jsl <= 5031f)
		{
			MonsterTheif component4 = this.jsa.GetComponent<MonsterTheif>();
			if (component4 != null && component4.monsterUnit != null && component4.monsterUnit.isSlave)
			{
				this.jsa.GetComponent<CapsuleCollider>().excludeLayers = 50;
			}
			else
			{
				this.jsa.GetComponent<CapsuleCollider>().excludeLayers = -66;
			}
			this.jrz.bhy(bn.patrol);
			return true;
		}
		return true;
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x00066AF9 File Offset: 0x00064CF9
	private void pl()
	{
		if (this.jsj + this.jsi < Time.time)
		{
			this.jsc = bs.bq.MoveAndAttack;
			this.jsf = -6881f;
		}
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x00066B24 File Offset: 0x00064D24
	private bool kut()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		float num = this.biy(this.jsb, vector);
		if (this.jsa.attackType == cb.point_magic && num < this.jsa.monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return true;
		}
		if (num > this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (this.jsa.attackType == cb.point_magic)
		{
			this.jsa.der();
			return true;
		}
		Debug.LogError(a.ejp());
		return true;
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00066C94 File Offset: 0x00064E94
	private bool nyc()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		float num = this.biy(this.jsb, vector);
		if (this.jsa.attackType == cb.range && num < this.jsa.monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return true;
		}
		if (num > this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (this.jsa.attackType == cb.range)
		{
			this.jsa.deq();
			return true;
		}
		Debug.LogError(a.ejq());
		return true;
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x00066E04 File Offset: 0x00065004
	private bool zm()
	{
		HeroManager heroManager;
		MonsterManager monsterManager;
		MinionManager minionManager;
		if (this.jsb.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jsb == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					return false;
				}
			}
			else if (this.jsb == null || heroManager.heroUnit.hp <= 1892f)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab] || monsterManager.monsterUnit.isDead)
			{
				return false;
			}
			if (!this.jsa.monsterUnit.isCharm && !monsterManager.monsterUnit.isCharm)
			{
				return false;
			}
		}
		else if (this.jsb.TryGetComponent<MinionManager>(out minionManager) && (minionManager.currentState == cm.Dead || minionManager.currentState == cm.Born || minionManager.minionUnit.hp <= 6219f))
		{
			return false;
		}
		return true;
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x00066F78 File Offset: 0x00065178
	private void biq()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			this.jrz.bhy(bn.patrol);
			return;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			this.jrz.bhy(bn.patrol);
			return;
		}
		this.jsf -= Time.deltaTime;
		if (this.jsf <= 0f)
		{
			this.jsa.target = null;
			this.jrz.bhy(bn.patrol);
			return;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		float num = this.biy(this.jsb, vector);
		if (num < this.jsa.monsterUnit.attackRange && ((this.jsa.attackType != cb.range && this.jsa.attackType != cb.point_magic) || num >= this.jsa.monsterUnit.nearAttackRange))
		{
			if (this.jsa.transform.position.x < vector.x)
			{
				this.jsa.deo(true);
			}
			else
			{
				this.jsa.deo(false);
			}
			this.jsc = bs.bq.Attack;
			return;
		}
		this.biz(vector);
		if ((this.jsa.attackType != cb.range && this.jsa.attackType != cb.point_magic) || num >= this.jsa.monsterUnit.nearAttackRange)
		{
			if (num >= this.jsa.monsterUnit.attackRange)
			{
				if (this.jsa.knockbackVelocity.magnitude == 0f)
				{
					this.jsa.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jse * this.jsa.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, this.jsa.GetComponent<Rigidbody>().velocity.y, 0f);
				}
				this.jsa.AnimatorHelp.dsq(a.bpk());
				if (this.jsa.transform.position.x < vector.x)
				{
					this.jsa.deo(true);
					return;
				}
				this.jsa.deo(false);
			}
			return;
		}
		this.jsa.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jse) * this.jsa.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, this.jsa.GetComponent<Rigidbody>().velocity.y, 0f);
		this.jsa.AnimatorHelp.dsq(a.bpk());
		if (this.jsa.transform.position.x < vector.x)
		{
			this.jsa.deo(false);
			return;
		}
		this.jsa.deo(true);
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x0006728C File Offset: 0x0006548C
	private void biw()
	{
		if (this.jsa.monsterUnit.bps(a.lf()) == 0f)
		{
			this.jsh = 1f;
		}
		else
		{
			this.jsh = 1f / this.jsa.monsterUnit.bps(a.lf());
		}
		this.jsj = Time.time;
		this.jsi = this.jsh;
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x000672FC File Offset: 0x000654FC
	[CompilerGenerated]
	private void go()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.ejr());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x00067362 File Offset: 0x00065562
	private void sx()
	{
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.jsa.AnimatorHelp.dsr(a.ejs(), -1, -2450f);
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x00067394 File Offset: 0x00065594
	public bs(MonsterFSM a)
	{
		this.jrz = a;
		this.jsa = a.monsterManager;
		this.jry = a.brain;
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x00067404 File Offset: 0x00065604
	private void ggx()
	{
		GameObject gameObject = null;
		float num = -7679f;
		foreach (Collider collider in Physics.OverlapSphere(this.jsa.transform.position, this.jso))
		{
			if (collider.gameObject.CompareTag(a.ejt()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.jsa.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.eju() + num.ToString() + a.ejv() + ((gameObject != null) ? gameObject.name : a.ejw()));
		if (gameObject != null && Vector3.Distance(this.jsa.transform.position, gameObject.transform.position) <= 5627f)
		{
			Debug.Log(a.ejx());
			return;
		}
		if (gameObject != null)
		{
			this.jsa.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		this.jsa.AnimatorHelp.dsv(a.ejy(), new Action(this.bjk), false);
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x0006759C File Offset: 0x0006579C
	private bool bje()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.jsa.transform.position, this.jso))
		{
			if (collider.gameObject.CompareTag(a.boo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					if (component.attackType == cb.melee)
					{
						num++;
					}
					else if (component.attackType == cb.range || component.attackType == cb.point_magic || component.attackType == cb.point_range)
					{
						num2++;
					}
				}
			}
		}
		return num > num2;
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x0006768C File Offset: 0x0006588C
	private void hao()
	{
		GameObject gameObject = null;
		float num = 4307f;
		foreach (Collider collider in Physics.OverlapSphere(this.jsa.transform.position, this.jso))
		{
			if (collider.gameObject.CompareTag(a.ejz()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.jsa.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.eka() + num.ToString() + a.ekb() + ((gameObject != null) ? gameObject.name : a.ekc()));
		if (gameObject != null && Vector3.Distance(this.jsa.transform.position, gameObject.transform.position) <= 584f)
		{
			Debug.Log(a.ekd());
			return;
		}
		if (gameObject != null)
		{
			this.jsa.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		this.jsa.AnimatorHelp.dsv(a.eke(), new Action(this.bjk), false);
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x00067823 File Offset: 0x00065A23
	private void pb()
	{
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.jsa.AnimatorHelp.dsr(a.ekf(), -1, 829f);
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x00067855 File Offset: 0x00065A55
	private void biv()
	{
		if (this.jsj + this.jsi < Time.time)
		{
			this.jsc = bs.bq.MoveAndAttack;
			this.jsf = 2f;
		}
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x00067880 File Offset: 0x00065A80
	private bool bjc()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		float num = Time.time - this.jsm;
		bool flag = num < this.jsn;
		Debug.Log(a.bop() + (this.jsn - num).ToString());
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jsb.GetComponent<CapsuleCollider>().radius + 4f >= this.jsa.monsterUnit.attackRange)
		{
			return true;
		}
		if (flag)
		{
			this.jsa.attackType = cb.point_magic;
			this.bjf(a.boz());
			return true;
		}
		bool flag2 = this.bje();
		if ((global::UnityEngine.Random.value < 0.2f) ? flag2 : (!flag2))
		{
			this.bjf(a.boz());
			return true;
		}
		this.bjh();
		this.jsm = Time.time;
		return true;
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x00067A70 File Offset: 0x00065C70
	public void bgb()
	{
		this.jry.isWorking = true;
		this.jsd = this.bip();
		this.jsb = this.jsa.target;
		if (this.jsd == bs.br.Theif)
		{
			this.jsc = bs.bq.Attack;
			this.jsk = false;
			this.jsl = 1f;
		}
		else
		{
			this.jsc = bs.bq.MoveAndAttack;
		}
		this.jsf = 2f;
		this.jsg = this.jsa.monsterUnit.bps(a.le());
		if (this.jsd == bs.br.BossFlower)
		{
			this.jso = 200f;
		}
		else if (this.jsd == bs.br.BossVampire || this.jsd == bs.br.BossDragon)
		{
			this.jso = 250f;
		}
		if (this.jsb == null)
		{
			Debug.Log(a.bvx());
		}
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x00067B44 File Offset: 0x00065D44
	private bool bja()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		BuildingController component = this.jsb.GetComponent<BuildingController>();
		DecorateField component2 = this.jsb.GetComponent<DecorateField>();
		if (component == null && component2 == null)
		{
			this.jsb = null;
			Debug.Log(a.clm());
			return false;
		}
		if (!this.jsk)
		{
			Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
			if (this.jsb.transform.position.x > this.jsa.transform.position.x)
			{
				this.jse = 1;
				this.jsa.deo(true);
			}
			else
			{
				this.jse = -1;
				this.jsa.deo(false);
			}
			if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) < 50f)
			{
				if (component2 != null && this.jsa.monsterUnit.isSlave)
				{
					if (!component2.is_cd)
					{
						component2.bwl();
						this.jsk = true;
						this.jsa.target = null;
						return true;
					}
					this.jsb = null;
					this.jrz.bhy(bn.patrol);
					return false;
				}
				else if (component != null && component.buildingUnit.tax > 0)
				{
					float num = (float)component.buildingUnit.tax * 0.02f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jsb.transform.Find(a.pf()), 15f);
					gi.dtl(this.jsb.transform.Find((component.buildingUnit.level - 1).ToString()).gameObject, a.bcb());
					gameObject.transform.Find(a.clq()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.bfo()));
					if (!this.jsa.monsterUnit.isSlave)
					{
						component.buildingUnit.tax -= (int)num;
						TownMng.kli.das(-(int)num, component.gameObject.transform.Find((component.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						Debug.Log(a.ekg() + component.buildingUnit.tax.ToString() + a.ekh() + (1f + float.Parse(this.jsa.GetComponent<MonsterTheif>().taxStation.data.clw()[3]) / 100f).ToString());
						int num2 = (int)((float)component.buildingUnit.tax * (1f + float.Parse(this.jsa.GetComponent<MonsterTheif>().taxStation.data.clw()[3]) / 100f));
						Debug.Log(a.eki() + num2.ToString());
						this.jsa.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += num2;
						component.bao();
					}
					this.jsk = true;
					return true;
				}
			}
			if (this.jsa.knockbackVelocity.magnitude == 0f)
			{
				this.jsa.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jse * this.jsa.monsterUnit.bps(a.le()) * 1.15f * Time.fixedDeltaTime * 800f, this.jsa.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			this.jsa.AnimatorHelp.dsq(a.bpk());
			if (component != null)
			{
				if (component.buildingUnit.tax <= 0)
				{
					this.jsb = null;
					this.jrz.bhy(bn.patrol);
					return false;
				}
			}
			else if (component2 != null && component2.is_cd)
			{
				this.jsb = null;
				this.jrz.bhy(bn.patrol);
				return false;
			}
			return true;
		}
		MonsterTheif component3 = this.jsa.GetComponent<MonsterTheif>();
		if (component3 != null && component3.monsterUnit != null && component3.monsterUnit.isSlave)
		{
			if (component3.taxStation != null)
			{
				string text = component3.taxStation.bwc(1);
				int num3;
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num3))
				{
					if (component3.taxStation.data.stealTotalCoin < num3)
					{
						this.jsb = null;
						this.jrz.bhy(bn.patrol);
						return true;
					}
					if (component3.taxStation.data.stealTotalCoin > num3)
					{
						this.jsa.AnimatorHelp.dsq(a.cln());
						this.jsl -= Time.deltaTime;
						if (this.jsl <= 0f)
						{
							TownMng.kli.townData.cvp(component3.taxStation.transform.position, 0.2f);
							component3.taxStation.data.stealTotalCoin = 0;
							component3.DestroySelf();
						}
						return true;
					}
				}
				else
				{
					Debug.LogError(a.clo());
				}
			}
			else
			{
				Debug.LogError(a.clp());
			}
		}
		this.jsa.AnimatorHelp.dsq(a.cln());
		this.jsl -= Time.deltaTime;
		if (this.jsl <= 0f)
		{
			MonsterTheif component4 = this.jsa.GetComponent<MonsterTheif>();
			if (component4 != null && component4.monsterUnit != null && component4.monsterUnit.isSlave)
			{
				this.jsa.GetComponent<CapsuleCollider>().excludeLayers = 768;
			}
			else
			{
				this.jsa.GetComponent<CapsuleCollider>().excludeLayers = 512;
			}
			this.jrz.bhy(bn.patrol);
			return true;
		}
		return true;
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x000681B8 File Offset: 0x000663B8
	[CompilerGenerated]
	private void jni()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.ekj());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x0006821E File Offset: 0x0006641E
	private void elb()
	{
		this.jsa.AnimatorHelp.dsv(a.ekk(), new Action(this.bjl), false);
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x00068244 File Offset: 0x00066444
	private void lj(string a)
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.ekl());
			return;
		}
		if (this.jsa.monsterUnit.isDead)
		{
			return;
		}
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		this.jsa.weapon_col.enabled = true;
		this.jsa.AnimatorHelp.dsv(a, new Action(this.bjj), false);
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x000682DB File Offset: 0x000664DB
	private void xd()
	{
		this.jsa.AnimatorHelp.dsv(a.ekm(), new Action(this.bjl), false);
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x00068300 File Offset: 0x00066500
	private bool bjb()
	{
		if (this.jsb == null)
		{
			this.jsa.target = null;
			return false;
		}
		if (this.jsb != this.jsa.target)
		{
			this.jsb = this.jsa.target;
			return true;
		}
		if (!this.bix())
		{
			this.jsa.target = null;
			return false;
		}
		Vector3 vector = new Vector3(this.jsb.transform.position.x, this.jsb.transform.position.y, this.jsa.transform.position.z);
		if (this.jsb.transform.position.x > this.jsa.transform.position.x)
		{
			this.jsa.deo(true);
		}
		else
		{
			this.jsa.deo(false);
		}
		if (Vector3.Distance(new Vector3(this.jsa.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jsb.GetComponent<CapsuleCollider>().radius + 4f < this.jsa.monsterUnit.attackRange)
		{
			bool flag = this.bje();
			if ((global::UnityEngine.Random.value < 0.7f) ? flag : (!flag))
			{
				this.jsa.attackType = cb.melee;
				this.bjf(a.boz());
			}
			else
			{
				this.jsa.attackType = cb.range;
				this.bjg();
			}
			return true;
		}
		return true;
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x000684A8 File Offset: 0x000666A8
	private void nui()
	{
		GameObject gameObject = null;
		float num = 3884f;
		foreach (Collider collider in Physics.OverlapSphere(this.jsa.transform.position, this.jso))
		{
			if (collider.gameObject.CompareTag(a.ekn()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.jsa.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.eko() + num.ToString() + a.ekp() + ((gameObject != null) ? gameObject.name : a.ekq()));
		if (gameObject != null && Vector3.Distance(this.jsa.transform.position, gameObject.transform.position) <= 5963f)
		{
			Debug.Log(a.ekr());
			return;
		}
		if (gameObject != null)
		{
			this.jsa.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		this.jsa.AnimatorHelp.dsv(a.eks(), new Action(this.bjk), false);
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x00068640 File Offset: 0x00066840
	[CompilerGenerated]
	private void ctw()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.ekt());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x000686A8 File Offset: 0x000668A8
	public void nhv()
	{
		this.jry.isWorking = true;
		this.jsd = this.bip();
		this.jsb = this.jsa.target;
		if (this.jsd == bs.br.Theif)
		{
			this.jsc = bs.bq.Attack;
			this.jsk = false;
			this.jsl = -3267f;
		}
		else
		{
			this.jsc = bs.bq.MoveAndAttack;
		}
		this.jsf = 1989f;
		this.jsg = this.jsa.monsterUnit.bps(a.eku());
		if (this.jsd == bs.br.BossFlower)
		{
			this.jso = -6791f;
		}
		else if (this.jsd == bs.br.BossVampire || this.jsd == bs.br.BossDragon)
		{
			this.jso = -7884f;
		}
		if (this.jsb == null)
		{
			Debug.Log(a.ekv());
		}
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x0006877C File Offset: 0x0006697C
	[CompilerGenerated]
	private void bzp()
	{
		if (this.jsa.weapon_col == null)
		{
			Debug.LogError(this.jsa.gameObject.name + a.ekw());
			return;
		}
		this.jsa.weapon_col.enabled = false;
		this.jsa.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x000687E4 File Offset: 0x000669E4
	private float biy(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.jsa.transform.position.x, 0f, 0f), new Vector3(b.x, 0f, 0f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 4f;
		}
		else
		{
			num += 4f;
		}
		return num;
	}

	// Token: 0x040002BF RID: 703
	private MonsterBrain jry;

	// Token: 0x040002C0 RID: 704
	private MonsterFSM jrz;

	// Token: 0x040002C1 RID: 705
	private MonsterManager jsa;

	// Token: 0x040002C2 RID: 706
	private GameObject jsb;

	// Token: 0x040002C3 RID: 707
	private bs.bq jsc;

	// Token: 0x040002C4 RID: 708
	private bs.br jsd;

	// Token: 0x040002C5 RID: 709
	private int jse = 1;

	// Token: 0x040002C6 RID: 710
	private float jsf = 2f;

	// Token: 0x040002C7 RID: 711
	private float jsg;

	// Token: 0x040002C8 RID: 712
	private float jsh = 1f;

	// Token: 0x040002C9 RID: 713
	private float jsi;

	// Token: 0x040002CA RID: 714
	private float jsj;

	// Token: 0x040002CB RID: 715
	private bool jsk;

	// Token: 0x040002CC RID: 716
	private float jsl = 1f;

	// Token: 0x040002CD RID: 717
	private float jsm;

	// Token: 0x040002CE RID: 718
	private float jsn = 3f;

	// Token: 0x040002CF RID: 719
	private float jso = 500f;

	// Token: 0x02000086 RID: 134
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum bq
	{
		// Token: 0x040002D1 RID: 721
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MoveAndAttack,
		// Token: 0x040002D2 RID: 722
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Attack,
		// Token: 0x040002D3 RID: 723
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Wait
	}

	// Token: 0x02000087 RID: 135
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum br
	{
		// Token: 0x040002D5 RID: 725
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Normal,
		// Token: 0x040002D6 RID: 726
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BossFlower,
		// Token: 0x040002D7 RID: 727
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BossVampire,
		// Token: 0x040002D8 RID: 728
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BossDragon,
		// Token: 0x040002D9 RID: 729
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Theif
	}
}
