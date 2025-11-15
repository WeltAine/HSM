using System.Collections.Generic;
using System.Reflection;
using UnityEngine;


namespace HSM 
{
    public class StateMachineBuilder
    {
        private State root;
    

        public StateMachineBuilder(State root)
        {
            this.root = root;
        }

        public StateMachine Build()
        {
            var stateMachine = new StateMachine(root);
            Wire(root, stateMachine, new HashSet<State>());
            return stateMachine;
        }

        private void Wire(State node, StateMachine machine, HashSet<State> visited)
        {
            //虽然我还不太理解反射的意义是什么，感觉就是为了突破可访问性
            //不过这是一个好机会，可以学着用用

            //递归底线
            if (node == null) return;
            if (!visited.Add(node)) return;

            //设置查找范围
            BindingFlags flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy;
            //在类型元数据中查找特定字段
            var machineField = typeof(State).GetField("stateMachine", flag);
            //注入！！！(注入应该是这个意思吧）
            if(machine != null) machineField.SetValue(node, machine);


            //递归
            var fields = node.GetType().GetFields(flag);//这个GetType()获取的是运行时类型是么？？？
            foreach (var field in fields) {

                if (!typeof(State).IsAssignableFrom(field.FieldType)) continue;//如果field不可以赋值给State类型（也就是存在继承关系）
                if(field.Name == "parent") continue;

                var child = (State)field.GetValue(node);
                if (child == null || !ReferenceEquals(child.parent, node)) continue;//不使用==，防止多态与重载
                Wire(child, machine, visited);
            }


            //总地来说，反射可以帮助我们处理意料中的未知，就像基础架构的图中并没有child而是只有parent
            //但是可以预见，实际的使用者大抵是会设计一个child的，但可见性，字段名字什么的对此时的我们来说就是未知，是不可访问的
            //所以需要用到运行时（黑夜）反射，去摸出内容
        }

    }

}

