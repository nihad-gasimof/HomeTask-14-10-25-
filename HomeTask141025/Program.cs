//Console.WriteLine("Axtarmaq istediyiniz sozu daxil edin");
//string word = Console.ReadLine();
//string cumle = "Bu bir contains metodudur";
//cumle=cumle.ToLower();
//word = word.ToLower();
//for (int i = 0; i <=cumle.Length; i++)
//{
//        bool isContains = true;
//    for (int j = 0; j < word.Length; j++)
//	{
//        if (cumle[i ] != word[j])
//        {
//            isContains = false;
//            break;
//        }

//    }
//    if (isContains)
//    {
//        Console.WriteLine("Var");
//        break;
//    }
//    else
//    {
//        Console.WriteLine("yoxdur");
//        break;
//    }
//}

//Console.WriteLine("Axtarmaq istediyiniz sozu daxil edin:");
//string word = Console.ReadLine();
//string cumle = "Bu bir contains metodudur";
//cumle = cumle.ToLower();
//word = word.ToLower();
//bool isContains = false;

//for (int i = 0; i <= cumle.Length - word.Length; i++) 
//{
//    bool tapildi = true;
//    for (int j = 0; j < word.Length; j++)
//    {
//        if (cumle[i] != word[j])
//        {
//            tapildi = false;
//            break;
//        }
//    }

//    if (tapildi)
//    {
//        isContains = true;
//        break; 
//    }
//}

//if (isContains)
//    Console.WriteLine("Var");
//else
//    Console.WriteLine("Yoxdur");



//Console.WriteLine("Axtarmaq istediyiniz sozu daxil edin:");
//string word = Console.ReadLine();
//string cumle = "Bu bir contains metodudur";
//cumle = cumle.ToLower();
//word = word.ToLower();
//bool tapildi = false;
//for (int i = 0; i < cumle.Length-word.Length; i++)
//{
//    string hisse =cumle.Substring(i,word.Length);
//    if (hisse==word)
//    {
//        tapildi = true;
//    }
//}
//if (!tapildi)
//{
//    Console.WriteLine("Tapilmadi");
//}
//else
//{
//    Console.WriteLine("Bu soz var cumlede");
//}


#region Contains Isleyen budu
//Console.WriteLine("Axtarmaq istediyiniz sozu daxil edin:");
//string word = Console.ReadLine();
//string cumle = "Bu bir contains metodudur";
//cumle = cumle.ToLower();
//word = word.ToLower();
//bool isContains = false;

//for (int i = 0; i <= cumle.Length - word.Length; i++)
//{
//    bool tapildi = true;
//    for (int j = 0; j < word.Length; j++)
//    {
//        if (cumle[i+j] != word[j])
//        {
//            tapildi = false;
//            break;
//        }
//    }

//    if (tapildi)
//    {
//        isContains = true;
//        break;
//    }
//}

//if (isContains)
//    Console.WriteLine("Var");
//else
//    Console.WriteLine("Yoxdur");

#endregion