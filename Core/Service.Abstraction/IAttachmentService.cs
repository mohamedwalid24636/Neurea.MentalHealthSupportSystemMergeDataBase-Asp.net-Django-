using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IAttachmentService
    {
        //Upload Attachement
        public string? Upload(IFormFile file);

        //Delete Attachement
        public bool Delete(string FilePath);
    }
}
