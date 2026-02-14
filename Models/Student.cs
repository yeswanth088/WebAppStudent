using System.ComponentModel.DataAnnotations.Schema;

namespace WebExer.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [ForeignKey("stream")]
        public int StreamId { get; set; }
        public Stream? stream { get; set; }
        [ForeignKey ("parent")]
        public int ParentId {  get; set; }

        
        public Parent? parent { get; set; }


    
    }
}
