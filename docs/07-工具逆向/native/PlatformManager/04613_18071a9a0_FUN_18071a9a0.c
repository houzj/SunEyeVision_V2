
undefined8 * FUN_18071a9a0(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 uStackX_8;
  undefined8 *puStackX_10;
  undefined1 auStackX_18 [8];
  
  *param_1 = 0;
  param_1[1] = 0;
  puStackX_10 = param_1;
  uVar2 = FUN_18071bfb0(param_1,0,0);
  *param_1 = uVar2;
  puVar1 = param_1 + 2;
  *puVar1 = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  *(undefined4 *)(param_1 + 7) = 0x3f800000;
  uStackX_8 = *param_1;
  param_1[3] = *puVar1;
  FUN_18071c0d0(puVar1,auStackX_18,*puVar1,0x10,&uStackX_8);
  param_1[5] = 7;
  param_1[6] = 8;
  FUN_18071c490(param_1,0);
  return param_1;
}

