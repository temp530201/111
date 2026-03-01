using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000438 RID: 1080
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Moves the character with speed. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SimpleMove : Action
	{
		// Token: 0x060044AB RID: 17579 RVA: 0x001BA570 File Offset: 0x001B8770
		public virtual void ncn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044AC RID: 17580 RVA: 0x001BA5B0 File Offset: 0x001B87B0
		public virtual void lbn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044AD RID: 17581 RVA: 0x001BA5F0 File Offset: 0x001B87F0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.speed = Vector3.zero;
		}

		// Token: 0x060044AF RID: 17583 RVA: 0x001BA609 File Offset: 0x001B8809
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.characterController.SimpleMove(this.speed.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060044B0 RID: 17584 RVA: 0x001BA5F0 File Offset: 0x001B87F0
		public virtual void mty()
		{
			this.targetGameObject = null;
			this.speed = Vector3.zero;
		}

		// Token: 0x060044B1 RID: 17585 RVA: 0x001BA640 File Offset: 0x001B8840
		public virtual void lev()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044B2 RID: 17586 RVA: 0x001BA680 File Offset: 0x001B8880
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

		// Token: 0x04001504 RID: 5380
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001505 RID: 5381
		[Tooltip("The speed of the movement")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 speed;

		// Token: 0x04001506 RID: 5382
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x04001507 RID: 5383
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
