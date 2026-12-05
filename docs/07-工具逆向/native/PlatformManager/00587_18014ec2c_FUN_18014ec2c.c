
void FUN_18014ec2c(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  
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
  if (*(int *)(param_3 + 0x20) < 0) {
    uVar4 = func_0x000180152f74();
  }
  else {
    iVar3 = setsockopt(*(undefined8 *)(param_2 + 0xd8),0xffff,0x7010,0,0);
    if (iVar3 == 0) {
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x1000;
      *(undefined4 *)(param_2 + 200) = 0;
      *(undefined4 *)(param_2 + 0x70) = 0;
      *(undefined8 *)(param_2 + 0x88) = 0;
      *(undefined8 *)(param_2 + 0xb8) = 0;
      *(undefined8 *)(param_2 + 0xc0) = 0xffffffffffffffff;
      *(undefined8 *)(param_2 + 0xd0) = 0;
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x18000;
      *(undefined4 *)(param_2 + 0x70) = 0xd;
      *(longlong *)(param_2 + 0x68) = param_2;
      *(int *)(param_1 + 0xb0) = *(int *)(param_1 + 0xb0) + 1;
      uVar5 = 0;
      goto code_r0x00018014ed0c;
    }
    uVar4 = WSAGetLastError();
  }
  FUN_180148494(param_1,uVar4);
  uVar5 = 0xffffffff;
code_r0x00018014ed0c:
  (**(code **)(param_3 + 0x50))(param_3,uVar5);
  uVar2 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
  if ((((uVar2 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar2 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

