using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200004A RID: 74
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFormation : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060004AA RID: 1194 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x0002CD6C File Offset: 0x0002AF6C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Defense)
		{
			array = Physics.OverlapSphere(this.transform.position, 300f);
		}
		else
		{
			array = Physics.OverlapSphere(this.transform.position, 500f);
		}
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.bpu()) && base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight] && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.fight);
				base.GetComponent<HeroManager>().target = collider.gameObject;
				return TaskStatus.Success;
			}
		}
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		else if (TownMng.kli.game_mode == ep.Defense)
		{
			if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
		}
		if (!base.GetComponent<HeroManager>().AnimatorHelp.dst().Contains(a.ccn()))
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.ccn());
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x0002CFD0 File Offset: 0x0002B1D0
	public virtual TaskStatus fcj()
	{
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Defense)
		{
			array = Physics.OverlapSphere(this.transform.position, -7933f);
		}
		else
		{
			array = Physics.OverlapSphere(this.transform.position, 224f);
		}
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.cey()) && base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight] && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.fight);
				base.GetComponent<HeroManager>().target = collider.gameObject;
				return TaskStatus.Success;
			}
		}
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.transform.Find(a.cez()).localScale = new Vector3(4600f, 8592f, 1962f);
			}
			else
			{
				this.transform.Find(a.cfa()).localScale = new Vector3(9187f, -9781f, 6469f);
			}
		}
		else if (TownMng.kli.game_mode == ep.Defense)
		{
			if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.transform.Find(a.cfb()).localScale = new Vector3(-3055f, 4629f, -2025f);
			}
			else
			{
				this.transform.Find(a.cfc()).localScale = new Vector3(-9371f, -6266f, 4662f);
			}
		}
		if (!base.GetComponent<HeroManager>().AnimatorHelp.dst().Contains(a.cfd()))
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfe());
		}
		return TaskStatus.Running;
	}

	// Token: 0x0400014F RID: 335
	public SharedFloat jhh;

	// Token: 0x04000150 RID: 336
	private GameObject jhi;

	// Token: 0x04000151 RID: 337
	private float jhj = 5f;

	// Token: 0x04000152 RID: 338
	private int jhk = 1;
}
