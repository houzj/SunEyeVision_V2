
undefined8 * FUN_1806ffd10(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 auStackX_8 [4];
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined8 uStack_30;
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined8 uStack_18;
  
  if (*(char *)(param_1 + 0xc) == '\0') {
    puVar1 = (undefined8 *)FUN_1806faf00(*(undefined8 *)(param_1 + 0x10),&uStack_38);
    uStack_30 = *puVar1;
    uStack_28 = puVar1[1];
    uStack_20 = puVar1[2];
    uStack_18 = puVar1[3];
    uStack_38 = 2;
    auStackX_8[0] = 0;
  }
  else {
    FUN_1806fffe0(*(undefined8 *)(param_1 + 0x10),auStackX_8);
    uStack_38 = 1;
    uStack_30 = 0;
    uStack_18 = 0;
  }
  *param_2 = CONCAT44(uStack_34,uStack_38);
  param_2[1] = uStack_30;
  param_2[2] = uStack_28;
  param_2[3] = uStack_20;
  param_2[4] = uStack_18;
  param_2[5] = auStackX_8[0];
  return param_2;
}

