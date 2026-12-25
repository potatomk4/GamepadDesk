using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GamepadDesk {
    internal sealed class ControllerView : Control {
        internal event Action<string> ControlSelected;
        readonly ToolTip tip=new ToolTip();
        Snapshot snapshot; string hover="";
        sealed class Spot {
            internal string Id, Text; internal float X,Y,R;
            internal Spot(string id,string text,float x,float y,float r) { Id=id; Text=text; X=x; Y=y; R=r; }
        }
        static readonly Spot[] xboxSpots={
            new Spot("LT","LT",65,13,12),new Spot("RT","RT",195,13,12),
            new Spot("LB","LB",65,29,13),new Spot("RB","RB",195,29,13),
            new Spot("Back","◀",116,59,9),new Spot("Start","▶",145,59,9),
            new Spot("Y","Y",205,43,9),new Spot("B","B",224,62,9),new Spot("A","A",205,81,9),new Spot("X","X",186,62,9),
            new Spot("Up","▲",96,88,8),new Spot("Down","▼",96,118,8),new Spot("Left","◀",81,103,8),new Spot("Right","▶",111,103,8),
            new Spot("LS","LS",69,62,8),new Spot("LeftStick","",69,62,19),
            new Spot("RS","RS",161,103,8),new Spot("RightStick","",161,103,19)
        };
        static readonly Spot[] psSpots={
            new Spot("LT","L2",65,13,12),new Spot("RT","R2",195,13,12),new Spot("LB","L1",65,29,13),new Spot("RB","R1",195,29,13),
            new Spot("Back","Cr",103,40,9),new Spot("Start","Op",157,40,9),new Spot("Extra2","TP",130,55,13),
            new Spot("Extra1","PS",130,81,9),new Spot("Extra3","M",130,104,8),
            new Spot("Y","△",205,43,9),new Spot("B","○",224,62,9),new Spot("A","×",205,81,9),new Spot("X","□",186,62,9),
            new Spot("Up","▲",59,47,8),new Spot("Down","▼",59,77,8),new Spot("Left","◀",44,62,8),new Spot("Right","▶",74,62,8),
            new Spot("LS","L3",97,102,8),new Spot("LeftStick","",97,102,19),new Spot("RS","R3",163,102,8),new Spot("RightStick","",163,102,19)
        };
        Spot[] Spots { get { return snapshot!=null && snapshot.PlayStation ? psSpots : xboxSpots; } }
        internal ControllerView() {
            SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);
            BackColor=Theme.Card; AccessibleName="Схема контроллера";
        }
        internal void SetSnapshot(Snapshot s) {
            bool changed=(snapshot==null)!=(s==null);
            if (!changed && s!=null) {
                changed=s.Generic!=snapshot.Generic || s.PlayStation!=snapshot.PlayStation || !s.Down.SetEquals(snapshot.Down) ||
                    Math.Abs(s.LX-snapshot.LX)>0.04 || Math.Abs(s.LY-snapshot.LY)>0.04 ||
                    Math.Abs(s.RX-snapshot.RX)>0.04 || Math.Abs(s.RY-snapshot.RY)>0.04;
            }
            if (changed) { snapshot=s; Invalidate(); }
        }
        void Transform(out float scale,out float ox,out float oy) {
            scale=Math.Min(ClientSize.Width/260f,ClientSize.Height/150f);
            ox=(ClientSize.Width-260*scale)/2; oy=(ClientSize.Height-150*scale)/2;
        }
        string Hit(Point p) {
            float scale,ox,oy; Transform(out scale,out ox,out oy); if (scale<=0) return "";
            float x=(p.X-ox)/scale,y=(p.Y-oy)/scale;
            foreach (Spot s in Spots) if ((x-s.X)*(x-s.X)+(y-s.Y)*(y-s.Y)<=s.R*s.R) return s.Id;
            return "";
        }
        string Help(string id) {
            if (snapshot!=null && snapshot.PlayStation) {
                string[] ids={"A","B","X","Y","LB","RB","LT","RT","Back","Start","LS","RS","Extra1","Extra2","Extra3"};
                string[] names={"Крестик","Круг","Квадрат","Треугольник","L1","R1","L2","R2","Create / Share","Options","L3","R3","PS","Сенсорная панель","Микрофон"};
                int n=Array.IndexOf(ids,id); if (n>=0) return names[n];
            }
            if (snapshot!=null && snapshot.Generic) {
                string[] ids={"A","B","X","Y","LB","RB","Back","Start","LS","RS","Extra1","Extra2","Extra3","Extra4","Extra5","Extra6"};
                int n=Array.IndexOf(ids,id); if (n>=0) return "Кнопка " +(n+1);
            }
            if (id=="LeftStick") return "Левый стик · режим"; if (id=="RightStick") return "Правый стик · режим";
            if (id=="LS") return "Нажатие левого стика"; if (id=="RS") return "Нажатие правого стика";
            if (id=="Back") return "Back / View"; if (id=="Start") return "Start / Menu";
            if (id=="Up" || id=="Down" || id=="Left" || id=="Right") return "Крестовина";
            return id;
        }
        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e); string h=Hit(e.Location); if (h==hover) return;
            hover=h; Cursor=h=="" ? Cursors.Default : Cursors.Hand; tip.SetToolTip(this,h=="" ? "" : Help(h)+" · изменить"); Invalidate();
        }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover=""; Cursor=Cursors.Default; Invalidate(); }
        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e); string h=Hit(e.Location); if (e.Button==MouseButtons.Left && h!="" && ControlSelected!=null) ControlSelected(h);
        }
        bool Active(string id) {
            if (snapshot==null) return false;
            if (id=="LeftStick") return Math.Abs(snapshot.LX)+Math.Abs(snapshot.LY)>0.3;
            if (id=="RightStick") return Math.Abs(snapshot.RX)+Math.Abs(snapshot.RY)>0.3;
            return snapshot.Down.Contains(id);
        }
        void Circle(Graphics g,float x,float y,float r,Color fill,Color line) {
            using (SolidBrush b=new SolidBrush(fill)) g.FillEllipse(b,x-r,y-r,r*2,r*2);
            using (Pen p=new Pen(line,1.4f)) g.DrawEllipse(p,x-r,y-r,r*2,r*2);
        }
        void TextAt(Graphics g,string text,float x,float y,Color color,float size) {
            using (Font f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
            using (SolidBrush b=new SolidBrush(color)) using (StringFormat fmt=new StringFormat()) {
                fmt.Alignment=StringAlignment.Center; fmt.LineAlignment=StringAlignment.Center;
                g.DrawString(text,f,b,new RectangleF(x-15,y-10,30,20),fmt);
            }
        }
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e); float scale,ox,oy; Transform(out scale,out ox,out oy); if (scale<=0) return;
            Graphics g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias; g.TranslateTransform(ox,oy); g.ScaleTransform(scale,scale);
            using (GraphicsPath p=new GraphicsPath()) {
                p.StartFigure(); p.AddBezier(43,35,50,22,72,22,87,28); p.AddBezier(87,28,106,32,153,32,173,28);
                p.AddBezier(173,28,191,22,211,22,219,35); p.AddBezier(219,35,230,52,244,94,247,117);
                p.AddBezier(247,117,250,141,236,148,222,134); p.AddBezier(222,134,210,123,204,117,191,119);
                p.AddBezier(191,119,173,126,149,130,130,127); p.AddBezier(130,127,109,130,86,126,69,119);
                p.AddBezier(69,119,56,117,50,123,38,134); p.AddBezier(38,134,23,148,10,141,13,117);
                p.AddBezier(13,117,16,94,32,52,43,35); p.CloseFigure();
                using (SolidBrush b=new SolidBrush(Theme.Raised)) g.FillPath(b,p);
                using (Pen line=new Pen(Theme.Border,2)) g.DrawPath(line,p);
            }
            foreach (Spot s in Spots) {
                bool active=Active(s.Id), over=hover==s.Id; Color line=over ? Theme.Accent : active ? Theme.Active : Theme.Border;
                Color fill=active ? Theme.Active : Theme.Side;
                if (s.Id=="LeftStick" || s.Id=="RightStick") {
                    Circle(g,s.X,s.Y,19,fill,line);
                    double x=0,y=0; if (snapshot!=null) { x=s.Id=="LeftStick" ? snapshot.LX : snapshot.RX; y=s.Id=="LeftStick" ? snapshot.LY : snapshot.RY; }
                    Circle(g,s.X+(float)x*5,s.Y+(float)y*5,10,Theme.Raised,line); continue;
                }
                if (s.Id=="LS" || s.Id=="RS") continue;
                bool shoulder=s.Id=="LT" || s.Id=="RT" || s.Id=="LB" || s.Id=="RB";
                if (shoulder) {
                    RectangleF r=new RectangleF(s.X-17,s.Y-6,34,12);
                    using (SolidBrush b=new SolidBrush(fill)) g.FillRectangle(b,r);
                    using (Pen p=new Pen(line,1.3f)) g.DrawRectangle(p,r.X,r.Y,r.Width,r.Height);
                } else Circle(g,s.X,s.Y,s.R,fill,line);
                string label=s.Text;
                if (snapshot!=null && snapshot.Generic) {
                    if (s.Id=="A") label="1"; if (s.Id=="B") label="2"; if (s.Id=="X") label="3"; if (s.Id=="Y") label="4";
                    if (s.Id=="LB") label="5"; if (s.Id=="RB") label="6"; if (s.Id=="Back") label="7"; if (s.Id=="Start") label="8";
                }
                TextAt(g,label,s.X,s.Y,active ? Theme.Bg : Theme.Muted,8);
            }
            bool ps=snapshot!=null && snapshot.PlayStation;
            TextAt(g,ps ? "L3" : snapshot!=null && snapshot.Generic ? "9" : "LS",ps ? 97 : 69,ps ? 102 : 62,Active("LS") ? Theme.Active : Theme.Muted,8);
            TextAt(g,ps ? "R3" : snapshot!=null && snapshot.Generic ? "10" : "RS",ps ? 163 : 161,ps ? 102 : 103,Active("RS") ? Theme.Active : Theme.Muted,8);
        }
        protected override void Dispose(bool disposing) { if (disposing) tip.Dispose(); base.Dispose(disposing); }
    }
}
