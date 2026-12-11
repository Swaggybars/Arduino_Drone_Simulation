/// <summary>
/// Drone'a komut veren her girdi kaynağının uygulaması gereken arayüz.
/// Klavye, Arduino sensörü veya ileride eklenecek donanımlar bunu uygular.
/// Tüm değerler -1..1 aralığındadır.
/// </summary>
public interface IDroneInput
{
    /// <summary>+1 = ileri, -1 = geri</summary>
    float Pitch { get; }

    /// <summary>+1 = sağa, -1 = sola</summary>
    float Roll { get; }

    /// <summary>+1 = saat yönünde dönüş, -1 = ters yön</summary>
    float Yaw { get; }

    /// <summary>+1 = yüksel, -1 = alçal</summary>
    float Throttle { get; }
}