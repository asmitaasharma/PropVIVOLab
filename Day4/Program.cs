
// using System;
// interface Iflyable{
//     public void fly();
// }

// class Character{
//     public virtual void Attack(){Console.WriteLine("The Character attacks");
//     }

// }

// class Warrior:Character{
//     public override void Attack(){
//         Console.WriteLine("The Warrior attacks with the sword");
//         }

// }

// class Mage:Character, Iflyable{
//     public override void Attack(){
//         Console.WriteLine("The Mage attacks with his wand");
//         }

//         public void fly(){
//         Console.WriteLine("Your character can fly");}
//     }
    

    
// class Program{
//     public static void Main(string []args){
//     Character hero1= new Warrior();
//     Mage hero2 = new Mage();

//     hero1.Attack();
//     hero2.Attack(); 
//     hero2.fly();

//     }
// }

// int[] prices ={450,120,890,300};
//  prices.Sort();
//  Array.Reverse(prices);
// foreach(int price in prices){
//     Console.Write($"{price},");
    
// }
// Console.WriteLine($"The highest price is{prices[0]}");

// var cities = new List <string>{"Jaipur","Delhi"};
// Console.WriteLine($"{cities.Count}");
// foreach(string city in cities){
//     Console.WriteLine($"-{city}");
// }
// cities.Add("Surat");
// cities.Remove("Delhi");
// foreach(string city in cities){
// Console.WriteLine($"-{city}");
// }
// var studentScores= new Dictionary<string,int>{
//     {"Aarav",88},
//     {"Priya", 94}};
//     foreach (var entry in studentScores){
//         Console.WriteLine($"{entry.Key}:{entry.Value}");
// }
int temp=10;
temp++;
Console.WriteLine("we");
