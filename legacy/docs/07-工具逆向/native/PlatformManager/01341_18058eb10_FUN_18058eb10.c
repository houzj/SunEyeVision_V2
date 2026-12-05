
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058eb10(short *param_1,int param_2)

{
  short sVar1;
  short sVar2;
  char cVar3;
  int iVar4;
  longlong lVar5;
  undefined8 uVar6;
  short *psVar7;
  undefined1 auStack_288 [32];
  undefined4 uStack_268;
  int iStack_260;
  undefined4 auStack_258 [2];
  int iStack_250;
  short asStack_22c [266];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_288;
  if ((param_1 == (short *)0x0) || (param_2 == -1)) {
    cVar3 = FUN_18057a5b0(3);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_268 = 0x446;
      iStack_260 = param_2;
      FUN_18057a4b0(uVar6,3,&UNK_1807cacb8,&UNK_1807caca0);
    }
  }
  else {
    lVar5 = CreateToolhelp32Snapshot(2);
    if (lVar5 == -1) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        iVar4 = GetLastError();
        uVar6 = FUN_18057a310();
        uStack_268 = 0x44e;
        iStack_260 = iVar4;
        FUN_18057a4b0(uVar6,4,&UNK_1807cac68,&UNK_1807caca0);
      }
    }
    else {
      auStack_258[0] = 0x238;
      iVar4 = Process32FirstW(lVar5,auStack_258);
      while (iVar4 != 0) {
        psVar7 = param_1;
        do {
          sVar1 = *psVar7;
          sVar2 = *(short *)((longlong)psVar7 + ((longlong)asStack_22c - (longlong)param_1));
          if (sVar1 != sVar2) break;
          psVar7 = psVar7 + 1;
        } while (sVar2 != 0);
        if ((sVar1 == sVar2) && (param_2 == iStack_250)) {
          uVar6 = OpenProcess(1);
          TerminateProcess(uVar6,0);
          CloseHandle(uVar6);
          break;
        }
        iVar4 = Process32NextW(lVar5,auStack_258);
      }
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_288);
  return;
}

