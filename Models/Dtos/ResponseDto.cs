namespace Logisticstask.Models.Dtos
{
    public class ResponseDto<T>

    {
        public T Data { get; set; }
        public string Message { get; set; }
        public int statuscode {  get; set; }    

    }
}
