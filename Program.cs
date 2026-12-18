
Console.OutputEncoding = System.Text.Encoding.UTF8;

                    // ნაწილი 1: ტრანსპორტის ტიპები (1-4)

const int carId = 1;                            // 1 არის car-ის Id
const int motorcycleId = 2;                     // 2 არის motorcycle-ის Id
const int busId = 3;                            // 3 არის bus-ის Id
const int truckId = 4;                          // 4 არის truck-ის Id


                    // 1.  ტარიფები: (ლარი,საათში)

const decimal carRate = 2.00m;                  // მანქანა: 2 ლარი
const decimal motorcycleRate = 1.00m;           // მოტოციკლი: 1 ლარი
const decimal busRate = 5.00m;                  // ავტობუსი: 5 ლარი
const decimal truckRate = 7.00m;                // სატვირთო: 7 ლარი


                    // 1. კვირის დღეები (1-7)

const int monday = 1;                           // ორშაბათი = 1
const int tuesday = 2;                          // სამშაბათი = 2
const int wednesday = 3;                        // ოთხშაბათი = 3
const int thursday = 4;                         // ხუთშაბათი = 4
const int friday = 5;                           // პარასკევი = 5
const int saturday = 6;                         // შაბათი = 6
const int sunday = 7;                           // კვირა = 7


                    // 1. პარკირების დრო წუთებში (1-1440)

const int minMinutes = 1;                       // მინიმუმ 1 წუთი
const int freeLimit = 15;                       // 15 წუთამდე ყველა ტრანსპორტისთვის უფასოა
const int minutesInHour = 60;                   // 1 საათის განსაზღვრა წუთებში ( 60 წუთი)
const int maxMinutes = 1440;                    // მაქსიმუმ 1440 წუთი
const int nightLimit = 720;                     // ღამის ლიმიტი 720 წუთზე მეტზე + 3 ლარი


                    //  1. ფასდაკლებები %-ში

const int weekendDiscount = 50;                 // შაბათი-კვირა: 50% ფასდაკლება
const int regularDiscount = 10;                 // მუდმივ მომხმარებელს დამატებით 10% იანი ფასდაკლება
const int electricDiscount = 15;                // ელექტროტრანსპორტს დამატებით 15% იანი ფასდაკლება
const int maxDiscount = 70;                     // მაქსიმალური ფასდაკლება მაგ: 10%+15%+50%=75%,მაგრამ max=70%

                    // 1. ღამის მომსახურება
const decimal nightFee = 3.00m;                 // ღამის მომსახურება: 720-წუთზე მეტს + 3-ლარი 


                    // 1. მაქსიმალური გადასახადი 1-დღეში
const decimal maxPrice = 20.00m;                // 1-დღეში მაქსიმალური გადასახადი 20-ლარი, ფასდაკლების გამოყენების შემდეგ






                    //  ნაწილი 2:  მონაცემების შეყვანა და შემოწმება
// ტრანსპორტი: (1-4)
int vehicleId = AskNumber("Vehicle Type (1-4): ", carId, truckId, "Vehicle type must be between 1 and 4.");
// კვირის დღეები: (1-7)
int day = AskNumber("Weekday (1-7): ", monday, sunday, "Weekday must be between 1 and 7.");
// წუთები: (1-1440)
int minutes = AskNumber("Parking Duration (minutes): ", minMinutes, maxMinutes, "Parking duration must be between 1 and 1440 minutes.");
// მუდმივი: 0 ან 1
int regular = AskNumber("Regular Customer (1-Yes, 0-No): ", 0, 1, "Regular customer value must be 1 or 0.");
// ელექტრო: 0 ან 1
int electric = AskNumber("Electric Vehicle (1-Yes, 0-No): ", 0, 1, "Electric vehicle value must be 1 or 0.");





                    // ნაწილი 3:  ტრანსპორტის სახელი და ტარიფი (switch expression)

string transportName = vehicleId switch           // ვნახოთ, რა წერია VehicleId-ში
{
    carId => "Car",                                 // 1 = Car
    motorcycleId => "Motorcycle",                   // 2 = Motorcycle
    busId => "Bus",                                 // 3 = Bus
    _ => "Truck"                                    // დარჩა მხოლოდ -> 4 = Truck
};

decimal hourlyRate = vehicleId switch             // ვნახოთ ტარიფი რა წერია transportId-ში
{
    carId => carRate,                               // 1 = 2 ლარი
    motorcycleId => motorcycleRate,                 // 2 = 1 ლარი
    busId => busRate,                               // 3 = 5 ლარი
    _ => truckRate                                  // 4 = 7 ლარი
};



                        // ნაწილი 4: დაწყებული საათები (%)

