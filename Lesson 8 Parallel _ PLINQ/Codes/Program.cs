// Parallel
// LINQ => PLINQ
// ---------------------------------------------------------------------------



using ConsoleApp1;
using System.Diagnostics;

//var students = InitalizerStudent.Generate(200);


//Stopwatch sw = new Stopwatch();

//sw.Start();
//foreach (var student in students)
//{
//    //student.Print();
//    //Thread.Sleep(1000);
//    await Task.Delay(100);
//}

//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);



//// way 1

//Stopwatch sw = new Stopwatch();

//sw.Start();

//Task t1 = new Task(async () =>
//{

//    for (int i = 0; i < students.Count / 2; i++)
//    {
//        students[i].Group = "New Group";
//        await Task.Delay(100);
//    }

//});

//Task t2 = new Task(async () =>
//{

//    for (int i = students.Count / 2; i < students.Count; i++)
//    {
//        students[i].Group = "New Group";
//        await Task.Delay(100);
//    }

//});


//t1.Start();
//t2.Start();

//await Task.WhenAll(t1, t2);

//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);


//// 219476783   1 thread ile
//// 20662       2 thread ile
//// 73597       Parallel ile 200 thread foreach
//// 76787       5 threadde
//// 79594       Parallel ile 200 thread for
/// -------------------------------------------------------------------------------------------------------------------------
// Parallel

// Parallel.ForEach  => verilen collection-daki herbir elemente gore yeni thread acib ishleyir.


//Stopwatch sw = new Stopwatch();

//sw.Start();

//int count = 0;
//Parallel.ForEach(students, async (student) => {
//    student.Group = "New Group";
//    await Task.Delay(100);
//});

//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);
//Console.WriteLine(count);




// way 2



//Stopwatch sw = new Stopwatch();

//sw.Start();

//int count = 0;

//var options = new ParallelOptions()
//{
//    MaxDegreeOfParallelism = 2,
//    // CancellationToken = CancellationToken.None,
//    // TaskScheduler = TaskScheduler.FromCurrentSynchronizationContext(),
//};

//Parallel.ForEach(students, options, async (student) =>
//{
//    student.Group = "New Group";
//    await Task.Delay(100);
//});

//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);
//Console.WriteLine(count);





//// way 3  for ile

//Stopwatch sw = new Stopwatch();

//sw.Start();

//Parallel.For(0, students.Count, async (i) =>
//{
//    students[i].Group = "New Group";
//    await Task.Delay(100);
//});

//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);


// --------------------------------------------------------------------------------------
//// Parallel  ile ishledikde critical section emele gele biler
//Stopwatch sw = new Stopwatch();

//sw.Start();

//int count = 0;
//Parallel.ForEach(students, async (student) =>
//{
//    student.Group = "New Group";
//    Interlocked.Increment(ref count);
//    await Task.Delay(100);
//});

//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);
//Console.WriteLine(count);



//Parallel.Invoke(
//    () => { },
//    () => { },
//    () => { },
//    () => { },
//    () => { },
//    () => { },
//    () => { }    
//    );

// ----------------------------------------------------------------------------------------------------------

var students = InitalizerStudent.Generate(200000);

//Stopwatch sw = new Stopwatch();

//sw.Start();

//// LINQ
//var LINQCount = students.Count(s => s.FirstName?.Length + s.LastName?.Length > 15 && s.Email!.EndsWith("@gmail.com"));

//sw.Stop();
//Console.WriteLine($"LINQ -> Count: {LINQCount} - {sw.ElapsedTicks}");



//sw.Reset();
//sw.Start();

//var PLINQCount = students.AsParallel().Count(s => s.FirstName?.Length + s.LastName?.Length > 15 && s.Email!.EndsWith("@gmail.com"));

//sw.Stop();
//Console.WriteLine($"PLINQ -> Count: {PLINQCount} - {sw.ElapsedTicks}");





//// example 2

//Stopwatch sw = new Stopwatch();

//sw.Start();

//var LINQnames = students.Where(s => s.FirstName?.Length + s.LastName?.Length > 15 && s.Email!.ToLower().EndsWith("@gmail.com"))
//                                        .Select(s => $"{s.FirstName} {s.LastName}").ToList();

//sw.Stop();
//Console.WriteLine($"PLINQ -> Count: {LINQnames.Count} - {sw.ElapsedTicks}");

//sw.Start();

//var PLINQnames = students.AsParallel().Where(s => s.FirstName?.Length + s.LastName?.Length > 15 && s.Email!.ToLower().EndsWith("@gmail.com"))
//                                        .Select(s => $"{s.FirstName} {s.LastName}").ToList() ;

//sw.Stop();
//Console.WriteLine($"PLINQ -> Count: {PLINQnames.Count} - {sw.ElapsedTicks}");

//// LINQ -> Count: 6833 - 521608

//// PLINQ->Count: 7055 - 567939
/// ---------------------------------------------------------------------------------------------------------------------------------------------------
/// 

//Stopwatch sw = new Stopwatch();

//sw.Start();


//var _lock = new object();

//int parallelCount = 0;
//Parallel.ForEach(students, s => { 
//    if(s.FirstName?.Length + s.LastName?.Length > 15 && s.Email!.EndsWith("@gmail.com"))
//    {
//        // critical section
//        //parallelCount++;
//        //Interlocked.Increment(ref parallelCount);

//        lock(_lock)
//        {
//            parallelCount++;

//        }

//    }
//});


//sw.Stop();

//Console.WriteLine($"Parallel -> Count: {parallelCount}  - Ticks: {sw.ElapsedTicks}");




//var LINQnames = students.AsParallel().Count(s => s.FirstName?.Length + s.LastName?.Length > 15 && s.Email!.ToLower().EndsWith("@gmail.com"));
//Console.WriteLine(LINQnames);
//- -----------------------------------------------------------------------------------------

//var sw = new Stopwatch();

//sw.Start();
//"StepIt".Count();
//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);


//sw.Reset();
//sw.Start();
//"StepIt".AsParallel().Count();
//sw.Stop();

//Console.WriteLine(sw.ElapsedTicks);

// ---------------------------------------------------------------------------------------------------------------------
// Collections  => GenericCollection  => NoneGenericCollection  => ThreadSaveCollections



