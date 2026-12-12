# AdventOfCode2022
My solutions for [Advent Of Code 2026](https://adventofcode.com/2026) in C# 15/.NET 11 to complete all puzzles for 24 ⭐.

## Parameters
```
--all #Run all days
--day <number> #Run the puzzle from the selected day
```
If none or invalid parameters are used, the application will calculate the last available puzzle.

## Structure
- Each puzzle is stored in a separate file which can be found with the links below
- Part 1 and 2 are implemented in a single file to share code if possible
  - Each solution file contains a `SolveFirst` method to solve the first part and `SolveSecond` for the second part
- Inputs are stored in `input/` with the files named `01.txt, 02.txt, ...` for each puzzle
  - The input is loaded into an `Input` class which can be accessed as a raw string or line array in each solution class

## Solutions
- [Day 1](src/day01.cs)
- [Day 2](src/day02.cs)
- [Day 3](src/day03.cs)
- [Day 4](src/day04.cs)
- [Day 5](src/day05.cs)
- [Day 6](src/day06.cs)
- [Day 7](src/day07.cs)
- [Day 8](src/day08.cs)
- [Day 9](src/day09.cs)
- [Day 10](src/day10.cs)
- [Day 11](src/day11.cs)
- [Day 12](src/day12.cs)