using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementBLL.ViewModels.TrainerViewModel;
using GymManagementDAL.Entities;

namespace GymManagementBLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region  Mapping - Session

            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, Options => Options.MapFrom(src => src.SessionsTrainer.Name))
                .ForMember(dest => dest.CategoryName, Options => Options.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.AvailableSlots, Options => Options.Ignore());

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();

            #endregion

            #region Mapping - Trainer

            CreateMap<Trainer, TrainerViewModel>();
            CreateMap<CreateTrainerViewModel, Trainer>()
                        .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                        {
                            BuidingNumber = src.BuildingNumber,
                            Street = src.Street,
                            City = src.City
                        }));
           
            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuidingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Trainer, TrainerToUpdateViewModel>();




            #endregion



        }
    }
}
