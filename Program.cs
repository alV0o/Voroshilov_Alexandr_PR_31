string[] inputFromFile = File.ReadAllText("input.txt").Split(' ');

File.WriteAllText("output.txt", (Convert.ToInt32(inputFromFile[1]) / Convert.ToInt32(inputFromFile[0])).ToString());