// initialize variables - graded assignments 
int currentAssignments = 5;

int sophia1 = 93;
int sophia2 = 87;
int sophia3 = 98;
int sophia4 = 95;
int sophia5 = 100;

decimal sophia = AvgOfClass(sophia1, sophia2, sophia3, sophia4, sophia5, currentAssignments);

int nicolas1 = 80;
int nicolas2 = 83;
int nicolas3 = 82;
int nicolas4 = 88;
int nicolas5 = 85;

decimal nicolas = AvgOfClass(nicolas1, nicolas2, nicolas3, nicolas4, nicolas5, currentAssignments);

int zahirah1 = 84;
int zahirah2 = 96;
int zahirah3 = 73;
int zahirah4 = 85;
int zahirah5 = 79;

decimal zahirah = AvgOfClass(zahirah1, zahirah2, zahirah3, zahirah4, zahirah5, currentAssignments);

int jeong1 = 90;
int jeong2 = 92;
int jeong3 = 98;
int jeong4 = 100;
int jeong5 = 97;

decimal jeong = AvgOfClass(jeong1, jeong2, jeong3, jeong4, jeong5, currentAssignments);

decimal AvgOfClass(int num1, int num2, int num3, int num4, int num5, int currentAssignments)
{
    return (decimal)(num1 + num2 + num3 + num4 + num5) / currentAssignments;
}

char ClassMark(decimal avgNum)
{
    if (avgNum >= 90)
    {
        return 'A';
    }
    else if (avgNum >= 80)
    { 
        return 'B';
    }
    else
    {
        return 'C';
    }
}

Console.WriteLine("Student\tGrade");

Console.WriteLine($"Sophia\t{sophia} {ClassMark(sophia)}");
Console.WriteLine($"Nicolas\t{nicolas} {ClassMark(nicolas)}");
Console.WriteLine($"Zahirah\t{zahirah} {ClassMark(zahirah)}");
Console.WriteLine($"Jeong\t{jeong} {ClassMark(jeong)}");