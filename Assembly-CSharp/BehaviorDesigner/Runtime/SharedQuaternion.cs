using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000290 RID: 656
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedQuaternion : SharedVariable<Quaternion>
	{
		// Token: 0x0600359A RID: 13722 RVA: 0x00197C6F File Offset: 0x00195E6F
		public static SharedQuaternion nsa(Quaternion value)
		{
			return new SharedQuaternion
			{
				mValue = value
			};
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x00197C6F File Offset: 0x00195E6F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedQuaternion(Quaternion value)
		{
			return new SharedQuaternion
			{
				mValue = value
			};
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x00197C6F File Offset: 0x00195E6F
		public static SharedQuaternion fzx(Quaternion value)
		{
			return new SharedQuaternion
			{
				mValue = value
			};
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x00197C6F File Offset: 0x00195E6F
		public static SharedQuaternion fyw(Quaternion value)
		{
			return new SharedQuaternion
			{
				mValue = value
			};
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x00197C6F File Offset: 0x00195E6F
		public static SharedQuaternion cow(Quaternion value)
		{
			return new SharedQuaternion
			{
				mValue = value
			};
		}
	}
}
