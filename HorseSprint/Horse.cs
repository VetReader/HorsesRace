using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorseSprint
{
    class Horse
    {
        public Label Name { get; set; }
        private int speed = 1;
        public int Speed { get { return speed;} }
        public Label Result { get; set; }
        private DateTime start;
        public DateTime Start { get { return start; } }
        private DateTime end;
        public DateTime End { get { return end; } }
        public ProgressBar progress { get; set; }
        public void SetSpeed(int from, int to)
        {
            Random rnd = new Random();
            from = (from < 1) ? 1 : from;
            to = (to < 1) ? 1 : to;
            if (from > to)
            {
                speed = from;
                from = to;
                to = speed;
            }
            speed = rnd.Next(from, to + 1);
        }
        public void StartSprint()
        {
            start = DateTime.Now;
            Result.Invoke(new Action(() => { Result.Text = ""; }));
            progress.Invoke(new Action(()=> { progress.Value = 0; }));
            end = DateTime.Now;
        }
        public bool StepSprint()
        {
            int step = progress.Value + speed;
            if (progress.Value + speed > progress.Maximum)
            {
                step = progress.Maximum;
            }
            progress.Invoke(new Action(() => { progress.Value = step; }));
            end = DateTime.Now;
            Result.Invoke(new Action(() => { Result.Text = (end-start).Milliseconds.ToString(); }));
            return (progress.Value < progress.Maximum);
        }
    }
}
