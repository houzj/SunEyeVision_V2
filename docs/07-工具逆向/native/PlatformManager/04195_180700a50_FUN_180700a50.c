
undefined1 *
FUN_180700a50(undefined1 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puStack_18;
  undefined8 uStack_10;
  
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  puStack_18 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puStack_18 = (undefined8 *)*param_2;
  }
  uStack_10 = param_2[2];
  FUN_180700ad0(&puStack_18,param_1,param_3,param_4,1,0xfffffffffffffffe);
  return param_1;
}

