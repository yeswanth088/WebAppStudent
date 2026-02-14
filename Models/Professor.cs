using System.ComponentModel.DataAnnotations.Schema;

namespace WebExer.Models
{
    public class Professor
    {

        public int Id { get; set; }

        public string Name { get; set; }
        [ForeignKey("stream")]
        public int StreamId {  get; set; }
        public Stream? stream { get; set; }
    }
}
