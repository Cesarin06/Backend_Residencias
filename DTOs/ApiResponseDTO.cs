namespace InventarioAPI.DTOs
{
    public class ApiResponseDTO<T>
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public T? Datos { get; set; }

        public ApiResponseDTO()
        {
        }

        public ApiResponseDTO(bool exitoso, string mensaje, T? datos = default)
        {
            Exitoso = exitoso;
            Mensaje = mensaje;
            Datos = datos;
        }

        public static ApiResponseDTO<T> Success(string mensaje, T? datos = default)
        {
            return new ApiResponseDTO<T>(true, mensaje, datos);
        }

        public static ApiResponseDTO<T> Error(string mensaje)
        {
            return new ApiResponseDTO<T>(false, mensaje);
        }
    }
}
