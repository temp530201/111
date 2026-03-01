using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x0200042A RID: 1066
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Stores the center of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetCenter : Action
	{
		// Token: 0x0600441C RID: 17436 RVA: 0x001B8EB5 File Offset: 0x001B70B5
		public virtual void nsx()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0600441D RID: 17437 RVA: 0x001B8ECE File Offset: 0x001B70CE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.center;
			return TaskStatus.Success;
		}

		// Token: 0x0600441E RID: 17438 RVA: 0x001B8F01 File Offset: 0x001B7101
		public virtual TaskStatus eka()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yet());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.center;
			return TaskStatus.Success;
		}

		// Token: 0x0600441F RID: 17439 RVA: 0x001B8F34 File Offset: 0x001B7134
		public virtual TaskStatus hqw()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yeu());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.center;
			return TaskStatus.Success;
		}

		// Token: 0x06004420 RID: 17440 RVA: 0x001B8EB5 File Offset: 0x001B70B5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x06004421 RID: 17441 RVA: 0x001B8F67 File Offset: 0x001B7167
		public virtual TaskStatus mnv()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yev());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.center;
			return TaskStatus.Success;
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x001B8F9C File Offset: 0x001B719C
		public virtual void duy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x001B8FDC File Offset: 0x001B71DC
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

		// Token: 0x06004424 RID: 17444 RVA: 0x001B901C File Offset: 0x001B721C
		public virtual void jrd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x001B905C File Offset: 0x001B725C
		public virtual TaskStatus glx()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yew());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.center;
			return TaskStatus.Success;
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x001B9090 File Offset: 0x001B7290
		public virtual void gse()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x001B90D0 File Offset: 0x001B72D0
		public virtual void jvm()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x001B8EB5 File Offset: 0x001B70B5
		public virtual void drh()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040014CD RID: 5325
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014CE RID: 5326
		[Tooltip("The center of the CharacterController")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeValue;

		// Token: 0x040014CF RID: 5327
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014D0 RID: 5328
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
