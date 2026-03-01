using System;
using OPS.Obfuscator.Attribute;

// Token: 0x02000121 RID: 289
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class PnDecorateData
{
	// Token: 0x0600155F RID: 5471 RVA: 0x000B89B2 File Offset: 0x000B6BB2
	public void imb()
	{
		this.lv = 1;
		this.c_tablet = 0;
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06001560 RID: 5472 RVA: 0x000B89C4 File Offset: 0x000B6BC4
	public int nui
	{
		get
		{
			return int.Parse(jj.fry((this.lv - 1).ToString()).lrg);
		}
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x000B89F0 File Offset: 0x000B6BF0
	public void mdw()
	{
		this.lv++;
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x000B89B2 File Offset: 0x000B6BB2
	public void cmd()
	{
		this.lv = 1;
		this.c_tablet = 0;
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x000B89B2 File Offset: 0x000B6BB2
	public void nfj()
	{
		this.lv = 1;
		this.c_tablet = 0;
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x000B8A00 File Offset: 0x000B6C00
	public int ley()
	{
		return int.Parse(jj.fry((this.lv - 1).ToString()).lrg);
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x000B8A2C File Offset: 0x000B6C2C
	public int dda()
	{
		return int.Parse(jj.fry((this.lv - 1).ToString()).lrg);
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x000B89B2 File Offset: 0x000B6BB2
	public void ces()
	{
		this.lv = 1;
		this.c_tablet = 0;
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x000B89F0 File Offset: 0x000B6BF0
	public void cme()
	{
		this.lv++;
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x000B8A58 File Offset: 0x000B6C58
	public int dwv()
	{
		return int.Parse(jj.fry((this.lv - 1).ToString()).lrg);
	}

	// Token: 0x040006A3 RID: 1699
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int lv;

	// Token: 0x040006A4 RID: 1700
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int c_tablet;
}
