using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkoutTrackerModels
{
    /// <summary>
    /// Подход
    /// </summary>
    public class WorkoutSet
    {
        public Guid Id { get; set; }

        public Guid WorkoutExerciseId { get; set; }
        public WorkoutExercise WorkoutExercise { get; set; }

        public int Reps { get; set; }
        public decimal Weight { get; set; }
    }
}
