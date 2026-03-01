using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000483 RID: 1155
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the int parameter on an animator. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetIntegerParameter : Action
	{
		// Token: 0x0600478D RID: 18317 RVA: 0x001C1792 File Offset: 0x001BF992
		public IEnumerator nre(int origVale)
		{
			yield return null;
			this.animator.SetInteger(this.hashID, origVale);
			yield break;
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x001C1792 File Offset: 0x001BF992
		public IEnumerator gdt(int origVale)
		{
			yield return null;
			this.animator.SetInteger(this.hashID, origVale);
			yield break;
		}

		// Token: 0x06004790 RID: 18320 RVA: 0x001C17A8 File Offset: 0x001BF9A8
		public virtual void fvw()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymq();
			this.intValue = 0;
		}

		// Token: 0x06004791 RID: 18321 RVA: 0x001C17D0 File Offset: 0x001BF9D0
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

		// Token: 0x06004792 RID: 18322 RVA: 0x001C1810 File Offset: 0x001BFA10
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			int integer = this.animator.GetInteger(this.hashID);
			this.animator.SetInteger(this.hashID, this.intValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(integer));
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004793 RID: 18323 RVA: 0x001C1894 File Offset: 0x001BFA94
		public virtual void jmx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x001C18D4 File Offset: 0x001BFAD4
		public virtual void edv()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymr();
			this.intValue = 0;
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x001C1792 File Offset: 0x001BF992
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public IEnumerator ResetValue(int origVale)
		{
			yield return null;
			this.animator.SetInteger(this.hashID, origVale);
			yield break;
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x001C18F9 File Offset: 0x001BFAF9
		public virtual void moy()
		{
			this.targetGameObject = null;
			this.paramaterName = a.yms();
			this.intValue = 0;
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x001C191E File Offset: 0x001BFB1E
		public virtual void gep()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymt();
			this.intValue = 0;
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x001C1943 File Offset: 0x001BFB43
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
			this.intValue = 0;
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x001C1968 File Offset: 0x001BFB68
		public virtual void ewy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400163A RID: 5690
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400163B RID: 5691
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x0400163C RID: 5692
		[Tooltip("The value of the int parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt intValue;

		// Token: 0x0400163D RID: 5693
		[Tooltip("Should the value be reverted back to its original value after it has been set?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool setOnce;

		// Token: 0x0400163E RID: 5694
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int hashID;

		// Token: 0x0400163F RID: 5695
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001640 RID: 5696
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
