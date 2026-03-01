using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000292 RID: 658
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedString : SharedVariable<string>
	{
		// Token: 0x060035A3 RID: 13731 RVA: 0x00197C9B File Offset: 0x00195E9B
		public static SharedString flt(string value)
		{
			return new SharedString
			{
				mValue = value
			};
		}

		// Token: 0x060035A5 RID: 13733 RVA: 0x00197C9B File Offset: 0x00195E9B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedString(string value)
		{
			return new SharedString
			{
				mValue = value
			};
		}
	}
}
