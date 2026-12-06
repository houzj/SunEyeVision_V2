
undefined8 FUN_1800dd3c0(longlong param_1,char param_2)

{
  char cVar1;
  BOOL BVar2;
  int iVar3;
  undefined8 uVar4;
  
  if (*(char *)(param_1 + 0x1a8) != '\0') {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] Module in procedure[%d] is self running","CProcedure::StopRun",
                    0x110,*(undefined4 *)(param_1 + 0x50));
    }
    return 0xe0000300;
  }
  cVar1 = FUN_1800dd590();
  if (cVar1 == '\0') {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,2,"[%s@%d] Procedure is free, just report stopped status, procedureId=%d",
                    "CProcedure::StopRun",0x116,*(undefined4 *)(param_1 + 0x50));
    }
    FUN_1800de510(param_1,3,0,*(undefined4 *)(param_1 + 300));
    return 0;
  }
  BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x90));
  if (BVar2 == 0) {
    GetLastError();
  }
  BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x80));
  if (BVar2 == 0) {
    GetLastError();
  }
  *(undefined1 *)(param_1 + 0x7c) = 0;
  uVar4 = 3000;
  if (param_2 != '\0') {
    uVar4 = 0xffffffff;
  }
  iVar3 = FUN_1800da550(*(undefined8 *)(param_1 + 0x88),uVar4);
  if (iVar3 == 0x102) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] Wait for procedure to stop timeout, procedureId=%d",
                    "CProcedure::StopRun",0x120,*(undefined4 *)(param_1 + 0x50));
    }
    uVar4 = FUN_18008eb40();
    FUN_1800d90c0(uVar4,*(undefined4 *)(param_1 + 0x50));
    return 0xe0000300;
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar4 = FUN_18001db50();
    FUN_180015b40(uVar4,2,"[%s@%d] Procedure stopped normally, procedureId=%d","CProcedure::StopRun"
                  ,0x125,*(undefined4 *)(param_1 + 0x50));
  }
  return 0;
}

