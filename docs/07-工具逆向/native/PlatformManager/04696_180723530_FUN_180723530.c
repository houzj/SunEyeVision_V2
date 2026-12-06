
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180723530(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  char *pcVar5;
  undefined1 auStack_88 [32];
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (*(int *)(param_1 + 0x28) == 3) {
    if (1 < *(ulonglong *)(param_1 + 0x40)) {
      uVar1 = *(ulonglong *)(param_1 + 0x48);
      if (uVar1 < 0x10) {
        pcVar5 = (char *)(param_1 + 0x30);
      }
      else {
        pcVar5 = *(char **)(param_1 + 0x30);
      }
      if (*pcVar5 == '0') {
        if (uVar1 < 0x10) {
          lVar4 = param_1 + 0x30;
        }
        else {
          lVar4 = *(longlong *)(param_1 + 0x30);
        }
        if (*(char *)(lVar4 + 1) != 'x') {
          if (uVar1 < 0x10) {
            lVar4 = param_1 + 0x30;
          }
          else {
            lVar4 = *(longlong *)(param_1 + 0x30);
          }
          if (*(char *)(lVar4 + 1) != 'X') goto code_r0x0001807235f4;
        }
code_r0x00018072363f:
        uVar3 = FUN_1805fb7b0(&uStack_60,&UNK_1807707c0,param_1 + 0x30);
        FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3)
        ;
        goto code_r0x000180723588;
      }
code_r0x0001807235f4:
      if (1 < *(ulonglong *)(param_1 + 0x40)) {
        uVar1 = *(ulonglong *)(param_1 + 0x48);
        if (uVar1 < 0x10) {
          pcVar5 = (char *)(param_1 + 0x30);
        }
        else {
          pcVar5 = *(char **)(param_1 + 0x30);
        }
        if (*pcVar5 == '0') {
          if (uVar1 < 0x10) {
            lVar4 = param_1 + 0x30;
          }
          else {
            lVar4 = *(longlong *)(param_1 + 0x30);
          }
          if ('/' < *(char *)(lVar4 + 1)) {
            if (uVar1 < 0x10) {
              lVar4 = param_1 + 0x30;
            }
            else {
              lVar4 = *(longlong *)(param_1 + 0x30);
            }
            if (*(char *)(lVar4 + 1) < '8') goto code_r0x00018072363f;
          }
        }
      }
    }
    cVar2 = FUN_18072a3c0(param_1 + 0x30,param_3,param_2);
    if (cVar2 == '\0') {
      uVar3 = FUN_1805fb7b0(auStack_40,&UNK_1807707a8,param_1 + 0x30);
      uVar3 = FUN_180583260(&uStack_60,uVar3,&UNK_180765800);
      FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3);
      if (0xf < uStack_48) {
        func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
      }
      uStack_48 = 0xf;
      uStack_50 = 0;
      uStack_60 = 0;
      if (0xf < uStack_28) {
        func_0x000180745cac(auStack_40[0]);
      }
    }
    else {
      FUN_180729cb0(param_1 + 0x28);
    }
  }
  else {
    uVar3 = FUN_1805fb7b0(&uStack_60,&UNK_180770790,param_1 + 0x30);
    FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3);
code_r0x000180723588:
    if (0xf < uStack_48) {
      func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

