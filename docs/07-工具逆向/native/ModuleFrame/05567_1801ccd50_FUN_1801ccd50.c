
undefined8
FUN_1801ccd50(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 *param_4)

{
  undefined8 local_30;
  undefined8 uStack_28;
  undefined8 local_20;
  undefined8 uStack_18;
  undefined8 local_10;
  
  local_10 = param_4[4];
  local_30 = 0;
  uStack_28 = 0;
  local_20 = 0;
  uStack_18 = 0;
  FUN_1801ccdc0(0,0,param_3,&local_30);
  if ((void *)*param_4 != (void *)0x0) {
    operator_delete((void *)*param_4);
  }
  return param_1;
}

