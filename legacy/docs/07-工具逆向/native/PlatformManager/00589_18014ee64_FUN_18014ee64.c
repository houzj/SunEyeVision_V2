
undefined8 FUN_18014ee64(longlong param_1,undefined4 param_2,undefined8 param_3)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  
  if (((*(uint *)(param_1 + 0x38) & 0x1000) == 0) && ((*(uint *)(param_1 + 0x38) & 0x800) == 0)) {
    if ((*(uint *)(param_1 + 0x38) & 0x200) == 0) {
      FUN_180148670(*(undefined8 *)(param_1 + 0x10),0x12);
      return 0xffffffff;
    }
    iVar1 = listen(*(undefined8 *)(param_1 + 0xd8),0x7fffffff);
    if (iVar1 == -1) goto code_r0x00018014eec0;
  }
  uVar3 = WSADuplicateSocketW(*(undefined8 *)(param_1 + 0xd8),param_2,param_3);
  if ((int)uVar3 == 0) {
    *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x40000000;
    return uVar3;
  }
code_r0x00018014eec0:
  uVar2 = WSAGetLastError();
  FUN_180148494(*(undefined8 *)(param_1 + 0x10),uVar2);
  return 0xffffffff;
}

