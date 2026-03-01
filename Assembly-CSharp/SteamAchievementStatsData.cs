using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;

// Token: 0x0200018D RID: 397
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class SteamAchievementStatsData
{
	// Token: 0x06001F0B RID: 7947 RVA: 0x000FCC95 File Offset: 0x000FAE95
	public SteamAchievementStatsData()
	{
		this.intStats = new Dictionary<string, int>();
		this.floatStats = new Dictionary<string, float>();
		this.boolStats = new Dictionary<string, bool>();
	}

	// Token: 0x0400094C RID: 2380
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, int> intStats;

	// Token: 0x0400094D RID: 2381
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, float> floatStats;

	// Token: 0x0400094E RID: 2382
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, bool> boolStats;
}
