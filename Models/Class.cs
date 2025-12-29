using System.ComponentModel;

namespace webDevelopment.Models
{
    public class Class
    {
        [DisplayName("Class")]
        public int class_id { get; set; }
        [DisplayName("ClassTeacherName")]
        public string classTeacherName { get; set; }
        [DisplayName("NumberOfStd")]
        public string NumberOfStd {  get; set; }
        [DisplayName("Class Start Time")]
        public string ClassStartTime { get; set; }
        [DisplayName("Class End Time")]
        public string ClassEndTime { get; set; }

    }
}
