namespace ErisCore;

public interface IErApp
{
    public void Init();
    public void Update(double dt);
    public void Draw(double ft, double fp);
    public void Dispose();
}
