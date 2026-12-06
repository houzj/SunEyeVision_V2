
undefined4 FUN_180108980(longlong param_1)

{
  undefined8 uVar1;
  char cVar2;
  int iVar3;
  HANDLE pvVar4;
  undefined1 local_28 [16];
  undefined8 local_18;
  undefined8 local_10;
  
  local_10 = 0xf;
  local_18 = 0;
  local_28[0] = 0;
  FUN_180006300(local_28,"#Global#",8);
  iVar3 = FUN_180108b00(param_1,10999,local_28);
  if (iVar3 == 0) {
    local_10 = 0xf;
    local_18 = 0;
    local_28[0] = 0;
    FUN_180006300(local_28,"#ProcedureThatGroupBelongTo#",0x1c);
    iVar3 = FUN_180108b00(param_1,100000,local_28);
    if (iVar3 == 0) {
      pvVar4 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,1,(LPCWSTR)0x0);
      *(HANDLE *)(param_1 + 0x148) = pvVar4;
      if (pvVar4 != (HANDLE)0x0) {
        return 1;
      }
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar1 = FUN_18001db50();
        FUN_180015b40(uVar1,4,"[%s@%d] Create add module event failed","CTopoDataMgr::Init",0x2f);
        return 0;
      }
    }
    else {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar1 = FUN_18001db50();
        FUN_180015b40(uVar1,4,
                      "[%s@%d] Create procedure for groups failed, it should exist by default",
                      "CTopoDataMgr::Init",0x28);
        return 0;
      }
    }
  }
  else {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar1 = FUN_18001db50();
      FUN_180015b40(uVar1,4,"[%s@%d] Create global procedure failed, it should exist by default",
                    "CTopoDataMgr::Init",0x22);
    }
  }
  return 0;
}

