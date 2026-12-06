
undefined8 FUN_180045da0(longlong param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  
  if ((*(longlong *)(param_1 + 0x410) != 0) && (*(longlong *)(param_1 + 0x418) != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,2,"[%s@%d] User canceled export group operation",
                    "CControlDelegate::CancelExportGroupData",0x619);
    }
    BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x410));
    if (BVar2 == 0) {
      GetLastError();
    }
    DVar3 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x418),2000);
    if ((DVar3 & 0xffffff7f) != 0) {
      if (DVar3 != 0x102) {
        DVar3 = GetLastError();
        if (DVar3 == 0) goto LAB_180045e7d;
      }
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Wait for canceling export group operation to finish time out"
                      ,"CControlDelegate::CancelExportGroupData",0x61e);
      }
      return 0xe0000009;
    }
  }
LAB_180045e7d:
  FUN_18006d490(param_1);
  return 0;
}

