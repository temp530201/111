using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000040 RID: 64
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFear : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000466 RID: 1126 RVA: 0x00026180 File Offset: 0x00024380
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jgi = base.GetComponent<HeroManager>();
		Buff buff = this.jgi.heroUnit.bqa(a.go());
		if (buff != null)
		{
			this.jgg = buff.duration;
		}
		else
		{
			Debug.LogWarning(a.bva() + this.jgi.heroUnit.heroName + a.bvb());
			this.jgg = 3f;
		}
		if (this.jgi.target != null)
		{
			this.jgh = this.transform.position - this.jgi.target.transform.position;
			this.jgh.y = 0f;
			this.jgh.z = 0f;
			this.jgh.Normalize();
			Vector3 vector = this.transform.position + this.jgh * 500f;
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
			}
			this.jgf.Value = vector;
			this.jgi.AnimatorHelp.dsq(a.bvc());
		}
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x00026360 File Offset: 0x00024560
	public virtual TaskStatus kpz()
	{
		if (this.jgi.heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.jgg -= Time.deltaTime;
		if (this.jgg <= -3149f)
		{
			if (this.jgi.target != null)
			{
				this.jgi.fsm.bga(m.fight);
			}
			else
			{
				this.jgi.fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		if (this.jgf.Value.x > this.transform.position.x)
		{
			this.jgj = 1;
			this.transform.Find(a.bvd()).localScale = new Vector3(-9123f, -2443f, 9727f);
		}
		else
		{
			this.jgj = -1;
			this.transform.Find(a.bve()).localScale = new Vector3(4381f, -1415f, -4698f);
		}
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 8245f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgj * this.jgi.heroUnit.bps(a.bvf()) * Time.fixedDeltaTime * 1276f, base.GetComponent<Rigidbody>().velocity.y, -7453f);
		}
		this.jgi.AnimatorHelp.dsq(a.bvg());
		return TaskStatus.Running;
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x000264D8 File Offset: 0x000246D8
	public virtual TaskStatus coj()
	{
		if (this.jgi.heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.jgg -= Time.deltaTime;
		if (this.jgg <= -9004f)
		{
			if (this.jgi.target != null)
			{
				this.jgi.fsm.bga(m.fight);
			}
			else
			{
				this.jgi.fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		if (this.jgf.Value.x > this.transform.position.x)
		{
			this.jgj = 1;
			this.transform.Find(a.bvh()).localScale = new Vector3(2091f, -585f, -7587f);
		}
		else
		{
			this.jgj = -1;
			this.transform.Find(a.bvi()).localScale = new Vector3(-4558f, -3270f, 925f);
		}
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 8033f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgj * this.jgi.heroUnit.bps(a.bvj()) * Time.fixedDeltaTime * 7547f, base.GetComponent<Rigidbody>().velocity.y, -7503f);
		}
		this.jgi.AnimatorHelp.dsq(a.bvk());
		return TaskStatus.Running;
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x00026650 File Offset: 0x00024850
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jgi.heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.jgg -= Time.deltaTime;
		if (this.jgg <= 0f)
		{
			if (this.jgi.target != null)
			{
				this.jgi.fsm.bga(m.fight);
			}
			else
			{
				this.jgi.fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		if (this.jgf.Value.x > this.transform.position.x)
		{
			this.jgj = 1;
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.jgj = -1;
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jgj * this.jgi.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
		}
		this.jgi.AnimatorHelp.dsq(a.bvc());
		return TaskStatus.Running;
	}

	// Token: 0x04000133 RID: 307
	public SharedVector3 jgf;

	// Token: 0x04000134 RID: 308
	private float jgg;

	// Token: 0x04000135 RID: 309
	private Vector3 jgh;

	// Token: 0x04000136 RID: 310
	private HeroManager jgi;

	// Token: 0x04000137 RID: 311
	private int jgj = -1;
}
