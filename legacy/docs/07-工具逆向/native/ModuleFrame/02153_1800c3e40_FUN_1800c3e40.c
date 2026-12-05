
undefined1 FUN_1800c3e40(longlong param_1,int param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  
  if ((*(char *)(param_1 + 0x88) == '\0') && (*(longlong *)(param_1 + 0x80) != 0)) {
    cVar1 = FUN_18001dbc0(3);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,3,"[%s@%d] PathResolver has not finished initializetion",
                    "CModulePathResolver::WaitLoaded",0x7f);
    }
    iVar2 = FUN_1800da550(*(undefined8 *)(param_1 + 0x80),(longlong)param_2);
    if (iVar2 != 0) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        FUN_180015b40(uVar3,4,"[%s@%d] PathResolver initialize timeout %dms",
                      "CModulePathResolver::WaitLoaded",0x82,param_2);
      }
    }
    return *(undefined1 *)(param_1 + 0x88);
  }
  return *(undefined1 *)(param_1 + 0x88);
}

