using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;

namespace HelpDesk.Tests.Unit
{
    public class StatusTransitionValidatorTests
    {
        private readonly StatusTransitionValidator _sut = new();

        [Theory]
        // допустимые
        [InlineData(Status.New, Status.InProgress, true)]
        [InlineData(Status.New, Status.Cancelled, true)]
        [InlineData(Status.InProgress, Status.Resolved, true)]
        [InlineData(Status.InProgress, Status.Cancelled, true)]
        [InlineData(Status.Resolved, Status.Closed, true)]
        // запрещённые
        [InlineData(Status.New, Status.Resolved, false)]
        [InlineData(Status.New, Status.Closed, false)]
        [InlineData(Status.InProgress, Status.New, false)]
        [InlineData(Status.Resolved, Status.New, false)]
        [InlineData(Status.Closed, Status.New, false)]
        [InlineData(Status.Closed, Status.InProgress, false)]
        [InlineData(Status.Cancelled, Status.New, false)]
        [InlineData(Status.Cancelled, Status.InProgress, false)]
        public void IsTransitionAllowed_GivenMatrix_ReturnsExpected(
            Status from, Status to, bool expected)
        {
            // Act
            var result = _sut.IsTransitionAllowed(from, to);

            // Assert
            result.Should().Be(expected);
        }
    }
}
