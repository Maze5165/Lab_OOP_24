using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab_OOP_24
{
    public partial class Form1 : Form
    {
        Thread thread1;
        Thread thread2;
        Thread thread3;

        public Form1()
        {
            InitializeComponent();
            thread1 = new Thread(new ThreadStart(Blowfish_Method));
            thread2 = new Thread(new ThreadStart(MD5_Method));
            thread3 = new Thread(new ThreadStart(WAKE_Method));
        }

        private void Blowfish_Method()
        {
            try
            {
                while (true)
                {
                    Thread.Sleep(500);
                    string data = Guid.NewGuid().ToString().Substring(0, 12);
                    richTextBox1.Invoke((MethodInvoker)delegate ()
                    {
                        richTextBox1.Text += "BLOWFISH: " + data + "\n";
                    });
                }
            }
            catch { }
        }

        private void MD5_Method()
        {
            try
            {
                using (MD5 md5 = MD5.Create())
                {
                    while (true)
                    {
                        Thread.Sleep(500);
                        byte[] input = Encoding.ASCII.GetBytes(Guid.NewGuid().ToString());
                        byte[] hash = md5.ComputeHash(input);
                        string hex = BitConverter.ToString(hash).Replace("-", "").Substring(0, 16);

                        richTextBox2.Invoke((MethodInvoker)delegate ()
                        {
                            richTextBox2.Text += "MD5: " + hex + "\n";
                        });
                    }
                }
            }
            catch { }
        }

        private void WAKE_Method()
        {
            try
            {
                while (true)
                {
                    Thread.Sleep(500);
                    string data = Guid.NewGuid().ToString().Substring(0, 8);
                    richTextBox3.Invoke((MethodInvoker)delegate ()
                    {
                        richTextBox3.Text += "WAKE: " + data + "\n";
                    });
                }
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (thread1.ThreadState == ThreadState.Unstarted) thread1.Start();
            else if (thread1.ThreadState == ThreadState.Suspended) thread1.Resume();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (thread2.ThreadState == ThreadState.Unstarted) thread2.Start();
            else if (thread2.ThreadState == ThreadState.Suspended) thread2.Resume();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (thread3.ThreadState == ThreadState.Unstarted) thread3.Start();
            else if (thread3.ThreadState == ThreadState.Suspended) thread3.Resume();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (thread1.ThreadState == ThreadState.Unstarted) thread1.Start();
            else if (thread1.ThreadState == ThreadState.Suspended) thread1.Resume();

            if (thread2.ThreadState == ThreadState.Unstarted) thread2.Start();
            else if (thread2.ThreadState == ThreadState.Suspended) thread2.Resume();

            if (thread3.ThreadState == ThreadState.Unstarted) thread3.Start();
            else if (thread3.ThreadState == ThreadState.Suspended) thread3.Resume();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            thread1.Suspend();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            thread2.Suspend();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            thread3.Suspend();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            thread1.Suspend();
            thread2.Suspend();
            thread3.Suspend();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            thread1.Abort();
            thread2.Abort();
            thread3.Abort();
        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            thread3.Suspend();
        }
    }
}