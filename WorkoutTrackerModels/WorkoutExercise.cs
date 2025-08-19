using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkoutTrackerModels
{
    /// <summary>
    /// Упражнение в тренировке
    /// </summary>
    public class WorkoutExercise
    {
        public Guid Id { get; set; }

        public Guid WorkoutId { get; set; }
        public Workout Workout { get; set; }

        public Guid ExerciseTypeId { get; set; }
        public ExerciseType ExerciseType { get; set; }

        public int Order { get; set; }

        public ICollection<WorkoutSet> Sets { get; set; }
    }
}
