
void FUN_180571530(ulonglong *param_1)

{
  ulonglong uVar1;
  ulonglong uVar2;
  
  if ((*param_1 & 1) == 0) {
    uVar2 = *param_1 & 0xfffffffffffffffe;
  }
  else {
    uVar2 = *(ulonglong *)((*param_1 & 0xfffffffffffffffe) + 8);
  }
  uVar1 = FUN_180578360(uVar2);
  *param_1 = uVar1 | 1;
  *(ulonglong *)(uVar1 + 8) = uVar2;
  return;
}

