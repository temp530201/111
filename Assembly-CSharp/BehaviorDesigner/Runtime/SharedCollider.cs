using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000285 RID: 645
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedCollider : SharedVariable<Collider>
	{
		// Token: 0x06003575 RID: 13685 RVA: 0x00197B72 File Offset: 0x00195D72
		public static SharedCollider mpn(Collider value)
		{
			return new SharedCollider
			{
				mValue = value
			};
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x00197B72 File Offset: 0x00195D72
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedCollider(Collider value)
		{
			return new SharedCollider
			{
				mValue = value
			};
		}
	}
}
