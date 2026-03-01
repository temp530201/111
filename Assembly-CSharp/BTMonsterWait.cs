using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200005B RID: 91
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterWait : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000564 RID: 1380 RVA: 0x0003866C File Offset: 0x0003686C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf()) == 0f)
		{
			this.jkb = 1f;
		}
		else
		{
			this.jkb = 1f / base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
		}
		this.jkd = Time.time;
		this.jkc = this.jkb;
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x000386DA File Offset: 0x000368DA
	public virtual TaskStatus baa()
	{
		if (this.jkd + this.jkc < Time.time)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x000386F3 File Offset: 0x000368F3
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnPause(bool paused)
	{
		if (paused)
		{
			this.jke = Time.time;
			return;
		}
		this.jkd += Time.time - this.jke;
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x000386DA File Offset: 0x000368DA
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jkd + this.jkc < Time.time)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x00038730 File Offset: 0x00036930
	public virtual void krc()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.bps(a.cmp()) == -5107f)
		{
			this.jkb = 7374f;
		}
		else
		{
			this.jkb = -2796f / base.GetComponent<MonsterManager>().monsterUnit.bps(a.cmq());
		}
		this.jkd = Time.time;
		this.jkc = this.jkb;
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x000386DA File Offset: 0x000368DA
	public virtual TaskStatus ccl()
	{
		if (this.jkd + this.jkc < Time.time)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x0003879E File Offset: 0x0003699E
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnReset()
	{
		this.jkb = 1f / base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x000386DA File Offset: 0x000368DA
	public virtual TaskStatus kuy()
	{
		if (this.jkd + this.jkc < Time.time)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x04000198 RID: 408
	private float jkb = 1f;

	// Token: 0x04000199 RID: 409
	private float jkc;

	// Token: 0x0400019A RID: 410
	private float jkd;

	// Token: 0x0400019B RID: 411
	private float jke;
}
