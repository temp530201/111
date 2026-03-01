using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200028E RID: 654
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedObject : SharedVariable<global::UnityEngine.Object>
	{
		// Token: 0x06003594 RID: 13716 RVA: 0x00197C43 File Offset: 0x00195E43
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static explicit operator SharedObject(global::UnityEngine.Object value)
		{
			return new SharedObject
			{
				mValue = value
			};
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x00197C43 File Offset: 0x00195E43
		public static SharedObject dpg(global::UnityEngine.Object value)
		{
			return new SharedObject
			{
				mValue = value
			};
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x00197C43 File Offset: 0x00195E43
		public static SharedObject pb(global::UnityEngine.Object value)
		{
			return new SharedObject
			{
				mValue = value
			};
		}
	}
}
