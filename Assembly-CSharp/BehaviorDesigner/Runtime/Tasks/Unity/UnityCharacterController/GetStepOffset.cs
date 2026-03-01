using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x0200042E RID: 1070
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Stores the step offset of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetStepOffset : Action
	{
		// Token: 0x0600444A RID: 17482 RVA: 0x001B96FC File Offset: 0x001B78FC
		public virtual void kno()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600444B RID: 17483 RVA: 0x001B973C File Offset: 0x001B793C
		public virtual void kmt()
		{
			this.targetGameObject = null;
			this.storeValue = 9850f;
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x001B9755 File Offset: 0x001B7955
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x001B976E File Offset: 0x001B796E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.stepOffset;
			return TaskStatus.Success;
		}

		// Token: 0x0600444E RID: 17486 RVA: 0x001B97A1 File Offset: 0x001B79A1
		public virtual TaskStatus ibp()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfg());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.stepOffset;
			return TaskStatus.Success;
		}

		// Token: 0x06004450 RID: 17488 RVA: 0x001B97D4 File Offset: 0x001B79D4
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

		// Token: 0x06004451 RID: 17489 RVA: 0x001B9814 File Offset: 0x001B7A14
		public virtual void cpn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004452 RID: 17490 RVA: 0x001B9854 File Offset: 0x001B7A54
		public virtual void jjl()
		{
			this.targetGameObject = null;
			this.storeValue = -5005f;
		}

		// Token: 0x040014DD RID: 5341
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014DE RID: 5342
		[Tooltip("The step offset of the CharacterController")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040014DF RID: 5343
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014E0 RID: 5344
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
