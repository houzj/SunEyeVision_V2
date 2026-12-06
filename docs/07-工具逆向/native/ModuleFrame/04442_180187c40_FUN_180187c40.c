
void FUN_180187c40(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong local_res10;
  undefined1 local_18 [8];
  char local_10;
  
  if ((param_2 != 0) &&
     (local_res10 = param_2, FUN_180173fc0(param_1 + 0x68,local_18,0,&local_res10,DAT_1802b1584),
     local_10 != '\0')) {
    uVar1 = 0;
    for (uVar2 = uVar1; (int)uVar2 < *(int *)(param_2 + 0x28); uVar2 = (ulonglong)((int)uVar2 + 1))
    {
      FUN_180187c40(param_1,*(undefined8 *)
                             (*(longlong *)(param_2 + 0x20) +
                             (longlong)*(int *)(*(longlong *)(param_2 + 0x30) + uVar1) * 8));
      uVar1 = uVar1 + 4;
    }
  }
  return;
}

