using System;
using OPS.Obfuscator.Attribute;

// Token: 0x0200009D RID: 157
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class StatModifier
{
	// Token: 0x06000B1B RID: 2843 RVA: 0x0007E41F File Offset: 0x0007C61F
	public StatModifier(float value, ch source, string sourceId = "")
	{
		this.value = value;
		this.source = source;
		this.sourceId = sourceId;
	}

	// Token: 0x0400039E RID: 926
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float value;

	// Token: 0x0400039F RID: 927
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public ch source;

	// Token: 0x040003A0 RID: 928
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string sourceId;
}
