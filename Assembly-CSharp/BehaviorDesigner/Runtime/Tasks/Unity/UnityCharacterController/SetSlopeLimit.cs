using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000436 RID: 1078
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Sets the slope limit of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSlopeLimit : Action
	{
		// Token: 0x06004499 RID: 17561 RVA: 0x001BA2AE File Offset: 0x001B84AE
		public virtual void nbd()
		{
			this.targetGameObject = null;
			this.slopeLimit = 8003f;
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x001BA2C7 File Offset: 0x001B84C7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.slopeLimit = 0f;
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x001BA2E0 File Offset: 0x001B84E0
		public virtual TaskStatus ldq()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfy());
				return TaskStatus.Failure;
			}
			this.characterController.slopeLimit = this.slopeLimit.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x001BA314 File Offset: 0x001B8514
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x001BA354 File Offset: 0x001B8554
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.characterController.slopeLimit = this.slopeLimit.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040014FC RID: 5372
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014FD RID: 5373
		[Tooltip("The slope limit of the CharacterController")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat slopeLimit;

		// Token: 0x040014FE RID: 5374
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014FF RID: 5375
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
