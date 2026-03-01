using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController
{
	// Token: 0x02000437 RID: 1079
	[TaskCategory("Unity/CharacterController")]
	[TaskDescription("Sets the step offset of the CharacterController. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetStepOffset : Action
	{
		// Token: 0x0600449F RID: 17567 RVA: 0x001BA387 File Offset: 0x001B8587
		public virtual TaskStatus lrr()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yfz());
				return TaskStatus.Failure;
			}
			this.characterController.stepOffset = this.stepOffset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x001BA3BA File Offset: 0x001B85BA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stepOffset = 0f;
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x001BA3D3 File Offset: 0x001B85D3
		public virtual TaskStatus gve()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yga());
				return TaskStatus.Failure;
			}
			this.characterController.stepOffset = this.stepOffset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x001BA406 File Offset: 0x001B8606
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.yes());
				return TaskStatus.Failure;
			}
			this.characterController.stepOffset = this.stepOffset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x001BA439 File Offset: 0x001B8639
		public virtual TaskStatus jng()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.ygb());
				return TaskStatus.Failure;
			}
			this.characterController.stepOffset = this.stepOffset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x001BA46C File Offset: 0x001B866C
		public virtual TaskStatus ecf()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning(a.ygc());
				return TaskStatus.Failure;
			}
			this.characterController.stepOffset = this.stepOffset.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x001BA49F File Offset: 0x001B869F
		public virtual void lto()
		{
			this.targetGameObject = null;
			this.stepOffset = 7769f;
		}

		// Token: 0x060044A7 RID: 17575 RVA: 0x001BA4B8 File Offset: 0x001B86B8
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

		// Token: 0x060044A8 RID: 17576 RVA: 0x001BA4F8 File Offset: 0x001B86F8
		public virtual void gqc()
		{
			this.targetGameObject = null;
			this.stepOffset = -9620f;
		}

		// Token: 0x060044A9 RID: 17577 RVA: 0x001BA514 File Offset: 0x001B8714
		public virtual void cfe()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060044AA RID: 17578 RVA: 0x001BA554 File Offset: 0x001B8754
		public virtual void bhp()
		{
			this.targetGameObject = null;
			this.stepOffset = 9236f;
		}

		// Token: 0x04001500 RID: 5376
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001501 RID: 5377
		[Tooltip("The step offset of the CharacterController")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat stepOffset;

		// Token: 0x04001502 RID: 5378
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private CharacterController characterController;

		// Token: 0x04001503 RID: 5379
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
