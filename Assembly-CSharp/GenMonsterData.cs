using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200011A RID: 282
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class GenMonsterData
{
	// Token: 0x060014E9 RID: 5353 RVA: 0x000B733F File Offset: 0x000B553F
	public int kws()
	{
		return int.Parse(kc.gbl()[this.level].lvn);
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x000B735B File Offset: 0x000B555B
	public void cku()
	{
		this.level++;
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x000B736B File Offset: 0x000B556B
	public float jkw()
	{
		return float.Parse(kc.gbl()[this.level].lvp);
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x000B7387 File Offset: 0x000B5587
	public void mkt()
	{
		this.current_progress_time = 9563f;
		this.total_time = -2718f;
		this.gen_count_remain = 3;
		this.level = 0;
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x000B73B0 File Offset: 0x000B55B0
	public void eck()
	{
		if (!MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.current_progress_time += Time.deltaTime * this.nub;
			if (this.current_progress_time >= this.total_time)
			{
				if (this.gen_count_remain < this.nua)
				{
					this.gen_count_remain++;
					this.current_progress_time = 7152f;
					return;
				}
				this.gen_count_remain = this.nua;
				this.current_progress_time = this.total_time;
			}
		}
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x000B7435 File Offset: 0x000B5635
	public void olj()
	{
		this.current_progress_time = 3325f;
		this.total_time = 3492f;
		this.gen_count_remain = 3;
		this.level = 0;
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x000B745B File Offset: 0x000B565B
	public void kja()
	{
		this.current_progress_time = -1109f;
		this.total_time = 9470f;
		this.gen_count_remain = 3;
		this.level = 0;
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060014F1 RID: 5361 RVA: 0x000B733F File Offset: 0x000B553F
	public int nua
	{
		get
		{
			return int.Parse(kc.gbl()[this.level].lvn);
		}
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x000B7484 File Offset: 0x000B5684
	public void dce()
	{
		if (!MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.current_progress_time += Time.deltaTime * this.nub;
			if (this.current_progress_time >= this.total_time)
			{
				if (this.gen_count_remain < this.nua)
				{
					this.gen_count_remain++;
					this.current_progress_time = -6958f;
					return;
				}
				this.gen_count_remain = this.nua;
				this.current_progress_time = this.total_time;
			}
		}
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x000B750C File Offset: 0x000B570C
	public void ckt()
	{
		if (!MenuDataManager.kfu.autoGenMonsterData.is_auto_gen_mode)
		{
			this.current_progress_time += Time.deltaTime * this.nub;
			if (this.current_progress_time >= this.total_time)
			{
				if (this.gen_count_remain < this.nua)
				{
					this.gen_count_remain++;
					this.current_progress_time = 0f;
					return;
				}
				this.gen_count_remain = this.nua;
				this.current_progress_time = this.total_time;
			}
		}
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x000B736B File Offset: 0x000B556B
	public float nxs()
	{
		return float.Parse(kc.gbl()[this.level].lvp);
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x000B735B File Offset: 0x000B555B
	public void clg()
	{
		this.level++;
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060014F6 RID: 5366 RVA: 0x000B736B File Offset: 0x000B556B
	public float nub
	{
		get
		{
			return float.Parse(kc.gbl()[this.level].lvp);
		}
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x000B7591 File Offset: 0x000B5791
	public void cks()
	{
		this.current_progress_time = 119f;
		this.total_time = 120f;
		this.gen_count_remain = 3;
		this.level = 0;
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x000B75B7 File Offset: 0x000B57B7
	public void blb()
	{
		this.current_progress_time = 2335f;
		this.total_time = 2834f;
		this.gen_count_remain = 3;
		this.level = 0;
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x000B736B File Offset: 0x000B556B
	public float bde()
	{
		return float.Parse(kc.gbl()[this.level].lvp);
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x000B735B File Offset: 0x000B555B
	public void dns()
	{
		this.level++;
	}

	// Token: 0x04000680 RID: 1664
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int level;

	// Token: 0x04000681 RID: 1665
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float current_progress_time;

	// Token: 0x04000682 RID: 1666
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float total_time;

	// Token: 0x04000683 RID: 1667
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int gen_count_remain;
}
