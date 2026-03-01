using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200028C RID: 652
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedLayerMask : SharedVariable<LayerMask>
	{
		// Token: 0x06003590 RID: 13712 RVA: 0x00197C1F File Offset: 0x00195E1F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedLayerMask(LayerMask value)
		{
			return new SharedLayerMask
			{
				Value = value
			};
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x00197C1F File Offset: 0x00195E1F
		public static SharedLayerMask bam(LayerMask value)
		{
			return new SharedLayerMask
			{
				Value = value
			};
		}
	}
}
