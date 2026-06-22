using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Service.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class AttachmentService(IConfiguration _configuration) : IAttachmentService
    {


        List<string> AllowedExtenSions = [".png", ".jpg", ".jpeg"];  
        const int MaxSize = 2_097_152;


        public bool Delete(string FileName)
        {
            var baseUrl = _configuration["Urls:BaseUrl"];

            // remove base url if exists
            if (!string.IsNullOrEmpty(baseUrl) && FileName.StartsWith(baseUrl))
            {
                FileName = FileName.Replace(baseUrl, "");
            }

            // IMPORTANT
            FileName = FileName.TrimStart('/', '\\');


            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FileName);
            if (!File.Exists(FilePath)) return false;
            else
            {
                File.Delete(FilePath);
                return true;
            }

        }



        public string? Upload(IFormFile File)
        {


            //1.Check Extension
            var Extension = Path.GetExtension(File.FileName);
            if (!AllowedExtenSions.Contains(Extension)) return null;

            //2.Check Size
            if (File.Length == 0 || File.Length > MaxSize) return null;


            //3.Get Located Folder Path
            var FolderPath = $"{Directory.GetCurrentDirectory()}\\wwwroot\\images\\therapists";  //=====> {Directory.GetCurrentDirectory} = G:\ASP.NET MVC\DemoMvcSolution\Demo.Presentation   ,, Folder Name = image 
                                                                                                  //var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", FolderName);   //===> بيضيف \


            //4.Make Attachment Name Unique-- GUID
            var FileName = $"{Guid.NewGuid()}_{File.FileName}";

            //5.Get File Path
            var FilePath = Path.Combine(FolderPath, FileName);

            //6.Create File Stream To Copy File[Unmanaged]
            using FileStream Fs = new FileStream(FilePath, FileMode.Create);
            //Open 
            //Create => over write if file already exsist
            //CreateNew => throw exseption if file already exsist


            //7.Use Stream To Copy File
            File.CopyTo(Fs);



            var ReturnFileName = $"images/therapists/{FileName}";  //===> ده اللي هيتخزن في الداتا بيز عشان نقدر نرجع الصورة لما نحتاجها
            //8.Return FileName To Store In Database
            return ReturnFileName;

        }
    }
}