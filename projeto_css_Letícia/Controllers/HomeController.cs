using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using projeto_css_Letícia.Models;

namespace projeto_css_Letícia.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Cadastrar()
        {
            return View();
        }
        public IActionResult Editar()
        {
            return View();
        }
        public IActionResult Deletar()
        {
            return View();
        }
        public IActionResult Listar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Cadastrar(string modelo, string marca, int ano, double preco)
        {
            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = "O moelo e a marca não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost;Database=cadcarro;Uid=root;Pwd=123456;";
            string query = "INSERT INTO cadcarro (modelo, marca, ano, preco) VALUES (@modelo, @marca, @ano, @preco)";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@preco", preco);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                ? "Veiculo cadastrado com sucesso!"
                : "Ocorreu um erro e o veiculo não foi cadastrado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        [HttpPost]
        public IActionResult Deletar(int cadcarro)
        {
            string connectionString = "Server=localhost; Database=cadcarro;Uid=root;Pwd=123456;";
            string query = "DELETE FROM cadcarro WHERE cadcarro = @cadcarro";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@cadcarro", cadcarro);


                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Veiculo deletado com sucesso!"
                    : "Ocorreu um erro e o veiculo não foi deletado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        [HttpPost]
        public IActionResult Editar(int cadcarro, string modelo, string marca, int ano, double preco)
        {
            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = "O modelo e a marca não podem estar vazios.";
                return View();
            }
            string connectionString = "Server=localhost; Database=cadcarro;Uid=root;Pwd=123456;";
            string query = "UPDATE cadcarro SET modelo = @modelo, marca = @marca, ano = @ano, preco = @preco WHERE cadcarro = @cadcarro";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@preco", preco);
                command.Parameters.AddWithValue("@cadcarro", cadcarro);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Veiculo alterado com sucesso!"
                    : "Ocorreu um erro e o veiculo não foi cadastrado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        [HttpPost]
        public IActionResult Listar(int cadcarro)
        {
            string connectionString = "Server=localhost;Database=cadcarro;Uid=root;Pwd=123456;";
            string query = "SELECT * FROM cadcarro WHERE cadcarro = @cadcarro";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@cadcarro", cadcarro);
                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Message"] = "Veiculo encontrado!";
                    ViewData["ModeloEncontrado"] = reader["modelo"].ToString();
                    ViewData["MarcaEncontrado"] = reader["marca"].ToString();
                    ViewData["AnoEncontrado"] = reader["ano"].ToString();
                    ViewData["PrecoEncontrado"] = reader["preco"].ToString();
                }

                else
                {
                    ViewData["Message"] = "Veiculo não encontrado!";
                }
            }
            catch (Exception ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}