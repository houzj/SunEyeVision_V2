
undefined8 FUN_180148100(longlong param_1)

{
  int *piVar1;
  uint uVar2;
  undefined8 *puVar3;
  
  if ((*(byte *)(param_1 + 0x38) & 0x40) != 0) {
    puVar3 = *(undefined8 **)(param_1 + 0x40);
    *puVar3 = 0;
    *(undefined8 *)(param_1 + 0x40) = 0;
    if ((*(byte *)(puVar3 + 0xc) & 0x40) != 0) {
      FUN_180149de4(puVar3 + 5,&UNK_1801480f4);
    }
    uVar2 = *(uint *)(param_1 + 0x38);
    if (((uVar2 & 0x40) != 0) &&
       (*(uint *)(param_1 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
      piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 0x10);
      *piVar1 = *piVar1 + -1;
    }
  }
  return 0;
}

