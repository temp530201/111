using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000291 RID: 657
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedRect : SharedVariable<Rect>
	{
		// Token: 0x060035A0 RID: 13728 RVA: 0x00197C85 File Offset: 0x00195E85
		public static SharedRect dqg(Rect value)
		{
			return new SharedRect
			{
				mValue = value
			};
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x00197C85 File Offset: 0x00195E85
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedRect(Rect value)
		{
			return new SharedRect
			{
				mValue = value
			};
		}
	}
}
