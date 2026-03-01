using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;

// Token: 0x0200004B RID: 75
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTGrab : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060004AE RID: 1198 RVA: 0x0002D21C File Offset: 0x0002B41C
	public virtual TaskStatus gef()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cff());
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfg());
		}
		if (!base.GetComponent<HeroManager>().isGrab && base.GetComponent<HeroManager>().isGround)
		{
			if (base.GetComponent<HeroManager>().heroUnit.isChild)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.child);
			}
			else
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x0002D2BC File Offset: 0x0002B4BC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bsg());
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfh());
		}
		if (!base.GetComponent<HeroManager>().isGrab && base.GetComponent<HeroManager>().isGround)
		{
			if (base.GetComponent<HeroManager>().heroUnit.isChild)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.child);
			}
			else
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x0002D35C File Offset: 0x0002B55C
	public virtual TaskStatus mkc()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfi());
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfj());
		}
		if (!base.GetComponent<HeroManager>().isGrab && base.GetComponent<HeroManager>().isGround)
		{
			if (base.GetComponent<HeroManager>().heroUnit.isChild)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.child);
			}
			else
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void cvd()
	{
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0002D3FC File Offset: 0x0002B5FC
	public virtual TaskStatus lkh()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfk());
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfl());
		}
		if (!base.GetComponent<HeroManager>().isGrab && base.GetComponent<HeroManager>().isGround)
		{
			if (base.GetComponent<HeroManager>().heroUnit.isChild)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.child);
			}
			else
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void gea()
	{
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0002D49C File Offset: 0x0002B69C
	public virtual TaskStatus dcz()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfm());
		}
		else
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfn());
		}
		if (!base.GetComponent<HeroManager>().isGrab && base.GetComponent<HeroManager>().isGround)
		{
			if (base.GetComponent<HeroManager>().heroUnit.isChild)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.child);
			}
			else
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}
}
