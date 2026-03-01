using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000045 RID: 69
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightRange : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600048C RID: 1164 RVA: 0x00029EA4 File Offset: 0x000280A4
	public virtual TaskStatus mri()
	{
		if (this.jgx == null)
		{
			Debug.Log(a.caz());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgx.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.cba() + this.jgx.name + a.cbb());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgx.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.cbc() + this.jgx.name + a.cbd());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.cbe()))
			{
				Debug.Log(string.Format(a.cbf(), this.jgx.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.cbg())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgx.transform.position.x, this.jgx.transform.position.y, this.transform.position.z);
		if (this.jgx.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.cbh()).localScale = new Vector3(5995f, 3619f, 433f);
		}
		else
		{
			this.transform.Find(a.cbi()).localScale = new Vector3(6098f, 1402f, -8376f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -3949f, 7352f), new Vector3(vector.x, 610f, -9909f)) - this.jgx.GetComponent<CapsuleCollider>().radius + 7133f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.range || this.transform.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			base.GetComponent<HeroManager>().blk();
			return TaskStatus.Success;
		}
		Debug.Log(a.cbj());
		return TaskStatus.Success;
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x0002A12C File Offset: 0x0002832C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jgx == null)
		{
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgx.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bwc() + this.jgx.name + a.bwd());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgx.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bwc() + this.jgx.name + a.bwe());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				Debug.Log(string.Format(a.bwf(), this.jgx.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.bae())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgx.transform.position.x, this.jgx.transform.position.y, this.transform.position.z);
		if (this.jgx.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgx.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.range || this.transform.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			base.GetComponent<HeroManager>().blk();
			return TaskStatus.Success;
		}
		Debug.Log(a.bwg());
		return TaskStatus.Success;
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x0002A3B4 File Offset: 0x000285B4
	public virtual void frh()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgx = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.cbk());
		}
		this.jgw = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x0002A420 File Offset: 0x00028620
	public virtual void fsb()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgx = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.cbl());
		}
		this.jgw = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x0002A48C File Offset: 0x0002868C
	public virtual TaskStatus to()
	{
		if (this.jgx == null)
		{
			Debug.Log(a.cbm());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgx.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.cbn() + this.jgx.name + a.cbo());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgx.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.cbp() + this.jgx.name + a.cbq());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.cbr()))
			{
				Debug.Log(string.Format(a.cbs(), this.jgx.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.cbt())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgx.transform.position.x, this.jgx.transform.position.y, this.transform.position.z);
		if (this.jgx.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.cbu()).localScale = new Vector3(-8288f, 5139f, -4416f);
		}
		else
		{
			this.transform.Find(a.cbv()).localScale = new Vector3(-8571f, -4123f, -6417f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -4881f, 500f), new Vector3(vector.x, -8607f, -1409f)) - this.jgx.GetComponent<CapsuleCollider>().radius + 4180f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.range || this.transform.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			base.GetComponent<HeroManager>().blk();
			return TaskStatus.Success;
		}
		Debug.Log(a.cbw());
		return TaskStatus.Success;
	}

	// Token: 0x06000492 RID: 1170 RVA: 0x0002A714 File Offset: 0x00028914
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgx = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bvx());
		}
		this.jgw = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x04000144 RID: 324
	public SharedFloat jgw;

	// Token: 0x04000145 RID: 325
	private GameObject jgx;
}
