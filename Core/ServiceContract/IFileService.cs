using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ServiceContract
{
   public interface IFileService
    {

        Task<(string FilePath, string FileName)> SaveFileAsync(IFormFile file, string subDirectory);

        void DeleteFile(string filePath);

    }
}
