int key = int.Parse(Console.ReadLine());

int lines = int.Parse(Console.ReadLine());

char message = '0';

string decryptedMessage = "";

for (int i = 0; i < lines; i ++)
{
    message = char.Parse(Console.ReadLine());

    decryptedMessage += (char)(message + key);


    message = '0';
}
Console.WriteLine(decryptedMessage);