using System;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;

// Token: 0x0200004D RID: 77
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTIsAttackType : Conditional
{
	// Token: 0x060004CA RID: 1226 RVA: 0x0002DE41 File Offset: 0x0002C041
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (this.jhy == null)
		{
			this.jhy = base.GetComponent<HeroManager>();
		}
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x0002DE5D File Offset: 0x0002C05D
	public virtual void nca()
	{
		this.jhx = cb.melee;
		this.jhy = null;
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x0002DE6D File Offset: 0x0002C06D
	public virtual TaskStatus kpo()
	{
		if (!(this.jhy != null))
		{
			return TaskStatus.Failure;
		}
		if (this.jhy.attackType != this.jhx)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0002DE5D File Offset: 0x0002C05D
	public virtual void dmt()
	{
		this.jhx = cb.melee;
		this.jhy = null;
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0002DE5D File Offset: 0x0002C05D
	public virtual void haf()
	{
		this.jhx = cb.melee;
		this.jhy = null;
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x0002DE5D File Offset: 0x0002C05D
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnReset()
	{
		this.jhx = cb.melee;
		this.jhy = null;
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0002DE6D File Offset: 0x0002C06D
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (!(this.jhy != null))
		{
			return TaskStatus.Failure;
		}
		if (this.jhy.attackType != this.jhx)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x0002DE6D File Offset: 0x0002C06D
	public virtual TaskStatus dsd()
	{
		if (!(this.jhy != null))
		{
			return TaskStatus.Failure;
		}
		if (this.jhy.attackType != this.jhx)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x0002DE5D File Offset: 0x0002C05D
	public virtual void gek()
	{
		this.jhx = cb.melee;
		this.jhy = null;
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x0002DE6D File Offset: 0x0002C06D
	public virtual TaskStatus mfp()
	{
		if (!(this.jhy != null))
		{
			return TaskStatus.Failure;
		}
		if (this.jhy.attackType != this.jhx)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x04000160 RID: 352
	[Tooltip("要检查的攻击类型")]
	public cb jhx;

	// Token: 0x04000161 RID: 353
	[Tooltip("HeroManager组件")]
	public HeroManager jhy;
}
