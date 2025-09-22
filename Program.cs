
//void SayHello() {
//    Console.WriteLine("HELLO");

//}
//SayHello();

//void SayHello() => Console.WriteLine("Hello");
//SayHello();


//using System.Formats.Tar;

//void Game() {
//    Console.WriteLine("GTA V");
//}
//Game();  

//using System.Threading.Channels;

//Console.Write("Введит ваше имя: ");
//string name = Console.ReadLine();
//Console.WriteLine("Введите ваш язык(русский, немецкий, английский): ");
//string language = Console.ReadLine().ToLower();
//void SayHelloRu() => Console.WriteLine($"Привет {name}!");
//void SayHelloEn() => Console.WriteLine($"Hello {name}!");
//void SayHelloDe() => Console.WriteLine($"Guten tag {name}!");
//switch (language) {
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloEn(); break;
//    case "английский": SayHelloDe(); break;
//    default: Console.WriteLine("Язык не найден");
//        break;
//}

//void print(string message) {
//    Console.WriteLine(message);
//}

//print("Hello");

//void Sum(int x, int y) {
//    int result = x + y;
//    Console.WriteLine(result);
//}

//Sum(19, 23);
//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());


//void PrintPerson(string personName, int age, string vyz) {
//    Console.WriteLine($"Имя: {personName}, возраст: {age},вуз: {vyz}");
//}
//PrintPerson("Владимир", 18, "ВолГу");


//string GetMessage() {
//    return "Hello";
//}
//int GetNumber() {
//    return 10;
//}
//var message = GetMessage();
//Console.WriteLine(message);
//Console.WriteLine(GetMessage());

//int number = Convert.ToInt32(Console.ReadLine());
//void CV(int number) {
//    if (number < 0 ) {
//        Console.WriteLine("Число отрицательное ");
//        return;
//    }
//    Console.WriteLine("Число положительное ");

//}
//CV(number);


//Random random = new();
//int number = random.Next(1,100);
//Console.WriteLine(number);



//void SLM() => Console.WriteLine("Hello");

//void SGM() => Console.WriteLine("Хорошего дня");

//string GW() {
//    string[] weathers = ["Солнечно","Пасмурно","Дождлво","Ураган"];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//SLM();
//Console.WriteLine($"Погода сегоднея: {GW()}");
//SGM();


int Factorial(int n) {
    if (n == 1) return 1;
    return n * Factorial(n - 1);
}
    Console.WriteLine(Factorial(5));

