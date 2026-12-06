
undefined8 FUN_1800473d0(longlong *param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  
  if ((*param_1 != 0) && (param_1[1] != 0)) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,2,"[%s@%d] User canceled load solution operation",
                    "CControlDelegate::CancelLoadSolution",0x704);
    }
    BVar2 = SetEvent((HANDLE)*param_1);
    if (BVar2 == 0) {
      GetLastError();
    }
    DVar3 = WaitForSingleObject((HANDLE)param_1[1],2000);
    if ((DVar3 & 0xffffff7f) != 0) {
      if ((DVar3 != 0x102) && (DVar3 = GetLastError(), DVar3 == 0)) {
        return 0;
      }
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,
                      "[%s@%d] Wait for canceling load solution operation to finish time out",
                      "CControlDelegate::CancelLoadSolution",0x709);
      }
      return 0xe0000009;
    }
  }
  return 0;
}

