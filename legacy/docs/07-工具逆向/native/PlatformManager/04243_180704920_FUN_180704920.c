
undefined8 * FUN_180704920(longlong *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined8 uVar1;
  int iVar2;
  undefined8 *puVar3;
  longlong lStackX_8;
  undefined8 uStack_18;
  undefined4 uStack_10;
  
  uStack_18 = 0;
  uStack_10 = 0;
  lStackX_8 = FUN_1806e15a0(param_1,param_3);
  if ((lStackX_8 == *param_1) || (iVar2 = FUN_1805b2b90(param_3,lStackX_8 + 0x20), iVar2 < 0)) {
    lStackX_8 = *param_1;
  }
  if (lStackX_8 == *param_1) {
    puVar3 = &uStack_18;
  }
  else {
    puVar3 = (undefined8 *)(lStackX_8 + 0x40);
  }
  uVar1 = puVar3[1];
  *param_2 = *puVar3;
  param_2[1] = uVar1;
  return param_2;
}

