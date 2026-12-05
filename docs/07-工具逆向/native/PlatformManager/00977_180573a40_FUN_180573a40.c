
void FUN_180573a40(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  longlong lVar5;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_1807c5460,0x579);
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
      lVar5 = *(longlong *)(param_2 + 0x20);
      if (lVar5 == 0) {
        lVar5 = *(longlong *)(lRam0000000180879168 + 0x20);
      }
      uVar3 = FUN_1805716a0(param_1);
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

