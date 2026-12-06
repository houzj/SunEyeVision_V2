
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058e0f0(short *param_1)

{
  short sVar1;
  char cVar2;
  int iVar3;
  ulonglong uVar4;
  undefined2 *puVar5;
  undefined8 uVar6;
  short *psVar7;
  undefined1 auStack_258 [32];
  undefined4 uStack_238;
  short sStack_228;
  undefined1 auStack_226 [526];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_258;
  if (param_1 != (short *)0x0) {
    uVar4 = 0xffffffffffffffff;
    do {
      uVar4 = uVar4 + 1;
    } while (param_1[uVar4] != 0);
    if (uVar4 < 0x104) {
      iVar3 = CreateDirectoryW(param_1,0);
      if (((iVar3 == 0) && (iVar3 = GetLastError(), iVar3 != 0xb7)) && (iVar3 == 3)) {
        sStack_228 = 0;
        func_0x000180746610(auStack_226,0,0x206);
        psVar7 = param_1;
        do {
          sVar1 = *psVar7;
          psVar7 = psVar7 + 1;
          *(short *)(auStack_226 + (-4 - (longlong)param_1) + (longlong)psVar7) = sVar1;
        } while (sVar1 != 0);
        puVar5 = (undefined2 *)wcsrchr(&sStack_228,0x5c);
        if (puVar5 != (undefined2 *)0x0) {
          *puVar5 = 0;
          cVar2 = FUN_18058e0f0(&sStack_228);
          if ((cVar2 != '\0') && (iVar3 = CreateDirectoryW(param_1,0), iVar3 == 0)) {
            GetLastError();
          }
        }
      }
      goto DAT_18058e1ed;
    }
  }
  cVar2 = FUN_18057a5b0(4);
  if (cVar2 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_238 = 0x2dc;
    FUN_18057a4b0(uVar6,4,&UNK_1807ca960,&UNK_1807ca958);
  }
DAT_18058e1ed:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_258);
  return;
}

