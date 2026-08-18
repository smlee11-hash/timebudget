namespace TimeBudget.Forms
{
    partial class SelectedDayScheduleControl
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            mainLayoutPanel = new TableLayoutPanel();
            datePanel = new Panel();
            addScheduleButton = new Button();
            dateHintLabel = new Label();
            selectedDateLabel = new Label();
            featuredPanel = new Panel();
            featuredKindLabel = new Label();
            featuredMetaLabel = new Label();
            featuredTitleLabel = new Label();
            featuredCaptionLabel = new Label();
            timelineTitleLabel = new Label();
            scheduleListPanel = new FlowLayoutPanel();
            mainLayoutPanel.SuspendLayout();
            datePanel.SuspendLayout();
            featuredPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainLayoutPanel
            // 
            mainLayoutPanel.ColumnCount = 1;
            mainLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayoutPanel.Controls.Add(datePanel, 0, 0);
            mainLayoutPanel.Controls.Add(featuredPanel, 0, 2);
            mainLayoutPanel.Controls.Add(timelineTitleLabel, 0, 3);
            mainLayoutPanel.Controls.Add(scheduleListPanel, 0, 4);
            mainLayoutPanel.Dock = DockStyle.Fill;
            mainLayoutPanel.Location = new Point(20, 20);
            mainLayoutPanel.Margin = new Padding(0);
            mainLayoutPanel.Name = "mainLayoutPanel";
            mainLayoutPanel.RowCount = 5;
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayoutPanel.Size = new Size(380, 580);
            mainLayoutPanel.TabIndex = 0;
            // 
            // datePanel
            // 
            datePanel.Controls.Add(addScheduleButton);
            datePanel.Controls.Add(dateHintLabel);
            datePanel.Controls.Add(selectedDateLabel);
            datePanel.Dock = DockStyle.Fill;
            datePanel.Location = new Point(0, 0);
            datePanel.Margin = new Padding(0);
            datePanel.Name = "datePanel";
            datePanel.Size = new Size(380, 60);
            datePanel.TabIndex = 0;
            // 
            // addScheduleButton
            // 
            addScheduleButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addScheduleButton.Location = new Point(270, 8);
            addScheduleButton.Margin = new Padding(0);
            addScheduleButton.Name = "addScheduleButton";
            addScheduleButton.Size = new Size(110, 38);
            addScheduleButton.TabIndex = 2;
            addScheduleButton.Text = "+ 일정 추가";
            addScheduleButton.UseVisualStyleBackColor = false;
            addScheduleButton.Click += AddScheduleButton_Click;
            // 
            // dateHintLabel
            // 
            dateHintLabel.AutoSize = true;
            dateHintLabel.Font = new Font("맑은 고딕", 8F);
            dateHintLabel.ForeColor = Color.FromArgb(104, 117, 138);
            dateHintLabel.Location = new Point(1, 29);
            dateHintLabel.Name = "dateHintLabel";
            dateHintLabel.Size = new Size(147, 19);
            dateHintLabel.TabIndex = 1;
            dateHintLabel.Text = "선택 날짜의 상세 일정";
            // 
            // selectedDateLabel
            // 
            selectedDateLabel.AutoSize = true;
            selectedDateLabel.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            selectedDateLabel.ForeColor = Color.FromArgb(23, 32, 51);
            selectedDateLabel.Location = new Point(0, 0);
            selectedDateLabel.Name = "selectedDateLabel";
            selectedDateLabel.Size = new Size(109, 25);
            selectedDateLabel.TabIndex = 0;
            selectedDateLabel.Text = "선택한 날짜";
            // 
            // featuredPanel
            // 
            featuredPanel.BackColor = Color.FromArgb(234, 240, 255);
            featuredPanel.Controls.Add(featuredKindLabel);
            featuredPanel.Controls.Add(featuredMetaLabel);
            featuredPanel.Controls.Add(featuredTitleLabel);
            featuredPanel.Controls.Add(featuredCaptionLabel);
            featuredPanel.Dock = DockStyle.Fill;
            featuredPanel.Location = new Point(0, 78);
            featuredPanel.Margin = new Padding(0);
            featuredPanel.Name = "featuredPanel";
            featuredPanel.Padding = new Padding(16);
            featuredPanel.Size = new Size(380, 116);
            featuredPanel.TabIndex = 1;
            // 
            // featuredKindLabel
            // 
            featuredKindLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            featuredKindLabel.AutoSize = true;
            featuredKindLabel.BackColor = Color.FromArgb(104, 117, 138);
            featuredKindLabel.Font = new Font("맑은 고딕", 8F);
            featuredKindLabel.ForeColor = Color.White;
            featuredKindLabel.Location = new Point(315, 16);
            featuredKindLabel.Name = "featuredKindLabel";
            featuredKindLabel.Padding = new Padding(7, 3, 7, 3);
            featuredKindLabel.Size = new Size(49, 25);
            featuredKindLabel.TabIndex = 3;
            featuredKindLabel.Text = "없음";
            // 
            // featuredMetaLabel
            // 
            featuredMetaLabel.AutoEllipsis = true;
            featuredMetaLabel.Font = new Font("맑은 고딕", 8F);
            featuredMetaLabel.ForeColor = Color.FromArgb(104, 117, 138);
            featuredMetaLabel.Location = new Point(17, 76);
            featuredMetaLabel.Name = "featuredMetaLabel";
            featuredMetaLabel.Size = new Size(347, 20);
            featuredMetaLabel.TabIndex = 2;
            featuredMetaLabel.Text = "일정 데이터가 연결되면 표시됩니다";
            // 
            // featuredTitleLabel
            // 
            featuredTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            featuredTitleLabel.AutoEllipsis = true;
            featuredTitleLabel.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            featuredTitleLabel.ForeColor = Color.FromArgb(23, 32, 51);
            featuredTitleLabel.Location = new Point(16, 38);
            featuredTitleLabel.Name = "featuredTitleLabel";
            featuredTitleLabel.Size = new Size(348, 27);
            featuredTitleLabel.TabIndex = 1;
            featuredTitleLabel.Text = "등록된 일정이 없습니다";
            // 
            // featuredCaptionLabel
            // 
            featuredCaptionLabel.AutoSize = true;
            featuredCaptionLabel.Font = new Font("맑은 고딕", 8F);
            featuredCaptionLabel.ForeColor = Color.FromArgb(104, 117, 138);
            featuredCaptionLabel.Location = new Point(16, 13);
            featuredCaptionLabel.Name = "featuredCaptionLabel";
            featuredCaptionLabel.Size = new Size(101, 19);
            featuredCaptionLabel.TabIndex = 0;
            featuredCaptionLabel.Text = "가장 가까운 일정";
            // 
            // timelineTitleLabel
            // 
            timelineTitleLabel.Dock = DockStyle.Fill;
            timelineTitleLabel.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            timelineTitleLabel.ForeColor = Color.FromArgb(23, 32, 51);
            timelineTitleLabel.Location = new Point(0, 194);
            timelineTitleLabel.Margin = new Padding(0);
            timelineTitleLabel.Name = "timelineTitleLabel";
            timelineTitleLabel.Size = new Size(380, 46);
            timelineTitleLabel.TabIndex = 2;
            timelineTitleLabel.Text = "시간대별 상세 일정";
            timelineTitleLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // scheduleListPanel
            // 
            scheduleListPanel.AutoScroll = true;
            scheduleListPanel.BackColor = Color.White;
            scheduleListPanel.Dock = DockStyle.Fill;
            scheduleListPanel.FlowDirection = FlowDirection.TopDown;
            scheduleListPanel.Location = new Point(0, 250);
            scheduleListPanel.Margin = new Padding(0, 10, 0, 0);
            scheduleListPanel.Name = "scheduleListPanel";
            scheduleListPanel.Size = new Size(380, 330);
            scheduleListPanel.TabIndex = 3;
            scheduleListPanel.WrapContents = false;
            // 
            // SelectedDayScheduleControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(mainLayoutPanel);
            MinimumSize = new Size(320, 400);
            Name = "SelectedDayScheduleControl";
            Padding = new Padding(20);
            Size = new Size(420, 620);
            mainLayoutPanel.ResumeLayout(false);
            datePanel.ResumeLayout(false);
            datePanel.PerformLayout();
            featuredPanel.ResumeLayout(false);
            featuredPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainLayoutPanel;
        private Panel datePanel;
        private Button addScheduleButton;
        private Label dateHintLabel;
        private Label selectedDateLabel;
        private Panel featuredPanel;
        private Label featuredKindLabel;
        private Label featuredMetaLabel;
        private Label featuredTitleLabel;
        private Label featuredCaptionLabel;
        private Label timelineTitleLabel;
        private FlowLayoutPanel scheduleListPanel;
    }
}
