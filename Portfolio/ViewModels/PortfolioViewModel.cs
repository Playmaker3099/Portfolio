using Portfolio.Models;
using System.Collections.Generic;

namespace Portfolio.ViewModels
{
    public class PortfolioViewModel
    {
        public IEnumerable<Certification> Certifications { get; set; }
        public IEnumerable<Achievement> Achievements { get; set; }
    }
}

