
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058ecb0(longlong param_1,int param_2)

{
  char cVar1;
  undefined4 uVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_288 [32];
  undefined4 uStack_268;
  undefined4 uStack_260;
  undefined4 uStack_258;
  undefined1 auStack_254 [4];
  int iStack_250;
  undefined1 auStack_22c [532];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_288;
  if (param_2 == -1) {
    cVar1 = FUN_18057a5b0(3);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_268 = 0x506;
      FUN_18057a4b0(uVar4,3,&UNK_1807cad28,&UNK_1807cad18);
    }
  }
  else if (param_1 != 0) {
    func_0x000180746610(auStack_254,0,0x234);
    uStack_258 = 0x238;
    lVar5 = CreateToolhelp32Snapshot(2);
    if (lVar5 == -1) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = GetLastError();
        uVar4 = FUN_18057a310();
        uStack_268 = 0x51a;
        uStack_260 = uVar2;
        FUN_18057a4b0(uVar4,4,&UNK_1807cac68,&UNK_1807cad18);
      }
    }
    else {
      iVar3 = Process32FirstW(lVar5,&uStack_258);
      if (iVar3 == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar2 = GetLastError();
          uVar4 = FUN_18057a310();
          uStack_268 = 0x520;
          uStack_260 = uVar2;
          FUN_18057a4b0(uVar4,4,&UNK_1807cacf0,&UNK_1807cad18);
        }
      }
      else {
        do {
          iVar3 = _wcsicmp(auStack_22c,param_1);
          if ((iVar3 == 0) && (param_2 == iStack_250)) break;
          iVar3 = Process32NextW(lVar5,&uStack_258);
        } while (iVar3 != 0);
      }
      CloseHandle(lVar5);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_288);
  return;
}

