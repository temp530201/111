using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000284 RID: 644
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedBool : SharedVariable<bool>
	{
		// Token: 0x06003570 RID: 13680 RVA: 0x00197B64 File Offset: 0x00195D64
		public static SharedBool hyu(bool value)
		{
			return new SharedBool
			{
				mValue = value
			};
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x00197B64 File Offset: 0x00195D64
		public static SharedBool nye(bool value)
		{
			return new SharedBool
			{
				mValue = value
			};
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x00197B64 File Offset: 0x00195D64
		public static SharedBool kzy(bool value)
		{
			return new SharedBool
			{
				mValue = value
			};
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x00197B64 File Offset: 0x00195D64
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedBool(bool value)
		{
			return new SharedBool
			{
				mValue = value
			};
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x00197B64 File Offset: 0x00195D64
		public static SharedBool ezx(bool value)
		{
			return new SharedBool
			{
				mValue = value
			};
		}
	}
}
