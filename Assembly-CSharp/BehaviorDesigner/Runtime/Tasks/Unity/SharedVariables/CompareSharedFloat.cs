using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200032E RID: 814
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedFloat : Conditional
	{
		// Token: 0x06003BD8 RID: 15320 RVA: 0x001A6660 File Offset: 0x001A4860
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = 0f;
			this.compareTo = 0f;
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x001A6684 File Offset: 0x001A4884
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400118A RID: 4490
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat variable;

		// Token: 0x0400118B RID: 4491
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat compareTo;
	}
}
