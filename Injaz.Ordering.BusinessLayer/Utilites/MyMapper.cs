using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Utilities
{
    public class MyMapper
    {

        public static R Map<T, R>(T source)
        {
            MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<T, R>();
            });
            IMapper mapper = mapperConfig.CreateMapper();
            return
                mapper.Map<T, R>(source);

        }

        public static R Map<T, R>(T source, MapperConfiguration config)
        {
            IMapper mapper = config.CreateMapper();
            return
                mapper.Map<T, R>(source);

        }

        public static IEnumerable<R> MappList<T, R>(IEnumerable<T> source)
        {

            MapperConfiguration mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<T, R>();
            });
            IMapper mapper = mapperConfig.CreateMapper();
            return
                mapper.Map<IEnumerable<T>, IEnumerable<R>>(source);
        }

        public static IEnumerable<R> MappList<T, R>(IEnumerable<T> source, MapperConfiguration config)
        {

            IMapper mapper = config.CreateMapper();
            return
                mapper.Map<IEnumerable<T>, IEnumerable<R>>(source);
        }

    }
}
