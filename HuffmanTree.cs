using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Security.Cryptography.Xml;

namespace huffman1
{
    internal class HuffmanTree
    {
        private List<Node> nodes = new List<Node>();  //nodes düğüm Listesi tanımlandı.
        public Node Root { get; set; }  //Ağaç yapısı tanımlandı.
        public Dictionary<char, int> Frequencies = new Dictionary<char, int>();  //Frenquencies sözlüğü tanımlandı.
        public string[] kodlar = new string[100];
        public int ii = 0;

        public void Build(string source)
        {
            // Frequencies: Metindeki her bir karakterin kaç defa tekrar ettiğini tespit ediyor.
            for (int i = 0; i < source.Length; i++)
            {
                if (!Frequencies.ContainsKey(source[i]))
                {
                    Frequencies.Add(source[i], 0);
                }
                Frequencies[source[i]]++;
            }

            // Her bir karakter tekrarı için birer düğüm (node) oluştur ve sembol olarak karakteri kodunu ve tekrar sayısını ata.
            ii = 0;
            foreach (KeyValuePair<char, int> symbol in Frequencies)
            {
                nodes.Add(new Node() { Symbol = symbol.Key, Frequency = symbol.Value });
                kodlar[ii] += symbol.Key.ToString() + "\t" + symbol.Value.ToString() + "\t";
                ii++;
            }
            // Not: Buradan sonra ağacı oluşturacak olan asıl mantık (while döngüsü) gelecek.
            
            while (nodes.Count > 1)
            {
                // Oluşan düğümü tekrar sayısına göre küçükten büyüğe sırala
                List<Node> orderedNodes = nodes.OrderBy(node => node.Frequency).ToList<Node>();

                if (orderedNodes.Count >= 2)
                {
                    // Sıralanmış düğümlerin sayısı iki veya ikiden fazla ise ilk iki düğümü al (işlem sonrası bu iki düğüm silinecek)
                    List<Node> taken = orderedNodes.Take(2).ToList<Node>();

                    // Frekansları birleştirerek bir ana düğüm oluşturur
                    Node parent = new Node()
                    {
                        Symbol = '*',
                        Frequency = taken[0].Frequency + taken[1].Frequency,
                        Left = taken[0],
                        Right = taken[1],
                    };

                    nodes.Remove(taken[0]);
                    nodes.Remove(taken[1]);
                    nodes.Add(parent);
                }
                this.Root = nodes.FirstOrDefault(); // Listedeki kritere uygun ilk elementi getirir.
            }
        }
        public BitArray Encode(string source)
        {
            int kk = 0, tt = 0; string kod = "";
            List<bool> encodedSource = new List<bool>();
            for (int i = 0; i < source.Length; i++)
            {
                List<bool> encodedSymbol = this.Root.Traverse(source[i], new List<bool>());
                encodedSource.AddRange(encodedSymbol);
                if (tt < ii)
                {
                    if (Char.ToString(source[i]) == kodlar[tt].Substring(0, 1))
                    {
                        kod = "";
                        for (kk = 0; kk < encodedSymbol.Count; kk++)
                        {
                            kod += Convert.ToInt32(encodedSymbol[kk]);
                        }
                        kodlar[tt] += kod + Environment.NewLine;
                        tt++;
                    }
                }
            }
            BitArray bits = new BitArray(encodedSource.ToArray());
            return bits;
        }
        public string Decode(BitArray bits)
        {
            Node current = this.Root;
            string decoded = "";

            foreach (bool bit in bits)
            {
                if (bit)
                {
                    if (current.Right != null)
                        current = current.Right;
                }
                else
                {
                    if (current.Left != null)
                        current = current.Left;
                }

                if (current != null && current.Left == null && current.Right == null)
                {
                    decoded += current.Symbol;
                    current = this.Root;
                }
            }
            return decoded;
        }
    }
}
