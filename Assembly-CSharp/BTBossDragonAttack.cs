using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000032 RID: 50
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTBossDragonAttack : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060003DD RID: 989 RVA: 0x0001C6FC File Offset: 0x0001A8FC
	private bool maq()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jdw))
		{
			if (collider.gameObject.CompareTag(a.bod()))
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

	// Token: 0x060003DE RID: 990 RVA: 0x0001C7E4 File Offset: 0x0001A9E4
	public void bcs()
	{
		BTBossDragonAttack.h h = new BTBossDragonAttack.h();
		h.jdq = this;
		h.jdp = base.GetComponent<MonsterManager>();
		h.jdp.AnimatorHelp.dsv(a.boe(), new global::System.Action(h.bcn), false);
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x0001C84C File Offset: 0x0001AA4C
	private bool mpp()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jdw))
		{
			if (collider.gameObject.CompareTag(a.bof()))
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

	// Token: 0x060003E1 RID: 993 RVA: 0x0001C934 File Offset: 0x0001AB34
	private bool ke()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jdw))
		{
			if (collider.gameObject.CompareTag(a.bog()))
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

	// Token: 0x060003E2 RID: 994 RVA: 0x0001CA1C File Offset: 0x0001AC1C
	public void bcr()
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		component.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		component.AnimatorHelp.dsr(a.boh(), -1, 0f);
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x0001CA4C File Offset: 0x0001AC4C
	public void bcq()
	{
		BTBossDragonAttack.i i = new BTBossDragonAttack.i();
		i.jds = this;
		i.jdr = base.GetComponent<MonsterManager>();
		if (i.jdr.weapon_col == null)
		{
			Debug.LogError(this.gameObject.name + a.bob());
			return;
		}
		if (i.jdr.monsterUnit.isDead)
		{
			return;
		}
		i.jdr.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		i.jdr.weapon_col.enabled = true;
		i.jdr.AnimatorHelp.dsv(a.boi(), new global::System.Action(i.bco), false);
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x0001CAFC File Offset: 0x0001ACFC
	public void hw()
	{
		BTBossDragonAttack.h h = new BTBossDragonAttack.h();
		h.jdq = this;
		h.jdp = base.GetComponent<MonsterManager>();
		h.jdp.AnimatorHelp.dsv(a.boj(), new global::System.Action(h.bcn), false);
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x0001CB44 File Offset: 0x0001AD44
	public virtual void gys()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jdu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jdt = base.GetComponent<MonsterManager>().monsterUnit.bps(a.bok());
	}

	// Token: 0x060003E6 RID: 998 RVA: 0x0001CBA8 File Offset: 0x0001ADA8
	public virtual void fgl()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jdu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jdt = base.GetComponent<MonsterManager>().monsterUnit.bps(a.bol());
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x0001CC0B File Offset: 0x0001AE0B
	public void cyu()
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		component.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		component.AnimatorHelp.dsr(a.bom(), -1, 6839f);
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x0001CC38 File Offset: 0x0001AE38
	private bool gni()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jdw))
		{
			if (collider.gameObject.CompareTag(a.bon()))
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

	// Token: 0x060003E9 RID: 1001 RVA: 0x0001CD20 File Offset: 0x0001AF20
	private bool bcp()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jdw))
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

	// Token: 0x060003EA RID: 1002 RVA: 0x0001CE08 File Offset: 0x0001B008
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		float num = Time.time - this.jdx;
		bool flag = num < this.jdy;
		Debug.Log(a.bop() + (this.jdy - num).ToString());
		if (this.jdu == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jdu != base.GetComponent<MonsterManager>().target)
		{
			this.jdu = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jdu.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jdu.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jdu == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jdu == null || component.heroUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jdu.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jdu.GetComponent<MonsterManager>();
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
		else if (this.jdu.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jdu.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jdu.transform.position.x, this.jdu.transform.position.y, this.transform.position.z);
		if (this.jdu.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jdu.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (flag)
		{
			base.GetComponent<MonsterManager>().attackType = cb.point_magic;
			this.bcq();
			return TaskStatus.Success;
		}
		bool flag2 = this.bcp();
		bool flag3;
		if (global::UnityEngine.Random.value < 0.2f)
		{
			flag3 = flag2;
		}
		else
		{
			flag3 = !flag2;
		}
		if (flag3)
		{
			this.bcq();
			return TaskStatus.Success;
		}
		this.bcs();
		this.jdx = Time.time;
		return TaskStatus.Success;
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x0001D1F8 File Offset: 0x0001B3F8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jdu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jdt = base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x0001D25C File Offset: 0x0001B45C
	public virtual void khe()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jdu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jdt = base.GetComponent<MonsterManager>().monsterUnit.bps(a.boq());
	}

	// Token: 0x040000EE RID: 238
	public SharedFloat jdt;

	// Token: 0x040000EF RID: 239
	private GameObject jdu;

	// Token: 0x040000F0 RID: 240
	private int jdv;

	// Token: 0x040000F1 RID: 241
	public float jdw = 500f;

	// Token: 0x040000F2 RID: 242
	private float jdx;

	// Token: 0x040000F3 RID: 243
	public float jdy = 3f;

	// Token: 0x02000033 RID: 51
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class h
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x0001D2C0 File Offset: 0x0001B4C0
		internal void bcn()
		{
			if (this.jdp.weapon_col == null)
			{
				Debug.LogError(this.jdq.gameObject.name + a.bob());
				return;
			}
			this.jdp.weapon_col.enabled = false;
			this.jdp.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x040000F4 RID: 244
		public MonsterManager jdp;

		// Token: 0x040000F5 RID: 245
		public BTBossDragonAttack jdq;
	}

	// Token: 0x02000034 RID: 52
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class i
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x0001D328 File Offset: 0x0001B528
		internal void bco()
		{
			if (this.jdr.weapon_col == null)
			{
				Debug.LogError(this.jds.gameObject.name + a.bob());
				return;
			}
			this.jdr.weapon_col.enabled = false;
			this.jdr.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001D390 File Offset: 0x0001B590
		internal void bws()
		{
			if (this.jdr.weapon_col == null)
			{
				Debug.LogError(this.jds.gameObject.name + a.boc());
				return;
			}
			this.jdr.weapon_col.enabled = false;
			this.jdr.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x040000F6 RID: 246
		public MonsterManager jdr;

		// Token: 0x040000F7 RID: 247
		public BTBossDragonAttack jds;
	}
}
