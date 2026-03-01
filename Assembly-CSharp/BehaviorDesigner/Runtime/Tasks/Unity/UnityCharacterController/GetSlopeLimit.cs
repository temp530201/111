using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x0200042D RID: 1069
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Stores the slope limit of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSlopeLimit : Action
	{
		// Token: 0x0600443F RID: 17471 RVA: 0x001B94F0 File Offset: 0x001B76F0
		public virtual void se()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004440 RID: 17472 RVA: 0x001B9530 File Offset: 0x001B7730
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

		// Token: 0x06004441 RID: 17473 RVA: 0x001B9570 File Offset: 0x001B7770
		public virtual void ncm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004442 RID: 17474 RVA: 0x001B95B0 File Offset: 0x001B77B0
		public virtual void myq()
		{
			this.targetGameObject = null;
			this.storeValue = -6311f;
		}

		// Token: 0x06004443 RID: 17475 RVA: 0x001B95C9 File Offset: 0x001B77C9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06004444 RID: 17476 RVA: 0x001B95E2 File Offset: 0x001B77E2
		public virtual TaskStatus mij()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfe());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.slopeLimit;
			return TaskStatus.Success;
		}

		// Token: 0x06004445 RID: 17477 RVA: 0x001B9615 File Offset: 0x001B7815
		public virtual TaskStatus bsq()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yff());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.slopeLimit;
			return TaskStatus.Success;
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x001B9648 File Offset: 0x001B7848
		public virtual void bss()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x001B9688 File Offset: 0x001B7888
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.slopeLimit;
			return TaskStatus.Success;
		}

		// Token: 0x06004449 RID: 17481 RVA: 0x001B96BC File Offset: 0x001B78BC
		public virtual void gsd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040014D9 RID: 5337
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014DA RID: 5338
		[Tooltip("The slope limit of the CharacterController")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040014DB RID: 5339
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014DC RID: 5340
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
