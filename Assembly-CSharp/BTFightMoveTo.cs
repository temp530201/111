using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000043 RID: 67
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightMoveTo : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600047E RID: 1150 RVA: 0x000281EC File Offset: 0x000263EC
	public virtual void bjj()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgp = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jgp = null;
		}
		this.jgo = base.GetComponent<HeroManager>().heroUnit.bps(a.bzf());
		this.jgq = 1463f;
		this.jgr = -3381f;
		this.jgs = false;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = -22;
		}
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x000282A4 File Offset: 0x000264A4
	public virtual void obx()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgp = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jgp = null;
		}
		this.jgo = base.GetComponent<HeroManager>().heroUnit.bps(a.bzg());
		this.jgq = 7809f;
		this.jgr = -1727f;
		this.jgs = false;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 36;
		}
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x0002835C File Offset: 0x0002655C
	public virtual TaskStatus eqr()
	{
		if (this.jgp == null)
		{
			return TaskStatus.Failure;
		}
		this.jgq -= Time.deltaTime;
		if (this.jgq <= 9152f)
		{
			Debug.Log(a.bzh());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jgp.transform.position.x, this.jgp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(new Vector3(this.transform.position.x, 9122f, -6232f), new Vector3(vector.x, 9944f, 1618f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -5195f < this.transform.GetComponent<HeroManager>().heroUnit.nqo && ((this.transform.GetComponent<HeroManager>().attackType != cb.range && this.transform.GetComponent<HeroManager>().attackType != cb.point_magic && this.transform.GetComponent<HeroManager>().attackType != cb.point_range && this.transform.GetComponent<HeroManager>().attackType != cb.Summon) || Vector3.Distance(new Vector3(this.transform.position.x, 1297f, 1894f), new Vector3(vector.x, 9739f, 118f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -1322f >= -4476f))
		{
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.bzi()).localScale = new Vector3(1005f, -9510f, -5636f);
			}
			else
			{
				this.transform.Find(a.bzj()).localScale = new Vector3(5572f, -1748f, -9372f);
			}
			return TaskStatus.Success;
		}
		if (this.jgp.transform.position.x > this.transform.position.x)
		{
			this.jgt = 1;
		}
		else
		{
			this.jgt = -1;
		}
		if ((this.transform.GetComponent<HeroManager>().attackType == cb.range || this.transform.GetComponent<HeroManager>().attackType == cb.point_magic || this.transform.GetComponent<HeroManager>().attackType == cb.point_range || this.transform.GetComponent<HeroManager>().attackType == cb.Summon) && Vector3.Distance(new Vector3(this.transform.position.x, 3772f, -1812f), new Vector3(vector.x, -8161f, -7992f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -7872f < 9244f)
		{
			if (!this.jgs)
			{
				this.jgs = true;
				this.jgr = 3876f;
			}
			this.jgr += Time.deltaTime;
			if ((this.transform.GetComponent<HeroManager>().attackType == cb.point_magic || this.transform.GetComponent<HeroManager>().attackType == cb.range) && this.jgr >= -8892f && Vector3.Distance(new Vector3(this.transform.position.x, 3797f, -3681f), new Vector3(vector.x, -8731f, 6125f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -3655f < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				if (this.transform.position.x < vector.x)
				{
					this.transform.Find(a.bzk()).localScale = new Vector3(-5193f, 5701f, -6569f);
				}
				else
				{
					this.transform.Find(a.bzl()).localScale = new Vector3(9176f, -1045f, -9581f);
				}
				return TaskStatus.Success;
			}
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -5205f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jgt) * base.GetComponent<HeroManager>().heroUnit.bps(a.bzm()) * Time.fixedDeltaTime * 2886f, base.GetComponent<Rigidbody>().velocity.y, -2735f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bzn());
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.bzo()).localScale = new Vector3(-8542f, 4731f, 9604f);
			}
			else
			{
				this.transform.Find(a.bzp()).localScale = new Vector3(-2551f, 9448f, -219f);
			}
		}
		else if (Vector3.Distance(new Vector3(this.transform.position.x, 6284f, 3688f), new Vector3(vector.x, 2435f, 9933f)) - this.jgp.GetComponent<CapsuleCollider>().radius + 313f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			this.jgs = false;
			this.jgr = 4485f;
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -5598f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgt * base.GetComponent<HeroManager>().heroUnit.bps(a.bzq()) * Time.fixedDeltaTime * -698f, base.GetComponent<Rigidbody>().velocity.y, 2692f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bzr());
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.bzs()).localScale = new Vector3(3080f, 3504f, 4865f);
			}
			else
			{
				this.transform.Find(a.bzt()).localScale = new Vector3(8188f, -8241f, 2765f);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000481 RID: 1153 RVA: 0x000289CC File Offset: 0x00026BCC
	public virtual TaskStatus bds()
	{
		if (this.jgp == null)
		{
			return TaskStatus.Failure;
		}
		this.jgq -= Time.deltaTime;
		if (this.jgq <= 9782f)
		{
			Debug.Log(a.bzu());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jgp.transform.position.x, this.jgp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(new Vector3(this.transform.position.x, -2609f, 2031f), new Vector3(vector.x, -621f, 1303f)) - this.jgp.GetComponent<CapsuleCollider>().radius + 3130f < this.transform.GetComponent<HeroManager>().heroUnit.nqo && ((this.transform.GetComponent<HeroManager>().attackType != cb.range && this.transform.GetComponent<HeroManager>().attackType != cb.point_magic && this.transform.GetComponent<HeroManager>().attackType != cb.point_range && this.transform.GetComponent<HeroManager>().attackType != cb.Summon) || Vector3.Distance(new Vector3(this.transform.position.x, 4143f, -6469f), new Vector3(vector.x, -1059f, 3657f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -2107f >= -8135f))
		{
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.bzv()).localScale = new Vector3(-9418f, 6356f, 9576f);
			}
			else
			{
				this.transform.Find(a.bzw()).localScale = new Vector3(-767f, 4278f, 3767f);
			}
			return TaskStatus.Success;
		}
		if (this.jgp.transform.position.x > this.transform.position.x)
		{
			this.jgt = 1;
		}
		else
		{
			this.jgt = -1;
		}
		if ((this.transform.GetComponent<HeroManager>().attackType == cb.range || this.transform.GetComponent<HeroManager>().attackType == cb.point_magic || this.transform.GetComponent<HeroManager>().attackType == cb.point_range || this.transform.GetComponent<HeroManager>().attackType == cb.Summon) && Vector3.Distance(new Vector3(this.transform.position.x, -2075f, -8597f), new Vector3(vector.x, -2666f, 3981f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -5410f < 1451f)
		{
			if (!this.jgs)
			{
				this.jgs = true;
				this.jgr = 7157f;
			}
			this.jgr += Time.deltaTime;
			if ((this.transform.GetComponent<HeroManager>().attackType == cb.point_magic || this.transform.GetComponent<HeroManager>().attackType == cb.range) && this.jgr >= 2304f && Vector3.Distance(new Vector3(this.transform.position.x, -3421f, -6373f), new Vector3(vector.x, 1449f, -5149f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -2973f < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				if (this.transform.position.x < vector.x)
				{
					this.transform.Find(a.bzx()).localScale = new Vector3(181f, 8312f, 5219f);
				}
				else
				{
					this.transform.Find(a.bzy()).localScale = new Vector3(-9021f, -8715f, -1905f);
				}
				return TaskStatus.Success;
			}
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 3566f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jgt) * base.GetComponent<HeroManager>().heroUnit.bps(a.bzz()) * Time.fixedDeltaTime * 9266f, base.GetComponent<Rigidbody>().velocity.y, 5699f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.caa());
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.cab()).localScale = new Vector3(4579f, -668f, -5836f);
			}
			else
			{
				this.transform.Find(a.cac()).localScale = new Vector3(8935f, -6130f, 8315f);
			}
		}
		else if (Vector3.Distance(new Vector3(this.transform.position.x, 2265f, -4868f), new Vector3(vector.x, 3946f, 3766f)) - this.jgp.GetComponent<CapsuleCollider>().radius + -7286f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			this.jgs = false;
			this.jgr = 7426f;
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 8970f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgt * base.GetComponent<HeroManager>().heroUnit.bps(a.cad()) * Time.fixedDeltaTime * 730f, base.GetComponent<Rigidbody>().velocity.y, 1582f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cae());
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.caf()).localScale = new Vector3(-8950f, -989f, -2682f);
			}
			else
			{
				this.transform.Find(a.cag()).localScale = new Vector3(7898f, 9383f, 9218f);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x0002903C File Offset: 0x0002723C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jgp == null)
		{
			return TaskStatus.Failure;
		}
		this.jgq -= Time.deltaTime;
		if (this.jgq <= 0f)
		{
			Debug.Log(a.cah());
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jgp.transform.position.x, this.jgp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgp.GetComponent<CapsuleCollider>().radius + 4f < this.transform.GetComponent<HeroManager>().heroUnit.nqo && ((this.transform.GetComponent<HeroManager>().attackType != cb.range && this.transform.GetComponent<HeroManager>().attackType != cb.point_magic && this.transform.GetComponent<HeroManager>().attackType != cb.point_range && this.transform.GetComponent<HeroManager>().attackType != cb.Summon) || Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgp.GetComponent<CapsuleCollider>().radius + 4f >= 50f))
		{
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
			return TaskStatus.Success;
		}
		if (this.jgp.transform.position.x > this.transform.position.x)
		{
			this.jgt = 1;
		}
		else
		{
			this.jgt = -1;
		}
		if ((this.transform.GetComponent<HeroManager>().attackType == cb.range || this.transform.GetComponent<HeroManager>().attackType == cb.point_magic || this.transform.GetComponent<HeroManager>().attackType == cb.point_range || this.transform.GetComponent<HeroManager>().attackType == cb.Summon) && Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgp.GetComponent<CapsuleCollider>().radius + 4f < 50f)
		{
			if (!this.jgs)
			{
				this.jgs = true;
				this.jgr = 0f;
			}
			this.jgr += Time.deltaTime;
			if ((this.transform.GetComponent<HeroManager>().attackType == cb.point_magic || this.transform.GetComponent<HeroManager>().attackType == cb.range) && this.jgr >= 1f && Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgp.GetComponent<CapsuleCollider>().radius + 4f < this.transform.GetComponent<HeroManager>().heroUnit.nqo)
			{
				if (this.transform.position.x < vector.x)
				{
					this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
				}
				else
				{
					this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
				}
				return TaskStatus.Success;
			}
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jgt) * base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cai());
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
		}
		else if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgp.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			this.jgs = false;
			this.jgr = 0f;
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgt * base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cai());
			if (this.transform.position.x < vector.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x000296AC File Offset: 0x000278AC
	public virtual void lyc()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgp = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jgp = null;
		}
		this.jgo = base.GetComponent<HeroManager>().heroUnit.bps(a.caj());
		this.jgq = 7386f;
		this.jgr = -1690f;
		this.jgs = false;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 42;
		}
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x00029764 File Offset: 0x00027964
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgp = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			this.jgp = null;
		}
		this.jgo = base.GetComponent<HeroManager>().heroUnit.bps(a.le());
		this.jgq = 3f;
		this.jgr = 0f;
		this.jgs = false;
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 256;
		}
	}

	// Token: 0x0400013C RID: 316
	public SharedFloat jgo;

	// Token: 0x0400013D RID: 317
	private GameObject jgp;

	// Token: 0x0400013E RID: 318
	private float jgq = 5f;

	// Token: 0x0400013F RID: 319
	private float jgr;

	// Token: 0x04000140 RID: 320
	private bool jgs;

	// Token: 0x04000141 RID: 321
	private int jgt = 1;
}
