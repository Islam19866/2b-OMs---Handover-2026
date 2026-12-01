using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Injaz.Ordering.BusinessLayer.Integration;
using Injaz.Ordering.BusinessLayer.Managers;

namespace Injaz.Ordering.Integration
{
    class Program
    {
        static void Main(string[] args)
        {
           
            try
            {
                //Console.WriteLine("Sales discount started at " + DateTime.Now.ToString());
                //IntegratoionManager.IntegrateItemsBySKU("01f9d94b-9a87-421f-a110-521f53e2a371", "GP026");

                //Console.WriteLine("Acumatica Integration All Items started at " + DateTime.Now.ToString());
                //IntegratoionManager.IntegrateItemsAll("01f9d94b-9a87-421f-a110-521f53e2a371"); ;
                //Console.WriteLine("Acumatica Integration Items Ended at " + DateTime.Now.ToString());


                //Console.WriteLine("Acumatica Integration today Items started at " + DateTime.Now.ToString());
                //  IntegratoionManager.IntegrateItemsToday("01f9d94b-9a87-421f-a110-521f53e2a371");
                //Console.WriteLine("Acumatica Integration today items Ended at " + DateTime.Now.ToString());



                //Console.WriteLine("Magento Items By SKU English start at " + DateTime.Now.ToString());
                //IntegratoionManager.UpdateMagentoItemsBySKU(1, "01f9d94b-9a87-421f-a110-521f53e2a371");
                //Console.WriteLine("Magento Items English Ended at " + DateTime.Now.ToString());

                //Console.WriteLine("Magento Items By SKU Arabic start at " + DateTime.Now.ToString());
                //IntegratoionManager.UpdateMagentoItemsBySKU(2, "01f9d94b-9a87-421f-a110-521f53e2a371");
                //Console.WriteLine("Magento Items Arabic Ended at " + DateTime.Now.ToString());

                Console.WriteLine("Magento Items English start at " + DateTime.Now.ToString());
                IntegratoionManager.UpdateMagentoItems(1, "01f9d94b-9a87-421f-a110-521f53e2a371");
                Console.WriteLine("Magento Items English Ended at " + DateTime.Now.ToString());

                //Console.WriteLine("Magento Items Arabic start at " + DateTime.Now.ToString());
                //IntegratoionManager.UpdateMagentoItems(2, "01f9d94b-9a87-421f-a110-521f53e2a371");
                //Console.WriteLine("Magento Items Arabic Ended at " + DateTime.Now.ToString());

                //Console.WriteLine("Integration Items Stock started at " + DateTime.Now.ToString());
                //IntegratoionManager.IntegrateItemsAllStock("01f9d94b-9a87-421f-a110-521f53e2a371"); ;
                //Console.WriteLine("Integration Items Stock Ended at " + DateTime.Now.ToString());



                //Console.WriteLine("Integration Today Items started at " + DateTime.Now.ToString());
                //IntegratoionManager.IntegrateItemsToday("01f9d94b-9a87-421f-a110-521f53e2a371"); ;
                //Console.WriteLine("Integration Today Items Ended at " + DateTime.Now.ToString());

                //Console.WriteLine("Integration Acumateca Item by SKU started at " + DateTime.Now.ToString());
                //IntegratoionManager.IntegrateItemsBySKU("01f9d94b-9a87-421f-a110-521f53e2a371","ZH384"); ;
                //Console.WriteLine("Integration Acumateca Item by SKU Items Ended at " + DateTime.Now.ToString());



                //Console.WriteLine("Magento Items English start at " + DateTime.Now.ToString());
                //IntegratoionManager.UpdateMagentoItems(1, "01f9d94b-9a87-421f-a110-521f53e2a371");
                //Console.WriteLine("Magento Items English Ended at " + DateTime.Now.ToString());



                //Console.WriteLine("Magento Items Arabic start at " + DateTime.Now.ToString());
                //IntegratoionManager.UpdateMagentoItems(2, "01f9d94b-9a87-421f-a110-521f53e2a371");
                //Console.WriteLine("Magento Items Arabic End at " + DateTime.Now.ToString());


                // Console.ReadLine();


            }
            catch (Exception ex)
            {
                ExceptionLoManager.LogException(ex.Message, "IntegrateItemsAll", "");
                 Console.WriteLine( ex .Message);
                 
            }

           
            
        }

         
    }
}
