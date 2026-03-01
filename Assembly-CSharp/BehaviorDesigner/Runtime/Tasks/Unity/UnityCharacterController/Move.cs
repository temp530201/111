using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000432 RID: 1074
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("A more complex move function taking absolute movement deltas. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Move : Action
	{
		// Token: 0x06004472 RID: 17522 RVA: 0x001B9C48 File Offset: 0x001B7E48
		public virtual TaskStatus lum()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfo());
				return TaskStatus.Failure;
			}
			this.characterController.Move(this.motion.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004473 RID: 17523 RVA: 0x001B9C7C File Offset: 0x001B7E7C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.characterController.Move(this.motion.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004474 RID: 17524 RVA: 0x001B9CB0 File Offset: 0x001B7EB0
		public virtual TaskStatus fpq()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfp());
				return TaskStatus.Failure;
			}
			this.characterController.Move(this.motion.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004475 RID: 17525 RVA: 0x001B9CE4 File Offset: 0x001B7EE4
		public virtual TaskStatus efp()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfq());
				return TaskStatus.Failure;
			}
			this.characterController.Move(this.motion.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004476 RID: 17526 RVA: 0x001B9D18 File Offset: 0x001B7F18
		public virtual void byy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004477 RID: 17527 RVA: 0x001B9D58 File Offset: 0x001B7F58
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.motion = Vector3.zero;
		}

		// Token: 0x06004479 RID: 17529 RVA: 0x001B9D74 File Offset: 0x001B7F74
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

		// Token: 0x040014EC RID: 5356
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014ED RID: 5357
		[Tooltip("The amount to move")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 motion;

		// Token: 0x040014EE RID: 5358
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014EF RID: 5359
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
