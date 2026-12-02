using DataAccessLayer;
using MemeApp.Model;
using Shared;
using System;

namespace BuisnessLogic
{
    public partial class Logic
    {
        public class MemeService
        {
            private readonly IRepository<Meme> repository;
            private readonly Action<string> _onError;

            public MemeService(IRepository<Meme> repository, Action<string> onError)
            {
                this.repository = repository;
                _onError = onError;
            }

            /// <summary>
            /// Добавляет новый мем. Проверяет, что название и категория заданы,
            /// и что категория существует
            /// </summary>
            /// <param name="dto">DTO с данными нового мема</param>
            /// <returns>true, если мем добавлен</returns>
            public bool AddMeme(MemeDto dto)
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    _onError?.Invoke("Название не может быть пустым");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(dto.Category))
                {
                    _onError?.Invoke("Выберите категорию");
                    return false;
                }

                if (!EnumHelper.TryParseByDescription<Category>(dto.Category, out var enumCategory))
                {
                    _onError?.Invoke($"Неизвестная категория: {dto.Category}");
                    return false;
                }

                var newMeme = new Meme
                {
                    Name = dto.Name.Trim(),
                    Category = enumCategory,
                    IsActual = dto.IsActual
                };

                try
                {
                    repository.Add(newMeme);
                    return true;
                }
                catch (Exception ex)
                {
                    _onError?.Invoke($"Ошибка БД: {ex.Message}");
                    return false;
                }
            }

            /// <summary>
            /// Изменяет данные существующего мема. Проверяет, что мем
            /// существует, что название не пустое и что категория известна
            /// </summary>
            /// <param name="dto">DTO с обновленными данными мема</param>
            /// <returns>true, если мем изменён</returns>
            public bool UpdateMeme(MemeDto dto)
            {
                var meme = repository.ReadById(dto.Id);
                if (meme == null)
                {
                    _onError?.Invoke("Мем не найден");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    _onError?.Invoke("Название не может быть пустым");
                    return false;
                }

                if (!EnumHelper.TryParseByDescription<Category>(dto.Category, out var enumCategory))
                {
                    _onError?.Invoke($"Неизвестная категория: {dto.Category}");
                    return false;
                }

                meme.Name = dto.Name.Trim();
                meme.Category = enumCategory;
                meme.IsActual = dto.IsActual;

                try
                {
                    repository.Update(meme);
                    return true;
                }
                catch (Exception ex)
                {
                    _onError?.Invoke($"Ошибка БД: {ex.Message}");
                    return false;
                }
            }

            /// <summary>
            /// Удаляет мем по айди
            /// </summary>
            /// <param name="id">айди мема</param>
            /// <returns>true, если мем удалён</returns>
            public bool DeleteMeme(int id)
            {
                try
                {
                    repository.Delete(id);
                    return true;
                }
                catch (Exception ex)
                {
                    _onError?.Invoke($"Ошибка БД: {ex.Message}");
                    return false;
                }
            }
        }
    }
}