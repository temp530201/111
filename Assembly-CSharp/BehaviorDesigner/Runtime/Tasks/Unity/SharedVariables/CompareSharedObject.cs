using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000332 RID: 818
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedObject : Conditional
	{
		// Token: 0x06003BF2 RID: 15346 RVA: 0x001A6AF0 File Offset: 0x001A4CF0
		public virtual void iaa()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x001A6B00 File Offset: 0x001A4D00
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.variable.Value == null && this.compareTo.Value != null)
			{
				return TaskStatus.Failure;
			}
			if (this.variable.Value == null && this.compareTo.Value == null)
			{
				return TaskStatus.Success;
			}
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x001A6AF0 File Offset: 0x001A4CF0
		public virtual void kif()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x001A6AF0 File Offset: 0x001A4CF0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x04001192 RID: 4498
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObject variable;

		// Token: 0x04001193 RID: 4499
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObject compareTo;
	}
}
