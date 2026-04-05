using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RexHubApp
{
    public class EffortInput
    {
        public DateTime date { get; set; }  // date of effort input
        public string domain { get; set; }  // Reqs Analysis, Planning, Design, Implementation, Testing
        public double hours { get; set; }   // in person-hours
    }
}
