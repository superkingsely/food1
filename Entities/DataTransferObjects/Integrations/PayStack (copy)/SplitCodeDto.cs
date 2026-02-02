    public class SplitCode
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Currency { get; set; }
        //public string Bearer_type { get; set; }
        public List<SubaccountDto> Subaccounts { get; set; }
    }

public class SubaccountDto
{
    public string Subaccount { get; set; }
    public int Share { get; set; }
    public string Bearer_type { get; set; }
    public string Bearer_subaccount { get; set; }

}

public class GetSplitCodeDto
{
    public bool Status { get; set; }
    public string Message { get; set; }
    public SplitData SplitData { get; set; }

}

public class SplitData
{
    public string Split_code { get; set; }
        
        
}