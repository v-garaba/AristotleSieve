// Input from user the limit for the sieve:
Console.WriteLine("Enter the limit for the sieve:");
int limit = int.Parse(Console.ReadLine());

// Create a boolean array to track prime numbers:
bool[] isPrime = new bool[limit + 1];

for (int i = 0; i <= limit; i++)
{
    isPrime[i] = true; // Assume all numbers are prime initially.
}

isPrime[0] = false; // 0 is not prime.
isPrime[1] = true; // 1 is prime.
int current = 2; // ignore 0 and 1.

while (current <= limit)
{
    if (!isPrime[current])
    {
        current++;
        continue; // Skip if current is already marked as non-prime.
    }

    int composite = current * 2;
    while (composite <= limit)
    {
        isPrime[composite] = false; // Mark multiples of current as non-prime.
        composite += current;
    }

    current++;
}

Console.WriteLine("Prime numbers up to " + limit + ":");
foreach (var number in Enumerable.Range(0, limit + 1))
{
    if (isPrime[number])
    {
        Console.WriteLine(number);
    }
}