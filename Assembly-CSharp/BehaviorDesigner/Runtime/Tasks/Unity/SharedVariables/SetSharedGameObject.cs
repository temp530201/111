using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200033F RID: 831
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedGameObject variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedGameObject : Action
	{
		// Token: 0x06003C46 RID: 15430 RVA: 0x001A7469 File Offset: 0x001A5669
		public virtual void ntk()
		{
			this.valueCanBeNull = false;
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x001A7469 File Offset: 0x001A5669
		public virtual void jpq()
		{
			this.valueCanBeNull = false;
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x001A7469 File Offset: 0x001A5669
		public virtual void hpm()
		{
			this.valueCanBeNull = false;
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x001A7488 File Offset: 0x001A5688
		public virtual TaskStatus gkq()
		{
			this.targetVariable.Value = ((this.targetValue.Value != null || this.valueCanBeNull.Value) ? this.targetValue.Value : this.gameObject);
			return TaskStatus.Success;
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x001A74D4 File Offset: 0x001A56D4
		public virtual TaskStatus czs()
		{
			this.targetVariable.Value = ((this.targetValue.Value != null || this.valueCanBeNull.Value) ? this.targetValue.Value : this.gameObject);
			return TaskStatus.Success;
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x001A7520 File Offset: 0x001A5720
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = ((this.targetValue.Value != null || this.valueCanBeNull.Value) ? this.targetValue.Value : this.gameObject);
			return TaskStatus.Success;
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x001A7469 File Offset: 0x001A5669
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.valueCanBeNull = false;
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x001A7469 File Offset: 0x001A5669
		public virtual void fgq()
		{
			this.valueCanBeNull = false;
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x040011AC RID: 4524
		[Tooltip("The value to set the SharedGameObject to. If null the variable will be set to the current GameObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetValue;

		// Token: 0x040011AD RID: 4525
		[RequiredField]
		[Tooltip("The SharedGameObject to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetVariable;

		// Token: 0x040011AE RID: 4526
		[Tooltip("Can the target value be null?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool valueCanBeNull;
	}
}
