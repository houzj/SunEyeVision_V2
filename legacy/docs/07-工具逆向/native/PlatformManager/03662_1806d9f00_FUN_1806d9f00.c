
void FUN_1806d9f00(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong lStackX_10;
  undefined1 auStack_18 [8];
  char cStack_10;
  
  if ((param_2 != 0) &&
     (lStackX_10 = param_2,
     FUN_1806c5d50(param_1 + 0x68,auStack_18,0,&lStackX_10,uRam000000018085cdcc), cStack_10 != '\0')
     ) {
    uVar1 = 0;
    for (uVar2 = uVar1; (int)uVar2 < *(int *)(param_2 + 0x28); uVar2 = (ulonglong)((int)uVar2 + 1))
    {
      FUN_1806d9f00(param_1,*(undefined8 *)
                             (*(longlong *)(param_2 + 0x20) +
                             (longlong)*(int *)(*(longlong *)(param_2 + 0x30) + uVar1) * 8));
      uVar1 = uVar1 + 4;
    }
  }
  return;
}

