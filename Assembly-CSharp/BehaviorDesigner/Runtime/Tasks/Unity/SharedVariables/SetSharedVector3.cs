using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200034A RID: 842
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedVector3 variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedVector3 : Action
	{
		// Token: 0x06003C91 RID: 15505 RVA: 0x001A77AB File Offset: 0x001A59AB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x001A77C4 File Offset: 0x001A59C4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = Vector3.zero;
			this.targetVariable = Vector3.zero;
		}

		// Token: 0x06003C93 RID: 15507 RVA: 0x001A77AB File Offset: 0x001A59AB
		public virtual TaskStatus e()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C94 RID: 15508 RVA: 0x001A77AB File Offset: 0x001A59AB
		public virtual TaskStatus gwb()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C95 RID: 15509 RVA: 0x001A77AB File Offset: 0x001A59AB
		public virtual TaskStatus j()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x001A77C4 File Offset: 0x001A59C4
		public virtual void dlo()
		{
			this.targetValue = Vector3.zero;
			this.targetVariable = Vector3.zero;
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x001A77C4 File Offset: 0x001A59C4
		public virtual void icb()
		{
			this.targetValue = Vector3.zero;
			this.targetVariable = Vector3.zero;
		}

		// Token: 0x040011C3 RID: 4547
		[Tooltip("The value to set the SharedVector3 to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 targetValue;

		// Token: 0x040011C4 RID: 4548
		[RequiredField]
		[Tooltip("The SharedVector3 to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 targetVariable;
	}
}
