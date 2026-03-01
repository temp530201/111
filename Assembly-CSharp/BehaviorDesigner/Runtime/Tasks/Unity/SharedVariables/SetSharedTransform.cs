using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000347 RID: 839
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedTransform variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedTransform : Action
	{
		// Token: 0x06003C7A RID: 15482 RVA: 0x001A7703 File Offset: 0x001A5903
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = ((this.targetValue.Value != null) ? this.targetValue.Value : this.transform);
			return TaskStatus.Success;
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x001A7703 File Offset: 0x001A5903
		public virtual TaskStatus ima()
		{
			this.targetVariable.Value = ((this.targetValue.Value != null) ? this.targetValue.Value : this.transform);
			return TaskStatus.Success;
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x001A7737 File Offset: 0x001A5937
		public virtual void dki()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x001A7737 File Offset: 0x001A5937
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x001A7703 File Offset: 0x001A5903
		public virtual TaskStatus dow()
		{
			this.targetVariable.Value = ((this.targetValue.Value != null) ? this.targetValue.Value : this.transform);
			return TaskStatus.Success;
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x001A7737 File Offset: 0x001A5937
		public virtual void hbj()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x001A7703 File Offset: 0x001A5903
		public virtual TaskStatus fba()
		{
			this.targetVariable.Value = ((this.targetValue.Value != null) ? this.targetValue.Value : this.transform);
			return TaskStatus.Success;
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x001A7737 File Offset: 0x001A5937
		public virtual void haj()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x040011BD RID: 4541
		[Tooltip("The value to set the SharedTransform to. If null the variable will be set to the current Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform targetValue;

		// Token: 0x040011BE RID: 4542
		[RequiredField]
		[Tooltip("The SharedTransform to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform targetVariable;
	}
}
