using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000062 RID: 98
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTSwitchPatrol : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000597 RID: 1431 RVA: 0x0003DB3D File Offset: 0x0003BD3D
	public virtual TaskStatus gpr()
	{
		this.jld.Value = true;
		return TaskStatus.Running;
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x0003DB4C File Offset: 0x0003BD4C
	public virtual void ooe()
	{
		Debug.Log(a.crh());
		this.jld.Value = false;
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x0003DB64 File Offset: 0x0003BD64
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnEnd()
	{
		Debug.Log(a.cri());
		this.jld.Value = false;
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x0003DB7C File Offset: 0x0003BD7C
	public virtual void nrb()
	{
		Debug.Log(a.crj());
		this.jld.Value = false;
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x0003DB94 File Offset: 0x0003BD94
	public virtual void lwv()
	{
		Debug.Log(a.crk());
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x0003DBA0 File Offset: 0x0003BDA0
	public virtual void jvs()
	{
		Debug.Log(a.crl());
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x0003DB3D File Offset: 0x0003BD3D
	public virtual TaskStatus jat()
	{
		this.jld.Value = true;
		return TaskStatus.Running;
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x0003DBAC File Offset: 0x0003BDAC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		Debug.Log(a.crm());
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0003DB3D File Offset: 0x0003BD3D
	public virtual TaskStatus dcx()
	{
		this.jld.Value = true;
		return TaskStatus.Running;
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0003DBB8 File Offset: 0x0003BDB8
	public virtual void cjb()
	{
		Debug.Log(a.crn());
		this.jld.Value = false;
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0003DB3D File Offset: 0x0003BD3D
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		this.jld.Value = true;
		return TaskStatus.Running;
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x0003DBD0 File Offset: 0x0003BDD0
	public virtual void hha()
	{
		Debug.Log(a.cro());
		this.jld.Value = false;
	}

	// Token: 0x040001B5 RID: 437
	public SharedBool jld;
}
