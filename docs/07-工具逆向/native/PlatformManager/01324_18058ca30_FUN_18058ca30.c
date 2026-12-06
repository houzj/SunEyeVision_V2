
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058ca30(undefined8 param_1)

{
  int iVar1;
  undefined4 uVar2;
  undefined2 *puVar3;
  longlong lVar4;
  undefined1 auStack_248 [32];
  short sStack_228;
  undefined1 auStack_226 [526];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_248;
  lVar4 = 0;
  sStack_228 = 0;
  func_0x000180746610(auStack_226,0,0x206);
  iVar1 = GetModuleFileNameW(0,&sStack_228,0x104);
  if (iVar1 == 0) {
    uVar2 = GetLastError();
    printf(&UNK_1807ca738,uVar2);
  }
  else {
    puVar3 = (undefined2 *)wcsrchr(&sStack_228,0x5c);
    if (puVar3 == (undefined2 *)0x0) {
      puVar3 = (undefined2 *)wcsrchr(&sStack_228,0x2f);
      if (puVar3 == (undefined2 *)0x0) {
        printf(&UNK_1807ca778);
        goto code_r0x00018058cb0c;
      }
    }
    *puVar3 = 0;
    if (sStack_228 != 0) {
      lVar4 = -1;
      do {
        lVar4 = lVar4 + 1;
      } while (*(short *)(auStack_226 + lVar4 * 2 + -2) != 0);
    }
    FUN_180582c10(param_1,&sStack_228,lVar4);
  }
code_r0x00018058cb0c:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_248);
  return;
}

