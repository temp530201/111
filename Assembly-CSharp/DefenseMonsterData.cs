using System;
using OPS.Obfuscator.Attribute;

// Token: 0x02000100 RID: 256
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class DefenseMonsterData
{
	// Token: 0x0600133E RID: 4926 RVA: 0x000AEB14 File Offset: 0x000ACD14
	public DefenseMonsterData(string monster_id, string level, string weight)
	{
		this.monster_id = monster_id;
		this.level = level;
		this.weight = weight;
	}

	// Token: 0x040005C5 RID: 1477
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string monster_id;

	// Token: 0x040005C6 RID: 1478
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string level;

	// Token: 0x040005C7 RID: 1479
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string weight;
}
