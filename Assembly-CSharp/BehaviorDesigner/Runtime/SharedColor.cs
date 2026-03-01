using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000286 RID: 646
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedColor : SharedVariable<Color>
	{
		// Token: 0x06003578 RID: 13688 RVA: 0x00197B88 File Offset: 0x00195D88
		public static SharedColor jrq(Color value)
		{
			return new SharedColor
			{
				mValue = value
			};
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x00197B88 File Offset: 0x00195D88
		public static SharedColor qk(Color value)
		{
			return new SharedColor
			{
				mValue = value
			};
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x00197B88 File Offset: 0x00195D88
		public static SharedColor jjk(Color value)
		{
			return new SharedColor
			{
				mValue = value
			};
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x00197B88 File Offset: 0x00195D88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedColor(Color value)
		{
			return new SharedColor
			{
				mValue = value
			};
		}
	}
}
