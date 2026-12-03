using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace AllpickAutoClicker
{
    public class MainForm : Form
    {
        // Theme Colors
        private static readonly Color BgPage = Color.FromArgb(241, 245, 249);
        private static readonly Color BgCard = Color.White;
        private static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
        private static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        private static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color AccentGreen = Color.FromArgb(5, 150, 105);
        private static readonly Color AccentRed = Color.FromArgb(225, 29, 72);

        // Controls
        private Label lblStatusBadge;
        private Label lblClickCount;
        private Label lblCursorLive;
        private NumericUpDown numHours;
        private NumericUpDown numMins;
        private NumericUpDown numSecs;
        private NumericUpDown numMillis;
        private CheckBox chkJitter;
        private NumericUpDown numJitterMs;

        private ComboBox cmbButton;
        private ComboBox cmbClickType;
        private ComboBox cmbHotkey;

        private RadioButton radRepeatInfinite;
        private RadioButton radRepeatCount;
        private NumericUpDown numRepeatCount;

        private RadioButton radPosCurrent;
        private RadioButton radPosFixed;
        private NumericUpDown numPosX;
        private NumericUpDown numPosY;
        private Button btnPickPos;

        private CheckBox chkTopMost;
        private CheckBox chkCornerFailsafe;

        private Button btnToggle;
        private Button btnResetCount;

        // Runtime State
        private volatile bool isRunning = false;
        private Thread workerThread;
        private long clickCount = 0;
        private uint activeToggleVk = NativeInput.VK_F6;
        private string activeToggleName = "F6";
        private System.Windows.Forms.Timer uiTimer;
        private bool isPickingPosition = false;

        public MainForm()
        {
            Text = "Allpick 심플 오토 클릭커 v1.0";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(446, 625);
            BackColor = BgPage;
            Font = new Font("Malgun Gothic", 9.5f, FontStyle.Regular);
            TopMost = true;

            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                // Fallback to default icon
            }

            BuildUI();
            InitTimer();
        }

        private void BuildUI()
        {
            // Header Banner
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(446, 64),
                BackColor = TextDark
            };
            Controls.Add(header);

            Label lblTitle = new Label
            {
                Text = "Allpick 심플 오토 클릭커",
                ForeColor = Color.White,
                Font = new Font("Malgun Gothic", 12.5f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 12)
            };
            header.Controls.Add(lblTitle);

            Label lblSub = new Label
            {
                Text = "무설치 포터블 · 100% 무료 · 오프라인 안전 실행",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Malgun Gothic", 8.2f, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(19, 38)
            };
            header.Controls.Add(lblSub);

            lblStatusBadge = new Label
            {
                Text = "● 대기 중",
                ForeColor = Color.FromArgb(203, 213, 225),
                BackColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Malgun Gothic", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(98, 28),
                Location = new Point(332, 18)
            };
            header.Controls.Add(lblStatusBadge);

            int y = 76;

            // Card 1: Click Interval
            Panel cardInterval = CreateCard(16, y, 414, 124, "1. 클릭 간격 설정 (최소 10ms)");
            Controls.Add(cardInterval);

            numHours = CreateNum(cardInterval, 14, 34, 56, 0, 23, 0, "시간");
            numMins = CreateNum(cardInterval, 112, 34, 56, 0, 59, 0, "분");
            numSecs = CreateNum(cardInterval, 198, 34, 56, 0, 59, 0, "초");
            numMillis = CreateNum(cardInterval, 284, 34, 78, 0, 999, 100, "ms");

            // Quick presets
            int px = 14;
            AddPresetBtn(cardInterval, "초당 1회", 1000, ref px, 68);
            AddPresetBtn(cardInterval, "초당 5회", 200, ref px, 68);
            AddPresetBtn(cardInterval, "초당 10회", 100, ref px, 68);
            AddPresetBtn(cardInterval, "초당 20회", 50, ref px, 68);

            chkJitter = new CheckBox
            {
                Text = "랜덤 간격 오차(±ms):",
                Location = new Point(14, 96),
                AutoSize = true,
                ForeColor = TextMuted,
                Font = new Font("Malgun Gothic", 8.5f)
            };
            cardInterval.Controls.Add(chkJitter);

            numJitterMs = new NumericUpDown
            {
                Location = new Point(190, 93),
                Size = new Size(64, 24),
                Minimum = 0,
                Maximum = 500,
                Value = 20,
                Enabled = false,
                Font = new Font("Malgun Gothic", 8.5f)
            };
            cardInterval.Controls.Add(numJitterMs);
            chkJitter.CheckedChanged += (s, e) => numJitterMs.Enabled = chkJitter.Checked;

            y += 134;

            // Card 2: Click Options & Hotkey
            Panel cardOpt = CreateCard(16, y, 414, 92, "2. 클릭 방식 및 단축키");
            Controls.Add(cardOpt);

            AddSmallLabel(cardOpt, "마우스 버튼", 14, 30);
            cmbButton = new ComboBox
            {
                Location = new Point(14, 50),
                Size = new Size(120, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbButton.Items.AddRange(new object[] { "왼쪽 클릭", "오른쪽 클릭", "휠(가운데)" });
            cmbButton.SelectedIndex = 0;
            cardOpt.Controls.Add(cmbButton);

            AddSmallLabel(cardOpt, "클릭 유형", 148, 30);
            cmbClickType = new ComboBox
            {
                Location = new Point(148, 50),
                Size = new Size(120, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbClickType.Items.AddRange(new object[] { "싱글 클릭", "더블 클릭" });
            cmbClickType.SelectedIndex = 0;
            cardOpt.Controls.Add(cmbClickType);

            AddSmallLabel(cardOpt, "시작/중지 단축키", 282, 30);
            cmbHotkey = new ComboBox
            {
                Location = new Point(282, 50),
                Size = new Size(116, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbHotkey.Items.AddRange(new object[] { "F6", "F7", "F8", "F9", "F10" });
            cmbHotkey.SelectedIndex = 0;
            cmbHotkey.SelectedIndexChanged += (s, e) => ApplySelectedHotkey();
            cardOpt.Controls.Add(cmbHotkey);

            y += 102;

            // Card 3: Repeat Mode
            Panel cardRepeat = CreateCard(16, y, 414, 72, "3. 반복 횟수");
            Controls.Add(cardRepeat);

            radRepeatInfinite = new RadioButton
            {
                Text = "중지할 때까지 반복",
                Location = new Point(14, 36),
                AutoSize = true,
                Checked = true
            };
            cardRepeat.Controls.Add(radRepeatInfinite);

            radRepeatCount = new RadioButton
            {
                Text = "지정 횟수:",
                Location = new Point(195, 36),
                AutoSize = true
            };
            cardRepeat.Controls.Add(radRepeatCount);

            numRepeatCount = new NumericUpDown
            {
                Location = new Point(290, 33),
                Size = new Size(82, 24),
                Minimum = 1,
                Maximum = 1000000,
                Value = 100,
                Enabled = false
            };
            cardRepeat.Controls.Add(numRepeatCount);

            Label lblTimes = new Label
            {
                Text = "회",
                Location = new Point(376, 37),
                AutoSize = true,
                ForeColor = TextMuted
            };
            cardRepeat.Controls.Add(lblTimes);

            radRepeatCount.CheckedChanged += (s, e) => numRepeatCount.Enabled = radRepeatCount.Checked;

            y += 82;

            // Card 4: Position
            Panel cardPos = CreateCard(16, y, 414, 96, "4. 클릭 위치");
            Controls.Add(cardPos);

            radPosCurrent = new RadioButton
            {
                Text = "현재 마우스 커서 위치",
                Location = new Point(14, 34),
                AutoSize = true,
                Checked = true
            };
            cardPos.Controls.Add(radPosCurrent);

            lblCursorLive = new Label
            {
                Text = "현재 좌표: X=0, Y=0",
                Location = new Point(222, 36),
                Size = new Size(178, 20),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = TextMuted,
                Font = new Font("Consolas", 8.5f)
            };
            cardPos.Controls.Add(lblCursorLive);

            radPosFixed = new RadioButton
            {
                Text = "고정 좌표:",
                Location = new Point(14, 62),
                AutoSize = true
            };
            cardPos.Controls.Add(radPosFixed);

            AddSmallLabel(cardPos, "X", 104, 65);
            numPosX = new NumericUpDown
            {
                Location = new Point(120, 60),
                Size = new Size(74, 24),
                Minimum = -10000,
                Maximum = 20000,
                Value = 500,
                Enabled = false
            };
            cardPos.Controls.Add(numPosX);

            AddSmallLabel(cardPos, "Y", 204, 65);
            numPosY = new NumericUpDown
            {
                Location = new Point(220, 60),
                Size = new Size(74, 24),
                Minimum = -10000,
                Maximum = 20000,
                Value = 500,
                Enabled = false
            };
            cardPos.Controls.Add(numPosY);

            btnPickPos = new Button
            {
                Text = "좌표 찍기",
                Location = new Point(304, 58),
                Size = new Size(94, 27),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(239, 246, 255),
                ForeColor = AccentBlue,
                Font = new Font("Malgun Gothic", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPickPos.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnPickPos.Click += (s, e) => StartPickPosition();
            cardPos.Controls.Add(btnPickPos);

            radPosFixed.CheckedChanged += (s, e) =>
            {
                numPosX.Enabled = radPosFixed.Checked;
                numPosY.Enabled = radPosFixed.Checked;
            };

            y += 106;

            // Safety Toggles Row
            chkTopMost = new CheckBox
            {
                Text = "항상 위에 표시",
                Location = new Point(20, y),
                AutoSize = true,
                Checked = true,
                ForeColor = TextDark,
                Font = new Font("Malgun Gothic", 8.8f)
            };
            chkTopMost.CheckedChanged += (s, e) => TopMost = chkTopMost.Checked;
            Controls.Add(chkTopMost);

            chkCornerFailsafe = new CheckBox
            {
                Text = "안전 정지 (좌측 상단 모서리 이동 시 자동 중지)",
                Location = new Point(144, y),
                AutoSize = true,
                Checked = true,
                ForeColor = Color.FromArgb(5, 150, 105),
                Font = new Font("Malgun Gothic", 8.5f, FontStyle.Bold)
            };
            Controls.Add(chkCornerFailsafe);

            y += 28;

            // Action Buttons
            btnToggle = new Button
            {
                Text = "▶ 시작 (F6)",
                Location = new Point(16, y),
                Size = new Size(288, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = AccentBlue,
                ForeColor = Color.White,
                Font = new Font("Malgun Gothic", 11.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.Click += (s, e) => ToggleClicking();
            Controls.Add(btnToggle);

            btnResetCount = new Button
            {
                Text = "카운트 초기화",
                Location = new Point(314, y),
                Size = new Size(116, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = BgCard,
                ForeColor = TextDark,
                Font = new Font("Malgun Gothic", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnResetCount.FlatAppearance.BorderColor = BorderColor;
            btnResetCount.Click += (s, e) =>
            {
                Interlocked.Exchange(ref clickCount, 0);
                lblClickCount.Text = "누적 클릭: 0회";
            };
            Controls.Add(btnResetCount);

            y += 56;

            // Footer bar
            Panel footer = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(446, 34),
                BackColor = Color.FromArgb(226, 232, 240)
            };
            Controls.Add(footer);

            lblClickCount = new Label
            {
                Text = "누적 클릭: 0회",
                Location = new Point(16, 8),
                AutoSize = true,
                Font = new Font("Malgun Gothic", 8.8f, FontStyle.Bold),
                ForeColor = TextDark
            };
            footer.Controls.Add(lblClickCount);

            LinkLabel lnkSite = new LinkLabel
            {
                Text = "allpick.org (무료 도구 · 테스트)",
                Location = new Point(252, 8),
                AutoSize = true,
                Font = new Font("Malgun Gothic", 8.5f, FontStyle.Bold),
                LinkColor = AccentBlue
            };
            lnkSite.LinkClicked += (s, e) =>
            {
                try
                {
                    Process.Start("https://tools.allpick.org/auto-clicker/");
                }
                catch { }
            };
            footer.Controls.Add(lnkSite);
        }

        private Panel CreateCard(int x, int y, int w, int h, string title)
        {
            Panel p = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = BgCard
            };
            p.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(BorderColor, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            };
            Label lbl = new Label
            {
                Text = title,
                Location = new Point(14, 9),
                AutoSize = true,
                Font = new Font("Malgun Gothic", 9f, FontStyle.Bold),
                ForeColor = TextDark
            };
            p.Controls.Add(lbl);
            return p;
        }

        private NumericUpDown CreateNum(Panel parent, int x, int y, int w, int min, int max, int val, string unit)
        {
            NumericUpDown n = new NumericUpDown
            {
                Location = new Point(x, y),
                Size = new Size(w, 25),
                Minimum = min,
                Maximum = max,
                Value = val,
                Font = new Font("Consolas", 9.5f)
            };
            parent.Controls.Add(n);

            Label u = new Label
            {
                Text = unit,
                Location = new Point(x + w + 3, y + 4),
                AutoSize = true,
                ForeColor = TextMuted,
                Font = new Font("Malgun Gothic", 8.5f)
            };
            parent.Controls.Add(u);
            return n;
        }

        private void AddSmallLabel(Panel parent, string text, int x, int y)
        {
            Label l = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = TextMuted,
                Font = new Font("Malgun Gothic", 8.2f)
            };
            parent.Controls.Add(l);
        }

        private void AddPresetBtn(Panel parent, string label, int ms, ref int x, int y)
        {
            Button b = new Button
            {
                Text = label,
                Location = new Point(x, y),
                Size = new Size(92, 23),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = TextDark,
                Font = new Font("Malgun Gothic", 8f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = BorderColor;
            b.Click += (s, e) =>
            {
                numHours.Value = 0;
                numMins.Value = 0;
                numSecs.Value = ms / 1000;
                numMillis.Value = ms % 1000;
            };
            parent.Controls.Add(b);
            x += 98;
        }

        private void InitTimer()
        {
            uiTimer = new System.Windows.Forms.Timer { Interval = 80 };
            uiTimer.Tick += (s, e) =>
            {
                NativeInput.POINT pt;
                if (NativeInput.GetCursorPos(out pt))
                {
                    lblCursorLive.Text = string.Format("현재 좌표: X={0}, Y={1}", pt.X, pt.Y);
                }
                long count = Interlocked.Read(ref clickCount);
                lblClickCount.Text = string.Format("누적 클릭: {0:N0}회", count);
            };
            uiTimer.Start();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplySelectedHotkey();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopClicking();
            UnregisterAllHotkeys();
            if (uiTimer != null) uiTimer.Stop();
            base.OnFormClosing(e);
        }

        private void UnregisterAllHotkeys()
        {
            try
            {
                NativeInput.UnregisterHotKey(Handle, NativeInput.HOTKEY_TOGGLE_ID);
                NativeInput.UnregisterHotKey(Handle, NativeInput.HOTKEY_PICK_ID);
                NativeInput.UnregisterHotKey(Handle, NativeInput.HOTKEY_ESC_ID);
            }
            catch { }
        }

        private void ApplySelectedHotkey()
        {
            if (!IsHandleCreated) return;

            string sel = cmbHotkey.SelectedItem != null ? cmbHotkey.SelectedItem.ToString() : "F6";
            activeToggleName = sel;
            switch (sel)
            {
                case "F7": activeToggleVk = NativeInput.VK_F7; break;
                case "F8": activeToggleVk = NativeInput.VK_F8; break;
                case "F9": activeToggleVk = NativeInput.VK_F9; break;
                case "F10": activeToggleVk = NativeInput.VK_F10; break;
                default: activeToggleVk = NativeInput.VK_F6; break;
            }

            NativeInput.UnregisterHotKey(Handle, NativeInput.HOTKEY_TOGGLE_ID);
            NativeInput.RegisterHotKey(Handle, NativeInput.HOTKEY_TOGGLE_ID, NativeInput.MOD_NOREPEAT, activeToggleVk);
            UpdateToggleButtonText();
        }

        private void StartPickPosition()
        {
            if (isRunning) StopClicking();
            radPosFixed.Checked = true;
            isPickingPosition = true;
            btnPickPos.Text = "클릭 대기...";
            btnPickPos.BackColor = Color.FromArgb(254, 243, 199);
            btnPickPos.ForeColor = Color.FromArgb(180, 83, 9);

            // Transparent full-screen overlay to capture exact click coordinate cleanly
            Form overlay = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                WindowState = FormWindowState.Maximized,
                TopMost = true,
                Opacity = 0.18,
                BackColor = Color.FromArgb(37, 99, 235),
                Cursor = Cursors.Cross,
                ShowInTaskbar = false
            };
            Label hint = new Label
            {
                Text = "클릭할 위치에서 마우스 왼쪽 버튼을 누르세요 (취소: ESC)",
                BackColor = TextDark,
                ForeColor = Color.White,
                Font = new Font("Malgun Gothic", 13f, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(16, 10, 16, 10)
            };
            overlay.Controls.Add(hint);
            overlay.Shown += (s, e) =>
            {
                hint.Location = new Point((overlay.Width - hint.Width) / 2, 48);
            };
            overlay.MouseDown += (s, e) =>
            {
                NativeInput.POINT pt;
                if (NativeInput.GetCursorPos(out pt))
                {
                    numPosX.Value = Math.Max(numPosX.Minimum, Math.Min(numPosX.Maximum, pt.X));
                    numPosY.Value = Math.Max(numPosY.Minimum, Math.Min(numPosY.Maximum, pt.Y));
                }
                overlay.Close();
            };
            overlay.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) overlay.Close();
            };
            overlay.FormClosed += (s, e) =>
            {
                isPickingPosition = false;
                btnPickPos.Text = "좌표 찍기";
                btnPickPos.BackColor = Color.FromArgb(239, 246, 255);
                btnPickPos.ForeColor = AccentBlue;
            };
            overlay.ShowDialog(this);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeInput.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == NativeInput.HOTKEY_TOGGLE_ID && !isPickingPosition)
                {
                    ToggleClicking();
                }
                else if (id == NativeInput.HOTKEY_ESC_ID && isRunning)
                {
                    StopClicking();
                }
            }
            base.WndProc(ref m);
        }

        private void ToggleClicking()
        {
            if (isRunning) StopClicking();
            else StartClicking();
        }

        private void StartClicking()
        {
            int intervalMs =
                (int)numHours.Value * 3600000 +
                (int)numMins.Value * 60000 +
                (int)numSecs.Value * 1000 +
                (int)numMillis.Value;

            if (intervalMs < 10)
            {
                intervalMs = 10;
                numMillis.Value = 10;
            }

            bool useJitter = chkJitter.Checked;
            int jitterMs = (int)numJitterMs.Value;
            NativeInput.MouseButtonType btnType = (NativeInput.MouseButtonType)cmbButton.SelectedIndex;
            bool isDouble = cmbClickType.SelectedIndex == 1;
            bool limited = radRepeatCount.Checked;
            long maxClicks = (long)numRepeatCount.Value;
            bool fixedPos = radPosFixed.Checked;
            int targetX = (int)numPosX.Value;
            int targetY = (int)numPosY.Value;
            bool cornerFailsafe = chkCornerFailsafe.Checked;

            isRunning = true;
            SetInputsEnabled(false);

            // Register ESC as emergency stop while running
            NativeInput.RegisterHotKey(Handle, NativeInput.HOTKEY_ESC_ID, NativeInput.MOD_NOREPEAT, NativeInput.VK_ESCAPE);

            UpdateToggleButtonText();
            lblStatusBadge.Text = "● 실행 중";
            lblStatusBadge.ForeColor = Color.White;
            lblStatusBadge.BackColor = AccentGreen;

            workerThread = new Thread(() =>
            {
                Random rng = new Random();
                long done = 0;

                while (isRunning)
                {
                    if (cornerFailsafe)
                    {
                        NativeInput.POINT pt;
                        if (NativeInput.GetCursorPos(out pt) && pt.X <= 4 && pt.Y <= 4)
                        {
                            BeginInvoke(new Action(StopClicking));
                            break;
                        }
                    }

                    if (fixedPos)
                    {
                        NativeInput.SetCursorPos(targetX, targetY);
                    }

                    NativeInput.PerformClick(btnType, isDouble);
                    Interlocked.Increment(ref clickCount);
                    done++;

                    if (limited && done >= maxClicks)
                    {
                        BeginInvoke(new Action(StopClicking));
                        break;
                    }

                    int waitMs = intervalMs;
                    if (useJitter && jitterMs > 0)
                    {
                        int delta = rng.Next(-jitterMs, jitterMs + 1);
                        waitMs = Math.Max(10, intervalMs + delta);
                    }

                    // Responsive sleep in small slices so stop is instant
                    int slept = 0;
                    while (isRunning && slept < waitMs)
                    {
                        int step = Math.Min(25, waitMs - slept);
                        Thread.Sleep(step);
                        slept += step;
                    }
                }
            })
            {
                IsBackground = true
            };
            workerThread.Start();
        }

        private void StopClicking()
        {
            isRunning = false;
            try
            {
                if (IsHandleCreated)
                {
                    NativeInput.UnregisterHotKey(Handle, NativeInput.HOTKEY_ESC_ID);
                }
            }
            catch { }

            if (InvokeRequired)
            {
                BeginInvoke(new Action(ApplyStoppedUI));
            }
            else
            {
                ApplyStoppedUI();
            }
        }

        private void ApplyStoppedUI()
        {
            SetInputsEnabled(true);
            UpdateToggleButtonText();
            lblStatusBadge.Text = "● 대기 중";
            lblStatusBadge.ForeColor = Color.FromArgb(203, 213, 225);
            lblStatusBadge.BackColor = Color.FromArgb(30, 41, 59);
        }

        private void SetInputsEnabled(bool enabled)
        {
            numHours.Enabled = enabled;
            numMins.Enabled = enabled;
            numSecs.Enabled = enabled;
            numMillis.Enabled = enabled;
            chkJitter.Enabled = enabled;
            numJitterMs.Enabled = enabled && chkJitter.Checked;
            cmbButton.Enabled = enabled;
            cmbClickType.Enabled = enabled;
            cmbHotkey.Enabled = enabled;
            radRepeatInfinite.Enabled = enabled;
            radRepeatCount.Enabled = enabled;
            numRepeatCount.Enabled = enabled && radRepeatCount.Checked;
            radPosCurrent.Enabled = enabled;
            radPosFixed.Enabled = enabled;
            numPosX.Enabled = enabled && radPosFixed.Checked;
            numPosY.Enabled = enabled && radPosFixed.Checked;
            btnPickPos.Enabled = enabled;
        }

        private void UpdateToggleButtonText()
        {
            if (isRunning)
            {
                btnToggle.Text = string.Format("■ 중지 ({0} / ESC)", activeToggleName);
                btnToggle.BackColor = AccentRed;
            }
            else
            {
                btnToggle.Text = string.Format("▶ 시작 ({0})", activeToggleName);
                btnToggle.BackColor = AccentBlue;
            }
        }
    }
}
