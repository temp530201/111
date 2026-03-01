using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200028B RID: 651
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedInt : SharedVariable<int>
	{
		// Token: 0x06003589 RID: 13705 RVA: 0x00197C01 File Offset: 0x00195E01
		public static SharedInt ciz(int value)
		{
			return new SharedInt
			{
				mValue = value
			};
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x00197C01 File Offset: 0x00195E01
		public static SharedInt enl(int value)
		{
			return new SharedInt
			{
				mValue = value
			};
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x00197C01 File Offset: 0x00195E01
		public static SharedInt mew(int value)
		{
			return new SharedInt
			{
				mValue = value
			};
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x00197C01 File Offset: 0x00195E01
		public static SharedInt kjo(int value)
		{
			return new SharedInt
			{
				mValue = value
			};
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x00197C01 File Offset: 0x00195E01
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedInt(int value)
		{
			return new SharedInt
			{
				mValue = value
			};
		}
	}
}
