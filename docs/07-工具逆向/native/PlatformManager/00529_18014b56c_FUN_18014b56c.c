
void FUN_18014b56c(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  undefined4 uVar3;
  
  *(longlong *)(param_2 + 0x40) = *(longlong *)(param_2 + 0x40) - *(longlong *)(param_3 + 0x40);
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
  if ((*(uint *)(param_2 + 0x38) & 0x100000) != 0) {
    if (*(longlong *)(param_3 + 0x88) != -1) {
      UnregisterWait();
      *(undefined8 *)(param_3 + 0x88) = 0xffffffffffffffff;
    }
    if (*(longlong *)(param_3 + 0x80) != 0) {
      CloseHandle();
      *(undefined8 *)(param_3 + 0x80) = 0;
    }
  }
  if (*(int *)(param_3 + 0x68) == 0) {
    if (*(code **)(param_3 + 0x50) != (code *)0x0) {
      if (*(int *)(param_3 + 0x20) < 0) {
        uVar3 = func_0x000180152d20();
        FUN_180148494(param_1,uVar3);
        (**(code **)(param_3 + 0x50))(param_3,0xffffffff);
      }
      else {
        (**(code **)(param_3 + 0x50))(param_3,0);
      }
    }
  }
  else if (param_3 == param_2 + 0xf8) {
    *(undefined4 *)(param_3 + 8) = 0;
  }
  else {
    func_0x00018074608e(param_3);
  }
  *(int *)(param_2 + 200) = *(int *)(param_2 + 200) + -1;
  if (((*(uint *)(param_2 + 0x38) & 0x1000000) != 0) && (*(longlong *)(param_2 + 0x1b0) != 0)) {
    FUN_18014b10c(param_2);
  }
  if (((*(longlong *)(param_2 + 0xd0) != 0) && (*(int *)(param_2 + 200) == 0)) &&
     ((*(uint *)(param_2 + 0x38) & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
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

