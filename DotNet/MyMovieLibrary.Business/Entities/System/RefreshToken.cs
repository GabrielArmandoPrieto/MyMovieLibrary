using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.System;

[Index("IdUser", Name = "IX_RefreshTokens_IdUser")]
[Index("Token", Name = "IX_RefreshTokens_Token")]
public partial class RefreshToken
{
    [Key]
    public int IdRefreshToken { get; set; }

    public int IdUser { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public bool IsRevoked { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    [ForeignKey("IdUser")]
    [InverseProperty("RefreshTokens")]
    public virtual User IdUserNavigation { get; set; } = null!;
}
