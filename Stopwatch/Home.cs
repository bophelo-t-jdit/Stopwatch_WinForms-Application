namespace Stopwatch
{
    public partial class Home : Form
    {
        private bool isMouseDown = false;

        public Home()
        {
            InitializeComponent();

            // Get day of the week
            string getDay = DateTime.Now.ToString("dddd");

            sunBox.Visible = false;
            monBox.Visible = false;
            tueBox.Visible = false;
            wedBox.Visible = false;
            thuBox.Visible = false;
            friBox.Visible = false;
            satBox.Visible = false;
            dateLabel.Visible = false;

            switch (getDay)
            {
                case "Sunday":
                    sunBox.Visible = true;
                    break;
                case "Monday":
                    monBox.Visible = true;
                    break;
                case "Tuesday":
                    tueBox.Visible = true;
                    break;
                case "Wednesday":
                    wedBox.Visible = true;
                    break;
                case "Thursday":
                    thuBox.Visible = true;
                    break;
                case "Friday":
                    friBox.Visible = true;
                    break;
                case "Saturday":
                    satBox.Visible = true;
                    break;
            }

        }

        private void Home_Load(object sender, EventArgs e)
        {
            // update on load
            UpdateClockLabels();

            // Configure and start the timer
            timer1.Interval = 500;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            UpdateClockLabels();

            if (isMouseDown == true)
            {
                string getMonth = DateTime.Now.ToString("MM");
                string getDay = DateTime.Now.ToString("dd");

                dateLabel.Visible = true;

                hourMinuteDisplay.Text = getMonth;
                secondsLabel.Text = getDay;
                timeType.Visible = false;
            }
            else
            {
                dateLabel.Visible = false;
                timeType.Visible = true;

                UpdateClockLabels();
            }
        }

        private void UpdateClockLabels()
        {
            string getHour = DateTime.Now.ToString("%h");
            string getMinute = DateTime.Now.ToString("mm");
            string getSecond = DateTime.Now.ToString("ss");

            int tfHour = DateTime.Now.Hour;

            if (tfHour >= 12 && tfHour <= 23)
            {
                timeType.Text = "PM";
            }
            else
            {
                timeType.Text = "AM";
            }

            hourMinuteDisplay.Text = $"{getHour}:{getMinute}";
            secondsLabel.Text = getSecond;
        }

        private void rightButton_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = true;
            }
        }

        private void rightButton_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = false;
            }
        }
    }
}
