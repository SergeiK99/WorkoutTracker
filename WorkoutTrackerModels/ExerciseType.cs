using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkoutTrackerModels
{
    /// <summary>
    /// Справочник упражнений
    /// </summary>
    public class ExerciseType
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string? MuscleGroup { get; set; }

        public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
    }
}
