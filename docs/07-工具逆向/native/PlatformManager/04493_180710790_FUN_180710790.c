
void FUN_180710790(longlong param_1,longlong param_2)

{
  undefined1 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_18076dfe0,0x3256);
  }
  if (*(char *)(param_2 + 0x10) != '\0') {
    if ((*(byte *)(param_2 + 0x10) & 1) != 0) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      FUN_1806e6190(param_1 + 0x18,uRam000000018085ce30,*(undefined8 *)(param_2 + 0x18));
    }
    if ((*(uint *)(param_2 + 0x10) >> 1 & 1) != 0) {
      uVar1 = *(undefined1 *)(param_2 + 0x20);
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
      *(undefined1 *)(param_1 + 0x20) = uVar1;
    }
  }
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar2 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar3 = FUN_180571530();
    }
    else {
      uVar3 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar3,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

