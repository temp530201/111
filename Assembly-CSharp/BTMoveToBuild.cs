using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200005D RID: 93
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMoveToBuild : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000574 RID: 1396 RVA: 0x00038E04 File Offset: 0x00037004
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().heroUnit.teamId != -1)
		{
			MainController.kfg.teamManager.ctf(this.gameObject, base.GetComponent<HeroManager>().heroUnit.teamId, true);
		}
		this.jki = base.GetComponent<HeroManager>().nqi.gameObject;
		this.jkh = base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * 0.8f;
		this.jkj = global::UnityEngine.Random.Range(-20f, 20f);
		base.GetComponent<Collider>().excludeLayers = 768;
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x00038EB0 File Offset: 0x000370B0
	public virtual void mzr()
	{
		if (base.GetComponent<HeroManager>().heroUnit.teamId != -1)
		{
			MainController.kfg.teamManager.ctf(this.gameObject, base.GetComponent<HeroManager>().heroUnit.teamId, true);
		}
		this.jki = base.GetComponent<HeroManager>().nqi.gameObject;
		this.jkh = base.GetComponent<HeroManager>().heroUnit.bps(a.cna()) * 5550f;
		this.jkj = global::UnityEngine.Random.Range(4627f, -7389f);
		base.GetComponent<Collider>().excludeLayers = -20;
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00038F5C File Offset: 0x0003715C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jki == null)
		{
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			return TaskStatus.Failure;
		}
		if (!this.jki.GetComponent<BuildingController>().buildingUnit.isBuild)
		{
			Debug.Log(a.cnb());
			if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
			{
				base.GetComponent<HeroManager>().bmq(false, false);
			}
			base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			base.GetComponent<Collider>().excludeLayers = 256;
			return TaskStatus.Success;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			base.GetComponent<HeroManager>().bmq(false, false);
			Debug.Log(a.cnc());
			return TaskStatus.Running;
		}
		Vector3 vector = new Vector3(this.jki.transform.position.x, this.jki.transform.position.y, this.transform.position.z);
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) < this.transform.GetComponent<HeroManager>().heroUnit.interactRange + this.jkj)
		{
			base.GetComponent<HeroManager>().bmu();
			return TaskStatus.Running;
		}
		if (this.jki.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(this.transform.position, vector) >= this.transform.GetComponent<HeroManager>().heroUnit.interactRange + this.jkj)
		{
			this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(vector.x, this.transform.position.y, this.transform.position.z), this.jkh.Value * 5.5f * Time.deltaTime);
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
		}
		return TaskStatus.Running;
	}

	// Token: 0x0400019E RID: 414
	public SharedFloat jkh;

	// Token: 0x0400019F RID: 415
	private GameObject jki;

	// Token: 0x040001A0 RID: 416
	private float jkj;
}
