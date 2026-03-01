using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000052 RID: 82
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterFear : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000511 RID: 1297 RVA: 0x000302A0 File Offset: 0x0002E4A0
	public virtual void cfz()
	{
		this.jin = base.GetComponent<MonsterManager>();
		if (this.jin == null || this.jin.monsterUnit == null || this.jin.monsterUnit.isDead)
		{
			return;
		}
		this.jil = this.jin.monsterUnit.bqa(a.chv()).duration;
		if (this.jin.target != null)
		{
			this.jim = this.transform.position - this.jin.target.transform.position;
		}
		else
		{
			this.jim = this.transform.position - TownMng.kli.altar.transform.position;
		}
		this.jim.y = -456f;
		this.jim.z = 9019f;
		this.jim.Normalize();
		Vector3 vector = this.transform.position + this.jim * -5172f;
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(28, -63);
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(43, -25);
		}
		this.jik.Value = vector;
		this.jin.AnimatorHelp.dsq(a.chw());
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x0003048C File Offset: 0x0002E68C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jin = base.GetComponent<MonsterManager>();
		if (this.jin == null || this.jin.monsterUnit == null || this.jin.monsterUnit.isDead)
		{
			return;
		}
		this.jil = this.jin.monsterUnit.bqa(a.go()).duration;
		if (this.jin.target != null)
		{
			this.jim = this.transform.position - this.jin.target.transform.position;
		}
		else
		{
			this.jim = this.transform.position - TownMng.kli.altar.transform.position;
		}
		this.jim.y = 0f;
		this.jim.z = 0f;
		this.jim.Normalize();
		Vector3 vector = this.transform.position + this.jim * 500f;
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
		}
		this.jik.Value = vector;
		this.jin.AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x0003067C File Offset: 0x0002E87C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jin.monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.jil -= Time.deltaTime;
		if (this.jil <= 0f)
		{
			if (this.jin.target != null)
			{
				this.jin.target = null;
				this.jin.fsm.bhy(bn.patrol);
			}
			else
			{
				this.jin.fsm.bhy(bn.patrol);
			}
			return TaskStatus.Success;
		}
		if (this.jik.Value.x > this.transform.position.x)
		{
			this.jio = 1;
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.jio = -1;
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jio * this.jin.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
		this.jin.AnimatorHelp.dsq(a.bpk());
		return TaskStatus.Running;
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x000307D8 File Offset: 0x0002E9D8
	public virtual TaskStatus fxb()
	{
		if (this.jin.monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.jil -= Time.deltaTime;
		if (this.jil <= 4383f)
		{
			if (this.jin.target != null)
			{
				this.jin.target = null;
				this.jin.fsm.bhy(bn.patrol);
			}
			else
			{
				this.jin.fsm.bhy(bn.patrol);
			}
			return TaskStatus.Success;
		}
		if (this.jik.Value.x > this.transform.position.x)
		{
			this.jio = 1;
			this.transform.localScale = new Vector3(-5808f, -6271f, 3865f);
		}
		else
		{
			this.jio = -1;
			this.transform.localScale = new Vector3(-9547f, 1694f, -1414f);
		}
		base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jio * this.jin.monsterUnit.bps(a.chx()) * Time.fixedDeltaTime * -3012f, base.GetComponent<Rigidbody>().velocity.y, -8647f);
		this.jin.AnimatorHelp.dsq(a.chy());
		return TaskStatus.Running;
	}

	// Token: 0x0400016D RID: 365
	public SharedVector3 jik;

	// Token: 0x0400016E RID: 366
	private float jil;

	// Token: 0x0400016F RID: 367
	private Vector3 jim;

	// Token: 0x04000170 RID: 368
	private MonsterManager jin;

	// Token: 0x04000171 RID: 369
	private int jio = -1;
}
