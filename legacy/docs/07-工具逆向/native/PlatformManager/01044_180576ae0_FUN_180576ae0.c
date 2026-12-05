
void FUN_180576ae0(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_1807c5460,0x101e);
  }
  FUN_180578590(param_1 + 0x18,param_2 + 0x18);
  if ((*(char *)(param_2 + 0x10) != '\0') && ((*(byte *)(param_2 + 0x10) & 1) != 0)) {
    uVar1 = *(undefined4 *)(param_2 + 0x28);
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    *(undefined4 *)(param_1 + 0x28) = uVar1;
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

