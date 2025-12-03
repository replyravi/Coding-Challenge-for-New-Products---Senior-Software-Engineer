# Usage Examples

This document provides comprehensive examples of using the OldPhonePad library in various scenarios.

## Basic Examples

### Example 1: Single Character

```csharp
using OldPhonePad;

// Press button 3 twice to get 'E'
string result = OldPhonePad.OldPhonePadInput("33#");
Console.WriteLine(result); // Output: "E"
```

**Explanation**:
- Button 3 has letters: D, E, F
- First press: D
- Second press: E
- Result: E

### Example 2: Multiple Characters from Different Buttons

```csharp
// Type "HI"
// H = button 4 pressed twice
// I = button 4 pressed three times
string result = OldPhonePad.OldPhonePadInput("44444#");
Console.WriteLine(result); // Output: "HH"
```

Wait, that's not right! We need a space to separate them:

```csharp
// Type "HI" correctly
// H = button 4 pressed twice
// space (pause)
// I = button 4 pressed three times
string result = OldPhonePad.OldPhonePadInput("44 444#");
Console.WriteLine(result); // Output: "HI"
```

## Intermediate Examples

### Example 3: Using Backspace

```csharp
// Type "CAB" then delete the B
// C = button 2 pressed three times
// A = button 2 pressed once
// * = backspace (delete A)
string result = OldPhonePad.OldPhonePadInput("222 2 *#");
Console.WriteLine(result); // Output: "C"
```

### Example 4: Complete Words

```csharp
// Type "HELLO"
// H = 44
// E = 33
// L = 555
// L = (space) 555
// O = 666
string result = OldPhonePad.OldPhonePadInput("4433555 555666#");
Console.WriteLine(result); // Output: "HELLO"
```

### Example 5: Words with Spaces

```csharp
// Type "I AM"
// I = 444
// (space) = 0
// A = 2
// M = 6
string result = OldPhonePad.OldPhonePadInput("444 0 2 6#");
Console.WriteLine(result); // Output: "I AM"
```

## Advanced Examples

### Example 6: Correcting Typos

```csharp
// Type "HELLO" but make a mistake and correct it
// H = 44
// E = 33
// K = 55 (oops, wrong letter!)
// * = backspace
// L = 555
// L = (space) 555
// O = 666
string result = OldPhonePad.OldPhonePadInput("44 33 55 * 555 555 666#");
Console.WriteLine(result); // Output: "HELLO"
```

### Example 7: Complex Input from Challenge

```csharp
// Decode: "8 88777444666*664#"
// 8 = T
// (space)
// 88 = U
// 777 = R
// 444 = I
// 666 = O
// * = backspace (remove O)
// 66 = N
// 4 = G
string result = OldPhonePad.OldPhonePadInput("8 88777444666*664#");
Console.WriteLine(result); // Output: "TURING"
```

**Step-by-step breakdown**:
1. Press 8 once → T
2. Space (pause)
3. Press 8 twice → U
4. Press 7 three times → R
5. Press 4 three times → I
6. Press 6 three times → O
7. Press * (backspace) → remove O, now have "TURI"
8. Press 6 twice → N
9. Press 4 once → G
10. Result: "TURING"

### Example 8: Multiple Sentences

```csharp
// Type "HELLO WORLD"
// HELLO = 4433555 555666
// (space) = 0
// WORLD = 9 666777555 3
string result = OldPhonePad.OldPhonePadInput("44433555 555666 0 9 666777555 3#");
Console.WriteLine(result); // Output: "HELLO WORLD"
```

## Special Character Examples

### Example 9: Using Button 1

```csharp
// Button 1 has special characters: &'(
// Press once: &
string result1 = OldPhonePad.OldPhonePadInput("1#");
Console.WriteLine(result1); // Output: "&"

// Press twice: '
string result2 = OldPhonePad.OldPhonePadInput("11#");
Console.WriteLine(result2); // Output: "'"

// Press three times: (
string result3 = OldPhonePad.OldPhonePadInput("111#");
Console.WriteLine(result3); // Output: "("

// Press four times: wraps back to &
string result4 = OldPhonePad.OldPhonePadInput("1111#");
Console.WriteLine(result4); // Output: "&"
```

### Example 10: Mixing Letters and Special Characters

```csharp
// Type "HI&BYE"
// H = 44
// I = 444
// & = 1
// B = 22
// Y = 999
// E = 33
string result = OldPhonePad.OldPhonePadInput("44 444 1 22 999 33#");
Console.WriteLine(result); // Output: "HI&BYE"
```

## Edge Cases

### Example 11: Empty Input

```csharp
// Just the send button
string result = OldPhonePad.OldPhonePadInput("#");
Console.WriteLine(result); // Output: "" (empty string)
```

### Example 12: Only Spaces

```csharp
// Only spaces and send
string result = OldPhonePad.OldPhonePadInput("   #");
Console.WriteLine(result); // Output: "" (empty string)
```

### Example 13: Excessive Backspaces

```csharp
// More backspaces than characters
string result = OldPhonePad.OldPhonePadInput("2*****#");
Console.WriteLine(result); // Output: "" (empty string)
```

### Example 14: Character Wrap-around

