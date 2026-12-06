
undefined8 FUN_1800474b0(longlong param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  
  if ((*(longlong *)(param_1 + 0x10) != 0) && (*(longlong *)(param_1 + 0x18) != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,2,"[%s@%d] User canceled save solution operation",
                    "CControlDelegate::CancelSaveSolution",0x716);
    }
    BVar2 = SetEvent(*(HANDLE *)(param_1 + 0x10));
    if (BVar2 == 0) {
      GetLastError();
    }
    DVar3 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x18),2000);
    if ((DVar3 & 0xffffff7f) != 0) {
      if ((DVar3 != 0x102) && (DVar3 = GetLastError(), DVar3 == 0)) {
        return 0;
      }
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,
                      "[%s@%d] Wait for canceling save solution operation to finish time out",
                      "CControlDelegate::CancelSaveSolution",0x71b);
      }
      return 0xe0000009;
    }
  }
  return 0;
}

