using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000118 RID: 280
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class GoldTracker : MonoBehaviour
{
	// Token: 0x060014D6 RID: 5334 RVA: 0x000B711C File Offset: 0x000B531C
	public void ckp(int a)
	{
		float time = Time.time;
		this.kfw.Enqueue(new GoldTracker.CoinGain(time, a));
		this.kfx += a;
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x000B714F File Offset: 0x000B534F
	[CompilerGenerated]
	private void ogh(int a)
	{
		this.<kfx>k__BackingField = a;
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x000B7158 File Offset: 0x000B5358
	private void fgt()
	{
		float time = Time.time;
		while (this.kfw.Count > 0 && time - this.kfw.Peek().time > 6545f)
		{
			this.kfx -= this.kfw.Dequeue().amount;
		}
		if (Time.frameCount % -26 == 0)
		{
			this.cko();
		}
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x000B71C1 File Offset: 0x000B53C1
	public void ldi()
	{
		TownMng.kli.townData.coin_per_min = this.kfx;
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060014DA RID: 5338 RVA: 0x000B71D8 File Offset: 0x000B53D8
	// (set) Token: 0x060014E6 RID: 5350 RVA: 0x000B714F File Offset: 0x000B534F
	public int kfx { get; private set; }

	// Token: 0x060014DC RID: 5340 RVA: 0x000B71F4 File Offset: 0x000B53F4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		float time = Time.time;
		while (this.kfw.Count > 0 && time - this.kfw.Peek().time > 60f)
		{
			this.kfx -= this.kfw.Dequeue().amount;
		}
		if (Time.frameCount % 300 == 0)
		{
			this.cko();
		}
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x000B7260 File Offset: 0x000B5460
	public void ise(int a)
	{
		float time = Time.time;
		this.kfw.Enqueue(new GoldTracker.CoinGain(time, a));
		this.kfx += a;
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x000B71C1 File Offset: 0x000B53C1
	public void ltp()
	{
		TownMng.kli.townData.coin_per_min = this.kfx;
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x000B71D8 File Offset: 0x000B53D8
	[CompilerGenerated]
	public int kgq()
	{
		return this.<kfx>k__BackingField;
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x000B71C1 File Offset: 0x000B53C1
	public void lpe()
	{
		TownMng.kli.townData.coin_per_min = this.kfx;
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x000B7294 File Offset: 0x000B5494
	public void mmj(int a)
	{
		float time = Time.time;
		this.kfw.Enqueue(new GoldTracker.CoinGain(time, a));
		this.kfx += a;
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x000B71D8 File Offset: 0x000B53D8
	[CompilerGenerated]
	public int efd()
	{
		return this.<kfx>k__BackingField;
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x000B71C1 File Offset: 0x000B53C1
	public void cko()
	{
		TownMng.kli.townData.coin_per_min = this.kfx;
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x000B72C8 File Offset: 0x000B54C8
	public void oio(int a)
	{
		float time = Time.time;
		this.kfw.Enqueue(new GoldTracker.CoinGain(time, a));
		this.kfx += a;
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x000B71C1 File Offset: 0x000B53C1
	public void brf()
	{
		TownMng.kli.townData.coin_per_min = this.kfx;
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x000B72FC File Offset: 0x000B54FC
	public void har(int a)
	{
		float time = Time.time;
		this.kfw.Enqueue(new GoldTracker.CoinGain(time, a));
		this.kfx += a;
	}

	// Token: 0x0400067C RID: 1660
	private Queue<GoldTracker.CoinGain> kfw = new Queue<GoldTracker.CoinGain>();

	// Token: 0x02000119 RID: 281
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private struct CoinGain
	{
		// Token: 0x060014E8 RID: 5352 RVA: 0x000B732F File Offset: 0x000B552F
		public CoinGain(float time, int amount)
		{
			this.time = time;
			this.amount = amount;
		}

		// Token: 0x0400067E RID: 1662
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float time;

		// Token: 0x0400067F RID: 1663
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int amount;
	}
}
