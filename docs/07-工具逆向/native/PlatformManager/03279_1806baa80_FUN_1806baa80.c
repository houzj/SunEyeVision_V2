
undefined8 * FUN_1806baa80(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 uStackX_10;
  undefined8 *puStackX_18;
  undefined1 auStackX_20 [8];
  
  *param_1 = &UNK_1807625c8;
  puVar1 = param_1 + 1;
  *puVar1 = 0;
  param_1[2] = 0;
  puStackX_18 = puVar1;
  uVar3 = FUN_1806bf120(puVar1,0,0);
  *puVar1 = uVar3;
  puVar2 = param_1 + 3;
  *puVar2 = 0;
  param_1[4] = 0;
  param_1[5] = 0;
  *(undefined4 *)(param_1 + 8) = 0x3f800000;
  uStackX_10 = *puVar1;
  param_1[4] = *puVar2;
  FUN_1806bf360(puVar2,auStackX_20,*puVar2,0x10,&uStackX_10);
  param_1[6] = 7;
  param_1[7] = 8;
  FUN_1806bfff0(puVar1,0);
  FUN_1806e5540(param_1 + 9);
  puVar1 = param_1 + 10;
  *puVar1 = 0;
  param_1[0xb] = 0;
  puStackX_18 = puVar1;
  uVar3 = FUN_1806bf180(puVar1,0,0);
  *puVar1 = uVar3;
  puVar2 = param_1 + 0xc;
  *puVar2 = 0;
  param_1[0xd] = 0;
  param_1[0xe] = 0;
  *(undefined4 *)(param_1 + 0x11) = 0x3f800000;
  uStackX_10 = *puVar1;
  param_1[0xd] = *puVar2;
  FUN_1806bf6b0(puVar2,auStackX_20,*puVar2,0x10,&uStackX_10);
  param_1[0xf] = 7;
  param_1[0x10] = 8;
  FUN_1806c0120(puVar1,0);
  return param_1;
}

