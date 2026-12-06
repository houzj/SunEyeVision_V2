
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058c800(undefined8 *param_1)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined2 *puVar7;
  undefined2 *puVar8;
  ulonglong uVar9;
  undefined1 auStack_468 [32];
  undefined4 uStack_448;
  undefined4 uStack_440;
  undefined2 uStack_438;
  undefined1 auStack_436 [526];
  short sStack_228;
  undefined1 auStack_226 [526];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_468;
  uVar9 = 0;
  param_1[2] = 0;
  puVar5 = param_1;
  if (7 < (ulonglong)param_1[3]) {
    puVar5 = (undefined8 *)*param_1;
  }
  *(undefined2 *)puVar5 = 0;
  uStack_438 = 0;
  func_0x000180746610(auStack_436,0,0x206);
  iVar3 = GetModuleFileNameW(0,&uStack_438,0x104);
  if (iVar3 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = GetLastError();
      uVar6 = FUN_18057a310();
      uStack_448 = 0x82;
      uStack_440 = uVar4;
      FUN_18057a4b0(uVar6,4,&UNK_1807ca690,&UNK_1807ca670);
    }
  }
  else {
    puVar7 = (undefined2 *)wcsrchr(&uStack_438,0x2e);
    if (puVar7 == (undefined2 *)0x0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_448 = 0x89;
        FUN_18057a4b0(uVar6,4,&UNK_1807ca6d8,&UNK_1807ca670);
      }
    }
    else {
      puVar8 = (undefined2 *)wcsrchr(&uStack_438,0x5c);
      if ((puVar8 == (undefined2 *)0x0) &&
         (puVar8 = (undefined2 *)wcsrchr(&uStack_438,0x2f), puVar8 == (undefined2 *)0x0)) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_448 = 0x92;
          FUN_18057a4b0(uVar6,4,&UNK_1807ca708,&UNK_1807ca670);
        }
      }
      else {
        sStack_228 = 0;
        func_0x000180746610(auStack_226,0,0x206);
        uVar1 = uVar9;
        while (puVar8 = puVar8 + 1, puVar8 != puVar7) {
          if (0x103 < (uint)uVar1) goto DAT_18058ca0f;
          *(undefined2 *)(auStack_226 + uVar1 * 2 + -2) = *puVar8;
          uVar1 = (ulonglong)((uint)uVar1 + 1);
        }
        if (sStack_228 != 0) {
          uVar9 = 0xffffffffffffffff;
          do {
            uVar9 = uVar9 + 1;
          } while (*(short *)(auStack_226 + uVar9 * 2 + -2) != 0);
        }
        FUN_180582c10(param_1,&sStack_228,uVar9);
      }
    }
  }
DAT_18058ca0f:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_468);
  return;
}

