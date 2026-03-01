using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000044 RID: 68
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightPointMagic : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000487 RID: 1159 RVA: 0x00029838 File Offset: 0x00027A38
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jgv == null)
		{
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgv.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bwc() + this.jgv.name + a.bwd());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.bwc() + this.jgv.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgv.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bwc() + this.jgv.name + a.bwe());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				Debug.Log(string.Format(a.bwf(), this.jgv.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.bae())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgv.transform.position.x, this.jgv.transform.position.y, this.transform.position.z);
		if (this.jgv.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgv.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.point_magic)
		{
			base.GetComponent<HeroManager>().bll();
			return TaskStatus.Success;
		}
		Debug.Log(a.bwg());
		return TaskStatus.Success;
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x00029ACC File Offset: 0x00027CCC
	public virtual void it()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgv = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.cak());
		}
		this.jgu = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x00029B38 File Offset: 0x00027D38
	public virtual void cxd()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgv = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.cal());
		}
		this.jgu = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00029BA4 File Offset: 0x00027DA4
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgv = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bvx());
		}
		this.jgu = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x00029C10 File Offset: 0x00027E10
	public virtual TaskStatus igr()
	{
		if (this.jgv == null)
		{
			Debug.Log(a.cam());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgv.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.can() + this.jgv.name + a.cao());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.cap() + this.jgv.name + a.caq());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgv.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.car() + this.jgv.name + a.cas());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.cat()))
			{
				Debug.Log(string.Format(a.cau(), this.jgv.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.cav())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgv.transform.position.x, this.jgv.transform.position.y, this.transform.position.z);
		if (this.jgv.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.caw()).localScale = new Vector3(233f, 6555f, -7065f);
		}
		else
		{
			this.transform.Find(a.cax()).localScale = new Vector3(5258f, -1271f, -5708f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -2344f, 4353f), new Vector3(vector.x, -6878f, -9290f)) - this.jgv.GetComponent<CapsuleCollider>().radius + -7291f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.point_magic)
		{
			base.GetComponent<HeroManager>().bll();
			return TaskStatus.Success;
		}
		Debug.Log(a.cay());
		return TaskStatus.Success;
	}

	// Token: 0x04000142 RID: 322
	public SharedFloat jgu;

	// Token: 0x04000143 RID: 323
	private GameObject jgv;
}
