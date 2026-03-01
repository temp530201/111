using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000041 RID: 65
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightBlade : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600046B RID: 1131 RVA: 0x000267C8 File Offset: 0x000249C8
	public virtual TaskStatus fji()
	{
		this.jgl = base.GetComponent<HeroManager>().target;
		if (this.jgl == null)
		{
			string text = base.GetComponent<HeroManager>().AnimatorHelp.dst();
			if (text.Contains(a.bvl()) || text.Contains(a.bvm()) || text.Contains(a.bvn()))
			{
				return TaskStatus.Running;
			}
			Debug.Log(a.bvo());
			return TaskStatus.Failure;
		}
		else
		{
			MonsterManager monsterManager;
			if (this.jgl.TryGetComponent<MonsterManager>(out monsterManager))
			{
				if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
				{
					Debug.Log(a.bvp() + this.jgl.name + a.bvq());
					return TaskStatus.Failure;
				}
				if (monsterManager.monsterUnit.isDead)
				{
					return TaskStatus.Failure;
				}
			}
			HeroManager heroManager;
			if (this.jgl.TryGetComponent<HeroManager>(out heroManager))
			{
				if (heroManager.heroUnit.isInHouse)
				{
					Debug.Log(a.bvr() + this.jgl.name + a.bvs());
					return TaskStatus.Failure;
				}
				if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
				{
					Debug.Log(string.Format(a.bvt(), this.jgl.name, heroManager.heroUnit.hp, heroManager.heroUnit.nqk));
					return TaskStatus.Failure;
				}
			}
			Vector3 vector = new Vector3(this.jgl.transform.position.x, this.jgl.transform.position.y, this.transform.position.z);
			if (this.jgl.transform.position.x > this.transform.position.x)
			{
				this.transform.Find(a.bvu()).localScale = new Vector3(-8559f, 3914f, 3700f);
			}
			else
			{
				this.transform.Find(a.bvv()).localScale = new Vector3(-8767f, 9348f, -9328f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, -9414f, -8323f), new Vector3(vector.x, 4095f, 3775f)) - this.jgl.GetComponent<CapsuleCollider>().radius + -4338f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				return TaskStatus.Running;
			}
			if (this.transform.GetComponent<HeroManager>().attackType == cb.melee)
			{
				base.GetComponent<HeroManager>().blj();
				return TaskStatus.Success;
			}
			Debug.LogError(a.bvw());
			return TaskStatus.Failure;
		}
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00026A7C File Offset: 0x00024C7C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgl = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bvx());
		}
		this.jgk = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x00026AE8 File Offset: 0x00024CE8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		this.jgl = base.GetComponent<HeroManager>().target;
		if (this.jgl == null)
		{
			string text = base.GetComponent<HeroManager>().AnimatorHelp.dst();
			if (text.Contains(a.bvy()) || text.Contains(a.bvz()) || text.Contains(a.bwa()))
			{
				return TaskStatus.Running;
			}
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		else
		{
			MonsterManager monsterManager;
			if (this.jgl.TryGetComponent<MonsterManager>(out monsterManager))
			{
				if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
				{
					Debug.Log(a.bwc() + this.jgl.name + a.bwd());
					return TaskStatus.Failure;
				}
				if (monsterManager.monsterUnit.isDead)
				{
					return TaskStatus.Failure;
				}
			}
			HeroManager heroManager;
			if (this.jgl.TryGetComponent<HeroManager>(out heroManager))
			{
				if (heroManager.heroUnit.isInHouse)
				{
					Debug.Log(a.bwc() + this.jgl.name + a.bwe());
					return TaskStatus.Failure;
				}
				if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
				{
					Debug.Log(string.Format(a.bwf(), this.jgl.name, heroManager.heroUnit.hp, heroManager.heroUnit.nqk));
					return TaskStatus.Failure;
				}
			}
			Vector3 vector = new Vector3(this.jgl.transform.position.x, this.jgl.transform.position.y, this.transform.position.z);
			if (this.jgl.transform.position.x > this.transform.position.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgl.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				return TaskStatus.Running;
			}
			if (this.transform.GetComponent<HeroManager>().attackType == cb.melee)
			{
				base.GetComponent<HeroManager>().blj();
				return TaskStatus.Success;
			}
			Debug.LogError(a.bwg());
			return TaskStatus.Failure;
		}
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x00026D9C File Offset: 0x00024F9C
	public virtual void bzj()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgl = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bwh());
		}
		this.jgk = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x00026E08 File Offset: 0x00025008
	public virtual void dyc()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgl = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bwi());
		}
		this.jgk = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x00026E74 File Offset: 0x00025074
	public virtual TaskStatus dk()
	{
		this.jgl = base.GetComponent<HeroManager>().target;
		if (this.jgl == null)
		{
			string text = base.GetComponent<HeroManager>().AnimatorHelp.dst();
			if (text.Contains(a.bwj()) || text.Contains(a.bwk()) || text.Contains(a.bwl()))
			{
				return TaskStatus.Running;
			}
			Debug.Log(a.bwm());
			return TaskStatus.Failure;
		}
		else
		{
			MonsterManager monsterManager;
			if (this.jgl.TryGetComponent<MonsterManager>(out monsterManager))
			{
				if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
				{
					Debug.Log(a.bwn() + this.jgl.name + a.bwo());
					return TaskStatus.Failure;
				}
				if (monsterManager.monsterUnit.isDead)
				{
					return TaskStatus.Failure;
				}
			}
			HeroManager heroManager;
			if (this.jgl.TryGetComponent<HeroManager>(out heroManager))
			{
				if (heroManager.heroUnit.isInHouse)
				{
					Debug.Log(a.bwp() + this.jgl.name + a.bwq());
					return TaskStatus.Failure;
				}
				if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
				{
					Debug.Log(string.Format(a.bwr(), this.jgl.name, heroManager.heroUnit.hp, heroManager.heroUnit.nqk));
					return TaskStatus.Failure;
				}
			}
			Vector3 vector = new Vector3(this.jgl.transform.position.x, this.jgl.transform.position.y, this.transform.position.z);
			if (this.jgl.transform.position.x > this.transform.position.x)
			{
				this.transform.Find(a.bws()).localScale = new Vector3(3911f, 9262f, -2974f);
			}
			else
			{
				this.transform.Find(a.bwt()).localScale = new Vector3(-7049f, -7967f, -1024f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, 8288f, 2801f), new Vector3(vector.x, -5553f, -512f)) - this.jgl.GetComponent<CapsuleCollider>().radius + -5365f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				return TaskStatus.Running;
			}
			if (this.transform.GetComponent<HeroManager>().attackType == cb.melee)
			{
				base.GetComponent<HeroManager>().blj();
				return TaskStatus.Success;
			}
			Debug.LogError(a.bwu());
			return TaskStatus.Failure;
		}
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x00027128 File Offset: 0x00025328
	public virtual TaskStatus iqk()
	{
		this.jgl = base.GetComponent<HeroManager>().target;
		if (this.jgl == null)
		{
			string text = base.GetComponent<HeroManager>().AnimatorHelp.dst();
			if (text.Contains(a.bwv()) || text.Contains(a.bww()) || text.Contains(a.bwx()))
			{
				return TaskStatus.Running;
			}
			Debug.Log(a.bwy());
			return TaskStatus.Failure;
		}
		else
		{
			MonsterManager monsterManager;
			if (this.jgl.TryGetComponent<MonsterManager>(out monsterManager))
			{
				if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
				{
					Debug.Log(a.bwz() + this.jgl.name + a.bxa());
					return TaskStatus.Failure;
				}
				if (monsterManager.monsterUnit.isDead)
				{
					return TaskStatus.Failure;
				}
			}
			HeroManager heroManager;
			if (this.jgl.TryGetComponent<HeroManager>(out heroManager))
			{
				if (heroManager.heroUnit.isInHouse)
				{
					Debug.Log(a.bxb() + this.jgl.name + a.bxc());
					return TaskStatus.Failure;
				}
				if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
				{
					Debug.Log(string.Format(a.bxd(), this.jgl.name, heroManager.heroUnit.hp, heroManager.heroUnit.nqk));
					return TaskStatus.Failure;
				}
			}
			Vector3 vector = new Vector3(this.jgl.transform.position.x, this.jgl.transform.position.y, this.transform.position.z);
			if (this.jgl.transform.position.x > this.transform.position.x)
			{
				this.transform.Find(a.bxe()).localScale = new Vector3(-3674f, 3801f, 9848f);
			}
			else
			{
				this.transform.Find(a.bxf()).localScale = new Vector3(-6588f, -5985f, -3750f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, 1882f, -6856f), new Vector3(vector.x, -7492f, -1718f)) - this.jgl.GetComponent<CapsuleCollider>().radius + -7487f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				return TaskStatus.Running;
			}
			if (this.transform.GetComponent<HeroManager>().attackType == cb.melee)
			{
				base.GetComponent<HeroManager>().blj();
				return TaskStatus.Success;
			}
			Debug.LogError(a.bxg());
			return TaskStatus.Failure;
		}
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x000273DC File Offset: 0x000255DC
	public virtual void fal()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgl = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bxh());
		}
		this.jgk = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x00027448 File Offset: 0x00025648
	public virtual TaskStatus mei()
	{
		this.jgl = base.GetComponent<HeroManager>().target;
		if (this.jgl == null)
		{
			string text = base.GetComponent<HeroManager>().AnimatorHelp.dst();
			if (text.Contains(a.bxi()) || text.Contains(a.bxj()) || text.Contains(a.bxk()))
			{
				return TaskStatus.Running;
			}
			Debug.Log(a.bxl());
			return TaskStatus.Failure;
		}
		else
		{
			MonsterManager monsterManager;
			if (this.jgl.TryGetComponent<MonsterManager>(out monsterManager))
			{
				if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
				{
					Debug.Log(a.bxm() + this.jgl.name + a.bxn());
					return TaskStatus.Failure;
				}
				if (monsterManager.monsterUnit.isDead)
				{
					return TaskStatus.Failure;
				}
			}
			HeroManager heroManager;
			if (this.jgl.TryGetComponent<HeroManager>(out heroManager))
			{
				if (heroManager.heroUnit.isInHouse)
				{
					Debug.Log(a.bxo() + this.jgl.name + a.bxp());
					return TaskStatus.Failure;
				}
				if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
				{
					Debug.Log(string.Format(a.bxq(), this.jgl.name, heroManager.heroUnit.hp, heroManager.heroUnit.nqk));
					return TaskStatus.Failure;
				}
			}
			Vector3 vector = new Vector3(this.jgl.transform.position.x, this.jgl.transform.position.y, this.transform.position.z);
			if (this.jgl.transform.position.x > this.transform.position.x)
			{
				this.transform.Find(a.bxr()).localScale = new Vector3(8486f, 5081f, -3909f);
			}
			else
			{
				this.transform.Find(a.bxs()).localScale = new Vector3(-9551f, -1103f, 5394f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, 5756f, 4466f), new Vector3(vector.x, 6800f, -9750f)) - this.jgl.GetComponent<CapsuleCollider>().radius + -6977f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				return TaskStatus.Running;
			}
			if (this.transform.GetComponent<HeroManager>().attackType == cb.melee)
			{
				base.GetComponent<HeroManager>().blj();
				return TaskStatus.Success;
			}
			Debug.LogError(a.bxt());
			return TaskStatus.Failure;
		}
	}

	// Token: 0x04000138 RID: 312
	public SharedFloat jgk;

	// Token: 0x04000139 RID: 313
	private GameObject jgl;
}
