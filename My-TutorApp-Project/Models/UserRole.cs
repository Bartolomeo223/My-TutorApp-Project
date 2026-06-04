namespace My_TutorApp_Project.Models
{
    /// <summary>
    /// Defines the distinct user roles available within the EduConnect platform.
    /// These roles determine the user's access level, system permissions, and dashboard functionalities.
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Represents a teacher or instructor. 
        /// Tutors possess administrative privileges over their subjects, allowing them to enroll students, 
        /// schedule appointments, assign grades, and share educational materials.
        /// </summary>
        Tutor,

        /// <summary>
        /// Represents a learner.
        /// Students have restricted access, primarily viewing their personalized schedule, 
        /// lesson history, grades, and accessing materials shared by their tutors.
        /// </summary>
        Student
    }

}