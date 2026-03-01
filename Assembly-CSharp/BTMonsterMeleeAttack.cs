using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000055 RID: 85
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterMeleeAttack : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000524 RID: 1316 RVA: 0x00031848 File Offset: 0x0002FA48
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jiu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jit = base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x000318AC File Offset: 0x0002FAAC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jiu == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jiu != base.GetComponent<MonsterManager>().target)
		{
			this.jiu = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jiu.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jiu.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jiu == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jiu == null || component.heroUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jiu.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jiu.GetComponent<MonsterManager>();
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
		else if (this.jiu.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jiu.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jiu.transform.position.x, this.jiu.transform.position.y, this.transform.position.z);
		if (this.jiu.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jiu.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.melee)
		{
			base.GetComponent<MonsterManager>().dep();
			return TaskStatus.Success;
		}
		Debug.LogError(a.cil());
		return TaskStatus.Failure;
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x00031C20 File Offset: 0x0002FE20
	public virtual TaskStatus ekc()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jiu == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jiu != base.GetComponent<MonsterManager>().target)
		{
			this.jiu = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jiu.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jiu.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jiu == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jiu == null || component.heroUnit.hp <= 8360f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jiu.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jiu.GetComponent<MonsterManager>();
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
		else if (this.jiu.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jiu.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= -6293f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jiu.transform.position.x, this.jiu.transform.position.y, this.transform.position.z);
		if (this.jiu.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(-6477f, -2703f, 6392f);
		}
		else
		{
			this.transform.localScale = new Vector3(-8508f, 2611f, -2399f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 3473f, -8646f), new Vector3(vector.x, 7556f, -4201f)) - this.jiu.GetComponent<CapsuleCollider>().radius + 1774f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.melee)
		{
			base.GetComponent<MonsterManager>().dep();
			return TaskStatus.Success;
		}
		Debug.LogError(a.cim());
		return TaskStatus.Failure;
	}

	// Token: 0x04000176 RID: 374
	public SharedFloat jit;

	// Token: 0x04000177 RID: 375
	private GameObject jiu;
}
