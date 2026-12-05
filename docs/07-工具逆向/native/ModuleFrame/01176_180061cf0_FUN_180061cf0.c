
undefined8 FUN_180061cf0(longlong param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  
  if ((*(longlong *)(param_1 + 0x480) != 0) && (*(longlong *)(param_1 + 0x488) != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,2,"[%s@%d] User canceled import procedure operation",
                    "CControlDelegate::CancelImportProcedureData",0x1865);
    }
    BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x480));
    if (BVar2 == 0) {
      GetLastError();
    }
    DVar3 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x488),2000);
    if ((DVar3 & 0xffffff7f) != 0) {
      if (DVar3 == 0x102) {
LAB_180061d8c:
        cVar1 = FUN_18001dbc0(4);
        if (cVar1 != '\0') {
          uVar4 = FUN_18001db50();
          FUN_180015b40(uVar4,4,
                        "[%s@%d] Wait for canceling import procedure operation to finish time out",
                        "CControlDelegate::CancelImportProcedureData",0x186a);
        }
        return 0xe0000009;
      }
      DVar3 = GetLastError();
      if (DVar3 != 0) goto LAB_180061d8c;
    }
    FUN_180065570(param_1);
  }
  return 0;
}

