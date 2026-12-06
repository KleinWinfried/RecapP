
string[] file = File.ReadAllLines("recap.txt");
for (int i = 0; i < file.Length; i++)
{
	if (!(file[i].Contains("List<") || file[i].Contains("[]")))
	{
		if (file[i].Contains("{"))
		{
			int p = file[i].IndexOf("{");
			file[i] = file[i].Substring(0, (p - 1)) + "\n" + file[i].Substring(p, (file[i].Length - p));
			for (int j = 0; j < p; j++)
		{}}}}
	
	//sf asdfsafasfsaf sdfs