int hours = minutes / minutesInHour;                // სრული საათები
if (minutes % minutesInHour > 0) hours++;           // თუ ნაშთი დარჩა, ვამატებთ 1 საათს 
if (minutes <= freeLimit) hours = 0;                // 15 წუთამდე უფასოა



                        // ნაწილი 5: ფასდაკლებები და დამატებითი პირობები

// --- კითხვები, რომლებზეც პასუხი true ან false-ია ---
bool isWeekend = day is saturday or sunday;                             // შაბათი-კვირაა?
bool isNight = minutes > nightLimit;                                    // 720 წუთზე მეტია?
bool isbusOrTruck = vehicleId == busId || vehicleId == truckId;     // ავტობუსია ან სატვირთო?

// --- დღის ტიპი ---
string dayType;                             // აქ ჩაიწერება დასაბეჭდი ტექსტი
if (isWeekend) dayType = "Weekend";         // თუ შაბათ-კვირაა
else dayType = "Weekday";                   // თუ არ არის შაბათ-კვირა

// ---  ფასი ფასდაკლებამდე ---
decimal basePrice = hours * hourlyRate;     // საათები * ტარიფები
decimal nightCharge = 0m;                   // ღამის საფასური თავიდან 0-ია
if (isNight) nightCharge = nightFee;        // თუ 720 წუთზე მეტია, 3 ლარი

// --- ფასდაკლების პროცენტებს ვკრებთ ---
int totalDiscount = 0;                                                   // თავიდან 0%
if (isWeekend) totalDiscount += weekendDiscount;                         // შაბათ-კვირა 50%
if (regular == 1) totalDiscount += regularDiscount;                      // მუდმივი 10%
if (electric == 1 && !isbusOrTruck) totalDiscount += electricDiscount;   // ელექტრო (არა bus/Truck) 15%
if (totalDiscount > maxDiscount) totalDiscount = maxDiscount;            // 70%-ზე მეტი არ შეიძლება

// --- საბოლოო ფასი ---
decimal finalPrice = (basePrice + nightCharge) * (100 - totalDiscount) / 100;  // რჩება დარჩენილი პროცენტი
if (finalPrice > maxPrice) finalPrice = maxPrice;           // 20 ლარზე მეტი არ შეიძლება



                        // ნაწილი 6: შედეგის დაბეჭდვა (String Interpolation)


Console.WriteLine();                                             // ცარიელი ხაზი
Console.WriteLine($"Vehicle: {transportName}");                    // ტრანსპორტის სახელი
Console.WriteLine($"Day Type: {dayType}");                       // დღის ტიპი
Console.WriteLine($"Charged Hours: {hours}");                    // დათვლილი საათები
Console.WriteLine();                                             // ცარიელი ხაზი
Console.WriteLine($"Base Price: {basePrice:F2} ₾");              // საწყისი ფასი
Console.WriteLine($"Night Service Fee: {nightCharge:F2} ₾");     // ღამის საფასური
Console.WriteLine($"Total Discount: {totalDiscount}%");          // ფასდაკლების ჯამი
Console.WriteLine();                                             // ცარიელი ხაზი
Console.WriteLine($"Final Price: {finalPrice:F2} ₾");            // საბოლოო ფასი



                        // ფუნქცია: სვამს კითხვას, ამოწმებს პასუხს და აბრუნებს რიცხვს
static int AskNumber(string question, int min, int max, string error)
{
    Console.Write(question);                                     // ვბეჭდავთ კითხვას
    string? input = Console.ReadLine();                          // ვკითხულობთ აკრეფილ ტექსტს
    bool isNumber = int.TryParse(input, out int number);         // ტექსტს რიცხვად ვაქცევთ

    if (!isNumber)                                               // თუ რიცხვი არ არის
    {
        Console.WriteLine("All inputs must be integers.");       // ვბეჭდავთ შეცდომას
        Environment.Exit(0);                                     // პროგრამა მთავრდება (ExitProcess)
    }

    if (number < min || number > max)                            // თუ დასაშვებ საზღვრებს სცდება
    {
        Console.WriteLine(error);                                // ვბეჭდავთ ამ კითხვის შეცდომას
        Environment.Exit(0);                                     // პროგრამა მთავრდება (ExitProcess)
    }

    return number;                                               // ვაბრუნებთ სწორ რიცხვს (mov eax, number + ret)
}