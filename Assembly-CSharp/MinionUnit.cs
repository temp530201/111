using System;
using OPS.Obfuscator.Attribute;

// Token: 0x020000A5 RID: 165
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class MinionUnit
{
	// Token: 0x06000B6A RID: 2922 RVA: 0x0007F682 File Offset: 0x0007D882
	public void bqu(float a, float b)
	{
		this.hp = a;
		this.attack = b;
	}

	// Token: 0x040003AF RID: 943
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string guid;

	// Token: 0x040003B0 RID: 944
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string minionID;

	// Token: 0x040003B1 RID: 945
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float hp;

	// Token: 0x040003B2 RID: 946
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float attack;
}
