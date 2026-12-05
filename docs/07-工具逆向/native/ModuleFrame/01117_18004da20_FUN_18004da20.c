
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18004da20(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  double dVar1;
  double dVar2;
  char cVar3;
  BOOL BVar4;
  int iVar5;
  FILE *_File;
  undefined8 uVar6;
  undefined1 auStack_488 [32];
  undefined8 *local_468;
  wchar_t *local_460;
  LARGE_INTEGER local_458;
  LARGE_INTEGER local_450;
  undefined8 local_448;
  wchar_t local_438;
  undefined1 local_436 [1022];
  ulonglong local_38;
  
  local_448 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_488;
  local_438 = L'\0';
  memset(local_436,0,0x3fe);
  local_468 = param_2;
  if (7 < (ulonglong)param_2[3]) {
    local_468 = (undefined8 *)*param_2;
  }
  local_460 = L"vm_flag.mdata";
  _snwprintf_s(&local_438,0x200,0xffffffffffffffff,L"%s/%s");
  _File = _wfopen(&local_438,L"wb");
  if (_File == (FILE *)0x0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18001db50();
      local_468 = (undefined8 *)CONCAT44(local_468._4_4_,0xb46);
      FUN_180015b40(uVar6,4,"[%s@%d] Create flag file failed, ignore it",
                    "CControlDelegate::ZipModuleData");
    }
  }
  else {
    fwrite("This flag file only indicates the solution file is produced by vm frame module.",1,0x4f,
           _File);
    fflush(_File);
    fclose(_File);
  }
  BVar4 = QueryPerformanceFrequency(&local_458);
  dVar2 = 0.0;
  if ((BVar4 != 0) && (BVar4 = QueryPerformanceCounter(&local_450), dVar2 = 0.0, BVar4 != 0)) {
    dVar2 = ((double)local_450.QuadPart / (double)local_458.QuadPart) * DAT_18023a738;
  }
  if (7 < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  if (7 < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  if ((DAT_1802b4608 & 1) == 0) {
    DAT_1802b4608 = DAT_1802b4608 | 1;
    FUN_18015b740();
    atexit(FUN_1802037f0);
  }
  local_468 = param_3;
  iVar5 = FUN_18015b7d0(&DAT_1802b4610,param_2);
  if (iVar5 == 0) {
    BVar4 = QueryPerformanceFrequency(&local_450);
    dVar1 = 0.0;
    if ((BVar4 != 0) && (BVar4 = QueryPerformanceCounter(&local_458), dVar1 = 0.0, BVar4 != 0)) {
      dVar1 = ((double)local_458.QuadPart / (double)local_450.QuadPart) * DAT_18023a738;
    }
    cVar3 = FUN_18001dbc0(2);
    if (cVar3 != '\0') {
      uVar6 = FUN_18001db50();
      local_468 = (undefined8 *)CONCAT44(local_468._4_4_,0xb54);
      local_460 = (wchar_t *)(dVar1 - dVar2);
      FUN_180015b40(uVar6,2,"[%s@%d] [time]Compress operation used %.3f ms",
                    "CControlDelegate::ZipModuleData");
    }
    uVar6 = 0;
  }
  else {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18001db50();
      local_468 = (undefined8 *)CONCAT44(local_468._4_4_,0xb4e);
      FUN_180015b40(uVar6,4,"[%s@%d] Call #HZIP Compress# failed","CControlDelegate::ZipModuleData")
      ;
    }
    uVar6 = 0xe0000205;
  }
  return uVar6;
}

