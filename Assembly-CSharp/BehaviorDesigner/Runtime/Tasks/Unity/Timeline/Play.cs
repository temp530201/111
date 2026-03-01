using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Playables;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Timeline
{
	// Token: 0x02000317 RID: 791
	[TaskCategory("Unity/Timeline")]
	[TaskDescription("Instatiates a Playable using the provided PlayableAsset and starts playback.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Play : Action
	{
		// Token: 0x06003B16 RID: 15126 RVA: 0x001A4E48 File Offset: 0x001A3048
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x001A4E90 File Offset: 0x001A3090
		public virtual void jrg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B19 RID: 15129 RVA: 0x001A4ED7 File Offset: 0x001A30D7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.playableAsset = null;
			this.stopWhenComplete = false;
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x001A4EF4 File Offset: 0x001A30F4
		public virtual void gra()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x001A4F3C File Offset: 0x001A313C
		public virtual void hmv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x001A4F84 File Offset: 0x001A3184
		public virtual void oiq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B1D RID: 15133 RVA: 0x001A4FCC File Offset: 0x001A31CC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrs());
				return TaskStatus.Failure;
			}
			if (this.playbackStarted)
			{
				if (this.stopWhenComplete.Value && this.playableDirector.state == PlayState.Playing)
				{
					return TaskStatus.Running;
				}
				return TaskStatus.Success;
			}
			else
			{
				if (this.playableAsset == null)
				{
					this.playableDirector.Play();
				}
				else
				{
					this.playableDirector.Play(this.playableAsset);
				}
				this.playbackStarted = true;
				if (!this.stopWhenComplete.Value)
				{
					return TaskStatus.Success;
				}
				return TaskStatus.Running;
			}
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x001A4ED7 File Offset: 0x001A30D7
		public virtual void gef()
		{
			this.targetGameObject = null;
			this.playableAsset = null;
			this.stopWhenComplete = false;
		}

		// Token: 0x06003B1F RID: 15135 RVA: 0x001A4ED7 File Offset: 0x001A30D7
		public virtual void bze()
		{
			this.targetGameObject = null;
			this.playableAsset = null;
			this.stopWhenComplete = false;
		}

		// Token: 0x06003B20 RID: 15136 RVA: 0x001A5060 File Offset: 0x001A3260
		public virtual TaskStatus osp()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xsa());
				return TaskStatus.Failure;
			}
			if (this.playbackStarted)
			{
				if (this.stopWhenComplete.Value && this.playableDirector.state == PlayState.Playing)
				{
					return TaskStatus.Running;
				}
				return TaskStatus.Success;
			}
			else
			{
				if (this.playableAsset == null)
				{
					this.playableDirector.Play();
				}
				else
				{
					this.playableDirector.Play(this.playableAsset);
				}
				this.playbackStarted = true;
				if (!this.stopWhenComplete.Value)
				{
					return TaskStatus.Success;
				}
				return TaskStatus.Running;
			}
		}

		// Token: 0x0400114B RID: 4427
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400114C RID: 4428
		[Tooltip("An asset to instantiate a playable from.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public PlayableAsset playableAsset;

		// Token: 0x0400114D RID: 4429
		[Tooltip("Should the task be stopped when the timeline has stopped playing?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool stopWhenComplete;

		// Token: 0x0400114E RID: 4430
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private PlayableDirector playableDirector;

		// Token: 0x0400114F RID: 4431
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;

		// Token: 0x04001150 RID: 4432
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool playbackStarted;
	}
}
