
undefined4 FUN_18004dcc0(LARGE_INTEGER param_1)

{
  double dVar1;
  double dVar2;
  char cVar3;
  BOOL BVar4;
  int iVar5;
  undefined8 uVar6;
  undefined4 uVar7;
  LARGE_INTEGER local_res8;
  LARGE_INTEGER local_res10;
  
  local_res8 = param_1;
  BVar4 = QueryPerformanceFrequency(&local_res10);
  dVar2 = 0.0;
  if ((BVar4 != 0) && (BVar4 = QueryPerformanceCounter(&local_res8), dVar2 = 0.0, BVar4 != 0)) {
    dVar2 = ((double)local_res8.QuadPart / (double)local_res10.QuadPart) * DAT_18023a738;
  }
  if ((DAT_1802b4608 & 1) == 0) {
    DAT_1802b4608 = DAT_1802b4608 | 1;
    FUN_18015b740();
    atexit(FUN_1802037f0);
  }
  iVar5 = FUN_18015c120();
  BVar4 = QueryPerformanceFrequency(&local_res10);
  dVar1 = 0.0;
  if ((BVar4 != 0) && (BVar4 = QueryPerformanceCounter(&local_res8), dVar1 = 0.0, BVar4 != 0)) {
    dVar1 = ((double)local_res8.QuadPart / (double)local_res10.QuadPart) * DAT_18023a738;
  }
  uVar7 = 0;
  if (iVar5 != 0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18001db50();
      FUN_180015b40(uVar6,4,"[%s@%d] Call #HZIP Uncompress# failed",
                    "CControlDelegate::UnZipModuleData",0xb64);
    }
    uVar7 = 0xe0000206;
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    uVar6 = FUN_18001db50();
    FUN_180015b40(uVar6,2,"[%s@%d] [time]Uncompress operation used %.3f ms",
                  "CControlDelegate::UnZipModuleData",0xb68,dVar1 - dVar2);
  }
  return uVar7;
}

