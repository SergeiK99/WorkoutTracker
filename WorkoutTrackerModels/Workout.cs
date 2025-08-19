using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkoutTrackerModels
{
    /// <summary>
    /// Тренировка
    /// </summary>
    public class Workout
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime? DatePlanned { get; set; }
        public DateTime? DateCompleted { get; set; }
        public bool IsShared { get; set; }
        public string? ShareToken { get; set; }

        // Кто создал тренировку
        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; }

        // Кому принадлежит
        public Guid OwnerUserId { get; set; }
        public User OwnerUser { get; set; }

        public ICollection<WorkoutExercise> Exercises { get; set; }
    }
}
