using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000282 RID: 642
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[Serializable]
	public class SharedAnimationCurve : SharedVariable<AnimationCurve>
	{
		// Token: 0x06003568 RID: 13672 RVA: 0x00197B30 File Offset: 0x00195D30
		public static SharedAnimationCurve bzw(AnimationCurve value)
		{
			return new SharedAnimationCurve
			{
				mValue = value
			};
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x00197B30 File Offset: 0x00195D30
		public static SharedAnimationCurve cdy(AnimationCurve value)
		{
			return new SharedAnimationCurve
			{
				mValue = value
			};
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x00197B30 File Offset: 0x00195D30
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public static implicit operator SharedAnimationCurve(AnimationCurve value)
		{
			return new SharedAnimationCurve
			{
				mValue = value
			};
		}
	}
}
