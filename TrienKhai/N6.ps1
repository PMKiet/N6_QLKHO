#requires -Version 5.1
param([ValidateSet('Publish','Check','Init','Start','Stop','Backup')][string]$Action='Check',[ValidateRange(1024,65535)][int]$Port=52127,[switch]$NoBrowser)
$ErrorActionPreference='Stop'
$root=$PSScriptRoot
$web="$root\Web"
$state="$root\Data"
$target='N6_QLKHO_Demo'
$pidFile="$state\iis.pid"
$h=[Security.Cryptography.SHA256]::Create()
try{$key=[BitConverter]::ToString($h.ComputeHash([Text.Encoding]::UTF8.GetBytes($root.ToUpperInvariant()))).Replace('-','').Substring(0,12)}finally{$h.Dispose()}
$instance="N6Demo_$key"
$server="(localdb)\$instance"
$dbExe=(Get-Command SqlLocalDB.exe -ErrorAction SilentlyContinue|Select-Object -First 1).Source
if(!$dbExe){
 $dbExe=Get-ChildItem "$env:ProgramFiles\Microsoft SQL Server\*\Tools\Binn\SqlLocalDB.exe" -ErrorAction SilentlyContinue|Sort-Object FullName -Descending|Select-Object -First 1 -ExpandProperty FullName
}
$pf86=[Environment]::GetFolderPath('ProgramFilesX86')
$webExe=@("$env:ProgramFiles\IIS Express\iisexpress.exe","$pf86\IIS Express\iisexpress.exe")|Where-Object {Test-Path -LiteralPath $_}|Select-Object -First 1
$version=Get-ChildItem 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions' -ErrorAction SilentlyContinue|Where-Object {[version]$_.PSChildName -ge [version]'15.0'}|Sort-Object {[version]$_.PSChildName} -Descending|Select-Object -ExpandProperty PSChildName -First 1
# Publish riêng để giữ nguyên Web.config và dữ liệu của dự án đang phát triển.
function Publish-N6 {
 $project=Join-Path (Split-Path $root -Parent) 'N6_QLKHO\N6_QLKHO.csproj'
 if(!(Test-Path -LiteralPath $project)){throw 'Cần chạy bước Publish trong bản mã nguồn.'}
 if(Test-Path -LiteralPath $web){throw 'Web đã tồn tại. Hãy dừng bản chạy và đổi tên thư mục Web cũ trước khi publish lại.'}
 $vswhere=Join-Path $pf86 'Microsoft Visual Studio\Installer\vswhere.exe'
 $msbuild=& $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe' | Select-Object -First 1
 if(!$msbuild){throw 'Thiếu MSBuild của Visual Studio 2022.'}
 & $msbuild $project /nologo /v:minimal '/t:Build,WebPublish' /p:Configuration=Release /p:WebPublishMethod=FileSystem "/p:PublishUrl=$web" /p:DeleteExistingFiles=False
 if($LASTEXITCODE -or !(Test-Path -LiteralPath "$web\bin\N6_QLKHO.dll")){throw 'Publish lỗi. Kiểm tra NuGet Restore và ASP.NET trong Visual Studio.'}
 $config=[xml][IO.File]::ReadAllText("$web\Web.config")
 $setting=$config.configuration.connectionStrings.add | Where-Object {$_.name -eq 'MyDbConnection'}
 $setting.connectionString="Data Source=(LocalDB)\N6_ChuaKhoiTao;Initial Catalog=$target;Integrated Security=True"
 $config.Save("$web\Web.config")
 Write-Host 'Đã publish Release vào Web. Chạy 01_KiemTra.bat.'
}

function Read-N6Hash([string]$account){
 $secret=Read-Host "Đặt mật khẩu thử cho $account (tối thiểu 8 ký tự)" -AsSecureString
 try {
  if($secret.Length -lt 8){throw 'Mật khẩu quá ngắn. Chạy lại bước khởi tạo.'}
  return [N6_QLKHO.AuthHelper]::HashPassword([Net.NetworkCredential]::new('', $secret).Password)
 } finally {$secret.Dispose()}
}

