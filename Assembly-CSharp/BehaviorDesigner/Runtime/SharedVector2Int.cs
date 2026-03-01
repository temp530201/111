using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000297 RID: 663
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedVector2Int : SharedVariable<Vector2Int>
	{
		// Token: 0x060035BD RID: 13757 RVA: 0x00197D14 File Offset: 0x00195F14
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedVector2Int(Vector2Int value)
		{
			return new SharedVector2Int
			{
				mValue = value
			};
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x00197D14 File Offset: 0x00195F14
		public static SharedVector2Int ebv(Vector2Int value)
		{
			return new SharedVector2Int
			{
				mValue = value
			};
		}
	}
}
