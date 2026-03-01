using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000049 RID: 73
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFollow : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060004A7 RID: 1191 RVA: 0x0002BD2C File Offset: 0x00029F2C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<HeroManager>().heroUnit.teamId == -1)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			Debug.Log(a.cdx());
			return TaskStatus.Failure;
		}
		if (this.jhe == null)
		{
			Team team = MainController.kfg.teamManager.ctg(base.GetComponent<HeroManager>().heroUnit.teamId);
			if (team != null)
			{
				this.jhe = team.ctq();
			}
			if (this.jhe == null)
			{
				Debug.LogError(a.cdy());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager = this.jhe.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.cdz());
			return TaskStatus.Failure;
		}
		if (!heroManager.heroUnit.isTeamLeader)
		{
			Team team2 = MainController.kfg.teamManager.ctg(base.GetComponent<HeroManager>().heroUnit.teamId);
			if (team2 != null)
			{
				this.jhe = team2.ctq();
			}
			if (this.jhe == this.gameObject)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
				Debug.Log(a.cea());
				return TaskStatus.Failure;
			}
		}
		if (base.GetComponent<HeroManager>().nqi != null && base.GetComponent<HeroManager>().nqi.buildingUnit.isBuild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.build);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().nqi == null)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			Debug.Log(a.btu());
			return TaskStatus.Failure;
		}
		if (this.jhe == null)
		{
			Debug.LogError(a.ceb());
			return TaskStatus.Failure;
		}
		Collider[] array = Physics.OverlapSphere(this.jhe.transform.position, this.jhe.GetComponent<HeroManager>().heroUnit.patrolView);
		if (base.GetComponent<HeroManager>().attackType == cb.melee || base.GetComponent<HeroManager>().attackType == cb.range || base.GetComponent<HeroManager>().attackType == cb.point_range || base.GetComponent<HeroManager>().attackType == cb.point_magic)
		{
			float num = float.MaxValue;
			GameObject gameObject = null;
			foreach (Collider collider in array)
			{
				if (collider.gameObject.CompareTag(a.bpu()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
				{
					float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
			if (gameObject != null)
			{
				base.GetComponent<HeroManager>().target = gameObject;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.heal)
		{
			float num3 = float.MaxValue;
			GameObject gameObject2 = null;
			foreach (Collider collider2 in array)
			{
				if (collider2.gameObject.CompareTag(a.boo()) && !collider2.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && collider2.gameObject.GetComponent<HeroManager>().heroUnit.hp < collider2.gameObject.GetComponent<HeroManager>().heroUnit.bps(a.bae()))
				{
					float num4 = Vector3.Distance(this.transform.position, collider2.transform.position);
					if (num4 < num3)
					{
						num3 = num4;
						gameObject2 = collider2.gameObject;
						Debug.Log(a.cec() + gameObject2.name);
					}
				}
			}
			if (gameObject2 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject2;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			float num5 = float.MaxValue;
			GameObject gameObject3 = null;
			GameObject gameObject4 = null;
			GameObject gameObject5 = null;
			float num6 = float.MaxValue;
			float num7 = float.MaxValue;
			foreach (Collider collider3 in array)
			{
				if (collider3.gameObject.CompareTag(a.boo()))
				{
					HeroManager component = collider3.gameObject.GetComponent<HeroManager>();
					if (!component.heroUnit.isInHouse && !component.heroUnit.isDead)
					{
						float num8 = Vector3.Distance(this.transform.position, collider3.transform.position);
						if (!component.heroUnit.xg() && num8 < num6)
						{
							num6 = num8;
							gameObject4 = collider3.gameObject;
						}
						if (component.attackType == cb.melee && num8 < num7)
						{
							num7 = num8;
							gameObject5 = collider3.gameObject;
						}
						if (num8 < num5)
						{
							num5 = num8;
							gameObject3 = collider3.gameObject;
						}
					}
				}
			}
			GameObject gameObject6;
			if (gameObject4 != null)
			{
				gameObject6 = gameObject4;
			}
			else if (gameObject5 != null)
			{
				gameObject6 = gameObject5;
			}
			else
			{
				gameObject6 = gameObject3;
			}
			if (gameObject6 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject6;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight_ready);
				}
			}
		}
		if (this.jhe == null)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			Debug.Log(a.ced());
			return TaskStatus.Failure;
		}
		heroManager = this.jhe.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.cee());
			return TaskStatus.Failure;
		}
		if (heroManager.heroUnit.isDead)
		{
			return TaskStatus.Running;
		}
		int num9 = MainController.kfg.teamManager.ctg(base.GetComponent<HeroManager>().heroUnit.teamId).ctp(base.GetComponent<HeroManager>().heroUnit.guid);
		if (Mathf.Abs(this.transform.position.x - this.jhe.transform.position.x) <= this.jhg * (float)num9)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
			return TaskStatus.Running;
		}
		if (this.jhe.transform.position.x > this.transform.position.x)
		{
			this.jhf = 1;
		}
		else
		{
			this.jhf = -1;
		}
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jhf * this.jhe.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f * 1.5f, base.GetComponent<Rigidbody>().velocity.y, 0f);
		}
		if (this.transform.position.x < this.jhe.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
		return TaskStatus.Running;
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x0002C528 File Offset: 0x0002A728
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		Team team = MainController.kfg.teamManager.ctg(base.GetComponent<HeroManager>().heroUnit.teamId);
		if (team != null)
		{
			this.jhe = team.ctq();
			return;
		}
		Debug.LogError(a.cef());
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x0002C570 File Offset: 0x0002A770
	public virtual TaskStatus mug()
	{
		if (base.GetComponent<HeroManager>().heroUnit.teamId == -1)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			Debug.Log(a.ceg());
			return TaskStatus.Failure;
		}
		if (this.jhe == null)
		{
			Team team = MainController.kfg.teamManager.ctg(base.GetComponent<HeroManager>().heroUnit.teamId);
			if (team != null)
			{
				this.jhe = team.ctq();
			}
			if (this.jhe == null)
			{
				Debug.LogError(a.ceh());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager = this.jhe.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.cei());
			return TaskStatus.Failure;
		}
		if (!heroManager.heroUnit.isTeamLeader)
		{
			Team team2 = MainController.kfg.teamManager.ctg(base.GetComponent<HeroManager>().heroUnit.teamId);
			if (team2 != null)
			{
				this.jhe = team2.ctq();
			}
			if (this.jhe == this.gameObject)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
				Debug.Log(a.cej());
				return TaskStatus.Failure;
			}
		}
		if (base.GetComponent<HeroManager>().nqi != null && base.GetComponent<HeroManager>().nqi.buildingUnit.isBuild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.build);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().nqi == null)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			Debug.Log(a.cek());
			return TaskStatus.Failure;
		}
		if (this.jhe == null)
		{
			Debug.LogError(a.cel());
			return TaskStatus.Failure;
		}
		Collider[] array = Physics.OverlapSphere(this.jhe.transform.position, this.jhe.GetComponent<HeroManager>().heroUnit.patrolView);
		if (base.GetComponent<HeroManager>().attackType == cb.melee || base.GetComponent<HeroManager>().attackType == cb.range || base.GetComponent<HeroManager>().attackType == cb.point_range || base.GetComponent<HeroManager>().attackType == cb.point_magic)
		{
			float num = 4583f;
			GameObject gameObject = null;
			foreach (Collider collider in array)
			{
				if (collider.gameObject.CompareTag(a.cem()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
				{
					float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
			if (gameObject != null)
			{
				base.GetComponent<HeroManager>().target = gameObject;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.heal)
		{
			float num3 = -1121f;
			GameObject gameObject2 = null;
			foreach (Collider collider2 in array)
			{
				if (collider2.gameObject.CompareTag(a.cen()) && !collider2.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && collider2.gameObject.GetComponent<HeroManager>().heroUnit.hp < collider2.gameObject.GetComponent<HeroManager>().heroUnit.bps(a.ceo()))
				{
					float num4 = Vector3.Distance(this.transform.position, collider2.transform.position);
					if (num4 < num3)
					{
						num3 = num4;
						gameObject2 = collider2.gameObject;
						Debug.Log(a.cep() + gameObject2.name);
					}
				}
			}
			if (gameObject2 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject2;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			float num5 = -9033f;
			GameObject gameObject3 = null;
			GameObject gameObject4 = null;
			GameObject gameObject5 = null;
			float num6 = -4584f;
			float num7 = -2009f;
			foreach (Collider collider3 in array)
			{
				if (collider3.gameObject.CompareTag(a.ceq()))
				{
					HeroManager component = collider3.gameObject.GetComponent<HeroManager>();
					if (!component.heroUnit.isInHouse && !component.heroUnit.isDead)
					{
						float num8 = Vector3.Distance(this.transform.position, collider3.transform.position);
						if (!component.heroUnit.xg() && num8 < num6)
						{
							num6 = num8;
							gameObject4 = collider3.gameObject;
						}
						if (component.attackType == cb.melee && num8 < num7)
						{
							num7 = num8;
							gameObject5 = collider3.gameObject;
						}
						if (num8 < num5)
						{
							num5 = num8;
							gameObject3 = collider3.gameObject;
						}
					}
				}
			}
			GameObject gameObject6;
			if (gameObject4 != null)
			{
				gameObject6 = gameObject4;
			}
			else if (gameObject5 != null)
			{
				gameObject6 = gameObject5;
			}
			else
			{
				gameObject6 = gameObject3;
			}
			if (gameObject6 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject6;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga((m)(-75));
				}
			}
		}
		if (this.jhe == null)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			Debug.Log(a.cer());
			return TaskStatus.Failure;
		}
		heroManager = this.jhe.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.ces());
			return TaskStatus.Failure;
		}
		if (heroManager.heroUnit.isDead)
		{
			return TaskStatus.Running;
		}
		int num9 = MainController.kfg.teamManager.ctg(base.GetComponent<HeroManager>().heroUnit.teamId).ctp(base.GetComponent<HeroManager>().heroUnit.guid);
		if (Mathf.Abs(this.transform.position.x - this.jhe.transform.position.x) <= this.jhg * (float)num9)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cet());
			return TaskStatus.Running;
		}
		if (this.jhe.transform.position.x > this.transform.position.x)
		{
			this.jhf = 1;
		}
		else
		{
			this.jhf = -1;
		}
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -4395f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jhf * this.jhe.GetComponent<HeroManager>().heroUnit.bps(a.ceu()) * Time.fixedDeltaTime * -3193f * 9233f, base.GetComponent<Rigidbody>().velocity.y, 529f);
		}
		if (this.transform.position.x < this.jhe.transform.position.x)
		{
			this.transform.Find(a.cev()).localScale = new Vector3(-1095f, 2947f, -47f);
		}
		else
		{
			this.transform.Find(a.cew()).localScale = new Vector3(-8280f, 251f, -6283f);
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cex());
		return TaskStatus.Running;
	}

	// Token: 0x0400014C RID: 332
	public GameObject jhe;

	// Token: 0x0400014D RID: 333
	public int jhf;

	// Token: 0x0400014E RID: 334
	public float jhg = 20f;
}