function Test-N6Setup {
 $missing=@()
 $release=(Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -ErrorAction SilentlyContinue).Release
 if(!$release -or $release -lt 461808){$missing+='.NET Framework 4.7.2 trở lên'}
 if(!$dbExe -or !$version){$missing+='SQL Server LocalDB 2019 trở lên (SqlLocalDB.exe)'}
 if(!$webExe){$missing+='IIS Express 10'}
 foreach($file in @("$root\Database\N6_KhoiTao.sql","$web\Web.config","$web\Login.aspx","$web\assets\fa\webfonts\fa-solid-900.woff2","$web\Scripts\bootstrap.bundle.min.js")){
  if(!(Test-Path -LiteralPath $file -PathType Leaf)){$missing+="Tệp $file"}
 }
 if(!(Test-Path -LiteralPath "$web\bin\N6_QLKHO.dll")){throw 'Hãy chạy 00_Publish.bat trước.'}
 if($missing.Count){throw ("Thiếu thành phần: "+($missing -join ', '))}
 if($root -notmatch '^[A-Za-z]:\\' -or $root.Length -gt 130 -or $root.Contains("'")){throw 'Dùng thư mục cục bộ ngắn, không có dấu nháy đơn, ví dụ D:\N6Demo.'}
 $probe=Join-Path $root ([Guid]::NewGuid().ToString('N')+'.tmp')
 try{[IO.File]::WriteAllText($probe,'OK')}finally{if(Test-Path -LiteralPath $probe){Remove-Item -LiteralPath $probe}}
 Write-Host "Đủ môi trường chạy: .NET Framework, IIS Express và LocalDB $version. Instance riêng: $instance"
}
function Invoke-LabSql([string]$sql,[string]$db=$target,[hashtable]$hashes=@{}){
 if($db -notin @('master','N6_QLKHO_Demo') -or $server -ne "(localdb)\N6Demo_$key"){throw 'Sai đích SQL.'}
 $c=[System.Data.SqlClient.SqlConnection]::new("Data Source=$server;Initial Catalog=$db;Integrated Security=True;Connect Timeout=25")
 try{
  $c.Open()
  $q=$c.CreateCommand()
  $q.CommandTimeout=90
  $q.CommandText="SELECT CASE WHEN SERVERPROPERTY('IsLocalDB')=1 AND DB_NAME()=N'$db' THEN 1 ELSE 0 END"
  if($c.DataSource -ne $server -or $q.ExecuteScalar() -ne 1){throw 'Không xác nhận được LocalDB của gói này.'}
  $q.CommandText=$sql
  foreach($name in $hashes.Keys){
   $q.Parameters.Add($name,[System.Data.SqlDbType]::VarChar,255).Value=$hashes[$name]
  }
  $table=New-Object System.Data.DataTable
  $adapter=[System.Data.SqlClient.SqlDataAdapter]::new($q)
  [void]$adapter.Fill($table)
  foreach($row in $table.Rows){$item=[ordered]@{};foreach($col in $table.Columns){$item[$col.ColumnName]=$row[$col.ColumnName]};[pscustomobject]$item}
 }finally{$c.Dispose()}
}
function Test-N6Instance {
 $names=@(& $dbExe info)
 if($LASTEXITCODE){throw 'Không đọc được danh sách LocalDB.'}
 return ($names -contains $instance)
}
function Test-N6Owner {
 if(!(Test-Path -LiteralPath "$state\instance.txt") -or (Get-Content -LiteralPath "$state\instance.txt" -Raw).Trim() -ne $instance){throw 'Chưa xác minh được instance hoặc thư mục đã bị di chuyển. Hãy dùng một bản sao mới.'}
}
function Initialize-N6 {
 $profile=[xml][IO.File]::ReadAllText("$web\Web.config")
 $dbSetting=$profile.configuration.connectionStrings.add|Where-Object {$_.name -eq 'MyDbConnection'}
 $builder=[System.Data.SqlClient.SqlConnectionStringBuilder]::new($dbSetting.connectionString)
 if($builder.DataSource -notin @('(LocalDB)\N6_ChuaKhoiTao',$server) -or $builder.InitialCatalog -ne $target -or !$builder.IntegratedSecurity){throw 'Web.config đã được đổi. Để bảo vệ cấu hình riêng, hãy dùng bản publish mới.'}
 if(Test-N6Instance){
  Test-N6Owner
  & $dbExe start $instance
  if($LASTEXITCODE){throw 'Không thể khởi động LocalDB.'}
 }else{
  if(Test-Path -LiteralPath $state){throw 'Đã có thư mục Data. Không ghi đè, hãy sử dụng bản publish mới.'}
  [void][IO.Directory]::CreateDirectory($state)
  & $dbExe create $instance $version -s
  if($LASTEXITCODE){throw 'Không tạo được instance. Kiểm tra LocalDB và thử trong thư mục mới.'}
  Set-Content -LiteralPath "$state\instance.txt" -Value $instance -Encoding Ascii
 }
 $file="$state\N6Data.mdf";$log="$state\N6Log.ldf"
 $meta=Invoke-LabSql "SELECT name FROM sys.databases WHERE database_id>4" master
 if(!($meta|Where-Object {$_.name -eq $target})){
  if($meta -or (Test-Path -LiteralPath $file) -or (Test-Path -LiteralPath $log)){throw 'Đích không trống. Dừng để bảo vệ dữ liệu.'}
  Invoke-LabSql "CREATE DATABASE [$target] ON PRIMARY (NAME=N'N6Data', FILENAME=N'$file') LOG ON (NAME=N'N6Log', FILENAME=N'$log')" master
 }
 $physical=Invoke-LabSql "SELECT physical_name AS f FROM sys.database_files WHERE name='N6Data'"
 if($physical.f -ne $file){throw 'Sai tệp CSDL. Không tiếp tục.'}
 if((Invoke-LabSql 'SELECT COUNT(*) AS n FROM sys.objects WHERE is_ms_shipped=0').n -eq 0){
  [void][Reflection.Assembly]::LoadFrom("$web\bin\N6_QLKHO.dll")
  $hashes=@{
   '@QuanLyHash'=Read-N6Hash 'quanly.demo'
   '@NhanVienHash'=Read-N6Hash 'nhanvien.demo'
  }
  Invoke-LabSql ([IO.File]::ReadAllText("$root\Database\N6_KhoiTao.sql")) -hashes $hashes
 }
 $schema=Invoke-LabSql "SELECT (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0) AS nt,(SELECT COUNT(*) FROM sys.foreign_keys) AS nf,(SELECT COUNT(*) FROM sys.extended_properties WHERE class=0 AND name=N'N6_Demo' AND CONVERT(nvarchar(10),value)='3') AS mark"
 if($schema.nt -ne 12 -or $schema.nf -ne 13 -or $schema.mark -ne 1){throw 'CSDL không đúng bộ demo. Không sửa dữ liệu hiện có.'}
 if($builder.DataSource -ne $server){
  $dbSetting.connectionString="Data Source=$server;Initial Catalog=$target;Integrated Security=True;MultipleActiveResultSets=True"
  $profile.Save("$web\Web.config")
 }
 [void][IO.Directory]::CreateDirectory("$web\App_Data")
 Write-Host "CSDL $target đã sẵn sàng (12 bảng, 13 khóa ngoại). Không nạp lại dữ liệu đã có."
}
function Get-N6Site {
 if(!(Test-Path -LiteralPath $pidFile)){return}
 $num=[int](Get-Content -LiteralPath $pidFile -Raw)
 $proc=Get-CimInstance Win32_Process -Filter "ProcessId=$num" -ErrorAction Stop
 if($proc -and $proc.Name -eq 'iisexpress.exe' -and $proc.CommandLine.Contains('/path:"'+$web+'"')){return $proc}
}
function Stop-N6Site {
 $proc=Get-N6Site
 if($proc){Stop-Process -Id $proc.ProcessId;Wait-Process -Id $proc.ProcessId -ErrorAction SilentlyContinue}
 if(Test-Path -LiteralPath $pidFile){Remove-Item -LiteralPath $pidFile}
}
function Start-N6Site {
 $url="http://localhost:$Port/Login.aspx"
 $proc=Get-N6Site
 if($proc){
  if($proc.CommandLine -match '/port:(\d+)'){$url="http://localhost:$($Matches[1])/Login.aspx"}
 }else{
  if([Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners().Port -contains $Port){throw "Cổng $Port đang được dùng. Chạy .\N6.ps1 Start -Port 52128"}
  $started=Start-Process $webExe -ArgumentList ('/path:"{0}" /port:{1} /systray:false' -f $web,$Port) -WindowStyle Hidden -PassThru
  Set-Content -LiteralPath $pidFile -Value $started.Id -Encoding Ascii
  try{
   $ready=$false
   for($i=0;$i -lt 18;$i++){
    if($started.HasExited){break}
    try{
     $page=Invoke-WebRequest -UseBasicParsing -Uri $url -TimeoutSec 25
     if($page.StatusCode -eq 200 -and $page.Content.Contains('txtTenDangNhap')){$ready=$true;break}
    }catch{if($_.Exception.Response){break}}
    Start-Sleep -Milliseconds 600
   }
   if(!$ready -or $started.HasExited){throw 'Không mở được trang đăng nhập. Kiểm tra IIS Express, .NET, quyền chạy tệp và cổng.'}
  }catch{Stop-N6Site;throw}
 }
 Write-Host "Mở $url"
 Write-Host 'Đăng nhập quanly.demo hoặc nhanvien.demo bằng mật khẩu đã đặt. Khi xong, chạy 04_Dung.bat.'
 if(!$NoBrowser){Start-Process $url}
}
try{
 if($Action -eq 'Publish'){Publish-N6}
 elseif($Action -eq 'Stop'){
  Stop-N6Site
  if($dbExe -and (Test-N6Instance)){
   Test-N6Owner
   [System.Data.SqlClient.SqlConnection]::ClearAllPools()
   & $dbExe stop $instance
   if($LASTEXITCODE){throw 'Hãy đóng kết nối thử trong Visual Studio hoặc SSMS rồi dừng lại.'}
  }
  Write-Host 'Đã dừng bộ thử. Dữ liệu được giữ nguyên.'
 }else{
  Test-N6Setup
  if($Action -ne 'Check'){Initialize-N6}
  if($Action -eq 'Start'){Start-N6Site}
  if($Action -eq 'Backup'){. "$root\Database\XuLySaoLuu.ps1"}
 }
} catch {Write-Host ("LỖI: "+$_.Exception.Message) -ForegroundColor Red;exit 1}
finally{[System.Data.SqlClient.SqlConnection]::ClearAllPools()}
