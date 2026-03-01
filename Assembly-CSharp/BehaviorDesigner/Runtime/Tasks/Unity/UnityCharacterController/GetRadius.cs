using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x0200042C RID: 1068
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Stores the radius of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRadius : Action
	{
		// Token: 0x06004434 RID: 17460 RVA: 0x001B92A8 File Offset: 0x001B74A8
		public virtual TaskStatus naq()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfb());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.radius;
			return TaskStatus.Success;
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x001B92DC File Offset: 0x001B74DC
		public virtual void huz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x001B931C File Offset: 0x001B751C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.radius;
			return TaskStatus.Success;
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x001B9350 File Offset: 0x001B7550
		public virtual void lk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x001B9390 File Offset: 0x001B7590
		public virtual TaskStatus kvu()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfc());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.radius;
			return TaskStatus.Success;
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x001B93C4 File Offset: 0x001B75C4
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

		// Token: 0x0600443A RID: 17466 RVA: 0x001B9404 File Offset: 0x001B7604
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x001B9420 File Offset: 0x001B7620
		public virtual void lkr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x001B9460 File Offset: 0x001B7660
		public virtual TaskStatus mop()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.radius;
			return TaskStatus.Success;
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x001B9494 File Offset: 0x001B7694
		public virtual void hfi()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x001B94D4 File Offset: 0x001B76D4
		public virtual void eye()
		{
			this.targetGameObject = null;
			this.storeValue = 8046f;
		}

		// Token: 0x040014D5 RID: 5333
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014D6 RID: 5334
		[Tooltip("The radius of the CharacterController")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040014D7 RID: 5335
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014D8 RID: 5336
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
