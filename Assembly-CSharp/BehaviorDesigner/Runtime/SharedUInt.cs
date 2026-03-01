using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000295 RID: 661
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedUInt : SharedVariable<uint>
	{
		// Token: 0x060035B2 RID: 13746 RVA: 0x00197CE8 File Offset: 0x00195EE8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedUInt(uint value)
		{
			return new SharedUInt
			{
				mValue = value
			};
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x00197CE8 File Offset: 0x00195EE8
		public static SharedUInt evp(uint value)
		{
			return new SharedUInt
			{
				mValue = value
			};
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x00197CE8 File Offset: 0x00195EE8
		public static SharedUInt la(uint value)
		{
			return new SharedUInt
			{
				mValue = value
			};
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x00197CE8 File Offset: 0x00195EE8
		public static SharedUInt gxn(uint value)
		{
			return new SharedUInt
			{
				mValue = value
			};
		}

		// Token: 0x060035B7 RID: 13751 RVA: 0x00197CE8 File Offset: 0x00195EE8
		public static SharedUInt jfr(uint value)
		{
			return new SharedUInt
			{
				mValue = value
			};
		}
	}
}
