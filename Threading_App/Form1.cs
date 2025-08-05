using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace Threading_App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        public void btnCount_Click(object sender, EventArgs e)
        {
            Thread countingThread = new Thread(CountThread);
            countingThread.Start();     

        }

        public void CountThread()
        {

            for (int i = 0; i <= 10; i++)
            {
                this.Invoke(new MethodInvoker(delegate 
                {
                    lblCount.Text = i.ToString();
                }));
         

                Thread.Sleep(500);
            }

        }
        private void btnAlphabet_Click(object sender, EventArgs e)
        {
            Thread thread2 = new Thread(Alphabet);
            thread2.Start();
            

        }
        
        public void Alphabet()
        {
            char[] alphabet = { 'A', 'B', 'C', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
            foreach (var item in alphabet)
            {
                this.Invoke(new MethodInvoker(delegate () 
                {
                    lblAlphabet.Text = item.ToString();
                }));

               
                Thread.Sleep(500);
            }


        }

        private void btnCount2_Click(object sender, EventArgs e)
        {
            Thread counting2Thread = new Thread(Count2);

            counting2Thread.Start();
        }

        public void Count2() 
        {
            for (int i = 0; i < 10; i++)
            {
                this.Invoke(new MethodInvoker(delegate { lblCount2.Text = i.ToString(); }));
                Thread.Sleep(500);
            }
            
        }
    }
}
