using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkoutTrackerModels
{
    /// <summary>
    /// Пользователь
    /// </summary>
    public class User
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }

        // Тренировки, созданные пользователем
        public ICollection<Workout> CreatedWorkouts { get; set; }

        // Тренировки, которые принадлежат пользователю
        public ICollection<Workout> OwnedWorkouts { get; set; }
    }
}
