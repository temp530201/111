using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;

// Token: 0x0200018C RID: 396
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class ActivityEventSaveData
{
	// Token: 0x06001F0A RID: 7946 RVA: 0x000FCC40 File Offset: 0x000FAE40
	public ActivityEventSaveData()
	{
		this.eventDict = new Dictionary<string, ActivityEventUnit>();
		this.BurningLegionTimer = 0f;
		this.HeroicSpiritTimer = 0f;
		this.DemonGiftTimer = 0f;
		this.CoinRainTimer = 0f;
		this.CoinRainGloryTimer = 0f;
	}

	// Token: 0x04000946 RID: 2374
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, ActivityEventUnit> eventDict;

	// Token: 0x04000947 RID: 2375
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float BurningLegionTimer;

	// Token: 0x04000948 RID: 2376
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float HeroicSpiritTimer;

	// Token: 0x04000949 RID: 2377
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float DemonGiftTimer;

	// Token: 0x0400094A RID: 2378
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float CoinRainTimer;

	// Token: 0x0400094B RID: 2379
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float CoinRainGloryTimer;
}
