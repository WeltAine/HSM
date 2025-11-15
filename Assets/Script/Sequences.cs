using UnityEngine;


namespace HSM
{
    public interface ISequence
    {
        bool IsDone { get; }//序列是否完成
        void Start();//开始序列
        bool Update();//序列执行
    }

    //立即结束序列，类似于空序列
    public class NoopPhase : ISequence
    {
        public bool IsDone { get; private set; }

        public void Start() => IsDone = true;

        public bool Update() => IsDone;
    }

}
