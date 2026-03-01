using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000481 RID: 1153
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the float parameter on an animator. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetFloatParameter : Action
	{
		// Token: 0x06004769 RID: 18281 RVA: 0x001C140E File Offset: 0x001BF60E
		public virtual void fea()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymn();
			this.floatValue = -1381f;
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x001C1437 File Offset: 0x001BF637
		public virtual void llu()
		{
			this.targetGameObject = null;
			this.paramaterName = a.ymo();
			this.floatValue = -4885f;
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x001C1460 File Offset: 0x001BF660
		public IEnumerator uo(float origVale)
		{
			yield return null;
			this.animator.SetFloat(this.hashID, origVale);
			yield break;
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x001C1460 File Offset: 0x001BF660
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public IEnumerator ResetValue(float origVale)
		{
			yield return null;
			this.animator.SetFloat(this.hashID, origVale);
			yield break;
		}

		// Token: 0x0600476E RID: 18286 RVA: 0x001C1478 File Offset: 0x001BF678
		public virtual void orb()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600476F RID: 18287 RVA: 0x001C14B8 File Offset: 0x001BF6B8
		public virtual TaskStatus pi()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymp());
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			float @float = this.animator.GetFloat(this.hashID);
			this.animator.SetFloat(this.hashID, this.floatValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(@float));
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004770 RID: 18288 RVA: 0x001C153A File Offset: 0x001BF73A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = a.s();
			this.floatValue = 0f;
		}

		// Token: 0x06004771 RID: 18289 RVA: 0x001C1460 File Offset: 0x001BF660
		public IEnumerator kzq(float origVale)
		{
			yield return null;
			this.animator.SetFloat(this.hashID, origVale);
			yield break;
		}

		// Token: 0x06004772 RID: 18290 RVA: 0x001C1564 File Offset: 0x001BF764
		public virtual void jt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004773 RID: 18291 RVA: 0x001C15A4 File Offset: 0x001BF7A4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			float @float = this.animator.GetFloat(this.hashID);
			this.animator.SetFloat(this.hashID, this.floatValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(@float));
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004774 RID: 18292 RVA: 0x001C1460 File Offset: 0x001BF660
		public IEnumerator kbf(float origVale)
		{
			yield return null;
			this.animator.SetFloat(this.hashID, origVale);
			yield break;
		}

		// Token: 0x06004775 RID: 18293 RVA: 0x001C1460 File Offset: 0x001BF660
		public IEnumerator jch(float origVale)
		{
			yield return null;
			this.animator.SetFloat(this.hashID, origVale);
			yield break;
		}

		// Token: 0x06004776 RID: 18294 RVA: 0x001C1628 File Offset: 0x001BF828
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

		// Token: 0x0400162F RID: 5679
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001630 RID: 5680
		[Tooltip("The name of the parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString paramaterName;

		// Token: 0x04001631 RID: 5681
		[Tooltip("The value of the float parameter")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat floatValue;

		// Token: 0x04001632 RID: 5682
		[Tooltip("Should the value be reverted back to its original value after it has been set?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool setOnce;

		// Token: 0x04001633 RID: 5683
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int hashID;

		// Token: 0x04001634 RID: 5684
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x04001635 RID: 5685
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
