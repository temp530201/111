using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000490 RID: 1168
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Fades the animation over a period of time and fades other animations out. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CrossFade : Action
	{
		// Token: 0x06004823 RID: 18467 RVA: 0x001C2DA0 File Offset: 0x001C0FA0
		public virtual void hsq()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yog();
			this.animationSpeed = 5351f;
			this.fadeLength = 9578f;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x001C2DE0 File Offset: 0x001C0FE0
		public virtual void mzu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x001C2E20 File Offset: 0x001C1020
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.s();
			this.animationSpeed = 1f;
			this.fadeLength = 0.3f;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x001C2E60 File Offset: 0x001C1060
		public virtual void fvd()
		{
			this.targetGameObject = null;
			this.animationName.Value = a.yoh();
			this.animationSpeed = 762f;
			this.fadeLength = -937f;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x001C2EA0 File Offset: 0x001C10A0
		public virtual void fjj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x001C2EE0 File Offset: 0x001C10E0
		public virtual void fhs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x001C2F20 File Offset: 0x001C1120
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

		// Token: 0x0600482A RID: 18474 RVA: 0x001C2F60 File Offset: 0x001C1160
		public virtual void glt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x001C2FA0 File Offset: 0x001C11A0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			this.animation[this.animationName.Value].speed = this.animationSpeed.Value;
			if (this.animation[this.animationName.Value].speed < 0f)
			{
				this.animation[this.animationName.Value].time = this.animation[this.animationName.Value].length;
			}
			this.animation.CrossFade(this.animationName.Value, this.fadeLength.Value, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x04001675 RID: 5749
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001676 RID: 5750
		[Tooltip("The name of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString animationName;

		// Token: 0x04001677 RID: 5751
		[Tooltip("The speed of the animation. Use a negative value to play the animation backwards")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat animationSpeed = 1f;

		// Token: 0x04001678 RID: 5752
		[Tooltip("The amount of time it takes to blend")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat fadeLength = 0.3f;

		// Token: 0x04001679 RID: 5753
		[Tooltip("The play mode of the animation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public PlayMode playMode;

		// Token: 0x0400167A RID: 5754
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x0400167B RID: 5755
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
