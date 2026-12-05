<#
    Simit: masaüstü kedisi (ai-projects-masaustu-kedi)
    Taşınma Günleri'ndeki kedi Simit masaüstünde, görev çubuğunun ve pencerelerin üstünde dolaşır.
    Kurulum gerektirmez. Başlatmak için Simit.bat dosyasına çift tıkla; kapatmak için sağ alttaki simgeden "Çıkış".
#>
$ErrorActionPreference = 'Stop'
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
$Log = Join-Path $Here 'simit-hata.log'
try {
    $src = [System.IO.File]::ReadAllText((Join-Path $Here 'Simit.cs'), [System.Text.Encoding]::UTF8)
    if (-not ('SimitPet.App' -as [type])) {
        Add-Type -TypeDefinition $src -Language CSharp -ReferencedAssemblies System.Windows.Forms, System.Drawing -IgnoreWarnings
    }
    [SimitPet.App]::Run($MyInvocation.MyCommand.Path)
} catch {
    Add-Content -LiteralPath $Log -Value ((Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + '  ' + $_.Exception.ToString()) -Encoding UTF8
}
