using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities
{
    public interface IEntityCast
    {
        public int Id { get; }

        public int IdCastAndCrew { get; }

        public string Character { get; }
    }
}
