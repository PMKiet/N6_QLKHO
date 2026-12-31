# Chạy trực tiếp tại máy SQL của phòng thử. Không nhận SQL, đường dẫn hoặc tên DB từ trang web.
if (!$state -or !$web -or $target -ne "N6_QLKHO_Demo"){throw "Dùng 05_XuLySaoLuu.bat"}
$jobs=Join-Path $web 'App_Data\N6Ops'
$job=Join-Path $jobs 'pending'
if(!(Test-Path -LiteralPath $job -PathType Leaf)){throw 'Chưa có yêu cầu.'}
$requestType=(Get-Content -LiteralPath $job -Raw).Trim()
$stamp=Get-Date -Format yyyyMMdd_HHmmssfff
$archive=$state
$base=Invoke-LabSql 'SELECT DB_NAME() AS [Name],(SELECT COUNT(*) FROM sys.tables) AS N'
if($base.Name -ne 'N6_QLKHO_Demo' -or $base.N -ne 12){throw 'Sai CSDL mẫu.'}
$lock=[IO.File]::Open((Join-Path $archive 'ops.lock'),[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::Write,[IO.FileShare]::None)
try{
 if(!(Test-Path -LiteralPath $job)){throw 'Yêu cầu đã được xử lý.'}
 if($requestType -ceq 'BACKUP'){
  $file="$archive\N6_$stamp.bak"
  if(Test-Path -LiteralPath $file){throw 'Đã có tệp cùng tên.'}
  Invoke-LabSql "BACKUP DATABASE [$target] TO DISK=N'$file' WITH COPY_ONLY, CHECKSUM"
  Invoke-LabSql "RESTORE VERIFYONLY FROM DISK=N'$file' WITH CHECKSUM" master
  $result="Đã sao lưu và xác minh tệp lúc $(Get-Date -Format 'HH:mm dd/MM/yyyy')."
  Set-Content -LiteralPath "$jobs\ready" -Value 'OK'
 }elseif($requestType -ceq 'RESTORE'){
  $latest=Get-ChildItem -LiteralPath $archive -File|Where-Object {$_.Name -match '^N6_[0-9]{8}_[0-9]{9}\.bak$'}|Sort-Object Name -Descending|Select-Object -First 1
  if(!$latest -or $latest.LinkType){throw 'Thiếu bản sao hợp lệ.'}
  $file=$latest.FullName
  $copy="N6_Restore_$stamp"
  $existing=Invoke-LabSql "SELECT COUNT(*) n FROM sys.databases WHERE name=N'$copy'" master
  if($existing.n -or (Test-Path "$archive\$copy.mdf") -or (Test-Path "$archive\${copy}_log.ldf")){throw 'Đích đã tồn tại.'}
  $meta=Invoke-LabSql "RESTORE HEADERONLY FROM DISK=N'$file'" master
  if($meta.DatabaseName -ne $target -or $meta.BackupType -ne 1){throw 'Sai nguồn bản sao.'}
  Invoke-LabSql "RESTORE DATABASE [$copy] FROM DISK=N'$file' WITH CHECKSUM, RECOVERY, MOVE N'N6Data' TO N'$archive\$copy.mdf', MOVE N'N6Log' TO N'$archive\${copy}_log.ldf'" master
  $summary=foreach($table in 'PhieuNhap','PhieuXuat','ChiTietPhieuNhap','ChiTietPhieuXuat','TonKho','ChiTietLoXuat','DonDatHang','ChiTietDonDatHang'){
   $info=Invoke-LabSql "SELECT '$table' AS [TableName],(SELECT COUNT(*) FROM dbo.[$table]) AS [Original],(SELECT COUNT(*) FROM [$copy].dbo.[$table]) AS [Restored],
   (SELECT COUNT(*) FROM (SELECT * FROM dbo.[$table] EXCEPT SELECT * FROM [$copy].dbo.[$table]) a) AS Missing,
   (SELECT COUNT(*) FROM (SELECT * FROM [$copy].dbo.[$table] EXCEPT SELECT * FROM dbo.[$table]) b) AS Extra"
   $info
  }
  $summary|Export-Csv "$state\Restore_$stamp.csv" -NoTypeInformation -Encoding utf8
  $summary|Format-Table
  if($summary|Where-Object {$_.Missing -or $_.Extra}){$result='Đã phục hồi. Dữ liệu có chênh lệch so với hiện tại. Xem biên bản đối chiếu.'}
  else{$result="Phục hồi thành công lúc $(Get-Date -Format 'HH:mm dd/MM/yyyy'). 8 bảng chứng từ, tồn kho và đơn hàng trùng khớp."}
  "Target: $copy"
 }else{throw 'Yêu cầu không hợp lệ.'}
 Set-Content -LiteralPath "$jobs\result.txt" -Value $result -Encoding utf8
 Move-Item -LiteralPath $job -Destination "$archive\job_$stamp.done"
 $result
}finally{$lock.Dispose()}
