using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;

// Token: 0x02000075 RID: 117
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class ba : bm
{
	// Token: 0x0600073A RID: 1850 RVA: 0x00053FBF File Offset: 0x000521BF
	public void iqz()
	{
		this.joc.isWorking = false;
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x00053FD0 File Offset: 0x000521D0
	public void cyl()
	{
		this.joc.isWorking = true;
		FXController.ntt.chc(FXController.ntt.fx_lvup, this.joe.GetComponent<HeroManager>().bubbleAnchor);
		this.joe.AnimatorHelp.dsv(a.dxt(), new Action(this.bhi), true);
		if (this.joe.heroUnit.isChild)
		{
			this.joe.fsm.bga(m.patrol);
		}
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void bgi()
	{
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x00053FBF File Offset: 0x000521BF
	public void bgs()
	{
		this.joc.isWorking = false;
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x00054054 File Offset: 0x00052254
	[CompilerGenerated]
	private void bhi()
	{
		if (this.joe.GetComponent<HeroManager>().fsm.currentState == this.joe.GetComponent<HeroManager>().fsm.states[m.levelup])
		{
			this.joe.fsm.bga(m.patrol);
		}
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void khy()
	{
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void eur()
	{
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x000540A4 File Offset: 0x000522A4
	public ba(FSM a)
	{
		this.jod = a;
		this.joe = a.heroManager;
		this.joc = a.brain;
		this.jof = this.joe.GetComponent<BehaviorTree>();
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x000540DC File Offset: 0x000522DC
	public void bgb()
	{
		this.joc.isWorking = true;
		FXController.ntt.chc(FXController.ntt.fx_lvup, this.joe.GetComponent<HeroManager>().bubbleAnchor);
		this.joe.AnimatorHelp.dsv(a.cgo(), new Action(this.bhi), true);
		if (this.joe.heroUnit.isChild)
		{
			this.joe.fsm.bga(m.patrol);
		}
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x00054160 File Offset: 0x00052360
	[CompilerGenerated]
	private void fo()
	{
		if (this.joe.GetComponent<HeroManager>().fsm.currentState == this.joe.GetComponent<HeroManager>().fsm.states[m.levelup])
		{
			this.joe.fsm.bga(m.patrol);
		}
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x000541B0 File Offset: 0x000523B0
	[CompilerGenerated]
	private void ion()
	{
		if (this.joe.GetComponent<HeroManager>().fsm.currentState == this.joe.GetComponent<HeroManager>().fsm.states[m.levelup])
		{
			this.joe.fsm.bga(m.patrol);
		}
	}

	// Token: 0x04000245 RID: 581
	private Brain joc;

	// Token: 0x04000246 RID: 582
	private FSM jod;

	// Token: 0x04000247 RID: 583
	private HeroManager joe;

	// Token: 0x04000248 RID: 584
	private BehaviorTree jof;

	// Token: 0x04000249 RID: 585
	private float jog;
}
