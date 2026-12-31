using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    // Khởi tạo 1 lần dùng chung cho cả app
    static readonly HttpClient client = new HttpClient();
    //C# không biết cách giao tiếp với website, HttpClient giống như việc mở sẵn một cái trình duyệt Chrome mini để chuyên đi lấy/gửi dữ liệu trên mạng. Có nó rồi thì mới gọi được các lệnh như GetAsync(), PostAsync(), PutAsync(), DeleteAsync()
    //Giải thích static & readonly:
    //Mỗi HttpClient tự giữ sẵn một bộ đường truyền mạng (connection pool) và cấu hình riêng
    //Cứ mỗi lần cần lấy web lại new HttpClient() mới thì giống như mỗi lần mở 1 trang web lại cài hẳn 1 cái Chrome mới xong không tắt — máy nhanh tốn tài nguyên và nghẽn mạng.
    static async Task Main()
    //Việc đi qua Internet lấy trang web mất vài trăm mili-giây đến vài giây.
    //async: Gắn lên đầu hàm để báo với C#: "Hàm này bên trong có những việc cần chờ mạng, cho phép dùng từ khóa await nha.
    //"await: Đặt ngay trước lệnh tốn thời gian (như client.GetAsync(uri)). Dịch nôm na là: "Gửi yêu cầu đi đi, chừng nào server trả lời thì chạy tiếp dòng dưới; trong lúc chờ thì máy cứ rảnh tay làm việc khác chứ đừng đứng hình."
    //Task: Với hàm thông thường có async, ghi async Task (thay vì void) để C# biết hàm này đang thực hiện một tác vụ bất đồng bộ có thể theo dõi được khi nào chạy xong

    {
        string uri = "https://localhost:3000/";
        try
        {
            HttpResponseMessage response = await client.GetAsync(uri);
            //Khi gọi GetAsync(uri), website chưa đưa ngay chuỗi HTML ngay, mà trả về nguyên một cái "phong bì" (response packet) — đó chính là biến response kiểu HttpResponseMessagae.
            //Bên trong cái phong bì đó đựng 3 phần riêng:
            //Mã trạng thái (Status Code): biết kết quả ra sao (ví dụ 200 OK là ngon lành, 404 Not Found là không tìm thấy trang).
            //Headers(thông tin phụ): Ghi chú kiểu dữ liệu gửi về là HTML hay JSON, dung lượng, server gửi lúc mấy giờ...
            //Content(phần ruột): Đây mới là nội dung thật(chữ HTML của trang web hoặc dữ liệu JSON).

            response.EnsureSuccessStatusCode();
            //Hàm này đảm bảo rằng mã trạng thái trả về là 200 OK, nếu không sẽ ném ra ngoại lệ HttpRequestException.
            //Cần thiết do GetAsync(uri) vẫn trả về các mã lỗi như 404 Not Found, 500 Internal Server Error... mà không coi đó là lỗi.

            //string responseBody = await response.Content.ReadAsStringAsync();
            //Console.WriteLine(responseBody);

            string responseHeader = response.Headers.ToString();
            Console.WriteLine(responseHeader);

            string statusCode = response.StatusCode.ToString();
            Console.WriteLine(statusCode);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("\nException Caught!");
            Console.WriteLine("Message :{0} ", e.Message);
        }
    }
}