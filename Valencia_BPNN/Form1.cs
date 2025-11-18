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

namespace Valencia_BPNN
{
    public partial class Form1 : Form
    {
        NeuralNet neuralNetwork;
        public Form1()
        {
            InitializeComponent();
        }

        private void createBPNN_btn_Click(object sender, EventArgs e)
        {
            neuralNetwork = new NeuralNet(4, 100, 1); 
        }

        private void train_btn_Click(object sender, EventArgs e)
      
        {
            for (int i = 0; i < 200; i++)
            {
                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 0.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 0.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 0.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 0.0);
                neuralNetwork.setDesiredOutput(0, 0.0);
                neuralNetwork.learn();

                neuralNetwork.setInputs(0, 1.0);
                neuralNetwork.setInputs(1, 1.0);
                neuralNetwork.setInputs(2, 1.0);
                neuralNetwork.setInputs(3, 1.0);
                neuralNetwork.setDesiredOutput(0, 1.0);
                neuralNetwork.learn();
            }
    }

        private void test_btn_Click(object sender, EventArgs e)
        {
            neuralNetwork.setInputs(0, Convert.ToDouble(input1.Text));
            neuralNetwork.setInputs(1, Convert.ToDouble(input2.Text));
            neuralNetwork.setInputs(2, Convert.ToDouble(input3.Text));
            neuralNetwork.setInputs(3, Convert.ToDouble(input4.Text));
            neuralNetwork.run();
            output.Text = neuralNetwork.getOuputData(0).ToString("N4");

        }
    }
}
