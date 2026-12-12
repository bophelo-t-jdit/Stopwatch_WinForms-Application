namespace Stopwatch
{
    partial class Home
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            sundayLabel = new Label();
            mondayLabel = new Label();
            daysGroup = new GroupBox();
            satBox = new GroupBox();
            friBox = new GroupBox();
            thuBox = new GroupBox();
            wedBox = new GroupBox();
            tueBox = new GroupBox();
            monBox = new GroupBox();
            sunBox = new GroupBox();
            saturdayLabel = new Label();
            fridayLabel = new Label();
            thursdayLabel = new Label();
            wednesdayLabel = new Label();
            tuesdayLabel = new Label();
            hourMinuteDisplay = new Label();
            secondsLabel = new Label();
            leftButton = new Button();
            modeButton = new Button();
            rightButton = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            timeType = new Label();
            modeDisplay = new Label();
            dateLabel = new Label();
            daysGroup.SuspendLayout();
            SuspendLayout();
            // 
            // sundayLabel
            // 
            sundayLabel.AutoSize = true;
            sundayLabel.Location = new Point(6, 23);
            sundayLabel.Name = "sundayLabel";
            sundayLabel.Size = new Size(38, 20);
            sundayLabel.TabIndex = 0;
            sundayLabel.Text = "SUN";
            // 
            // mondayLabel
            // 
            mondayLabel.AutoSize = true;
            mondayLabel.Location = new Point(50, 23);
            mondayLabel.Name = "mondayLabel";
            mondayLabel.Size = new Size(44, 20);
            mondayLabel.TabIndex = 1;
            mondayLabel.Text = "MON";
            // 
            // daysGroup
            // 
            daysGroup.Controls.Add(satBox);
            daysGroup.Controls.Add(friBox);
            daysGroup.Controls.Add(thuBox);
            daysGroup.Controls.Add(wedBox);
            daysGroup.Controls.Add(tueBox);
            daysGroup.Controls.Add(monBox);
            daysGroup.Controls.Add(sunBox);
            daysGroup.Controls.Add(saturdayLabel);
            daysGroup.Controls.Add(fridayLabel);
            daysGroup.Controls.Add(thursdayLabel);
            daysGroup.Controls.Add(wednesdayLabel);
            daysGroup.Controls.Add(tuesdayLabel);
            daysGroup.Controls.Add(sundayLabel);
            daysGroup.Controls.Add(mondayLabel);
            daysGroup.Location = new Point(62, 83);
            daysGroup.Name = "daysGroup";
            daysGroup.Size = new Size(323, 87);
            daysGroup.TabIndex = 2;
            daysGroup.TabStop = false;
            // 
            // satBox
            // 
            satBox.BackColor = Color.Black;
            satBox.Location = new Point(277, 56);
            satBox.Name = "satBox";
            satBox.Size = new Size(38, 25);
            satBox.TabIndex = 9;
            satBox.TabStop = false;
            satBox.Text = "groupBox1";
            // 
            // friBox
            // 
            friBox.BackColor = Color.Black;
            friBox.Location = new Point(233, 56);
            friBox.Name = "friBox";
            friBox.Size = new Size(38, 25);
            friBox.TabIndex = 8;
            friBox.TabStop = false;
            friBox.Text = "groupBox2";
            // 
            // thuBox
            // 
            thuBox.BackColor = Color.Black;
            thuBox.Location = new Point(189, 56);
            thuBox.Name = "thuBox";
            thuBox.Size = new Size(38, 25);
            thuBox.TabIndex = 7;
            thuBox.TabStop = false;
            thuBox.Text = "groupBox1";
            // 
            // wedBox
            // 
            wedBox.BackColor = Color.Black;
            wedBox.Location = new Point(145, 56);
            wedBox.Name = "wedBox";
            wedBox.Size = new Size(38, 25);
            wedBox.TabIndex = 6;
            wedBox.TabStop = false;
            wedBox.Text = "groupBox2";
            // 
            // tueBox
            // 
            tueBox.BackColor = Color.Black;
            tueBox.Location = new Point(100, 56);
            tueBox.Name = "tueBox";
            tueBox.Size = new Size(38, 25);
            tueBox.TabIndex = 5;
            tueBox.TabStop = false;
            tueBox.Text = "groupBox1";
            // 
            // monBox
            // 
            monBox.BackColor = Color.Black;
            monBox.Location = new Point(50, 56);
            monBox.Name = "monBox";
            monBox.Size = new Size(38, 25);
            monBox.TabIndex = 4;
            monBox.TabStop = false;
            monBox.Text = "groupBox2";
            // 
            // sunBox
            // 
            sunBox.BackColor = Color.Black;
            sunBox.Location = new Point(6, 56);
            sunBox.Name = "sunBox";
            sunBox.Size = new Size(38, 25);
            sunBox.TabIndex = 3;
            sunBox.TabStop = false;
            // 
            // saturdayLabel
            // 
            saturdayLabel.AutoSize = true;
            saturdayLabel.Location = new Point(268, 23);
            saturdayLabel.Name = "saturdayLabel";
            saturdayLabel.Size = new Size(34, 20);
            saturdayLabel.TabIndex = 6;
            saturdayLabel.Text = "SAT";
            // 
            // fridayLabel
            // 
            fridayLabel.AutoSize = true;
            fridayLabel.Location = new Point(233, 23);
            fridayLabel.Name = "fridayLabel";
            fridayLabel.Size = new Size(29, 20);
            fridayLabel.TabIndex = 5;
            fridayLabel.Text = "FRI";
            // 
            // thursdayLabel
            // 
            thursdayLabel.AutoSize = true;
            thursdayLabel.Location = new Point(189, 23);
            thursdayLabel.Name = "thursdayLabel";
            thursdayLabel.Size = new Size(38, 20);
            thursdayLabel.TabIndex = 4;
            thursdayLabel.Text = "THU";
            // 
            // wednesdayLabel
            // 
            wednesdayLabel.AutoSize = true;
            wednesdayLabel.Location = new Point(141, 23);
            wednesdayLabel.Name = "wednesdayLabel";
            wednesdayLabel.Size = new Size(42, 20);
            wednesdayLabel.TabIndex = 3;
            wednesdayLabel.Text = "WED";
            // 
            // tuesdayLabel
            // 
            tuesdayLabel.AutoSize = true;
            tuesdayLabel.Location = new Point(100, 23);
            tuesdayLabel.Name = "tuesdayLabel";
            tuesdayLabel.Size = new Size(35, 20);
            tuesdayLabel.TabIndex = 2;
            tuesdayLabel.Text = "TUE";
            // 
            // hourMinuteDisplay
            // 
            hourMinuteDisplay.AutoSize = true;
            hourMinuteDisplay.Font = new Font("Segoe UI", 50F, FontStyle.Bold);
            hourMinuteDisplay.Location = new Point(37, 183);
            hourMinuteDisplay.Name = "hourMinuteDisplay";
            hourMinuteDisplay.Size = new Size(214, 112);
            hourMinuteDisplay.TabIndex = 3;
            hourMinuteDisplay.Text = "0:00";
            // 
            // secondsLabel
            // 
            secondsLabel.Font = new Font("Segoe UI", 30F);
            secondsLabel.Location = new Point(270, 218);
            secondsLabel.Name = "secondsLabel";
            secondsLabel.Size = new Size(87, 71);
            secondsLabel.TabIndex = 4;
            secondsLabel.Text = "00";
            // 
            // leftButton
            // 
            leftButton.Cursor = Cursors.Hand;
            leftButton.Location = new Point(37, 37);
            leftButton.Name = "leftButton";
            leftButton.Size = new Size(94, 29);
            leftButton.TabIndex = 5;
            leftButton.Text = "Stop/Alarm";
            leftButton.UseVisualStyleBackColor = true;
            // 
            // modeButton
            // 
            modeButton.Cursor = Cursors.Hand;
            modeButton.Location = new Point(182, 37);
            modeButton.Name = "modeButton";
            modeButton.Size = new Size(94, 29);
            modeButton.TabIndex = 6;
            modeButton.Text = "Mode";
            modeButton.UseVisualStyleBackColor = true;
            // 
            // rightButton
            // 
            rightButton.Cursor = Cursors.Hand;
            rightButton.Location = new Point(324, 37);
            rightButton.Name = "rightButton";
            rightButton.Size = new Size(94, 29);
            rightButton.TabIndex = 7;
            rightButton.Text = "Start/Date";
            rightButton.UseVisualStyleBackColor = true;
            rightButton.MouseDown += rightButton_MouseDown;
            rightButton.MouseUp += rightButton_MouseUp;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 200;
            timer1.Tick += timer1_Tick;
            // 
            // timeType
            // 
            timeType.AutoSize = true;
            timeType.Font = new Font("Segoe UI", 16F);
            timeType.Location = new Point(380, 242);
            timeType.Name = "timeType";
            timeType.Size = new Size(58, 37);
            timeType.TabIndex = 8;
            timeType.Text = "AM";
            // 
            // modeDisplay
            // 
            modeDisplay.AutoSize = true;
            modeDisplay.Font = new Font("Segoe UI", 12F);
            modeDisplay.Location = new Point(186, 321);
            modeDisplay.Name = "modeDisplay";
            modeDisplay.Size = new Size(64, 28);
            modeDisplay.TabIndex = 9;
            modeDisplay.Text = "Mode";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Location = new Point(373, 183);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(45, 20);
            dateLabel.TabIndex = 10;
            dateLabel.Text = "DATE";
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 368);
            Controls.Add(dateLabel);
            Controls.Add(modeDisplay);
            Controls.Add(timeType);
            Controls.Add(rightButton);
            Controls.Add(modeButton);
            Controls.Add(leftButton);
            Controls.Add(secondsLabel);
            Controls.Add(hourMinuteDisplay);
            Controls.Add(daysGroup);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Home";
            Text = "Stopwatch";
            daysGroup.ResumeLayout(false);
            daysGroup.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label sundayLabel;
        private Label mondayLabel;
        private GroupBox daysGroup;
        private Label saturdayLabel;
        private Label fridayLabel;
        private Label thursdayLabel;
        private Label wednesdayLabel;
        private Label tuesdayLabel;
        private GroupBox sunBox;
        private GroupBox monBox;
        private GroupBox tueBox;
        private GroupBox wedBox;
        private GroupBox thuBox;
        private GroupBox friBox;
        private GroupBox satBox;
        private Label hourMinuteDisplay;
        private Label secondsLabel;
        private Button leftButton;
        private Button modeButton;
        private Button rightButton;
        private System.Windows.Forms.Timer timer1;
        private Label timeType;
        private Label modeDisplay;
        private Label dateLabel;
    }
}
