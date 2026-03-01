using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000431 RID: 1073
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Returns Success if the character is grounded, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsGrounded : Conditional
	{
		// Token: 0x06004463 RID: 17507 RVA: 0x001B9A62 File Offset: 0x001B7C62
		public virtual TaskStatus lxo()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfk());
				return TaskStatus.Failure;
			}
			if (!this.characterController.isGrounded)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x001B9A8E File Offset: 0x001B7C8E
		public virtual void kgt()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x001B9A98 File Offset: 0x001B7C98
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

		// Token: 0x06004467 RID: 17511 RVA: 0x001B9A8E File Offset: 0x001B7C8E
		public virtual void loa()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x001B9AD8 File Offset: 0x001B7CD8
		public virtual void jdg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004469 RID: 17513 RVA: 0x001B9A8E File Offset: 0x001B7C8E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x001B9B18 File Offset: 0x001B7D18
		public virtual TaskStatus lai()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfl());
				return TaskStatus.Failure;
			}
			if (!this.characterController.isGrounded)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600446B RID: 17515 RVA: 0x001B9B44 File Offset: 0x001B7D44
		public virtual void fmk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600446C RID: 17516 RVA: 0x001B9B84 File Offset: 0x001B7D84
		public virtual TaskStatus lan()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfm());
				return TaskStatus.Failure;
			}
			if (!this.characterController.isGrounded)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600446D RID: 17517 RVA: 0x001B9BB0 File Offset: 0x001B7DB0
		public virtual void hsw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600446E RID: 17518 RVA: 0x001B9BF0 File Offset: 0x001B7DF0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			if (!this.characterController.isGrounded)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600446F RID: 17519 RVA: 0x001B9A8E File Offset: 0x001B7C8E
		public virtual void jlg()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004470 RID: 17520 RVA: 0x001B9A8E File Offset: 0x001B7C8E
		public virtual void ndb()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x001B9C1C File Offset: 0x001B7E1C
		public virtual TaskStatus frz()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfn());
				return TaskStatus.Failure;
			}
			if (!this.characterController.isGrounded)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x040014E9 RID: 5353
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014EA RID: 5354
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x040014EB RID: 5355
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
