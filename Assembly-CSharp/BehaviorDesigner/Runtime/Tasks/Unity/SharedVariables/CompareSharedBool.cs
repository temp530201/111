using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200032C RID: 812
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedBool : Conditional
	{
		// Token: 0x06003BCA RID: 15306 RVA: 0x001A64D0 File Offset: 0x001A46D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x001A6500 File Offset: 0x001A4700
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = false;
			this.compareTo = false;
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x001A6500 File Offset: 0x001A4700
		public virtual void kza()
		{
			this.variable = false;
			this.compareTo = false;
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x001A651C File Offset: 0x001A471C
		public virtual TaskStatus zj()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x001A6500 File Offset: 0x001A4700
		public virtual void gqb()
		{
			this.variable = false;
			this.compareTo = false;
		}

		// Token: 0x04001186 RID: 4486
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool variable;

		// Token: 0x04001187 RID: 4487
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool compareTo;
	}
}
