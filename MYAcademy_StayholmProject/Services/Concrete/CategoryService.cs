using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;
using MYAcademy_StayholmProject.Settings;

namespace MYAcademy_StayholmProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;

        public CategoryService(IMapper mapper, IOptions<DatabaseSettings> mongoDbSettings)
        {
            var mongoClient=new MongoClient(mongoDbSettings.Value.ConnectionString);                                    //bağlantı adresi
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);                            //veritabanı adı
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);  //tablo adı
            _mapper = mapper;
        }

        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var value = _mapper.Map<Category>(createCategoryDto); //eşleştirme işlemi yapıldıktan sonra value değişkenine atandı.
            await _categoryCollection.InsertOneAsync(value);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id); //burada bir eşleştirmeye ihtiyaç yok çünkü id zaten unique bir değer. yani bir tane eşleşen değer varsa onu sil demek.
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            var values = await _categoryCollection.Find(x => true).ToListAsync(); //x => true bana her şeyi listele demek. yani tüm verileri getir.
            return _mapper.Map<List<ResultCategoryDto>>(values); //eşleştirme işlemi yapıldıktan sonra values değişkenine atandı.
        }

        public async Task<GetIdCategoryDto> GetCategoryByIdAsync(string id)
        {
            var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetIdCategoryDto>(value);
        }

        public async Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            var value = _mapper.Map<Category>(updateCategoryDto);
            await _categoryCollection.FindOneAndReplaceAsync(x => x.CategoryId == updateCategoryDto.CategoryId, value);
        }
    }
}
