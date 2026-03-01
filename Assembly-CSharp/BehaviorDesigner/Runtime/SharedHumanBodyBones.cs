using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200028A RID: 650
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedHumanBodyBones : SharedVariable<HumanBodyBones>
	{
		// Token: 0x06003584 RID: 13700 RVA: 0x00197BEB File Offset: 0x00195DEB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedHumanBodyBones(HumanBodyBones value)
		{
			return new SharedHumanBodyBones
			{
				Value = value
			};
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x00197BEB File Offset: 0x00195DEB
		public static SharedHumanBodyBones efx(HumanBodyBones value)
		{
			return new SharedHumanBodyBones
			{
				Value = value
			};
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x00197BEB File Offset: 0x00195DEB
		public static SharedHumanBodyBones bhy(HumanBodyBones value)
		{
			return new SharedHumanBodyBones
			{
				Value = value
			};
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x00197BEB File Offset: 0x00195DEB
		public static SharedHumanBodyBones cqg(HumanBodyBones value)
		{
			return new SharedHumanBodyBones
			{
				Value = value
			};
		}
	}
}
