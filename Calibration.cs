using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace GamepadDesk {
    internal sealed class CalibrationDialog : MonochromeForm {
        readonly Func<Snapshot> read; readonly Timer timer=new Timer(); readonly Stopwatch clock=new Stopwatch();
        readonly Label status; readonly Button start; readonly Panel progress; readonly Panel track;
        readonly double[] sum=new double[4], min={1,1,1,1}, max={-1,-1,-1,-1}; int samples; string device;
        internal double[] Centers, Minimums, Maximums;
        internal string Device { get { return device; } }
        internal CalibrationDialog(Func<Snapshot> read) {
            this.read=read; Text="Калибровка стиков"; BackColor=Theme.Side; ForeColor=Theme.Text; Font=Theme.Font(10,FontStyle.Regular);
            FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; MaximizeBox=false; MinimizeBox=false; ShowInTaskbar=false; ClientSize=new Size(440,225);
            Label title=Theme.Label("Калибровка стиков",15,Theme.Text,FontStyle.Bold); title.SetBounds(20,12,400,34); Controls.Add(title);
            status=Theme.Label("Положите геймпад ровно. После запуска не трогайте стики, затем плавно прокрутите оба стика по кругу.",10,Theme.Muted,FontStyle.Regular);
            status.SetBounds(20,53,400,72); Controls.Add(status);
            track=new Panel(); track.BackColor=Theme.Border; track.SetBounds(20,134,400,6); Controls.Add(track);
            progress=new Panel(); progress.BackColor=Theme.Active; progress.SetBounds(0,0,0,6); track.Controls.Add(progress);
            start=Theme.Button("Начать",true); start.SetBounds(220,165,105,37); Controls.Add(start); start.Click+=delegate { Begin(); };
            Button cancel=Theme.Button("Отмена",false); cancel.SetBounds(332,165,88,37); cancel.Click+=delegate { Close(); }; Controls.Add(cancel); CancelButton=cancel;
            timer.Interval=30; timer.Tick+=delegate { Sample(); };
        }
        void Begin() {
            Snapshot s=read(); if (s==null) { status.Text="Подключите контроллер и повторите попытку."; return; }
            device=s.Device; samples=0; Array.Clear(sum,0,4); for (int i=0;i<4;i++) { min[i]=1; max[i]=-1; }
            start.Enabled=false; clock.Restart(); timer.Start();
        }
        void Sample() {
            Snapshot s=read(); if (s==null || s.Device!=device) { timer.Stop(); start.Enabled=true; status.Text="Контроллер отключён. Повторите калибровку."; return; }
            double t=clock.Elapsed.TotalSeconds; double[] v={s.LX,s.LY,s.RX,s.RY};
            progress.Width=(int)(track.Width*Math.Min(1,t/7.0));
            if (t<2) { status.Text="Не трогайте стики. Измеряем положение покоя."; samples++; for (int i=0;i<4;i++) sum[i]+=v[i]; }
            else { status.Text="Плавно прокрутите оба стика по кругу до краёв."; for (int i=0;i<4;i++) { min[i]=Math.Min(min[i],v[i]); max[i]=Math.Max(max[i],v[i]); } }
            if (t<7) return;
            timer.Stop(); start.Enabled=true;
            double[] center=new double[4]; bool valid=samples>0;
            for (int i=0;i<4;i++) { center[i]=sum[i]/Math.Max(1,samples); if (Math.Abs(center[i])>0.4 || min[i]>center[i]-0.45 || max[i]<center[i]+0.45) valid=false; }
            if (!valid) { status.Text="Не удалось измерить полный ход. Повторите и прокрутите оба стика до краёв."; return; }
            Centers=center; Minimums=(double[])min.Clone(); Maximums=(double[])max.Clone(); DialogResult=DialogResult.OK; Close();
        }
        protected override void Dispose(bool disposing) { if (disposing) timer.Dispose(); base.Dispose(disposing); }
    }
}
