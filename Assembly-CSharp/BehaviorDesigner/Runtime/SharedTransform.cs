using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000293 RID: 659
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedTransform : SharedVariable<Transform>
	{
		// Token: 0x060035A6 RID: 13734 RVA: 0x00197CB1 File Offset: 0x00195EB1
		public static SharedTransform nal(Transform value)
		{
			return new SharedTransform
			{
				mValue = value
			};
		}

		// Token: 0x060035A7 RID: 13735 RVA: 0x00197CB1 File Offset: 0x00195EB1
		public static SharedTransform iip(Transform value)
		{
			return new SharedTransform
			{
				mValue = value
			};
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x00197CB1 File Offset: 0x00195EB1
		public static SharedTransform jbh(Transform value)
		{
			return new SharedTransform
			{
				mValue = value
			};
		}

		// Token: 0x060035AA RID: 13738 RVA: 0x00197CB1 File Offset: 0x00195EB1
		public static SharedTransform eeg(Transform value)
		{
			return new SharedTransform
			{
				mValue = value
			};
		}

		// Token: 0x060035AB RID: 13739 RVA: 0x00197CB1 File Offset: 0x00195EB1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedTransform(Transform value)
		{
			return new SharedTransform
			{
				mValue = value
			};
		}
	}
}
