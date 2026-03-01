using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200005F RID: 95
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMoveToSleep : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000582 RID: 1410 RVA: 0x0003A520 File Offset: 0x00038720
	public virtual TaskStatus hjp()
	{
		HeroManager component = base.GetComponent<HeroManager>();
		if (this.jkp == null)
		{
			Debug.LogError(a.coi() + this.gameObject.name + a.coj());
			return TaskStatus.Failure;
		}
		if (component.nqi == null)
		{
			Debug.LogWarning(a.cok() + this.gameObject.name + a.col());
			return TaskStatus.Failure;
		}
		if (component.heroUnit.isInHouse)
		{
			return TaskStatus.Running;
		}
		Vector3 vector = new Vector3(this.jkp.transform.position.x, this.jkp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) < component.heroUnit.interactRange)
		{
			component.bmn();
			return TaskStatus.Running;
		}
		if (this.jkp.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.com()).localScale = new Vector3(5221f, -9028f, -2207f);
		}
		else
		{
			this.transform.Find(a.con()).localScale = new Vector3(-9212f, 60f, 5071f);
		}
		if (Vector3.Distance(this.transform.position, vector) >= component.heroUnit.interactRange)
		{
			this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(vector.x, this.transform.position.y, this.transform.position.z), this.jko.Value * -7271f * (-9469f + TownMng.kli.dbr(a.coo())) * Time.deltaTime);
			component.AnimatorHelp.dsq(a.cop());
			if (component.emoji == null)
			{
				component.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x0003A748 File Offset: 0x00038948
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		HeroManager component = base.GetComponent<HeroManager>();
		if (this.jkp == null)
		{
			Debug.LogError(a.coq() + this.gameObject.name + a.cor());
			return TaskStatus.Failure;
		}
		if (component.nqi == null)
		{
			Debug.LogWarning(a.coq() + this.gameObject.name + a.cos());
			return TaskStatus.Failure;
		}
		if (component.heroUnit.isInHouse)
		{
			return TaskStatus.Running;
		}
		Vector3 vector = new Vector3(this.jkp.transform.position.x, this.jkp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) < component.heroUnit.interactRange)
		{
			component.bmn();
			return TaskStatus.Running;
		}
		if (this.jkp.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(this.transform.position, vector) >= component.heroUnit.interactRange)
		{
			this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(vector.x, this.transform.position.y, this.transform.position.z), this.jko.Value * 5.5f * (1f + TownMng.kli.dbr(a.cot())) * Time.deltaTime);
			component.AnimatorHelp.dsq(a.bvc());
			if (component.emoji == null)
			{
				component.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000585 RID: 1413 RVA: 0x0003A970 File Offset: 0x00038B70
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		HeroManager component = base.GetComponent<HeroManager>();
		if (component.nqi == null)
		{
			Debug.LogWarning(a.coq() + this.gameObject.name + a.cou());
			return;
		}
		this.jkp = component.nqi.gameObject;
		this.jko = component.heroUnit.bps(a.le()) * 0.8f;
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x0003A9E4 File Offset: 0x00038BE4
	public virtual TaskStatus db()
	{
		HeroManager component = base.GetComponent<HeroManager>();
		if (this.jkp == null)
		{
			Debug.LogError(a.cov() + this.gameObject.name + a.cow());
			return TaskStatus.Failure;
		}
		if (component.nqi == null)
		{
			Debug.LogWarning(a.cox() + this.gameObject.name + a.coy());
			return TaskStatus.Failure;
		}
		if (component.heroUnit.isInHouse)
		{
			return TaskStatus.Running;
		}
		Vector3 vector = new Vector3(this.jkp.transform.position.x, this.jkp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) < component.heroUnit.interactRange)
		{
			component.bmn();
			return TaskStatus.Running;
		}
		if (this.jkp.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.coz()).localScale = new Vector3(-8309f, -1356f, -2549f);
		}
		else
		{
			this.transform.Find(a.cpa()).localScale = new Vector3(-1077f, 1650f, -8750f);
		}
		if (Vector3.Distance(this.transform.position, vector) >= component.heroUnit.interactRange)
		{
			this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(vector.x, this.transform.position.y, this.transform.position.z), this.jko.Value * -3952f * (-3709f + TownMng.kli.dbr(a.cpb())) * Time.deltaTime);
			component.AnimatorHelp.dsq(a.cpc());
			if (component.emoji == null)
			{
				component.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x0003AC0C File Offset: 0x00038E0C
	public virtual TaskStatus org()
	{
		HeroManager component = base.GetComponent<HeroManager>();
		if (this.jkp == null)
		{
			Debug.LogError(a.cpd() + this.gameObject.name + a.cpe());
			return TaskStatus.Failure;
		}
		if (component.nqi == null)
		{
			Debug.LogWarning(a.cpf() + this.gameObject.name + a.cpg());
			return TaskStatus.Failure;
		}
		if (component.heroUnit.isInHouse)
		{
			return TaskStatus.Running;
		}
		Vector3 vector = new Vector3(this.jkp.transform.position.x, this.jkp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) < component.heroUnit.interactRange)
		{
			component.bmn();
			return TaskStatus.Running;
		}
		if (this.jkp.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.cph()).localScale = new Vector3(4590f, 7745f, -7782f);
		}
		else
		{
			this.transform.Find(a.cpi()).localScale = new Vector3(-4429f, 2170f, -208f);
		}
		if (Vector3.Distance(this.transform.position, vector) >= component.heroUnit.interactRange)
		{
			this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(vector.x, this.transform.position.y, this.transform.position.z), this.jko.Value * -6288f * (4955f + TownMng.kli.dbr(a.cpj())) * Time.deltaTime);
			component.AnimatorHelp.dsq(a.cpk());
			if (component.emoji == null)
			{
				component.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x0003AE34 File Offset: 0x00039034
	public virtual TaskStatus duc()
	{
		HeroManager component = base.GetComponent<HeroManager>();
		if (this.jkp == null)
		{
			Debug.LogError(a.cpl() + this.gameObject.name + a.cpm());
			return TaskStatus.Failure;
		}
		if (component.nqi == null)
		{
			Debug.LogWarning(a.cpn() + this.gameObject.name + a.cpo());
			return TaskStatus.Failure;
		}
		if (component.heroUnit.isInHouse)
		{
			return TaskStatus.Running;
		}
		Vector3 vector = new Vector3(this.jkp.transform.position.x, this.jkp.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(this.transform.position, vector) < component.heroUnit.interactRange)
		{
			component.bmn();
			return TaskStatus.Running;
		}
		if (this.jkp.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.cpp()).localScale = new Vector3(2371f, 3830f, 2910f);
		}
		else
		{
			this.transform.Find(a.cpq()).localScale = new Vector3(7685f, -7658f, -6804f);
		}
		if (Vector3.Distance(this.transform.position, vector) >= component.heroUnit.interactRange)
		{
			this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(vector.x, this.transform.position.y, this.transform.position.z), this.jko.Value * 4112f * (-1542f + TownMng.kli.dbr(a.cpr())) * Time.deltaTime);
			component.AnimatorHelp.dsq(a.cps());
			if (component.emoji == null)
			{
				component.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x040001A5 RID: 421
	public SharedFloat jko;

	// Token: 0x040001A6 RID: 422
	private GameObject jkp;
}
