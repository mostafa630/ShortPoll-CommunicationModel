using System.Net.Http.Json;

class Program
{
    static async Task Main()
    {
        var http = new HttpClient();
        http.BaseAddress = new Uri("http://localhost:5222");

        Console.WriteLine(" Starting new job...");

        // Start a new job
        var response = await http.PostAsync("/start-job", null);
        var content = await response.Content.ReadFromJsonAsync<StartResponseContent>();

        if (content is null)
        {
            Console.WriteLine("Failed to start job :(");
            return;
        }

        var jobId = content.JobId;
        Console.WriteLine($"Job started: {jobId}");

        // Poll for progress
        while (true)
        {
            await Task.Delay(3000); // wait 3s between polls

            var statusResponse = await http.GetAsync($"/job-status/{jobId}");
            if (!statusResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("Failed to get job status :(");
                break;
            }

            var statusContent = await statusResponse.Content.ReadFromJsonAsync<JobStatusContetn>();
            Console.WriteLine($"Progress: {statusContent!.Progress}%");

            if (statusContent.Progress >= 100)
            {
                Console.WriteLine("Done :)");
                break;
            }
        }
    }
}

record StartResponseContent(Guid JobId);
record JobStatusContetn(Guid JobId, int Progress);
