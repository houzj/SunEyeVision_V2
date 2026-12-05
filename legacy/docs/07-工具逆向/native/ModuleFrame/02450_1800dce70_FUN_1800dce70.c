
void FUN_1800dce70(longlong param_1)

{
  char cVar1;
  DWORD DVar2;
  undefined8 uVar3;
  
  DVar2 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x98),0xffffffff);
  if ((DVar2 & 0xffffff7f) != 0) {
    if (DVar2 == 0x102) {
      return;
    }
    DVar2 = GetLastError();
    if (DVar2 != 0) {
      return;
    }
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,2,"[%s@%d] Procedure %d work finish","CProcedure::WaitDoWorkFinish",0x8b,
                  *(undefined4 *)(param_1 + 0x50));
  }
  return;
}

