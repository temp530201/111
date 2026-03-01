using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000283 RID: 643
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedBehaviour : SharedVariable<Behaviour>
	{
		// Token: 0x0600356D RID: 13677 RVA: 0x00197B4E File Offset: 0x00195D4E
		public static SharedBehaviour dnw(Behaviour value)
		{
			return new SharedBehaviour
			{
				mValue = value
			};
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x00197B4E File Offset: 0x00195D4E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static explicit operator SharedBehaviour(Behaviour value)
		{
			return new SharedBehaviour
			{
				mValue = value
			};
		}
	}
}
