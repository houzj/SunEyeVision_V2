
undefined8 * FUN_1806c6e40(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 uStackX_10;
  undefined1 auStackX_18 [8];
  
  *param_1 = 0;
  param_1[1] = 0;
  uVar2 = FUN_1805a1950(param_1,0,0);
  *param_1 = uVar2;
  puVar1 = param_1 + 2;
  *puVar1 = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  *(undefined4 *)(param_1 + 7) = 0x3f800000;
  uStackX_10 = *param_1;
  param_1[3] = *puVar1;
  FUN_1806dfb20(puVar1,auStackX_18,*puVar1,0x10,&uStackX_10);
  param_1[5] = 7;
  param_1[6] = 8;
  return param_1;
}

