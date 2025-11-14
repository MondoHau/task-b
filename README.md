# CargoCraft Fleet Calculator

A C# console application that calculates the minimum and maximum number of transport crafts required to achieve a given total number of propulsion units.

## Description

This program solves the CargoCraft Fleet problem where a company operates two types of transport crafts:
- **Type A**: 4 propulsion units
- **Type B**: 6 propulsion units

Given a total number of propulsion units, the program determines the possible fleet configurations and reports the minimum and maximum number of crafts.

## Features

- **Multiple Test Cases**: Process multiple test cases in one session
- **Input Validation**: Validate all user inputs with helpful error messages
- **Cancel Functionality**: Cancel current test sequence at any time with 'c' command
- **Quit Option**: Exit the program completely with 'q' command
- **Results Summary**: Display comprehensive summary of all completed test cases
- **User-Friendly Interface**: Clear prompts and formatted output
- **Detailed Combinations**: Show exact ship combinations for both minimum and maximum scenarios

## How It Works

For each test case:
1. Enter total propulsion units `n` (1 to 10^18)
2. The program calculates:
   - **Minimum ships**: Prioritizes Type B crafts (6 units each)
   - **Maximum ships**: Prioritizes Type A crafts (4 units each)
3. Displays detailed combinations and verification

### Calculation Logic
- **No solution**: When `n` is odd or equals 2
- **Minimum ships**: Maximize Type B usage with adjustments for remainders
- **Maximum ships**: Maximize Type A usage with adjustments for remainders

## Usage

### Commands
- `q` - Quit the program completely
- `c` - Cancel current test sequence and show results
- `Enter` - Continue to next test or start new session

### Input Requirements
- **Test cases (t)**: Integer between 1-1000
- **Propulsion units (n)**: Long integer between 1-10^18

## Running in Visual Studio

### Step-by-Step Instructions:

1. **Open Visual Studio**
   - Launch Visual Studio

2. **Open Existing Project**
   - Click "Open a project or solution"
   - Navigate to your project directory
   - Select the solution file (e.g., `task-b.sln`)
   - Click "Open"

3. **Run the Program**
   - Press `Ctrl + F5` to run without debugging
   - Or press `F5` to run with debugging

### If Solution File Doesn't Exist:
- Create new Console App project in Visual Studio
- Name it `task-b`
- Replace the default code in `Program.cs` with the provided code
- Save and run


## Program Structure

- **Main Loop**: Handles multiple test sessions
- **Input Validation**: Ensures all inputs meet specified ranges
- **Ship Calculation**: Computes optimal ship combinations using mathematical optimization
- **Results Management**: Stores and displays comprehensive test case results
- **Cancellation System**: Allows mid-session cancellation with proper state management

## Error Handling

- Invalid integer inputs
- Out-of-range values
- Empty inputs
- Proper handling of quit and cancel commands
- Clear error messages with re-prompting

## Performance

- **Time Complexity**: O(1) per test case
- **Space Complexity**: O(t) for results storage
- **Large Number Support**: Handles values up to 10^18 using long integers

## Requirements

- Visual Studio 2019 or later
- .NET Framework (included with Visual Studio)
- Basic understanding of combinatorial optimization problems

## License

This project is for educational purposes.