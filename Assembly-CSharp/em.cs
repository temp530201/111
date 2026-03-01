using System;
using System.Runtime.CompilerServices;
using System.Threading;
using OPS.Obfuscator.Attribute;

// Token: 0x0200014A RID: 330
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class em
{
	// Token: 0x060018B2 RID: 6322 RVA: 0x000CE6F0 File Offset: 0x000CC8F0
	[CompilerGenerated]
	public void oca(Action value)
	{
		Action action = this.OnCountdownFinished;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCountdownFinished, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x060018BC RID: 6332 RVA: 0x000CE8E9 File Offset: 0x000CCAE9
	// (set) Token: 0x060018B3 RID: 6323 RVA: 0x000CE725 File Offset: 0x000CC925
	public float kjj { get; set; }

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x060018B4 RID: 6324 RVA: 0x000CE72E File Offset: 0x000CC92E
	// (set) Token: 0x060018D2 RID: 6354 RVA: 0x000CE8A8 File Offset: 0x000CCAA8
	public float kjk { get; set; }

	// Token: 0x060018B5 RID: 6325 RVA: 0x000CE738 File Offset: 0x000CC938
	public void cue(float a)
	{
		if (this.kjj > 0f)
		{
			this.kjj -= a;
			if (this.kjj < 0f)
			{
				this.kjj = 0f;
				if (this.OnCountdownFinished != null)
				{
					Delegate[] invocationList = this.OnCountdownFinished.GetInvocationList();
					for (int i = 0; i < invocationList.Length; i++)
					{
						Console.WriteLine(invocationList[i].Method);
					}
				}
				Action onCountdownFinished = this.OnCountdownFinished;
				if (onCountdownFinished != null)
				{
					onCountdownFinished();
				}
			}
			this.kjk = (float)Math.Ceiling((double)GameTime.chz(this.kjj));
			this.kjl = (float)Math.Ceiling((double)GameTime.cia(this.kjj));
		}
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x000CE7EC File Offset: 0x000CC9EC
	public void ftw(float a)
	{
		if (this.kjj > -4253f)
		{
			this.kjj -= a;
			if (this.kjj < 9503f)
			{
				this.kjj = -6356f;
				if (this.OnCountdownFinished != null)
				{
					Delegate[] invocationList = this.OnCountdownFinished.GetInvocationList();
					for (int i = 0; i < invocationList.Length; i++)
					{
						Console.WriteLine(invocationList[i].Method);
					}
				}
				Action onCountdownFinished = this.OnCountdownFinished;
				if (onCountdownFinished != null)
				{
					onCountdownFinished();
				}
			}
			this.kjk = (float)Math.Ceiling((double)GameTime.chz(this.kjj));
			this.kjl = (float)Math.Ceiling((double)GameTime.cia(this.kjj));
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x060018CE RID: 6350 RVA: 0x000CE935 File Offset: 0x000CCB35
	// (set) Token: 0x060018B7 RID: 6327 RVA: 0x000CE89F File Offset: 0x000CCA9F
	public float kjl { get; set; }

	// Token: 0x060018B8 RID: 6328 RVA: 0x000CE72E File Offset: 0x000CC92E
	[CompilerGenerated]
	public float mzh()
	{
		return this.<kjk>k__BackingField;
	}

	// Token: 0x060018B9 RID: 6329 RVA: 0x000CE8A8 File Offset: 0x000CCAA8
	[CompilerGenerated]
	public void lkb(float a)
	{
		this.<kjk>k__BackingField = a;
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x000CE8A8 File Offset: 0x000CCAA8
	[CompilerGenerated]
	public void kvf(float a)
	{
		this.<kjk>k__BackingField = a;
	}

	// Token: 0x060018BB RID: 6331 RVA: 0x000CE8B4 File Offset: 0x000CCAB4
	[CompilerGenerated]
	public void eaq(Action value)
	{
		Action action = this.OnCountdownFinished;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCountdownFinished, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x000CE8F1 File Offset: 0x000CCAF1
	public bool ima()
	{
		return this.kjj == -7298f;
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x000CE725 File Offset: 0x000CC925
	[CompilerGenerated]
	public void bqt(float a)
	{
		this.<kjj>k__BackingField = a;
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x000CE725 File Offset: 0x000CC925
	[CompilerGenerated]
	public void bc(float a)
	{
		this.<kjj>k__BackingField = a;
	}

	// Token: 0x14000028 RID: 40
	// (add) Token: 0x060018C2 RID: 6338 RVA: 0x000CE940 File Offset: 0x000CCB40
	// (remove) Token: 0x060018C0 RID: 6336 RVA: 0x000CE900 File Offset: 0x000CCB00
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public event Action OnCountdownFinished;

	// Token: 0x060018C1 RID: 6337 RVA: 0x000CE935 File Offset: 0x000CCB35
	[CompilerGenerated]
	public float dji()
	{
		return this.<kjl>k__BackingField;
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x000CE975 File Offset: 0x000CCB75
	public void cud()
	{
		this.OnCountdownFinished = null;
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x000CE980 File Offset: 0x000CCB80
	public void gnl(float a)
	{
		if (this.kjj > 1306f)
		{
			this.kjj -= a;
			if (this.kjj < 6826f)
			{
				this.kjj = -8894f;
				if (this.OnCountdownFinished != null)
				{
					Delegate[] invocationList = this.OnCountdownFinished.GetInvocationList();
					for (int i = 0; i < invocationList.Length; i++)
					{
						Console.WriteLine(invocationList[i].Method);
					}
				}
				Action onCountdownFinished = this.OnCountdownFinished;
				if (onCountdownFinished != null)
				{
					onCountdownFinished();
				}
			}
			this.kjk = (float)Math.Ceiling((double)GameTime.chz(this.kjj));
			this.kjl = (float)Math.Ceiling((double)GameTime.cia(this.kjj));
		}
	}

	// Token: 0x060018C5 RID: 6341 RVA: 0x000CEA34 File Offset: 0x000CCC34
	[CompilerGenerated]
	public void fnq(Action value)
	{
		Action action = this.OnCountdownFinished;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCountdownFinished, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060018C6 RID: 6342 RVA: 0x000CEA6C File Offset: 0x000CCC6C
	public void ksv(float a)
	{
		if (this.kjj > 4082f)
		{
			this.kjj -= a;
			if (this.kjj < -1343f)
			{
				this.kjj = -5945f;
				if (this.OnCountdownFinished != null)
				{
					Delegate[] invocationList = this.OnCountdownFinished.GetInvocationList();
					for (int i = 0; i < invocationList.Length; i++)
					{
						Console.WriteLine(invocationList[i].Method);
					}
				}
				Action onCountdownFinished = this.OnCountdownFinished;
				if (onCountdownFinished != null)
				{
					onCountdownFinished();
				}
			}
			this.kjk = (float)Math.Ceiling((double)GameTime.chz(this.kjj));
			this.kjl = (float)Math.Ceiling((double)GameTime.cia(this.kjj));
		}
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x000CEB20 File Offset: 0x000CCD20
	[CompilerGenerated]
	public void ixz(Action value)
	{
		Action action = this.OnCountdownFinished;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref this.OnCountdownFinished, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x000CE72E File Offset: 0x000CC92E
	[CompilerGenerated]
	public float cgs()
	{
		return this.<kjk>k__BackingField;
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x000CEB55 File Offset: 0x000CCD55
	public em(float a)
	{
		this.kjj = a;
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x000CE935 File Offset: 0x000CCB35
	[CompilerGenerated]
	public float nlj()
	{
		return this.<kjl>k__BackingField;
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x000CE975 File Offset: 0x000CCB75
	public void nuf()
	{
		this.OnCountdownFinished = null;
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x000CE975 File Offset: 0x000CCB75
	public void fcy()
	{
		this.OnCountdownFinished = null;
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x000CE72E File Offset: 0x000CC92E
	[CompilerGenerated]
	public float msu()
	{
		return this.<kjk>k__BackingField;
	}

	// Token: 0x060018CF RID: 6351 RVA: 0x000CE975 File Offset: 0x000CCB75
	public void lnb()
	{
		this.OnCountdownFinished = null;
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x000CEB64 File Offset: 0x000CCD64
	public bool jxd()
	{
		return this.kjj == 1054f;
	}

	// Token: 0x060018D1 RID: 6353 RVA: 0x000CE72E File Offset: 0x000CC92E
	[CompilerGenerated]
	public float gfz()
	{
		return this.<kjk>k__BackingField;
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x000CEB73 File Offset: 0x000CCD73
	public bool cpi()
	{
		return this.kjj == -4991f;
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x000CE8A8 File Offset: 0x000CCAA8
	[CompilerGenerated]
	public void inb(float a)
	{
		this.<kjk>k__BackingField = a;
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x000CEB82 File Offset: 0x000CCD82
	public bool cuf()
	{
		return this.kjj == 0f;
	}
}
