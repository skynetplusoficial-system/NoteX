namespace NoteX.Core;

/// <summary>Plantillas de ejemplo para el primer arranque.</summary>
public static class SampleData
{
    public static TemplateLibrary Create() => new()
    {
        Folders =
        {
            Folder("MRW",
                ("Retraso en entrega",
                 "Buenos días:\n\nEl envío con número {numero_envio} lleva varios días sin movimiento en el seguimiento. Les rogamos que revisen su situación y nos indiquen una fecha de entrega.\n\nUn saludo."),
                ("Paquete dañado",
                 "Buenos días:\n\nEl destinatario del envío {numero_envio} ha recibido el paquete dañado. Adjuntamos fotografías del embalaje y del contenido. Solicitamos abrir una incidencia.\n\nUn saludo."),
                ("Solicitud de devolución",
                 "Buenos días:\n\nSolicitamos la devolución a origen del envío {numero_envio}, ya que el destinatario ha rechazado el pedido.\n\nUn saludo.")),
            Folder("Correos Express",
                ("Envío sin movimiento",
                 "Hola:\n\nEl envío {numero_envio} no se ha actualizado desde hace más de 48 horas. ¿Podrían confirmarnos en qué punto se encuentra?\n\nGracias."),
                ("Entrega fallida",
                 "Hola:\n\nEl seguimiento del envío {numero_envio} indica una entrega fallida, pero el cliente asegura que estaba en el domicilio. Rogamos un nuevo intento de entrega.\n\nGracias.")),
            Folder("Correos estándar",
                ("Reclamación de envío perdido",
                 "Estimados señores:\n\nPresentamos reclamación por el envío certificado {numero_envio}, que no ha sido entregado ni devuelto. Solicitamos que se inicie la investigación correspondiente.\n\nAtentamente.")),
            Folder("Clientes tiendas",
                ("Pedido enviado",
                 "Hola {nombre_cliente}:\n\n¡Tu pedido ya está en camino! Puedes seguirlo con el número {numero_envio}.\n\nGracias por tu compra."),
                ("Disculpa por retraso",
                 "Hola {nombre_cliente}:\n\nSentimos mucho el retraso de tu pedido. Ya hemos abierto una reclamación con la empresa de transporte y te avisaremos en cuanto tengamos novedades.\n\nUn saludo."),
                ("Confirmación de devolución",
                 "Hola {nombre_cliente}:\n\nHemos recibido tu devolución. El reembolso se realizará en un plazo de 3 a 5 días laborables.\n\nUn saludo.")),
        }
    };

    private static Folder Folder(string name, params (string Title, string Content)[] templates) => new()
    {
        Name = name,
        Templates = templates
            .Select((t, i) => new Template
            {
                Title = t.Title,
                Content = t.Content,
                Color = CardColors.All[(name.Length + i) % CardColors.All.Count],
            })
            .ToList(),
    };
}
