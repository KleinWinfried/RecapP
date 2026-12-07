
string[] file = File.ReadAllLines("recap.txt");
for (int i = 0; i < file.Length; i++)
{
	if (!(file[i].Contains("List<") || file[i].Contains("[]")))
	{
		if (file[i].Contains("{"))
		{
			int p = file[i].IndexOf("{");
			bool correct = true;
			int space = 0;
			for (int j = 0; j < p; j++)
			{
				if (file[i][j] == ' ') space++;
				else if (file[i][j] == '	') space += 4;
				else
				{					
					correct = false;
					file[i] = file[i].Substring(0, (p - 1)) + "\n" + file[i].Substring(p, (file[i].Length - p));
				}
				if (file[i].Length > p + 1)
				{
					file[i] = file[i].Substring(0, p) + "\n" + file[i].Substring(p + 1, (file[i].Length - p - 1));
				}
			}
		}
	}
}
File.WriteAllLines("recap.txt", file);