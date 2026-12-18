using System;

namespace MiniExcel
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MINI EXCEL  |  Komut rehberi");
            Console.WriteLine("Komut adlarını örnekteki gibi yazın. Başlangıç aralığı A1-E8.");
            Console.WriteLine();
            Console.WriteLine("HÜCRE VE TABLO");
            Console.WriteLine("  AssignValue(A1,string,Elma)    Metin yaz");
            Console.WriteLine("  AssignValue(B1,integer,3)      Tam sayı yaz");
            Console.WriteLine("  A1                             Hücrenin tam içeriğini göster");
            Console.WriteLine("  ClearCell(A1)                  Bir hücreyi temizle");
            Console.WriteLine("  ClearAll()                     Tüm tabloyu temizle");
            Console.WriteLine("  AddRow(2,up)                   Satır ekle (up / down)");
            Console.WriteLine("  AddColumn(B,right)             Sütun ekle (left / right)");
            Console.WriteLine();
            Console.WriteLine("KOPYALA VEYA TAŞI  |  Önce kaynak, sonra hedef");
            Console.WriteLine("  Kopyala   Copy(A1,B1)    CopyRow(1,2)    CopyColumn(A,B)");
            Console.WriteLine("  Taşı      X(A1,B1)       XRow(1,2)       XColumn(A,B)");
            Console.WriteLine();
            Console.WriteLine("İŞLEMLER  |  Önce giriş hücrelerini doldurun. Son adres sonuç hücresidir.");
            Console.WriteLine("  +(A1,B1,C1)    Topla veya birleştir (up / low). Üç girdi için +(A1,B1,C1,D1)");
            Console.WriteLine("  -(A1,B1,C1)    Çıkar, metin sil veya ASCII koduyla karakter sil (33-126)");
            Console.WriteLine("  *(A1,B1,C1)    Çarp veya metni tekrarla");
            Console.WriteLine("  /(A1,B1,C1)    Böl veya metnin bir kısmını al");
            Console.WriteLine("  #(A1,B1,C1)    Karakter kodlarını kaydır (-20 ile 30 arası)");
            Console.WriteLine();
            Console.WriteLine("  Exit           Programdan çık");
            Console.WriteLine();

            // 1) VERİ YAPISI VE BAŞLANGIÇ AYARLARI
            int maxsatır = 15;
            int maxsutun = 10;
            int satirsayisi = 8;
            int sutunsaisi = 5;

            string[,] exeltablosu = new string[maxsatır, maxsutun];
            string[,] hücretipi = new string[maxsatır, maxsutun];

            for (int i = 0; i < maxsatır; i++)
            {
                for (int j = 0; j < maxsutun; j++)
                {
                    exeltablosu[i, j] = "";
                    hücretipi[i, j] = "unassigned";
                }
            }

            // İlk açılışta boş 8x5 tabloyu ekrana yazdır
            Console.Write("    ");
            for (int j = 0; j < sutunsaisi; j++)
                Console.Write("      " + (char)('A' + j) + " ");
            Console.WriteLine();

            Console.Write("    ");
            for (int j = 0; j < sutunsaisi; j++)
                Console.Write("      - ");
            Console.WriteLine();

            for (int i = 0; i < satirsayisi; i++)
            {
                if (i + 1 < 10)
                    Console.Write(" " + (i + 1) + "| ");
                else
                    Console.Write((i + 1) + "| ");

                for (int j = 0; j < sutunsaisi; j++)
                {
                    string text = exeltablosu[i, j];
                    while (text.Length < 7)
                        text = " " + text;

                    Console.Write(text + "|");
                }
                Console.WriteLine();
            }

            // ANA KOMUT DÖNGÜSÜ
            while (true)
            {
                Console.Write(">> ");
                string kullanıcıgirdisi = Console.ReadLine();

                if (kullanıcıgirdisi == "")
                    continue;

                if (kullanıcıgirdisi == "Exit" || kullanıcıgirdisi == "exit")
                    break;

                // 2) PARANTEZSİZ KOMUTLAR (Hücre içeriğini tam gösterme, ör: E8)
                if (kullanıcıgirdisi.IndexOf('(') == -1)
                {
                    if (kullanıcıgirdisi.Length >= 2)
                    {
                        char colLetter = kullanıcıgirdisi[0];
                        if (colLetter >= 'a' && colLetter <= 'z')
                            colLetter = (char)(colLetter - 32);

                        int col = colLetter - 'A';
                        string rowText = kullanıcıgirdisi.Substring(1);

                        bool rakamkontrol = true;
                        for (int i = 0; i < rowText.Length; i++)
                        {
                            if (rowText[i] < '0' || rowText[i] > '9')
                            {
                                rakamkontrol = false;
                                break;
                            }
                        }

                        if (rakamkontrol)
                        {
                            int row = Convert.ToInt32(rowText) - 1;
                            if (row >= 0 && row < satirsayisi && col >= 0 && col < sutunsaisi)
                                Console.WriteLine(exeltablosu[row, col]);
                            else
                                Console.WriteLine("Illegal position assignment!");
                        }
                        else
                        {
                            Console.WriteLine("Illegal operation!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Illegal operation!");
                    }

                    continue;
                }

                // 3) PARANTEZLİ KOMUTLARI AYIRMA
                int openIndex = kullanıcıgirdisi.IndexOf('(');
                int closeIndex = kullanıcıgirdisi.LastIndexOf(')');

                if (closeIndex != kullanıcıgirdisi.Length - 1)
                {
                    Console.WriteLine("Illegal operation!");
                    continue;
                }

                string komutadı = kullanıcıgirdisi.Substring(0, openIndex);
                while (komutadı.Length > 0 && komutadı[komutadı.Length - 1] == ' ')
                    komutadı = komutadı.Substring(0, komutadı.Length - 1);

                string içmetin = kullanıcıgirdisi.Substring(openIndex + 1, closeIndex - openIndex - 1);
                string[] parameters = içmetin.Split(',');

                for (int i = 0; i < parameters.Length; i++)
                {
                    while (parameters[i].Length > 0 && parameters[i][0] == ' ')
                        parameters[i] = parameters[i].Substring(1);
                    while (parameters[i].Length > 0 && parameters[i][parameters[i].Length - 1] == ' ')
                        parameters[i] = parameters[i].Substring(0, parameters[i].Length - 1);
                }

                // KOMUTLAR
                if (komutadı == "AssignValue")
                {
                    if (parameters.Length != 3 || parameters[0].Length < 2)
                    {
                        Console.WriteLine("Illegal operation!");
                        continue;
                    }

                    char colLetter = parameters[0][0];
                    if (colLetter >= 'a' && colLetter <= 'z')
                        colLetter = (char)(colLetter - 32);

                    int col = colLetter - 'A';
                    string rowText = parameters[0].Substring(1);

                    bool rakamkontrol = true;
                    for (int i = 0; i < rowText.Length; i++)
                    {
                        if (rowText[i] < '0' || rowText[i] > '9')
                        {
                            rakamkontrol = false;
                            break;
                        }
                    }

                    if (!rakamkontrol)
                    {
                        Console.WriteLine("Illegal position assignment!");
                        continue;
                    }

                    int row = Convert.ToInt32(rowText) - 1;
                    if (row < 0 || row >= satirsayisi || col < 0 || col >= sutunsaisi)
                    {
                        Console.WriteLine("Illegal position assignment!");
                        continue;
                    }

                    string dataType = parameters[1];
                    string cellValue = parameters[2];

                    if (dataType == "integer")
                    {
                        bool isValid = true;
                        int start = (cellValue.Length > 0 && cellValue[0] == '-') ? 1 : 0;
                        if (cellValue.Length == 0 || (start == 1 && cellValue.Length == 1))
                            isValid = false;

                        for (int i = start; i < cellValue.Length; i++)
                        {
                            if (cellValue[i] < '0' || cellValue[i] > '9')
                            {
                                isValid = false;
                                break;
                            }
                        }

                        if (!isValid)
                        {
                            Console.WriteLine("Illegal operation! Invalid integer.");
                            continue;
                        }

                        exeltablosu[row, col] = cellValue;
                        hücretipi[row, col] = "integer";
                        Console.WriteLine("Operation is done!");
                    }
                    else if (dataType == "string")
                    {
                        exeltablosu[row, col] = cellValue;
                        hücretipi[row, col] = "string";
                        Console.WriteLine("Operation is done!");
                    }
                    else
                    {
                        Console.WriteLine("Illegal operation! Invalid data type.");
                        continue;
                    }
                }
                else if (komutadı == "ClearCell")
{
    if (parameters.Length != 1 || parameters[0].Length < 2)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    char colLetter = parameters[0][0];
    if (colLetter >= 'a' && colLetter <= 'z')
        colLetter = (char)(colLetter - 32);

    int col = colLetter - 'A';
    string rowText = parameters[0].Substring(1);

    bool rakamkontrol = true;
    for (int i = 0; i < rowText.Length; i++)
    {
        if (rowText[i] < '0' || rowText[i] > '9')
        {
            rakamkontrol = false;
            break;
        }
    }

    if (!rakamkontrol)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int row = Convert.ToInt32(rowText) - 1;
    if (row < 0 || row >= satirsayisi || col < 0 || col >= sutunsaisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    exeltablosu[row, col] = "";
    hücretipi[row, col] = "unassigned";
    Console.WriteLine("Operation is done!");
}
else if (komutadı == "ClearAll")
{
    if (içmetin != "")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    for (int i = 0; i < maxsatır; i++)
    {
        for (int j = 0; j < maxsutun; j++)
        {
            exeltablosu[i, j] = "";
            hücretipi[i, j] = "unassigned";
        }
    }

    Console.WriteLine("Operation is done!");
}
else if (komutadı == "AddRow")
{
    if (parameters.Length != 2)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    string rowText = parameters[0];
    string direction = parameters[1];

    bool rakamkontrol = true;
    for (int i = 0; i < rowText.Length; i++)
    {
        if (rowText[i] < '0' || rowText[i] > '9')
        {
            rakamkontrol = false;
            break;
        }
    }

    if (!rakamkontrol || rowText == "")
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int targetRow = Convert.ToInt32(rowText);

    if (targetRow < 1 || targetRow > maxsatır)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    if (direction != "up" && direction != "down")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    if (targetRow > satirsayisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (satirsayisi >= maxsatır)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    int insertIndex = (direction == "up") ? (targetRow - 1) : targetRow;

    // Alttaki satırları sondan başlayarak birer aşağı kaydır
    for (int i = satirsayisi; i > insertIndex; i--)
    {
        for (int j = 0; j < sutunsaisi; j++)
        {
            exeltablosu[i, j] = exeltablosu[i - 1, j];
            hücretipi[i, j] = hücretipi[i - 1, j];
        }
    }

    // Yeni açılan satırı temizle
    for (int j = 0; j < sutunsaisi; j++)
    {
        exeltablosu[insertIndex, j] = "";
        hücretipi[insertIndex, j] = "unassigned";
    }

    satirsayisi++;
    Console.WriteLine("Operation is done!");
}
else if (komutadı == "AddColumn")
{
    if (parameters.Length != 2 || parameters[0].Length != 1)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    char colLetter = parameters[0][0];
    if (colLetter >= 'a' && colLetter <= 'z')
        colLetter = (char)(colLetter - 32);

    int targetCol = colLetter - 'A';
    string direction = parameters[1];

    if (targetCol < 0 || targetCol >= maxsutun)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    if (direction != "left" && direction != "right")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    if (targetCol >= sutunsaisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (sutunsaisi >= maxsutun)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    int insertIndex = (direction == "left") ? targetCol : (targetCol + 1);

    // Sağdaki sütunları sondan başlayarak birer sağa kaydır
    for (int j = sutunsaisi; j > insertIndex; j--)
    {
        for (int i = 0; i < satirsayisi; i++)
        {
            exeltablosu[i, j] = exeltablosu[i, j - 1];
            hücretipi[i, j] = hücretipi[i, j - 1];
        }
    }

    // Yeni açılan sütunu temizle
    for (int i = 0; i < satirsayisi; i++)
    {
        exeltablosu[i, insertIndex] = "";
        hücretipi[i, insertIndex] = "unassigned";
    }

    sutunsaisi++;
    Console.WriteLine("Operation is done!");
}
else if (komutadı == "Copy")
{
    if (parameters.Length != 2 || parameters[0].Length < 2 || parameters[1].Length < 2)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    // 1. hücre (kaynak)
    char col1Letter = parameters[0][0];
    if (col1Letter >= 'a' && col1Letter <= 'z') col1Letter = (char)(col1Letter - 32);
    int c1 = col1Letter - 'A';
    string row1Text = parameters[0].Substring(1);

    // 2. hücre (hedef)
    char col2Letter = parameters[1][0];
    if (col2Letter >= 'a' && col2Letter <= 'z') col2Letter = (char)(col2Letter - 32);
    int c2 = col2Letter - 'A';
    string row2Text = parameters[1].Substring(1);

    bool valid1 = row1Text.Length > 0;
    for (int i = 0; i < row1Text.Length; i++)
        if (row1Text[i] < '0' || row1Text[i] > '9') valid1 = false;

    bool valid2 = row2Text.Length > 0;
    for (int i = 0; i < row2Text.Length; i++)
        if (row2Text[i] < '0' || row2Text[i] > '9') valid2 = false;

    if (!valid1 || !valid2)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int r1 = Convert.ToInt32(row1Text) - 1;
    int r2 = Convert.ToInt32(row2Text) - 1;

    if (r1 < 0 || r1 >= satirsayisi || c1 < 0 || c1 >= sutunsaisi ||
        r2 < 0 || r2 >= satirsayisi || c2 < 0 || c2 >= sutunsaisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    exeltablosu[r2, c2] = exeltablosu[r1, c1];
    hücretipi[r2, c2] = hücretipi[r1, c1];
    Console.WriteLine("Operation is done!");
}
else if (komutadı == "CopyColumn")
{
    if (parameters.Length != 2 || parameters[0].Length != 1 || parameters[1].Length != 1)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    char col1Letter = parameters[0][0];
    if (col1Letter >= 'a' && col1Letter <= 'z') col1Letter = (char)(col1Letter - 32);
    int c1 = col1Letter - 'A';

    char col2Letter = parameters[1][0];
    if (col2Letter >= 'a' && col2Letter <= 'z') col2Letter = (char)(col2Letter - 32);
    int c2 = col2Letter - 'A';

    if (c1 < 0 || c1 >= sutunsaisi || c2 < 0 || c2 >= sutunsaisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    for (int i = 0; i < satirsayisi; i++)
    {
        exeltablosu[i, c2] = exeltablosu[i, c1];
        hücretipi[i, c2] = hücretipi[i, c1];
    }

    Console.WriteLine("Operation is done!");
}
else if (komutadı == "CopyRow")
{
    if (parameters.Length != 2)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    bool valid1 = parameters[0].Length > 0;
    for (int i = 0; i < parameters[0].Length; i++)
        if (parameters[0][i] < '0' || parameters[0][i] > '9') valid1 = false;

    bool valid2 = parameters[1].Length > 0;
    for (int i = 0; i < parameters[1].Length; i++)
        if (parameters[1][i] < '0' || parameters[1][i] > '9') valid2 = false;

    if (!valid1 || !valid2)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int r1 = Convert.ToInt32(parameters[0]) - 1;
    int r2 = Convert.ToInt32(parameters[1]) - 1;

    if (r1 < 0 || r1 >= satirsayisi || r2 < 0 || r2 >= satirsayisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    for (int j = 0; j < sutunsaisi; j++)
    {
        exeltablosu[r2, j] = exeltablosu[r1, j];
        hücretipi[r2, j] = hücretipi[r1, j];
    }

    Console.WriteLine("Operation is done!");
}
else if (komutadı == "X")
{
    if (parameters.Length != 2 || parameters[0].Length < 2 || parameters[1].Length < 2)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    char col1Letter = parameters[0][0];
    if (col1Letter >= 'a' && col1Letter <= 'z') col1Letter = (char)(col1Letter - 32);
    int c1 = col1Letter - 'A';
    string row1Text = parameters[0].Substring(1);

    char col2Letter = parameters[1][0];
    if (col2Letter >= 'a' && col2Letter <= 'z') col2Letter = (char)(col2Letter - 32);
    int c2 = col2Letter - 'A';
    string row2Text = parameters[1].Substring(1);

    bool valid1 = row1Text.Length > 0;
    for (int i = 0; i < row1Text.Length; i++)
        if (row1Text[i] < '0' || row1Text[i] > '9') valid1 = false;

    bool valid2 = row2Text.Length > 0;
    for (int i = 0; i < row2Text.Length; i++)
        if (row2Text[i] < '0' || row2Text[i] > '9') valid2 = false;

    if (!valid1 || !valid2)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int r1 = Convert.ToInt32(row1Text) - 1;
    int r2 = Convert.ToInt32(row2Text) - 1;

    if (r1 < 0 || r1 >= satirsayisi || c1 < 0 || c1 >= sutunsaisi ||
        r2 < 0 || r2 >= satirsayisi || c2 < 0 || c2 >= sutunsaisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (r1 != r2 || c1 != c2)
    {
        exeltablosu[r2, c2] = exeltablosu[r1, c1];
        hücretipi[r2, c2] = hücretipi[r1, c1];
        exeltablosu[r1, c1] = "";
        hücretipi[r1, c1] = "unassigned";
    }

    Console.WriteLine("Operation is done!");
}
else if (komutadı == "XColumn")
{
    if (parameters.Length != 2 || parameters[0].Length != 1 || parameters[1].Length != 1)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    char col1Letter = parameters[0][0];
    if (col1Letter >= 'a' && col1Letter <= 'z') col1Letter = (char)(col1Letter - 32);
    int c1 = col1Letter - 'A';

    char col2Letter = parameters[1][0];
    if (col2Letter >= 'a' && col2Letter <= 'z') col2Letter = (char)(col2Letter - 32);
    int c2 = col2Letter - 'A';

    if (c1 < 0 || c1 >= sutunsaisi || c2 < 0 || c2 >= sutunsaisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (c1 != c2)
    {
        for (int i = 0; i < satirsayisi; i++)
        {
            exeltablosu[i, c2] = exeltablosu[i, c1];
            hücretipi[i, c2] = hücretipi[i, c1];
            exeltablosu[i, c1] = "";
            hücretipi[i, c1] = "unassigned";
        }
    }

    Console.WriteLine("Operation is done!");
}
else if (komutadı == "XRow")
{
    if (parameters.Length != 2)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    bool valid1 = parameters[0].Length > 0;
    for (int i = 0; i < parameters[0].Length; i++)
        if (parameters[0][i] < '0' || parameters[0][i] > '9') valid1 = false;

    bool valid2 = parameters[1].Length > 0;
    for (int i = 0; i < parameters[1].Length; i++)
        if (parameters[1][i] < '0' || parameters[1][i] > '9') valid2 = false;

    if (!valid1 || !valid2)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int r1 = Convert.ToInt32(parameters[0]) - 1;
    int r2 = Convert.ToInt32(parameters[1]) - 1;

    if (r1 < 0 || r1 >= satirsayisi || r2 < 0 || r2 >= satirsayisi)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (r1 != r2)
    {
        for (int j = 0; j < sutunsaisi; j++)
        {
            exeltablosu[r2, j] = exeltablosu[r1, j];
            hücretipi[r2, j] = hücretipi[r1, j];
            exeltablosu[r1, j] = "";
            hücretipi[r1, j] = "unassigned";
        }
    }

    Console.WriteLine("Operation is done!");
}
else if (komutadı == "*")
{
    if (parameters.Length != 3)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    int[] rows = new int[3];
    int[] cols = new int[3];
    bool allValid = true;

    for (int p = 0; p < 3; p++)
    {
        if (parameters[p].Length < 2)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        char colLetter = parameters[p][0];
        if (colLetter >= 'a' && colLetter <= 'z') colLetter = (char)(colLetter - 32);
        int col = colLetter - 'A';
        string rowText = parameters[p].Substring(1);

        bool rakamkontrol = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') rakamkontrol = false;

        if (!rakamkontrol)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= satirsayisi || col < 0 || col >= sutunsaisi)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = hücretipi[rows[0], cols[0]];
    string t2 = hücretipi[rows[1], cols[1]];

    if (t1 == "unassigned" || t2 == "unassigned")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    if (t1 == "string" && t2 == "string")
    {
        Console.WriteLine("Illegal operation!\nString - String operation is not allowed!");
        continue;
    }

    string resultVal = "";
    string resultType = "";

    if (t1 == "integer" && t2 == "integer")
    {
        int prod = Convert.ToInt32(exeltablosu[rows[0], cols[0]]) * Convert.ToInt32(exeltablosu[rows[1], cols[1]]);
        resultVal = prod.ToString();
        resultType = "integer";
    }
    else
    {
        string text = (t1 == "string") ? exeltablosu[rows[0], cols[0]] : exeltablosu[rows[1], cols[1]];
        int k = (t1 == "integer") ? Convert.ToInt32(exeltablosu[rows[0], cols[0]]) : Convert.ToInt32(exeltablosu[rows[1], cols[1]]);

        if (k < 0)
        {
            string reversed = "";
            for (int i = text.Length - 1; i >= 0; i--)
                reversed += text[i];
            text = reversed;
            k = -k;
        }

        for (int i = 0; i < k; i++)
            resultVal += text;

        resultType = "string";
    }

    exeltablosu[rows[2], cols[2]] = resultVal;
    hücretipi[rows[2], cols[2]] = resultType;

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ":" + exeltablosu[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ":" + exeltablosu[rows[1], cols[1]]);
    Console.WriteLine("Output:" + resultVal);
}
else if (komutadı == "+")
{
    if (parameters.Length < 3 || parameters.Length > 4)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    int count = parameters.Length;
    int inputCount = count - 1;
    int[] rows = new int[count];
    int[] cols = new int[count];
    bool allValid = true;

    for (int p = 0; p < count; p++)
    {
        if (parameters[p].Length < 2)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        char colLetter = parameters[p][0];
        if (colLetter >= 'a' && colLetter <= 'z') colLetter = (char)(colLetter - 32);
        int col = colLetter - 'A';
        string rowText = parameters[p].Substring(1);

        bool rakamkontrol = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') rakamkontrol = false;

        if (!rakamkontrol)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= satirsayisi || col < 0 || col >= sutunsaisi)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    bool hasString = false;
    bool hasUnassigned = false;
    for (int p = 0; p < inputCount; p++)
    {
        if (hücretipi[rows[p], cols[p]] == "unassigned")
            hasUnassigned = true;
        if (hücretipi[rows[p], cols[p]] == "string")
            hasString = true;
    }

    if (hasUnassigned)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    int outRow = rows[inputCount];
    int outCol = cols[inputCount];

    if (!hasString)
    {
        int sum = 0;
        for (int p = 0; p < inputCount; p++)
            sum += Convert.ToInt32(exeltablosu[rows[p], cols[p]]);

        exeltablosu[outRow, outCol] = sum.ToString();
        hücretipi[outRow, outCol] = "integer";

        Console.WriteLine("Operation is done!");
        for (int p = 0; p < inputCount; p++)
            Console.WriteLine(parameters[p] + ": " + exeltablosu[rows[p], cols[p]]);
        Console.WriteLine("Output: " + sum);
    }
    else
    {
        Console.WriteLine("Concatenation operation will be applied!");
        Console.Write("Please select letter case: ");
        string letterCase = Console.ReadLine();

        string combined = "";
        for (int p = 0; p < inputCount; p++)
        {
            if (p > 0 && hücretipi[rows[p], cols[p]] == "string" && hücretipi[rows[p - 1], cols[p - 1]] == "string")
                combined += " ";
            combined += exeltablosu[rows[p], cols[p]];
        }

        if (letterCase == "low")
            combined = combined.ToLower();
        else
            combined = combined.ToUpper();

        exeltablosu[outRow, outCol] = combined;
        hücretipi[outRow, outCol] = "string";

        Console.WriteLine("Operation is done!");
        for (int p = 0; p < inputCount; p++)
            Console.WriteLine(parameters[p] + ": " + exeltablosu[rows[p], cols[p]]);
        Console.WriteLine("Output: " + combined);
    }
}
else if (komutadı == "/")
{
    if (parameters.Length != 3)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    int[] rows = new int[3];
    int[] cols = new int[3];
    bool allValid = true;

    for (int p = 0; p < 3; p++)
    {
        if (parameters[p].Length < 2)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        char colLetter = parameters[p][0];
        if (colLetter >= 'a' && colLetter <= 'z') colLetter = (char)(colLetter - 32);
        int col = colLetter - 'A';
        string rowText = parameters[p].Substring(1);

        bool rakamkontrol = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') rakamkontrol = false;

        if (!rakamkontrol)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= satirsayisi || col < 0 || col >= sutunsaisi)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = hücretipi[rows[0], cols[0]];
    string t2 = hücretipi[rows[1], cols[1]];

    if (t1 == "unassigned" || t2 == "unassigned")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    if (t1 == "string" && t2 == "string")
    {
        Console.WriteLine("Illegal operation!\nString - String operation is not allowed!");
        continue;
    }

    string resultVal = "";
    string resultType = "";

    if (t1 == "integer" && t2 == "integer")
    {
        int n1 = Convert.ToInt32(exeltablosu[rows[0], cols[0]]);
        int n2 = Convert.ToInt32(exeltablosu[rows[1], cols[1]]);
        if (n2 == 0)
        {
            Console.WriteLine("Illegal operation! Division by zero.");
            continue;
        }
        resultVal = (n1 / n2).ToString();
        resultType = "integer";
    }
    else
    {
        string text = (t1 == "string") ? exeltablosu[rows[0], cols[0]] : exeltablosu[rows[1], cols[1]];
        int n = (t1 == "integer") ? Convert.ToInt32(exeltablosu[rows[0], cols[0]]) : Convert.ToInt32(exeltablosu[rows[1], cols[1]]);

        if (n == 0)
        {
            Console.WriteLine("Illegal operation! Division by zero.");
            continue;
        }

        int absN = (n < 0) ? -n : n;
        int k = text.Length / absN;

        if (n > 0)
        {
            resultVal = text.Substring(0, k);
        }
        else
        {
            string reversed = "";
            for (int i = text.Length - 1; i >= 0; i--)
                reversed += text[i];
            resultVal = reversed.Substring(0, k);
        }

        resultType = "string";
    }

    exeltablosu[rows[2], cols[2]] = resultVal;
    hücretipi[rows[2], cols[2]] = resultType;

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ":" + exeltablosu[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ":" + exeltablosu[rows[1], cols[1]]);
    Console.WriteLine("Output:" + resultVal);
}
else if (komutadı == "-")
{
    if (parameters.Length != 3)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    int[] rows = new int[3];
    int[] cols = new int[3];
    bool allValid = true;

    for (int p = 0; p < 3; p++)
    {
        if (parameters[p].Length < 2)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        char colLetter = parameters[p][0];
        if (colLetter >= 'a' && colLetter <= 'z') colLetter = (char)(colLetter - 32);
        int col = colLetter - 'A';
        string rowText = parameters[p].Substring(1);

        bool rakamkontrol = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') rakamkontrol = false;

        if (!rakamkontrol)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= satirsayisi || col < 0 || col >= sutunsaisi)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = hücretipi[rows[0], cols[0]];
    string t2 = hücretipi[rows[1], cols[1]];

    if (t1 == "unassigned" || t2 == "unassigned")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    string resultVal = "";
    string resultType = "";

    if (t1 == "integer" && t2 == "integer")
    {
        int diff = Convert.ToInt32(exeltablosu[rows[0], cols[0]]) - Convert.ToInt32(exeltablosu[rows[1], cols[1]]);
        resultVal = diff.ToString();
        resultType = "integer";
    }
    else if (t1 == "string" && t2 == "string")
    {
        string s1 = exeltablosu[rows[0], cols[0]];
        string s2 = exeltablosu[rows[1], cols[1]];
        string longer = (s1.Length >= s2.Length) ? s1 : s2;
        string shorter = (s1.Length >= s2.Length) ? s2 : s1;

        resultVal = (shorter == "") ? longer : longer.Replace(shorter, "");
        resultType = "string";
    }
    else
    {
        string text = (t1 == "string") ? exeltablosu[rows[0], cols[0]] : exeltablosu[rows[1], cols[1]];
        int asciiCode = (t1 == "integer") ? Convert.ToInt32(exeltablosu[rows[0], cols[0]]) : Convert.ToInt32(exeltablosu[rows[1], cols[1]]);

        if (asciiCode < 33 || asciiCode > 126)
        {
            Console.WriteLine("Illegal operation!\nThe integer parameter should be in [33, 126]");
            continue;
        }

        char ch = (char)asciiCode;
        resultVal = text.Replace(ch.ToString(), "");
        resultType = "string";
    }

    exeltablosu[rows[2], cols[2]] = resultVal;
    hücretipi[rows[2], cols[2]] = resultType;

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ":" + exeltablosu[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ":" + exeltablosu[rows[1], cols[1]]);
    Console.WriteLine("Output:" + resultVal);
}
else if (komutadı == "#")
{
    if (parameters.Length != 3)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    int[] rows = new int[3];
    int[] cols = new int[3];
    bool allValid = true;

    for (int p = 0; p < 3; p++)
    {
        if (parameters[p].Length < 2)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        char colLetter = parameters[p][0];
        if (colLetter >= 'a' && colLetter <= 'z') colLetter = (char)(colLetter - 32);
        int col = colLetter - 'A';
        string rowText = parameters[p].Substring(1);

        bool rakamkontrol = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') rakamkontrol = false;

        if (!rakamkontrol)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= satirsayisi || col < 0 || col >= sutunsaisi)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = hücretipi[rows[0], cols[0]];
    string t2 = hücretipi[rows[1], cols[1]];

    if (t1 == "unassigned" || t2 == "unassigned")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    if (t1 == "string" && t2 == "string")
    {
        Console.WriteLine("Illegal operation!\nString - String operation is not allowed!");
        continue;
    }

    if (t1 == "integer" && t2 == "integer")
    {
        Console.WriteLine("Illegal operation!\nInteger - Integer operation is not allowed!");
        continue;
    }

    string text = (t1 == "string") ? exeltablosu[rows[0], cols[0]] : exeltablosu[rows[1], cols[1]];
    int shift = (t1 == "integer") ? Convert.ToInt32(exeltablosu[rows[0], cols[0]]) : Convert.ToInt32(exeltablosu[rows[1], cols[1]]);

    if (shift < -20 || shift > 30)
    {
        Console.WriteLine("Illegal operation!\nThe integer parameter should be in [-20, 30]");
        continue;
    }

    string encrypted = "";
    for (int i = 0; i < text.Length; i++)
        encrypted += (char)(text[i] + shift);

    exeltablosu[rows[2], cols[2]] = encrypted;
    hücretipi[rows[2], cols[2]] = "string";

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ": " + exeltablosu[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ": " + exeltablosu[rows[1], cols[1]]);
    Console.WriteLine("Encrypted value: " + encrypted);
}




                else
                {
                    Console.WriteLine("Bilinmeyen komut: " + komutadı);
                    continue;
                }

                // HER İŞLEMDEN SONRA GÜNCEL TABLOYU YAZDIR
                Console.Write("    ");
                for (int j = 0; j < sutunsaisi; j++)
                    Console.Write("      " + (char)('A' + j) + " ");
                Console.WriteLine();

                Console.Write("    ");
                for (int j = 0; j < sutunsaisi; j++)
                    Console.Write("      - ");
                Console.WriteLine();

                for (int i = 0; i < satirsayisi; i++)
                {
                    if (i + 1 < 10)
                        Console.Write(" " + (i + 1) + "| ");
                    else
                        Console.Write((i + 1) + "| ");

                    for (int j = 0; j < sutunsaisi; j++)
                    {
                        string text = exeltablosu[i, j];
                        if (text.Length > 5)
                            text = text.Substring(0, 5) + "_";

                        while (text.Length < 7)
                            text = " " + text;

                        Console.Write(text + "|");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}
