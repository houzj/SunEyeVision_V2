
void FUN_18014b6d8(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  
  uVar2 = *(uint *)(param_2 + 0x38);
  if ((uVar2 & 1) == 0) {
    if (*(int *)(param_3 + 0x20) < 0) {
      if (*(longlong *)(param_3 + 0x50) != -1) {
        CloseHandle();
        *(undefined8 *)(param_3 + 0x50) = 0xffffffffffffffff;
      }
      if ((*(byte *)(param_2 + 0x38) & 1) == 0) {
        FUN_18014ac98(param_1,param_2,param_3,0);
      }
    }
    else {
      *(undefined8 *)(param_3 + 0x58) = *(undefined8 *)(param_2 + 0x100);
      *(longlong *)(param_2 + 0x100) = param_3;
      if (*(code **)(param_2 + 200) != (code *)0x0) {
        (**(code **)(param_2 + 200))(param_2,0);
      }
    }
    uVar2 = *(uint *)(param_2 + 0x38);
    *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
    if ((((uVar2 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar2 & 4) == 0)) {
      *(uint *)(param_2 + 0x38) = uVar2 | 4;
      *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
      *(longlong *)(param_1 + 0x58) = param_2;
    }
  }
  else {
    piVar1 = (int *)(param_2 + 0x60);
    *piVar1 = *piVar1 + -1;
    if ((*piVar1 == 0) && ((uVar2 & 4) == 0)) {
      *(uint *)(param_2 + 0x38) = uVar2 | 4;
      *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
      *(longlong *)(param_1 + 0x58) = param_2;
    }
  }
  return;
}

