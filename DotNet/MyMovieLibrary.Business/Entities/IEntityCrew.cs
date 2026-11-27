using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities
{
    public interface IEntityCrew
    {
        public int Id { get; }

        public int IdCastAndCrew { get; }

        public byte IdDepartment { get; }
    }
}