```csharp
// Press button 2 many times to test wrap-around
// Button 2: ABC (3 characters)
// 1 press = A, 2 = B, 3 = C, 4 = A (wraps), 5 = B, 6 = C, ...
string result = OldPhonePad.OldPhonePadInput("2222222#");
Console.WriteLine(result); // Output: "A" (7 % 3 = 1, which is index 0 after -1)
```

## Real-World Scenarios

### Example 15: Typing a Name

```csharp
// Type "RAVI"
// R = 777
// A = 2
// V = 888
// I = 444
string result = OldPhonePad.OldPhonePadInput("777 2 888 444#");
Console.WriteLine(result); // Output: "RAVI"
```

### Example 16: Short Message

```csharp
// Type "OK THX"
// O = 666
// K = 55
// (space) = 0
// T = 8
// H = 44
// X = 99
string result = OldPhonePad.OldPhonePadInput("666 55 0 8 44 99#");
Console.WriteLine(result); // Output: "OK THX"
```

### Example 17: Question Mark Simulation

```csharp
// Old phones didn't have ?, but let's be creative
// Type "R U OK"
// R = 777
// (space) = 0
// U = 88
// (space) = 0
// O = 666
// K = 55
string result = OldPhonePad.OldPhonePadInput("777 0 88 0 666 55#");
Console.WriteLine(result); // Output: "R U OK"
```

## Error Handling Examples

### Example 18: Missing Send Button

```csharp
try
{
    string result = OldPhonePad.OldPhonePadInput("222");
    Console.WriteLine(result);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); 
    // Output: "Input must end with '#' (send button)"
}
```

### Example 19: Invalid Character

```csharp
try
{
    string result = OldPhonePad.OldPhonePadInput("222A#");
    Console.WriteLine(result);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); 
    // Output: "Invalid character 'A' in input..."
}
```

### Example 20: Null Input

```csharp
try
{
    string result = OldPhonePad.OldPhonePadInput(null);
    Console.WriteLine(result);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(ex.Message); 
    // Output: "Input cannot be null (Parameter 'input')"
}
```

## Performance Examples

### Example 21: Long Input

```csharp
// Type a longer message
string input = "44433555 555666 0 ";  // HELLO 
input += "3777666 6 0 ";              // FROM 
input += "777 2 888 444#";            // RAVI

string result = OldPhonePad.OldPhonePadInput(input);
Console.WriteLine(result); // Output: "HELLO FROM RAVI"
```

### Example 22: Very Long Sequence

```csharp
// Press a button many times
// Button 9: WXYZ (4 characters)
// 50 presses: 50 % 4 = 2, which means index 1 after -1 = Y
string longPress = new string('9', 50) + "#";
string result = OldPhonePad.OldPhonePadInput(longPress);
Console.WriteLine(result); // Output: "X"
```

## Integration Examples

### Example 23: User Input Processing

```csharp
public string ProcessUserInput(string userInput)
{
    // Validate and clean user input
    if (string.IsNullOrWhiteSpace(userInput))
    {
        return "Please enter a valid input";
    }

    // Ensure it ends with #
    if (!userInput.EndsWith("#"))
    {
        userInput += "#";
    }

    try
    {
        string result = OldPhonePad.OldPhonePadInput(userInput);
        return $"You typed: {result}";
    }
    catch (Exception ex)
    {
        return $"Error: {ex.Message}";
    }
}
```

### Example 24: Batch Processing

```csharp
public Dictionary<string, string> ProcessMultipleInputs(string[] inputs)
{
    var results = new Dictionary<string, string>();

    foreach (string input in inputs)
    {
        try
        {
            string result = OldPhonePad.OldPhonePadInput(input);
            results[input] = result;
        }
        catch (Exception ex)
        {
            results[input] = $"Error: {ex.Message}";
        }
    }

    return results;
}

// Usage
var inputs = new[] { "33#", "227*#", "4433555 555666#" };
var results = ProcessMultipleInputs(inputs);
// results["33#"] = "E"
// results["227*#"] = "B"
// results["4433555 555666#"] = "HELLO"
```

## Testing Examples

### Example 25: Unit Test Pattern

```csharp
[Fact]
public void CustomTest_MyScenario()
{
    // Arrange
    string input = "444 0 2 6 0 666 55#";
    string expected = "I AM OK";

    // Act
    string result = OldPhonePad.OldPhonePadInput(input);

    // Assert
    Assert.Equal(expected, result);
}
```

## Tips and Tricks

### Tip 1: Planning Your Input

Before typing, plan out your message:
- Write down the word you want to type
- Look up each letter on the keypad
- Count the button presses needed
- Remember to add spaces between same-button letters
- Don't forget the # at the end!

### Tip 2: Common Letter Patterns

- **Double letters** (LL, OO, etc.): Always need a space between them
- **Ascending letters** (ABC, DEF): Can type continuously
- **Same button** (GHI, etc.): Need spaces

### Tip 3: Debugging Your Input

If you're not getting the expected output:
1. Check if you remembered the # at the end
2. Verify spaces between same-button letters
3. Count your presses (e.g., 3 presses of button 2 = C)
4. Check for valid characters only

## Summary

The OldPhonePad library supports:
- ✅ All numeric buttons (0-9)
- ✅ Special characters on button 1
- ✅ Space character on button 0
- ✅ Backspace with *
- ✅ Send with #
- ✅ Character cycling with wrap-around
- ✅ Comprehensive error handling

For more information, see the [README](README.md) and [Design Document](DESIGN.md).

