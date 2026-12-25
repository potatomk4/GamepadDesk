using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Gamepad Desk")]
[assembly: System.Reflection.AssemblyDescription("Gamepad to keyboard and mouse mapping")]
[assembly: System.Reflection.AssemblyProduct("Gamepad Desk")]
[assembly: System.Reflection.AssemblyVersion("1.3.1.0")]

namespace GamepadDesk {
    internal static class Theme {
        internal static Color Bg, Side, Card, Raised, Border, Text, Muted, Accent, Active;
        static Color Gray(int n) { return Color.FromArgb(n,n,n); }
        static Theme() { Apply("black"); }
        internal static void Apply(string name) {
            int[] v=name=="white" ? new int[] {248,238,228,212,177,25,85,35,20} :
                name=="gray" ? new int[] {48,59,70,84,108,248,195,224,255} :
                new int[] {16,24,34,46,65,245,166,240,255};
            Bg=Gray(v[0]); Side=Gray(v[1]); Card=Gray(v[2]); Raised=Gray(v[3]); Border=Gray(v[4]);
            Text=Gray(v[5]); Muted=Gray(v[6]); Accent=Gray(v[7]); Active=Gray(v[8]);
        }
        internal static Color[] Colors() { return new Color[] {Bg,Side,Card,Raised,Border,Text,Muted,Accent,Active}; }
        internal static Color Hover { get { return Gray(Accent.R>128 ? Math.Max(0,Accent.R-28) : Math.Min(255,Accent.R+35)); } }
        internal static Color Press { get { return Gray(Accent.R>128 ? Math.Max(0,Accent.R-55) : Math.Min(255,Accent.R+65)); } }
        internal static Font Font(float size, FontStyle style) { return new Font("Segoe UI",size,style); }
        internal static Label Label(string text, float size, Color color, FontStyle style) {
            Label l=new Label(); l.Text=text; l.Font=Font(size,style); l.ForeColor=color; l.BackColor=Color.Transparent;
            l.TextAlign=ContentAlignment.MiddleLeft; l.AutoSize=false; return l;
        }
        internal static Button Button(string text, bool primary) {
            Button b=new Button(); b.Text=text; b.Font=Font(10,FontStyle.Bold); b.FlatStyle=FlatStyle.Flat;
            b.FlatAppearance.BorderSize=0; b.FlatAppearance.MouseOverBackColor=primary ? Hover : Border;
            b.FlatAppearance.MouseDownBackColor=primary ? Press : Card;
            b.BackColor=primary ? Accent : Raised; b.ForeColor=primary ? Bg : Text; b.Cursor=Cursors.Hand; b.UseVisualStyleBackColor=false;
            return b;
        }
    }
    internal sealed class Logo : Control {
        internal Logo() { SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer, true); }
        protected override void OnPaint(PaintEventArgs e) {
            Graphics g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias;
            using (SolidBrush b=new SolidBrush(Theme.Accent)) g.FillEllipse(b,2,2,48,48);
            using (Pen p=new Pen(Theme.Bg,2.8f)) {
                GraphicsPath path=new GraphicsPath(); path.AddBezier(12,30,13,18,17,17,23,20); path.AddLine(23,20,29,20);
                path.AddBezier(29,20,38,15,41,22,42,30); path.AddBezier(42,30,43,36,37,35,33,29);
                path.AddLine(33,29,21,29); path.AddBezier(21,29,17,36,10,36,12,30); g.DrawPath(p,path); path.Dispose();
                g.DrawLine(p,17,23,17,29); g.DrawLine(p,14,26,20,26);
            }
            using (SolidBrush b=new SolidBrush(Theme.Bg)) { g.FillEllipse(b,32,23,3,3); g.FillEllipse(b,36,26,3,3); }
        }
    }
    internal sealed class MenuColors : ProfessionalColorTable {
        public override Color ToolStripDropDownBackground { get { return Theme.Raised; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Raised; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Raised; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Raised; } }
        public override Color MenuItemSelected { get { return Theme.Border; } }
        public override Color MenuItemSelectedGradientBegin { get { return Theme.Border; } }
        public override Color MenuItemSelectedGradientEnd { get { return Theme.Border; } }
        public override Color MenuItemPressedGradientBegin { get { return Theme.Border; } }
        public override Color MenuItemPressedGradientMiddle { get { return Theme.Border; } }
        public override Color MenuItemPressedGradientEnd { get { return Theme.Border; } }
        public override Color CheckBackground { get { return Theme.Border; } }
        public override Color CheckSelectedBackground { get { return Theme.Border; } }
        public override Color CheckPressedBackground { get { return Theme.Border; } }
        public override Color MenuItemBorder { get { return Theme.Border; } }
        public override Color MenuBorder { get { return Theme.Border; } }
    }
    internal sealed class DarkSelector : Button {
        internal readonly List<string> Items=new List<string>();
        internal ContextMenuStrip Popup { get; private set; }
        internal event EventHandler SelectedIndexChanged;
        int index=-1;
        internal int SelectedIndex {
            get { return index; }
            set {
                if (value<0 || value>=Items.Count || value==index) return;
                index=value; Text=Items[index]+"  ▾";
                if (SelectedIndexChanged!=null) SelectedIndexChanged(this,EventArgs.Empty);
            }
        }
        internal DarkSelector() {
            FlatStyle=FlatStyle.Flat; FlatAppearance.BorderSize=0; FlatAppearance.MouseOverBackColor=Theme.Border;
            BackColor=Theme.Raised; ForeColor=Theme.Text; TextAlign=ContentAlignment.MiddleLeft; Padding=new Padding(7,0,0,0);
            Cursor=Cursors.Hand; UseVisualStyleBackColor=false;
        }
        protected override void OnClick(EventArgs e) {
            base.OnClick(e);
            if (Popup==null) {
                Popup=new ContextMenuStrip(); Popup.Renderer=new ToolStripProfessionalRenderer(new MenuColors());
                Popup.BackColor=Theme.Raised; Popup.ForeColor=Theme.Text;
            }
            ContextMenuStrip menu=Popup;
            menu.BackColor=Theme.Raised; menu.ForeColor=Theme.Text;
            while (menu.Items.Count>0) { ToolStripItem item=menu.Items[0]; menu.Items.RemoveAt(0); item.Dispose(); }
            for (int i=0;i<Items.Count;i++) {
                int n=i; ToolStripMenuItem item=new ToolStripMenuItem(Items[i]); item.ForeColor=Theme.Text; item.Checked=i==index;
                item.Click+=delegate { SelectedIndex=n; }; menu.Items.Add(item);
            }
            menu.Show(this,new Point(0,Height));
        }
        protected override void Dispose(bool disposing) { if (disposing && Popup!=null) { Popup.Dispose(); Popup=null; } base.Dispose(disposing); }
    }
    internal sealed class BindingRow : Panel {
        internal readonly string Id; internal readonly Button Edit;
        readonly Label dot; readonly Label name;
        internal BindingRow(string id, string title, string value, EventHandler onEdit) {
            Id=id; Height=49; BackColor=Theme.Card; Margin=new Padding(0,0,0,5);
            dot=Theme.Label("●",10,Theme.Border,FontStyle.Regular); dot.Location=new Point(12,0); dot.Size=new Size(20,49); Controls.Add(dot);
            name=Theme.Label(title,10,Theme.Text,FontStyle.Regular); name.Location=new Point(38,0); name.Size=new Size(150,49); Controls.Add(name);
            Edit=Theme.Button(value,false); Edit.Size=new Size(170,33); Edit.Click+=onEdit; Controls.Add(Edit);
        }
        internal void Fit(int width) { Width=width; int bw=Math.Min(190,Math.Max(125,(width-44)/2)); Edit.Width=bw; Edit.Location=new Point(width-bw-9,8); name.Width=Math.Max(55,width-bw-53); }
        internal void SetTitle(string title) { name.Text=title; }
        internal string Title { get { return name.Text; } }
        internal void Light(bool on) { dot.ForeColor=on ? Theme.Active : Theme.Border; BackColor=on ? Theme.Border : Theme.Card; }
    }
    internal class MonochromeForm : Form {
        internal void ApplyChrome() {
            if (IsHandleCreated) Native.SetMonochromeChrome(Handle,Theme.Bg.R<128,ColorTranslator.ToWin32(Theme.Side),ColorTranslator.ToWin32(Theme.Text),ColorTranslator.ToWin32(Theme.Border));
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); ApplyChrome(); }
    }
    internal sealed class ChoiceDialog : MonochromeForm {
        readonly DarkSelector choice=new DarkSelector(), key=new DarkSelector(); readonly Label keyLabel;
        readonly List<string> values=new List<string>(); readonly bool stick;
        readonly CheckBox[] modifiers=new CheckBox[4]; static readonly int[] modifierKeys={162,160,164,91};
        readonly DarkSelector gesture=new DarkSelector(); readonly string[] draft=new string[3]; int slot;
        internal string Result { get; private set; }
        internal string DoubleResult { get { return draft[1]; } }
        internal string HoldResult { get { return draft[2]; } }
        internal ChoiceDialog(string title, string current, bool isStick, string twice="none", string hold="none") {
            stick=isStick; Text=title; BackColor=Theme.Side; ForeColor=Theme.Text; Font=Theme.Font(10,FontStyle.Regular);
            FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; MaximizeBox=false; MinimizeBox=false;
            int offset=stick ? 0 : 65; ClientSize=new Size(400,285+offset); ShowInTaskbar=false;
            Label heading=Theme.Label(title,15,Theme.Text,FontStyle.Bold); heading.SetBounds(20,12,360,36); Controls.Add(heading);
            if (!stick) {
                draft[0]=current; draft[1]=twice; draft[2]=hold;
                Label gl=Theme.Label("Тип нажатия",10,Theme.Muted,FontStyle.Regular); gl.SetBounds(20,50,360,22); Controls.Add(gl);
                gesture.Items.AddRange(new string[] {"Обычное","Двойное","Удержание"}); gesture.SelectedIndex=0;
                gesture.SetBounds(20,74,360,30); Controls.Add(gesture);
            }
            Label label=Theme.Label("Действие",10,Theme.Muted,FontStyle.Regular); label.SetBounds(20,55+offset,360,25); Controls.Add(label);
            choice.SetBounds(20,82+offset,360,30); Controls.Add(choice);
            keyLabel=Theme.Label("Клавиша",10,Theme.Muted,FontStyle.Regular); keyLabel.SetBounds(20,117+offset,360,24); Controls.Add(keyLabel);
            key.SetBounds(20,143+offset,360,28); Controls.Add(key);
            string[] modNames={"Ctrl","Shift","Alt","Win"};
            for (int i=0;i<modifiers.Length;i++) {
                CheckBox c=new CheckBox(); c.Text=modNames[i]; c.ForeColor=Theme.Text; c.BackColor=Theme.Side; c.FlatStyle=FlatStyle.Flat;
                c.FlatAppearance.CheckedBackColor=Theme.Border; c.FlatAppearance.MouseOverBackColor=Theme.Raised;
                c.SetBounds(20+i*88,177+offset,85,28); Controls.Add(c); modifiers[i]=c;
            }
            if (stick) {
                foreach (string m in Profile.Modes) { values.Add(m); choice.Items.Add(Actions.ModeName(m)); }
            } else {
                string[] a={"none","left","right","middle","wheelup","wheeldown","wheelleft","wheelright","keyboard"};
                foreach (string v in a) { values.Add(v); choice.Items.Add(v=="keyboard" ? "Клавиатура" : Actions.Name(v)); }
                foreach (int k in Actions.KeysList) key.Items.Add(Actions.KeyName(k));
                key.SelectedIndex=0;
            }
            LoadAction(current); choice.SelectedIndexChanged+=delegate { UpdateKey(); }; UpdateKey();
            if (!stick) gesture.SelectedIndexChanged+=delegate {
                draft[slot]=ReadAction(); slot=gesture.SelectedIndex; LoadAction(draft[slot]);
            };
            Button ok=Theme.Button("Применить",true); ok.SetBounds(190,230+offset,112,36); Controls.Add(ok);
            ok.Click+=delegate {
                if (stick) Result=ReadAction(); else { draft[slot]=ReadAction(); Result=draft[0]; }
                DialogResult=DialogResult.OK; Close();
            };
            Button cancel=Theme.Button("Отмена",false); cancel.SetBounds(309,230+offset,72,36); cancel.Click+=delegate { Close(); }; Controls.Add(cancel);
            AcceptButton=ok; CancelButton=cancel;
        }
        void LoadAction(string current) {
            bool combo=current!=null && current.StartsWith("keys:");
            string selected=current!=null && (current.StartsWith("key:") || combo) ? "keyboard" : current;
            choice.SelectedIndex=Math.Max(0,values.IndexOf(selected));
            foreach (CheckBox c in modifiers) c.Checked=false;
            if (!stick && selected=="keyboard") {
                string[] parts=combo ? current.Substring(5).Split(',') : new string[] {current.Substring(4)};
                int n=Array.IndexOf(Actions.KeysList,Int32.Parse(parts[parts.Length-1])); if (n>=0) key.SelectedIndex=n;
                for (int i=0;i<parts.Length-1;i++) { int m=Array.IndexOf(modifierKeys,Int32.Parse(parts[i])); if (m>=0) modifiers[m].Checked=true; }
            }
            UpdateKey();
        }
        string ReadAction() {
            string result=values[choice.SelectedIndex]; if (result!="keyboard") return result;
            int k=Actions.KeysList[key.SelectedIndex]; List<string> parts=new List<string>();
            for (int i=0;i<modifiers.Length;i++) if (modifiers[i].Checked && modifierKeys[i]!=k) parts.Add(modifierKeys[i].ToString());
            parts.Add(k.ToString()); return parts.Count==1 ? "key:"+k : "keys:"+String.Join(",",parts.ToArray());
        }
        void UpdateKey() {
            key.Visible=keyLabel.Visible=!stick && choice.SelectedIndex>=0 && values[choice.SelectedIndex]=="keyboard";
            foreach (CheckBox c in modifiers) c.Visible=key.Visible;
        }
    }
    internal sealed class MainForm : MonochromeForm {
        Profile profile; readonly PadReader reader=new PadReader(); readonly Engine engine=new Engine();
        readonly Stopwatch clock=Stopwatch.StartNew(); readonly Timer timer=new Timer();
        readonly Dictionary<string,BindingRow> rows=new Dictionary<string,BindingRow>();
        readonly Label deviceLabel, statusLabel, hintLabel; readonly Button toggle, navBindings, navSettings, save, load, reset;
        readonly ControllerView diagram; readonly Label diagramTitle, diagramHint;
        readonly Panel body, bindingsPage, settingsPage; readonly FlowLayoutPanel list;
        NotifyIcon tray; readonly Timer vibrationTimer=new Timer();
        bool inTray, hideQueued; FormWindowState lastWindowState=FormWindowState.Normal;
        bool enabled, hotkey, genericTitles, psTitles, waitNeutral, editing, resumeAfterEdit, outputBlocked; long lastTick, lastStatus, stopSince=-1; Snapshot current, rawCurrent;
        readonly string profileFile;
        static readonly Dictionary<string,string> Titles=new Dictionary<string,string> {
            {"A","Кнопка A"},{"B","Кнопка B"},{"X","Кнопка X"},{"Y","Кнопка Y"},{"LB","Левый бампер · LB"},{"RB","Правый бампер · RB"},
            {"LT","Левый курок · LT"},{"RT","Правый курок · RT"},{"Back","Back / View"},{"Start","Start / Menu"},{"LS","Нажатие левого стика"},{"RS","Нажатие правого стика"},
            {"Up","Крестовина вверх"},{"Down","Крестовина вниз"},{"Left","Крестовина влево"},{"Right","Крестовина вправо"},
            {"Extra1","Доп. кнопка 1"},{"Extra2","Доп. кнопка 2"},{"Extra3","Доп. кнопка 3"},{"Extra4","Доп. кнопка 4"},{"Extra5","Доп. кнопка 5"},{"Extra6","Доп. кнопка 6"}
        };
        internal MainForm() : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GamepadDesk","profile.json")) {}
        internal MainForm(string file) {
            profileFile=file; profile=ReadDefault(file); Theme.Apply(profile.ThemeName); Text="Gamepad Desk"; BackColor=Theme.Bg; ForeColor=Theme.Text; Font=Theme.Font(10,FontStyle.Regular);
            try { Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) {}
            StartPosition=FormStartPosition.CenterScreen; ClientSize=new Size(960,680); MinimumSize=new Size(820,560); AutoScaleMode=AutoScaleMode.Dpi;
            TableLayoutPanel root=new TableLayoutPanel(); root.Dock=DockStyle.Fill; root.ColumnCount=2; root.RowCount=2; root.Margin=Padding.Empty; root.Padding=Padding.Empty;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,215)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,76)); root.RowStyles.Add(new RowStyle(SizeType.Percent,100)); Controls.Add(root);
            Panel header=new Panel(); header.BackColor=Theme.Bg; header.Dock=DockStyle.Fill; root.Controls.Add(header,0,0); root.SetColumnSpan(header,2);
            Logo logo=new Logo(); logo.SetBounds(18,12,54,54); header.Controls.Add(logo);
            Label title=Theme.Label("Gamepad Desk",19,Theme.Text,FontStyle.Bold); title.SetBounds(82,10,370,33); header.Controls.Add(title);
            Label sub=Theme.Label("Геймпад для рабочего стола",10,Theme.Muted,FontStyle.Regular); sub.SetBounds(83,43,410,23); header.Controls.Add(sub);
            Button toTray=Theme.Button("В трей",false); toTray.SetBounds(830,20,110,36); toTray.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            toTray.Click+=delegate { HideToTray(); }; header.Controls.Add(toTray);
            header.Resize+=delegate { toTray.Left=Math.Max(0,header.ClientSize.Width-toTray.Width-20); };
            toTray.Left=Math.Max(0,header.ClientSize.Width-toTray.Width-20);
            Panel side=new Panel(); side.BackColor=Theme.Side; side.Dock=DockStyle.Fill; side.Padding=new Padding(14); root.Controls.Add(side,0,1);
            Label sideTitle=Theme.Label("КОНТРОЛЛЕР",9,Theme.Muted,FontStyle.Bold); sideTitle.SetBounds(14,14,185,24); side.Controls.Add(sideTitle);
            deviceLabel=Theme.Label("Не найден",11,Theme.Text,FontStyle.Bold); deviceLabel.SetBounds(14,41,185,46); side.Controls.Add(deviceLabel);
            statusLabel=Theme.Label("Вывод выключен",9,Theme.Muted,FontStyle.Regular); statusLabel.SetBounds(14,89,185,27); side.Controls.Add(statusLabel);
            toggle=Theme.Button("Включить",true); toggle.SetBounds(14,120,187,39); toggle.Click+=delegate { SetEnabled(!enabled); }; side.Controls.Add(toggle);
            hintLabel=Theme.Label("Стоп · Back + Start (1 с)\nили Ctrl + Alt + F10",9,Theme.Muted,FontStyle.Regular); hintLabel.SetBounds(14,162,187,43); side.Controls.Add(hintLabel);
            Label navTitle=Theme.Label("РАЗДЕЛЫ",9,Theme.Muted,FontStyle.Bold); navTitle.SetBounds(14,220,185,24); side.Controls.Add(navTitle);
            navBindings=Theme.Button("Назначения",false); navBindings.SetBounds(14,250,187,36); navBindings.Click+=delegate { ShowPage(false); }; side.Controls.Add(navBindings);
            navSettings=Theme.Button("Параметры",false); navSettings.SetBounds(14,291,187,36); navSettings.Click+=delegate { ShowPage(true); }; side.Controls.Add(navSettings);
            Label profTitle=Theme.Label("ПРОФИЛЬ",9,Theme.Muted,FontStyle.Bold); profTitle.SetBounds(14,347,185,24); side.Controls.Add(profTitle);
            save=Theme.Button("Сохранить…",false); save.SetBounds(14,377,187,35); save.Click+=delegate { SaveAs(); }; side.Controls.Add(save);
            load=Theme.Button("Открыть…",false); load.SetBounds(14,417,187,35); load.Click+=delegate { LoadFrom(); }; side.Controls.Add(load);
            reset=Theme.Button("По умолчанию",false); reset.SetBounds(14,457,187,35); reset.Click+=delegate { ResetProfile(); }; side.Controls.Add(reset);
            body=new Panel(); body.Dock=DockStyle.Fill; body.BackColor=Theme.Bg; root.Controls.Add(body,1,1);
            bindingsPage=new Panel(); bindingsPage.Dock=DockStyle.Fill; bindingsPage.Padding=new Padding(20,12,20,12); body.Controls.Add(bindingsPage);
            settingsPage=new Panel(); settingsPage.Dock=DockStyle.Fill; settingsPage.Padding=new Padding(20,12,20,12); body.Controls.Add(settingsPage);
            Panel bh=PageHeader("Назначения","Выберите действие для кнопки или стика. Белая точка показывает нажатие."); bindingsPage.Controls.Add(bh);
            Panel diagramCard=new Panel(); diagramCard.Dock=DockStyle.Top; diagramCard.Height=150; diagramCard.BackColor=Theme.Card; bindingsPage.Controls.Add(diagramCard);
            diagram=new ControllerView(); diagram.SetBounds(5,4,250,140); diagramCard.Controls.Add(diagram);
            diagram.ControlSelected+=delegate(string id) { if (rows.ContainsKey(id)) EditBinding(id,rows[id].Title); };
            diagramTitle=Theme.Label("Схема контроллера",12,Theme.Text,FontStyle.Bold); diagramTitle.SetBounds(265,21,280,29); diagramCard.Controls.Add(diagramTitle);
            diagramHint=Theme.Label("Нажмите на кнопку схемы, чтобы изменить действие. При редактировании вывод приостанавливается.",9,Theme.Muted,FontStyle.Regular);
            diagramHint.SetBounds(265,54,280,70); diagramCard.Controls.Add(diagramHint);
            diagramCard.Resize+=delegate { diagramHint.Width=diagramTitle.Width=Math.Max(100,diagramCard.ClientSize.Width-277); };
            list=new FlowLayoutPanel(); list.Dock=DockStyle.Fill; list.FlowDirection=FlowDirection.TopDown; list.WrapContents=false; list.AutoScroll=true; list.Padding=new Padding(0,0,4,0); bindingsPage.Controls.Add(list); bh.BringToFront(); diagramCard.BringToFront(); list.BringToFront();
            BuildBindings(); list.Resize+=delegate { FitRows(); };
            BuildSettings(); ShowPage(false); FitRows(); SetupTray();
            timer.Interval=10; timer.Tick+=OnTick; lastTick=clock.ElapsedMilliseconds; timer.Start();
        }
        Panel PageHeader(string title, string subtitle) {
            Panel p=new Panel(); p.Dock=DockStyle.Top; p.Height=76;
            Label a=Theme.Label(title,17,Theme.Text,FontStyle.Bold); a.SetBounds(0,0,420,35); p.Controls.Add(a);
            Label b=Theme.Label(subtitle,9,Theme.Muted,FontStyle.Regular); b.SetBounds(0,36,630,31); p.Controls.Add(b);
            p.Resize+=delegate { b.Width=Math.Max(100,p.ClientSize.Width); a.Width=Math.Max(100,p.ClientSize.Width); }; return p;
        }
        void Section(string title) {
            Label l=Theme.Label(title,9,Theme.Muted,FontStyle.Bold); l.Size=new Size(300,29); l.Margin=new Padding(0,7,0,1); list.Controls.Add(l);
        }
        void AddRow(string id, string title, string value) {
            BindingRow row=new BindingRow(id,title,value,delegate { EditBinding(id,rows[id].Title); }); rows[id]=row; list.Controls.Add(row);
        }
        void BuildBindings() {
            Section("СТИКИ"); AddRow("LeftStick","Левый стик",Actions.ModeName(profile.LeftStick)); AddRow("RightStick","Правый стик",Actions.ModeName(profile.RightStick));
            Section("КНОПКИ");
            foreach (string id in Profile.Buttons) { if (id=="Extra1") Section("ДОПОЛНИТЕЛЬНЫЕ КНОПКИ"); AddRow(id,Titles[id],BindingText(id)); }
        }
        void FitRows() { if (list==null) return; int w=Math.Max(180,list.ClientSize.Width-22); foreach (BindingRow row in rows.Values) row.Fit(w); }
        void EditBinding(string id, string title) {
            if (editing) return;
            editing=true; resumeAfterEdit=enabled; if (enabled) SetEnabled(false);
            bool stick=id=="LeftStick" || id=="RightStick";
            string value=id=="LeftStick" ? profile.LeftStick : id=="RightStick" ? profile.RightStick : profile.Bindings[id];
            try {
                using (ChoiceDialog d=new ChoiceDialog(title,value,stick,stick ? "none" : profile.DoubleBindings[id],stick ? "none" : profile.HoldBindings[id])) if (d.ShowDialog(this)==DialogResult.OK) {
                    if (id=="LeftStick") profile.LeftStick=d.Result; else if (id=="RightStick") profile.RightStick=d.Result; else profile.Bindings[id]=d.Result;
                    if (!stick) { profile.DoubleBindings[id]=d.DoubleResult; profile.HoldBindings[id]=d.HoldResult; }
                    rows[id].Edit.Text=stick ? Actions.ModeName(d.Result) : BindingText(id); Persist();
                }
            } finally { editing=false; if (resumeAfterEdit && !IsDisposed) SetEnabled(true); resumeAfterEdit=false; }
        }
        string BindingText(string id) {
            string s=Actions.Name(profile.Bindings[id]);
            if (profile.DoubleBindings[id]!="none" || profile.HoldBindings[id]!="none") s+="  +";
            return s;
        }
        void ShowPage(bool settings) {
            bindingsPage.Visible=!settings; settingsPage.Visible=settings;
            if (settings) settingsPage.BringToFront(); else bindingsPage.BringToFront();
            navBindings.BackColor=settings ? Theme.Raised : Theme.Accent; navBindings.ForeColor=settings ? Theme.Text : Theme.Bg;
            navSettings.BackColor=settings ? Theme.Accent : Theme.Raised; navSettings.ForeColor=settings ? Theme.Bg : Theme.Text;
        }
        void SettingLabel(FlowLayoutPanel panel, string title, string description) {
            Panel p=new Panel(); p.Height=59; p.Width=500; p.Margin=new Padding(0,3,0,0); p.BackColor=Theme.Card;
            Label a=Theme.Label(title,10,Theme.Text,FontStyle.Regular); a.SetBounds(12,4,250,25); p.Controls.Add(a);
            Label b=Theme.Label(description,9,Theme.Muted,FontStyle.Regular); b.SetBounds(12,29,265,23); p.Controls.Add(b);
            panel.Controls.Add(p);
        }
        void ActionSetting(FlowLayoutPanel panel,string title,string description,string button,EventHandler action) {
            Panel p=new Panel(); p.Height=59; p.Width=500; p.Margin=new Padding(0,3,0,0); p.BackColor=Theme.Card;
            Label a=Theme.Label(title,10,Theme.Text,FontStyle.Regular); a.SetBounds(12,4,350,25); p.Controls.Add(a);
            Label b=Theme.Label(description,9,Theme.Muted,FontStyle.Regular); b.SetBounds(12,29,350,23); p.Controls.Add(b);
            Button btt=Theme.Button(button,false); btt.SetBounds(373,12,115,35); btt.Click+=action; p.Controls.Add(btt); panel.Controls.Add(p);
        }
        void ToggleSetting(FlowLayoutPanel panel,string title,string description,bool value,Action<bool> change) {
            Panel p=new Panel(); p.Height=59; p.Width=500; p.Margin=new Padding(0,3,0,0); p.BackColor=Theme.Card;
            Label a=Theme.Label(title,10,Theme.Text,FontStyle.Regular); a.SetBounds(12,4,350,25); p.Controls.Add(a);
            Label b=Theme.Label(description,9,Theme.Muted,FontStyle.Regular); b.SetBounds(12,29,350,23); p.Controls.Add(b);
            CheckBox c=new CheckBox(); c.Checked=value; c.FlatStyle=FlatStyle.Flat; c.ForeColor=Theme.Text; c.BackColor=Theme.Card;
            c.AccessibleName=title; c.FlatAppearance.CheckedBackColor=Theme.Border; c.SetBounds(426,13,55,32); p.Controls.Add(c);
            p.Cursor=Cursors.Hand; p.Click+=delegate { c.Checked=!c.Checked; };
            a.Click+=delegate { c.Checked=!c.Checked; }; b.Click+=delegate { c.Checked=!c.Checked; };
            c.CheckedChanged+=delegate { change(c.Checked); }; panel.Controls.Add(p);
        }
        void ChangeTheme(string name,bool saveProfile) {
            Color[] old=Theme.Colors(); Theme.Apply(name); Color[] next=Theme.Colors();
            Restyle(this,old,next); ApplyChrome(); ShowPage(settingsPage.Visible); diagram.Invalidate(true);
            if (saveProfile) { profile.ThemeName=name; Persist(); }
        }
        void BuildSettingsRefresh() { settingsPage.Controls.Clear(); BuildSettings(); }
        void TestVibration() {
            if (vibrationTimer.Enabled) { reader.Vibrate(0,0); vibrationTimer.Stop(); }
            if (!reader.Vibrate(30000,18000)) { MessageBox.Show(this,"Вибрация недоступна для этого контроллера или соединения.","Gamepad Desk"); return; }
            vibrationTimer.Start();
        }
        void CalibrateSticks() {
            if (editing) return;
            editing=true; resumeAfterEdit=enabled; if (enabled) SetEnabled(false);
            try {
                using (CalibrationDialog d=new CalibrationDialog(delegate { return rawCurrent; })) if (d.ShowDialog(this)==DialogResult.OK) {
                    profile.Centers=d.Centers; profile.Minimums=d.Minimums; profile.Maximums=d.Maximums; profile.CalibrationDevice=d.Device; Persist();
                }
            } finally { editing=false; if (resumeAfterEdit && !IsDisposed) SetEnabled(true); resumeAfterEdit=false; }
        }
        void SetupTray() {
            vibrationTimer.Interval=650; vibrationTimer.Tick+=delegate { vibrationTimer.Stop(); reader.Vibrate(0,0); };
            tray=new NotifyIcon(); tray.Text="Gamepad Desk"; tray.Icon=Icon ?? SystemIcons.Application;
            ContextMenuStrip menu=new ContextMenuStrip(); menu.Renderer=new ToolStripProfessionalRenderer(new MenuColors());
            menu.Opening+=delegate { menu.BackColor=Theme.Raised; menu.ForeColor=Theme.Text; foreach (ToolStripItem item in menu.Items) item.ForeColor=Theme.Text; };
            ToolStripMenuItem show=new ToolStripMenuItem("Открыть"); show.Click+=delegate { RestoreFromTray(); }; menu.Items.Add(show);
            ToolStripMenuItem stop=new ToolStripMenuItem("Включить вывод"); stop.Click+=delegate { SetEnabled(!enabled); }; menu.Items.Add(stop);
            menu.Opening+=delegate { stop.Text=enabled ? "Остановить вывод" : "Включить вывод"; };
            ToolStripMenuItem exit=new ToolStripMenuItem("Выход"); exit.Click+=delegate { Close(); }; menu.Items.Add(exit);
            tray.ContextMenuStrip=menu;
            tray.MouseClick+=delegate(object sender,MouseEventArgs e) { if (e.Button==MouseButtons.Left) RestoreFromTray(); };
            tray.Visible=true;
        }
        void HideToTray() {
            if (tray==null || inTray || IsDisposed) return;
            if (WindowState!=FormWindowState.Minimized) lastWindowState=WindowState;
            tray.Visible=true; inTray=true; Hide();
        }
        void RestoreFromTray() {
            if (IsDisposed) return;
            if (inTray || !Visible || WindowState==FormWindowState.Minimized) {
                WindowState=lastWindowState==FormWindowState.Maximized ? FormWindowState.Maximized : FormWindowState.Normal;
                inTray=false; Show();
            }
            BringToFront(); Activate();
        }
        internal void StartInTray() { SetEnabled(true); HideToTray(); }
        protected override void OnResize(EventArgs e) {
            base.OnResize(e);
            if (WindowState!=FormWindowState.Minimized && !inTray) lastWindowState=WindowState;
            if (tray!=null && profile!=null && profile.MinimizeToTray==true && WindowState==FormWindowState.Minimized && IsHandleCreated && !inTray && !hideQueued) {
                hideQueued=true;
                BeginInvoke(new MethodInvoker(delegate {
                    hideQueued=false; if (WindowState==FormWindowState.Minimized && profile.MinimizeToTray==true) HideToTray();
                }));
            }
        }
        static Color MapColor(Color c,Color[] old,Color[] next) {
            if (c.A==0) return c;
            for (int i=0;i<old.Length;i++) if (c.ToArgb()==old[i].ToArgb()) return next[i];
            return c;
        }
        static void Restyle(Control c,Color[] old,Color[] next) {
            c.BackColor=MapColor(c.BackColor,old,next); c.ForeColor=MapColor(c.ForeColor,old,next);
            Button b=c as Button;
            if (b!=null) {
                bool primary=b.BackColor.ToArgb()==Theme.Accent.ToArgb();
                b.FlatAppearance.MouseOverBackColor=primary ? Theme.Hover : Theme.Border;
                b.FlatAppearance.MouseDownBackColor=primary ? Theme.Press : Theme.Card;
            }
            CheckBox check=c as CheckBox; if (check!=null) check.FlatAppearance.CheckedBackColor=Theme.Border;
            foreach (Control child in c.Controls) Restyle(child,old,next); c.Invalidate();
        }
        void NumericSetting(FlowLayoutPanel panel, string title, string description, int min, int max, int step, int value, Action<int> set) {
            Panel p=new Panel(); p.Height=59; p.Width=500; p.Margin=new Padding(0,3,0,0); p.BackColor=Theme.Card;
            Label a=Theme.Label(title,10,Theme.Text,FontStyle.Regular); a.SetBounds(12,4,250,25); p.Controls.Add(a);
            Label b=Theme.Label(description,9,Theme.Muted,FontStyle.Regular); b.SetBounds(12,29,265,23); p.Controls.Add(b);
            NumericUpDown n=new NumericUpDown(); n.Minimum=min; n.Maximum=max; n.Increment=step; n.Value=value;
            n.BackColor=Theme.Raised; n.ForeColor=Theme.Text; n.BorderStyle=BorderStyle.FixedSingle; n.SetBounds(380,15,100,29); p.Controls.Add(n);
            n.ValueChanged+=delegate { set((int)n.Value); Persist(); }; panel.Controls.Add(p);
        }
        void BuildSettings() {
            Panel h=PageHeader("Параметры","Настройте чувствительность и оси обычных контроллеров."); settingsPage.Controls.Add(h);
            FlowLayoutPanel p=new FlowLayoutPanel(); p.Dock=DockStyle.Fill; p.AutoScroll=true; p.FlowDirection=FlowDirection.TopDown; p.WrapContents=false;
            settingsPage.Controls.Add(p); h.BringToFront(); p.BringToFront();
            SettingLabel(p,"Оформление","Выберите тему интерфейса");
            Panel tp=new Panel(); tp.Height=46; tp.Width=500; tp.Margin=new Padding(0,3,0,0); tp.BackColor=Theme.Card;
            Label tl=Theme.Label("Тема",10,Theme.Text,FontStyle.Regular); tl.SetBounds(12,0,300,46); tp.Controls.Add(tl);
            DarkSelector theme=new DarkSelector(); theme.Items.AddRange(new string[] {"Чёрная","Белая","Серая"});
            string[] themeIds={"black","white","gray"}; theme.SelectedIndex=Math.Max(0,Array.IndexOf(themeIds,profile.ThemeName)); theme.SetBounds(380,9,100,30); tp.Controls.Add(theme);
            theme.SelectedIndexChanged+=delegate { ChangeTheme(themeIds[theme.SelectedIndex],true); }; p.Controls.Add(tp);
            ToggleSetting(p,"Сворачивать в трей","Продолжать работу при сворачивании",profile.MinimizeToTray==true,delegate(bool v) { profile.MinimizeToTray=v; Persist(); });
            bool startup=false; try { startup=Startup.Enabled(); } catch (Exception) {}
            ToggleSetting(p,"Автозапуск Windows","Запускать вывод в трее при входе",startup,delegate(bool v) {
                try { Startup.Set(v,Application.ExecutablePath); } catch (Exception ex) { MessageBox.Show(this,"Не удалось изменить автозапуск.\n"+ex.Message); BuildSettingsRefresh(); }
            });
            SettingLabel(p,"Нажатия и курсор","Настройте задержки и плавность");
            NumericSetting(p,"Двойное нажатие","Интервал между нажатиями, мс",150,700,25,profile.DoubleMs,delegate(int v) { profile.DoubleMs=v; });
            NumericSetting(p,"Долгое нажатие","Время удержания, мс",250,1500,50,profile.HoldMs,delegate(int v) { profile.HoldMs=v; });
            NumericSetting(p,"Плавность курсора","Сглаживание от 0 до 90",0,90,5,profile.Smoothing,delegate(int v) { profile.Smoothing=v; });
            NumericSetting(p,"Мёртвая зона","Процент хода стика",5,60,1,profile.DeadZone,delegate(int v) { profile.DeadZone=v; });
            NumericSetting(p,"Скорость курсора","Пикселей в секунду",100,2500,50,profile.MouseSpeed,delegate(int v) { profile.MouseSpeed=v; });
            NumericSetting(p,"Скорость прокрутки","Шагов в секунду",1,20,1,profile.ScrollSpeed,delegate(int v) { profile.ScrollSpeed=v; });
            ActionSetting(p,"Калибровка стиков","Измерить центр и полный ход","Начать",delegate { CalibrateSticks(); });
            ActionSetting(p,"Сброс калибровки","Вернуть исходные диапазоны","Сбросить",delegate {
                Profile d=Profile.Create(); profile.Centers=d.Centers; profile.Minimums=d.Minimums; profile.Maximums=d.Maximums; profile.CalibrationDevice=null; Persist();
            });
            ActionSetting(p,"Тест вибрации","Короткий импульс на контроллере","Проверить",delegate { TestVibration(); });
            SettingLabel(p,"Оси обычного контроллера","Выберите оси для каждого направления");
            string[] axisNames={"X","Y","Z","R","U","V"}; string[] axisLabels={"Левый стик · горизонталь","Левый стик · вертикаль","Правый стик · горизонталь","Правый стик · вертикаль"};
            for (int i=0;i<4;i++) {
                int index=i; Panel r=new Panel(); r.Height=46; r.Width=500; r.Margin=new Padding(0,3,0,0); r.BackColor=Theme.Card;
                Label l=Theme.Label(axisLabels[i],10,Theme.Text,FontStyle.Regular); l.SetBounds(12,0,300,46); r.Controls.Add(l);
                DarkSelector c=new DarkSelector();
                c.Items.AddRange(axisNames); c.SelectedIndex=profile.GenericAxes[i]; c.SetBounds(380,9,100,30); r.Controls.Add(c);
                c.SelectedIndexChanged+=delegate { profile.GenericAxes[index]=c.SelectedIndex; Persist(); }; p.Controls.Add(r);
            }
            string[] triggerNames=new string[13]; triggerNames[0]="Нет";
            for (int i=0;i<6;i++) { triggerNames[1+i*2]=axisNames[i]+" +"; triggerNames[2+i*2]=axisNames[i]+" −"; }
            for (int i=0;i<2;i++) {
                int index=i; Panel r=new Panel(); r.Height=46; r.Width=500; r.Margin=new Padding(0,3,0,0); r.BackColor=Theme.Card;
                Label l=Theme.Label(i==0 ? "Левый курок · ось" : "Правый курок · ось",10,Theme.Text,FontStyle.Regular); l.SetBounds(12,0,300,46); r.Controls.Add(l);
                DarkSelector c=new DarkSelector();
                c.Items.AddRange(triggerNames); c.SelectedIndex=profile.GenericTriggers[i]; c.SetBounds(380,9,100,30); r.Controls.Add(c);
                c.SelectedIndexChanged+=delegate { profile.GenericTriggers[index]=c.SelectedIndex; Persist(); }; p.Controls.Add(r);
            }
            Label note=Theme.Label("Для обычных контроллеров кнопки определяются по порядку.\nПроверьте белые точки на странице назначений.",9,Theme.Muted,FontStyle.Regular);
            note.Size=new Size(500,50); note.Margin=new Padding(0,12,0,0); p.Controls.Add(note);
        }
        static Profile Parse(string json) {
            JavaScriptSerializer serializer=new JavaScriptSerializer(); Profile p=serializer.Deserialize<Profile>(json);
            if (p==null || p.Version!=1) throw new InvalidDataException("Неизвестный формат профиля.");
            p.Normalize(); return p;
        }
        static Profile ReadDefault(string file) {
            try { if (File.Exists(file)) return Parse(File.ReadAllText(file)); } catch (Exception) {}
            return Profile.Create();
        }
        string Serialize() { return new JavaScriptSerializer().Serialize(profile); }
        void Persist() {
            try { Directory.CreateDirectory(Path.GetDirectoryName(profileFile)); File.WriteAllText(profileFile,Serialize()); }
            catch (Exception ex) { MessageBox.Show(this,"Не удалось сохранить текущие настройки.\n"+ex.Message,"Gamepad Desk",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }
        void SaveAs() {
            using (SaveFileDialog d=new SaveFileDialog()) {
                d.Filter="Профиль Gamepad Desk (*.json)|*.json|Все файлы (*.*)|*.*"; d.FileName="GamepadDesk-profile.json";
                if (d.ShowDialog(this)!=DialogResult.OK) return;
                try { File.WriteAllText(d.FileName,Serialize()); } catch (Exception ex) { MessageBox.Show(this,"Не удалось сохранить файл.\n"+ex.Message); }
            }
        }
        void LoadFrom() {
            using (OpenFileDialog d=new OpenFileDialog()) {
                d.Filter="Профиль Gamepad Desk (*.json)|*.json|Все файлы (*.*)|*.*";
                if (d.ShowDialog(this)!=DialogResult.OK) return;
                try {
                    if (new FileInfo(d.FileName).Length>1048576) throw new InvalidDataException("Файл слишком большой.");
                    profile=Parse(File.ReadAllText(d.FileName)); Persist(); RefreshProfile();
                } catch (Exception ex) { MessageBox.Show(this,"Не удалось открыть профиль.\n"+ex.Message); }
            }
        }
        void ResetProfile() {
            if (MessageBox.Show(this,"Восстановить стандартные назначения и параметры?","Gamepad Desk",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
            profile=Profile.Create(); Persist(); RefreshProfile();
        }
        void RefreshProfile() {
            ChangeTheme(profile.ThemeName,false);
            foreach (string id in Profile.Buttons) rows[id].Edit.Text=BindingText(id);
            rows["LeftStick"].Edit.Text=Actions.ModeName(profile.LeftStick); rows["RightStick"].Edit.Text=Actions.ModeName(profile.RightStick);
            BuildSettingsRefresh();
        }
        void SetEnabled(bool on) {
            enabled=on; waitNeutral=on; stopSince=-1; if (!on) engine.Release(); else { engine.ClearFailure(); outputBlocked=false; }
            toggle.Text=on ? "Остановить" : "Включить"; toggle.BackColor=on ? Theme.Raised : Theme.Accent; toggle.ForeColor=on ? Theme.Text : Theme.Bg;
            save.Enabled=load.Enabled=reset.Enabled=!on; UpdateStatus();
        }
        void UpdateStatus() {
            string device=current==null ? "Не найден" : current.Device;
            if (deviceLabel.Text!=device) deviceLabel.Text=device;
            string s=enabled ? (current==null ? "Ожидание контроллера" : waitNeutral ? "Отпустите кнопки и стики" : "Вывод включён") : "Вывод выключен";
            if (statusLabel.Text!=s) statusLabel.Text=s;
            statusLabel.ForeColor=enabled && current!=null ? Theme.Active : Theme.Muted;
            string caption=current==null ? "Схема контроллера" : current.PlayStation ? "Схема " + current.Device.Split('·')[0].Trim() : current.Generic ? "Условная схема" : "Схема XInput";
            if (diagramTitle.Text!=caption) diagramTitle.Text=caption;
            string hint=outputBlocked ? "Вывод заблокирован Windows" : current!=null && current.Generic ?
                (hotkey ? "Стоп · Ctrl + Alt + F10" : "Остановить кнопкой выше") :
                (hotkey ? "Стоп · Back + Start (1 с)\nили Ctrl + Alt + F10" : "Стоп · Back + Start (1 с)");
            if (hintLabel.Text!=hint) hintLabel.Text=hint;
        }
        void OnTick(object sender, EventArgs e) {
            long now=clock.ElapsedMilliseconds; double dt=(now-lastTick)/1000.0; lastTick=now;
            Snapshot previous=current; rawCurrent=reader.Read(now,profile.GenericAxes,profile.GenericTriggers); current=profile.Calibrate(rawCurrent);
            bool generic=current!=null && current.Generic, ps=current!=null && current.PlayStation;
            if (generic!=genericTitles || ps!=psTitles) {
                genericTitles=generic; psTitles=ps;
                string[] ids={"A","B","X","Y","LB","RB","Back","Start","LS","RS","Extra1","Extra2","Extra3","Extra4","Extra5","Extra6"};
                string[] psNames={"Крестик ×","Круг ○","Квадрат □","Треугольник △","L1","R1","Create / Share","Options","L3","R3","PS","Сенсорная панель","Микрофон","Доп. кнопка 4","Доп. кнопка 5","Доп. кнопка 6"};
                for (int i=0;i<ids.Length;i++) rows[ids[i]].SetTitle(ps ? psNames[i] : generic ? "Кнопка " +(i+1) : Titles[ids[i]]);
                rows["LT"].SetTitle(ps ? "L2" : Titles["LT"]); rows["RT"].SetTitle(ps ? "R2" : Titles["RT"]);
            }
            if (enabled) {
                if (previous!=null && current!=null && previous.Device!=current.Device) engine.Release();
                if (current==null) waitNeutral=true;
                if (waitNeutral && current!=null && current.Down.Count==0 && Math.Abs(current.LX)+Math.Abs(current.LY)<0.35 &&
                    Math.Abs(current.RX)+Math.Abs(current.RY)<0.35) waitNeutral=false;
                bool stopCombo=current!=null && !current.Generic && current.Down.Contains("Back") && current.Down.Contains("Start");
                if (waitNeutral) engine.Release();
                else if (stopCombo) {
                    if (stopSince<0) stopSince=now;
                    engine.Release();
                    if (now-stopSince>=1000) SetEnabled(false);
                } else { stopSince=-1; engine.Tick(current,profile,dt); }
                if (engine.OutputFailed) {
                    outputBlocked=true; SetEnabled(false);
                }
            }
            if (now-lastStatus>=50) {
                lastStatus=now; UpdateStatus(); diagram.SetSnapshot(current);
                foreach (KeyValuePair<string,BindingRow> pair in rows) {
                    bool lit=current!=null && (pair.Key=="LeftStick" ? Math.Abs(current.LX)+Math.Abs(current.LY)>0.3 : pair.Key=="RightStick" ? Math.Abs(current.RX)+Math.Abs(current.RY)>0.3 : current.Down.Contains(pair.Key));
                    pair.Value.Light(lit);
                }
            }
        }
        protected override void OnShown(EventArgs e) {
            base.OnShown(e); hotkey=Native.RegisterHotKey(Handle,1,0x4003,121);
            UpdateStatus();
        }
        protected override void WndProc(ref Message m) {
            if (m.Msg==0x0112 && (m.WParam.ToInt64() & 0xfff0)==0xf020 && profile!=null && profile.MinimizeToTray==true && tray!=null) {
                HideToTray(); m.Result=IntPtr.Zero; return;
            }
            if (m.Msg==0x0312 && m.WParam.ToInt32()==1) { if (editing) resumeAfterEdit=false; else if (enabled) SetEnabled(false); return; }
            base.WndProc(ref m);
        }
        protected override void OnFormClosing(FormClosingEventArgs e) {
            timer.Stop(); engine.Release(); if (vibrationTimer.Enabled) reader.Vibrate(0,0); vibrationTimer.Dispose(); reader.Dispose();
            if (tray!=null) { tray.Visible=false; if (tray.ContextMenuStrip!=null) tray.ContextMenuStrip.Dispose(); tray.Dispose(); tray=null; }
            if (hotkey) Native.UnregisterHotKey(Handle,1); base.OnFormClosing(e);
        }
    }
    internal static class Program {
        [STAThread] static void Main(string[] args) {
            if (args.Length>=2 && args[0]=="--self-test") {
                string result=Tests.Run(); File.WriteAllText(args[1],result);
                if (!result.StartsWith("PASS")) Environment.ExitCode=1; return;
            }
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            bool created;
            using (System.Threading.Mutex instance=new System.Threading.Mutex(true,@"Local\GamepadDesk-Instance",out created)) {
                if (!created) { if (Array.IndexOf(args,"--tray")<0) MessageBox.Show("Gamepad Desk уже запущен. Проверьте область уведомлений.","Gamepad Desk"); return; }
                try {
                    MainForm form=new MainForm(); if (Array.IndexOf(args,"--tray")>=0) form.Shown+=delegate { form.StartInTray(); };
                    Application.Run(form);
                } finally { instance.ReleaseMutex(); }
            }
        }
    }
    internal static class Tests {
        static int count;
        static void Check(bool ok, string name) { if (!ok) throw new Exception("FAILED: "+name); count++; }
        sealed class FakeOutput : IOutput {
            internal List<string> Events=new List<string>(); internal bool Fail;
            public bool Key(int vk, bool up) { Events.Add("key:"+vk+(up ? ":up" : ":down")); return !Fail; }
            public bool Mouse(uint flags, int data) { Events.Add("mouse:"+flags+":"+data); return !Fail; }
            public bool Move(int x, int y) { Events.Add("move:"+x+":"+y); return !Fail; }
        }
        internal static string Run() {
            try {
                count=0;
                Profile p=Profile.Create(); Check(p.Bindings["A"]=="left","default button");
                Snapshot s=new Snapshot(); s.Down.Add("A"); s.Down.Add("Up");
                HashSet<string> a=Engine.Desired(s,p); Check(a.Contains("left") && a.Contains("key:38"),"buttons");
                p.LeftStick="wasd"; s.LX=-0.8; s.LY=-0.8; a=Engine.Desired(s,p);
                Check(a.Contains("key:65") && a.Contains("key:87"),"stick diagonal");
                p.Bindings["A"]="key:65"; a=Engine.Desired(s,p); Check(a.Count==3,"duplicate actions");
                p.Bindings["A"]="invalid"; p.DeadZone=100; p.Normalize();
                Check(p.Bindings["A"]=="left" && p.DeadZone==60,"normalization");
                string json=new JavaScriptSerializer().Serialize(p); Profile q=new JavaScriptSerializer().Deserialize<Profile>(json); q.Normalize();
                Check(q.LeftStick=="wasd" && q.GenericAxes.Length==4,"profile serialization");
                Check(System.Runtime.InteropServices.Marshal.SizeOf(typeof(Native.State))==16,"XInput layout");
                Check(System.Runtime.InteropServices.Marshal.SizeOf(typeof(Native.JoyInfo))==52,"WinMM layout");
                FakeOutput f=new FakeOutput(); Engine engine=new Engine(f); p=Profile.Create(); s=new Snapshot();
                p.Bindings["A"]="keys:162,67"; Check(Actions.Valid(p.Bindings["A"]) && !Actions.Valid("keys:65,67"),"combo validation");
                s.Down.Add("A"); engine.Tick(s,p,0.02); engine.Tick(s,p,0.02);
                Check(f.Events.Count==2 && f.Events[0]=="key:162:down" && f.Events[1]=="key:67:down","combo press order and hold");
                engine.Release(); Check(f.Events[2]=="key:67:up" && f.Events[3]=="key:162:up","combo release order");
                f.Events.Clear(); s.Down.Clear(); s.Down.Add("LB"); engine.Tick(s,p,0.02); engine.Tick(s,p,0.02);
                Check(f.Events.Count==1 && f.Events[0]=="mouse:2048:120","wheel initial");
                for (int i=0;i<8;i++) engine.Tick(s,p,0.02); Check(f.Events.Count==2,"wheel repeat");
                engine.Release(); f.Events.Clear(); s.Down.Clear(); s.LX=0.1; engine.Tick(s,p,0.02);
                Check(f.Events.Count==0,"dead zone"); s.LX=1; engine.Tick(s,p,0.02);
                Check(f.Events.Count==1 && f.Events[0].StartsWith("move:"),"cursor movement");
                f.Fail=true; s.LX=0; s.Down.Add("A"); engine.Tick(s,p,0.02); Check(engine.OutputFailed,"output failure");
                p=Profile.Create(); p.Bindings["A"]="key:65"; p.DoubleBindings["A"]="key:66"; p.HoldBindings["A"]="key:67";
                Gestures g=new Gestures(); HashSet<string> down=new HashSet<string>(); down.Add("A");
                Check(g.Update(down,p,0.01).Count==0,"gesture waits"); down.Clear(); g.Update(down,p,0.05);
                down.Add("A"); g.Update(down,p,0.05); down.Clear();
                Check(g.Update(down,p,0.05).Contains("key:66"),"double press"); g.Reset();
                down.Add("A"); g.Update(down,p,0.01); Check(g.Update(down,p,0.51).Contains("key:67"),"hold press");
                down.Clear(); g.Update(down,p,0.01); g.Reset(); down.Add("A"); g.Update(down,p,0.01); down.Clear(); g.Update(down,p,0.01);
                Check(g.Update(down,p,0.31).Contains("key:65"),"single press after timeout");
                byte[] ds=new byte[64]; ds[0]=1; for (int i=1;i<=4;i++) ds[i]=128;
                ds[8]=0x28; ds[9]=0x11; ds[5]=80; ds[10]=1;
                Snapshot ps=PlayStationReports.Parse(ds,64,true,64);
                Check(ps!=null && ps.PlayStation && ps.Down.Contains("A") && ps.Down.Contains("LB") && ps.Down.Contains("LT") && ps.Down.Contains("Extra1"),"DualSense USB report");
                byte[] ds4=new byte[78]; ds4[0]=0x11; for (int i=3;i<=6;i++) ds4[i]=128; ds4[7]=0x48; ds4[8]=0x20;
                ps=PlayStationReports.Parse(ds4,78,false,78);
                Check(ps!=null && ps.Down.Contains("B") && ps.Down.Contains("Start"),"DualShock Bluetooth report");
                byte[] bt=new byte[78]; bt[0]=0x31; for (int i=2;i<=5;i++) bt[i]=128; bt[9]=0x18; bt[10]=0x80;
                ps=PlayStationReports.Parse(bt,78,true,78);
                Check(ps!=null && ps.Down.Contains("X") && ps.Down.Contains("RS") && ps.Device.EndsWith("Bluetooth"),"DualSense Bluetooth report");
                Check(PlayStationReports.Parse(new byte[3],3,true,64)==null,"short report");
                byte[] rumble=PlayStationReports.Rumble(true,true,40,20,2,78);
                uint crc=(uint)(rumble[74] | (rumble[75]<<8) | (rumble[76]<<16) | (rumble[77]<<24));
                Check(rumble[0]==0x31 && rumble[5]==20 && rumble[6]==40 && crc==0x3f3b78bfu,"Bluetooth rumble packet");
                p=Profile.Create(); p.Centers[0]=0.1; p.Minimums[0]=-0.9; p.Maximums[0]=1;
                Snapshot raw=new Snapshot(); raw.LX=0.1; Check(Math.Abs(p.Calibrate(raw).LX)<0.0001,"calibration center");
                p.CalibrationDevice="other"; Check(p.Calibrate(raw).LX==raw.LX,"device-specific calibration");
                foreach (string theme in new string[] {"black","white","gray"}) {
                    Theme.Apply(theme); foreach (Color c in Theme.Colors()) Check(c.R==c.G && c.G==c.B,"grayscale theme");
                }
                Theme.Apply("black");
                p.ThemeName="white"; string updated=new JavaScriptSerializer().Serialize(p); q=new JavaScriptSerializer().Deserialize<Profile>(updated); q.Normalize();
                Check(q.ThemeName=="white" && q.DoubleBindings!=null && q.MinimizeToTray==true,"new settings round trip");
                return "PASS — "+count+" checks";
            } catch (Exception ex) { return ex.ToString(); }
        }
    }
}
