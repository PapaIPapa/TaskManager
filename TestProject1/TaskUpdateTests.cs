using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Models;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TestProject1
{
    public class TaskUpdateTests
    {
        [Fact]
        public void Updating_Task_Changes_UpdatedAt_Only()
        {
            using var context = TestHelper.CreateInMemoryContext();

            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Test",
                Description = "Desc",
                Status = TaskStatus.New,
                CreatedAt = new DateTime(2024, 1, 1),
                UpdatedAt = new DateTime(2024, 1, 1)
            };
            context.Tasks.Add(task);
            context.SaveChanges();

            var loaded = context.Tasks.First();
            loaded.Title = "Changed";
            loaded.UpdatedAt = new DateTime(2024, 2, 1);
            context.SaveChanges();

            var after = context.Tasks.First();
            Assert.Equal(new DateTime(2024, 1, 1), after.CreatedAt);
            Assert.Equal(new DateTime(2024, 2, 1), after.UpdatedAt);
        }
    }
}
