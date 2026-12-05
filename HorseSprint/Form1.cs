using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorseSprint
{
    public partial class Form1 : Form
    {
        List<Horse> horses = new List<Horse>();
        int min_speed = -1;
        int max_speed = 20;
        int sleep_interval = 100;
        Object osync = new Object();
        int pos=0;
        public Form1()
        {
            InitializeComponent();
            //загон лошадей на эподром
            horses.Add(new Horse()
                        {
                            Name = label1,
                            Result = label6,
                            progress = progressBar1
                        });
            horses.Add(new Horse()
                        {
                            Name = label2,
                            Result = label7,
                            progress = progressBar2
                        });
            horses.Add(new Horse()
                        {
                            Name = label3,
                            Result = label8,
                            progress = progressBar3
                        });
            horses.Add(new Horse()
                        {
                            Name = label4,
                            Result = label9,
                            progress = progressBar4
                        });
            horses.Add(new Horse()
                        {
                            Name = label5,
                            Result = label10,
                            progress = progressBar5
                        });
        }
        /// <summary>
        /// Начало гонги
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            richTextBox1.Text = "";
            pos = 1;
            foreach (Horse horse in horses)
            {
                //зададим скорость лошади
                horse.SetSpeed(min_speed, max_speed);
                //отправили
                Thread thread = new Thread(new ParameterizedThreadStart(ThreaadHorseSprint));
                thread.Start(horse);
            }
        }
        /// <summary>
        /// Поток бега одной лошади
        /// </summary>
        /// <param name="o"></param>
        void ThreaadHorseSprint(object o)
        {
            Horse horse = (Horse)o;
            horse.StartSprint();
            while (horse.StepSprint())
            {
                Thread.Sleep(sleep_interval);
            }
            this.Invoke(new Action(() => { this.EndHorseSprint(horse); }));
        }
        /// <summary>
        /// CallBack метод завершения гонки лошадью
        /// </summary>
        /// <param name="horse"></param>
        void EndHorseSprint(Horse horse )
        {
            lock (osync)
            {
                horse.Result.Text = $"#{pos}";
                richTextBox1.Text +=$"\r\n№{pos} : {horse.Name.Text}\tSpeed={horse.Speed}\tTime={(horse.End-horse.Start).Ticks}";
                pos++;
                if (pos > 5)
                {
                    List<Horse> res=horses.OrderBy(s => (s.End - s.Start).Ticks).ToList();
                    richTextBox1.Text += "\r\n\r\nPhoto finish";
                    for (int i = 0; i < res.Count; i++)
                    {
                        Horse h = res[i];
                        h.Result.Text += $"({i+1})";
                        richTextBox1.Text += $"\r\n№{i+1} : {h.Name.Text}\tSpeed={h.Speed}\tTime={(h.End - h.Start).Ticks}";
                    }
                    MessageBox.Show("End Sprint");
                    button1.Enabled = true;
                }
            }
        }
        /// <summary>
        /// не закроется пока не закончится гонка
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = !button1.Enabled;
        }
    }
}
