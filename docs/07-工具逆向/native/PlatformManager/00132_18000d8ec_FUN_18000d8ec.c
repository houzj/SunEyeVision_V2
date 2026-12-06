
undefined8 FUN_18000d8ec(int *param_1,int param_2)

{
  int iVar1;
  undefined8 uVar2;
  
  func_0x000180012004();
  iVar1 = param_2 / 0x1c;
  uVar2 = FUN_18000f0e4(param_1,iVar1 + 1);
  if ((int)uVar2 == 0) {
    *param_1 = iVar1 + 1;
    *(int *)(*(longlong *)(param_1 + 4) + (longlong)iVar1 * 4) =
         1 << ((char)param_2 + (char)iVar1 * -0x1c & 0x1fU);
    uVar2 = 0;
  }
  return uVar2;
}

