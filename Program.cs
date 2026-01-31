/* Scenario

You’re building a simple system to track a library book loan.
A book loan:
starts on a certain day
lasts a fixed number of days
may or may not incur a late fee

Requirements:
Inputs (from user)
Ask for:
Book title - Must not be empty
Days borrowed - Must be a number Greater than 0, Max 60
Daily late fee (£) - Must be ≥ 0 - 0 means “no late fee”
Ask if the user wants to run again (Y/N)

Business rules:
Loan period is 14 days
If days borrowed ≤ 14:
- no late fee
If days borrowed > 14:
- late days = days − 14
total late fee = late days × daily fee
A loan must not exist if:
book title is empty
days ≤ 0 or > 60
late fee < 0

Design constraints (same discipline, different thinking):
1️⃣ Use one class (e.g. BookLoan)
It must:
store the data
validate everything in the constructor
expose behaviour:
IsLate()
LateDays()
TotalLateFee()
2️⃣ No console I/O in the class
Same rule as before.
3️⃣ Main handles all user interaction
Same idea — but now:
string validation matters
numbers aren’t just multiplied blindly
state matters more than formulas
*/

var loanManager = new LoanManager();

while (true)
{
    Console.WriteLine("1 - Add new loan");
    Console.WriteLine("2 - Remove loan");
    Console.WriteLine("3 - Current loan summary");
    Console.WriteLine("4 - Calculate total fines");
    Console.WriteLine("5 - Exit program");

    string choice = Console.ReadLine() ?? "";
    bool success = int.TryParse(choice, out int option);
    if (!success || option < 1 || option > 5)
    {
        Console.WriteLine("Please enter the corresponding number to select your choice");
        continue;
    }
    switch (option)
    {
        case 1:
            string bookTitle = GetBookTitle("Please enter the book title");
            int daysLoaned = GetDaysLoaned("How many days has this book been loaned?", min: 1, max: 60);
            decimal overdueCost = GetOverdueCost("What is the overdue cost per day?", min: 0.0m);
            var bookLoan = new BookLoan(bookTitle, daysLoaned, overdueCost);
            loanManager.AddLoan(bookLoan);
            Console.WriteLine("Loan added successfully");
            break;

        case 2:
            string summary = loanManager.LoanSummary();
            Console.WriteLine(summary);
            if (summary == "No loans recorded.")
            {
                break;
            }
            Console.WriteLine("Please select a loan to remove");
            string input = Console.ReadLine() ?? "";
            bool choiceSuccess = int.TryParse(input, out int loanChoice);
            bool removal = loanManager.RemoveLoan(loanChoice);
            if (!choiceSuccess || !removal)
            {
                Console.WriteLine("Invalid input");
            }
            else
            {
                Console.WriteLine("Loan removed successfully");
            }
            break;

        case 3:
            Console.WriteLine($"There are {loanManager.LoanTally()} loans in the list");
            Console.WriteLine($"Current loans are:{loanManager.LoanSummary()}");
            break;

        case 4:
            Console.WriteLine($"Sum of fines is £{loanManager.TotalFines()}");
            break;

        case 5:
            return;
    }
}

static string GetBookTitle(string? prompt)
{
    while (true)
    {
        Console.WriteLine(prompt);
        string title = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Please enter a valid title");
        }
        else
        {
            return title;
        }
    }
}

static int GetDaysLoaned(string prompt, int min, int max)
{
    while (true)
    {
        Console.WriteLine(prompt);
        string input = Console.ReadLine() ?? "";
        bool success = int.TryParse(input, out int daysLoaned);
        if (!success || daysLoaned < min || daysLoaned > max)
        {
            Console.WriteLine("Please enter a number between 1 and 60");
        }
        else
        {
            return daysLoaned;
        }
    }
}

static decimal GetOverdueCost(string prompt, decimal min)
{
    while (true)
    {
        Console.WriteLine(prompt);
        string input = Console.ReadLine() ?? "";
        bool success = decimal.TryParse(input, out decimal cost);
        if (!success || cost < min)
        {
            Console.WriteLine("Cost must be 0 or greater");
        }
        else
        {
            return cost;
        }
    }
}

class BookLoan
{
    public readonly string _bookTitle;
    public readonly int _daysLoaned;
    public readonly decimal _overdueCost;
    private const int _libraryPolicy = 14;
    private readonly int _daysOverdue;

    public BookLoan(string bookTitle, int daysLoaned, decimal overdueCost)
    {
        if (string.IsNullOrWhiteSpace(bookTitle))
        {
            throw new ArgumentException("Please enter a valid book title");
        }
        _bookTitle = bookTitle.Trim();

        if (daysLoaned > 60 || daysLoaned <= 0)
        {
            throw new ArgumentException("Days loaned must be between 1 and 60");
        }
        _daysLoaned = daysLoaned;

        if (overdueCost < 0)
        {
            throw new ArgumentException("Overdue cost must be 0 or greater");
        }
        _overdueCost = overdueCost;

        _daysOverdue = _daysLoaned - _libraryPolicy;
    }

    public decimal CalculateFine()
    {
        if (_daysOverdue <= 0)
        {
            return 0;
        }

        decimal totalFine = _daysOverdue * _overdueCost;
        return totalFine;
    }

    public bool IsOverdue()
    {
        if (_daysOverdue > 0)
        {
            return true;
        }
        else return false;
    }

    public int DaysOverdue()
    {
        if (_daysOverdue > 0)
        {
            return _daysOverdue;
        }
        else return 0;
    }

}

class LoanManager
{
    readonly List<BookLoan> _loans = new();

    public void AddLoan(BookLoan newLoan)
    {
        _loans.Add(newLoan);
    }

    public bool RemoveLoan(int choice)
    {
        int index = choice - 1;

        if (choice <= 0 || choice > _loans.Count)
        {
            return false;
        }
        else
        {
            _loans.RemoveAt(index);
            return true;
        }
    }

    public int LoanTally()
    {
        int tally = 0;
        foreach (var loan in _loans)
        {
            tally += 1;
        }
        return tally;
    }

    public decimal TotalFines()
    {
        decimal totalFines = 0.0m;
        foreach (var loan in _loans)
        {
            totalFines += loan.CalculateFine();
        }
        return totalFines;
    }

    public string LoanSummary()
    {
        if (_loans.Count == 0)
            return "No loans recorded.";

        var lines = new List<string>();

        int list = 1;

        foreach (var loan in _loans)
        {
            lines.Add(
                $"{list++}. Title: {loan._bookTitle}, Days: {loan._daysLoaned}, Fee/day: £{loan._overdueCost:0.00}"
            );
        }

        return string.Join(Environment.NewLine, lines);
    }

}