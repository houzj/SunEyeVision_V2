
undefined8 FUN_1800aa720(undefined8 *param_1)

{
  longlong lVar1;
  char cVar2;
  BOOL BVar3;
  int iVar4;
  undefined8 uVar5;
  longlong local_28;
  undefined8 uStack_20;
  
  if ((HANDLE)*param_1 != (HANDLE)0x0) {
    BVar3 = SetEvent((HANDLE)*param_1);
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  lVar1 = param_1[1];
  uVar5 = param_1[2];
  if (lVar1 != 0) {
    local_28 = lVar1;
    uStack_20 = uVar5;
    iVar4 = FUN_1801e47a0(&local_28,0);
    if (iVar4 != 3) {
      local_28 = lVar1;
      uStack_20 = uVar5;
      iVar4 = FUN_1801e4350(&local_28,0);
      if (iVar4 != 0) {
        cVar2 = FUN_18001dbc0(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_18001db50();
          FUN_180015b40(uVar5,4,"[%s@%d] Wait for thread to exit failed, return code: %d",
                        "CLogLevelWatcher::Stop",0x53,iVar4);
        }
      }
    }
  }
  cVar2 = FUN_18001dbc0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,2,"[%s@%d] Watch log level thread exit normally","CLogLevelWatcher::Stop",
                  0x56);
  }
  return 0;
}

