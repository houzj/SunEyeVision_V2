
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dd950(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined1 auStack_d8 [32];
  undefined *puStack_b8;
  undefined8 uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (*(char *)(param_2 + 0x44) != '\0') {
    cVar2 = FUN_1806ca340(*(undefined8 *)(*(longlong *)(param_2 + 0x50) + 8));
    if (cVar2 == '\0') {
      puStack_b8 = &UNK_180766868;
      FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,9);
    }
  }
  if (*(int *)(param_2 + 0x40) == 2) {
    puStack_b8 = &UNK_1807668a8;
    FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,9);
  }
  if (*(char *)(param_2 + 0x80) != '\0') {
    puStack_b8 = &UNK_1807668d8;
    FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,9);
  }
  if (((*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 8) &&
      (lVar1 = *(longlong *)(param_2 + 0x70), lVar1 != 0)) &&
     (*(int *)(*(longlong *)(lVar1 + 0x10) + 0x7c) != 3)) {
    uVar3 = FUN_1805fb7b0(auStack_40,&UNK_180766598,*(undefined8 *)(lVar1 + 8));
    uVar3 = FUN_180583260(&uStack_80,uVar3,&UNK_180766938);
    uVar3 = FUN_1806c0350(&uStack_a0,uVar3,*(undefined8 *)(*(longlong *)(param_2 + 0x50) + 8));
    puStack_b8 = (undefined *)FUN_180583260(&uStack_60,uVar3,&UNK_180766910);
    FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
    if (0xf < uStack_48) {
      func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
    }
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    if (0xf < uStack_88) {
      func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
    }
    uStack_88 = 0xf;
    uStack_90 = 0;
    uStack_a0 = 0;
    if (0xf < uStack_68) {
      func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
    }
    uStack_68 = 0xf;
    uStack_70 = 0;
    uStack_80 = 0;
    if (0xf < uStack_28) {
      func_0x000180745cac(auStack_40[0]);
    }
  }
  if (*(int *)(param_2 + 0x3c) == 10) {
    puStack_b8 = &UNK_180766968;
    FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_d8);
  return;
}

