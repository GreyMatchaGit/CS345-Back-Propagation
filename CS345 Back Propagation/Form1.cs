using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Backprop;

namespace CS345_Back_Propagation
{
    public partial class Form1 : Form
    {
        NeuralNet neuralNet;
        int epochCount = 0;
        int epochIncrement = 1;
        int hiddenNeuronCount = 100;
        public Form1()
        {
            InitializeComponent();
            neuralNet = null;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            neuralNet = new NeuralNet(4, hiddenNeuronCount, 1);
            epochCount = 0;
            oNeuron.Text = "";
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            tbEpochCount.Text = epochCount.ToString();
            tbEpoch.Text = epochIncrement.ToString();
            status.Text = "Neural Network Created";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < epochIncrement; i++)
            {
                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 0.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 0.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 0.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 0.0);
                neuralNet.setDesiredOutput(0, 0.0);
                neuralNet.learn();

                neuralNet.setInputs(0, 1.0);
                neuralNet.setInputs(1, 1.0);
                neuralNet.setInputs(2, 1.0);
                neuralNet.setInputs(3, 1.0);
                neuralNet.setDesiredOutput(0, 1.0);
                neuralNet.learn();
            }

            epochCount += epochIncrement;
            tbEpochCount.Text = epochCount.ToString();
            status.Text = "Training Complete";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            neuralNet.setInputs(0, Convert.ToDouble(iNeuron1.Text));
            neuralNet.setInputs(1, Convert.ToDouble(iNeuron2.Text));
            neuralNet.setInputs(2, Convert.ToDouble(iNeuron3.Text));
            neuralNet.setInputs(3, Convert.ToDouble(iNeuron4.Text));
            neuralNet.run();
            oNeuron.Text=""+neuralNet.getOuputData(0);
            status.Text = "Output Computed";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tbEpoch_TextChanged(object sender, EventArgs e)
        {
            if (tbEpoch.Text.Length == 0)
            {
                return;
            }

            if (!Char.IsDigit(tbEpoch.Text[tbEpoch.Text.Length - 1]))
            {
                tbEpoch.Text = tbEpoch.Text.Remove(tbEpoch.Text.Length - 1);
            }

            if (!Char.IsDigit(tbEpoch.Text[0]))
            {
                tbEpoch.Text = tbEpoch.Text.Remove(0, 1);
            }

            epochIncrement = Convert.ToInt32(tbEpoch.Text);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (tbEpoch.Text.Length == 0)
            {
                return;
            }

            if (!Char.IsDigit(tbEpoch.Text[tbEpoch.Text.Length - 1]))
            {
                tbEpoch.Text = tbEpoch.Text.Remove(tbEpoch.Text.Length - 1);
            }

            if (!Char.IsDigit(tbEpoch.Text[0]))
            {
                tbEpoch.Text = tbEpoch.Text.Remove(0, 1);
            }

            hiddenNeuronCount = Convert.ToInt32(tbEpoch.Text);
        }

        private void verifyNN()
        {
            int[,] inputs = new int[,]
            {
                {0,0,0,0},
                {0,0,0,1},
                {0,0,1,0},
                {0,0,1,1},
                {0,1,0,0},
                {0,1,0,1},
                {0,1,1,0},
                {0,1,1,1},
                {1,0,0,0},
                {1,0,0,1},
                {1,0,1,0},
                {1,0,1,1},
                {1,1,0,0},
                {1,1,0,1},
                {1,1,1,0},
                {1,1,1,1}
            };

            int[] expected =
            {
                0,0,0,0,
                0,0,0,0,
                0,0,0,0,
                0,0,0,1
            };

            for (int i = 0; i < 16; i++)
            {
                neuralNet.setInputs(0, inputs[i, 0]);
                neuralNet.setInputs(1, inputs[i, 1]);
                neuralNet.setInputs(2, inputs[i, 2]);
                neuralNet.setInputs(3, inputs[i, 3]);
                neuralNet.run();

                double output = neuralNet.getOuputData(0);
                int rounded = (output >= 0.5) ? 1 : 0;

                if (rounded != expected[i])
                {
                    status.Text = "Failed";
                    return;
                }
            }

            status.Text = "Passed";
        }


        private void button4_Click(object sender, EventArgs e)
        {
            status.Text = "Verifying...";
            verifyNN();
        }
    }
}
