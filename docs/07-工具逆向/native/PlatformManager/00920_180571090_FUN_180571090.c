
undefined8 FUN_180571090(longlong *param_1,undefined4 param_2,int *param_3)

{
  int *piVar1;
  undefined1 auStack_18 [16];
  
  piVar1 = (int *)(**(code **)(*param_1 + 0x18))(param_1,auStack_18,param_2);
  if ((*(longlong *)(piVar1 + 2) == *(longlong *)(param_3 + 2)) && (*piVar1 == *param_3)) {
    return 1;
  }
  return 0;
}

