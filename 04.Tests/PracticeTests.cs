using Logic.Models;

namespace _04.Tests
{
    public class PracticeTests
    {

        private static Practice CreatePractice(
            DateTime? date = null,
            TimeSpan? startTime = null,
            TimeSpan? endTime = null)
        {
            return new Practice(
                id: 0,
                date: date ?? DateTime.Today.AddDays(1),
                startTime: startTime ?? new TimeSpan(20, 0, 0),
                endTime: endTime ?? new TimeSpan(22, 0, 0),
                location: "Velden",
                notes: null,
                coachId: 1);
        }

        [Fact]
        public void GetErrors_ValidPractice_ReturnsNoErrors()
        {
            // Arrange
            var practice = CreatePractice();

            // Act
            var errors = practice.GetErrors();

            // Assert
            Assert.Empty(errors);
        }

        [Fact]
        public void GetErrors_EndTimeBeforeStartTime_ReturnsEndTimeError()
        {
            // Arrange
            var practice = CreatePractice(
                startTime: new TimeSpan(22, 0, 0),
                endTime: new TimeSpan(20, 0, 0));

            // Act
            var errors = practice.GetErrors();

            // Assert
            Assert.Contains("End time must be after start time.", errors);
        }

        [Fact]
        public void GetErrors_EndTimeEqualsStartTime_ReturnsEndTimeError()
        {
            var practice = CreatePractice(
                startTime: new TimeSpan(20, 0, 0),
                endTime: new TimeSpan(20, 0, 0));

            var errors = practice.GetErrors();

            Assert.Contains("End time must be after start time.", errors);
        }
    }
}
