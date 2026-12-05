
void FUN_18014b7b0(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  undefined4 uVar3;
  
  piVar1 = (int *)(param_2 + 100);
  *piVar1 = *piVar1 + -1;
  if ((((*piVar1 == 0) && (uVar2 = *(uint *)(param_2 + 0x38), (uVar2 & 1) == 0)) &&
      ((uVar2 & 0x40) != 0)) &&
     (*(uint *)(param_2 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + -1;
  }
  **(undefined8 **)(param_3 + 0x18) = *(undefined8 *)(param_3 + 0x10);
  *(undefined8 *)(*(longlong *)(param_3 + 0x10) + 8) = *(undefined8 *)(param_3 + 0x18);
  if (*(longlong *)(param_3 + 0x50) != 0) {
    if (*(int *)(param_3 + 0x20) < 0) {
      uVar3 = func_0x000180152d20();
      FUN_180148494(param_1,uVar3);
      (**(code **)(param_3 + 0x50))(param_3,0xffffffff);
    }
    else {
      func_0x00018014a210(param_2);
      (**(code **)(param_3 + 0x50))(param_3,0);
    }
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
  if ((((uVar2 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar2 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

