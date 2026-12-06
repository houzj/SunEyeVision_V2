
void FUN_180575490(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  longlong lVar4;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_1807c5460,0xbb4);
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      lVar4 = *(longlong *)(param_2 + 0x18);
      if (lVar4 == 0) {
        lVar4 = *(longlong *)(lRam0000000180879170 + 0x18);
      }
      uVar2 = FUN_180571780(param_1);
      FUN_180574c40(uVar2,lVar4);
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      FUN_1806e6190(param_1 + 0x20,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x20));
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar1 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar3 = FUN_180571530();
    }
    else {
      uVar3 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar3,uVar1 & 0xfffffffffffffffe);
  }
  return;
}

