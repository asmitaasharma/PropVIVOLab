// int attendance=78;
// if(attendance>=75){
// Console.WriteLine("eligible for exam");
// }
// else{
//     Console.WriteLine("Attendance Shortage");
// }
// string status=(attendance>=75)?"Pass":"

// var name="<Asmitaa>";
// Console.WriteLine($"Hello{name}");

// for (int i=1; i<=3;i++){
//     Console.WriteLine($"Attempt{i}");
// }

// var battery=10;
// while(battery>0){
//     Console.WriteLine($"Your battery percentage is{battery}");
//     battery--; //prestatement
// }

// string[] squads={"Quantum Compilers","Stark Stack", "Binary Marvels","Vibranium core"};
// foreach (var squad in squads)
// {
//     Console.WriteLine(squad);
// }

// Console.Write("Enter your name:");
// string? name=Console.ReadLine();

// Console.Write("Enter your birth year:");
// int.TryParse(Console.ReadLine(),out int birthYear);

// Console.WriteLine($"HI{name},you are roughly {2026- birthYear}years old.");

// var attempt = 3;
// start:
// Console.WriteLine("Enter your name :");
// string? name = Console.ReadLine();
// if(string.IsNullOrEmpty(name))
// {
//     attempt-- ;
//     if(attempt==0){
//         goto attemptCompleted;
//     }
//     else{
//     Console.WriteLine($"You have {attempt} attempt remain");
//     }
//     goto start;
// }

// year:
// Console.Write("Enter your birth year(yyyy):");
// int.TryParse(Console.ReadLine(),out int birthYear);
// if(birthYear<0){
//     goto year;
// }
// Console.WriteLine($"HI{name},you are roughly {2026- birthYear}years old.");
// attemptCompleted:
// Console.WriteLine($"Your all attempts are over");
