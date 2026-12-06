
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806cefe0(longlong *param_1,longlong param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined1 auStack_78 [32];
  longlong lStack_58;
  undefined8 uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar2 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar3 = *(longlong *)(param_2 + 0x18);
  if (lVar3 == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x18);
  }
  else if (lVar3 != lVar2) {
    FUN_180577f30(lVar3,lVar2,0,0xffffffffffffffff);
  }
  lVar2 = param_1[7];
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
  *(int *)(param_2 + 0x20) = (int)lVar2;
  if ((char)param_1[4] != '\0') {
    lVar2 = param_1[5];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x100;
    lVar3 = *(longlong *)(param_2 + 0x48);
    if (lVar3 == lRam000000018085ce30) {
      FUN_180571410(param_2 + 0x48);
    }
    else if (lVar3 != lVar2) {
      FUN_180577f30(lVar3,lVar2,0,0xffffffffffffffff);
    }
  }
  lVar2 = param_1[8];
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 4;
  *(int *)(param_2 + 0x24) = (int)lVar2;
  uVar1 = *(undefined4 *)((longlong)param_1 + 0x3c);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 8;
  *(undefined4 *)(param_2 + 0x38) = uVar1;
  if (*(char *)((longlong)param_1 + 0x44) != '\0') {
    if (*(char *)(param_1[10] + 0x29) == '\0') {
      FUN_1806e50c0(param_2,&UNK_1807cfcb0);
    }
    uVar4 = *(undefined8 *)(param_1[10] + 8);
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x20;
    if (*(longlong *)(param_2 + 0x30) == lRam000000018085ce30) {
      FUN_180571410(param_2 + 0x30);
    }
    FUN_180581d00(*(undefined8 *)(param_2 + 0x30),uVar4,0,0xffffffffffffffff);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)((longlong)param_1 + 0x3c) * 4) == 10) {
    if (*(char *)(param_1[0xd] + 0x28) != '\0') {
      *(undefined4 *)(param_2 + 0x38) = 1;
      *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) & 0xfffffff7;
    }
    if (*(char *)(param_1[0xd] + 0x29) == '\0') {
      FUN_1806e53d0(param_2,&UNK_1807cfcb0);
    }
    lVar2 = param_1[0xd];
  }
  else {
    if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)((longlong)param_1 + 0x3c) * 4) != 8)
    goto code_r0x0001806cf184;
    if (*(char *)(param_1[0xe] + 0x29) == '\0') {
      FUN_1806e53d0(param_2,&UNK_1807cfcb0);
    }
    lVar2 = param_1[0xe];
  }
  uVar4 = *(undefined8 *)(lVar2 + 8);
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x10;
  if (*(longlong *)(param_2 + 0x28) == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x28);
  }
  FUN_180581d00(*(undefined8 *)(param_2 + 0x28),uVar4,0,0xffffffffffffffff);
code_r0x0001806cf184:
  if ((char)param_1[0x10] != '\0') {
    lVar3 = FUN_1806d3fb0(param_1,auStack_48,0);
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x40;
    lVar2 = *(longlong *)(param_2 + 0x40);
    if (lVar2 == lRam000000018085ce30) {
      FUN_180571410(param_2 + 0x40,lVar3);
    }
    else if (lVar2 != lVar3) {
      FUN_180577f30(lVar2,lVar3,0,0xffffffffffffffff);
    }
    if (0xf < uStack_30) {
      func_0x000180745cac(auStack_48[0]);
    }
  }
  lVar2 = param_1[0xb];
  if ((lVar2 != 0) && (*(char *)((longlong)param_1 + 0x44) == '\0')) {
    lVar3 = *(longlong *)(*(longlong *)(lVar2 + 0x10) + 0x40);
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x80;
    *(int *)(param_2 + 0x3c) = (int)((lVar2 - lVar3) / 0x30);
  }
  lVar2 = param_1[0xf];
  lVar3 = FUN_180718a40();
  if (lVar2 != lVar3) {
    lVar2 = param_1[0xf];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 0x200;
    if (*(longlong *)(param_2 + 0x50) == 0) {
      lStack_58 = func_0x000180745d1e(0x58);
      uVar4 = 0;
      if (lStack_58 != 0) {
        uVar4 = FUN_180706c10(lStack_58);
      }
      *(undefined8 *)(param_2 + 0x50) = uVar4;
    }
    FUN_18070ad60(*(undefined8 *)(param_2 + 0x50),lVar2);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
}

