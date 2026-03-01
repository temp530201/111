using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000498 RID: 1176
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Sets animate physics to the specified value. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetAnimatePhysics : Action
	{
		// Token: 0x06004875 RID: 18549 RVA: 0x001C3F88 File Offset: 0x001C2188
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animatePhysics.Value = false;
		}

		// Token: 0x06004876 RID: 18550 RVA: 0x001C3FA0 File Offset: 0x001C21A0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004877 RID: 18551 RVA: 0x001C3FE0 File Offset: 0x001C21E0
		public virtual TaskStatus lvk()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.ypc());
				return TaskStatus.Failure;
			}
			this.animation.animatePhysics = this.animatePhysics.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004879 RID: 18553 RVA: 0x001C4013 File Offset: 0x001C2213
		public virtual TaskStatus mno()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.ypd());
				return TaskStatus.Failure;
			}
			this.animation.animatePhysics = this.animatePhysics.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600487A RID: 18554 RVA: 0x001C4046 File Offset: 0x001C2246
		public virtual TaskStatus oru()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.ype());
				return TaskStatus.Failure;
			}
			this.animation.animatePhysics = this.animatePhysics.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600487B RID: 18555 RVA: 0x001C4079 File Offset: 0x001C2279
		public virtual TaskStatus omf()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.ypf());
				return TaskStatus.Failure;
			}
			this.animation.animatePhysics = this.animatePhysics.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600487C RID: 18556 RVA: 0x001C40AC File Offset: 0x001C22AC
		public virtual void ixg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600487D RID: 18557 RVA: 0x001C40EC File Offset: 0x001C22EC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			this.animation.animatePhysics = this.animatePhysics.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0400169D RID: 5789
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400169E RID: 5790
		[Tooltip("Are animations executed in the physics loop?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool animatePhysics;

		// Token: 0x0400169F RID: 5791
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x040016A0 RID: 5792
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
