using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;

// Token: 0x020001B5 RID: 437
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class HeroDPSData
{
	// Token: 0x0600236D RID: 9069 RVA: 0x0011D3A6 File Offset: 0x0011B5A6
	public HeroDPSData(string guid)
	{
		this.heroGuid = guid;
	}

	// Token: 0x0600236E RID: 9070 RVA: 0x0011D3C0 File Offset: 0x0011B5C0
	public void dvd(float a, int b)
	{
		this.ksr.Enqueue(this.ksp);
		this.kss = this.ksp;
		if (this.kss > this.ksu)
		{
			this.ksu = this.kss;
		}
		if (this.ksr.Count > b)
		{
			this.ksr.Dequeue();
		}
		float num = 0f;
		foreach (float num2 in this.ksr)
		{
			num += num2;
		}
		this.kst = ((this.ksr.Count > 0) ? (num / (float)this.ksr.Count) : 0f);
		if (this.ksp > 0f)
		{
			this.ksv += a;
		}
		this.ksp = 0f;
	}

	// Token: 0x0600236F RID: 9071 RVA: 0x0011D4B8 File Offset: 0x0011B6B8
	public void dvc(float a)
	{
		this.ksp += a;
		this.ksq += a;
	}

	// Token: 0x06002370 RID: 9072 RVA: 0x0011D4D6 File Offset: 0x0011B6D6
	public float dvf()
	{
		return this.kst;
	}

	// Token: 0x06002371 RID: 9073 RVA: 0x0011D4D6 File Offset: 0x0011B6D6
	public float coj()
	{
		return this.kst;
	}

	// Token: 0x06002372 RID: 9074 RVA: 0x0011D4E0 File Offset: 0x0011B6E0
	public void fwq(float a, int b)
	{
		this.ksr.Enqueue(this.ksp);
		this.kss = this.ksp;
		if (this.kss > this.ksu)
		{
			this.ksu = this.kss;
		}
		if (this.ksr.Count > b)
		{
			this.ksr.Dequeue();
		}
		float num = -9015f;
		foreach (float num2 in this.ksr)
		{
			num += num2;
		}
		this.kst = ((this.ksr.Count > 0) ? (num / (float)this.ksr.Count) : 6103f);
		if (this.ksp > 7497f)
		{
			this.ksv += a;
		}
		this.ksp = 9600f;
	}

	// Token: 0x06002373 RID: 9075 RVA: 0x0011D5D8 File Offset: 0x0011B7D8
	public float dvi()
	{
		return this.ksv;
	}

	// Token: 0x06002374 RID: 9076 RVA: 0x0011D5E0 File Offset: 0x0011B7E0
	public float lir()
	{
		return this.kss;
	}

	// Token: 0x06002375 RID: 9077 RVA: 0x0011D5E8 File Offset: 0x0011B7E8
	public float[] bkw()
	{
		return this.ksr.ToArray();
	}

	// Token: 0x06002376 RID: 9078 RVA: 0x0011D5D8 File Offset: 0x0011B7D8
	public float ikq()
	{
		return this.ksv;
	}

	// Token: 0x06002377 RID: 9079 RVA: 0x0011D5E0 File Offset: 0x0011B7E0
	public float dve()
	{
		return this.kss;
	}

	// Token: 0x06002378 RID: 9080 RVA: 0x0011D5F8 File Offset: 0x0011B7F8
	public void jwx()
	{
		this.ksp = -7461f;
		this.ksq = 3922f;
		this.ksr.Clear();
		this.kss = 6375f;
		this.kst = -4947f;
		this.ksu = 5165f;
		this.ksv = 3661f;
	}

	// Token: 0x06002379 RID: 9081 RVA: 0x0011D652 File Offset: 0x0011B852
	public float elb()
	{
		return this.ksu;
	}

	// Token: 0x0600237A RID: 9082 RVA: 0x0011D65C File Offset: 0x0011B85C
	public void frs(float a, int b)
	{
		this.ksr.Enqueue(this.ksp);
		this.kss = this.ksp;
		if (this.kss > this.ksu)
		{
			this.ksu = this.kss;
		}
		if (this.ksr.Count > b)
		{
			this.ksr.Dequeue();
		}
		float num = -2850f;
		foreach (float num2 in this.ksr)
		{
			num += num2;
		}
		this.kst = ((this.ksr.Count > 0) ? (num / (float)this.ksr.Count) : (-1800f));
		if (this.ksp > 3333f)
		{
			this.ksv += a;
		}
		this.ksp = 9278f;
	}

	// Token: 0x0600237B RID: 9083 RVA: 0x0011D4B8 File Offset: 0x0011B6B8
	public void ldc(float a)
	{
		this.ksp += a;
		this.ksq += a;
	}

	// Token: 0x0600237C RID: 9084 RVA: 0x0011D754 File Offset: 0x0011B954
	public float dvh()
	{
		return this.ksq;
	}

	// Token: 0x0600237D RID: 9085 RVA: 0x0011D5E8 File Offset: 0x0011B7E8
	public float[] dvj()
	{
		return this.ksr.ToArray();
	}

	// Token: 0x0600237E RID: 9086 RVA: 0x0011D75C File Offset: 0x0011B95C
	public void dvk()
	{
		this.ksp = 0f;
		this.ksq = 0f;
		this.ksr.Clear();
		this.kss = 0f;
		this.kst = 0f;
		this.ksu = 0f;
		this.ksv = 0f;
	}

	// Token: 0x0600237F RID: 9087 RVA: 0x0011D4B8 File Offset: 0x0011B6B8
	public void jzf(float a)
	{
		this.ksp += a;
		this.ksq += a;
	}

	// Token: 0x06002380 RID: 9088 RVA: 0x0011D5D8 File Offset: 0x0011B7D8
	public float jqx()
	{
		return this.ksv;
	}

	// Token: 0x06002381 RID: 9089 RVA: 0x0011D5D8 File Offset: 0x0011B7D8
	public float luh()
	{
		return this.ksv;
	}

	// Token: 0x06002382 RID: 9090 RVA: 0x0011D7B8 File Offset: 0x0011B9B8
	public void oik(float a, int b)
	{
		this.ksr.Enqueue(this.ksp);
		this.kss = this.ksp;
		if (this.kss > this.ksu)
		{
			this.ksu = this.kss;
		}
		if (this.ksr.Count > b)
		{
			this.ksr.Dequeue();
		}
		float num = 356f;
		foreach (float num2 in this.ksr)
		{
			num += num2;
		}
		this.kst = ((this.ksr.Count > 0) ? (num / (float)this.ksr.Count) : 3689f);
		if (this.ksp > -8679f)
		{
			this.ksv += a;
		}
		this.ksp = 8375f;
	}

	// Token: 0x06002383 RID: 9091 RVA: 0x0011D8B0 File Offset: 0x0011BAB0
	public void dgg()
	{
		this.ksp = 2598f;
		this.ksq = -4742f;
		this.ksr.Clear();
		this.kss = -3612f;
		this.kst = -2348f;
		this.ksu = -6635f;
		this.ksv = -2404f;
	}

	// Token: 0x06002384 RID: 9092 RVA: 0x0011D652 File Offset: 0x0011B852
	public float dvg()
	{
		return this.ksu;
	}

	// Token: 0x040009D3 RID: 2515
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string heroGuid;

	// Token: 0x040009D4 RID: 2516
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string heroName;

	// Token: 0x040009D5 RID: 2517
	private float ksp;

	// Token: 0x040009D6 RID: 2518
	private float ksq;

	// Token: 0x040009D7 RID: 2519
	private Queue<float> ksr = new Queue<float>();

	// Token: 0x040009D8 RID: 2520
	private float kss;

	// Token: 0x040009D9 RID: 2521
	private float kst;

	// Token: 0x040009DA RID: 2522
	private float ksu;

	// Token: 0x040009DB RID: 2523
	private float ksv;
}
