using System.Collections;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace huffman1
{
    public partial class Form1 : Form
    {
        Boolean bCevir = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog open_dialog = new OpenFileDialog();
            open_dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            if (open_dialog.ShowDialog() == DialogResult.OK)
            {
                string Dosya = open_dialog.FileName;
                rtbDosyaIcerik.LoadFile(Dosya, RichTextBoxStreamType.PlainText);
                cboDTuru.SelectedIndex = 0;
                FileInfo fi = new FileInfo(@Dosya);
                txtDosya.Text = @Dosya;
                txtBoyut.Text = fi.Length.ToString() + " Byte";
            }
        }
        static string StringToBinary(string input)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            StringBuilder binary = new StringBuilder();
            int i = 0;
            foreach (byte b in bytes)
            {
                if (i % 8 == 0)
                {
                    binary.Append(" " + Convert.ToString(b, 2).PadLeft(8, '0'));
                }
                else
                {
                    binary.Append(Convert.ToString(b, 2).PadLeft(8, '0'));
                }
            }
            return binary.ToString().Trim();

        }
        public static string BinaryToString(string data)
        {
            data = data.Replace(" ", "");

            List<Byte> byteList = new List<Byte>();

            for (int i = 0; i < data.Length; i += 8)
            {
                if (data.Substring(i, 8) != " ")
                {
                    byteList.Add(Convert.ToByte(data.Substring(i, 8), 2));
                }
            }
            return Encoding.UTF8.GetString(byteList.ToArray());
        }

        private void cboDTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bCevir)
            {
                if (cboDTuru.SelectedIndex == 0)
                {
                    rtbDosyaIcerik.Text = BinaryToString(rtbDosyaIcerik.Text);
                }
                else
                {
                    rtbDosyaIcerik.Text = StringToBinary(rtbDosyaIcerik.Text);
                }
            }
            else
            {
                bCevir = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HuffmanTree huffmanTree = new HuffmanTree();
            huffmanTree.Build(rtbDosyaIcerik.Text);
            BitArray encoded = huffmanTree.Encode(rtbDosyaIcerik.Text);
            string sBit = ""; string sKodlar = "";
            int jj = 0;
            sBit = "";
            foreach (bool bit in encoded)
            {
                sBit += (bit ? 1 : 0) + "";
              
            }
            sKodlar = "";
            for (int  i = 0;  i < huffmanTree.ii; i++)
            {
                sKodlar += huffmanTree.kodlar[i] + Environment.NewLine;
            }
            rtbKodlar.Text = sKodlar;
            rtbDosyaSikistir.Text = sBit;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            HuffmanTree huffmanTree = new HuffmanTree();
            huffmanTree.Build(rtbDosyaIcerik.Text);
            BitArray encoded = huffmanTree.Encode(rtbDosyaIcerik.Text);
            string decoded = huffmanTree.Decode(encoded);
            rtbAyikla.Text = decoded;
        }

        private void rtbDosyaSikistir_TextChanged(object sender, EventArgs e)
        {
            rtbBinary.Text = BinaryToAscii(rtbDosyaSikistir.Text);
        }
        private string BinaryToAscii(string binaryString)
        {
            StringBuilder result = new StringBuilder();
            int knt0 = 0;
            knt0 = binaryString.Length;
            string binaryByte = "";
            for (int i = 0; i < binaryString.Length; i += 8)
            {
                if (knt0 - i >= 8)
                {
                    binaryByte = binaryString.Substring(i, 8);
                }
                else
                {
                    binaryByte = String.Format("{0:00000000}", binaryString.Substring(i, knt0 - i));
                }
                byte asciiByte = Convert.ToByte(binaryByte, 2);
                result.Append((char)asciiByte);
            }
            return result.ToString();
        }
    }
}
