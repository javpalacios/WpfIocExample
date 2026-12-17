using WpfIoC.Models;

namespace WpfIoC.Repositories;

public class CosaRepository : IRepository<Cosa>
{
    private List<Cosa> _cosas = [
        new Cosa { Id = 1, Nombre = "Cosa 1" },
        new Cosa { Id = 2, Nombre = "Cosa 2" }
    ];

    public void Add(Cosa entity) => _cosas.Add(entity);

    public void Delete(int id) => _cosas.RemoveAll(c => c.Id == id);

    public List<Cosa> GetAll() => _cosas;

    public Cosa? GetById(int id) => _cosas.FirstOrDefault(c => c.Id == id);

    public void Update(Cosa entity) => _cosas = _cosas.Select(c => c.Id == entity.Id ? entity : c).ToList();
}
