# P07 - II

## Ejercicio 1

[![Ver video](https://img.youtube.com/vi/5ZENxc5XDh0/0.jpg)](https://youtu.be/5ZENxc5XDh0)

La escena fue configurada para que dos soldados se muevan hacia un punto de referencia (un EmptyObject), configurados ambos con sus respectivos Colliders y Rigidbodies. Cuando los soldados colisionen, uno de ellos detecta la colisión y notifica a la AudioSource para que reproduzca el Audio Resource que tenga puesto.

## Ejercicio 2

[![Ver video](https://img.youtube.com/vi/2Qlv1hUEBkk/0.jpg)](https://youtu.be/2Qlv1hUEBkk)

En esta escena, se configuró un AudioSource que se encarga de grabar mediante `Microphone`, siempre y cuando la tecla `R` esté siendo presionada, en el momento que se deje de presionar, enviará una notificación del evento a los altavoces de la escena, con el audio que grabó. Los altavoces de forma similar a la AudioSource del ejercicio anterior, se encargará de reproducir el audio, pero en este caso en vez de guardar uno propio, reproducirá el que recibió como parámetro desde el notificador.

## Ejercicios 3, 4, 5

[![Ver video](https://img.youtube.com/vi/J-SWK0q-TRs/0.jpg)](https://youtu.be/J-SWK0q-TRs)


Dado que estos últimos 3 ejercicios van muy de la mano, decidí tratarlos en la misma escena. Para el ejercicio 3, me basé en la escena anterior, modificando el material de la "pantalla" que se puede ver para que sea `Unlit/Texture`, esto es debido a que, a la hora de modificar la textura del material para mostrar la cámara, el material necesita estar configurado de esta manera. Simplemente, al presionar la tecla `S` se modifica el material original del objeto para usar una `WebCamTexture` y empezando la grabación con `camTexture.Play()`, al presionar la tecla `P`, se pausa la captura de la cámara con `camTexture.Pause()`. Para el ejercicio 4, simplemente en el método `Start()`, accedí a los dispositivos de Webcam disponibles mediante `WebCamTexture.devices` e imprimí el que se estaba utilizando: `Debug.Log("Using webcam: " + devices[0].name)`. Finalmente, para el ejercicio 5, añadí la posibilidad de que al pulsar la tecla `X`, se guardara una captura del frame actual de la grabación de la webcam y se guardase en `Assets/Snapshots/` con el siguiente bloque de código:

```cs
if (Input.GetKey(KeyCode.X))
{
    string folderPath = Application.dataPath + "/Snapshots";
    if (!Directory.Exists(folderPath))
    {
        Directory.CreateDirectory(folderPath);
    }

    string savePath = folderPath + "/snapshot_" + captureCounter + ".png";

    Texture2D snapshot = new Texture2D(camTexture.width, camTexture.height);
    snapshot.SetPixels(camTexture.GetPixels());
    snapshot.Apply();

    File.WriteAllBytes(savePath, snapshot.EncodeToPNG());
    Debug.Log("Snapshot saved to: " + savePath);

    captureCounter++;
}
```