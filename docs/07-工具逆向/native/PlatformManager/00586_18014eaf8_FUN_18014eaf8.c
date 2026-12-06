
void FUN_18014eaf8(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  undefined4 uVar3;
  int iVar4;
  
  if (*(longlong *)(param_3 + 0x50) == -1) {
    uVar2 = *(uint *)(param_2 + 0x38);
    if ((uVar2 >> 0xb & 1) != 0) {
      piVar1 = (int *)(param_2 + 100);
      *piVar1 = *piVar1 + -1;
      *(uint *)(param_2 + 0x38) = uVar2 & 0xfffff7ff;
      if ((((*piVar1 == 0) && ((uVar2 & 1) == 0)) && ((uVar2 & 0x40) != 0)) &&
         (*(uint *)(param_2 + 0x38) = uVar2 & 0xfffff7bf, (uVar2 & 0x20) != 0)) {
        piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
        *piVar1 = *piVar1 + -1;
      }
      if (*(longlong *)(param_2 + 200) != 0) {
        uVar3 = func_0x000180152f74(*(undefined4 *)(param_3 + 0x20));
        FUN_180148494(param_1,uVar3);
        (**(code **)(param_2 + 200))(param_2,0xffffffff);
      }
    }
  }
  else {
    if (-1 < *(int *)(param_3 + 0x20)) {
      iVar4 = setsockopt(*(longlong *)(param_3 + 0x50),0xffff,0x700b,param_2 + 0xd8,8);
      if (iVar4 == 0) {
        *(undefined8 *)(param_3 + 0x188) = *(undefined8 *)(param_2 + 0xf8);
        *(longlong *)(param_2 + 0xf8) = param_3;
        if (*(code **)(param_2 + 200) != (code *)0x0) {
          (**(code **)(param_2 + 200))(param_2,0);
        }
        goto code_r0x00018014ebf3;
      }
    }
    closesocket(*(undefined8 *)(param_3 + 0x50));
    *(undefined8 *)(param_3 + 0x50) = 0xffffffffffffffff;
    if ((*(uint *)(param_2 + 0x38) & 0x800) != 0) {
      FUN_18014db54(param_2,param_3);
    }
  }
code_r0x00018014ebf3:
  uVar2 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
  if ((((uVar2 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar2 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

