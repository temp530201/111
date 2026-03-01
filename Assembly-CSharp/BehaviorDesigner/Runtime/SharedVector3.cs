using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000298 RID: 664
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedVector3 : SharedVariable<Vector3>
	{
		// Token: 0x060035C0 RID: 13760 RVA: 0x00197D2A File Offset: 0x00195F2A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedVector3(Vector3 value)
		{
			return new SharedVector3
			{
				mValue = value
			};
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x00197D2A File Offset: 0x00195F2A
		public static SharedVector3 fwv(Vector3 value)
		{
			return new SharedVector3
			{
				mValue = value
			};
		}

		// Token: 0x060035C3 RID: 13763 RVA: 0x00197D2A File Offset: 0x00195F2A
		public static SharedVector3 cel(Vector3 value)
		{
			return new SharedVector3
			{
				mValue = value
			};
		}

		// Token: 0x060035C4 RID: 13764 RVA: 0x00197D2A File Offset: 0x00195F2A
		public static SharedVector3 hcf(Vector3 value)
		{
			return new SharedVector3
			{
				mValue = value
			};
		}
	}
}
