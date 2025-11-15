//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using UnityEngine;

//namespace HSM
//{
//    public enum ActivityMode { Inactive, Activating, Active, Deactivating};
//    //未活动，正在激活，活动，正在结束

//    public interface IActivity
//    {
//        ActivityMode Mode { get; }
//        Task ActivateAsync(ConcellationToken ct);//激活活动
//        Task DeactivateAsync(ConcellationToken ct);//关闭活动
//    }

//    public abstract class Activity : IActivity
//    {
//        public ActivityMode Mode { get; private set; } = ActivityMode.Inactive;

//        public virtual async Task ActivateAsync(ConcellationToken ct)
//        {
//            if (Mode != ActivityMode.Inactive) return;

//            Mode = ActivityMode.Activating;
//            await Task.CompletedTask;//???

//            Mode = ActivityMode.Active;

//        }

//        public async Task DeactivateAsync(ConcellationToken ct)
//        {
//            if (Mode != ActivityMode.Active) return;

//            Mode = ActivityMode.Deactivating;
//            await Task.CompletedTask;

//            Mode = ActivityMode.Inactive;
//        }
//    }

//    public class DelayActivationActivity : Activity
//    {
//        public float seconds = 0.2f;

//        public override async Task ActivateAsync(ConcellationToken ct)
//        {
//            await Task.Delay(TimeSpan.FromSeconds(seconds), ct);
//            await base.ActivateAsync(ct);
//        }
//    }
//}
