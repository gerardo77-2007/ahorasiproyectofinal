using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ahorasiproyectofinal
{
    public partial class Form1 : Form
    {
        bool modoManual = false;
        SerialPort serialPort1= new SerialPort();

        public Form1()
        {
            InitializeComponent();
            picEstado.BackColor = System.Drawing.Color.Red; // Motor apagado
            btnMotorOn.Enabled = false;
            btnMotorOff.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Detectar automáticamente el primer puerto COM disponible
                string[] puertos = SerialPort.GetPortNames();
                if (puertos.Length == 0)
                {
                    MessageBox.Show("No se detectó ningún puerto COM.");
                    return;
                }

                serialPort1.PortName = puertos[0];
                serialPort1.BaudRate = 9600;
                serialPort1.DataReceived += SerialPort1_DataReceived;
                serialPort1.Open();

                MessageBox.Show("Conectado a Arduino en " + serialPort1.PortName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }
        private void SerialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = serialPort1.ReadLine().Trim();

            this.Invoke(new Action(() =>
            {
                if (data == "MOTOR_ON")
                    picEstado.BackColor = System.Drawing.Color.Lime;
                else if (data == "MOTOR_OFF")
                    picEstado.BackColor = System.Drawing.Color.Red;
            }));
        }

        private void btnMotorOn_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen && modoManual)
            {
                serialPort1.WriteLine("1");
                picEstado.BackColor = System.Drawing.Color.Lime;
            }
        }

        private void btnMotorOff_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen && modoManual)
            {
                serialPort1.WriteLine("0");
                picEstado.BackColor = System.Drawing.Color.Red;
            }
        }

        private void btnAutomatico_Click(object sender, EventArgs e)
        {
            modoManual = false;
            btnMotorOn.Enabled = false;
            btnMotorOff.Enabled = false;
            timer1.Start();

            if (serialPort1.IsOpen)
                serialPort1.WriteLine("A");

            MessageBox.Show("Modo automático activado.");
        }

        private void btnManual_Click(object sender, EventArgs e)
        {
            modoManual = true;
            btnMotorOn.Enabled = true;
            btnMotorOff.Enabled = true;
            timer1.Stop();

            if (serialPort1.IsOpen)
                serialPort1.WriteLine("M");

            MessageBox.Show("Modo manual activado.");
        }
    }
}
