using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000344 RID: 836
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedQuaternion variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedQuaternion : Action
	{
		// Token: 0x06003C68 RID: 15464 RVA: 0x001A761A File Offset: 0x001A581A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x001A761A File Offset: 0x001A581A
		public virtual TaskStatus kdy()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C6A RID: 15466 RVA: 0x001A761A File Offset: 0x001A581A
		public virtual TaskStatus eej()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x001A761A File Offset: 0x001A581A
		public virtual TaskStatus hrg()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x001A761A File Offset: 0x001A581A
		public virtual TaskStatus hyc()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x001A7633 File Offset: 0x001A5833
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = Quaternion.identity;
			this.targetVariable = Quaternion.identity;
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x001A7633 File Offset: 0x001A5833
		public virtual void jae()
		{
			this.targetValue = Quaternion.identity;
			this.targetVariable = Quaternion.identity;
		}

		// Token: 0x040011B7 RID: 4535
		[Tooltip("The value to set the SharedQuaternion to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion targetValue;

		// Token: 0x040011B8 RID: 4536
		[RequiredField]
		[Tooltip("The SharedQuaternion to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion targetVariable;
	}
}
