using System;
using System.Collections.Generic;

namespace GamepadDesk {
    internal sealed class Gestures {
        sealed class State { internal bool Down, Held, Second, Pending; internal double Press, Deadline; }
        sealed class Pulse { internal string Action; internal double Until; }
        readonly Dictionary<string,State> states=new Dictionary<string,State>();
        readonly List<Pulse> pulses=new List<Pulse>();
        double now;
        void Fire(string action) {
            if (action==null || action=="none") return;
            pulses.Add(new Pulse { Action=action, Until=now+0.07 });
        }
        internal HashSet<string> Update(HashSet<string> down, Profile p, double dt) {
            now+=Math.Max(0,dt);
            for (int i=pulses.Count-1;i>=0;i--) if (pulses[i].Until<=now) pulses.RemoveAt(i);
            HashSet<string> actions=new HashSet<string>();
            foreach (string button in Profile.Buttons) {
                string single=p.Bindings[button], twice=p.DoubleBindings[button], hold=p.HoldBindings[button];
                bool isDown=down.Contains(button);
                if (twice=="none" && hold=="none") { if (isDown) Engine.AddAction(actions,single); continue; }
                State s; if (!states.TryGetValue(button,out s)) { s=new State(); states[button]=s; }
                if (isDown && !s.Down) {
                    s.Second=s.Pending && now<=s.Deadline;
                    if (s.Pending && !s.Second) Fire(single);
                    s.Pending=false; s.Held=false; s.Press=now;
                }
                if (isDown && !s.Held && hold!="none" && now-s.Press>=p.HoldMs/1000.0) {
                    if (s.Second) { Fire(single); s.Second=false; }
                    s.Held=true;
                }
                if (!isDown && s.Down) {
                    if (!s.Held) {
                        if (s.Second) Fire(twice);
                        else if (twice!="none") { s.Pending=true; s.Deadline=now+p.DoubleMs/1000.0; }
                        else Fire(single);
                    }
                    s.Held=false; s.Second=false;
                }
                if (s.Pending && !isDown && now>=s.Deadline) { Fire(single); s.Pending=false; }
                s.Down=isDown;
                if (s.Held && isDown) Engine.AddAction(actions,hold);
            }
            foreach (Pulse pulse in pulses) Engine.AddAction(actions,pulse.Action);
            return actions;
        }
        internal void Reset() { states.Clear(); pulses.Clear(); now=0; }
    }
}
