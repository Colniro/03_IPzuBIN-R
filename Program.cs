//date: 27.11.2025
//auth: Yannick Leutner, Noëmi Gantenbein

System.Console.Write("Gib deine Ip-Adresse ein: ");

string? ipAddress = System.Console.ReadLine();
if (string.IsNullOrEmpty(ipAddress))
{
    System.Console.WriteLine("Nichts eingegeben");
    return;
}

short segmentCount = 0;
string sOctet1 = "";
string sOctet2 = "";
string sOctet3 = "";
string sOctet4 = "";

for (int i = 0; i < ipAddress?.Length; i++)
{  
    char toConvert = ipAddress[i];
    string currentChar = toConvert.ToString();
    if (int.TryParse(currentChar, out int number))
    {
        string sNumber = number.ToString();
        if (segmentCount == 0)
            sOctet1 += sNumber;
        else if (segmentCount == 1)
            sOctet2 += sNumber;
        else if (segmentCount == 2)
            sOctet3 += sNumber;
        else if (segmentCount == 3)
            sOctet4 += sNumber;
        else
        {
            System.Console.WriteLine("Ungültige IP-Adresse");
            return;
        }
    }
    else
    {
        segmentCount++;
    }
}
if (segmentCount != 3)
{
    System.Console.WriteLine("Ungültige IP-Adresse");
    return;
}

int octet1 = int.Parse(sOctet1);
int octet2 = int.Parse(sOctet2);
int octet3 = int.Parse(sOctet3);
int octet4 = int.Parse(sOctet4);

if (octet1 < 0 || octet1 > 255 || octet2 < 0 || octet2 > 255 || octet3 < 0 || octet3 > 255 || octet4 < 0 || octet4 > 255)
{
    System.Console.WriteLine("Ungültige IP-Adresse");
    return;
}
string binaryOctet1 = "";
string binaryOctet2 = "";
string binaryOctet3 = "";
string binaryOctet4 = "";

for (int i = 128; i > 0; i /= 2)
{
    if (i <= octet1)
    {
        octet1 -= i;
        binaryOctet1 += "1";
    }
    else
    {
        binaryOctet1 += "0";
    }
}
for (int i = 128; i > 0; i /= 2)
{
    if (i <= octet2)
    {
        octet2 -= i;
        binaryOctet2 += "1";
    }
    else
    {
        binaryOctet2 += "0";
    }
}
for (int i = 128; i > 0; i /= 2)
{
    if (i <= octet3)
    {
        octet3 -= i;
        binaryOctet3 += "1";
    }
    else
    {
        binaryOctet3 += "0";
    }
}
for (int i = 128; i > 0; i /= 2)
{
    if (i <= octet4)
    {
        octet4 -= i;
        binaryOctet4 += "1";
    }
    else
    {
        binaryOctet4 += "0";
    }
}
System.Console.WriteLine($"{binaryOctet1}.{binaryOctet2}.{binaryOctet3}.{binaryOctet4}");