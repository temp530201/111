using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000051 RID: 81
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterEscape : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000508 RID: 1288 RVA: 0x0002F948 File Offset: 0x0002DB48
	public virtual TaskStatus hxg()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jih == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = -55;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = -31;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			return TaskStatus.Failure;
		}
		this.jii -= Time.deltaTime;
		if (this.jii <= 5152f)
		{
			base.GetComponent<MonsterManager>().target = null;
			this.jih = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 68;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = -50;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			this.jii = 3838f;
			return TaskStatus.Success;
		}
		if (this.jih.transform.position.x > this.transform.position.x)
		{
			this.jij = -1;
			this.transform.localScale = new Vector3(4602f, 3188f, -6392f);
		}
		else
		{
			this.jij = 1;
			this.transform.localScale = new Vector3(-8028f, 7968f, -3845f);
		}
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jij * base.GetComponent<MonsterManager>().monsterUnit.bps(a.chl()) * 5025f * Time.fixedDeltaTime * -3671f, base.GetComponent<Rigidbody>().velocity.y, 5263f);
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.chm());
		return TaskStatus.Running;
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x0002FB38 File Offset: 0x0002DD38
	public virtual TaskStatus jwy()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jih == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 21;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 7;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			return TaskStatus.Failure;
		}
		this.jii -= Time.deltaTime;
		if (this.jii <= 285f)
		{
			base.GetComponent<MonsterManager>().target = null;
			this.jih = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = -99;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 36;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			this.jii = -4122f;
			return TaskStatus.Success;
		}
		if (this.jih.transform.position.x > this.transform.position.x)
		{
			this.jij = -1;
			this.transform.localScale = new Vector3(-9740f, 2784f, 5843f);
		}
		else
		{
			this.jij = 1;
			this.transform.localScale = new Vector3(-6879f, 2836f, -1992f);
		}
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jij * base.GetComponent<MonsterManager>().monsterUnit.bps(a.chn()) * 4181f * Time.fixedDeltaTime * -8483f, base.GetComponent<Rigidbody>().velocity.y, 3431f);
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cho());
		return TaskStatus.Running;
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x0002FD40 File Offset: 0x0002DF40
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jih = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jih = null;
			Debug.Log(a.bvx());
		}
		this.jig = base.GetComponent<MonsterManager>().monsterUnit.bps(a.le());
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x0002FDB8 File Offset: 0x0002DFB8
	public virtual void ogn()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jih = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jih = null;
			Debug.Log(a.chp());
		}
		this.jig = base.GetComponent<MonsterManager>().monsterUnit.bps(a.chq());
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x0002FE30 File Offset: 0x0002E030
	public virtual void dmb()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jih = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jih = null;
			Debug.Log(a.chr());
		}
		this.jig = base.GetComponent<MonsterManager>().monsterUnit.bps(a.chs());
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x0002FEA8 File Offset: 0x0002E0A8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jih == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 512;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			return TaskStatus.Failure;
		}
		this.jii -= Time.deltaTime;
		if (this.jii <= 0f)
		{
			base.GetComponent<MonsterManager>().target = null;
			this.jih = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 512;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			this.jii = 2f;
			return TaskStatus.Success;
		}
		if (this.jih.transform.position.x > this.transform.position.x)
		{
			this.jij = -1;
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		else
		{
			this.jij = 1;
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jij * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * 1.7f * Time.fixedDeltaTime * 800f, base.GetComponent<Rigidbody>().velocity.y, 0f);
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
		return TaskStatus.Running;
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x000300A4 File Offset: 0x0002E2A4
	public virtual TaskStatus fsp()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jih == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 68;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = 97;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			return TaskStatus.Failure;
		}
		this.jii -= Time.deltaTime;
		if (this.jii <= 5411f)
		{
			base.GetComponent<MonsterManager>().target = null;
			this.jih = null;
			if (base.GetComponent<MonsterTheif>().monsterUnit.isSlave)
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = -10;
			}
			else
			{
				base.GetComponent<CapsuleCollider>().excludeLayers = -78;
			}
			base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			this.jii = -8349f;
			return TaskStatus.Success;
		}
		if (this.jih.transform.position.x > this.transform.position.x)
		{
			this.jij = -1;
			this.transform.localScale = new Vector3(-8533f, -3249f, 8757f);
		}
		else
		{
			this.jij = 1;
			this.transform.localScale = new Vector3(4690f, 6848f, 1629f);
		}
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jij * base.GetComponent<MonsterManager>().monsterUnit.bps(a.cht()) * -6490f * Time.fixedDeltaTime * 6995f, base.GetComponent<Rigidbody>().velocity.y, -4097f);
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.chu());
		return TaskStatus.Running;
	}

	// Token: 0x04000169 RID: 361
	public SharedFloat jig;

	// Token: 0x0400016A RID: 362
	private GameObject jih;

	// Token: 0x0400016B RID: 363
	private float jii = 1.5f;

	// Token: 0x0400016C RID: 364
	private int jij = 1;
}
