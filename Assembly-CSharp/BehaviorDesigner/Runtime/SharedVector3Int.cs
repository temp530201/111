using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000299 RID: 665
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedVector3Int : SharedVariable<Vector3Int>
	{
		// Token: 0x060035C5 RID: 13765 RVA: 0x00197D40 File Offset: 0x00195F40
		public static SharedVector3Int dgl(Vector3Int value)
		{
			return new SharedVector3Int
			{
				mValue = value
			};
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x00197D40 File Offset: 0x00195F40
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedVector3Int(Vector3Int value)
		{
			return new SharedVector3Int
			{
				mValue = value
			};
		}
	}
}
