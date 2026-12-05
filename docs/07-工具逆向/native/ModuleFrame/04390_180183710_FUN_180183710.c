
longlong FUN_180183710(longlong param_1,int param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  uVar2 = 0;
  if (0 < *(int *)(param_1 + 0x68)) {
    lVar1 = *(longlong *)(param_1 + 0x70);
    uVar3 = uVar2;
    do {
      if ((*(int *)(lVar1 + uVar2 * 8) <= param_2) && (param_2 < *(int *)(lVar1 + 4 + uVar2 * 8))) {
        return lVar1 + (longlong)(int)uVar3 * 8;
      }
      uVar2 = uVar2 + 1;
      uVar3 = (ulonglong)((int)uVar3 + 1);
    } while ((longlong)uVar2 < (longlong)*(int *)(param_1 + 0x68));
  }
  return 0;
}

