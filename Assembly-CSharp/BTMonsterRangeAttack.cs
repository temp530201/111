using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000059 RID: 89
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterRangeAttack : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600054F RID: 1359 RVA: 0x00035FF4 File Offset: 0x000341F4
	private float dnj(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 8438f, -7506f), new Vector3(b.x, 9752f, 3349f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 8951f;
		}
		else
		{
			num += 5368f;
		}
		return num;
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x00036060 File Offset: 0x00034260
	public virtual void gfj()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjv = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jju = base.GetComponent<MonsterManager>().monsterUnit.bps(a.cki());
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x000360C4 File Offset: 0x000342C4
	public virtual void dgq()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjv = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jju = base.GetComponent<MonsterManager>().monsterUnit.bps(a.ckj());
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x00036128 File Offset: 0x00034328
	private float ghz(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, -1922f, 1980f), new Vector3(b.x, -1471f, -3048f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 1203f;
		}
		else
		{
			num += -7927f;
		}
		return num;
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00036194 File Offset: 0x00034394
	private float bea(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(b.x, 0f, 0f));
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

	// Token: 0x06000555 RID: 1365 RVA: 0x00036200 File Offset: 0x00034400
	public virtual void nfm()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjv = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jju = base.GetComponent<MonsterManager>().monsterUnit.bps(a.ckk());
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00036264 File Offset: 0x00034464
	public virtual void otc()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjv = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jju = base.GetComponent<MonsterManager>().monsterUnit.bps(a.ckl());
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x000362C8 File Offset: 0x000344C8
	private float jyh(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 3009f, -1525f), new Vector3(b.x, -2155f, 1400f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 5935f;
		}
		else
		{
			num += 1282f;
		}
		return num;
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x00036334 File Offset: 0x00034534
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjv = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jju = base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x00036398 File Offset: 0x00034598
	public virtual TaskStatus dqn()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jjv == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jjv != base.GetComponent<MonsterManager>().target)
		{
			this.jjv = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		HeroManager heroManager;
		if (this.jjv.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jjv == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jjv == null || heroManager.heroUnit.hp <= 9267f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jjv.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component = this.jjv.GetComponent<MonsterManager>();
			if (component.fsm.currentState == component.fsm.states[bn.grab] || component.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			Debug.Log(a.ckm() + base.GetComponent<MonsterManager>().monsterUnit.isCharm.ToString() + a.ckn() + component.monsterUnit.isCharm.ToString());
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jjv.GetComponent<MinionManager>() != null)
		{
			MinionManager component2 = this.jjv.GetComponent<MinionManager>();
			if (component2.currentState == cm.Dead || component2.currentState == cm.Born || component2.minionUnit.hp <= -7835f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jjv.transform.position.x, this.jjv.transform.position.y, this.transform.position.z);
		if (this.jjv.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(6610f, 1098f, 9037f);
		}
		else
		{
			this.transform.localScale = new Vector3(6913f, 1900f, 9737f);
		}
		float num = this.bea(this.jjv, vector);
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.range && num < this.transform.GetComponent<MonsterManager>().monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return TaskStatus.Success;
		}
		if (num > this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.range)
		{
			base.GetComponent<MonsterManager>().deq();
			return TaskStatus.Success;
		}
		Debug.LogError(a.cko());
		return TaskStatus.Success;
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x00036724 File Offset: 0x00034924
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jjv == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jjv != base.GetComponent<MonsterManager>().target)
		{
			this.jjv = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		HeroManager heroManager;
		if (this.jjv.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jjv == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jjv == null || heroManager.heroUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jjv.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component = this.jjv.GetComponent<MonsterManager>();
			if (component.fsm.currentState == component.fsm.states[bn.grab] || component.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			Debug.Log(a.cie() + base.GetComponent<MonsterManager>().monsterUnit.isCharm.ToString() + a.cif() + component.monsterUnit.isCharm.ToString());
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jjv.GetComponent<MinionManager>() != null)
		{
			MinionManager component2 = this.jjv.GetComponent<MinionManager>();
			if (component2.currentState == cm.Dead || component2.currentState == cm.Born || component2.minionUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jjv.transform.position.x, this.jjv.transform.position.y, this.transform.position.z);
		if (this.jjv.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		float num = this.bea(this.jjv, vector);
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.range && num < this.transform.GetComponent<MonsterManager>().monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return TaskStatus.Success;
		}
		if (num > this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.range)
		{
			base.GetComponent<MonsterManager>().deq();
			return TaskStatus.Success;
		}
		Debug.LogError(a.ckp());
		return TaskStatus.Success;
	}

	// Token: 0x04000191 RID: 401
	public SharedFloat jju;

	// Token: 0x04000192 RID: 402
	private GameObject jjv;
}
