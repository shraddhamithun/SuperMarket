using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

public class DBHelper
{
    private readonly string _conStr;

    public DBHelper(IConfiguration configuration)
    {
        _conStr = configuration.GetConnectionString("DefaultConnection");
    }

    public int InsertBill(decimal totalAmount)
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("InsertBill", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

            con.Open();
            int billId = Convert.ToInt32(cmd.ExecuteScalar());
            return billId;
        }
    }
    public void InsertBillItem(int billId, int productId, int qty, decimal price)
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("InsertBillItem", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BillId", billId);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.Parameters.AddWithValue("@Qty", qty);
            cmd.Parameters.AddWithValue("@Price", price);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
    public void UpdateStock(int productId, int qty)
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("UpdateStock", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.Parameters.AddWithValue("@Qty", qty);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
    public DataTable GetProducts()
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("GetProducts", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }
    public DataTable GetSalesReport()
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("GetSalesReport", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }
    public DataTable GetBillDetails(int billId)
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("GetBillDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BillId", billId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }
    public void DeleteBillItems(int billId)
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("DeleteBillItems", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BillId", billId);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void UpdateBillTotal(int billId, decimal total)
    {
        using (SqlConnection con = new SqlConnection(_conStr))
        {
            SqlCommand cmd = new SqlCommand("UpdateBillTotal", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BillId", billId);
            cmd.Parameters.AddWithValue("@TotalAmount", total);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}