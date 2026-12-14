using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatePlayground.Lib
{
    public  class DelegateExample
    {
        //Data Processing Pipeline
    
    
       public delegate bool Filter<in T>(T item);
       public delegate TResult Transformer<in T, out TResult>(T item);
       public delegate void Logger< in TResult>( TResult item);

       

        public List<TResult> ProcessItems<TSource,TResult>(List<TSource> items, Filter<TSource> filter, Transformer<TSource, TResult> transformer, Logger<TResult> logger)
        {
            var result = new List<TResult>();
            foreach (var item in items)
            {
                if (filter(item))
                {
                    var transformed = transformer(item);
                    result.Add(transformed);
                    logger(transformed);
                }
            }
            return result;


        }




    }

    

  

}
