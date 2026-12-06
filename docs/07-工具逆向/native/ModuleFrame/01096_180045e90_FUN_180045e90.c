
undefined8 FUN_180045e90(longlong param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  
  if ((*(longlong *)(param_1 + 0x400) != 0) && (*(longlong *)(param_1 + 0x408) != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,2,"[%s@%d] User canceled import group operation",
                    "CControlDelegate::CancelImportGroupData",0x62d);
    }
    BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x400));
    if (BVar2 == 0) {
      GetLastError();
    }
    DVar3 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x408),2000);
    if ((DVar3 & 0xffffff7f) != 0) {
      if ((DVar3 != 0x102) && (DVar3 = GetLastError(), DVar3 == 0)) {
        return 0;
      }
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Wait for canceling import group operation to finish time out"
                      ,"CControlDelegate::CancelImportGroupData",0x632);
      }
      return 0xe0000009;
    }
  }
  return 0;
}

