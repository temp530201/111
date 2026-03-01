using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;

// Token: 0x0200004F RID: 79
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTLevelup : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060004E0 RID: 1248 RVA: 0x0002E1AC File Offset: 0x0002C3AC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (this.jib == null)
		{
			this.jib = base.GetComponent<HeroManager>();
		}
		this.jic = false;
		this.jid = false;
		if (FXController.ntt != null && this.jib != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_lvup, this.jib.bubbleAnchor, 15f);
			this.jid = true;
		}
		if (this.jib != null)
		{
			this.jib.AnimatorHelp.dsv(a.cgo(), new global::System.Action(this.bdo), true);
		}
		if (this.jib != null && this.jib.heroUnit.isChild)
		{
			this.jic = true;
		}
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0002E27F File Offset: 0x0002C47F
	public virtual void ieo()
	{
		this.jib = null;
		this.jic = false;
		this.jid = false;
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0002E296 File Offset: 0x0002C496
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jib == null)
		{
			return TaskStatus.Failure;
		}
		if (this.jic)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x0002E296 File Offset: 0x0002C496
	public virtual TaskStatus brh()
	{
		if (this.jib == null)
		{
			return TaskStatus.Failure;
		}
		if (this.jic)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0002E2B4 File Offset: 0x0002C4B4
	public virtual void ogq()
	{
		if (this.jib != null && this.jib.GetComponent<BehaviorTree>() != null)
		{
			this.jib.GetComponent<BehaviorTree>().SetVariableValue(a.cgp(), a.cgq());
			return;
		}
		BehaviorTree component = base.GetComponent<BehaviorTree>();
		if (component != null)
		{
			component.SetVariableValue(a.cgr(), a.cgs());
		}
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0002E27F File Offset: 0x0002C47F
	public virtual void otc()
	{
		this.jib = null;
		this.jic = false;
		this.jid = false;
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0002E320 File Offset: 0x0002C520
	public virtual void dmm()
	{
		if (this.jib == null)
		{
			this.jib = base.GetComponent<HeroManager>();
		}
		this.jic = false;
		this.jid = false;
		if (FXController.ntt != null && this.jib != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_lvup, this.jib.bubbleAnchor, 9123f);
			this.jid = true;
		}
		if (this.jib != null)
		{
			this.jib.AnimatorHelp.dsv(a.cgt(), new global::System.Action(this.bdo), true);
		}
		if (this.jib != null && this.jib.heroUnit.isChild)
		{
			this.jic = true;
		}
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x0002E3F3 File Offset: 0x0002C5F3
	[CompilerGenerated]
	private void fjn()
	{
		this.jic = true;
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x0002E3FC File Offset: 0x0002C5FC
	public virtual void fpf()
	{
		if (this.jib != null && this.jib.GetComponent<BehaviorTree>() != null)
		{
			this.jib.GetComponent<BehaviorTree>().SetVariableValue(a.cgu(), a.cgv());
			return;
		}
		BehaviorTree component = base.GetComponent<BehaviorTree>();
		if (component != null)
		{
			component.SetVariableValue(a.cgw(), a.cgx());
		}
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x0002E27F File Offset: 0x0002C47F
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnReset()
	{
		this.jib = null;
		this.jic = false;
		this.jid = false;
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x0002E296 File Offset: 0x0002C496
	public virtual TaskStatus fud()
	{
		if (this.jib == null)
		{
			return TaskStatus.Failure;
		}
		if (this.jic)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x0002E27F File Offset: 0x0002C47F
	public virtual void cgc()
	{
		this.jib = null;
		this.jic = false;
		this.jid = false;
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0002E296 File Offset: 0x0002C496
	public virtual TaskStatus dox()
	{
		if (this.jib == null)
		{
			return TaskStatus.Failure;
		}
		if (this.jic)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0002E468 File Offset: 0x0002C668
	public virtual void mpg()
	{
		if (this.jib == null)
		{
			this.jib = base.GetComponent<HeroManager>();
		}
		this.jic = false;
		this.jid = false;
		if (FXController.ntt != null && this.jib != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_lvup, this.jib.bubbleAnchor, 1576f);
			this.jid = true;
		}
		if (this.jib != null)
		{
			this.jib.AnimatorHelp.dsv(a.cgy(), new global::System.Action(this.bdo), true);
		}
		if (this.jib != null && this.jib.heroUnit.isChild)
		{
			this.jic = true;
		}
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0002E3F3 File Offset: 0x0002C5F3
	[CompilerGenerated]
	private void kyc()
	{
		this.jic = true;
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0002E27F File Offset: 0x0002C47F
	public virtual void cru()
	{
		this.jib = null;
		this.jic = false;
		this.jid = false;
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0002E3F3 File Offset: 0x0002C5F3
	[CompilerGenerated]
	private void bdo()
	{
		this.jic = true;
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x0002E53C File Offset: 0x0002C73C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnEnd()
	{
		if (this.jib != null && this.jib.GetComponent<BehaviorTree>() != null)
		{
			this.jib.GetComponent<BehaviorTree>().SetVariableValue(a.cgl(), a.cgm());
			return;
		}
		BehaviorTree component = base.GetComponent<BehaviorTree>();
		if (component != null)
		{
			component.SetVariableValue(a.cgl(), a.cgm());
		}
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x0002E296 File Offset: 0x0002C496
	public virtual TaskStatus evi()
	{
		if (this.jib == null)
		{
			return TaskStatus.Failure;
		}
		if (this.jic)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Running;
	}

	// Token: 0x04000164 RID: 356
	[Tooltip("HeroManager组件")]
	public HeroManager jib;

	// Token: 0x04000165 RID: 357
	[Tooltip("升级动画是否已完成")]
	private bool jic;

	// Token: 0x04000166 RID: 358
	[Tooltip("是否已播放升级特效")]
	private bool jid;
}
