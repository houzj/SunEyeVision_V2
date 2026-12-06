
undefined8 FUN_180061c00(longlong param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  
  if ((*(longlong *)(param_1 + 0x490) != 0) && (*(longlong *)(param_1 + 0x498) != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,2,"[%s@%d] User canceled export procedure operation",
                    "CControlDelegate::CancelExportProcedureData",0x1851);
    }
    BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x490));
    if (BVar2 == 0) {
      GetLastError();
    }
    DVar3 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x498),2000);
    if ((DVar3 & 0xffffff7f) != 0) {
      if (DVar3 != 0x102) {
        DVar3 = GetLastError();
        if (DVar3 == 0) goto LAB_180061cdd;
      }
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,
                      "[%s@%d] Wait for canceling export procedure operation to finish time out",
                      "CControlDelegate::CancelExportProcedureData",0x1856);
      }
      return 0xe0000009;
    }
  }
LAB_180061cdd:
  FUN_18006d400(param_1);
  return 0;
}

