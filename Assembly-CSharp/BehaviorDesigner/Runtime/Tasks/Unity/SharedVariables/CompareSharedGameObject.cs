using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200032F RID: 815
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedGameObject : Conditional
	{
		// Token: 0x06003BDB RID: 15323 RVA: 0x001A66B4 File Offset: 0x001A48B4
		public virtual TaskStatus jst()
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

		// Token: 0x06003BDC RID: 15324 RVA: 0x001A6731 File Offset: 0x001A4931
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x001A6731 File Offset: 0x001A4931
		public virtual void ogh()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x001A6744 File Offset: 0x001A4944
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

		// Token: 0x06003BE0 RID: 15328 RVA: 0x001A6731 File Offset: 0x001A4931
		public virtual void ivk()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x0400118C RID: 4492
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject variable;

		// Token: 0x0400118D RID: 4493
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject compareTo;
	}
}
