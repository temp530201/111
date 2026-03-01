using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x0200049E RID: 1182
	[Flags]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public enum DetectionMode : uint
	{
		// Token: 0x040016AD RID: 5805
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Object = 1U,
		// Token: 0x040016AE RID: 5806
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		ObjectList = 2U,
		// Token: 0x040016AF RID: 5807
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Tag = 4U,
		// Token: 0x040016B0 RID: 5808
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		LayerMask = 8U
	}
}
