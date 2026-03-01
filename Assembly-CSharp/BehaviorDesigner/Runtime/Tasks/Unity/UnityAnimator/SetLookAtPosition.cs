using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator
{
	// Token: 0x02000486 RID: 1158
	[TaskCategory("Unity/Animator")]
	[TaskDescription("Sets the look at position. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetLookAtPosition : Action
	{
		// Token: 0x060047B8 RID: 18360 RVA: 0x001C1D07 File Offset: 0x001BFF07
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.position = Vector3.zero;
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x001C1D19 File Offset: 0x001BFF19
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ykj());
				return TaskStatus.Failure;
			}
			if (!this.positionSet)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060047BA RID: 18362 RVA: 0x001C1D40 File Offset: 0x001BFF40
		public virtual void dzy()
		{
			this.animator = base.GetComponent<Animator>();
			this.positionSet = false;
		}

		// Token: 0x060047BB RID: 18363 RVA: 0x001C1D55 File Offset: 0x001BFF55
		public virtual TaskStatus dbs()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymy());
				return TaskStatus.Failure;
			}
			if (!this.positionSet)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x001C1D7C File Offset: 0x001BFF7C
		public virtual void hri()
		{
			if (this.animator == null)
			{
				return;
			}
			this.animator.SetLookAtPosition(this.position.Value);
			this.positionSet = true;
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x001C1D40 File Offset: 0x001BFF40
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.animator = base.GetComponent<Animator>();
			this.positionSet = false;
		}

		// Token: 0x060047BE RID: 18366 RVA: 0x001C1D07 File Offset: 0x001BFF07
		public virtual void brw()
		{
			this.position = Vector3.zero;
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x001C1D7C File Offset: 0x001BFF7C
		public virtual void iru()
		{
			if (this.animator == null)
			{
				return;
			}
			this.animator.SetLookAtPosition(this.position.Value);
			this.positionSet = true;
		}

		// Token: 0x060047C0 RID: 18368 RVA: 0x001C1D7C File Offset: 0x001BFF7C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAnimatorIK()
		{
			if (this.animator == null)
			{
				return;
			}
			this.animator.SetLookAtPosition(this.position.Value);
			this.positionSet = true;
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x001C1D7C File Offset: 0x001BFF7C
		public virtual void omf()
		{
			if (this.animator == null)
			{
				return;
			}
			this.animator.SetLookAtPosition(this.position.Value);
			this.positionSet = true;
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x001C1D7C File Offset: 0x001BFF7C
		public virtual void ghc()
		{
			if (this.animator == null)
			{
				return;
			}
			this.animator.SetLookAtPosition(this.position.Value);
			this.positionSet = true;
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x001C1DAA File Offset: 0x001BFFAA
		public virtual TaskStatus jiu()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.ymz());
				return TaskStatus.Failure;
			}
			if (!this.positionSet)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x001C1DD1 File Offset: 0x001BFFD1
		public virtual TaskStatus odb()
		{
			if (this.animator == null)
			{
				Debug.LogWarning(a.yna());
				return TaskStatus.Failure;
			}
			if (!this.positionSet)
			{
				return TaskStatus.Running;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x001C1D07 File Offset: 0x001BFF07
		public virtual void nru()
		{
			this.position = Vector3.zero;
		}

		// Token: 0x0400164A RID: 5706
		[Tooltip("The position to lookAt")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 position;

		// Token: 0x0400164B RID: 5707
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animator animator;

		// Token: 0x0400164C RID: 5708
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool positionSet;
	}
}
