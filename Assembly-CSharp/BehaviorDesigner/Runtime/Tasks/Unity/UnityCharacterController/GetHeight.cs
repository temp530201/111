using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x0200042B RID: 1067
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Stores the height of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetHeight : Action
	{
		// Token: 0x0600442A RID: 17450 RVA: 0x001B9110 File Offset: 0x001B7310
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

		// Token: 0x0600442B RID: 17451 RVA: 0x001B9150 File Offset: 0x001B7350
		public virtual TaskStatus fga()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yex());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.height;
			return TaskStatus.Success;
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x001B9183 File Offset: 0x001B7383
		public virtual TaskStatus gls()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yey());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.height;
			return TaskStatus.Success;
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x001B91B6 File Offset: 0x001B73B6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x001B91CF File Offset: 0x001B73CF
		public virtual TaskStatus omu()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yez());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.height;
			return TaskStatus.Success;
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x001B9202 File Offset: 0x001B7402
		public virtual TaskStatus nkb()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfa());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.height;
			return TaskStatus.Success;
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x001B9235 File Offset: 0x001B7435
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.height;
			return TaskStatus.Success;
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x001B9268 File Offset: 0x001B7468
		public virtual void ewq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040014D1 RID: 5329
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014D2 RID: 5330
		[Tooltip("The height of the CharacterController")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040014D3 RID: 5331
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014D4 RID: 5332
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
