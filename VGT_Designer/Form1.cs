using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;

namespace VGT_Designer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static void CopyStream(System.IO.Stream source, System.IO.Stream destination)
        {
            // Check for null streams (optional but good practice)
            if (source == null)
                throw new System.ArgumentNullException("source");
            if (destination == null)
                throw new System.ArgumentNullException("destination");

            // Use a reasonable buffer size (e.g., 8KB) for efficient copying
            byte[] buffer = new byte[8192];
            int bytesRead;

            // Read from the source stream until no more data is available
            while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                // Write the read bytes to the destination stream
                destination.Write(buffer, 0, bytesRead);
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Namco Video Gamecube Texture (*.vgt)|*.vgt|All files(*.*)| *.*";
            openFileDialog.FilterIndex = 1;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamReader reader = new StreamReader(openFileDialog.OpenFile()))
                    {
                        Stream stream = reader.BaseStream;
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            // Ensure the stream is at the beginning if it has been read from
                            if (stream.CanSeek && stream.Position > 0)
                            {
                                stream.Seek(0, SeekOrigin.Begin);
                            }

                            // Return the byte array
                        }
                        string fileContent = reader.ReadToEnd();
                        MessageBox.Show($"File content length: {fileContent.Length}", "File Content", MessageBoxButtons.OK);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
                }
            }
        }
    }
}
