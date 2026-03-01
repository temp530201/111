using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000343 RID: 835
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedObjectList variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedObjectList : Action
	{
		// Token: 0x06003C5D RID: 15453 RVA: 0x001A75F1 File Offset: 0x001A57F1
		public virtual TaskStatus loi()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C5E RID: 15454 RVA: 0x001A760A File Offset: 0x001A580A
		public virtual void cyk()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x001A760A File Offset: 0x001A580A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x001A75F1 File Offset: 0x001A57F1
		public virtual TaskStatus hup()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x001A75F1 File Offset: 0x001A57F1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x001A75F1 File Offset: 0x001A57F1
		public virtual TaskStatus kcp()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x001A760A File Offset: 0x001A580A
		public virtual void jap()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x001A760A File Offset: 0x001A580A
		public virtual void otd()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x001A75F1 File Offset: 0x001A57F1
		public virtual TaskStatus itx()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x001A760A File Offset: 0x001A580A
		public virtual void dgm()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x040011B5 RID: 4533
		[Tooltip("The value to set the SharedObjectList to.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObjectList targetValue;

		// Token: 0x040011B6 RID: 4534
		[RequiredField]
		[Tooltip("The SharedObjectList to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObjectList targetVariable;
	}
}
