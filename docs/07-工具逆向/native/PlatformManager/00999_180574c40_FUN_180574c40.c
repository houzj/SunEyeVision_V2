
void FUN_180574c40(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_1807c5460,0x939);
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x18);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      *(undefined4 *)(param_1 + 0x18) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x1c);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      *(undefined4 *)(param_1 + 0x1c) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 2 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
      FUN_1806e6190(param_1 + 0x20,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x20));
    }
    if ((*(uint *)(param_2 + 0x10) >> 3 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      FUN_1806e6190(param_1 + 0x28,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x28));
    }
    if ((*(uint *)(param_2 + 0x10) >> 4 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
      FUN_1806e6190(param_1 + 0x30,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x30));
    }
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) != 0) {
      uVar1 = *(undefined4 *)(param_2 + 0x40);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
      *(undefined4 *)(param_1 + 0x40) = uVar1;
    }
    if ((*(uint *)(param_2 + 0x10) >> 6 & 1) != 0) {
      lVar5 = *(longlong *)(param_2 + 0x38);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(lRam0000000180879180 + 0x38);
      }
      uVar3 = FUN_180571710(param_1);
      FUN_180573210(uVar3,lVar5);
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar2 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar4 = FUN_180571530();
    }
    else {
      uVar4 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar4,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

