using System;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.ObjectDrawers
{
	// Token: 0x0200029B RID: 667
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class FloatSliderAttribute : ObjectDrawerAttribute
	{
		// Token: 0x060035CA RID: 13770 RVA: 0x00197D6C File Offset: 0x00195F6C
		public FloatSliderAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x04000FA9 RID: 4009
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float min;

		// Token: 0x04000FAA RID: 4010
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float max;
	}
}
