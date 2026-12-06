
undefined8 FUN_180010d28(int *param_1)

{
  int iVar1;
  undefined8 uVar2;
  uint uVar3;
  uint *puVar4;
  int iVar5;
  
  if (*param_1 == 0) {
code_r0x000180010d3a:
    uVar2 = 0;
  }
  else {
    if ((*param_1 != 1) && (1 < *param_1)) {
      iVar1 = func_0x00018000dd54();
      iVar5 = 0x1c;
      uVar3 = 1;
      if (0x1c < iVar1) {
        puVar4 = (uint *)(*(longlong *)(param_1 + 4) + 4);
        do {
          if ((*puVar4 & uVar3) == 0) goto code_r0x000180010d3a;
          uVar3 = uVar3 * 2;
          if (0xfffffff < uVar3) {
            puVar4 = puVar4 + 1;
            uVar3 = 1;
          }
          iVar5 = iVar5 + 1;
        } while (iVar5 < iVar1);
      }
    }
    uVar2 = 1;
  }
  return uVar2;
}

