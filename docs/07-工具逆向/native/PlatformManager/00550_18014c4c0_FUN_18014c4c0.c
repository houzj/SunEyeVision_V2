
void FUN_18014c4c0(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  uint uVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  byte bVar6;
  byte bStackX_10;
  undefined7 uStackX_11;
  
  if (param_3 == param_2 + 0x98) {
    lVar4 = param_2 + 0x58;
    *(undefined1 *)(param_2 + 0x138) = 0;
    bStackX_10 = *(byte *)(param_2 + 0x13a);
  }
  else if (param_3 == param_2 + 0xe8) {
    lVar4 = param_2 + 0x78;
    *(undefined1 *)(param_2 + 0x139) = 0;
    bStackX_10 = *(byte *)(param_2 + 0x13b);
  }
  else {
    lVar4 = CONCAT71(uStackX_11,bStackX_10);
  }
  if (*(int *)(param_3 + 0x20) < 0) {
    iVar3 = func_0x000180152f74();
    if ((iVar3 == 0x2714) || (*(char *)(param_2 + 0x13c) == '\0')) goto code_r0x00018014c5b9;
    *(undefined1 *)(param_2 + 0x13c) = 0;
    FUN_180148494(param_1,iVar3);
    bVar6 = 0;
    uVar5 = 0xffffffff;
  }
  else {
    if (*(int *)(lVar4 + 8) == 0) goto code_r0x00018014c5b9;
    bVar6 = (*(byte *)(lVar4 + 0x18) & 0x99) != 0;
    if ((*(uint *)(lVar4 + 0x18) & 0x104) != 0) {
      bVar6 = bVar6 | 2;
    }
    bVar6 = bVar6 & ~bStackX_10 & *(byte *)(param_2 + 0x13c);
    if ((*(byte *)(lVar4 + 0x18) & 0x20) != 0) {
      uVar2 = *(uint *)(param_2 + 0x38);
      *(undefined1 *)(param_2 + 0x13c) = 0;
      if (((uVar2 & 0x40) != 0) &&
         (*(uint *)(param_2 + 0x38) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
        piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
        *piVar1 = *piVar1 + -1;
      }
    }
    if (bVar6 == 0) goto code_r0x00018014c5b9;
    uVar5 = 0;
  }
  (**(code **)(param_2 + 0x40))(param_2,uVar5,bVar6);
code_r0x00018014c5b9:
  if ((*(byte *)(param_2 + 0x13c) & ~(*(byte *)(param_2 + 0x138) | *(byte *)(param_2 + 0x139))) == 0
     ) {
    uVar2 = *(uint *)(param_2 + 0x38);
    if (((((uVar2 & 1) != 0) && (*(byte *)(param_2 + 0x138) == 0)) &&
        (*(byte *)(param_2 + 0x139) == 0)) && ((uVar2 & 4) == 0)) {
      *(uint *)(param_2 + 0x38) = uVar2 | 4;
      *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
      *(longlong *)(param_1 + 0x58) = param_2;
    }
  }
  else {
    FUN_18014c2c0(param_1,param_2);
  }
  return;
}

