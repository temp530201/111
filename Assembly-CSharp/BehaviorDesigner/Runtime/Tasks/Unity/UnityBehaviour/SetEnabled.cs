using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBehaviour
{
	// Token: 0x02000449 RID: 1097
	[TaskCategory("Unity/Behaviour")]
	[TaskDescription("Enables/Disables the object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetEnabled : Action
	{
		// Token: 0x06004548 RID: 17736 RVA: 0x001BBB0D File Offset: 0x001B9D0D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.specifiedObject == null)
			{
				Debug.LogWarning(a.yen());
				return TaskStatus.Failure;
			}
			this.specifiedObject.Value.enabled = this.enabled.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x001BBB3F File Offset: 0x001B9D3F
		public virtual TaskStatus ocx()
		{
			if (this.specifiedObject == null)
			{
				Debug.LogWarning(a.yht());
				return TaskStatus.Failure;
			}
			this.specifiedObject.Value.enabled = this.enabled.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x001BBB71 File Offset: 0x001B9D71
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.specifiedObject.Value = null;
			this.enabled = false;
		}

		// Token: 0x0600454C RID: 17740 RVA: 0x001BBB71 File Offset: 0x001B9D71
		public virtual void jph()
		{
			this.specifiedObject.Value = null;
			this.enabled = false;
		}

		// Token: 0x0600454D RID: 17741 RVA: 0x001BBB8B File Offset: 0x001B9D8B
		public virtual TaskStatus nrh()
		{
			if (this.specifiedObject == null)
			{
				Debug.LogWarning(a.yhu());
				return TaskStatus.Failure;
			}
			this.specifiedObject.Value.enabled = this.enabled.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x001BBB71 File Offset: 0x001B9D71
		public virtual void ebq()
		{
			this.specifiedObject.Value = null;
			this.enabled = false;
		}

		// Token: 0x0600454F RID: 17743 RVA: 0x001BBB71 File Offset: 0x001B9D71
		public virtual void muv()
		{
			this.specifiedObject.Value = null;
			this.enabled = false;
		}

		// Token: 0x06004550 RID: 17744 RVA: 0x001BBBBD File Offset: 0x001B9DBD
		public virtual TaskStatus oc()
		{
			if (this.specifiedObject == null)
			{
				Debug.LogWarning(a.yhv());
				return TaskStatus.Failure;
			}
			this.specifiedObject.Value.enabled = this.enabled.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001543 RID: 5443
		[Tooltip("The Behavior to use")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBehaviour specifiedObject;

		// Token: 0x04001544 RID: 5444
		[Tooltip("The enabled/disabled state")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool enabled;
	}
}
