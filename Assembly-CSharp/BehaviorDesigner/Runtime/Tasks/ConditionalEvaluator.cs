using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C5 RID: 709
	[TaskDescription("Evaluates the specified conditional task. If the conditional task returns success then the child task is run and the child status is returned. If the conditional task does not return success then the child task is not run and a failure status is immediately returned.")]
	[TaskIcon("{SkinColor}ConditionalEvaluatorIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ConditionalEvaluator : Decorator
	{
		// Token: 0x06003838 RID: 14392 RVA: 0x0019F05C File Offset: 0x0019D25C
		public virtual TaskStatus olh(TaskStatus status)
		{
			if (this.conditionalTaskFailed)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x0019F069 File Offset: 0x0019D269
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.checkConditionalTask = true;
			this.conditionalTaskFailed = false;
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnEnd();
			}
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x0019F093 File Offset: 0x0019D293
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			if (this.checkConditionalTask)
			{
				this.checkConditionalTask = false;
				this.OnUpdate();
			}
			return !this.conditionalTaskFailed && (this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running);
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x0019F0C8 File Offset: 0x0019D2C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x0019F0D4 File Offset: 0x0019D2D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			TaskStatus taskStatus = this.conditionalTask.OnUpdate();
			this.conditionalTaskFailed = this.conditionalTask == null || taskStatus == TaskStatus.Failure;
			return taskStatus;
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x0019F104 File Offset: 0x0019D304
		public virtual void exc()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.Owner = base.Owner;
				this.conditionalTask.GameObject = this.gameObject;
				this.conditionalTask.Transform = this.transform;
				this.conditionalTask.OnAwake();
			}
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x0019F093 File Offset: 0x0019D293
		public virtual bool dns()
		{
			if (this.checkConditionalTask)
			{
				this.checkConditionalTask = false;
				this.OnUpdate();
			}
			return !this.conditionalTaskFailed && (this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running);
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x0019F166 File Offset: 0x0019D366
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.conditionalTask = null;
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x0019F069 File Offset: 0x0019D269
		public virtual void hoa()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.checkConditionalTask = true;
			this.conditionalTaskFailed = false;
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnEnd();
			}
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x0019F069 File Offset: 0x0019D269
		public virtual void byc()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.checkConditionalTask = true;
			this.conditionalTaskFailed = false;
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnEnd();
			}
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x0019F05C File Offset: 0x0019D25C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus(TaskStatus status)
		{
			if (this.conditionalTaskFailed)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x06003844 RID: 14404 RVA: 0x0019F16F File Offset: 0x0019D36F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnStart();
			}
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x0019F184 File Offset: 0x0019D384
		public virtual void hcs()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.Owner = base.Owner;
				this.conditionalTask.GameObject = this.gameObject;
				this.conditionalTask.Transform = this.transform;
				this.conditionalTask.OnAwake();
			}
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x0019F16F File Offset: 0x0019D36F
		public virtual void eiw()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnStart();
			}
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x0019F1D7 File Offset: 0x0019D3D7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanReevaluate()
		{
			return this.reevaluate.Value;
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x0019F16F File Offset: 0x0019D36F
		public virtual void cnw()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnStart();
			}
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x0019F166 File Offset: 0x0019D366
		public virtual void dip()
		{
			this.conditionalTask = null;
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x0019F166 File Offset: 0x0019D366
		public virtual void iws()
		{
			this.conditionalTask = null;
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x0019F05C File Offset: 0x0019D25C
		public virtual TaskStatus myf(TaskStatus status)
		{
			if (this.conditionalTaskFailed)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x0019F0C8 File Offset: 0x0019D2C8
		public virtual void bcf(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x0001A436 File Offset: 0x00018636
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OverrideStatus()
		{
			return TaskStatus.Failure;
		}

		// Token: 0x0600384E RID: 14414 RVA: 0x0019F1E4 File Offset: 0x0019D3E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			if (this.conditionalTask != null)
			{
				this.conditionalTask.Owner = base.Owner;
				this.conditionalTask.GameObject = this.gameObject;
				this.conditionalTask.Transform = this.transform;
				this.conditionalTask.OnAwake();
			}
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x0019F069 File Offset: 0x0019D269
		public virtual void knv()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.checkConditionalTask = true;
			this.conditionalTaskFailed = false;
			if (this.conditionalTask != null)
			{
				this.conditionalTask.OnEnd();
			}
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x0019F1D7 File Offset: 0x0019D3D7
		public virtual bool hes()
		{
			return this.reevaluate.Value;
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x0019F166 File Offset: 0x0019D366
		public virtual void kzb()
		{
			this.conditionalTask = null;
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x0019F05C File Offset: 0x0019D25C
		public virtual TaskStatus koy(TaskStatus status)
		{
			if (this.conditionalTaskFailed)
			{
				return TaskStatus.Failure;
			}
			return status;
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x0019F237 File Offset: 0x0019D437
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override string OnDrawNodeText()
		{
			if (this.conditionalTask == null || !this.graphLabel)
			{
				return string.Empty;
			}
			return this.conditionalTask.GetType().Name;
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x0019F093 File Offset: 0x0019D293
		public virtual bool cqd()
		{
			if (this.checkConditionalTask)
			{
				this.checkConditionalTask = false;
				this.OnUpdate();
			}
			return !this.conditionalTaskFailed && (this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running);
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x0019F237 File Offset: 0x0019D437
		public virtual string bkv()
		{
			if (this.conditionalTask == null || !this.graphLabel)
			{
				return string.Empty;
			}
			return this.conditionalTask.GetType().Name;
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x0019F237 File Offset: 0x0019D437
		public virtual string gxd()
		{
			if (this.conditionalTask == null || !this.graphLabel)
			{
				return string.Empty;
			}
			return this.conditionalTask.GetType().Name;
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x0019F166 File Offset: 0x0019D366
		public virtual void cva()
		{
			this.conditionalTask = null;
		}

		// Token: 0x0400103A RID: 4154
		[Tooltip("Should the conditional task be reevaluated every tick?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool reevaluate;

		// Token: 0x0400103B RID: 4155
		[InspectTask]
		[Tooltip("The conditional task to evaluate")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public Conditional conditionalTask;

		// Token: 0x0400103C RID: 4156
		[Tooltip("Should the inspected conditional task be labeled within the graph?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool graphLabel;

		// Token: 0x0400103D RID: 4157
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;

		// Token: 0x0400103E RID: 4158
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool checkConditionalTask = true;

		// Token: 0x0400103F RID: 4159
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool conditionalTaskFailed;
	}
}
