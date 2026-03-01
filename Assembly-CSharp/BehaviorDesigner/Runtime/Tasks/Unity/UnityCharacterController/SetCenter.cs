using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000433 RID: 1075
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Sets the center of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetCenter : Action
	{
		// Token: 0x0600447A RID: 17530 RVA: 0x001B9DB4 File Offset: 0x001B7FB4
		public virtual TaskStatus ua()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfr());
				return TaskStatus.Failure;
			}
			this.characterController.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600447B RID: 17531 RVA: 0x001B9DE8 File Offset: 0x001B7FE8
		public virtual void jk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600447C RID: 17532 RVA: 0x001B9E28 File Offset: 0x001B8028
		public virtual TaskStatus ihy()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfs());
				return TaskStatus.Failure;
			}
			this.characterController.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600447D RID: 17533 RVA: 0x001B9E5C File Offset: 0x001B805C
		public virtual void iid()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600447E RID: 17534 RVA: 0x001B9E9C File Offset: 0x001B809C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.characterController.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x001B9ECF File Offset: 0x001B80CF
		public virtual void iyx()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06004481 RID: 17537 RVA: 0x001B9EE8 File Offset: 0x001B80E8
		public virtual TaskStatus mba()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yft());
				return TaskStatus.Failure;
			}
			this.characterController.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004482 RID: 17538 RVA: 0x001B9F1C File Offset: 0x001B811C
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

		// Token: 0x06004483 RID: 17539 RVA: 0x001B9F5C File Offset: 0x001B815C
		public virtual TaskStatus eis()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfu());
				return TaskStatus.Failure;
			}
			this.characterController.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004484 RID: 17540 RVA: 0x001B9ECF File Offset: 0x001B80CF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06004485 RID: 17541 RVA: 0x001B9ECF File Offset: 0x001B80CF
		public virtual void ngc()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x06004486 RID: 17542 RVA: 0x001B9F90 File Offset: 0x001B8190
		public virtual void isd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040014F0 RID: 5360
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014F1 RID: 5361
		[Tooltip("The center of the CharacterController")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 center;

		// Token: 0x040014F2 RID: 5362
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014F3 RID: 5363
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
