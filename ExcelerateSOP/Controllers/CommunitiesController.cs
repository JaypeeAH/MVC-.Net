using ExcelerateSOP.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExcelerateSOP.Controllers;

public class CommunitiesController : Controller
{
    private static readonly List<CommunityGroup> Groups =
    [
        new CommunityGroup { Name = "Cloud Engineering",      Description = "Azure architecture, DevOps practices, cloud cost governance, and infrastructure as code.",  MemberCount = 142, IconClass = "bi-cloud",          Category = "Infrastructure"  },
        new CommunityGroup { Name = "InfoSec & Compliance",   Description = "Security policies, threat intelligence, vulnerability management, and compliance frameworks.", MemberCount = 89,  IconClass = "bi-shield-lock",    Category = "Security"        },
        new CommunityGroup { Name = "Network & Connectivity", Description = "LAN/WAN operations, VPN, SD-WAN, firewall rules, and network monitoring.",                   MemberCount = 67,  IconClass = "bi-diagram-3",      Category = "Infrastructure"  },
        new CommunityGroup { Name = "Client Systems",         Description = "Endpoint management, device provisioning, SCCM/Intune, and hardware refresh programs.",      MemberCount = 113, IconClass = "bi-laptop",         Category = "End User"        },
        new CommunityGroup { Name = "Service Desk & ITSM",   Description = "Incident management, ticket SLAs, ServiceNow workflows, and user support best practices.",    MemberCount = 201, IconClass = "bi-headset",        Category = "Operations"      },
        new CommunityGroup { Name = "Data & Analytics",       Description = "Business intelligence, Power BI reports, data pipelines, and analytics governance.",          MemberCount = 58,  IconClass = "bi-bar-chart-line", Category = "Data"            },
        new CommunityGroup { Name = "Application Development", Description = "Step-by-step guidelines for building, deploying, and maintaining internal applications.", MemberCount = 94,  IconClass = "bi-code-slash",     Category = "Development"     },
        new CommunityGroup { Name = "IT Leadership Forum",    Description = "Strategy discussions, org updates, and knowledge sharing for IT managers and leads.",          MemberCount = 34,  IconClass = "bi-people-fill",    Category = "Leadership"      }
    ];

    public IActionResult Index()
    {
        ViewData["Title"] = "Communities";
        return View(Groups);
    }
}
