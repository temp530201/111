using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

// Token: 0x02000077 RID: 119
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bc : bm
{
	// Token: 0x0600074F RID: 1871 RVA: 0x0005507C File Offset: 0x0005327C
	public void huj()
	{
		if (this.jop.heroUnit.isChild)
		{
			this.jop.AnimatorHelp.dsq(a.dyn());
		}
		else
		{
			this.jop.AnimatorHelp.dsq(a.dyo());
		}
		if (!this.jop.isGrab && this.jop.isGround)
		{
			if (this.jop.heroUnit.isChild)
			{
				this.joo.bga(m.child);
				return;
			}
			this.joo.bga(m.patrol);
		}
	}

	// Token: 0x06000750 RID: 1872 RVA: 0x0005510C File Offset: 0x0005330C
	public void dbz()
	{
		this.jon.isWorking = true;
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x0005510C File Offset: 0x0005330C
	public void bgb()
	{
		this.jon.isWorking = true;
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x0005511A File Offset: 0x0005331A
	public bc(FSM a)
	{
		this.joo = a;
		this.jop = a.heroManager;
		this.jon = a.brain;
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x00055144 File Offset: 0x00053344
	public void bgi()
	{
		if (this.jop.heroUnit.isChild)
		{
			this.jop.AnimatorHelp.dsq(a.bsg());
		}
		else
		{
			this.jop.AnimatorHelp.dsq(a.cfh());
		}
		if (!this.jop.isGrab && this.jop.isGround)
		{
			if (this.jop.heroUnit.isChild)
			{
				this.joo.bga(m.child);
				return;
			}
			this.joo.bga(m.patrol);
		}
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x000551D4 File Offset: 0x000533D4
	public void bgs()
	{
		this.jon.isWorking = false;
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x000551E4 File Offset: 0x000533E4
	public void hhk()
	{
		if (this.jop.heroUnit.isChild)
		{
			this.jop.AnimatorHelp.dsq(a.dyp());
		}
		else
		{
			this.jop.AnimatorHelp.dsq(a.dyq());
		}
		if (!this.jop.isGrab && this.jop.isGround)
		{
			if (this.jop.heroUnit.isChild)
			{
				this.joo.bga(m.child);
				return;
			}
			this.joo.bga(m.patrol);
		}
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x000551D4 File Offset: 0x000533D4
	public void bpt()
	{
		this.jon.isWorking = false;
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x000551D4 File Offset: 0x000533D4
	public void cfj()
	{
		this.jon.isWorking = false;
	}

	// Token: 0x04000250 RID: 592
	private Brain jon;

	// Token: 0x04000251 RID: 593
	private FSM joo;

	// Token: 0x04000252 RID: 594
	private HeroManager jop;
}
