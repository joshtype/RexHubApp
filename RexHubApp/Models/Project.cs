using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RexHubApp
{
    public class Project
    {
        // Base project model with fields corresponding to YAML project files in /Projects subdir.
        public string id { get; set; }
        public string name { get; set; }
        public string descr { get; set; }
        public DateTime date_created { get; set; }

        public string mgrOwner { get; set; }
        public List<string> teamMembers { get; set; } = new List<string>();

        public List<FunctionalReq> fReqs { get; set; } = new List<FunctionalReq>();
        public List<NonfunctionalReq> nfReqs { get; set; } = new List<NonfunctionalReq>();

        public List<EffortInput> effortInputs { get; set; } = new List<EffortInput>();
    }
}
