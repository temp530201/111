using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200005C RID: 92
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMoveTo : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600056D RID: 1389 RVA: 0x000387C4 File Offset: 0x000369C4
	public virtual TaskStatus cat()
	{
		if (this.jkg == null)
		{
			Debug.Log(a.cmr());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkg.transform.position.x, this.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) - this.jkg.GetComponent<CapsuleCollider>().radius < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkg.transform.position.x > this.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = false;
		}
		else
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cms());
		this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.jkf.Value * -5106f * Time.deltaTime);
		return TaskStatus.Running;
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x000388EC File Offset: 0x00036AEC
	public virtual TaskStatus bje()
	{
		if (this.jkg == null)
		{
			Debug.Log(a.cmt());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkg.transform.position.x, this.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) - this.jkg.GetComponent<CapsuleCollider>().radius < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkg.transform.position.x > this.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = false;
		}
		else
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cmu());
		this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.jkf.Value * -4262f * Time.deltaTime);
		return TaskStatus.Running;
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x00038A14 File Offset: 0x00036C14
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jkg == null)
		{
			Debug.Log(a.cmv());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkg.transform.position.x, this.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) - this.jkg.GetComponent<CapsuleCollider>().radius < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkg.transform.position.x > this.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = false;
		}
		else
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
		this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.jkf.Value * 5.5f * Time.deltaTime);
		return TaskStatus.Running;
	}

	// Token: 0x06000571 RID: 1393 RVA: 0x00038B3C File Offset: 0x00036D3C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jkg = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jkg = null;
			Debug.Log(a.bvx());
		}
		this.jkf = base.GetComponent<HeroManager>().heroUnit.bps(a.le());
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x00038BB4 File Offset: 0x00036DB4
	public virtual TaskStatus gz()
	{
		if (this.jkg == null)
		{
			Debug.Log(a.cmw());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkg.transform.position.x, this.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) - this.jkg.GetComponent<CapsuleCollider>().radius < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkg.transform.position.x > this.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = false;
		}
		else
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cmx());
		this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.jkf.Value * 736f * Time.deltaTime);
		return TaskStatus.Running;
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x00038CDC File Offset: 0x00036EDC
	public virtual TaskStatus hkg()
	{
		if (this.jkg == null)
		{
			Debug.Log(a.cmy());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jkg.transform.position.x, this.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) - this.jkg.GetComponent<CapsuleCollider>().radius < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Success;
		}
		if (this.jkg.transform.position.x > this.transform.position.x)
		{
			base.GetComponent<SpriteRenderer>().flipX = false;
		}
		else
		{
			base.GetComponent<SpriteRenderer>().flipX = true;
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cmz());
		this.transform.position = Vector3.MoveTowards(this.transform.position, vector, this.jkf.Value * -4813f * Time.deltaTime);
		return TaskStatus.Running;
	}

	// Token: 0x0400019C RID: 412
	public SharedFloat jkf;

	// Token: 0x0400019D RID: 413
	private GameObject jkg;
}
