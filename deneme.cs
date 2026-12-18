using System;

namespace MiniExcel
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1) VERİ YAPISI VE BAŞLANGIÇ AYARLARI
            int maxsutun = 15;
            int maxCol = 10;
            int rowCount = 8;
            int colCount = 5;

            string[,] excelTable = new string[maxsutun, maxCol];
            string[,] cellTypes = new string[maxsutun, maxCol];

            for (int i = 0; i < maxsutun; i++)
            {
                for (int j = 0; j < maxCol; j++)
                {
                    excelTable[i, j] = "";
                    cellTypes[i, j] = "unassigned";
                }
            }

            // İlk açılışta boş 8x5 tabloyu ekrana yazdır
            Console.Write("    ");
            for (int j = 0; j < colCount; j++)
                Console.Write("      " + (char)('A' + j) + " ");
            Console.WriteLine();

            Console.Write("    ");
            for (int j = 0; j < colCount; j++)
                Console.Write("      - ");
            Console.WriteLine();

            for (int i = 0; i < rowCount; i++)
            {
                if (i + 1 < 10)
                    Console.Write(" " + (i + 1) + "| ");
                else
                    Console.Write((i + 1) + "| ");

                for (int j = 0; j < colCount; j++)
                {
                    string text = excelTable[i, j];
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
                string userInput = Console.ReadLine();

                if (userInput == "")
                    continue;

                if (userInput == "Exit" || userInput == "exit")
                    break;

                // 2) PARANTEZSİZ KOMUTLAR (Hücre içeriğini tam gösterme, ör: E8)
                if (userInput.IndexOf('(') == -1)
                {
                    if (userInput.Length >= 2)
                    {
                        char colLetter = userInput[0];
                        if (colLetter >= 'a' && colLetter <= 'z')
                            colLetter = (char)(colLetter - 32);

                        int col = colLetter - 'A';
                        string rowText = userInput.Substring(1);

                        bool isDigit = true;
                        for (int i = 0; i < rowText.Length; i++)
                        {
                            if (rowText[i] < '0' || rowText[i] > '9')
                            {
                                isDigit = false;
                                break;
                            }
                        }

                        if (isDigit)
                        {
                            int row = Convert.ToInt32(rowText) - 1;
                            if (row >= 0 && row < rowCount && col >= 0 && col < colCount)
                                Console.WriteLine(excelTable[row, col]);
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
                int openIndex = userInput.IndexOf('(');
                int closeIndex = userInput.LastIndexOf(')');

                if (closeIndex != userInput.Length - 1)
                {
                    Console.WriteLine("Illegal operation!");
                    continue;
                }

                string commandName = userInput.Substring(0, openIndex);
                while (commandName.Length > 0 && commandName[commandName.Length - 1] == ' ')
                    commandName = commandName.Substring(0, commandName.Length - 1);

                string insideText = userInput.Substring(openIndex + 1, closeIndex - openIndex - 1);
                string[] parameters = insideText.Split(',');

                for (int i = 0; i < parameters.Length; i++)
                {
                    while (parameters[i].Length > 0 && parameters[i][0] == ' ')
                        parameters[i] = parameters[i].Substring(1);
                    while (parameters[i].Length > 0 && parameters[i][parameters[i].Length - 1] == ' ')
                        parameters[i] = parameters[i].Substring(0, parameters[i].Length - 1);
                }

                // KOMUTLAR
                if (commandName == "AssignValue")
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

                    bool isDigit = true;
                    for (int i = 0; i < rowText.Length; i++)
                    {
                        if (rowText[i] < '0' || rowText[i] > '9')
                        {
                            isDigit = false;
                            break;
                        }
                    }

                    if (!isDigit)
                    {
                        Console.WriteLine("Illegal position assignment!");
                        continue;
                    }

                    int row = Convert.ToInt32(rowText) - 1;
                    if (row < 0 || row >= rowCount || col < 0 || col >= colCount)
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

                        excelTable[row, col] = cellValue;
                        cellTypes[row, col] = "integer";
                        Console.WriteLine("Operation is done!");
                    }
                    else if (dataType == "string")
                    {
                        excelTable[row, col] = cellValue;
                        cellTypes[row, col] = "string";
                        Console.WriteLine("Operation is done!");
                    }
                    else
                    {
                        Console.WriteLine("Illegal operation! Invalid data type.");
                        continue;
                    }
                }
                else if (commandName == "ClearCell")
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

    bool isDigit = true;
    for (int i = 0; i < rowText.Length; i++)
    {
        if (rowText[i] < '0' || rowText[i] > '9')
        {
            isDigit = false;
            break;
        }
    }

    if (!isDigit)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int row = Convert.ToInt32(rowText) - 1;
    if (row < 0 || row >= rowCount || col < 0 || col >= colCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    excelTable[row, col] = "";
    cellTypes[row, col] = "unassigned";
    Console.WriteLine("Operation is done!");
}
else if (commandName == "ClearAll")
{
    if (insideText != "")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    for (int i = 0; i < maxsutun; i++)
    {
        for (int j = 0; j < maxCol; j++)
        {
            excelTable[i, j] = "";
            cellTypes[i, j] = "unassigned";
        }
    }

    Console.WriteLine("Operation is done!");
}
else if (commandName == "AddRow")
{
    if (parameters.Length != 2)
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    string rowText = parameters[0];
    string direction = parameters[1];

    bool isDigit = true;
    for (int i = 0; i < rowText.Length; i++)
    {
        if (rowText[i] < '0' || rowText[i] > '9')
        {
            isDigit = false;
            break;
        }
    }

    if (!isDigit || rowText == "")
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    int targetRow = Convert.ToInt32(rowText);

    if (targetRow < 1 || targetRow > maxsutun)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    if (direction != "up" && direction != "down")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    if (targetRow > rowCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (rowCount >= maxsutun)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    int insertIndex = (direction == "up") ? (targetRow - 1) : targetRow;

    // Alttaki satırları sondan başlayarak birer aşağı kaydır
    for (int i = rowCount; i > insertIndex; i--)
    {
        for (int j = 0; j < colCount; j++)
        {
            excelTable[i, j] = excelTable[i - 1, j];
            cellTypes[i, j] = cellTypes[i - 1, j];
        }
    }

    // Yeni açılan satırı temizle
    for (int j = 0; j < colCount; j++)
    {
        excelTable[insertIndex, j] = "";
        cellTypes[insertIndex, j] = "unassigned";
    }

    rowCount++;
    Console.WriteLine("Operation is done!");
}
else if (commandName == "AddColumn")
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

    if (targetCol < 0 || targetCol >= maxCol)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    if (direction != "left" && direction != "right")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    if (targetCol >= colCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (colCount >= maxCol)
    {
        Console.WriteLine("Out of bounds exception!");
        continue;
    }

    int insertIndex = (direction == "left") ? targetCol : (targetCol + 1);

    // Sağdaki sütunları sondan başlayarak birer sağa kaydır
    for (int j = colCount; j > insertIndex; j--)
    {
        for (int i = 0; i < rowCount; i++)
        {
            excelTable[i, j] = excelTable[i, j - 1];
            cellTypes[i, j] = cellTypes[i, j - 1];
        }
    }

    // Yeni açılan sütunu temizle
    for (int i = 0; i < rowCount; i++)
    {
        excelTable[i, insertIndex] = "";
        cellTypes[i, insertIndex] = "unassigned";
    }

    colCount++;
    Console.WriteLine("Operation is done!");
}
else if (commandName == "Copy")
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

    if (r1 < 0 || r1 >= rowCount || c1 < 0 || c1 >= colCount ||
        r2 < 0 || r2 >= rowCount || c2 < 0 || c2 >= colCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    excelTable[r2, c2] = excelTable[r1, c1];
    cellTypes[r2, c2] = cellTypes[r1, c1];
    Console.WriteLine("Operation is done!");
}
else if (commandName == "CopyColumn")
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

    if (c1 < 0 || c1 >= colCount || c2 < 0 || c2 >= colCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    for (int i = 0; i < rowCount; i++)
    {
        excelTable[i, c2] = excelTable[i, c1];
        cellTypes[i, c2] = cellTypes[i, c1];
    }

    Console.WriteLine("Operation is done!");
}
else if (commandName == "CopyRow")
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

    if (r1 < 0 || r1 >= rowCount || r2 < 0 || r2 >= rowCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    for (int j = 0; j < colCount; j++)
    {
        excelTable[r2, j] = excelTable[r1, j];
        cellTypes[r2, j] = cellTypes[r1, j];
    }

    Console.WriteLine("Operation is done!");
}
else if (commandName == "X")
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

    if (r1 < 0 || r1 >= rowCount || c1 < 0 || c1 >= colCount ||
        r2 < 0 || r2 >= rowCount || c2 < 0 || c2 >= colCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (r1 != r2 || c1 != c2)
    {
        excelTable[r2, c2] = excelTable[r1, c1];
        cellTypes[r2, c2] = cellTypes[r1, c1];
        excelTable[r1, c1] = "";
        cellTypes[r1, c1] = "unassigned";
    }

    Console.WriteLine("Operation is done!");
}
else if (commandName == "XColumn")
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

    if (c1 < 0 || c1 >= colCount || c2 < 0 || c2 >= colCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (c1 != c2)
    {
        for (int i = 0; i < rowCount; i++)
        {
            excelTable[i, c2] = excelTable[i, c1];
            cellTypes[i, c2] = cellTypes[i, c1];
            excelTable[i, c1] = "";
            cellTypes[i, c1] = "unassigned";
        }
    }

    Console.WriteLine("Operation is done!");
}
else if (commandName == "XRow")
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

    if (r1 < 0 || r1 >= rowCount || r2 < 0 || r2 >= rowCount)
    {
        Console.WriteLine("Illegal position assignment!");
        continue;
    }

    if (r1 != r2)
    {
        for (int j = 0; j < colCount; j++)
        {
            excelTable[r2, j] = excelTable[r1, j];
            cellTypes[r2, j] = cellTypes[r1, j];
            excelTable[r1, j] = "";
            cellTypes[r1, j] = "unassigned";
        }
    }

    Console.WriteLine("Operation is done!");
}
else if (commandName == "*")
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

        bool isDigit = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') isDigit = false;

        if (!isDigit)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= rowCount || col < 0 || col >= colCount)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = cellTypes[rows[0], cols[0]];
    string t2 = cellTypes[rows[1], cols[1]];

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
        int prod = Convert.ToInt32(excelTable[rows[0], cols[0]]) * Convert.ToInt32(excelTable[rows[1], cols[1]]);
        resultVal = prod.ToString();
        resultType = "integer";
    }
    else
    {
        string text = (t1 == "string") ? excelTable[rows[0], cols[0]] : excelTable[rows[1], cols[1]];
        int k = (t1 == "integer") ? Convert.ToInt32(excelTable[rows[0], cols[0]]) : Convert.ToInt32(excelTable[rows[1], cols[1]]);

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

    excelTable[rows[2], cols[2]] = resultVal;
    cellTypes[rows[2], cols[2]] = resultType;

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ":" + excelTable[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ":" + excelTable[rows[1], cols[1]]);
    Console.WriteLine("Output:" + resultVal);
}
else if (commandName == "+")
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

        bool isDigit = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') isDigit = false;

        if (!isDigit)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= rowCount || col < 0 || col >= colCount)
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
        if (cellTypes[rows[p], cols[p]] == "unassigned")
            hasUnassigned = true;
        if (cellTypes[rows[p], cols[p]] == "string")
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
            sum += Convert.ToInt32(excelTable[rows[p], cols[p]]);

        excelTable[outRow, outCol] = sum.ToString();
        cellTypes[outRow, outCol] = "integer";

        Console.WriteLine("Operation is done!");
        for (int p = 0; p < inputCount; p++)
            Console.WriteLine(parameters[p] + ": " + excelTable[rows[p], cols[p]]);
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
            if (p > 0 && cellTypes[rows[p], cols[p]] == "string" && cellTypes[rows[p - 1], cols[p - 1]] == "string")
                combined += " ";
            combined += excelTable[rows[p], cols[p]];
        }

        if (letterCase == "low")
            combined = combined.ToLower();
        else
            combined = combined.ToUpper();

        excelTable[outRow, outCol] = combined;
        cellTypes[outRow, outCol] = "string";

        Console.WriteLine("Operation is done!");
        for (int p = 0; p < inputCount; p++)
            Console.WriteLine(parameters[p] + ": " + excelTable[rows[p], cols[p]]);
        Console.WriteLine("Output: " + combined);
    }
}
else if (commandName == "/")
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

        bool isDigit = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') isDigit = false;

        if (!isDigit)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= rowCount || col < 0 || col >= colCount)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = cellTypes[rows[0], cols[0]];
    string t2 = cellTypes[rows[1], cols[1]];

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
        int n1 = Convert.ToInt32(excelTable[rows[0], cols[0]]);
        int n2 = Convert.ToInt32(excelTable[rows[1], cols[1]]);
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
        string text = (t1 == "string") ? excelTable[rows[0], cols[0]] : excelTable[rows[1], cols[1]];
        int n = (t1 == "integer") ? Convert.ToInt32(excelTable[rows[0], cols[0]]) : Convert.ToInt32(excelTable[rows[1], cols[1]]);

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

    excelTable[rows[2], cols[2]] = resultVal;
    cellTypes[rows[2], cols[2]] = resultType;

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ":" + excelTable[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ":" + excelTable[rows[1], cols[1]]);
    Console.WriteLine("Output:" + resultVal);
}
else if (commandName == "-")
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

        bool isDigit = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') isDigit = false;

        if (!isDigit)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= rowCount || col < 0 || col >= colCount)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = cellTypes[rows[0], cols[0]];
    string t2 = cellTypes[rows[1], cols[1]];

    if (t1 == "unassigned" || t2 == "unassigned")
    {
        Console.WriteLine("Illegal operation!");
        continue;
    }

    string resultVal = "";
    string resultType = "";

    if (t1 == "integer" && t2 == "integer")
    {
        int diff = Convert.ToInt32(excelTable[rows[0], cols[0]]) - Convert.ToInt32(excelTable[rows[1], cols[1]]);
        resultVal = diff.ToString();
        resultType = "integer";
    }
    else if (t1 == "string" && t2 == "string")
    {
        string s1 = excelTable[rows[0], cols[0]];
        string s2 = excelTable[rows[1], cols[1]];
        string longer = (s1.Length >= s2.Length) ? s1 : s2;
        string shorter = (s1.Length >= s2.Length) ? s2 : s1;

        resultVal = (shorter == "") ? longer : longer.Replace(shorter, "");
        resultType = "string";
    }
    else
    {
        string text = (t1 == "string") ? excelTable[rows[0], cols[0]] : excelTable[rows[1], cols[1]];
        int asciiCode = (t1 == "integer") ? Convert.ToInt32(excelTable[rows[0], cols[0]]) : Convert.ToInt32(excelTable[rows[1], cols[1]]);

        if (asciiCode < 33 || asciiCode > 126)
        {
            Console.WriteLine("Illegal operation!\nThe integer parameter should be in [33, 126]");
            continue;
        }

        char ch = (char)asciiCode;
        resultVal = text.Replace(ch.ToString(), "");
        resultType = "string";
    }

    excelTable[rows[2], cols[2]] = resultVal;
    cellTypes[rows[2], cols[2]] = resultType;

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ":" + excelTable[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ":" + excelTable[rows[1], cols[1]]);
    Console.WriteLine("Output:" + resultVal);
}
else if (commandName == "#")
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

        bool isDigit = rowText.Length > 0;
        for (int i = 0; i < rowText.Length; i++)
            if (rowText[i] < '0' || rowText[i] > '9') isDigit = false;

        if (!isDigit)
        {
            Console.WriteLine("Illegal position assignment!");
            allValid = false;
            break;
        }

        int row = Convert.ToInt32(rowText) - 1;
        if (row < 0 || row >= rowCount || col < 0 || col >= colCount)
        {
            Console.WriteLine("Illegal operation!\n" + parameters[p] + " is out of bounds!");
            allValid = false;
            break;
        }

        rows[p] = row;
        cols[p] = col;
    }

    if (!allValid) continue;

    string t1 = cellTypes[rows[0], cols[0]];
    string t2 = cellTypes[rows[1], cols[1]];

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

    string text = (t1 == "string") ? excelTable[rows[0], cols[0]] : excelTable[rows[1], cols[1]];
    int shift = (t1 == "integer") ? Convert.ToInt32(excelTable[rows[0], cols[0]]) : Convert.ToInt32(excelTable[rows[1], cols[1]]);

    if (shift < -20 || shift > 30)
    {
        Console.WriteLine("Illegal operation!\nThe integer parameter should be in [-20, 30]");
        continue;
    }

    string encrypted = "";
    for (int i = 0; i < text.Length; i++)
        encrypted += (char)(text[i] + shift);

    excelTable[rows[2], cols[2]] = encrypted;
    cellTypes[rows[2], cols[2]] = "string";

    Console.WriteLine("Operation is done!");
    Console.WriteLine(parameters[0] + ": " + excelTable[rows[0], cols[0]]);
    Console.WriteLine(parameters[1] + ": " + excelTable[rows[1], cols[1]]);
    Console.WriteLine("Encrypted value: " + encrypted);
}




                else
                {
                    Console.WriteLine("Bilinmeyen komut: " + commandName);
                    continue;
                }

                // HER İŞLEMDEN SONRA GÜNCEL TABLOYU YAZDIR
                Console.Write("    ");
                for (int j = 0; j < colCount; j++)
                    Console.Write("      " + (char)('A' + j) + " ");
                Console.WriteLine();

                Console.Write("    ");
                for (int j = 0; j < colCount; j++)
                    Console.Write("      - ");
                Console.WriteLine();

                for (int i = 0; i < rowCount; i++)
                {
                    if (i + 1 < 10)
                        Console.Write(" " + (i + 1) + "| ");
                    else
                        Console.Write((i + 1) + "| ");

                    for (int j = 0; j < colCount; j++)
                    {
                        string text = excelTable[i, j];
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


