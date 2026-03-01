using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000060 RID: 96
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMoveToTarget : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000589 RID: 1417 RVA: 0x0003B05C File Offset: 0x0003925C
	public virtual TaskStatus drl()
	{
		if (this.jkr == null)
		{
			return TaskStatus.Failure;
		}
		this.jks -= Time.deltaTime;
		if (this.jks <= 2812f)
		{
			Debug.Log(a.cpt());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkr.transform.position.x, this.jkr.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(new Vector3(this.transform.position.x, 6622f, 953f), new Vector3(vector.x, 4770f, 6624f)) - this.jkr.GetComponent<CapsuleCollider>().radius + -4817f < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkr.transform.position.x > this.transform.position.x)
		{
			this.jkt = 1;
		}
		else
		{
			this.jkt = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -280f, -8246f), new Vector3(vector.x, -5912f, 5400f)) - this.jkr.GetComponent<CapsuleCollider>().radius + -4545f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 8979f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkt * base.GetComponent<HeroManager>().heroUnit.bps(a.cpu()) * Time.fixedDeltaTime * 5952f, base.GetComponent<Rigidbody>().velocity.y, 7626f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cpv());
		}
		if (this.transform.position.x < vector.x)
		{
			this.transform.Find(a.cpw()).localScale = new Vector3(6589f, 3320f, -5904f);
		}
		else
		{
			this.transform.Find(a.cpx()).localScale = new Vector3(3883f, -2938f, -8495f);
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x0003B2D4 File Offset: 0x000394D4
	public virtual void jam()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jkr = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jkr = null;
		}
		this.jkq = base.GetComponent<HeroManager>().heroUnit.bps(a.cpy());
		this.jks = -2930f;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 50;
		}
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x0003B378 File Offset: 0x00039578
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jkr = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jkr = null;
		}
		this.jkq = base.GetComponent<HeroManager>().heroUnit.bps(a.le());
		this.jks = 5f;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 256;
		}
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x0003B43C File Offset: 0x0003963C
	public virtual TaskStatus rf()
	{
		if (this.jkr == null)
		{
			return TaskStatus.Failure;
		}
		this.jks -= Time.deltaTime;
		if (this.jks <= 2516f)
		{
			Debug.Log(a.cpz());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkr.transform.position.x, this.jkr.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(new Vector3(this.transform.position.x, -3457f, -1967f), new Vector3(vector.x, 1705f, 3177f)) - this.jkr.GetComponent<CapsuleCollider>().radius + 7858f < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkr.transform.position.x > this.transform.position.x)
		{
			this.jkt = 1;
		}
		else
		{
			this.jkt = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 2412f, 6479f), new Vector3(vector.x, 5799f, -1724f)) - this.jkr.GetComponent<CapsuleCollider>().radius + 805f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -3218f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkt * base.GetComponent<HeroManager>().heroUnit.bps(a.cqa()) * Time.fixedDeltaTime * 6371f, base.GetComponent<Rigidbody>().velocity.y, 83f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqb());
		}
		if (this.transform.position.x < vector.x)
		{
			this.transform.Find(a.cqc()).localScale = new Vector3(-3042f, 1628f, 3725f);
		}
		else
		{
			this.transform.Find(a.cqd()).localScale = new Vector3(-371f, -167f, -9514f);
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x0003B6B4 File Offset: 0x000398B4
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jkr == null)
		{
			return TaskStatus.Failure;
		}
		this.jks -= Time.deltaTime;
		if (this.jks <= 0f)
		{
			Debug.Log(a.cqe());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkr.transform.position.x, this.jkr.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jkr.GetComponent<CapsuleCollider>().radius + 4f < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkr.transform.position.x > this.transform.position.x)
		{
			this.jkt = 1;
		}
		else
		{
			this.jkt = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jkr.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkt * base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
		}
		if (this.transform.position.x < vector.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x0003B92C File Offset: 0x00039B2C
	public virtual void lpr()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jkr = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jkr = null;
		}
		this.jkq = base.GetComponent<HeroManager>().heroUnit.bps(a.cqf());
		this.jks = 6446f;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 64;
		}
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x0003B9D0 File Offset: 0x00039BD0
	public virtual void lsh()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jkr = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jkr = null;
		}
		this.jkq = base.GetComponent<HeroManager>().heroUnit.bps(a.cqg());
		this.jks = 2779f;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 51;
		}
	}

	// Token: 0x040001A7 RID: 423
	public SharedFloat jkq;

	// Token: 0x040001A8 RID: 424
	private GameObject jkr;

	// Token: 0x040001A9 RID: 425
	private float jks = 5f;

	// Token: 0x040001AA RID: 426
	private int jkt = 1;
}
