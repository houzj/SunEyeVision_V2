
undefined8 FUN_18014fae0(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  
  if ((*(byte *)(param_1 + 0x38) & 0x10) != 0) {
    FUN_18014f7c4(*(longlong *)(param_1 + 0x10) + 0x60,param_1);
    *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) & 0xffffffef;
    uVar2 = *(uint *)(param_1 + 0x38);
    if (((uVar2 & 0x40) != 0) &&
       (*(uint *)(param_1 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
      piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
  }
  return 0;
}

