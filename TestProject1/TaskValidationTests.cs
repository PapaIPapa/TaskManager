using System;
using TaskManager.Models;
using Xunit;

namespace TestProject1
{
    public class TaskValidationTests
    {
        private bool IsTitleValid(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return false;

            title = title.Trim();
            return title.Length >= 3 && title.Length <= 50;
        }

        [Theory]
        [InlineData("Ok", false)]
        [InlineData("New task", true)]
        [InlineData("N", false)]
        [InlineData("   Abc   ", true)]
        [InlineData("", false)]
        public void Title_Length_Rule_Works(string title, bool expected)
        {
            var result = IsTitleValid(title);
            Assert.Equal(expected, result);
        }

    }
}
