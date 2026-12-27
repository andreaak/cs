/*
КОНСПЕКТ: Интерфейс сервиса работы с файлами
- UploadFile(IBrowserFile) — сохраняет загруженный файл; DeleteFile; RenameFile (temp_ → house_); CrearTemp — очистка устаревших временных файлов.
- Схема: файл сначала грузится как temp_*, после успешного сохранения записи переименовывается — «брошенные» загрузки не накапливаются.
*/
using Microsoft.AspNetCore.Components.Forms;

namespace RealtyWeb_Server.Utils.IService
{
    /// <summary>Сервис работы с файлами изображений домов (гл. 12, разд. «Создание сервиса работы с файлами»).</summary>
    public interface IFileWork
    {
        Task<string> UploadFile(IBrowserFile file);
        bool DeleteFile(string filePath);
        string RenameFile(string filePath);
        bool CrearTemp();
    }
}
