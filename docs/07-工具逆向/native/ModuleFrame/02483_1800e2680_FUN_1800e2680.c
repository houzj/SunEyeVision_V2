
void FUN_1800e2680(longlong param_1)

{
  double dVar1;
  char cVar2;
  BOOL BVar3;
  undefined8 uVar4;
  int iVar5;
  LARGE_INTEGER local_res10;
  LARGE_INTEGER local_res18 [2];
  
  if (DAT_1802b2298 != 0) {
    BVar3 = QueryPerformanceFrequency(local_res18);
    dVar1 = 0.0;
    if ((BVar3 != 0) && (BVar3 = QueryPerformanceCounter(&local_res10), dVar1 = 0.0, BVar3 != 0)) {
      dVar1 = ((double)local_res10.QuadPart / (double)local_res18[0].QuadPart) * DAT_18023a738;
    }
    dVar1 = dVar1 - *(double *)(param_1 + 0x1d8);
    iVar5 = DAT_1802b2298 - (int)dVar1;
    if ((0 < iVar5) && (iVar5 <= DAT_1802b2298)) {
      FUN_1800da550(*(undefined8 *)(param_1 + 0x90),(longlong)iVar5);
    }
    cVar2 = FUN_18001dbc0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,1,"[%s@%d] Current interval time is %lf, delay time is %d",
                    "CProcedure::GlobalDelayProcess",0x550,dVar1,DAT_1802b2298);
    }
  }
  return;
}

