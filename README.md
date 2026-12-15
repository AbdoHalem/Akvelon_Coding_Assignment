# Akvelon_Coding_Assignment# Akvelon Coding Task - FizzBuzz

A C# console application that implements a word-based
FizzBuzz detection algorithm.

## Requirements

- .NET 10 SDK

## Features

- Replaces every third word with Fizz.
- Replaces every fifth word with Buzz.
- Replaces every fifteenth word with FizzBuzz.
- Counts each replacement once.
- Preserves whitespace, punctuation, and line breaks.
- Validates input length and null values.
- Uses manual character scanning without regular
  expressions, LINQ, or string splitting.

## Implementation

The algorithm scans the input character by character,
identifies words, and determines their replacement
using the modulo operator.

A StringBuilder is used to construct the output
efficiently.

## Assumptions

- Words consist of ASCII letters and digits.
- Punctuation and whitespace do not count as words
  and are preserved in the output.
- Apostrophes inside words, such as "It's", are treated
  as part of the word to match the provided example.
- The input length must be between 7 and 100 characters,
  inclusive.
- FizzBuzz is counted as one replacement.

## Complexity

- Time complexity: O(n)
- Space complexity: O(n)

Where n is the length of the input string.

## Build

```bash
dotnet restore
dotnet build
```

## Run

```bash
dotnet run --project Akvelon_Coding_Task
```

## Unit Tests

The project uses xUnit to verify word replacement,
punctuation, whitespace, numeric words, input validation,
boundary values, and the provided example.

```bash
dotnet test
```

## Example

Input:

```text
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```

Output:

```text
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
```

Replacement count: 9