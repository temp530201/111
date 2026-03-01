using System;
using OPS.Obfuscator.Attribute;

// Token: 0x02000089 RID: 137
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bu : bm
{
	// Token: 0x06000867 RID: 2151 RVA: 0x00068897 File Offset: 0x00066A97
	public void bch()
	{
		this.jst.isWorking = true;
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void lbv()
	{
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x000688A5 File Offset: 0x00066AA5
	public bu(MonsterFSM a)
	{
		this.jsu = a;
		this.jsv = a.monsterManager;
		this.jst = a.brain;
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x000688CC File Offset: 0x00066ACC
	public void maa()
	{
		this.jst.isWorking = false;
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x00068897 File Offset: 0x00066A97
	public void gvi()
	{
		this.jst.isWorking = true;
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void jaw()
	{
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x00068897 File Offset: 0x00066A97
	public void bgb()
	{
		this.jst.isWorking = true;
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x000688CC File Offset: 0x00066ACC
	public void bgs()
	{
		this.jst.isWorking = false;
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void oaa()
	{
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x000688CC File Offset: 0x00066ACC
	public void odt()
	{
		this.jst.isWorking = false;
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void bgi()
	{
	}

	// Token: 0x040002DE RID: 734
	private MonsterBrain jst;

	// Token: 0x040002DF RID: 735
	private MonsterFSM jsu;

	// Token: 0x040002E0 RID: 736
	private MonsterManager jsv;

	// Token: 0x040002E1 RID: 737
	private float jsw;
}
