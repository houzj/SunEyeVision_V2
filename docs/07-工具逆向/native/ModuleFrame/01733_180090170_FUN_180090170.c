
undefined8 * FUN_180090170(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 local_res10;
  undefined1 local_res18 [8];
  
  *param_1 = 0;
  param_1[1] = 0;
  uVar2 = FUN_1800735c0(param_1,0,0);
  *param_1 = uVar2;
  puVar1 = param_1 + 2;
  *puVar1 = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  *(undefined4 *)(param_1 + 7) = 0x3f800000;
  local_res10 = *param_1;
  param_1[3] = *puVar1;
  FUN_1800705b0(puVar1,local_res18,*puVar1,0x10,&local_res10);
  param_1[5] = 7;
  param_1[6] = 8;
  return param_1;
}

