
void FUN_18058acd0(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    lVar2 = *(longlong *)(param_1 + 8);
    lVar1 = *param_2;
    lVar3 = (*(longlong *)(param_1 + 0x10) - lVar2) + lVar2;
    memmove(lVar1,lVar2,lVar3);
    *param_2 = lVar3 + lVar1;
  }
  lVar1 = *(longlong *)(param_1 + 0x20);
  lVar2 = *param_2;
  func_0x000180746610(lVar2,(int)*(char *)(param_1 + 0x18),lVar1);
  lVar2 = lVar2 + lVar1;
  *param_2 = lVar2;
  lVar2 = FUN_1805846e0(lVar2,*(undefined4 *)(param_1 + 0x28),*(undefined4 *)(param_1 + 0x2c),0);
  *param_2 = lVar2;
  return;
}

