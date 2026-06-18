using DynamicConfig.AdminWeb.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DynamicConfig.AdminWeb.Migrations;

[DbContext(typeof(ConfigurationDbContext))]
[Migration("20250617120000_InitialCreate")]
public partial class InitialCreate : Migration
{
}
