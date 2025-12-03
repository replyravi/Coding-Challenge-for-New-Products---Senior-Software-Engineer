# Design Document: OldPhonePad

## Overview

This document outlines the design decisions, architecture, and implementation details of the OldPhonePad library.

## Problem Analysis

### Requirements

1. **Input Format**: String containing digits (0-9), space, asterisk (*), and hash (#)
2. **Character Mapping**: Each digit maps to specific characters
3. **Cycling Behavior**: Multiple consecutive presses cycle through characters
4. **Pause Mechanism**: Space separates sequences from the same button
5. **Backspace**: Asterisk (*) deletes the last character
6. **Terminator**: Hash (#) marks the end of input
7. **Wrap-around**: Pressing beyond available characters cycles back

### Core Challenges

1. **State Management**: Tracking current button and press count
2. **Character Resolution**: Mapping button presses to correct characters
3. **Boundary Conditions**: Handling edge cases like empty input, excessive backspaces
4. **Error Handling**: Validating input format and characters

## Architecture

### High-Level Design

```
Input String
     ↓
  Validation
     ↓
  Parsing Loop
     ↓
  ┌──────────────┬──────────────┬──────────────┐
  │   Space      │   Asterisk   │    Digit     │
  │   (Pause)    │  (Backspace) │   (Press)    │
  └──────────────┴──────────────┴──────────────┘
     ↓                ↓                ↓
  Commit          Delete         Track/Cycle
  Character       Last Char      Character
     ↓                ↓                ↓
     └────────────────┴────────────────┘
                     ↓
              Output String
```

### Component Design

#### 1. Keypad Mapping

```csharp
private static readonly Dictionary<char, string> KeypadMapping
```

**Rationale**: 
- Dictionary provides O(1) lookup time
- Data-driven approach makes it easy to modify mappings
- Clear, declarative structure improves readability

**Alternatives Considered**:
- Switch statement: Less maintainable, harder to test
- Array: Requires numeric indexing, less readable
- Nested conditionals: Poor maintainability

#### 2. Main Processing Method

```csharp
public static string OldPhonePadInput(string input)
```

**Rationale**:
- Static method: No state to maintain between calls
- Single responsibility: Converts input to output
- Clear, descriptive name indicates purpose

**Key Variables**:
- `currentButton`: Tracks which button is being pressed
- `consecutivePresses`: Counts how many times current button pressed
- `result`: StringBuilder for efficient string building

#### 3. Character Resolution

```csharp
private static void AppendCharacter(StringBuilder result, char button, int pressCount)
```

**Rationale**:
- Separation of concerns: Isolates character lookup logic
- Testable: Can be validated independently
- Reusable: Called from multiple places in parsing loop

## Algorithm

### State Machine Approach

The implementation uses a simple state machine:

```
States:
- IDLE: No button currently being pressed
- PRESSING: Button is being pressed consecutively

Transitions:
- IDLE → PRESSING: On first digit press
- PRESSING → PRESSING: On same digit press
- PRESSING → IDLE: On space, different digit, or backspace
```

### Pseudo-code

```
Initialize result = empty
Initialize currentButton = null
Initialize consecutivePresses = 0

For each character in input (excluding final #):
    If character is space:
        Commit current button's character to result
        Reset state to IDLE
    
    Else if character is asterisk:
        Commit current button's character
        Delete last character from result
        Reset state to IDLE
    
    Else if character is digit:
        If digit equals currentButton:
            Increment consecutivePresses
        Else:
            Commit current button's character
            Set currentButton = digit
            Set consecutivePresses = 1
    
    Else:
        Throw exception for invalid character

Commit any remaining character
Return result
```

### Character Cycling Logic

```
Given button '2' with characters "ABC" and 5 presses:
Index = (pressCount - 1) % availableChars.Length
      = (5 - 1) % 3
      = 4 % 3
      = 1
Character = "ABC"[1] = 'B'
```

**Why subtract 1?**: 
- First press (pressCount = 1) should map to index 0
- Makes the math align with zero-based indexing

## Error Handling Strategy

### Validation Levels

1. **Null Check**: Prevent NullReferenceException
2. **Format Check**: Ensure input ends with '#'
3. **Character Check**: Validate only allowed characters
4. **Boundary Check**: Handle empty strings gracefully

### Exception Types

```csharp
ArgumentNullException: For null input
ArgumentException: For invalid format or characters
```

**Rationale**: Use standard .NET exceptions that clearly indicate the problem type.

## Performance Analysis

### Time Complexity

- **Best Case**: O(n) - Single pass through input
- **Average Case**: O(n) - Single pass through input
- **Worst Case**: O(n) - Single pass through input

Where n = length of input string.

### Space Complexity

- **Result Storage**: O(m) where m = length of output
- **Temporary Variables**: O(1) - Fixed number of variables
- **Overall**: O(m) where m ≤ n

### Optimization Considerations

1. **StringBuilder**: Prevents O(n²) string concatenation
2. **Dictionary Lookup**: O(1) average case
3. **Single Pass**: No backtracking or multiple iterations
4. **Modulo Operation**: O(1) for character cycling

## Testing Strategy

### Test Categories

1. **Unit Tests**: Individual method validation
2. **Integration Tests**: End-to-end scenarios
3. **Edge Cases**: Boundary conditions
4. **Error Tests**: Exception handling
5. **Regression Tests**: Previously found bugs

### Coverage Goals

- **Line Coverage**: >95%
- **Branch Coverage**: >90%
- **Path Coverage**: All major execution paths

### Test Data Strategy

```
Equivalence Classes:
1. Valid single character
2. Valid multiple characters
3. Same button consecutive presses
4. Different button presses
5. With spaces (pauses)
6. With backspaces
7. Complex combinations
8. Edge cases (empty, very long)
9. Invalid inputs
```

## Code Quality Measures

### SOLID Principles

1. **Single Responsibility**: Each method has one clear purpose
2. **Open/Closed**: Easy to extend keypad mappings without modifying core logic
3. **Liskov Substitution**: N/A (no inheritance used)
4. **Interface Segregation**: N/A (no interfaces)
5. **Dependency Inversion**: No dependencies on concrete implementations

### Clean Code Practices

1. **Meaningful Names**: All variables and methods clearly named
2. **Small Functions**: Each method does one thing
3. **Comments**: XML docs for public API, minimal inline comments
4. **DRY**: No code duplication
5. **Error Handling**: Comprehensive validation

## Future Enhancements

### Potential Features

1. **Lowercase Support**: Add lowercase letter mapping
2. **Predictive Text**: T9-style word prediction
3. **Custom Mappings**: Allow user-defined button layouts
4. **Multi-tap Timing**: Simulate real timing delays
5. **History/Undo**: Multiple levels of undo
6. **Statistics**: Track usage patterns

### Refactoring Opportunities

1. **Configuration**: Extract keypad mapping to configuration file
2. **Internationalization**: Support different language layouts
3. **Performance**: Benchmark and optimize hot paths
4. **Validation**: Extract validation logic to separate class

## Security Considerations

1. **Input Validation**: All inputs validated before processing
2. **No Injection Risks**: String building uses StringBuilder, not dynamic code
3. **Resource Limits**: No unbounded loops or recursion
4. **Exception Safety**: All exceptions properly thrown and documented

## Conclusion

This design prioritizes:
- **Clarity**: Easy to understand and maintain
- **Correctness**: Comprehensive testing ensures reliability
- **Performance**: Efficient algorithms and data structures
- **Robustness**: Thorough error handling and validation
- **Maintainability**: Clean code and good documentation

The implementation represents production-ready code suitable for a professional team environment.

