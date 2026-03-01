using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x0200049A RID: 1178
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Stops an animation. Stops all animations if animationName is blank. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Stop : Action
	{
		// Token: 0x06004886 RID: 18566 RVA: 0x001C4260 File Offset: 0x001C2460
		public virtual void kuq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x001C42A0 File Offset: 0x001C24A0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName = a.s();
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x001C42BC File Offset: 0x001C24BC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Stop();
			}
			else
			{
				this.animation.Stop(this.animationName.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x001C431C File Offset: 0x001C251C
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

		// Token: 0x0600488B RID: 18571 RVA: 0x001C435C File Offset: 0x001C255C
		public virtual void jsy()
		{
			this.targetGameObject = null;
			this.animationName = a.ypg();
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x001C4378 File Offset: 0x001C2578
		public virtual TaskStatus lhx()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yph());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Stop();
			}
			else
			{
				this.animation.Stop(this.animationName.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x001C43D8 File Offset: 0x001C25D8
		public virtual TaskStatus bim()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.ypi());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Stop();
			}
			else
			{
				this.animation.Stop(this.animationName.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x040016A5 RID: 5797
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040016A6 RID: 5798
		[Tooltip("The name of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString animationName;

		// Token: 0x040016A7 RID: 5799
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x040016A8 RID: 5800
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
