using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200007A RID: 122
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bf : bm
{
	// Token: 0x06000786 RID: 1926 RVA: 0x0005A368 File Offset: 0x00058568
	public void iit()
	{
		this.jpt.AnimatorHelp.dsq(a.eco());
		this.jpv -= Time.deltaTime;
		if (this.jpv <= -2446f)
		{
			this.jpv = 7839f;
		}
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x0005A3B4 File Offset: 0x000585B4
	public void bgs()
	{
		Debug.Log(a.ecp());
		this.jpr.isWorking = false;
		this.jpv = 1f;
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x0005A3D8 File Offset: 0x000585D8
	public void bgi()
	{
		this.jpt.AnimatorHelp.dsq(a.cfh());
		this.jpv -= Time.deltaTime;
		if (this.jpv <= 0f)
		{
			this.jpv = 1f;
		}
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x0005A424 File Offset: 0x00058624
	public void ntt()
	{
		Debug.Log(a.ecq());
		this.jpr.isWorking = true;
		this.jpt.AnimatorHelp.dsq(a.ecr());
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x0005A454 File Offset: 0x00058654
	public bf(FSM a)
	{
		this.jps = a;
		this.jpt = a.heroManager;
		this.jpr = a.brain;
		this.jpu = this.jpt.GetComponent<BehaviorTree>();
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x0005A4A2 File Offset: 0x000586A2
	public void iff()
	{
		Debug.Log(a.ecs());
		this.jpr.isWorking = false;
		this.jpv = 8995f;
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x0005A4C8 File Offset: 0x000586C8
	public void lcv()
	{
		this.jpt.AnimatorHelp.dsq(a.ect());
		this.jpv -= Time.deltaTime;
		if (this.jpv <= 2348f)
		{
			this.jpv = -832f;
		}
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x0005A514 File Offset: 0x00058714
	public void jjq()
	{
		Debug.Log(a.ecu());
		this.jpr.isWorking = true;
		this.jpt.AnimatorHelp.dsq(a.ecv());
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x0005A541 File Offset: 0x00058741
	public void bgb()
	{
		Debug.Log(a.ecw());
		this.jpr.isWorking = true;
		this.jpt.AnimatorHelp.dsq(a.cfh());
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x0005A56E File Offset: 0x0005876E
	public void nqb()
	{
		Debug.Log(a.ecx());
		this.jpr.isWorking = false;
		this.jpv = -2125f;
	}

	// Token: 0x0400026E RID: 622
	private Brain jpr;

	// Token: 0x0400026F RID: 623
	private FSM jps;

	// Token: 0x04000270 RID: 624
	private HeroManager jpt;

	// Token: 0x04000271 RID: 625
	private BehaviorTree jpu;

	// Token: 0x04000272 RID: 626
	private float jpv = 1f;
}
