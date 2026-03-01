using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000494 RID: 1172
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Plays animation without any blending. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Play : Action
	{
		// Token: 0x06004850 RID: 18512 RVA: 0x001C3774 File Offset: 0x001C1974
		public virtual TaskStatus feo()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.you());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Play();
			}
			else
			{
				this.animation.Play(this.animationName.Value, this.playMode);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004851 RID: 18513 RVA: 0x001C37DC File Offset: 0x001C19DC
		public virtual TaskStatus jeg()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yov());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Play();
			}
			else
			{
				this.animation.Play(this.animationName.Value, this.playMode);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004852 RID: 18514 RVA: 0x001C3844 File Offset: 0x001C1A44
		public virtual void ctw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004853 RID: 18515 RVA: 0x001C3884 File Offset: 0x001C1A84
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.s();
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004854 RID: 18516 RVA: 0x001C38A4 File Offset: 0x001C1AA4
		public virtual void mex()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004855 RID: 18517 RVA: 0x001C38E4 File Offset: 0x001C1AE4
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
				this.animation.Play();
			}
			else
			{
				this.animation.Play(this.animationName.Value, this.playMode);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004856 RID: 18518 RVA: 0x001C394C File Offset: 0x001C1B4C
		public virtual void dyf()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004857 RID: 18519 RVA: 0x001C398C File Offset: 0x001C1B8C
		public virtual void kaa()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004858 RID: 18520 RVA: 0x001C39CC File Offset: 0x001C1BCC
		public virtual TaskStatus mxb()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yow());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Play();
			}
			else
			{
				this.animation.Play(this.animationName.Value, this.playMode);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004859 RID: 18521 RVA: 0x001C3A34 File Offset: 0x001C1C34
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

		// Token: 0x0600485B RID: 18523 RVA: 0x001C3A74 File Offset: 0x001C1C74
		public virtual TaskStatus ji()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yox());
				return TaskStatus.Failure;
			}
			if (string.IsNullOrEmpty(this.animationName.Value))
			{
				this.animation.Play();
			}
			else
			{
				this.animation.Play(this.animationName.Value, this.playMode);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400168B RID: 5771
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400168C RID: 5772
		[Tooltip("The name of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString animationName;

		// Token: 0x0400168D RID: 5773
		[Tooltip("The play mode of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public PlayMode playMode;

		// Token: 0x0400168E RID: 5774
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x0400168F RID: 5775
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
