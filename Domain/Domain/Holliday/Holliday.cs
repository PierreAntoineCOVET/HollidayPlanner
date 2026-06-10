using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Holliday
{
    public class Holliday
    {
        private readonly string _name;
        private readonly int _nbOfParticipant;
        private readonly DateTimeOffset _startDate;
        private readonly DateTimeOffset _endDate;
        private readonly Guid _creatorId;

        public Holliday(string name, int nbOfParticipant, DateTimeOffset startDate, DateTimeOffset endDate, Guid creatorId)
        {
            _name = name;
            _nbOfParticipant = nbOfParticipant;
            _startDate = startDate;
            _endDate = endDate;
            _creatorId = creatorId;
        }
    }
}
