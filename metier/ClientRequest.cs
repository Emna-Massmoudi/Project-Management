using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace metier;

public class ClientRequest
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    [JsonIgnore]
    public User? Client { get; set; }


    public string Title { get; set; } 
    public string Description { get; set; } 
    public string Status { get; set; } = "Pending"; // "Pending", "Accepted", "Rejected"

    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
}

