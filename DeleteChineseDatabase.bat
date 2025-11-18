@echo off
chcp 65001 >nul
echo ========================================
echo 删除语文数据库脚本
echo ========================================
echo.

set "DB_DIR=%LOCALAPPDATA%\User Name\com.smartedu.app\Data\Databases"

echo 数据库目录: %DB_DIR%
echo.

if exist "%DB_DIR%\chinese.db" (
    echo 正在删除 chinese.db...
    del /F /Q "%DB_DIR%\chinese.db"
    echo ✓ chinese.db 已删除
) else (
    echo × chinese.db 不存在
)

if exist "%DB_DIR%\chinese.db-shm" (
    echo 正在删除 chinese.db-shm...
    del /F /Q "%DB_DIR%\chinese.db-shm"
    echo ✓ chinese.db-shm 已删除
) else (
    echo × chinese.db-shm 不存在
)

if exist "%DB_DIR%\chinese.db-wal" (
    echo 正在删除 chinese.db-wal...
    del /F /Q "%DB_DIR%\chinese.db-wal"
    echo ✓ chinese.db-wal 已删除
) else (
    echo × chinese.db-wal 不存在
)

echo.
echo ========================================
echo 删除完成！现在可以重新运行程序了
echo ========================================
echo.
pause
