using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000296 RID: 662
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedVector2 : SharedVariable<Vector2>
	{
		// Token: 0x060035B8 RID: 13752 RVA: 0x00197CFE File Offset: 0x00195EFE
		public static SharedVector2 cyv(Vector2 value)
		{
			return new SharedVector2
			{
				mValue = value
			};
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x00197CFE File Offset: 0x00195EFE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedVector2(Vector2 value)
		{
			return new SharedVector2
			{
				mValue = value
			};
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x00197CFE File Offset: 0x00195EFE
		public static SharedVector2 osk(Vector2 value)
		{
			return new SharedVector2
			{
				mValue = value
			};
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x00197CFE File Offset: 0x00195EFE
		public static SharedVector2 glu(Vector2 value)
		{
			return new SharedVector2
			{
				mValue = value
			};
		}
	}
}
