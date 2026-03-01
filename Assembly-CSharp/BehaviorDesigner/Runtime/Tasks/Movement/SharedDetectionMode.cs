using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x0200049F RID: 1183
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedDetectionMode : SharedVariable<DetectionMode>
	{
		// Token: 0x060048CA RID: 18634 RVA: 0x001C5769 File Offset: 0x001C3969
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedDetectionMode(DetectionMode value)
		{
			return new SharedDetectionMode
			{
				Value = value
			};
		}

		// Token: 0x060048CC RID: 18636 RVA: 0x001C5769 File Offset: 0x001C3969
		public static SharedDetectionMode dao(DetectionMode value)
		{
			return new SharedDetectionMode
			{
				Value = value
			};
		}
	}
}
