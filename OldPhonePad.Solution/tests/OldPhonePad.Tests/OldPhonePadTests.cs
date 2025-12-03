using System;
using Xunit;

namespace OldPhonePad.Tests
{
    /// <summary>
    /// Comprehensive test suite for the OldPhonePad functionality.
    /// Tests cover basic functionality, edge cases, error handling, and real-world scenarios.
    /// </summary>
    public class OldPhonePadTests
    {
        #region Basic Functionality Tests

        [Fact]
        public void SingleCharacter_SinglePress_ReturnsFirstLetter()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("2#");

            // Assert
            Assert.Equal("A", result);
        }

        [Fact]
        public void SingleCharacter_MultiplePresses_ReturnsCorrectLetter()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("33#");

            // Assert
            Assert.Equal("E", result);
        }

        [Fact]
        public void Backspace_RemovesLastCharacter()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("227*#");

            // Assert
            Assert.Equal("B", result);
        }

        [Fact]
        public void CompleteWord_WithSpaces_ReturnsCorrectWord()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("4433555 555666#");

            // Assert
            Assert.Equal("HELLO", result);
        }

        [Fact]
        public void EmptyInput_WithOnlySendButton_ReturnsEmptyString()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("#");

            // Assert
            Assert.Equal(string.Empty, result);
        }

        #endregion

        #region Button Mapping Tests

        [Theory]
        [InlineData("2#", "A")]
        [InlineData("22#", "B")]
        [InlineData("222#", "C")]
        [InlineData("2222#", "A")]  // Cycles back
        public void Button2_CyclesThroughABC(string input, string expected)
        {
            Assert.Equal(expected, OldPhonePad.OldPhonePadInput(input));
        }

        [Theory]
        [InlineData("3#", "D")]
        [InlineData("33#", "E")]
        [InlineData("333#", "F")]
        [InlineData("3333#", "D")]  // Cycles back
        public void Button3_CyclesThroughDEF(string input, string expected)
        {
            Assert.Equal(expected, OldPhonePad.OldPhonePadInput(input));
        }

        [Theory]
        [InlineData("7#", "P")]
        [InlineData("77#", "Q")]
        [InlineData("777#", "R")]
        [InlineData("7777#", "S")]
        [InlineData("77777#", "P")]  // Cycles back
        public void Button7_CyclesThroughPQRS(string input, string expected)
        {
            Assert.Equal(expected, OldPhonePad.OldPhonePadInput(input));
        }

        [Theory]
        [InlineData("9#", "W")]
        [InlineData("99#", "X")]
        [InlineData("999#", "Y")]
        [InlineData("9999#", "Z")]
        [InlineData("99999#", "W")]  // Cycles back
        public void Button9_CyclesThroughWXYZ(string input, string expected)
        {
            Assert.Equal(expected, OldPhonePad.OldPhonePadInput(input));
        }

        [Fact]
        public void Button0_ProducesSpace()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("222 0 222#");

            // Assert
            Assert.Equal("C C", result);
        }

        [Theory]
        [InlineData("1#", "&")]
        [InlineData("11#", "'")]
        [InlineData("111#", "(")]
        [InlineData("1111#", "&")]  // Cycles back
        public void Button1_CyclesThroughSpecialCharacters(string input, string expected)
        {
            Assert.Equal(expected, OldPhonePad.OldPhonePadInput(input));
        }

        #endregion

        #region Space/Pause Functionality Tests

        [Fact]
        public void Space_AllowsSameButtonConsecutively()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("222 2#");

            // Assert
            Assert.Equal("CA", result);
        }

        [Fact]
        public void MultipleSpaces_TreatedAsOneSpace()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("222   2#");

            // Assert
            Assert.Equal("CA", result);
        }

        [Fact]
        public void SpaceAtEnd_DoesNotAffectResult()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("222 #");

            // Assert
            Assert.Equal("C", result);
        }

        #endregion

        #region Backspace Functionality Tests

        [Fact]
        public void Backspace_RemovesOneCharacter()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("2223*#");

            // Assert
            Assert.Equal("AB", result);
        }

        [Fact]
        public void MultipleBackspaces_RemoveMultipleCharacters()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("2223344**#");

            // Assert
            Assert.Equal("AB", result);
        }

        [Fact]
        public void Backspace_OnEmptyString_DoesNothing()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("***#");

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void Backspace_AfterConsecutivePresses_CommitsCharacterFirst()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("222*#");

            // Assert
            Assert.Equal(string.Empty, result);  // C was added then immediately deleted
        }

        #endregion

        #region Complex Scenarios Tests

        [Fact]
        public void ComplexInput_MixedButtonsSpacesAndBackspace()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("44433 055 0 6660#");

            // Assert
            Assert.Equal("HEL O", result);
        }

        [Fact]
        public void TestCase_TUV_WithBackspace()
        {
            // This tests: "8 88777444666*664#"
            // 8 = T
            // space
            // 88 = U
            // 777 = R
            // 444 = I
            // 666 = O
            // * = backspace (removes O)
            // 66 = N
            // 4 = G
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("8 88777444666*664#");

            // Assert
            Assert.Equal("TURING", result);
        }

        [Fact]
        public void LongInput_FormsSentence()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("44433555 555666 0 9 666777555 3#");

            // Assert
            Assert.Equal("HELLO WORLD", result);
        }

        [Fact]
        public void AllDigits_TestsAllButtons()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("1 2 3 4 5 6 7 8 9 0#");

            // Assert
            Assert.Equal("&ADGJPTW ", result);
        }

        #endregion

        #region Edge Cases Tests

        [Fact]
        public void OnlySpaces_ReturnsEmpty()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("   #");

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void OnlyBackspaces_ReturnsEmpty()
        {
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("***#");

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void VeryLongSequenceOfSameButton_CyclesCorrectly()
        {
            // Arrange & Act - Press 2 fifteen times
            string result = OldPhonePad.OldPhonePadInput("222222222222222#");

            // Assert
            Assert.Equal("C", result);  // 15 % 3 = 0, which maps to index 2 (C)
        }

        #endregion

        #region Error Handling Tests

        [Fact]
        public void NullInput_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentNullException>(() => OldPhonePad.OldPhonePadInput(null));
        }

        [Fact]
        public void InputWithoutSendButton_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => OldPhonePad.OldPhonePadInput("222"));
            Assert.Contains("must end with '#'", exception.Message);
        }

        [Theory]
        [InlineData("222A#")]
        [InlineData("22!2#")]
        [InlineData("22@2#")]
        public void InvalidCharacters_ThrowsArgumentException(string input)
        {
            // Arrange, Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => OldPhonePad.OldPhonePadInput(input));
            Assert.Contains("Invalid character", exception.Message);
        }

        #endregion

        #region Real-world Scenarios Tests

        [Fact]
        public void TypingName_ReturnsCorrectName()
        {
            // Typing "RAVI"
            // R = 777
            // A = 2
            // V = 888
            // I = 444
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("777 2 888 444#");

            // Assert
            Assert.Equal("RAVI", result);
        }

        [Fact]
        public void TypingEmail_WithSpecialChars()
        {
            // Typing "HI&BYE"
            // H = 44
            // I = 444
            // & = 1
            // B = 22
            // Y = 999
            // E = 33
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("44 444 1 22 999 33#");

            // Assert
            Assert.Equal("HI&BYE", result);
        }

        [Fact]
        public void CorrectingTypo_UsingBackspace()
        {
            // Type "HEKLO" then fix to "HELLO"
            // HEK*LLO
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("44 33 5 * 555 555 666#");

            // Assert
            Assert.Equal("HELLO", result);
        }

        [Fact]
        public void MultipleWords_WithSpaces()
        {
            // "I AM OK"
            // Arrange & Act
            string result = OldPhonePad.OldPhonePadInput("444 0 2 6 0 666 55#");

            // Assert
            Assert.Equal("I AM OK", result);
        }

        #endregion
    }
}

