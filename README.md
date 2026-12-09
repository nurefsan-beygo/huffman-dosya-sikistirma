# Huffman Metodu ile Dosya Sıkıştırma ve Ayıklama

Bu proje, **C#** ve **Windows Forms** kullanılarak geliştirilmiş; `.txt` dosyalarındaki metinleri karakter frekanslarına göre analiz eden, **Huffman Ağacı** algoritması ile ikili (binary) ve ASCII formatında sıkıştıran ve sıkıştırılmış veriyi tekrar orijinal haline ayıklayan bir masaüstü uygulamasıdır.

## Özellikler
* **Dosya Analizi:** Seçilen `.txt` dosyasının içeriğini okuma ve bayt (Byte) boyutunu hesaplama
* **Frekans ve Kod Tablosu:** Metindeki her karakterin kullanım sıklığını ve üretilen bit karşılığını listeleme
* **İkili (Binary) ve ASCII Sıkıştırma:** Huffman ağacı üzerinden hem `0-1` bit dizisi hem de sıkıştırılmış ASCII karakter çıktısı üretme
* **Veri Ayıklama (Decompression):** Sıkıştırılmış kodu çözerek orijinal metni kayıpsız geri döndürme

## Kullanılan Teknolojiler
* **Programlama Dili:** C# (.NET 8.0)
* **Arayüz:** Windows Forms (WinForms)
* **Geliştirme Ortamı:** Visual Studio

## Uygulama Görünümü
<img width="992" height="657" alt="Huffman dosya sıkıştırma form ekranı" src="https://github.com/user-attachments/assets/72d266de-5059-4974-a945-99ee54957af2" />

### 1. Sıkıştırma ve Frekans Analizi
<img width="965" height="627" alt="Sıkıştıma işlemi" src="https://github.com/user-attachments/assets/07cd6e06-2380-42ec-a8dc-e4f3534cf6d3" />

### 2. Ayıklama (Orijinal Metne Dönüştürme)
<img width="950" height="637" alt="Ayıklama işlemi" src="https://github.com/user-attachments/assets/6de58ceb-9c11-46be-b4dc-4c3d498ae8ba" />

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza indirin (`Code` > `Download ZIP`).
2. Klasör içerisindeki `huffman1.sln` dosyasını **Visual Studio** ile açın.
3. Üst menüden **Start** (veya `F5`) tuşuna basarak uygulamayı çalıştırın.
