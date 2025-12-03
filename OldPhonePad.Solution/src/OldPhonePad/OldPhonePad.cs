using System;
using System.Collections.Generic;
using System.Text;

namespace OldPhonePad
{
    /// <summary>
    /// Simulates an old phone keypad that converts button presses into text.
    /// Each numeric button can represent multiple characters by pressing it multiple times.
    /// </summary>
    public static class OldPhonePad
    {
        /// <summary>
        /// Maps each button number to its corresponding characters.
        /// The index represents the number of presses needed to get that character.
        /// </summary>
        private static readonly Dictionary<char, string> KeypadMapping = new Dictionary<char, string>
        {
            { '0', " " },        // Space
            { '1', "&'(" },      // Special characters
            { '2', "ABC" },      // abc
            { '3', "DEF" },      // def
            { '4', "GHI" },      // ghi
            { '5', "JKL" },      // jkl
            { '6', "MNO" },      // mno
            { '7', "PQRS" },     // pqrs
            { '8', "TUV" },      // tuv
            { '9', "WXYZ" }      // wxyz
        };

        /// <summary>
        /// Converts button presses from an old phone keypad into text.
        /// </summary>
        /// <param name="input">
        /// A string representing button presses. Can include:
        /// - Digits 0-9: Each press cycles through the letters on that button
        /// - Space: Pause to separate sequences from the same button
        /// - *: Backspace (removes the last character)
        /// - #: Send button (marks the end of input)
        /// </param>
        /// <returns>The decoded text message</returns>
        /// <exception cref="ArgumentNullException">Thrown when input is null</exception>
        /// <exception cref="ArgumentException">Thrown when input doesn't end with '#' or contains invalid characters</exception>
        public static string OldPhonePadInput(string input)
        {
            // Input validation
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input cannot be null");
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            if (!input.EndsWith("#"))
            {
                throw new ArgumentException("Input must end with '#' (send button)", nameof(input));
            }

            // Remove the '#' send button from the end
            string processedInput = input.TrimEnd('#');

            if (string.IsNullOrWhiteSpace(processedInput))
            {
                return string.Empty;
            }

            StringBuilder result = new StringBuilder();
            char? currentButton = null;
            int consecutivePresses = 0;

            foreach (char c in processedInput)
            {
                if (c == ' ')
                {
                    // Space acts as a pause - commit the current character
                    if (currentButton.HasValue)
                    {
                        AppendCharacter(result, currentButton.Value, consecutivePresses);
                        currentButton = null;
                        consecutivePresses = 0;
                    }
                }
                else if (c == '*')
                {
                    // Backspace - commit current character first, then remove last character
                    if (currentButton.HasValue)
                    {
                        AppendCharacter(result, currentButton.Value, consecutivePresses);
                        currentButton = null;
                        consecutivePresses = 0;
                    }

                    if (result.Length > 0)
                    {
                        result.Length--;
                    }
                }
                else if (char.IsDigit(c))
                {
                    // Check if it's the same button being pressed consecutively
                    if (currentButton == c)
                    {
                        consecutivePresses++;
                    }
                    else
                    {
                        // Different button - commit the previous character
                        if (currentButton.HasValue)
                        {
                            AppendCharacter(result, currentButton.Value, consecutivePresses);
                        }

                        currentButton = c;
                        consecutivePresses = 1;
                    }
                }
                else
                {
                    throw new ArgumentException($"Invalid character '{c}' in input. Only digits 0-9, space, *, and # are allowed.", nameof(input));
                }
            }

            // Don't forget to add the last character if there is one
            if (currentButton.HasValue)
            {
                AppendCharacter(result, currentButton.Value, consecutivePresses);
            }

            return result.ToString();
        }

        /// <summary>
        /// Appends a character to the result based on the button pressed and number of presses.
        /// </summary>
        /// <param name="result">The StringBuilder to append to</param>
        /// <param name="button">The button that was pressed</param>
        /// <param name="pressCount">The number of consecutive presses</param>
        private static void AppendCharacter(StringBuilder result, char button, int pressCount)
        {
            if (!KeypadMapping.ContainsKey(button))
            {
                throw new ArgumentException($"Button '{button}' is not a valid keypad button");
            }

            string availableChars = KeypadMapping[button];

            if (availableChars.Length == 0)
            {
                return; // No characters for this button
            }

            // Cycle through characters using modulo to wrap around
            // Subtract 1 from pressCount because 1 press = index 0
            int charIndex = (pressCount - 1) % availableChars.Length;
            result.Append(availableChars[charIndex]);
        }
    }
}

