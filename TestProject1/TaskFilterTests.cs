using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Models;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TestProject1
{
    public class TaskFilterTests
    {
        [Fact]
        public void Filter_By_Status_Returns_Only_Matching_Tasks()
        {
            using var context = TestHelper.CreateInMemoryContext();

            context.Tasks.Add(new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "T1",
                Description = "Test 1",
                Status = TaskStatus.New,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
            context.Tasks.Add(new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "T2",
                Description = "Test 2",
                Status = TaskStatus.InProgress,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
            context.Tasks.Add(new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "T3",
                Description = "Test 3",
                Status = TaskStatus.New,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
            context.SaveChanges();

            var status = TaskStatus.New;
            var filtered = context.Tasks
                .Where(t => t.Status == status)
                .ToList();

            Assert.Equal(2, filtered.Count);
            Assert.All(filtered, t => Assert.Equal(TaskStatus.New, t.Status));
        }
    }
}
