
ulonglong FUN_18075e3c2(undefined8 param_1,longlong param_2)

{
  ulonglong uVar1;
  
  *(undefined8 *)(param_2 + 0x38) = param_1;
  *(undefined8 *)(param_2 + 0x28) = param_1;
  *(undefined8 *)(param_2 + 0x30) = **(undefined8 **)(param_2 + 0x28);
  if (**(int **)(param_2 + 0x30) == -0x1f928c9d) {
    uVar1 = func_0x000180746058();
  }
  else {
    *(undefined4 *)(param_2 + 0x20) = 0;
    uVar1 = (ulonglong)*(uint *)(param_2 + 0x20);
  }
  return uVar1;
}

