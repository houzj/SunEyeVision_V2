
void FUN_180576430(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  
  if (param_2 == param_1) {
    FUN_1806ef600(&UNK_1807c5460,0xeca);
  }
  FUN_180578ba0(param_1 + 0x18,param_2 + 0x18);
  if ((*(byte *)(param_2 + 8) & 1) != 0) {
    uVar1 = *(ulonglong *)(param_2 + 8);
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar2 = FUN_180571530();
    }
    else {
      uVar2 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar2,uVar1 & 0xfffffffffffffffe);
  }
  return;
}

