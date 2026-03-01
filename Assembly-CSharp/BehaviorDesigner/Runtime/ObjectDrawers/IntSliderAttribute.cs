using System;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.ObjectDrawers
{
	// Token: 0x0200029C RID: 668
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IntSliderAttribute : ObjectDrawerAttribute
	{
		// Token: 0x060035CB RID: 13771 RVA: 0x00197D82 File Offset: 0x00195F82
		public IntSliderAttribute(int min, int max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x04000FAB RID: 4011
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int min;

		// Token: 0x04000FAC RID: 4012
		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int max;
	}
}
