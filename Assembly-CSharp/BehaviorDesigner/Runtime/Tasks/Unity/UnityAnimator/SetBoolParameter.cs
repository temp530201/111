using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x0200047F RID: 1151
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the bool parameter on an animator. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetBoolParameter : Action
	{
		// Token: 0x0600474D RID: 18253 RVA: 0x001C1054 File Offset: 0x001BF254
		public virtual void esv()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymk();
			this.boolValue = false;
		}

		// Token: 0x0600474F RID: 18255 RVA: 0x001C1079 File Offset: 0x001BF279
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public IEnumerator ResetValue(bool origVale)
		{
			yield return null;
			this.animator.SetBool(this.hashID, origVale);
			yield break;
		}

		// Token: 0x06004750 RID: 18256 RVA: 0x001C108F File Offset: 0x001BF28F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
			this.boolValue = false;
		}

		// Token: 0x06004751 RID: 18257 RVA: 0x001C10B4 File Offset: 0x001BF2B4
		public virtual TaskStatus bey()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yml());
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			bool @bool = this.animator.GetBool(this.hashID);
			this.animator.SetBool(this.hashID, this.boolValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(@bool));
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004752 RID: 18258 RVA: 0x001C1138 File Offset: 0x001BF338
		public virtual void bwz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x001C1178 File Offset: 0x001BF378
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			bool @bool = this.animator.GetBool(this.hashID);
			this.animator.SetBool(this.hashID, this.boolValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(@bool));
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x001C11FC File Offset: 0x001BF3FC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x001C1079 File Offset: 0x001BF279
		public IEnumerator kon(bool origVale)
		{
			yield return null;
			this.animator.SetBool(this.hashID, origVale);
			yield break;
		}

		// Token: 0x06004756 RID: 18262 RVA: 0x001C123C File Offset: 0x001BF43C
		public virtual void kyv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004757 RID: 18263 RVA: 0x001C127C File Offset: 0x001BF47C
		public virtual void tq()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymm();
			this.boolValue = false;
		}

		// Token: 0x06004758 RID: 18264 RVA: 0x001C12A4 File Offset: 0x001BF4A4
		public virtual void guh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x04001624 RID: 5668
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001625 RID: 5669
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x04001626 RID: 5670
		[Tooltip("The value of the bool parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool boolValue;

		// Token: 0x04001627 RID: 5671
		[Tooltip("Should the value be reverted back to its original value after it has been set?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool setOnce;

		// Token: 0x04001628 RID: 5672
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int hashID;

		// Token: 0x04001629 RID: 5673
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400162A RID: 5674
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
