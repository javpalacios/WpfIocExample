using WpfIoC.Models;
using WpfIoC.Repositories;

namespace WpfIoC.Services;

public class CosaService(CosaRepository cosaRepository) : IDataService<Cosa>
{
    public void Add(Cosa entity) => cosaRepository.Add(entity);

    public void Delete(int id) => cosaRepository.Delete(id);

    public List<Cosa> GetAll() => cosaRepository.GetAll();

    public Cosa? GetById(int id) => cosaRepository.GetById(id);

    public void Update(Cosa entity) => cosaRepository.Update(entity);
}
