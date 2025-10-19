using AutoMapper;
using GymMangmentBLL.ViewModel.SesstionViewModels;
using GymMangmentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Session, SesstionViewModel>()
                     .ForMember(dest => dest.TrainerName, Options => Options.MapFrom(src => src.SesstionTrainer.Name))
                     .ForMember(dest => dest.CategoryName, Options => Options.MapFrom(src => src.SesstionCategory.CategoryName))
                     .ForMember(dest => dest.AvaliableSoltes, Options => Options.Ignore());

            CreateMap<CreateSessionViewModel, Session>();  
            CreateMap<Session, UpdateSessionViewModel>();  
            CreateMap< UpdateSessionViewModel, Session>();  

        }
    }
}
