using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DSS_GamingPhone
{
    class Database
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                @"Data Source=LAPTOP-G3EK34HT\SQLEXPRESS;
                  Initial Catalog=DSS_GamingPhone;
                  Integrated Security=True"
            );
        }

        // Lấy danh sách phone + điểm từ database
        public static List<PhoneScore> LoadPhones()
        {
            List<PhoneScore> list = new List<PhoneScore>();

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM PhoneScores";

                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    PhoneScore p = new PhoneScore();

                    p.Name = rd["PhoneName"].ToString();

                    p.Criteria = new double[]
                    {
                Convert.ToDouble(rd["Performance"]),
                Convert.ToDouble(rd["Display"]),
                Convert.ToDouble(rd["Battery"]),
                Convert.ToDouble(rd["GamingFeature"]),
                Convert.ToDouble(rd["Cost"])
                    };

                    list.Add(p);
                }
            }

            return list;
        }
    }
}