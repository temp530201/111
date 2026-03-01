using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000035 RID: 53
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTBossFlowerAttack : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060003F2 RID: 1010 RVA: 0x0001D3F8 File Offset: 0x0001B5F8
	private bool kgw()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jee))
		{
			if (collider.gameObject.CompareTag(a.bov()))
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

	// Token: 0x060003F3 RID: 1011 RVA: 0x0001D4E0 File Offset: 0x0001B6E0
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jeb = base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x0001D544 File Offset: 0x0001B744
	public virtual void cuf()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jeb = base.GetComponent<MonsterManager>().monsterUnit.bps(a.bow());
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x0001D5A8 File Offset: 0x0001B7A8
	public virtual TaskStatus ldc()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jec == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jec != base.GetComponent<MonsterManager>().target)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jec.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jec.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jec == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jec == null || component.heroUnit.hp <= -5618f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jec.GetComponent<MonsterManager>();
			if (component2.fsm.currentState == component2.fsm.states[bn.grab] || component2.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component2.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jec.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= -7434f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jec.transform.position.x, this.jec.transform.position.y, this.transform.position.z);
		if (this.jec.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(7125f, -7135f, -8658f);
		}
		else
		{
			this.transform.localScale = new Vector3(-6471f, 5968f, -8911f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -950f, -8653f), new Vector3(vector.x, 5992f, -3612f)) - this.jec.GetComponent<CapsuleCollider>().radius + -873f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		bool flag = this.bcu();
		bool flag2;
		if (global::UnityEngine.Random.value < -6148f)
		{
			flag2 = flag;
		}
		else
		{
			flag2 = !flag;
		}
		if (flag2)
		{
			base.GetComponent<MonsterManager>().attackType = cb.melee;
			this.bcv();
			return TaskStatus.Success;
		}
		base.GetComponent<MonsterManager>().attackType = cb.range;
		this.bcw();
		return TaskStatus.Success;
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x0001CA1C File Offset: 0x0001AC1C
	public void bcw()
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		component.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		component.AnimatorHelp.dsr(a.boh(), -1, 0f);
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x0001D93C File Offset: 0x0001BB3C
	public virtual void mqf()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jeb = base.GetComponent<MonsterManager>().monsterUnit.bps(a.box());
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x0001D9A0 File Offset: 0x0001BBA0
	private bool ojp()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jee))
		{
			if (collider.gameObject.CompareTag(a.boy()))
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

	// Token: 0x060003F9 RID: 1017 RVA: 0x0001DA88 File Offset: 0x0001BC88
	public void bcv()
	{
		BTBossFlowerAttack.j j = new BTBossFlowerAttack.j();
		j.jea = this;
		j.jdz = base.GetComponent<MonsterManager>();
		if (j.jdz.weapon_col == null)
		{
			Debug.LogError(this.gameObject.name + a.bob());
			return;
		}
		if (j.jdz.monsterUnit.isDead)
		{
			return;
		}
		j.jdz.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		j.jdz.weapon_col.enabled = true;
		j.jdz.AnimatorHelp.dsv(a.boz(), new global::System.Action(j.bct), false);
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x0001DB38 File Offset: 0x0001BD38
	private bool bcu()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jee))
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

	// Token: 0x060003FB RID: 1019 RVA: 0x0001DC20 File Offset: 0x0001BE20
	public virtual void cwc()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jeb = base.GetComponent<MonsterManager>().monsterUnit.bps(a.bpa());
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x0001DC84 File Offset: 0x0001BE84
	public virtual TaskStatus iqs()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jec == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jec != base.GetComponent<MonsterManager>().target)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jec.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jec.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jec == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jec == null || component.heroUnit.hp <= -7399f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jec.GetComponent<MonsterManager>();
			if (component2.fsm.currentState == component2.fsm.states[bn.grab] || component2.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component2.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jec.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= 4928f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jec.transform.position.x, this.jec.transform.position.y, this.transform.position.z);
		if (this.jec.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(468f, -3699f, -6413f);
		}
		else
		{
			this.transform.localScale = new Vector3(-6170f, -5296f, -4330f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 3848f, 6500f), new Vector3(vector.x, 8343f, -8157f)) - this.jec.GetComponent<CapsuleCollider>().radius + -3489f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		bool flag = this.bcu();
		bool flag2;
		if (global::UnityEngine.Random.value < -2464f)
		{
			flag2 = flag;
		}
		else
		{
			flag2 = !flag;
		}
		if (flag2)
		{
			base.GetComponent<MonsterManager>().attackType = cb.melee;
			this.bcv();
			return TaskStatus.Success;
		}
		base.GetComponent<MonsterManager>().attackType = cb.range;
		this.bcw();
		return TaskStatus.Success;
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x0001E018 File Offset: 0x0001C218
	public void nxi()
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		component.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		component.AnimatorHelp.dsr(a.bpb(), -1, -4226f);
	}

	// Token: 0x060003FE RID: 1022 RVA: 0x0001E048 File Offset: 0x0001C248
	public virtual void fkz()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jeb = base.GetComponent<MonsterManager>().monsterUnit.bps(a.bpc());
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x0001E0AC File Offset: 0x0001C2AC
	public virtual TaskStatus frd()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jec == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jec != base.GetComponent<MonsterManager>().target)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jec.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jec.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jec == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jec == null || component.heroUnit.hp <= -2043f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jec.GetComponent<MonsterManager>();
			if (component2.fsm.currentState == component2.fsm.states[bn.grab] || component2.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component2.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jec.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= 7756f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jec.transform.position.x, this.jec.transform.position.y, this.transform.position.z);
		if (this.jec.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(-5461f, -528f, 1900f);
		}
		else
		{
			this.transform.localScale = new Vector3(-2587f, 5789f, -5897f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 2054f, -3541f), new Vector3(vector.x, -5062f, 4651f)) - this.jec.GetComponent<CapsuleCollider>().radius + -513f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		bool flag = this.bcu();
		bool flag2;
		if (global::UnityEngine.Random.value < 4175f)
		{
			flag2 = flag;
		}
		else
		{
			flag2 = !flag;
		}
		if (flag2)
		{
			base.GetComponent<MonsterManager>().attackType = cb.melee;
			this.bcv();
			return TaskStatus.Success;
		}
		base.GetComponent<MonsterManager>().attackType = cb.range;
		this.bcw();
		return TaskStatus.Success;
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x0001E454 File Offset: 0x0001C654
	public void bmh()
	{
		BTBossFlowerAttack.j j = new BTBossFlowerAttack.j();
		j.jea = this;
		j.jdz = base.GetComponent<MonsterManager>();
		if (j.jdz.weapon_col == null)
		{
			Debug.LogError(this.gameObject.name + a.bpd());
			return;
		}
		if (j.jdz.monsterUnit.isDead)
		{
			return;
		}
		j.jdz.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		j.jdz.weapon_col.enabled = true;
		j.jdz.AnimatorHelp.dsv(a.bpe(), new global::System.Action(j.bct), false);
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x0001E503 File Offset: 0x0001C703
	public void dwz()
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		component.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		component.AnimatorHelp.dsr(a.bpf(), -1, -9924f);
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x0001E530 File Offset: 0x0001C730
	public void kgs()
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		component.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		component.AnimatorHelp.dsr(a.bpg(), -1, -3855f);
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x0001E560 File Offset: 0x0001C760
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jec == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jec != base.GetComponent<MonsterManager>().target)
		{
			this.jec = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jec.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jec.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jec == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jec == null || component.heroUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jec.GetComponent<MonsterManager>();
			if (component2.fsm.currentState == component2.fsm.states[bn.grab] || component2.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component2.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jec.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jec.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jec.transform.position.x, this.jec.transform.position.y, this.transform.position.z);
		if (this.jec.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jec.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		bool flag = this.bcu();
		bool flag2;
		if (global::UnityEngine.Random.value < 0.7f)
		{
			flag2 = flag;
		}
		else
		{
			flag2 = !flag;
		}
		if (flag2)
		{
			base.GetComponent<MonsterManager>().attackType = cb.melee;
			this.bcv();
			return TaskStatus.Success;
		}
		base.GetComponent<MonsterManager>().attackType = cb.range;
		this.bcw();
		return TaskStatus.Success;
	}

	// Token: 0x040000F8 RID: 248
	public SharedFloat jeb;

	// Token: 0x040000F9 RID: 249
	private GameObject jec;

	// Token: 0x040000FA RID: 250
	private int jed;

	// Token: 0x040000FB RID: 251
	public float jee = 200f;

	// Token: 0x02000036 RID: 54
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class j
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x0001E8F4 File Offset: 0x0001CAF4
		internal void ljz()
		{
			if (this.jdz.weapon_col == null)
			{
				Debug.LogError(this.jea.gameObject.name + a.bor());
				return;
			}
			this.jdz.weapon_col.enabled = false;
			this.jdz.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001E95C File Offset: 0x0001CB5C
		internal void bct()
		{
			if (this.jdz.weapon_col == null)
			{
				Debug.LogError(this.jea.gameObject.name + a.bob());
				return;
			}
			this.jdz.weapon_col.enabled = false;
			this.jdz.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0001E9C4 File Offset: 0x0001CBC4
		internal void fat()
		{
			if (this.jdz.weapon_col == null)
			{
				Debug.LogError(this.jea.gameObject.name + a.bos());
				return;
			}
			this.jdz.weapon_col.enabled = false;
			this.jdz.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0001EA2C File Offset: 0x0001CC2C
		internal void nte()
		{
			if (this.jdz.weapon_col == null)
			{
				Debug.LogError(this.jea.gameObject.name + a.bot());
				return;
			}
			this.jdz.weapon_col.enabled = false;
			this.jdz.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001EA94 File Offset: 0x0001CC94
		internal void djg()
		{
			if (this.jdz.weapon_col == null)
			{
				Debug.LogError(this.jea.gameObject.name + a.bou());
				return;
			}
			this.jdz.weapon_col.enabled = false;
			this.jdz.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x040000FC RID: 252
		public MonsterManager jdz;

		// Token: 0x040000FD RID: 253
		public BTBossFlowerAttack jea;
	}
}
