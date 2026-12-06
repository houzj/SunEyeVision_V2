
void FUN_18014c174(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  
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
  if ((*(uint *)(param_2 + 0x38) & 0x8000) == 0) {
    CloseHandle(*(undefined8 *)(param_2 + 0xe0));
    *(undefined8 *)(param_2 + 0xe0) = 0xffffffffffffffff;
  }
  else {
    FUN_18014b870(param_2);
    if ((*(uint *)(param_2 + 0x38) & 0x20000) != 0) {
      FUN_18014bc1c(param_2);
    }
  }
  if (*(code **)(param_3 + 0x58) != (code *)0x0) {
    (**(code **)(param_3 + 0x58))(param_3,0);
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

