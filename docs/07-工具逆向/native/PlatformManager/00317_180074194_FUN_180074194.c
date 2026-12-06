
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180074194(undefined8 param_1)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  undefined1 auStack_268 [23];
  char acStack_251 [9];
  char acStack_248 [272];
  char acStack_138 [272];
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_268;
  lVar5 = 0;
  acStack_138[0] = '\0';
  func_0x000180746610(acStack_138 + 1,0,0x103);
  acStack_248[0] = '\0';
  func_0x000180746610(acStack_248 + 1,0,0x103);
  GetSystemDirectoryA(acStack_138,0x104);
  func_0x0001807466c4(acStack_138);
  iVar1 = func_0x00018074668e(acStack_138);
  lVar3 = GetModuleHandleA(param_1);
  if (lVar3 != 0) {
    GetModuleFileNameA(lVar3,acStack_248,0x104);
    iVar2 = func_0x00018074668e(acStack_248);
    lVar3 = (longlong)iVar2;
    iVar4 = 0;
    if (iVar2 != 0) {
      do {
        iVar4 = iVar2;
        if (acStack_248[lVar3] == '\\') break;
        iVar4 = iVar4 + -1;
        lVar3 = lVar3 + -1;
        iVar2 = iVar4;
      } while (lVar3 != 0);
    }
    acStack_248[iVar4] = '\0';
    if (iVar1 <= iVar4) {
      func_0x0001807466c4(acStack_248);
      lVar3 = lVar5;
      if (0 < iVar1) {
        do {
          if (acStack_248[lVar3] != acStack_138[lVar3]) {
            if (0xb < iVar4) {
              goto code_r0x0001800742ac;
            }
            break;
          }
          lVar3 = lVar3 + 1;
        } while (lVar3 < iVar1);
      }
    }
  }
  goto code_r0x0001800742c5;
  while (lVar5 = lVar5 + 1, lVar5 < 10) {
code_r0x0001800742ac:
    if ((&UNK_180778440 + lVar5)[(longlong)(&stack0xfffffffe7f88796f + iVar4)] !=
        (&UNK_180778440)[lVar5]) break;
  }
code_r0x0001800742c5:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_268);
  return;
}

