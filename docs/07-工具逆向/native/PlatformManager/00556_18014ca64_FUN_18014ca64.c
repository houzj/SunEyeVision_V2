
void FUN_18014ca64(longlong param_1,longlong param_2)

{
  int *piVar1;
  uint uVar2;
  int iVar3;
  undefined4 auStackX_10 [2];
  
  uVar2 = *(uint *)(param_2 + 0x38);
  *(undefined1 *)(param_2 + 200) = 0;
  if ((uVar2 & 1) == 0) {
    if (*(longlong *)(param_2 + 0xb8) != -1) {
      UnregisterWait();
      *(undefined8 *)(param_2 + 0xb8) = 0xffffffffffffffff;
    }
    uVar2 = *(uint *)(param_2 + 0x38);
    if (((uVar2 & 0x40) != 0) &&
       (*(uint *)(param_2 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
      piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
    if (*(int *)(param_2 + 0xa8) == 0) {
      iVar3 = GetExitCodeProcess(*(undefined8 *)(param_2 + 0xc0),auStackX_10);
      if (iVar3 == 0) {
        auStackX_10[0] = 0xffffffff;
      }
    }
    else {
      auStackX_10[0] = 0xffffffff;
    }
    if (*(longlong *)(param_2 + 0x40) != 0) {
      *(undefined8 *)(param_1 + 8) = *(undefined8 *)(param_2 + 0xa8);
      (**(code **)(param_2 + 0x40))(param_2,auStackX_10[0],*(undefined4 *)(param_2 + 0xb0));
    }
  }
  else if ((uVar2 & 4) == 0) {
    *(uint *)(param_2 + 0x38) = uVar2 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

